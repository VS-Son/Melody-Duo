using System;
using UnityEngine;

namespace Gameplay
{
    /// <summary>The player's coins, persisted in PlayerPrefs.</summary>
    public static class PlayerWallet
    {
        private const string CoinsKey = "Coins";
        // Placeholder: the amount shown in the top bar design, until the real economy exists.
        private const int StartingCoins = 5000;

        public static event Action Changed;

        public static int Coins => PlayerPrefs.GetInt(CoinsKey, StartingCoins);

        public static void Add(int amount)
        {
            if (amount <= 0) return;
            PlayerPrefs.SetInt(CoinsKey, Coins + amount);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        public static bool TrySpend(int amount)
        {
            if (amount < 0 || amount > Coins) return false;
            PlayerPrefs.SetInt(CoinsKey, Coins - amount);
            PlayerPrefs.Save();
            Changed?.Invoke();
            return true;
        }
    }
}
