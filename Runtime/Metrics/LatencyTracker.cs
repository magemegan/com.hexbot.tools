using HexBot;
using Unity.Netcode;
using UnityEngine;

namespace HexBot.Metrics
{
    public class LatencyTracker : MonoBehaviour
    {
        private NetworkManager networkManager;
        private HexBotManager hexBotManager;

        private float updateInterval = 1f;
        private float timer;

        private void Update()
        {
            if (networkManager == null ||
                !networkManager.IsListening)
                return;

            timer += Time.deltaTime;

            if (timer < updateInterval)
                return;

            timer = 0f;

            foreach (ulong clientId in networkManager.ConnectedClientsIds)
            {
                UpdateClientRtt(clientId);

                float rtt = hexBotManager.Metrics.GetRtt(clientId);

                hexBotManager.Diagnostics.CheckRtt(clientId, rtt);
            }
        }

        public void Initialize(HexBotManager manager)
        {
            hexBotManager = manager;
            networkManager = NetworkManager.Singleton;
        }

        public void UpdateClientRtt(ulong clientId)
        {
            if (networkManager == null ||
                networkManager.NetworkConfig.NetworkTransport == null)
                return;

            ulong rtt =
                networkManager.NetworkConfig.NetworkTransport
                    .GetCurrentRtt(clientId);

            hexBotManager.Metrics.UpdateRtt(
                clientId,
                rtt
            );
        }
    }
}
