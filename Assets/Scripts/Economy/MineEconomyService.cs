using System;
using IronOdyssey.Data;

namespace IronOdyssey.Economy
{
    public class MineEconomyService
    {
        private readonly GameBalanceSO _balance;
        private readonly GameStateData _state;

        public MineEconomyService(GameBalanceSO balance, GameStateData state)
        {
            _balance = balance;
            _state = state;
        }

        public double GetIncomePerSecond(bool adBoostActive)
        {
            double workerFactor = 1 + (_state.workerLevel - 1) * _balance.workerPowerPerLevel;
            double liftFactor = 1 + (_state.liftLevel - 1) * _balance.liftPowerPerLevel;
            double beltFactor = 1 + (_state.beltLevel - 1) * _balance.beltPowerPerLevel;

            double throughputFactor = Math.Min(workerFactor, Math.Min(liftFactor, beltFactor));
            double prestigeFactor = 1 + _state.prestigeShards * _balance.prestigeIncomeBonusPerShard;
            double adFactor = adBoostActive ? 2d : 1d;

            return _balance.baseIncomePerSecond * throughputFactor * prestigeFactor * adFactor;
        }

        public void Tick(double deltaTime, bool adBoostActive)
        {
            double delta = GetIncomePerSecond(adBoostActive) * deltaTime;
            _state.credits += delta;
            _state.lifetimeCredits += delta;
        }

        public double GetUpgradeCost(UpgradeType type)
        {
            return type switch
            {
                UpgradeType.Worker => _balance.workerBaseCost * Math.Pow(_balance.workerCostMultiplier, _state.workerLevel - 1),
                UpgradeType.Lift => _balance.liftBaseCost * Math.Pow(_balance.liftCostMultiplier, _state.liftLevel - 1),
                UpgradeType.Belt => _balance.beltBaseCost * Math.Pow(_balance.beltCostMultiplier, _state.beltLevel - 1),
                _ => 0
            };
        }

        public bool TryBuyUpgrade(UpgradeType type)
        {
            double cost = GetUpgradeCost(type);
            if (_state.credits < cost) return false;

            _state.credits -= cost;
            switch (type)
            {
                case UpgradeType.Worker:
                    _state.workerLevel++;
                    break;
                case UpgradeType.Lift:
                    _state.liftLevel++;
                    break;
                case UpgradeType.Belt:
                    _state.beltLevel++;
                    break;
            }
            return true;
        }
    }
}
