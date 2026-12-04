using System;
using System.Collections.Generic;

namespace HexBot.Core
{
    public class NetworkEventRecorder
    {
        private readonly List<NetworkEvent> events =
            new List<NetworkEvent>();

        public IReadOnlyList<NetworkEvent> Events => events;

        public event Action<NetworkEvent> OnEventRecorded;

        public void RecordEvent(
            NetworkEventType eventType,
            ulong clientId,
            string message)
        {
            NetworkEvent newEvent = new NetworkEvent(
                eventType,
                clientId,
                message
            );

            events.Add(newEvent);
            OnEventRecorded?.Invoke(newEvent);
        }

        public void ClearEvents()
        {
            events.Clear();
        }
    }
}
