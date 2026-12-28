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

        private float _length;   // hold strip length, world units
        private float _halfTap;  // half the height of a tap note, world units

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
            SetAlpha(missedAlpha);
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
