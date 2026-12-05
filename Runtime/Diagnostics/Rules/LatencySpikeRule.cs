namespace HexBot
{
    public class LatencySpikeRule : DiagnosticRule
    {
        private readonly float minimumIncreaseMs;
        private readonly float increaseMultiplier;

        public LatencySpikeRule(
            float minimumIncreaseMs = 100f,
            float increaseMultiplier = 1.5f)
        {
            this.minimumIncreaseMs = minimumIncreaseMs;
            this.increaseMultiplier = increaseMultiplier;
        }

        public override string RuleId => "LATENCY_SPIKE";

        public override string Title => "Latency Spike";

        public override string Severity => "Warning";

        public override bool Evaluate(
            LatencyStatistics statistics)
        {
            if (statistics.SampleCount < 5)
                return false;

            float requiredIncrease = System.Math.Max(
                minimumIncreaseMs,
                statistics.AverageRtt * (increaseMultiplier - 1f)
            );

            return statistics.CurrentRtt >
                   statistics.AverageRtt + requiredIncrease;
        }

        public override string GetMessage(
            LatencyStatistics statistics)
        {
            return $"Current RTT is {statistics.CurrentRtt:F1} ms, " +
                   $"significantly higher than the average of " +
                   $"{statistics.AverageRtt:F1} ms.";
        }

        public override string GetRecommendation(
            LatencyStatistics statistics)
        {
            return "Inspect recent network traffic and determine " +
                   "whether the spike affects one client or multiple clients.";
        }
    }
}