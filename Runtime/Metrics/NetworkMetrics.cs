
using System.Collections.Generic;
using System.Linq;
namespace HexBot.Metrics
{
    public class NetworkMetrics
    {
        private readonly Dictionary<ulong, float> clientRtt =
            new Dictionary<ulong, float>();

        public IReadOnlyDictionary<ulong, float> ClientRtt => clientRtt;

        public void UpdateRtt(ulong clientId, float rtt)
        {
            clientRtt[clientId] = rtt;
        }

        public float GetRtt(ulong clientId)
        {
            return clientRtt.TryGetValue(clientId, out float rtt)
                ? rtt
                : 0f;
        }

        public float GetAverageRtt()
        {
            if (clientRtt.Count == 0)
                return 0f;

            return clientRtt.Values.Average();
        }

        public void RemoveClient(ulong clientId)
        {
            clientRtt.Remove(clientId);
        }

        public void Clear()
        {
            clientRtt.Clear();
        }
    }
}