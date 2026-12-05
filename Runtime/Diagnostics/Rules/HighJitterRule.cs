namespace HexBot
{
    public class HighJitterRule : DiagnosticRule
    {
        private readonly float threshold;

        public HighJitterRule(float threshold = 35f)
        {
            this.threshold = threshold;
        }

        public override string RuleId => "HIGH_JITTER";

        public override string Title => "High Jitter";

        public override string Severity => "Warning";

        public override bool Evaluate(
            LatencyStatistics statistics)
        {
            return statistics.Jitter > threshold;
        }

        public override string GetMessage(
            LatencyStatistics statistics)
        {
            return $"RTT variation is {statistics.Jitter:F1} ms. " +
                   $"The configured threshold is {threshold:F1} ms.";
        }

        public override string GetRecommendation(
            LatencyStatistics statistics)
        {
            return "Investigate unstable network conditions, " +
                   "wireless interference, or fluctuating traffic.";
        }
    }
}