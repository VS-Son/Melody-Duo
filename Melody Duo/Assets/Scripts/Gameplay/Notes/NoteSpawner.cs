using Gameplay.Clock;
using Song.Chart;
using UnityEngine;

namespace Gameplay.Notes
{
    /// <summary>
    /// Shows the notes that are near the hit line and places them from the song time:
    /// y = hitLineY + (note.time - clock.Now) * speed. Notes are not moved step by step, so pause and rewind are free.
    /// </summary>
    public sealed class NoteSpawner : MonoBehaviour
    {
        [SerializeField] private SongClock clock;
        [SerializeField] private NotePool pool;
        [Tooltip("World units per second.")]
        [SerializeField] private float speed = 6f;
        [SerializeField] private float hitLineY = -3f;

        private SongChart _chart;

        public void Begin(SongChart chart)
        {
            _chart = chart;
            // TODO (Bài 5): reset the index of the next note to spawn
        }

        // TODO (Bài 5):
        // private void Update()
        //   1. spawn every note whose time < clock.Now + lookAhead (lookAhead = screen height / speed)
        //   2. place each active note with the formula above (x from lane + outer, see GameplayWorld lane limits)
        //   3. release notes that are past the bottom of the screen (after the judge had its chance)
        // public void ResetTo(double songTime)   // rewind (Bài 7): release all, respawn the window around songTime
    }
}
