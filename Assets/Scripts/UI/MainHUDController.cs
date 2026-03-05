using IronOdyssey.Core;
using IronOdyssey.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IronOdyssey.UI
{
    public class MainHUDController : MonoBehaviour
    {
        [Header("Top HUD")]
        [SerializeField] private TMP_Text creditsText;
        [SerializeField] private TMP_Text incomeText;
        [SerializeField] private TMP_Text boostText;
        [SerializeField] private TMP_Text shardsText;

        [Header("Upgrade Buttons")]
        [SerializeField] private Button workerButton;
        [SerializeField] private TMP_Text workerButtonText;
        [SerializeField] private Button liftButton;
        [SerializeField] private TMP_Text liftButtonText;
        [SerializeField] private Button beltButton;
        [SerializeField] private TMP_Text beltButtonText;

        [Header("Meta Buttons")]
        [SerializeField] private Button prestigeButton;
        [SerializeField] private TMP_Text prestigeButtonText;

        [Header("Ad Buttons")]
        [SerializeField] private Button incomeBoostAdButton;
        [SerializeField] private Button instantCashAdButton;

        private GameManager _game;

        public void Initialize(GameManager game)
        {
            _game = game;

            workerButton.onClick.AddListener(() => _game.BuyUpgrade(UpgradeType.Worker));
            liftButton.onClick.AddListener(() => _game.BuyUpgrade(UpgradeType.Lift));
            beltButton.onClick.AddListener(() => _game.BuyUpgrade(UpgradeType.Belt));

            prestigeButton.onClick.AddListener(() => _game.TryPrestige());
            incomeBoostAdButton.onClick.AddListener(() => _game.WatchIncomeBoostAd(_ => { }));
            instantCashAdButton.onClick.AddListener(() => _game.WatchInstantCashAd(_ => { }));
        }

        public void Refresh()
        {
            if (_game == null) return;

            var state = _game.State;
            creditsText.text = $"Credits: {CurrencyFormatter.Format(state.credits)}";
            incomeText.text = $"/s: {CurrencyFormatter.Format(_game.GetIncomePerSecond())}";
            shardsText.text = $"Shards: {state.prestigeShards}";

            int boostRemaining = _game.GetIncomeBoostRemainingSeconds();
            boostText.text = boostRemaining > 0 ? $"2x Boost: {boostRemaining}s" : "2x Boost: inactive";

            workerButtonText.text = $"Worker Lv.{state.workerLevel}\nCost: {CurrencyFormatter.Format(_game.GetUpgradeCost(UpgradeType.Worker))}";
            liftButtonText.text = $"Lift Lv.{state.liftLevel}\nCost: {CurrencyFormatter.Format(_game.GetUpgradeCost(UpgradeType.Lift))}";
            beltButtonText.text = $"Belt Lv.{state.beltLevel}\nCost: {CurrencyFormatter.Format(_game.GetUpgradeCost(UpgradeType.Belt))}";

            int potentialShards = _game.GetPotentialShards();
            prestigeButtonText.text = potentialShards > 0
                ? $"Prestige (+{potentialShards} Shards)"
                : "Prestige (locked/none)";

            incomeBoostAdButton.interactable = _game.CanWatchIncomeBoostAd();
            instantCashAdButton.interactable = _game.CanWatchInstantCashAd();
        }
    }
}
