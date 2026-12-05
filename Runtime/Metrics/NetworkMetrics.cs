using System.Collections.Generic;

namespace HexBot
{
    public class NetworkMetrics
    {
        private const int MaxSamples = 60;

        private readonly Dictionary<ulong, List<LatencySample>>
            clientSamples = new Dictionary<ulong, List<LatencySample>>();

        private readonly Dictionary<ulong, LatencyStatistics>
            clientStatistics = new Dictionary<ulong, LatencyStatistics>();

        public void RecordRtt(ulong clientId, float rtt)
        {
            if (rtt <= 0)
                return;

            if (!clientSamples.ContainsKey(clientId))
            {
                clientSamples[clientId] = new List<LatencySample>();
                clientStatistics[clientId] = new LatencyStatistics();
            }

            List<LatencySample> samples = clientSamples[clientId];

            samples.Add(new LatencySample(rtt));

            if (samples.Count > MaxSamples)
            {
                samples.RemoveAt(0);
            }

            clientStatistics[clientId].Calculate(samples);
        }

        public LatencyStatistics GetStatistics(ulong clientId)
        {
            if (clientStatistics.TryGetValue(
                clientId, out LatencyStatistics statistics))
            {
                return statistics;
            }

            return null;
        }

        public void RemoveClient(ulong clientId)
        {
            clientSamples.Remove(clientId);
            clientStatistics.Remove(clientId);
        }

        public void Clear()
        {
            clientSamples.Clear();
            clientStatistics.Clear();
        }

        public float GetAverageRtt()
        {
            if (clientSamples.Count == 0)
                return 0f;

            float total = 0f;
            int count = 0;

            foreach (var client in clientSamples)
            {
                LatencyStatistics statistics = GetStatistics(client.Key);

                if (statistics != null)
                {
                    total += statistics.AverageRtt;
                    count++;
                }
            }

            return count > 0 ? total / count : 0f;
        }
    }
}