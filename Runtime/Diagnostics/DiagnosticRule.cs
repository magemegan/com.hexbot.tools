namespace HexBot.Diagnostics
{
    public enum DiagnosticSeverity
    {
        Info,
        Warning,
        Critical
    }

    public class DiagnosticRule
    {
        public string RuleName { get; }
        public string Description { get; }
        public float Threshold { get; }
        public DiagnosticSeverity Severity { get; }

        public DiagnosticRule(
            string name,
            string description,
            float threshold,
            DiagnosticSeverity severity)
        {
            RuleName = name;
            Description = description;
            Threshold = threshold;
            Severity = severity;
        }
    }
}
