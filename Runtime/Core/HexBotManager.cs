using UnityEngine;
using HexBot.Core;
using HexBot.Integration;
using HexBot.Metrics;
using HexBot.Diagnostics;

namespace HexBot
{
    [RequireComponent(typeof(NGOConnectionMonitor))]
    [RequireComponent(typeof(LatencyTracker))]
    public class HexBotManager : MonoBehaviour
    {
        public static HexBotManager Instance { get; private set; }

        public NetworkEventRecorder EventRecorder { get; private set; }
        public NetworkMetrics Metrics { get; private set; }
        public DiagnosticEngine Diagnostics { get; private set; }

        private NGOConnectionMonitor connectionMonitor;
        private LatencyTracker latencyTracker;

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
            connectionMonitor = GetComponent<NGOConnectionMonitor>();

            latencyTracker = GetComponent<LatencyTracker>();


            Diagnostics.OnDiagnosticDetected += HandleDiagnostic;
        }

        private void Start()
        {
            latencyTracker.Initialize(this);
            connectionMonitor.Initialize(this);
        }

        private void HandleDiagnostic(DiagnosticEntry entry)
        {
            EventRecorder.RecordEvent(
                NetworkEventType.HighLatency,
                entry.ClientId,
                entry.Message
            );
        }

        private void OnDestroy()
        {
            if (Diagnostics != null)
                Diagnostics.OnDiagnosticDetected -= HandleDiagnostic;

            if (connectionMonitor != null)
                connectionMonitor.Shutdown();

            if (Instance == this)
                Instance = null;
        }
    }
}
