namespace HexBot
{
    public abstract class DiagnosticRule
    {
        public abstract string RuleId { get; }
        public abstract string Title { get; }
        public abstract string Severity { get; }

        public abstract bool Evaluate(
            LatencyStatistics statistics);

        public abstract string GetMessage(
            LatencyStatistics statistics);

        public abstract string GetRecommendation(
            LatencyStatistics statistics);
    }
}