
using System.Collections.Generic;
using UnityEngine.UIElements;
using HexBot.Core;

namespace HexBot.Editor
{
    public class NetworkLogPanel
    {
        private ListView eventList;

        private List<NetworkEvent> events =
            new List<NetworkEvent>();

        public NetworkLogPanel(VisualElement root)
        {
            eventList = root.Q<ListView>("event-list");

            if (eventList == null)
            {
                UnityEngine.Debug.LogError(
                    "HexBot: Event list not found in UXML."
                );
                return;
            }

            ConfigureList();
        }

        private void ConfigureList()
        {
            eventList.makeItem = () =>
                new Label();

            eventList.bindItem = (element, index) =>
            {
                NetworkEvent networkEvent = events[index];

                ((Label)element).text =
                    $"{networkEvent.Timestamp:HH:mm:ss} | " +
                    $"Client {networkEvent.ClientId} | " +
                    networkEvent.Message;
            };

            eventList.itemsSource = events;
        }

        public void UpdateEvents(
            IReadOnlyList<NetworkEvent> newEvents)
        {
            events.Clear();
            events.AddRange(newEvents);

            eventList?.RefreshItems();
        }

        public void ClearEvents()
        {
            events.Clear();
            eventList?.RefreshItems();
        }
    }
}
