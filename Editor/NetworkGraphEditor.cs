using UnityEngine;
using UnityEngine.UIElements;
using Unity.Netcode;
using System;

namespace HexBot.Editor
{
    public class NetworkGraphEditor : VisualElement
    {
        private VisualElement hostCard;
        private VisualElement clientsContainer;
        private Label statusLabel;

        public NetworkGraphEditor()
        {
            style.flexGrow = 1;
            style.paddingTop = 10;
            style.paddingBottom = 15;
            style.paddingLeft = 10;
            style.paddingRight = 10;

            // Host card
            hostCard = CreateCard(
                "Host",
                "Server",
                "Waiting for connection",
                new Color(0.15f, 0.35f, 0.25f)
            );

            hostCard.style.alignSelf = Align.Center;
            hostCard.style.width = 220;

            Add(hostCard);

            // Connection line
            VisualElement connector = new VisualElement();
            connector.style.width = 2;
            connector.style.height = 30;
            connector.style.backgroundColor = Color.gray;
            connector.style.alignSelf = Align.Center;

            Add(connector);

            // Client cards
            clientsContainer = new VisualElement();
            clientsContainer.style.flexDirection = FlexDirection.Row;
            clientsContainer.style.flexWrap = Wrap.Wrap;
            clientsContainer.style.justifyContent = Justify.Center;
            clientsContainer.style.alignItems = Align.Center;

            Add(clientsContainer);

            statusLabel = new Label("Waiting for NetworkManager...");
            statusLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            statusLabel.style.marginTop = 12;

            Add(statusLabel);
        }

        private VisualElement CreateCard(
            string title,
            string subtitle,
            string details,
            Color backgroundColor)
        {
            VisualElement card = new VisualElement();

            card.style.backgroundColor = backgroundColor;
            card.style.borderTopLeftRadius = 8;
            card.style.borderTopRightRadius = 8;
            card.style.borderBottomLeftRadius = 8;
            card.style.borderBottomRightRadius = 8;

            card.style.paddingTop = 12;
            card.style.paddingBottom = 12;
            card.style.paddingLeft = 15;
            card.style.paddingRight = 15;

            card.style.marginLeft = 8;
            card.style.marginRight = 8;
            card.style.marginTop = 8;
            card.style.marginBottom = 8;

            Label titleLabel = new Label(title);
            titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            titleLabel.style.fontSize = 16;

            Label subtitleLabel = new Label(subtitle);
            subtitleLabel.style.fontSize = 12;

            Label detailsLabel = new Label(details);
            detailsLabel.style.fontSize = 12;

            card.Add(titleLabel);
            card.Add(subtitleLabel);
            card.Add(detailsLabel);

            return card;
        }

        public void Refresh(NetworkManager manager)
        {
            clientsContainer.Clear();

            if (manager == null || !manager.IsListening)
            {
                statusLabel.text = "No active network session";
                return;
            }

            if (!manager.IsServer)
            {
                statusLabel.text =
                    "Client view: server topology is available from the server.";
                return;
            }

            hostCard.Clear();

            hostCard.Add(new Label(
                manager.IsHost ? "Host" : "Dedicated Server"
            ));

            hostCard.Add(new Label("Network Server"));

            hostCard.Add(new Label("Connected"));

            int displayedClients = 0;

            foreach (ulong clientId in manager.ConnectedClientsIds)
            {
                // The Host's local client is already represented by the Host card.
                if (manager.IsHost && clientId == manager.LocalClientId)
                    continue;

                ulong rtt = 0;

                try
                {
                    rtt = manager.NetworkConfig.NetworkTransport
                        .GetCurrentRtt(clientId);
                }
                catch (Exception exception)
                {
                    Debug.LogWarning(
                        $"HexBot could not retrieve RTT for client {clientId}: {exception.Message}"
                    );
                }

                string rttText = rtt > 0
                    ? $"{rtt} ms"
                    : "Measuring...";

                VisualElement clientCard = CreateCard(
                    $"Client {clientId}",
                    "Connected",
                    $"RTT: {rttText}",
                    new Color(0.16f, 0.23f, 0.36f)
                );

                clientsContainer.Add(clientCard);
                displayedClients++;
            }

            statusLabel.text =
                $"Connected remote clients: {displayedClients}";
        }
    }
}