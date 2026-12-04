using System.Collections.Generic;

namespace HexBot.Metrics
{
    public class NetworkMetrics
    {
        private readonly Dictionary<ulong, float> clientRtt =
            new Dictionary<ulong, float>();

        public void UpdateRtt(ulong clientId, float rtt)
        {
            clientRtt[clientId] = rtt;
        }

        public float GetRtt(ulong clientId)
        {
            if (clientRtt.TryGetValue(clientId, out float rtt))
                return rtt;

            return -1f;
        }

        public IReadOnlyDictionary<ulong, float> ClientRtt =>
            clientRtt;

        public void RemoveClient(ulong clientId)
        {
            clientRtt.Remove(clientId);
        }
    }
}
