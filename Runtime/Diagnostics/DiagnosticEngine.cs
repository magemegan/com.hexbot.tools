using System;
using System.Collections.Generic;

namespace HexBot.Diagnostics
{
    public class DiagnosticEngine
    {
        private readonly List<DiagnosticRule> rules =
            new List<DiagnosticRule>();

        public event Action<DiagnosticRule, ulong>
            OnDiagnosticDetected;

        public DiagnosticEngine()
        {
            rules.Add(new DiagnosticRule(
                "High Latency",
                "The client's round-trip time is above the configured limit.",
                150f,
                DiagnosticSeverity.Warning
            ));
        }

        public void CheckRtt(ulong clientId, float rtt)
        {
            foreach (DiagnosticRule rule in rules)
            {
                if (rule.RuleName == "High Latency" &&
                    rtt > rule.Threshold)
                {
                    OnDiagnosticDetected?.Invoke(rule, clientId);
                }
            }
        }
    }
}
