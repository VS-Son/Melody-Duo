using System;
using UnityEngine;

namespace Ads
{
    public enum AdResult { Rewarded, Unavailable, Offline }

    /// <summary>The one place that shows rewarded ads. There is no ad SDK yet: with a connection the reward is given at once.</summary>
    public static class RewardedAds
    {
        public static void Show(Action<AdResult> done)
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                done?.Invoke(AdResult.Offline);
                return;
            }
            // TODO: show the SDK's rewarded ad; report Rewarded only in its reward callback and Unavailable when none is loaded.
            done?.Invoke(AdResult.Rewarded);
        }
    }
}
