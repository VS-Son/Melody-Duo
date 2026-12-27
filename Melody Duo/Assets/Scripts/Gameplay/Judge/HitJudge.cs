using System;
using Song.Chart;
using UnityEngine;

namespace Gameplay.Judge
{
    /// <summary>
    /// Notes are caught, not tapped. Each tile has a catch zone centred on it, Catch Width times as wide as the tile; when a
    /// note reaches the hit line it is caught if its centre is in that zone. Hold notes must then stay in the zone to the end.
    /// NoteSpawner reports here; score and tile effects listen to the events.
    /// </summary>
    public sealed class HitJudge : MonoBehaviour
    {
        [Tooltip("Width of the catch zone, as a ratio of the tile width. 1 = as wide as the tile. Does not depend on Lane Offset. Too wide: one tile position catches notes of several lanes.")]
        [Range(0.2f, 3f)]
        [SerializeField] private float catchWidth = 1f;
        [Tooltip("Note centre within this fraction of the tile width from the tile centre: Perfect. The rest of the catch zone: Good.")]
        [Range(0f, 0.5f)]
        [SerializeField] private float perfectFraction = 0.2f;

        /// <summary>A note reached the hit line (holds: their start).</summary>
        public event Action<NoteData, HitGrade> Judged;

        /// <summary>A caught hold ended: completed = held to the end, else the tile left its lane.</summary>
        public event Action<NoteData, bool> HoldEnded;

        /// <summary>Furthest a note centre may be from the tile centre and still be caught (world units).</summary>
        public float CatchReach(float tileWidth) => tileWidth * catchWidth * 0.5f;

        /// <summary>Furthest a note centre may be from the tile centre for a Perfect (world units), never outside the catch zone.</summary>
        public float PerfectReach(float tileWidth) => Mathf.Min(tileWidth * perfectFraction, CatchReach(tileWidth));

        public bool InCatchZone(float distance, float tileWidth) => distance <= CatchReach(tileWidth);

        public HitGrade Grade(float distance, float tileWidth) =>
            distance <= PerfectReach(tileWidth) ? HitGrade.Perfect :
            InCatchZone(distance, tileWidth) ? HitGrade.Good : HitGrade.Miss;

        public void Report(NoteData note, HitGrade grade) => Judged?.Invoke(note, grade);

        public void ReportHoldEnd(NoteData note, bool completed) => HoldEnded?.Invoke(note, completed);
    }
}
