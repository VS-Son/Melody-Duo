using System.Collections.Generic;
using Song.Chart;
using UnityEngine;

namespace Gameplay.Judge
{
    /// <summary>
    /// Song progress counted in eaten notes: every note of the chart is one equal step.
    /// A tap adds its step when caught, a hold adds it bit by bit while held. A missed note, or the rest of a hold let go
    /// early, does not move the bar but is owed: the next caught note pays it back, so the bar is at the right place again.
    /// </summary>
    public sealed class NoteProgress
    {
        private readonly List<NoteData> _held = new(); // at most one per tile
        private int _total;
        private float _eaten; // steps shown on the bar, without the holds being held now
        private float _owed;  // steps lost since the last caught note

        public void Reset(int noteCount)
        {
            _total = noteCount;
            _eaten = _owed = 0f;
            _held.Clear();
        }

        public void Judged(NoteData note, HitGrade grade)
        {
            if (grade == HitGrade.Miss)
            {
                _owed += 1f;
                return;
            }
            _eaten += _owed;
            _owed = 0f;
            if (note.isHold) _held.Add(note);
            else _eaten += 1f;
        }

        public void HoldEnded(NoteData note, bool completed, double now)
        {
            if (!_held.Remove(note)) return;
            var part = completed ? 1f : HeldPart(note, now);
            _eaten += part;
            _owed += 1f - part;
        }

        /// <summary>A hold that was being held will fall again: its part so far does not count.</summary>
        public void Uncatch(NoteData note) => _held.Remove(note);

        /// <summary>0..1 at a song time (seconds).</summary>
        public float At(double now)
        {
            if (_total == 0) return 0f;
            var steps = _eaten;
            foreach (var note in _held) steps += HeldPart(note, now);
            return Mathf.Clamp01(steps / _total);
        }

        private static float HeldPart(NoteData note, double now) =>
            note.duration > 0f ? Mathf.Clamp01((float)(now - note.time) / note.duration) : 1f;
    }
}
