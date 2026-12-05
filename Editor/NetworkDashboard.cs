
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Unity.Netcode;
using HexBot;
using HexBot.Core;
using HexBotNetworkEvent = HexBot.Core.NetworkEvent;

namespace HexBot.Editor
{
    public class NetworkDashboard
    {
        private Label connectionStatus;
        private Label clientCount;
        private Label averageRtt;

        private ListView eventList;
        private ListView diagnosticList;

        private List<string> eventMessages = new List<string>();
        private List<string> diagnosticMessages = new List<string>();

        private NetworkGraphEditor networkGraph;

        public NetworkDashboard(VisualElement root)
        {
            connectionStatus =
                root.Q<Label>("connection-status");

            clientCount =
                root.Q<Label>("client-count");

            averageRtt =
                root.Q<Label>("average-rtt");

            eventList =
                root.Q<ListView>("event-list");

            diagnosticList =
                root.Q<ListView>("diagnostic-list");

            VisualElement topologyContainer =
            root.Q<VisualElement>("topology-container");

            if (topologyContainer != null)
            {
                networkGraph = new NetworkGraphEditor();
                topologyContainer.Add(networkGraph);
            }
            else
            {
                Debug.LogError("HexBot: Topology container not found in UXML!");
            }

            SetupLists();
        }

        private void SetupLists()
        {
            eventList.makeItem = () => new Label();

            eventList.bindItem = (element, index) =>
            {
                ((Label)element).text = eventMessages[index];
            };

            eventList.itemsSource = eventMessages;

            diagnosticList.makeItem = () => new Label();

            diagnosticList.bindItem = (element, index) =>
            {
                ((Label)element).text = diagnosticMessages[index];
            };

            diagnosticList.itemsSource = diagnosticMessages;
        }

        public void Refresh(HexBotManager manager)
        {
            if (manager == null)
            {
                ShowDisconnected();
                return;
            }

            if (networkGraph != null)
{
                networkGraph.Refresh(NetworkManager.Singleton);
        }

            NetworkManager ngoManager = NetworkManager.Singleton;

            if (ngoManager == null)
            {
                ShowDisconnected();
                return;
            }

            connectionStatus.text = ngoManager.IsListening
                ? "Network Session Active"
                : "NetworkManager Found - No Active Session";

            clientCount.text =
                ngoManager.IsListening
                    ? ngoManager.ConnectedClientsIds.Count.ToString()
                    : "0";

            float totalRtt = 0f;
            int clientCountWithRtt = 0;

            foreach (ulong clientId in ngoManager.ConnectedClientsIds)
            {
                // Don't include the host's local client
                if (clientId == ngoManager.LocalClientId)
                    continue;

                LatencyStatistics statistics =
                    manager.Metrics.GetStatistics(clientId);

                if (statistics != null && statistics.SampleCount > 0)
                {
                    totalRtt += statistics.AverageRtt;
                    clientCountWithRtt++;
                }
            }

            float calculatedAverageRtt = clientCountWithRtt > 0
                ? totalRtt / clientCountWithRtt
                : 0f;

            averageRtt.text = calculatedAverageRtt > 0
                ? $"{calculatedAverageRtt:F1} ms"
                : "-- ms";

            UpdateEvents(manager);
            UpdateDiagnostics(manager);
        }

        private void UpdateEvents(HexBotManager manager)
        {
            eventMessages.Clear();

            foreach (HexBotNetworkEvent networkEvent in manager.EventRecorder.Events)
            {
                eventMessages.Add(
                    $"{networkEvent.Timestamp:HH:mm:ss} | " +
                    $"Client {networkEvent.ClientId} | " +
                    $"{networkEvent.Message}"
                );
            }

            eventList.RefreshItems();
        }

        private void UpdateDiagnostics(HexBotManager manager)
        {
            diagnosticMessages.Clear();

            foreach (DiagnosticEntry diagnostic in manager.Diagnostics.DiagnosticHistory)
                {
                    string status = diagnostic.IsResolved
                        ? "Resolved"
                        : "Active";

                    string message =
                        $"{diagnostic.Timestamp:HH:mm:ss} | " +
                        $"{diagnostic.Title} | " +
                        $"Client {diagnostic.ClientId} | " +
                        $"{diagnostic.Severity} | " +
                        $"{status}\n" +
                        $"{diagnostic.Message}\n" +
                        $"Recommendation: {diagnostic.Recommendation}";

                    diagnosticMessages.Add(message);
                }
            diagnosticList.RefreshItems();
        }

        public void ShowDisconnected()
        {
            connectionStatus.text = "NetworkManager Not Found";
            clientCount.text = "0";
            averageRtt.text = "-- ms";
        }
    }
}

