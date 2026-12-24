using System;
using Song.Chart;
using UnityEngine;

namespace Gameplay.Judge
{
    /// <summary>
    /// Notes are caught, not tapped: when a note reaches the hit line, the grade comes from how far the lane's tile
    /// is from the note sideways. Hold notes must then stay under the tile until they end.
    /// NoteSpawner reports here; score and tile effects listen to the events.
    /// </summary>
    public sealed class HitJudge : MonoBehaviour
    {
        [Tooltip("Tile centre within this distance (world units) of the note: Perfect.")]
        [SerializeField] private float perfectDistance = 0.15f;
        [Tooltip("Tile centre within this distance: caught (Good). Further: Miss. " +
                 "Keep it above half the column spacing (~0.28) and below the spacing (~0.57), so the next column misses.")]
        [SerializeField] private float catchDistance = 0.35f;

        /// <summary>A note reached the hit line (holds: their start).</summary>
        public event Action<NoteData, HitGrade> Judged;

        /// <summary>A caught hold ended: completed = held to the end, else the tile left it.</summary>
        public event Action<NoteData, bool> HoldEnded;

        public float CatchDistance => catchDistance;

        public HitGrade Grade(float distance) =>
            distance <= perfectDistance ? HitGrade.Perfect :
            distance <= catchDistance ? HitGrade.Good : HitGrade.Miss;

        public void Report(NoteData note, HitGrade grade) => Judged?.Invoke(note, grade);

        public void ReportHoldEnd(NoteData note, bool completed) => HoldEnded?.Invoke(note, completed);
    }
}
