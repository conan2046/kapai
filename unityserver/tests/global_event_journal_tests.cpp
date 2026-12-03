#include "../src/global_event_journal.h"
#include <sqlite3.h>
#include <chrono>
#include <filesystem>
#include <iostream>
#include <stdexcept>
#include <string>
#include <vector>

static void Check(bool value, const char* message) { if (!value) throw std::runtime_error(message); }

class Database {
public:
    explicit Database(const char* path = ":memory:") { Check(sqlite3_open(path, &db) == SQLITE_OK, "open sqlite"); }
    ~Database() { if (stmt) sqlite3_finalize(stmt); sqlite3_close(db); }
    bool Query(const char* sql) {
        if (stmt) { sqlite3_finalize(stmt); stmt = nullptr; }
        if (sqlite3_prepare_v2(db, sql, -1, &stmt, nullptr) != SQLITE_OK) return false;
        if (sqlite3_column_count(stmt)) return true;
        return sqlite3_step(stmt) == SQLITE_DONE;
    }
    char** GetRow() {
        if (!stmt || sqlite3_step(stmt) != SQLITE_ROW) return nullptr;
        values.clear(); pointers.clear();
        for (int i = 0; i < sqlite3_column_count(stmt); ++i) {
            const unsigned char* text = sqlite3_column_text(stmt, i);
            values.emplace_back(text ? reinterpret_cast<const char*>(text) : "");
        }
        for (std::string& value : values) pointers.push_back(&value[0]);
        return pointers.data();
    }
private:
    sqlite3* db = nullptr;
    sqlite3_stmt* stmt = nullptr;
    std::vector<std::string> values;
    std::vector<char*> pointers;
};

int main() {
    try {
        using namespace GlobalEventJournal;
        Database db;
        Check(db.Query("PRAGMA foreign_keys=ON"), "enable foreign keys");
        Check(db.Query("CREATE TABLE role_info(id INTEGER PRIMARY KEY)"), "create role table");
        Check(db.Query("INSERT INTO role_info VALUES(1),(2)"), "create roles");
        Check(Ensure(&db), "create journal");
        Check(db.Query("BEGIN"), "begin failed operation");
        Check(Enqueue(&db, 1, "garden", "failed", 0, 1101, 1, 42), "enqueue failed operation");
        Check(db.Query("ROLLBACK"), "rollback operation");
        Entry event;
        Check(Next(&db, 1, event) == ReadResult::Empty, "rolled-back operation must not publish");
        Check(db.Query("BEGIN"), "begin success");
        Check(Enqueue(&db, 1, "garden", "request'1", 0, 1101, 1, 42), "enqueue success");
        Check(db.Query("COMMIT"), "commit success");
        Check(!Enqueue(&db, 1, "garden", "request'1", 0, 1101, 1, 42), "duplicate request must fail");
        Check(Next(&db, 2, event) == ReadResult::Empty, "events must be role-isolated");
        Check(Next(&db, 1, event) == ReadResult::Found && event.type == 1101 && event.parameter == 42, "read saved event");
        const auto id = event.id;
        Check(!Acknowledge(&db, 2, id, Consumer::Task), "wrong role cannot acknowledge event");
        Check(db.Query("BEGIN"), "begin task receipt");
        Check(Acknowledge(&db, 1, id, Consumer::Task), "task receipt");
        Check(db.Query("ROLLBACK"), "rollback task receipt");
        Check(Next(&db, 1, event) == ReadResult::Found && !event.taskDone, "receipt rollback must permit retry");
        Check(db.Query("BEGIN"), "begin durable task receipt");
        Check(Acknowledge(&db, 1, id, Consumer::Task), "ack task");
        Check(db.Query("COMMIT"), "commit task receipt");
        Check(!Acknowledge(&db, 1, id, Consumer::Task), "duplicate receipt must not appear new");
        Check(Next(&db, 1, event) == ReadResult::Found && event.taskDone && !event.storyDone, "story requires separate receipt");
        Check(Acknowledge(&db, 1, id, Consumer::Story), "ack story");
        Check(Next(&db, 1, event) == ReadResult::Empty, "both consumers completed");
        Check(db.Query("BEGIN"), "begin generated events");
        Check(EnqueueGenerated(&db,1,"legacy-action",1119,1,0), "first generated event");
        Check(EnqueueGenerated(&db,1,"legacy-action",1119,1,0), "second generated event");
        Check(db.Query("ROLLBACK"), "rollback generated events");
        Check(Next(&db,1,event)==ReadResult::Empty, "generated events roll back with business");
        // Reopen a physical database after committing only one consumer.
        // The other consumer must survive a restart, while progress and the
        // first receipt must either commit or roll back together.
        const auto path = std::filesystem::temp_directory_path() /
            ("projectx-journal-test-" + std::to_string(std::chrono::steady_clock::now().time_since_epoch().count()) + ".sqlite");
        Check(!std::filesystem::exists(path), "temporary test database already exists");
        const std::string filename = path.string();
        {
            Database disk(filename.c_str());
            Check(disk.Query("CREATE TABLE role_info(id INTEGER PRIMARY KEY, progress INTEGER NOT NULL)"), "create persistent role");
            Check(disk.Query("INSERT INTO role_info VALUES(1,0)"), "create persistent role data");
            Check(Ensure(&disk), "create persistent journal");
            Check(disk.Query("BEGIN"), "begin persistent operation");
            Check(Enqueue(&disk,1,"garden","persistent",0,1101,1,42), "enqueue persistent event");
            Check(disk.Query("COMMIT"), "commit persistent operation");
            Check(Next(&disk,1,event)==ReadResult::Found, "find persistent event");
            Check(disk.Query("BEGIN"), "begin rolled-back consumer");
            Check(disk.Query("UPDATE role_info SET progress=1 WHERE id=1"), "update rolled-back progress");
            Check(Acknowledge(&disk,1,event.id,Consumer::Task), "ack rolled-back progress");
            Check(disk.Query("ROLLBACK"), "rollback consumer transaction");
        }
        {
            Database disk(filename.c_str());
            Check(disk.Query("SELECT progress FROM role_info WHERE id=1"), "read restored progress");
            char** row=disk.GetRow(); Check(row && std::atoi(row[0])==0, "rolled-back progress must not persist");
            Check(Next(&disk,1,event)==ReadResult::Found && !event.taskDone, "rolled-back receipt must survive restart");
            Check(disk.Query("BEGIN"), "begin persistent consumer");
            Check(disk.Query("UPDATE role_info SET progress=1 WHERE id=1"), "save persistent progress");
            Check(Acknowledge(&disk,1,event.id,Consumer::Task), "ack persistent progress");
            Check(disk.Query("COMMIT"), "commit persistent consumer");
        }
        {
            Database disk(filename.c_str());
            Check(disk.Query("SELECT progress FROM role_info WHERE id=1"), "read committed progress");
            char** row=disk.GetRow(); Check(row && std::atoi(row[0])==1, "committed progress must survive restart");
            Check(Next(&disk,1,event)==ReadResult::Found && event.taskDone && !event.storyDone, "independent story receipt survives restart");
            Check(Acknowledge(&disk,1,event.id,Consumer::Story), "ack remaining consumer after restart");
            Check(Next(&disk,1,event)==ReadResult::Empty, "all persistent consumers acknowledged");
        }
        Check(std::filesystem::remove(path), "remove temporary test database");
        std::cout << "global event journal: sqlite transaction and receipt checks passed\n";
        return 0;
    } catch (const std::exception& e) { std::cerr << e.what() << '\n'; return 1; }
}
