"""Exercise live expedition actions, tactics and settlement in an isolated SQLite save."""
import argparse
import importlib.util
import json
import shutil
import socket
import sqlite3
import struct
import subprocess
import tempfile
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location(
    "affix_fixture", Path(__file__).with_name("Test-HeroAffixSqliteProtocol.py"))
fixture = importlib.util.module_from_spec(spec)
spec.loader.exec_module(fixture)
wire = fixture.wire


def receive(sock, commands):
    while True:
        size, command = struct.unpack("<IH", wire.receive_exact(sock, 6))
        body = wire.receive_exact(sock, size)
        if command == 320 and body[:1] == bytes([31]):
            raise AssertionError(fixture.Reader(body[1:]).string())
        if command in commands:
            return command, body


def frame(sock, capture):
    _, body = receive(sock, {38, 320})
    while body[:1] != b"\x06":
        _, body = receive(sock, {38, 320})
    reader = fixture.Reader(body[1:])
    fight, sequence, done, turn, rage, limit = (
        reader.number(fmt) for fmt in ("I", "I", "B", "H", "H", "H"))
    assert rage <= limit
    tactics = {}
    for _ in range(reader.number("B")):
        slot, name = reader.number("B"), reader.string()
        cost, cd, ready, gauge = (reader.number(fmt) for fmt in ("H", "H", "B", "B"))
        if name:
            tactics[slot] = (name, cost, cd, ready)
        assert gauge <= 100
    gauges = [reader.number("B") for _ in range(reader.number("B"))]
    assert len(gauges) == 18 and max(gauges) <= 100
    nested = []
    for _ in range(reader.number("H")):
        size, command = reader.number("I"), reader.number("H")
        nested.append(command)
        reader.pos += size
    reader.end()
    assert (21 in nested) == (sequence == 0)
    assert (23 in nested) == bool(done)
    capture.write(struct.pack("<I", len(body)) + body)
    return fight, sequence, done, rage, tactics


def depart(sock, chapter, node, capture):
    wire.send_packet(sock, 320, struct.pack("<BBIIB", 28, 1, chapter, node, 0))
    state = frame(sock, capture)
    assert state[1] == 0
    return state


def advance(sock, state, slot=0, automatic=True):
    wire.send_packet(sock, 320, struct.pack("<BIIBB", 30, state[0], state[1], slot, automatic))


