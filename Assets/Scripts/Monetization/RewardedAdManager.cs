using System;
using IronOdyssey.Data;

namespace IronOdyssey.Monetization
{
    public class RewardedAdManager
    {
        public const string PlacementIncomeBoost = "income_boost";
        public const string PlacementInstantCash = "instant_cash";

        private readonly IAdProvider _adProvider;
        private readonly GameBalanceSO _balance;
        private readonly GameStateData _state;
        private readonly Func<double> _incomePerSecondProvider;

        public RewardedAdManager(IAdProvider adProvider, GameBalanceSO balance, GameStateData state, Func<double> incomePerSecondProvider)
        {
            _adProvider = adProvider;
            _balance = balance;
            _state = state;
            _incomePerSecondProvider = incomePerSecondProvider;
        }

        public bool IsIncomeBoostActive(long nowUnixTime) => _state.incomeBoostEndUnix > nowUnixTime;

        public int GetIncomeBoostRemainingSeconds(long nowUnixTime)
            => (int)Math.Max(0, _state.incomeBoostEndUnix - nowUnixTime);

        public bool CanWatchIncomeBoostAd(long nowUnixTime)
            => nowUnixTime >= _state.incomeBoostCooldownEndUnix && _adProvider.IsRewardedAdReady(PlacementIncomeBoost);

        public bool CanWatchInstantCashAd(long nowUnixTime)
            => nowUnixTime >= _state.instantCashCooldownEndUnix && _adProvider.IsRewardedAdReady(PlacementInstantCash);

        public void TryShowIncomeBoostAd(long nowUnixTime, Action<bool> onResult)
        {
            if (!CanWatchIncomeBoostAd(nowUnixTime))
            {
                onResult?.Invoke(false);
                return;
            }

            _adProvider.ShowRewardedAd(PlacementIncomeBoost, success =>
            {
                if (success)
                {
                    _state.incomeBoostEndUnix = nowUnixTime + _balance.incomeBoostDurationSeconds;
                    _state.incomeBoostCooldownEndUnix = nowUnixTime + _balance.incomeBoostCooldownSeconds;
                }
                onResult?.Invoke(success);
            });
        }

        public void TryShowInstantCashAd(long nowUnixTime, Action<bool> onResult)
        {
            if (!CanWatchInstantCashAd(nowUnixTime))
            {
                onResult?.Invoke(false);
                return;
            }

            _adProvider.ShowRewardedAd(PlacementInstantCash, success =>
            {
                if (success)
                {
                    double income = _incomePerSecondProvider.Invoke();
                    _state.credits += income * _balance.instantCashSecondsWorth;
                    _state.lifetimeCredits += income * _balance.instantCashSecondsWorth;
                    _state.instantCashCooldownEndUnix = nowUnixTime + _balance.instantCashCooldownSeconds;
                }
                onResult?.Invoke(success);
            });
        }
    }
}
