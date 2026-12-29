using Song.Chart;
using UnityEngine;

namespace Gameplay.Notes
{
    public enum NoteState
    {
        Falling,
        /// <summary>A caught hold: keeps falling, the part below the hit line is hidden by the hit mask.</summary>
        Holding,
        /// <summary>Not caught: keeps falling, faded, until it leaves the screen.</summary>
        Missed,
        /// <summary>A hold let go before its end: fades out where it is, then goes back to the pool.</summary>
        Dropped,
    }

    /// <summary>
    /// One falling note (world sprites, sorting order 1000+ so they draw over the lane tiles, which use 0..~120).
    /// Pooled: Bind gives it new data and skin, nothing is created or destroyed while playing.
    /// The transform sits where the note meets the hit line: the centre of a tap, the bottom cap of a hold.
    /// A hold is one sliced strip with rounded ends (no tap note at its bottom).
    /// </summary>
    public sealed class NoteView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer head;
        [Tooltip("Sliced hold strip, pivot in the centre.")]
        [SerializeField] private SpriteRenderer body;
        [Tooltip("Shown on star holds (star taps use the Strong sprite instead).")]
        [SerializeField] private SpriteRenderer star;
        [Tooltip("Note opacity (the skin designer's demo uses 0.96).")]
        [SerializeField] private float alpha = 0.96f;
        [SerializeField] private float missedAlpha = 0.35f;
        [Tooltip("Times a missed note blinks, so the player sees which one it was. 0 = no blinking.")]
        [SerializeField, Range(0, 10)] private int missedBlinks = 3;
        [Tooltip("Seconds of one blink. All blinks together should fit in GameSession's Ask Delay, after which the notes are hidden.")]
        [SerializeField, Range(0.05f, 1f)] private float blinkTime = 0.2f;
        [Tooltip("Seconds a hold takes to disappear when the tile leaves it before its end. 0 = at once.")]
        [SerializeField, Range(0f, 1f)] private float dropFade = 0.12f;

        private const float BlinkLow = 0.1f;

        private float _length;   // hold strip length, world units
        private float _halfTap;  // half the height of a tap note, world units
        private double _droppedAt;
        private float _missedFor; // real seconds: the song clock stands still after a miss

        public NoteData Data { get; private set; }
        public NoteState State { get; private set; }

        /// <summary>Top of the note (world y) for a given y of its time line.</summary>
        public float Top(float y) => Data.isHold ? y - _halfTap + _length : y + _halfTap;

        /// <param name="scale">World units per sprite unit (sprites are 100 px per unit).</param>
        /// <param name="holdLength">speed x duration, world units.</param>
        public void Bind(NoteData data, NoteSkinSide skin, HoldFill holdFill, float scale, float holdLength)
        {
            Data = data;
            State = NoteState.Falling;
            head.sprite = data.isStar ? skin.strong : skin.small;
            head.transform.localScale = Vector3.one * scale;
            _halfTap = head.sprite != null ? head.sprite.bounds.extents.y * scale : 0.25f;

            head.gameObject.SetActive(!data.isHold);
            body.gameObject.SetActive(data.isHold);
            star.gameObject.SetActive(data.isHold && data.isStar);
            body.maskInteraction = SpriteMaskInteraction.None;
            if (data.isHold)
            {
                // A hold is never shorter than a tap note, so its rounded ends always fit.
                _length = Mathf.Max(holdLength, _halfTap * 2f);
                var strip = skin.hold;
                body.sprite = strip;
                body.drawMode = holdFill == HoldFill.Tile ? SpriteDrawMode.Tiled : SpriteDrawMode.Sliced;
                body.tileMode = SpriteTileMode.Adaptive; // whole repeats only, so the pattern always meets the rounded ends
                body.transform.localScale = Vector3.one * scale;
                var width = strip != null ? strip.bounds.size.x : 0.9f;
                body.size = new Vector2(width, _length / scale);
                body.transform.localPosition = new Vector3(0f, -_halfTap + _length * 0.5f, 0f);
                star.transform.localPosition = new Vector3(0f, -_halfTap + Mathf.Min(_length, _halfTap * 2f) * 0.5f, 0f);
            }
            SetAlpha(alpha);
        }

        /// <param name="y">Where the note's time is now: hitY + (time - Now) x speed.</param>
        public void Place(float x, float y) => transform.position = new Vector3(x, y, transform.position.z);

        /// <summary>The hold is being held: hide its part below the hit line (the scene's hit mask).</summary>
        public void SetHolding()
        {
            State = NoteState.Holding;
            body.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
        }

        public void SetMissed()
        {
            State = NoteState.Missed;
            body.maskInteraction = SpriteMaskInteraction.None;
            _missedFor = 0f;
            SetAlpha(missedBlinks > 0 ? alpha : missedAlpha);
        }

        private void Update()
        {
            if (State != NoteState.Missed || _missedFor >= missedBlinks * blinkTime) return;
            _missedFor += Time.unscaledDeltaTime;
            var blinking = _missedFor < missedBlinks * blinkTime;
            // Full, almost gone, full again in each blink.
            var bright = 0.5f + 0.5f * Mathf.Cos(_missedFor / blinkTime * 2f * Mathf.PI);
            SetAlpha(blinking ? Mathf.Lerp(BlinkLow, alpha, bright) : missedAlpha);
        }

        /// <summary>Revive: a missed or held note falls again. The eaten part of a held one stays hidden until ShowWhole.</summary>
        public void SetFalling()
        {
            State = NoteState.Falling;
            SetAlpha(alpha);
        }

        /// <summary>The note is above the hit line again: nothing of it has to be hidden.</summary>
        public void ShowWhole() => body.maskInteraction = SpriteMaskInteraction.None;

        /// <summary>Bottom of the note (world y) for a given y of its time line.</summary>
        public float Bottom(float y) => y - _halfTap;

        /// <summary>The tile left the hold before its end. The eaten part stays hidden by the hit mask while the rest fades out.</summary>
        public void SetDropped(double now)
        {
            State = NoteState.Dropped;
            _droppedAt = now;
        }

        /// <summary>Fade a dropped hold. True when it is gone.</summary>
        public bool FadeDropped(double now)
        {
            var t = dropFade > 0f ? (float)(now - _droppedAt) / dropFade : 1f;
            SetAlpha(alpha * (1f - Mathf.Clamp01(t)));
            return t >= 1f;
        }

        private void SetAlpha(float value)
        {
            foreach (var r in new[] { head, body, star })
            {
                var c = r.color;
                c.a = value;
                r.color = c;
            }
        }
    }
}
