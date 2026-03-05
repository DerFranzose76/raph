using System;

namespace IronOdyssey.Monetization
{
    public interface IAdProvider
    {
        bool IsRewardedAdReady(string placement);
        void ShowRewardedAd(string placement, Action<bool> onCompleted);
    }
}
