using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay
{
    /// <summary>How the one hold strip of a skin is made as long as the note.</summary>
    public enum HoldFill
    {
        /// <summary>Plain colours: the middle is stretched.</summary>
        Stretch,
        /// <summary>Patterns: the middle is repeated (whole repeats, resized a little to fit). Needs a seamless middle: scripts/make_hold_tile.py.</summary>
        Tile,
    }

    /// <summary>Gameplay sprites of one side (left = blue lane, right = pink lane).</summary>
    [Serializable]
    public class NoteSkinSide
    {
        public Sprite small;
        [Tooltip("Double border: the chart's star notes.")]
        public Sprite strong;
        [Tooltip("Hold strip with rounded ends, for every length: 44 px border top and bottom, the middle is stretched or repeated (Hold Fill).")]
        public Sprite hold;
    }

    [Serializable]
    public class NoteSkinEntry
    {
        public string id;
        public string displayName;
        [Tooltip("Coin: Unlock Value = price. Ad: Unlock Value = rewarded ads to watch. Level: player level.")]
        public TileSkinUnlock unlock;
        public int unlockValue;
        [Tooltip("Stretch: plain colours. Tile: patterns, the hold sprite's middle must be seamless.")]
        public HoldFill holdFill;
        public NoteSkinSide left = new();
        public NoteSkinSide right = new();

        [Header("Customize screen (pair of Small notes)")]
        [Tooltip("Pair on the shelf, 204 x 116.")]
        public Sprite shelf;
        [Tooltip("Pair on the stage, 368 x 272.")]
        public Sprite stage;

        public NoteSkinSide Side(int lane) => lane == 0 ? left : right;
    }

    /// <summary>List of note skins (one pair of colours per skin, the same for both lanes' tiles).</summary>
    [CreateAssetMenu(fileName = "NoteSkinConfig", menuName = "ScriptableObjects/NoteSkinConfig")]
    public class NoteSkinConfig : ScriptableObject
    {
        public string defaultSkinId = "CoralTide";
        public List<NoteSkinEntry> skins = new();

        public NoteSkinEntry Find(string id)
        {
            if (!string.IsNullOrEmpty(id))
                foreach (var skin in skins)
                    if (skin.id == id) return skin;
            return null;
        }

        /// <summary>Entry for id, falling back to the default skin, then to the first entry.</summary>
        public NoteSkinEntry Resolve(string id) => Find(id) ?? Find(defaultSkinId) ?? (skins.Count > 0 ? skins[0] : null);
    }
}
