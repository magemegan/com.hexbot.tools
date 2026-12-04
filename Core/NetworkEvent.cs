using System;

namespace HexBot.Core
{
    public enum NetworkEventType
    {
        ClientConnected,
        ClientDisconnected,
        HighLatency,
        HighPacketLoss,
        Custom
    }

    [Serializable]
    public class NetworkEvent
    {
        public NetworkEventType EventType { get; }
        public ulong ClientId { get; }
        public string Message { get; }
        public DateTime Timestamp { get; }

        public NetworkEvent(
            NetworkEventType eventType,
            ulong clientId,
            string message)
        {
            EventType = eventType;
            ClientId = clientId;
            Message = message;
            Timestamp = DateTime.Now;
        }
    }
}
