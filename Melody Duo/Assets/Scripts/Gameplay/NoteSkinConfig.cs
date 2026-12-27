using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay
{
    /// <summary>The three looks of a note. Strong (double border) marks the chart's star notes.</summary>
    public enum NoteKind { Small, Strong, Hold }

    /// <summary>Gameplay sprites of one side (left = blue lane, right = pink lane).</summary>
    [Serializable]
    public class NoteSkinSide
    {
        public Sprite small;
        public Sprite strong;
        [Tooltip("One-piece hold strips with rounded ends (450 / 600 / 750 px), sliced 44 px top and bottom. The closest length is used.")]
        public Sprite[] holds = Array.Empty<Sprite>();

        /// <summary>Hold strip whose own height is closest to the wanted one (in sprite pixels), so the pattern stretches least.</summary>
        public Sprite HoldFor(float heightPixels)
        {
            Sprite best = null;
            var bestGap = float.MaxValue;
            foreach (var sprite in holds)
            {
                if (sprite == null) continue;
                var gap = Mathf.Abs(sprite.rect.height - heightPixels);
                if (gap >= bestGap) continue;
                best = sprite;
                bestGap = gap;
            }
            return best;
        }
    }

    [Serializable]
    public class NoteSkinEntry
    {
        public string id;
        public string displayName;
        [Tooltip("Coin: Unlock Value = price. Ad: Unlock Value = rewarded ads to watch. Level: player level.")]
        public TileSkinUnlock unlock;
        public int unlockValue;
        public NoteSkinSide left = new();
        public NoteSkinSide right = new();

        [Header("Customize screen (index = NoteKind: Small, Strong, Hold)")]
        [Tooltip("Pair on the shelf, 204 x 116.")]
        public Sprite[] shelf = new Sprite[3];
        [Tooltip("Pair on the stage, 368 x 272.")]
        public Sprite[] stage = new Sprite[3];

        public NoteSkinSide Side(int lane) => lane == 0 ? left : right;

        public Sprite Shelf(NoteKind kind) => Pick(shelf, kind);
        public Sprite Stage(NoteKind kind) => Pick(stage, kind);

        private static Sprite Pick(Sprite[] sprites, NoteKind kind) =>
            sprites != null && (int)kind < sprites.Length ? sprites[(int)kind] : null;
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
