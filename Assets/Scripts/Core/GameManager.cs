using System;
using IronOdyssey.Data;
using IronOdyssey.Economy;
using IronOdyssey.Monetization;
using IronOdyssey.Save;
using UnityEngine;

namespace IronOdyssey.Core
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private GameBalanceSO balance;
        [SerializeField] private UI.MainHUDController hud;

        public GameStateData State { get; private set; }

        private MineEconomyService _mineEconomy;
        private PrestigeService _prestigeService;
        private OfflineEarningsService _offlineService;
        private RewardedAdManager _adManager;
        private SaveSystem _saveSystem;

        private float _saveTimer;
        private const float SaveInterval = 10f;

        private void Awake()
        {
            _saveSystem = new SaveSystem();
            State = _saveSystem.LoadOrCreate(balance);

            _mineEconomy = new MineEconomyService(balance, State);
            _prestigeService = new PrestigeService(balance, State);
            _offlineService = new OfflineEarningsService(balance);

            var adProvider = new MockAdProvider();
            _adManager = new RewardedAdManager(adProvider, balance, State, () => _mineEconomy.GetIncomePerSecond(IsIncomeBoostActive()));

            ApplyOfflineEarnings();
            hud.Initialize(this);
        }

        private void Update()
        {
            _mineEconomy.Tick(Time.deltaTime, IsIncomeBoostActive());
            _saveTimer += Time.deltaTime;
            if (_saveTimer >= SaveInterval)
            {
                _saveTimer = 0;
                Save();
            }

            hud.Refresh();
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus) Save();
        }

        private void OnApplicationQuit()
        {
            Save();
        }

        public double GetIncomePerSecond() => _mineEconomy.GetIncomePerSecond(IsIncomeBoostActive());

        public bool BuyUpgrade(UpgradeType type) => _mineEconomy.TryBuyUpgrade(type);

        public double GetUpgradeCost(UpgradeType type) => _mineEconomy.GetUpgradeCost(type);

        public int GetPotentialShards() => _prestigeService.GetPotentialShards();

        public bool TryPrestige() => _prestigeService.TryPrestige();

        public bool IsIncomeBoostActive()
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return _adManager.IsIncomeBoostActive(now);
        }

        public int GetIncomeBoostRemainingSeconds()
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return _adManager.GetIncomeBoostRemainingSeconds(now);
        }

        public bool CanWatchIncomeBoostAd()
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return _adManager.CanWatchIncomeBoostAd(now);
        }

        public bool CanWatchInstantCashAd()
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return _adManager.CanWatchInstantCashAd(now);
        }

        public void WatchIncomeBoostAd(Action<bool> onResult)
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            _adManager.TryShowIncomeBoostAd(now, onResult);
        }

        public void WatchInstantCashAd(Action<bool> onResult)
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            _adManager.TryShowInstantCashAd(now, onResult);
        }

        private void ApplyOfflineEarnings()
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            double incomeWithoutBoost = _mineEconomy.GetIncomePerSecond(false);
            double offline = _offlineService.CalculateOfflineEarnings(incomeWithoutBoost, State.lastUnixTime, now);
            State.credits += offline;
            State.lifetimeCredits += offline;
        }

        private void Save()
        {
            _saveSystem.Save(State);
        }
    }
}
