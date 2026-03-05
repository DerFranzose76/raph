using System;
using UnityEngine;

namespace IronOdyssey.Monetization
{
    public class MockAdProvider : IAdProvider
    {
        public bool IsRewardedAdReady(string placement) => true;

        public void ShowRewardedAd(string placement, Action<bool> onCompleted)
        {
            Debug.Log($"[MockAdProvider] Showing rewarded ad for placement: {placement}");
            onCompleted?.Invoke(true);
        }
    }
}
