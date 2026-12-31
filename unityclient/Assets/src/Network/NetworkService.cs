using System;
using System.Threading.Tasks;

namespace ProjectX.Network
{
    public enum NetworkState
    {
        Idle,
        Connecting,
        Connected,
        Disconnected,
        Faulted
    }

    public sealed class NetworkService : IDisposable
    {
        private GameplaySession slot;
        private bool disposing;
        private int connectionVersion;
        private bool awaitingRole;
        private bool drainingLogin;

        public event Action<ushort, LegacyTcpMessage> PacketReceived;
        public event Action<ProtocolPacketTrace> PacketObserved;
        public event Action<NetworkState> StateChanged;
        public event Action<string> Disconnected;

        public NetworkState State { get; private set; } = NetworkState.Idle;
        public bool IsConnected => slot != null && State == NetworkState.Connected;
        public int SessionVersion => connectionVersion;

        public void Attach(GameplaySession session)
        {
            if (disposing) throw new ObjectDisposedException(nameof(NetworkService));
            if (session == null || session.Ready.Status != TaskStatus.RanToCompletion || session.Failure != null)
                throw new InvalidOperationException("存档没有准备好。");
            if (slot != null) throw new InvalidOperationException("仍有其他存档在使用。");
            ++connectionVersion;
            slot = session;
            awaitingRole = true;
            drainingLogin = false;
            SetState(NetworkState.Connected);
        }

        public void Send(LegacyTcpMessage message)
        {
            var current = slot ?? throw new InvalidOperationException("尚未打开存档。");
            byte[] data = message.SnapshotPayload();
            PacketObserved?.Invoke(new ProtocolPacketTrace(ProtocolPacketDirection.Sent, message.OutgoingCommand, data, FrameOutgoing(data), DateTime.UtcNow));
            if (slot == current) current.Execute(data);
        }

        public void Tick()
        {
            var current = slot;
            if (current == null || disposing) return;
            if (current.Failure != null)
            {
                Disconnect(current.Failure.Message);
                return;
            }
            // The role snapshot can enqueue many more responses while it is being
            // handled. Present it first, then drain the initial burst in FIFO order.
            long deadline = awaitingRole || drainingLogin
                ? System.Diagnostics.Stopwatch.GetTimestamp() + System.Diagnostics.Stopwatch.Frequency / 250
                : long.MaxValue;
            for (int i = 0; i < 128 && current == slot && current.Read(out var update); ++i)
            {
                ushort command = BitConverter.ToUInt16(update, 0);
                byte[] body = new byte[update.Length - 2];
                Buffer.BlockCopy(update, 2, body, 0, body.Length);
                PacketObserved?.Invoke(new ProtocolPacketTrace(ProtocolPacketDirection.Received, command, body, FrameIncoming(command, body), DateTime.UtcNow));
                if (slot == current) PacketReceived?.Invoke(command, new LegacyTcpMessage(body));
                if (slot != current) return;
                if (awaitingRole && command == 1004)
                {
                    awaitingRole = false;
                    drainingLogin = true;
                    return;
                }
                if (deadline != long.MaxValue && System.Diagnostics.Stopwatch.GetTimestamp() >= deadline) return;
            }
            drainingLogin = false;
        }

        public void Disconnect(string reason = "存档已关闭。")
        {
            if (disposing || slot == null) return;
            ++connectionVersion;
            slot = null;
            SetState(NetworkState.Disconnected);
            Disconnected?.Invoke(reason);
        }

        public void Dispose()
        {
            if (disposing) return;
            disposing = true;
            ++connectionVersion;
            slot = null;
            SetState(NetworkState.Idle);
        }

        private void SetState(NetworkState state)
        {
            if (State == state) return;
            State = state;
            if (!disposing) StateChanged?.Invoke(state);
        }

        private static byte[] FrameOutgoing(byte[] payload)
        {
            if (payload == null || payload.Length < 2) return Array.Empty<byte>();
            int bodyLength = payload.Length - 2;
            byte[] packet = new byte[payload.Length + 4];
            Buffer.BlockCopy(BitConverter.GetBytes(bodyLength), 0, packet, 0, 4);
            Buffer.BlockCopy(payload, 0, packet, 4, payload.Length);
            return packet;
        }

        private static byte[] FrameIncoming(ushort command, byte[] body)
        {
            body = body ?? Array.Empty<byte>();
            byte[] packet = new byte[body.Length + 6];
            Buffer.BlockCopy(BitConverter.GetBytes(body.Length), 0, packet, 0, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(command), 0, packet, 4, 2);
            Buffer.BlockCopy(body, 0, packet, 6, body.Length);
            return packet;
        }
    }
}
