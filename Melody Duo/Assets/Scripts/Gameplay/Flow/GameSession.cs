using Gameplay.Clock;
using Gameplay.Notes;
using UnityEngine;

namespace Gameplay.Flow
{
    /// <summary>
    /// One play of a song from start to result: load files, build the chart, start the clock,
    /// pause, lose, revive (rewind a few seconds), finish.
    /// </summary>
    public sealed class GameSession : MonoBehaviour
    {
        [SerializeField] private SongClock clock;
        [SerializeField] private NoteSpawner spawner;
        [Tooltip("Seconds the song goes back on revive.")]
        [SerializeField] private float rewindSeconds = 3f;

        // TODO (Bài 7):
        // public void StartSong(Song.Config.SongData song)   // SongFileLoader -> MidiChartReader -> ChartBuilder -> spawner.Begin -> clock.Play
        // public void Pause() / Resume()
        // public void Lose()
        // public void Revive()                              // clock.Seek(time - rewindSeconds); spawner.ResetTo(...)
        // private void Finish()                             // SongPrefs.SubmitResult, open Result
    }
}
