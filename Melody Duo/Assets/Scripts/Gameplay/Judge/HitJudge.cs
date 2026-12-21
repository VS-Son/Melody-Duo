using UnityEngine;

namespace Gameplay.Judge
{
    /// <summary>
    /// Decides Perfect / Good / Miss from the time difference between the note and the song clock
    /// when the note reaches the tile, plus whether the tile is under the note.
    /// </summary>
    public sealed class HitJudge : MonoBehaviour
    {
        [Tooltip("Seconds either side of the note time.")]
        [SerializeField] private float perfectWindow = 0.05f;
        [SerializeField] private float goodWindow = 0.12f;

        // TODO (Bài 6):
        // public event System.Action<HitGrade, Song.Chart.NoteData> Judged;
        // public HitGrade Grade(double timeError)        // |error| <= perfectWindow -> Perfect ...
        // hold notes: judged at the start, then must stay under the tile until the end
    }
}
