using Unity.Netcode;
using UnityEngine;
using HexBot.Core;

namespace HexBot.Integration
{
    public class NGOConnectionMonitor : MonoBehaviour
    {
        private NetworkManager networkManager;
        private HexBotManager hexBotManager;

        private bool isInitialized;

        public void Initialize(HexBotManager manager)
        {
            hexBotManager = manager;
            networkManager = NetworkManager.Singleton;

            Debug.Log("Searching for NGO NetworkManager...");

            networkManager = NetworkManager.Singleton;

            if (networkManager == null)
            {
                Debug.LogError("NetworkManager.Singleton is NULL!");
                return;
            }

            Debug.Log("NGO NetworkManager successfully found!");

            if (networkManager == null)
            {
                Debug.LogError(
                    "HexBot Tools: NGO NetworkManager not found."
                );
                return;
            }

            networkManager.OnClientConnectedCallback +=
                HandleClientConnected;

            networkManager.OnClientDisconnectCallback +=
                HandleClientDisconnected;

            isInitialized = true;
        }

        private void HandleClientConnected(ulong clientId)
        {
            Debug.Log($"HexBot detected client connection: {clientId}");

            hexBotManager.EventRecorder.RecordEvent(
                NetworkEventType.ClientConnected,
                clientId,
                $"Client {clientId} connected."
            );
        }

        private void HandleClientDisconnected(ulong clientId)
        {
            Debug.Log($"HexBot detected client connection: {clientId}");

            hexBotManager.Metrics.RemoveClient(clientId);

            hexBotManager.EventRecorder.RecordEvent(
                NetworkEventType.ClientDisconnected,
                clientId,
                $"Client {clientId} disconnected."
            );
        }

        public void Shutdown()
        {
            if (!isInitialized || networkManager == null)
                return;

            networkManager.OnClientConnectedCallback -=
                HandleClientConnected;

            networkManager.OnClientDisconnectCallback -=
                HandleClientDisconnected;

            isInitialized = false;
        }


        private void OnClientConnected(ulong clientId)
        {
            hexBotManager.EventRecorder.RecordEvent(
                NetworkEventType.ClientConnected,
                clientId,
                $"Client {clientId} connected."
            );
        }

        private void OnClientDisconnected(ulong clientId)
        {
            hexBotManager.EventRecorder.RecordEvent(
                NetworkEventType.ClientDisconnected,
                clientId,
                $"Client {clientId} disconnected."
            );

            hexBotManager.Metrics.RemoveClient(clientId);
            hexBotManager.Diagnostics.RemoveClientDiagnostics(clientId);
        }

    }
}
