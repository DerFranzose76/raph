using System;
using IronOdyssey.Data;

namespace IronOdyssey.Economy
{
    public class OfflineEarningsService
    {
        private readonly GameBalanceSO _balance;

        public OfflineEarningsService(GameBalanceSO balance)
        {
            _balance = balance;
        }

        public double CalculateOfflineEarnings(double incomePerSecond, long lastUnixTime, long nowUnixTime)
        {
            if (lastUnixTime <= 0 || nowUnixTime <= lastUnixTime)
                return 0;

            long elapsed = nowUnixTime - lastUnixTime;
            elapsed = Math.Min(elapsed, _balance.maxOfflineSeconds);

            return incomePerSecond * elapsed * _balance.offlineEfficiency;
        }
    }
}
