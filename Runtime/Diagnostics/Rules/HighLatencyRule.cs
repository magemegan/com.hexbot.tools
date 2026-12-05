namespace HexBot
{
    public class HighLatencyRule : DiagnosticRule
    {
        private readonly float threshold;

        public HighLatencyRule(float threshold = 150f)
        {
            this.threshold = threshold;
        }

        public override string RuleId => "HIGH_LATENCY";

        public override string Title => "High Latency";

        public override string Severity => "Warning";

        public override bool Evaluate(
            LatencyStatistics statistics)
        {
            return statistics.AverageRtt > threshold;
        }

        public override string GetMessage(
            LatencyStatistics statistics)
        {
            return $"Average RTT is {statistics.AverageRtt:F1} ms. " +
                   $"The configured threshold is {threshold:F1} ms.";
        }

        public override string GetRecommendation(
            LatencyStatistics statistics)
        {
            return "Compare RTT across clients and investigate " +
                   "network congestion, connection routing, or server load.";
        }
    }
}