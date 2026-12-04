using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using HexBot.Core;
using HexBot.Metrics;

namespace HexBot.Editor
{
    public class HexBotWindow : EditorWindow
    {
        private Label statusLabel;
        private Label clientCountLabel;
        private Label averageRttLabel;

        private ListView eventList;
        private ListView diagnosticList;

        private List<NetworkEvent> events =
            new List<NetworkEvent>();

        private List<NetworkEvent> diagnostics =
            new List<NetworkEvent>();

        private double nextRefresh;

        [MenuItem("Window/HexBot Tools/Dashboard")]
        public static void ShowWindow()
        {
            HexBotWindow window =
                GetWindow<HexBotWindow>();

            window.titleContent = new GUIContent("HexBot");
        }

        public void CreateGUI()
        {
            string packagePath = "Packages/com.hexbot.tools/Editor/";

            VisualTreeAsset layout =
                AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
                    packagePath + "HexBotWindow.uxml"
                );

            StyleSheet styles =
                AssetDatabase.LoadAssetAtPath<StyleSheet>(
                    packagePath + "HexBotWindow.uss"
                );

            if (layout == null || styles == null)
            {
                rootVisualElement.Add(
                    new Label("Could not load HexBot UI files.")
                );
                return;
            }

            layout.CloneTree(rootVisualElement);
            rootVisualElement.styleSheets.Add(styles);

            statusLabel =
                rootVisualElement.Q<Label>("connection-status");

            clientCountLabel =
                rootVisualElement.Q<Label>("client-count");

            averageRttLabel =
                rootVisualElement.Q<Label>("average-rtt");

            eventList =
                rootVisualElement.Q<ListView>("event-list");

            diagnosticList =
                rootVisualElement.Q<ListView>("diagnostic-list");

            ConfigureLists();

            EditorApplication.update += RefreshDashboard;
        }

        private void ConfigureLists()
        {
            eventList.makeItem = () => new Label();

            eventList.bindItem = (element, index) =>
            {
                NetworkEvent networkEvent = events[index];

                ((Label)element).text =
                    $"{networkEvent.Timestamp:HH:mm:ss} | " +
                    $"Client {networkEvent.ClientId} | " +
                    networkEvent.Message;
            };

            diagnosticList.makeItem = () => new Label();

            diagnosticList.bindItem = (element, index) =>
            {
                NetworkEvent networkEvent = diagnostics[index];

                ((Label)element).text =
                    $"{networkEvent.Timestamp:HH:mm:ss} | " +
                    networkEvent.Message;
            };
        }

        private void RefreshDashboard()
        {
            if (EditorApplication.timeSinceStartup < nextRefresh)
                return;

            nextRefresh = EditorApplication.timeSinceStartup + 1.0;

            HexBotManager manager = Object.FindFirstObjectByType<HexBotManager>();

            if (manager == null)
            {
                statusLabel.text = "HexBot Manager not found";
                clientCountLabel.text = "0";
                averageRttLabel.text = "-- ms";

                events.Clear();
                diagnostics.Clear();

                eventList.Rebuild();
                diagnosticList.Rebuild();
                return;
            }

            UpdateConnectionInfo();
            UpdateEvents(manager);
            UpdateMetrics(manager);
        }

        private void UpdateConnectionInfo()
        {
            if (Unity.Netcode.NetworkManager.Singleton == null)
            {
                statusLabel.text = "NetworkManager not found";
                return;
            }

            var networkManager =
                Unity.Netcode.NetworkManager.Singleton;

            if (!networkManager.IsListening)
            {
                statusLabel.text = "Not Connected";
                return;
            }

            if (networkManager.IsHost)
                statusLabel.text = "Host Running";
            else if (networkManager.IsServer)
                statusLabel.text = "Server Running";
            else if (networkManager.IsClient)
                statusLabel.text = "Client Connected";

            clientCountLabel.text =
                networkManager.ConnectedClientsIds.Count.ToString();
        }

        private void UpdateEvents(HexBotManager manager)
        {
            events.Clear();
            diagnostics.Clear();

            foreach (NetworkEvent networkEvent
                     in manager.EventRecorder.Events)
            {
                events.Add(networkEvent);

                if (networkEvent.EventType ==
                    NetworkEventType.HighLatency)
                {
                    diagnostics.Add(networkEvent);
                }
            }

            eventList.Rebuild();
            diagnosticList.Rebuild();
        }

        private void UpdateMetrics(HexBotManager manager)
        {
            float totalRtt = 0f;
            int count = 0;

            foreach (KeyValuePair<ulong, float> entry
                     in manager.Metrics.ClientRtt)
            {
                if (entry.Value < 0)
                    continue;

                totalRtt += entry.Value;
                count++;
            }

            if (count == 0)
            {
                averageRttLabel.text = "-- ms";
                return;
            }

            float averageRtt = totalRtt / count;

            averageRttLabel.text =
                averageRtt.ToString("F1") + " ms";
        }

        private void OnDisable()
        {
            EditorApplication.update -= RefreshDashboard;
        }
    }
}
