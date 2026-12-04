
using System;
using System.Collections.Generic;

public class DiagnosticEngine
{
    private readonly Dictionary<string, DiagnosticEntry> activeDiagnostics =
        new Dictionary<string, DiagnosticEntry>();

    public event Action<DiagnosticEntry> OnDiagnosticDetected;
    public event Action<DiagnosticEntry> OnDiagnosticResolved;

    public IReadOnlyCollection<DiagnosticEntry> ActiveDiagnostics =>
        activeDiagnostics.Values;

    public float HighLatencyThreshold { get; set; } = 150f;

    public void CheckRtt(ulong clientId, float rtt)
    {
        string key = $"HighLatency_{clientId}";

        if (rtt > HighLatencyThreshold)
        {
            if (!activeDiagnostics.ContainsKey(key))
            {
                var diagnostic = new DiagnosticEntry(
                    "High Latency",
                    $"Client {clientId} has an RTT of {rtt:F0} ms. " +
                    $"Threshold: {HighLatencyThreshold:F0} ms.",
                    "Warning",
                    clientId
                );

                activeDiagnostics[key] = diagnostic;
                OnDiagnosticDetected?.Invoke(diagnostic);
            }
        }
        else
        {
            ResolveDiagnostic(key);
        }
    }

    public void ResolveDiagnostic(string key)
    {
        if (activeDiagnostics.TryGetValue(
            key, out DiagnosticEntry diagnostic))
        {
            activeDiagnostics.Remove(key);
            OnDiagnosticResolved?.Invoke(diagnostic);
        }
    }

    public void RemoveClientDiagnostics(ulong clientId)
    {
        string key = $"HighLatency_{clientId}";
        ResolveDiagnostic(key);
    }
}
