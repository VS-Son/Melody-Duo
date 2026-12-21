using UnityEngine;

namespace Gameplay.Clock
{
    /// <summary>
    /// "Where is the music now", in seconds, taken from the audio (AudioSettings.dspTime), not from Time.time,
    /// so notes never drift from the music. Everything that moves with the song reads Now from here (not called Time: that would hide UnityEngine.Time in this class).
    /// </summary>
    public sealed class SongClock : MonoBehaviour
    {
        [SerializeField] private AudioSource source;
        [Tooltip("Player calibration: positive when the sound reaches the ears late (e.g. Bluetooth).")]
        [SerializeField] private float outputLatency;

        /// <summary>Song position in seconds (negative during the lead-in before the music starts).</summary>
        public double Now { get; private set; }

        public bool IsPlaying { get; private set; }

        // TODO (Bài 4):
        // public void Play(AudioClip clip, double leadIn)   // schedule with source.PlayScheduled(AudioSettings.dspTime + leadIn)
        // public void Pause() / Resume()
        // public void Seek(double songTime)                  // used by rewind (Bài 7)
        // private void Update()                              // Now = dspTime - startDsp - outputLatency
    }
}
