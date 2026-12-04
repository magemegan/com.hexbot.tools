using HexBot.Core;

namespace HexBot.Integration
{
    public static class NGOEventTracker
    {
        public static void RecordCustomEvent(
            ulong clientId,
            string message)
        {
            if (HexBotManager.Instance == null)
                return;

            HexBotManager.Instance.EventRecorder.RecordEvent(
                NetworkEventType.Custom,
                clientId,
                message
            );
        }
    }
}
