using System;
using System.Globalization;
using Ads;
using Gameplay;
using UI.Core;

namespace UI.Popup_Root
{
    /// <summary>
    /// The popups of buying something with coins: confirm the price, or offer an ad when the player is short of coins,
    /// then come back to the purchase.
    /// </summary>
    public static class CoinPurchase
    {
        public const int AdReward = 100;

        /// <param name="buy">Called when the player confirms; it pays and unlocks.</param>
        public static void Ask(string itemName, int price, Action buy)
        {
            var after = PlayerWallet.Coins - price;
            if (after < 0)
            {
                NeedCoins(itemName, price, buy);
                return;
            }
            var popup = MessagePopup.Ask(UIPopupType.UnlockPopup, buy);
            if (popup != null)
                popup.Title($"Unlock {itemName}?").Amount(Format(price))
                    .Lines($"Spend {Format(price)} coins on {itemName}?", $"Balance after purchase: {Format(after)}");
        }

        private static void NeedCoins(string itemName, int price, Action buy)
        {
            var popup = MessagePopup.Ask(UIPopupType.CoinsPopup, () => WatchAd(itemName, price, buy));
            if (popup != null)
                popup.Amount("+" + AdReward)
                    .Lines($"You need {Format(price - PlayerWallet.Coins)} more coins", $"to unlock {itemName}.");
        }

        private static void WatchAd(string itemName, int price, Action buy)
        {
            void Back() => NeedCoins(itemName, price, buy);
            RewardedAds.Show(result =>
            {
                switch (result)
                {
                    case AdResult.Rewarded:
                        PlayerWallet.Add(AdReward);
                        var popup = MessagePopup.Ask(UIPopupType.CoinsAddedPopup, () => Ask(itemName, price, buy));
                        if (popup != null) popup.Lines($"+{AdReward} coins", $"Balance: {Format(PlayerWallet.Coins)} coins");
                        break;
                    case AdResult.Offline:
                        MessagePopup.Ask(UIPopupType.NoInternetPopup, () => WatchAd(itemName, price, buy), Back)
                            ?.Lines("Check your connection", "and try again.");
                        break;
                    default:
                        MessagePopup.Ask(UIPopupType.AdUnavailablePopup, Back, Back);
                        break;
                }
            });
        }

        private static string Format(int value) => value.ToString("N0", CultureInfo.InvariantCulture);
    }
}
