using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay
{
    // Append new values at the end: the config stores the enum as an int.
    public enum TileSkinUnlock { Free, Ad, Coin, Level }

    /// <summary>How a tile skin looks at one upgrade level.</summary>
    [Serializable]
    public class TileSkinLevel
    {
        [Tooltip("Still picture, shown until the Idle loop is loaded.")]
        public Sprite icon;
        [Tooltip("Idle loop: TileIdleAnimation path under Resources.")]
        public string idlePath;
        [Tooltip("Idle, Tap and Hold sequence for the upgrade popup: TileIdleAnimation path under Resources.")]
        public string previewPath;
        [Tooltip("Coins to upgrade from the previous level.")]
        public int upgradeCost;
    }

    [Serializable]
    public class TileSkinEntry
    {
        public string id;
        public string displayName;
        [Tooltip("Prefab path under Resources, without extension (e.g. Tiles/Galaxy). Empty = no gameplay tile yet: the lane keeps its scene tile.")]
        public string resourcePath;
        [Header("Customize screen")]
        [Tooltip("Still picture, shown until the Idle loop is loaded.")]
        public Sprite icon;
        [Tooltip("TileIdleAnimation path under Resources (e.g. UI/TileIdle/Galaxy). Empty = still picture only.")]
        public string idlePath;
        public TileSkinUnlock unlock;
        [Tooltip("Coin price or required player level, depending on Unlock.")]
        public int unlockValue;
        [Tooltip("Level the player starts with (1-3), shown as green chevrons. 0 = no levels.")]
        [Range(0, 3)] public int tier;
        [Tooltip("Upgrade levels, Lv. 1 first. Empty = the skin cannot be upgraded and uses the icon and Idle Path above.")]
        public TileSkinLevel[] levels = Array.Empty<TileSkinLevel>();

        public int MaxLevel => levels.Length;

        /// <summary>Look of a level (1 = first), or null when the skin has no such level.</summary>
        public TileSkinLevel Level(int level) => level >= 1 && level <= levels.Length ? levels[level - 1] : null;
    }

    /// <summary>
    /// List of tile skins. Skin prefabs live under Resources so only the skins in use get loaded.
    /// </summary>
    [CreateAssetMenu(fileName = "TileSkinConfig", menuName = "ScriptableObjects/TileSkinConfig")]
    public class TileSkinConfig : ScriptableObject
    {
        public string defaultSkinId = "Galaxy";
        public List<TileSkinEntry> skins = new();

        public TileSkinEntry Find(string id)
        {
            if (!string.IsNullOrEmpty(id))
                foreach (var skin in skins)
                    if (skin.id == id) return skin;
            return null;
        }

        /// <summary>Entry for id, falling back to the default skin, then to the first entry.</summary>
        public TileSkinEntry Resolve(string id)
        {
            return Find(id) ?? Find(defaultSkinId) ?? (skins.Count > 0 ? skins[0] : null);
        }
    }

    /// <summary>The player's chosen tile skin per lane (0 = left, 1 = right), persisted in PlayerPrefs.</summary>
    public static class TileSkinSelection
    {
        private const string PrefKey = "TileSkin_";

        /// <summary>Skin id chosen for a lane; empty = keep the tile placed in the scene.</summary>
        public static string Get(int lane) => PlayerPrefs.GetString(PrefKey + lane, string.Empty);

        public static void Set(int lane, string skinId)
        {
            PlayerPrefs.SetString(PrefKey + lane, skinId ?? string.Empty);
            PlayerPrefs.Save();
        }
    }
}
