using System;

namespace HexBot
{
    public class LatencySample
    {
        public float RttMs { get; private set; }
        public DateTime Timestamp { get; private set; }

        public LatencySample(float rttMs)
        {
            RttMs = rttMs;
            Timestamp = DateTime.Now;
        }
    }
}