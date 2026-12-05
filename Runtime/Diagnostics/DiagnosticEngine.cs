using System;
using System.Collections.Generic;

namespace HexBot
{
    public class DiagnosticEngine
    {
        private readonly List<DiagnosticRule> rules =
            new List<DiagnosticRule>();

        private readonly Dictionary<string, DiagnosticEntry>
            activeDiagnostics =
                new Dictionary<string, DiagnosticEntry>();

        private readonly List<DiagnosticEntry> diagnosticHistory =
            new List<DiagnosticEntry>();

        public event Action<DiagnosticEntry> OnDiagnosticDetected;
        public event Action<DiagnosticEntry> OnDiagnosticResolved;

        public IReadOnlyCollection<DiagnosticEntry> ActiveDiagnostics =>
            activeDiagnostics.Values;

        public IReadOnlyList<DiagnosticEntry> DiagnosticHistory =>
            diagnosticHistory;

        public DiagnosticEngine()
        {
            RegisterRule(new HighLatencyRule(150f));
            RegisterRule(new HighJitterRule(35f));
            RegisterRule(new LatencySpikeRule(100f, 1.5f));
        }

        public void RegisterRule(DiagnosticRule rule)
        {
            if (rule == null)
                return;

            rules.Add(rule);
        }

        public void Evaluate(
            ulong clientId,
            LatencyStatistics statistics)
        {
            if (statistics == null || statistics.SampleCount < 2)
                return;

            foreach (DiagnosticRule rule in rules)
            {
                string key = $"{rule.RuleId}_{clientId}";

                bool problemDetected = rule.Evaluate(statistics);

                if (problemDetected)
                {
                    if (!activeDiagnostics.ContainsKey(key))
                    {
                        DiagnosticEntry entry = new DiagnosticEntry(
                            rule.RuleId,
                            rule.Title,
                            rule.GetMessage(statistics),
                            rule.Severity,
                            rule.GetRecommendation(statistics),
                            clientId
                        );

                        activeDiagnostics.Add(key, entry);
                        diagnosticHistory.Add(entry);

                        OnDiagnosticDetected?.Invoke(entry);
                    }
                }
                else
                {
                    ResolveDiagnostic(key);
                }
            }
        }

        private void ResolveDiagnostic(string key)
        {
            if (activeDiagnostics.TryGetValue(
                key, out DiagnosticEntry entry))
            {
                entry.Resolve();

                activeDiagnostics.Remove(key);

                OnDiagnosticResolved?.Invoke(entry);
            }
        }

        public void RemoveClientDiagnostics(ulong clientId)
        {
            List<string> keysToResolve = new List<string>();

            foreach (var item in activeDiagnostics)
            {
                if (item.Value.ClientId == clientId)
                    keysToResolve.Add(item.Key);
            }

            foreach (string key in keysToResolve)
            {
                ResolveDiagnostic(key);
            }
        }

        public void ClearHistory()
        {
            diagnosticHistory.Clear();
        }
    }
}