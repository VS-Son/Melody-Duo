using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay
{
    [Serializable]
    public class TileSkinEntry
    {
        public string id;
        public string displayName;
        [Tooltip("Prefab path under Resources, without extension (e.g. Tiles/Galaxy).")]
        public string resourcePath;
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
