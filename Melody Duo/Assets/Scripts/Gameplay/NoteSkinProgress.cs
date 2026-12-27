using System;
using UnityEngine;

namespace Gameplay
{
    /// <summary>The note skin in use, which skins are unlocked and the ads watched towards Ad skins, in PlayerPrefs.</summary>
    public static class NoteSkinProgress
    {
        private const string SelectedKey = "NoteSkin";
        private const string UnlockedKey = "NoteSkinUnlocked_";
        private const string AdsKey = "NoteSkinAds_";

        /// <summary>Raised after a skin is chosen, unlocked or an ad is counted.</summary>
        public static event Action Changed;

        /// <summary>Chosen skin id; empty = the config's default.</summary>
        public static string Selected
        {
            get => PlayerPrefs.GetString(SelectedKey, string.Empty);
            set
            {
                if (value == Selected) return;
                PlayerPrefs.SetString(SelectedKey, value ?? string.Empty);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        public static bool IsUnlocked(NoteSkinEntry skin) =>
            skin != null && (skin.unlock == TileSkinUnlock.Free || PlayerPrefs.GetInt(UnlockedKey + skin.id, 0) == 1);

        public static void Unlock(NoteSkinEntry skin)
        {
            if (skin == null || IsUnlocked(skin)) return;
            PlayerPrefs.SetInt(UnlockedKey + skin.id, 1);
            PlayerPrefs.DeleteKey(AdsKey + skin.id);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        /// <summary>Buy a coin skin. False if it is not a coin skin, already unlocked, or the player is short of coins.</summary>
        public static bool TryBuy(NoteSkinEntry skin)
        {
            if (skin == null || skin.unlock != TileSkinUnlock.Coin || IsUnlocked(skin)) return false;
            if (!PlayerWallet.TrySpend(skin.unlockValue)) return false;
            Unlock(skin);
            return true;
        }

        /// <summary>Rewarded ads already watched towards an Ad skin.</summary>
        public static int AdsWatched(NoteSkinEntry skin) => skin == null ? 0 : PlayerPrefs.GetInt(AdsKey + skin.id, 0);

        /// <summary>Count one watched ad; unlocks the skin at its Unlock Value. True when it is now unlocked.</summary>
        public static bool AddWatchedAd(NoteSkinEntry skin)
        {
            if (skin == null || skin.unlock != TileSkinUnlock.Ad || IsUnlocked(skin)) return IsUnlocked(skin);
            var watched = AdsWatched(skin) + 1;
            if (watched >= Mathf.Max(1, skin.unlockValue))
            {
                Unlock(skin);
                return true;
            }
            PlayerPrefs.SetInt(AdsKey + skin.id, watched);
            PlayerPrefs.Save();
            Changed?.Invoke();
            return false;
        }
    }
}
