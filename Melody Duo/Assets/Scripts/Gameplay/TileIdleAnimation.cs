using System;
using UnityEngine;

namespace Gameplay
{
    /// <summary>Looping frames of a tile skin for the UI. Lives under Resources so frames load only while shown.</summary>
    [CreateAssetMenu(fileName = "TileIdle", menuName = "ScriptableObjects/TileIdleAnimation")]
    public class TileIdleAnimation : ScriptableObject
    {
        [Serializable]
        public struct Section
        {
            public int firstFrame;
            public string label;
        }

        public float fps = 60f;
        public Sprite[] frames;
        [Tooltip("Optional, one per frame: how far (source px) the tile body sits below its rest height. Cancels the baked-in bobbing.")]
        public float[] bodyOffsets;
        [Tooltip("Trimmed frames only: texture pixels per source px (2 = drawn at double resolution). 0 = full, untrimmed frames.")]
        public float pixelScale;
        [Tooltip("Trimmed frames only: the tile's anchor, in texture pixels from the frame's bottom left.")]
        public Vector2 anchor;
        [Tooltip("Optional, in frame order: what the tile is doing (Idle, Tap, Hold).")]
        public Section[] sections;

        public string LabelAt(int frame)
        {
            var label = string.Empty;
            if (sections != null)
                foreach (var section in sections)
                    if (section.firstFrame <= frame) label = section.label;
            return label;
        }
    }
}
