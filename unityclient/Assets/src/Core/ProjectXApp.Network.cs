using System;
using System.Threading;
using ProjectX.Diagnostics;
using ProjectX.Network;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
        // Retained signatures for the historical automation bridge.
        public void Reconnect() => ReturnToLogin();

        public void Send(LegacyTcpMessage message)
        {
            try
            {
                if (message.OutgoingCommand == 88) gameNoticeRequested = true;
                services.ProtocolRegistry.TrackSend(message.OutgoingCommand);
                services.Network.Send(message);
            }
            catch (Exception exception)
            {
                ClientLog.Error("SinglePlayer", "Protocol send failed", exception.Message);
            }
        }

        public void SendUntracked(LegacyTcpMessage message)
        {
            try
            {
                ClientLog.Info("Protocol", "SEND optional HUD state",
                    $"cmd={message.OutgoingCommand} untracked");
                services.Network.Send(message);
            }
            catch (Exception exception)
            {
                ClientLog.Error("SinglePlayer", "Optional protocol send failed", exception.Message);
            }
        }
    }
}
