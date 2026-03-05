using System;
using IronOdyssey.Data;

namespace IronOdyssey.Economy
{
    public class PrestigeService
    {
        private readonly GameBalanceSO _balance;
        private readonly GameStateData _state;

        public PrestigeService(GameBalanceSO balance, GameStateData state)
        {
            _balance = balance;
            _state = state;
        }

        public bool CanPrestige => _state.lifetimeCredits >= _balance.prestigeUnlockLifetimeCredits;

        public int GetPotentialShards()
        {
            if (!CanPrestige) return 0;
            int totalEarnable = (int)Math.Floor(Math.Sqrt(_state.lifetimeCredits / _balance.shardFormulaDivisor));
            return Math.Max(0, totalEarnable - _state.prestigeShards);
        }

        public bool TryPrestige()
        {
            int shards = GetPotentialShards();
            if (shards <= 0) return false;

            _state.prestigeShards += shards;
            _state.credits = _balance.startingCredits;
            _state.workerLevel = 1;
            _state.liftLevel = 1;
            _state.beltLevel = 1;
            return true;
        }
    }
}