def run(executable, evidence, defeat=False):
    seed = ROOT / "unityserver/sql/sqlite/fixtures/projectx-validation-base.db"
    database = evidence / "projectx.db"
    shutil.copy2(seed, database)
    with sqlite3.connect(database) as conn:
        form, = conn.execute("SELECT zhenfa FROM role_info WHERE id=?", (fixture.ROLE,)).fetchone()
        conn.execute("UPDATE role_info SET zhenfa=? WHERE id=?",
                     (fixture.equipment.formation_blob(form), fixture.ROLE))

    with socket.socket() as check:
        assert check.connect_ex(("127.0.0.1", fixture.PORT)) != 0, "Test port already occupied"
    config = ROOT / "unityserver/config"
    if defeat:
        config = evidence / "config"
        shutil.copytree(ROOT / "unityserver/config", config)
        table = config / "json/maplist.json"
        nodes = json.loads(table.read_text(encoding="utf-8-sig"))
        boss = max((n for n in nodes if 1001 <= n["mapid"] < 2000 and n["type"] == 3),
                   key=lambda n: n["mapid"])
        first = next(n for n in nodes if n["ID"] == 10001)
        first["fightID"] = boss["fightID"]
        table.write_text(json.dumps(nodes, ensure_ascii=False), encoding="utf-8")
        print(f"Defeat fixture uses {boss['Name']} ({boss['fightID']}) in a disposable config copy")
    schema = ROOT / "unityserver/sql/sqlite/001_initial_schema.sql"
    with (evidence / "server.log").open("wb") as log, (evidence / "action-frames.bin").open("wb") as capture:
        proc = subprocess.Popen([str(executable), "--sqlite", str(database), "--sqlite-schema", str(schema)],
                                cwd=config, stdout=log, stderr=subprocess.STDOUT,
                                creationflags=subprocess.CREATE_NO_WINDOW)
        try:
            deadline = time.monotonic() + 20
            while True:
                assert proc.poll() is None and time.monotonic() < deadline, "Server failed to start"
                with socket.socket() as check:
                    if check.connect_ex(("127.0.0.1", fixture.PORT)) == 0:
                        break
                time.sleep(.1)
            with fixture.login() as sock:
                sock.settimeout(8)
                for retired, payload in [(5, struct.pack("<BII", 1, 1001, 10001)),
                                         (6, struct.pack("<BII", 1, 1001, 10001)),
                                         (7, struct.pack("<I", 10001))]:
                    wire.send_packet(sock, 320, bytes([retired]) + payload)
                    while True:
                        data = wire.receive_protocol(sock, 320, 8)
                        if data[:1] == bytes([31]):
                            assert "出征" in fixture.Reader(data[1:]).string()
                            break
                state = depart(sock, 1001, 0, capture)
                if defeat:
                    while not state[2]:
                        assert state[1] < 1024
                        advance(sock, state)
                        state = frame(sock, capture)
                    _, result = receive(sock, {320})
                    op, chapter, node, retry, index, total = struct.unpack("<BIIIBB", result)
                    assert (op, chapter, node, retry, index) == (28, 1001, 10001, 10001, 1)
                    depart(sock, chapter, retry, capture)
                    print("Defeat returned the first encounter and accepted retry")
                    return
                advance(sock, state)
                advance(sock, state)
                assert frame(sock, capture)[1] == 1
                wire.send_packet(sock, 320, bytes([29, 1]))
                node, manual, auto_cast, encounters = 0, False, False, 0
                while True:
                    state = depart(sock, 1001, node, capture)
                    encounters += 1
                    assert encounters <= 255
                    while not state[2]:
                        assert state[1] < 1024
                        slot = next((s for s, tactic in state[4].items() if tactic[3]), 0) if not manual else 0
                        advance(sock, state, slot, automatic=manual)
                        prev, state = state, frame(sock, capture)
                        assert state[:2] == (prev[0], prev[1] + 1)
                        if slot:
                            name, cost, _, _ = prev[4][slot]
                            assert prev[3] >= cost and state[4][slot][2] > 0
                            print(f"{name}: cost={cost}, rage={prev[3]}->{state[3]}, cooldown={state[4][slot][2]}")
                            manual = True
                        elif manual and any(t[2] > prev[4][pos][2] for pos, t in state[4].items() if pos in prev[4]):
                            auto_cast = True
                    _, result = receive(sock, {320})
                    assert result[0] == 8, f"Expected a victory, got {result[0]}"
                    node, = struct.unpack_from("<I", result, 25)
                    if not node:
                        break
                assert manual and auto_cast and encounters > 1
                wire.send_packet(sock, 320, struct.pack("<BBIIB", 28, 1, 1001, 10003, 0))
                rejected = wire.receive_protocol(sock, 320, 8)
                assert rejected[:1] == bytes([31])
                depart(sock, 1001, 0, capture)
            for _ in range(5):
                time.sleep(.5)
                with fixture.login() as sock:
                    sock.settimeout(8)
                    depart(sock, 1001, 0, capture)
            with sqlite3.connect(database) as conn:
                assert conn.execute("PRAGMA integrity_check").fetchone() == ("ok",)
            print(f"{encounters} encounters, boss settlement, cancellation and 5 reconnects passed")
        finally:
            proc.terminate()
            proc.wait(timeout=10)


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--executable", type=Path, required=True)
    parser.add_argument("--defeat", action="store_true", help="Use a real late boss encounter in an isolated config copy")
    args = parser.parse_args()
    directory = Path(tempfile.mkdtemp(prefix="expedition-", dir=ROOT / ".local"))
    print(directory, flush=True)
    run(args.executable.resolve(), directory, args.defeat)

