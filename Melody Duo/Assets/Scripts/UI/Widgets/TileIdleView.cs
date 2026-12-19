using System.Collections.Generic;
using Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Widgets
{
    /// <summary>
    /// Shows a tile skin on a UI Image: the still picture first, then its frames once loaded.
    /// Keep it on its own nested Canvas so changing frames does not rebuild the whole screen.
    /// Frames stay loaded while the view is hidden (menu screens switch back and forth without reloading);
    /// ReleaseHidden frees them before gameplay or when the device runs low on memory.
    /// </summary>
    [RequireComponent(typeof(Image))]
    public sealed class TileIdleView : MonoBehaviour
    {
        // Every tile frame is drawn 224 px wide with its anchor centred, 72 px above the bottom edge.
        private const float FrameWidth = 224f;
        private const float AnchorHeight = 72f;

        [Tooltip("Canvas units per source pixel.")]
        [SerializeField] private float scale = 2f;
        [Tooltip("Off: every view follows one clock, so the same skin shown twice stays in sync. On: plays from its first frame.")]
        [SerializeField] private bool ownClock;
        [Tooltip("Optional: shows the label of the section being played.")]
        [SerializeField] private TextMeshProUGUI sectionLabel;

        private Image _image;
        private Sprite _still;
        private string _path;
        private ResourceRequest _request;
        private TileIdleAnimation _animation;
        private double _startTime;

        // Views holding (or loading) frames, so hidden ones can be released.
        private static readonly HashSet<TileIdleView> Loaded = new();
        private static readonly List<TileIdleView> Hidden = new();

        public Image Image => _image != null ? _image : _image = GetComponent<Image>();

        /// <summary>Idle loop of a skin, at the level the player uses.</summary>
        public void Show(TileSkinEntry entry)
        {
            if (entry == null) return;
            var level = entry.Level(TileSkinProgress.Used(entry));
            if (level != null) Show(level.icon, level.idlePath);
            else Show(entry.icon, entry.idlePath);
        }

        public void Show(Sprite still, string animationPath)
        {
            if (still == _still && animationPath == _path) return;
            Release();
            _still = still;
            _path = animationPath;
            SetSprite(still);
            if (Application.isPlaying && !string.IsNullOrEmpty(animationPath))
            {
                _request = Resources.LoadAsync<TileIdleAnimation>(animationPath);
                Loaded.Add(this);
            }
        }

        /// <summary>
        /// Release the frames of every view that is not on screen, then unload them.
        /// Call before gameplay; also runs when the device reports low memory.
        /// </summary>
        public static void ReleaseHidden()
        {
            Hidden.Clear();
            foreach (var view in Loaded)
                if (view == null || !view.isActiveAndEnabled) Hidden.Add(view);
            if (Hidden.Count == 0) return;
            foreach (var view in Hidden)
            {
                if (view != null) view.Release();
                else Loaded.Remove(view);
            }
            Hidden.Clear();
            Resources.UnloadUnusedAssets();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Init()
        {
            Loaded.Clear();
            Application.lowMemory -= ReleaseHidden;
            Application.lowMemory += ReleaseHidden;
        }

        /// <summary>Play again from the first frame (Own Clock only).</summary>
        public void Restart() => _startTime = Time.unscaledTimeAsDouble;

        /// <summary>Back to the still picture; the frames can then be unloaded.</summary>
        public void Release()
        {
            if (_still != null) SetSprite(_still);
            _still = null;
            _path = null;
            _request = null;
            _animation = null;
            Loaded.Remove(this);
        }

        private void OnDestroy() => Loaded.Remove(this);

        // Shown again (tab switch, screen reopened): draw the current frame now, not one frame late.
        private void OnEnable() => Tick();

        private void Update() => Tick();

        private void Tick()
        {
            if (_request != null && _request.isDone)
            {
                _animation = _request.asset as TileIdleAnimation;
                if (_animation == null) Debug.LogError($"Tile animation '{_path}' not found in Resources.", this);
                _request = null;
                Restart();
            }
            if (_animation == null || _animation.frames.Length == 0) return;
            var time = Time.unscaledTimeAsDouble - (ownClock ? _startTime : 0d);
            var index = (int)(time * _animation.fps % _animation.frames.Length);
            var frame = _animation.frames[index];
            var offsets = _animation.bodyOffsets;
            var offset = offsets != null && index < offsets.Length ? offsets[index] : 0f;
            Image.sprite = frame;
            if (_animation.pixelScale > 0f) SetTrimmed(frame, offset);
            else SetAnchor(frame, offset);
            if (sectionLabel != null) sectionLabel.text = _animation.LabelAt(index);
        }

        private void SetSprite(Sprite sprite)
        {
            Image.sprite = sprite;
            if (sprite == null) return;
            var size = sprite.rect.size * (FrameWidth / sprite.rect.width);
            var rect = Image.rectTransform;
            rect.sizeDelta = size * scale;
            SetAnchor(sprite, 0f);
        }

        private void SetTrimmed(Sprite sprite, float bodyOffset)
        {
            var size = sprite.rect.size;
            var rect = Image.rectTransform;
            rect.sizeDelta = size * (scale / _animation.pixelScale);
            rect.pivot = new Vector2(_animation.anchor.x / size.x, (_animation.anchor.y - bodyOffset * _animation.pixelScale) / size.y);
        }

        private void SetAnchor(Sprite sprite, float bodyOffset)
        {
            var height = sprite.rect.height * (FrameWidth / sprite.rect.width);
            Image.rectTransform.pivot = new Vector2(0.5f, (AnchorHeight - bodyOffset) / height);
        }
    }
}
