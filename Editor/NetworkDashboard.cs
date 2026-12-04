
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Unity.Netcode;
using HexBot.Metrics;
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

            float rtt = manager.Metrics.GetAverageRtt();

            averageRtt.text = rtt > 0
                ? $"{rtt:F0} ms"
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

            foreach (DiagnosticEntry diagnostic
                     in manager.Diagnostics.ActiveDiagnostics)
            {
                diagnosticMessages.Add(
                    $"[{diagnostic.Severity}] {diagnostic.Title} | " +
                    $"Client {diagnostic.ClientId} | " +
                    $"{diagnostic.Message}"
                );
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

