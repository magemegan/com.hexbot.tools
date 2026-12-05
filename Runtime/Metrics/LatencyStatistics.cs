using System.Collections.Generic;
using System.Linq;

namespace HexBot
{
    public class LatencyStatistics
    {
        public float CurrentRtt { get; private set; }
        public float AverageRtt { get; private set; }
        public float MinimumRtt { get; private set; }
        public float MaximumRtt { get; private set; }
        public float Jitter { get; private set; }

        public int SampleCount { get; private set; }

        public void Calculate(List<LatencySample> samples)
        {
            if (samples == null || samples.Count == 0)
                return;

            List<float> values =
                samples.Select(sample => sample.RttMs).ToList();

            CurrentRtt = values[values.Count - 1];
            AverageRtt = values.Average();
            MinimumRtt = values.Min();
            MaximumRtt = values.Max();

            SampleCount = values.Count;

            CalculateJitter(values);
        }

        private void CalculateJitter(List<float> values)
        {
            if (values.Count < 2)
            {
                Jitter = 0f;
                return;
            }

            float totalDifference = 0f;

            for (int i = 1; i < values.Count; i++)
            {
                totalDifference +=
                    System.Math.Abs(values[i] - values[i - 1]);
            }

            Jitter = totalDifference / (values.Count - 1);
        }
    }
}