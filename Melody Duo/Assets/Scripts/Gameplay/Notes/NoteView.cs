using Song.Chart;
using UnityEngine;

namespace Gameplay.Notes
{
    public enum NoteState
    {
        Falling,
        /// <summary>A caught hold: the head is gone, the body shrinks into the tile.</summary>
        Holding,
        /// <summary>Not caught: keeps falling, faded, until it leaves the screen.</summary>
        Missed,
    }

    /// <summary>
    /// One falling note (world sprites, sorting order 1000+ so they draw over the lane tiles, which use 0..~120). Pooled: Bind gives it new data,
    /// nothing is created or destroyed while playing. The transform sits on the head; a hold's body grows upwards.
    /// </summary>
    public sealed class NoteView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer head;
        [Tooltip("Sliced sprite, pivot in the centre.")]
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private SpriteRenderer star;

        [Header("Lane art (index 0 = left)")]
        [SerializeField] private Sprite[] heads = new Sprite[2];
        [SerializeField] private Sprite[] bodies = new Sprite[2];
        [SerializeField] private float missedAlpha = 0.35f;

        public NoteData Data { get; private set; }
        public NoteState State { get; set; }

        public void Bind(NoteData data)
        {
            Data = data;
            State = NoteState.Falling;
            var lane = Mathf.Clamp(data.lane, 0, 1);
            head.sprite = heads[lane];
            body.sprite = bodies[lane];
            body.gameObject.SetActive(data.isHold);
            star.gameObject.SetActive(data.isStar);
            SetAlpha(1f);
        }

        /// <param name="bottomY">The head, or the hit line while a hold is held.</param>
        /// <param name="topY">The end of a hold (same as bottomY for a tap).</param>
        public void Place(float x, float bottomY, float topY, bool showHead)
        {
            transform.position = new Vector3(x, bottomY, transform.position.z);
            head.enabled = showHead;
            star.enabled = showHead && Data.isStar;
            if (!Data.isHold) return;
            var length = Mathf.Max(0f, topY - bottomY);
            var scale = body.transform.localScale.y;
            body.transform.localPosition = new Vector3(0f, length * 0.5f, 0f);
            body.size = new Vector2(body.size.x, length / scale);
        }

        public void SetMissed()
        {
            State = NoteState.Missed;
            SetAlpha(missedAlpha);
        }

        private void SetAlpha(float alpha)
        {
            foreach (var r in new[] { head, body, star })
            {
                var c = r.color;
                c.a = alpha;
                r.color = c;
            }
        }
    }
}
