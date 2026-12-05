using UnityEngine;
using Unity.Netcode;

namespace HexBot
{
    public class LatencyTracker : MonoBehaviour
    {
        private HexBotManager hexBotManager;
        private NetworkManager networkManager;

        [SerializeField]
        private float updateInterval = 1f;

        private float timer;

        public void Initialize(HexBotManager manager)
        {
            hexBotManager = manager;
            networkManager = NetworkManager.Singleton;

            if (networkManager == null)
            {
                Debug.LogError(
                    "HexBot: NetworkManager is null during LatencyTracker initialization."
                );
            }
        }

        private void Update()
        {
            // Try again if the NetworkManager wasn't available
            // when Initialize was first called.
            if (networkManager == null)
            {
                networkManager = NetworkManager.Singleton;
                if (networkManager == null)
                    return;
            }

            if (hexBotManager == null ||
                !networkManager.IsListening)
                return;

            timer += Time.deltaTime;

            if (timer >= updateInterval)
            {
                timer = 0f;
                UpdateClientMeasurements();
            }
        }

        private void UpdateClientMeasurements()
        {
            var transport =
                networkManager.NetworkConfig.NetworkTransport;

            if (transport == null)
                return;

            foreach (ulong clientId in networkManager.ConnectedClientsIds)
            {
                // Do not treat the Host's local client as a remote RTT.
                if (networkManager.IsHost &&
                    clientId == networkManager.LocalClientId)
                    continue;

                try
                {
                    ulong measuredRtt =
                        transport.GetCurrentRtt(clientId);

                    if (measuredRtt == 0)
                        continue;

                    float rtt = measuredRtt;

                    hexBotManager.Metrics.RecordRtt(
                        clientId, rtt
                    );

                    LatencyStatistics statistics =
                        hexBotManager.Metrics.GetStatistics(clientId);

                    if (statistics != null)
                    {
                        Debug.Log(
                            $"Client {clientId} | " +
                            $"Current: {statistics.CurrentRtt:F1} ms | " +
                            $"Average: {statistics.AverageRtt:F1} ms | " +
                            $"Min: {statistics.MinimumRtt:F1} ms | " +
                            $"Max: {statistics.MaximumRtt:F1} ms | " +
                            $"Jitter: {statistics.Jitter:F1} ms"
                        );

                        // Evaluate diagnostic rules using these statistics
                        hexBotManager.Diagnostics.Evaluate(clientId, statistics);
                    }
                }
                catch (System.Exception exception)
                {
                    Debug.LogWarning(
                        $"HexBot RTT measurement failed for client " +
                        $"{clientId}: {exception.Message}"
                    );
                }
            }
        }
    }
}