using System;

namespace IronOdyssey.Data
{
    [Serializable]
    public class GameStateData
    {
        public double credits = 50;
        public double lifetimeCredits = 0;

        public int workerLevel = 1;
        public int liftLevel = 1;
        public int beltLevel = 1;

        public int prestigeShards = 0;

        public long lastUnixTime = 0;

        public long incomeBoostEndUnix = 0;
        public long instantCashCooldownEndUnix = 0;
        public long incomeBoostCooldownEndUnix = 0;
    }
}
