
using UnityEngine;
using Unity.Netcode;

//[RequireComponent(typeof(NetworkObject), typeof(NetworkManager))]

namespace HexBot.Metrics
{ 
    public class LatencyTracker : MonoBehaviour
    {
        private HexBotManager hexBotManager;
        private NetworkManager networkManager;

        private float updateInterval = 1f;
        private float timer;

        public void Initialize(HexBotManager manager)
        {
            hexBotManager = manager;
            networkManager = NetworkManager.Singleton;

            if (networkManager == null)
            {
                Debug.LogError("LatencyTracker: NetworkManager not found.");
                return;
            }
        }

        private void Update()
        {
            if (networkManager == null ||
                !networkManager.IsListening ||
                hexBotManager == null)
            {
                return;
            }

            timer += Time.deltaTime;

            if (timer >= updateInterval)
            {
                timer = 0f;
                UpdateAllClientRtt();
            }
        }

        private void UpdateAllClientRtt()
        {
            var transport = networkManager.NetworkConfig.NetworkTransport;

            if (transport == null)
                return;

            foreach (ulong clientId in networkManager.ConnectedClientsIds)
            {
                try
                {
                    ulong rtt = transport.GetCurrentRtt(clientId);

                    if (rtt > 0)
                    {
                        hexBotManager.Metrics.UpdateRtt(
                            clientId,
                            rtt
                        );

                        hexBotManager.Diagnostics.CheckRtt(
                            clientId,
                            rtt
                        );
                    }
                }
                catch (System.Exception exception)
                {
                    Debug.LogWarning(
                        $"Could not retrieve RTT for client {clientId}: " +
                        exception.Message
                    );
                }
            }
        }
    }
}
