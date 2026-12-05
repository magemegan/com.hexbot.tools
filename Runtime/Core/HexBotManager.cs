using UnityEngine;
using HexBot.Integration;
using HexBot.Core;

namespace HexBot
{
    [RequireComponent(typeof(LatencyTracker))]
    [RequireComponent(typeof(NGOConnectionMonitor))]
    public class HexBotManager : MonoBehaviour
    {
        public static HexBotManager Instance { get; private set; }

        public NetworkEventRecorder EventRecorder { get; private set; }
        public NetworkMetrics Metrics { get; private set; }
        public DiagnosticEngine Diagnostics { get; private set; }

        private LatencyTracker latencyTracker;
        private NGOConnectionMonitor connectionMonitor;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            EventRecorder = new NetworkEventRecorder();
            Metrics = new NetworkMetrics();
            Diagnostics = new DiagnosticEngine();

            latencyTracker = GetComponent<LatencyTracker>();
            connectionMonitor = GetComponent<NGOConnectionMonitor>();

            Diagnostics.OnDiagnosticDetected += HandleDiagnostic;
        }

        private void Start()
        {
            connectionMonitor.Initialize(this);
            latencyTracker.Initialize(this);
        }

        private void HandleDiagnostic(DiagnosticEntry entry)
        {
            Debug.LogWarning(
                $"HexBot Diagnostic: {entry.Title} - {entry.Message}"
            );

            // Keep your existing event-recording functionality here.
        }

        private void OnDestroy()
        {
            if (Diagnostics != null)
                Diagnostics.OnDiagnosticDetected -= HandleDiagnostic;

            if (Instance == this)
                Instance = null;
        }
    }
}