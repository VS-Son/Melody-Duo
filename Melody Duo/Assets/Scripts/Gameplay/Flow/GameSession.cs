using System;
using System.Collections.Generic;
using Audio;
using Gameplay.Clock;
using Gameplay.Judge;
using Gameplay.Notes;
using Song.Chart;
using Song.Config;
using Song.Loading;
using UnityEngine;

namespace Gameplay.Flow
{
    /// <summary>
    /// One play of a song: load its files, build the chart, start the clock and the notes, keep the score, finish.
    /// Lives on the Gameplay screen; the screen calls StartSong on Open and Stop on Close.
    /// </summary>
    public sealed class GameSession : MonoBehaviour
    {
        [SerializeField] private SongConfig songConfig;
        [SerializeField] private SongClock clock;
        [SerializeField] private NoteSpawner spawner;
        [SerializeField] private HitJudge judge;
        [SerializeField] private NoteSkinConfig noteSkins;
        [Tooltip("Seconds of silence at least before the music, so the first notes can fall in.")]
        [SerializeField] private float minLeadIn = 0.5f;
        [Tooltip("Seconds after the music and the last note before the result.")]
        [SerializeField] private float endDelay = 1f;
        [Tooltip("Played instead when the chosen song cannot be loaded (no network, broken link). Empty = none.")]
        [SerializeField] private string fallbackSongId = "Believer_ImagineDragons_Tutorial";

        private GameplayWorld _world;
        private SongLease _lease;
        private int _generation; // drops callbacks of a song that was stopped or replaced
        private double _endTime;
        private readonly NoteProgress _progress = new();
        private bool _playing;

        public ScoreKeeper Score { get; } = new();
        public SongData Song { get; private set; }

        /// <summary>Eaten notes of the song, 0..1 (see NoteProgress: a lost note is made up for by the next caught one).</summary>
        public float Progress => _progress.At(clock.Now);

        /// <summary>The song ended (result saved).</summary>
        public event Action Finished;

        private void OnEnable()
        {
            judge.Judged += OnJudged;
            judge.HoldEnded += OnHoldEnded;
        }

        private void OnDisable()
        {
            judge.Judged -= OnJudged;
            judge.HoldEnded -= OnHoldEnded;
        }

        /// <summary>The player's chosen song (SongPrefs.Selected), else the first listed one.</summary>
        public void StartSelected(GameplayWorld world) => StartSong(songConfig.Resolve(SongPrefs.Selected), world);

        public void StartSong(SongData song, GameplayWorld world)
        {
            Stop();
            _world = world;
            Song = song;
            _progress.Reset(0);
            Score.Reset();
            var audio = AudioManager.Instance;
            audio.StopPreview();
            var generation = _generation;
            var lease = audio.Songs.Acquire(song,
                l => { if (generation == _generation) OnLoaded(l); },
                e => { if (generation == _generation) OnLoadFailed(e); });
            if (generation == _generation) _lease = lease;
        }

        /// <summary>Stop the music, remove the notes, give the song back to the library.</summary>
        public void Stop()
        {
            _generation++;
            _playing = false;
            clock.Stop();
            spawner.Clear();
            if (_world != null)
                foreach (var tile in _world.tiles)
                    if (tile != null) tile.EndHold();
            if (AudioManager.Instance != null) AudioManager.Instance.Songs.Release(_lease);
            _lease = null;
        }

        private void OnLoaded(SongLease lease)
        {
            _lease = lease;
            var files = lease.Files;
            var markers = new List<ChartMarker>();
            var chart = ChartBuilder.Build(MidiChartReader.Read(files.chart, markers), markers);
            if (chart.Count == 0)
            {
                OnLoadFailed($"{Song.id}: the chart has no playable notes.");
                return;
            }

            spawner.Begin(chart, _world, noteSkins.Resolve(NoteSkinProgress.Selected));
            var leadIn = Mathf.Max(minLeadIn, spawner.TravelTime - chart.notes[0].time + 0.2f);
            _progress.Reset(chart.Count);
            _endTime = Mathf.Max(chart.EndTime, files.audio.length) + endDelay;
            clock.Play(files.audio, leadIn);
            _playing = true;
        }

        private void OnLoadFailed(string error)
        {
            _lease = null;
            Debug.LogError("[GameSession] " + error, this);
            var fallback = songConfig.Find(fallbackSongId);
            if (fallback == null || fallback == Song) return;
            Debug.LogWarning($"[GameSession] Playing {fallback.id} instead.", this);
            StartSong(fallback, _world);
        }

        private void Update()
        {
            if (_playing && clock.Now >= _endTime) Finish();
        }

        private void Finish()
        {
            _playing = false;
            SongPrefs.SubmitResult(Song.id, Score.Score, Score.Stars);
            Finished?.Invoke();
        }

        // Phone call, home button: the music stops with the app, so the song must wait too.
        private void OnApplicationPause(bool paused)
        {
            if (!_playing) return;
            if (paused) clock.Pause();
            else clock.Resume();
        }

        private void OnJudged(NoteData note, HitGrade grade)
        {
            Score.Add(grade);
            _progress.Judged(note, grade);
            if (grade == HitGrade.Miss) return;
            var tile = _world.tiles[note.lane];
            if (tile == null) return;
            if (note.isHold) tile.BeginHold();
            else tile.Tap();
        }

        private void OnHoldEnded(NoteData note, bool completed)
        {
            _progress.HoldEnded(note, completed, clock.Now);
            var tile = _world.tiles[note.lane];
            if (tile != null) tile.EndHold();
            if (!completed) Score.BreakCombo();
        }
    }
}
