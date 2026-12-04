
using System;

public class DiagnosticEntry
{
    public string Title { get; }
    public string Message { get; }
    public string Severity { get; }
    public ulong ClientId { get; }
    public DateTime Timestamp { get; }

    public DiagnosticEntry(
        string title,
        string message,
        string severity,
        ulong clientId)
    {
        Title = title;
        Message = message;
        Severity = severity;
        ClientId = clientId;
        Timestamp = DateTime.Now;
    }
}
