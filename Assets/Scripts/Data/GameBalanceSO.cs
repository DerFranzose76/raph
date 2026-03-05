using UnityEngine;

namespace IronOdyssey.Data
{
    [CreateAssetMenu(fileName = "GameBalance", menuName = "Game/IronOdyssey/Balance")]
    public class GameBalanceSO : ScriptableObject
    {
        [Header("Base Economy")]
        public double baseIncomePerSecond = 1.2;
        public double startingCredits = 50;

        [Header("Upgrade Costs")]
        public double workerBaseCost = 25;
        public double liftBaseCost = 30;
        public double beltBaseCost = 35;

        public double workerCostMultiplier = 1.16;
        public double liftCostMultiplier = 1.18;
        public double beltCostMultiplier = 1.17;

        [Header("Upgrade Power")]
        public double workerPowerPerLevel = 0.22;
        public double liftPowerPerLevel = 0.18;
        public double beltPowerPerLevel = 0.20;

        [Header("Offline")]
        public int maxOfflineSeconds = 8 * 60 * 60;
        [Range(0f, 1f)] public float offlineEfficiency = 0.7f;

        [Header("Prestige")]
        public double prestigeUnlockLifetimeCredits = 1_000_000;
        public double shardFormulaDivisor = 100_000;
        public double prestigeIncomeBonusPerShard = 0.04;

        [Header("Ads")]
        public int incomeBoostDurationSeconds = 10 * 60;
        public int incomeBoostCooldownSeconds = 20 * 60;
        public int instantCashCooldownSeconds = 5 * 60;
        public int instantCashSecondsWorth = 120;
    }
}
