using System;

namespace HexBot
{
    public class DiagnosticEntry
    {
        public string RuleId { get; private set; }
        public string Title { get; private set; }
        public string Message { get; private set; }
        public string Severity { get; private set; }
        public string Recommendation { get; private set; }

        public ulong ClientId { get; private set; }

        public DateTime Timestamp { get; private set; }

        public bool IsResolved { get; private set; }

        public DateTime? ResolvedAt { get; private set; }

        public DiagnosticEntry(
            string ruleId,
            string title,
            string message,
            string severity,
            string recommendation,
            ulong clientId)
        {
            RuleId = ruleId;
            Title = title;
            Message = message;
            Severity = severity;
            Recommendation = recommendation;

            ClientId = clientId;
            Timestamp = DateTime.Now;

            IsResolved = false;
        }

        public void Resolve()
        {
            if (IsResolved)
                return;

            IsResolved = true;
            ResolvedAt = DateTime.Now;
        }
    }
}