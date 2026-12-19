using System;
using UnityEngine;

namespace Gameplay
{
    /// <summary>
    /// Which tile skins the player unlocked and the upgrade level of each, persisted in PlayerPrefs.
    /// Level 0 = the skin has no levels.
    /// </summary>
    public static class TileSkinProgress
    {
        private const string UnlockedKey = "TileSkinUnlocked_";
        private const string OwnedKey = "TileSkinLevel_";
        private const string UsedKey = "TileSkinUsedLevel_";

        /// <summary>Raised after a skin is unlocked or a level is bought or chosen.</summary>
        public static event Action Changed;

        /// <summary>Free skins are always unlocked; the others once bought, watched or earned.</summary>
        public static bool IsUnlocked(TileSkinEntry skin) =>
            skin != null && (skin.unlock == TileSkinUnlock.Free || PlayerPrefs.GetInt(UnlockedKey + skin.id, 0) == 1);

        /// <summary>Unlock a skin without paying (rewarded ad watched, player level reached, skin already on a lane).</summary>
        public static void Unlock(TileSkinEntry skin)
        {
            if (skin == null || IsUnlocked(skin)) return;
            PlayerPrefs.SetInt(UnlockedKey + skin.id, 1);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        /// <summary>Buy a coin skin at its Unlock Value. Returns false if it is not a coin skin, already unlocked, or the player is short of coins.</summary>
        public static bool TryBuy(TileSkinEntry skin)
        {
            if (skin == null || skin.unlock != TileSkinUnlock.Coin || IsUnlocked(skin)) return false;
            if (!PlayerWallet.TrySpend(skin.unlockValue)) return false;
            Unlock(skin);
            return true;
        }

        /// <summary>Highest level the player has.</summary>
        public static int Owned(TileSkinEntry skin) =>
            Mathf.Clamp(PlayerPrefs.GetInt(OwnedKey + skin.id, skin.tier), Mathf.Min(1, skin.MaxLevel), skin.MaxLevel);

        /// <summary>Level the player chose to show; the highest one until they choose.</summary>
        public static int Used(TileSkinEntry skin)
        {
            var owned = Owned(skin);
            return Mathf.Clamp(PlayerPrefs.GetInt(UsedKey + skin.id, owned), Mathf.Min(1, owned), owned);
        }

        public static void Use(TileSkinEntry skin, int level)
        {
            if (level < 1 || level > Owned(skin) || level == Used(skin)) return;
            PlayerPrefs.SetInt(UsedKey + skin.id, level);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        /// <summary>Buy the next level and switch to it. Returns false at max level or without enough coins.</summary>
        public static bool TryUpgrade(TileSkinEntry skin)
        {
            var next = Owned(skin) + 1;
            var level = skin.Level(next);
            if (level == null || !IsUnlocked(skin) || !PlayerWallet.TrySpend(level.upgradeCost)) return false;
            PlayerPrefs.SetInt(OwnedKey + skin.id, next);
            PlayerPrefs.SetInt(UsedKey + skin.id, next);
            PlayerPrefs.Save();
            Changed?.Invoke();
            return true;
        }
    }
}
