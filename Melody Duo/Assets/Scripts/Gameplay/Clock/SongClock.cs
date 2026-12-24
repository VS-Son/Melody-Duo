using System;
using Audio;
using UnityEngine;

namespace Gameplay.Clock
{
    /// <summary>
    /// "Where is the music now", in seconds, taken from the audio clock (AudioSettings.dspTime), so notes never drift
    /// from the music. Advanced every frame by the real frame time and pulled gently towards the audio clock, because
    /// dspTime itself moves in audio-buffer steps (it would make the notes stutter).
    /// Everything that moves with the song reads Now (not called Time: that would hide UnityEngine.Time in this class).
    /// </summary>
    public sealed class SongClock : MonoBehaviour
    {
        [Tooltip("Empty = AudioManager.GameplayMusic, the source kept for the gameplay music.")]
        [SerializeField] private AudioSource source;
        [Tooltip("Player calibration, seconds: positive when the sound reaches the ears late (e.g. Bluetooth).")]
        [SerializeField] private float outputLatency;
        [Tooltip("Snap to the audio clock when further than this (seconds); closer drift is corrected smoothly.")]
        [SerializeField] private float snapDrift = 0.05f;

        private const double ScheduleAhead = 0.05; // PlayScheduled needs a moment to be sample-accurate

        private double _startDsp; // dspTime at which song time 0 is heard
        private double _now;      // smoothed song time, before latency
        private bool _running;
        private bool _paused;

        /// <summary>Song position in seconds (negative during the lead-in before the music starts).</summary>
        public double Now => _now - outputLatency;

        /// <summary>Started and not paused.</summary>
        public bool IsRunning => _running && !_paused;

        private void Awake()
        {
            if (source == null && AudioManager.Instance != null) source = AudioManager.Instance.GameplayMusic;
        }

        /// <summary>Start the song after a lead-in (seconds of silence, so the first notes can fall in).</summary>
        public void Play(AudioClip clip, double leadIn)
        {
            source.Stop();
            source.clip = clip;
            source.time = 0f;
            _startDsp = AudioSettings.dspTime + Math.Max(leadIn, ScheduleAhead);
            source.PlayScheduled(_startDsp);
            _now = AudioSettings.dspTime - _startDsp;
            _running = true;
            _paused = false;
        }

        public void Pause()
        {
            if (!_running || _paused) return;
            _paused = true;
            if (_now < 0) source.Stop(); // still in the lead-in: the music is only scheduled
            else source.Pause();
        }

        public void Resume()
        {
            if (!_running || !_paused) return;
            _paused = false;
            Seek(_now);
        }

        /// <summary>Jump to a song time (rewind on revive). Negative = a lead-in before the music.</summary>
        public void Seek(double songTime)
        {
            if (!_running) return;
            source.Stop();
            var at = AudioSettings.dspTime + ScheduleAhead;
            if (songTime >= 0)
            {
                source.time = (float)songTime;
                _startDsp = at - songTime;
                source.PlayScheduled(at);
            }
            else
            {
                source.time = 0f;
                _startDsp = AudioSettings.dspTime - songTime;
                source.PlayScheduled(_startDsp);
            }
            _now = songTime;
        }

        public void Stop()
        {
            if (source != null) source.Stop();
            _running = false;
            _paused = false;
        }

        private void Update()
        {
            if (!IsRunning) return;
            _now += Time.unscaledDeltaTime;
            var drift = AudioSettings.dspTime - _startDsp - _now;
            if (Math.Abs(drift) > snapDrift) _now += drift;
            else _now += drift * 0.1;
        }
    }
}
