using UnityEngine;

namespace MelodyDuo
{
    /// <summary>Player options stored in PlayerPrefs.</summary>
    public static class GameSettings
    {
        public const string MusicKey = "settings.music";
        public const string SfxKey = "settings.sfx";
        public const string VibrationKey = "settings.vibration";

        public static bool Music => Get(MusicKey, true);
        public static bool Sfx => Get(SfxKey, true);
        public static bool Vibration => Get(VibrationKey, false);

        public static bool Get(string key, bool fallback) => PlayerPrefs.GetInt(key, fallback ? 1 : 0) != 0;

        public static void Set(string key, bool value)
        {
            PlayerPrefs.SetInt(key, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
