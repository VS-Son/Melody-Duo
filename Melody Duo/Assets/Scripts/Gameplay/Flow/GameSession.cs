using System;
using System.Collections.Generic;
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
        [SerializeField] private SongFileLoader loader;
        [SerializeField] private SongClock clock;
        [SerializeField] private NoteSpawner spawner;
        [SerializeField] private HitJudge judge;
        [Tooltip("Seconds of silence at least before the music, so the first notes can fall in.")]
        [SerializeField] private float minLeadIn = 0.5f;
        [Tooltip("Seconds after the music and the last note before the result.")]
        [SerializeField] private float endDelay = 1f;
        [Tooltip("Played instead when the chosen song cannot be loaded (no network, broken link). Empty = none.")]
        [SerializeField] private string fallbackSongId = "Believer_ImagineDragons_Tutorial";

        private GameplayWorld _world;
        private SongFiles _files;
        private Coroutine _loading;
        private double _endTime;
        private bool _playing;

        public ScoreKeeper Score { get; } = new();
        public SongData Song { get; private set; }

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
            Score.Reset();
            _loading = StartCoroutine(loader.Load(song, OnLoaded, OnLoadFailed));
        }

        /// <summary>Stop the music, remove the notes, free a downloaded clip.</summary>
        public void Stop()
        {
            if (_loading != null) StopCoroutine(_loading);
            _loading = null;
            _playing = false;
            clock.Stop();
            spawner.Clear();
            if (_world != null)
                foreach (var tile in _world.tiles)
                    if (tile != null) tile.EndHold();
            // Clips opened from the cache are new objects; embedded ones are assets and must not be destroyed.
            if (_files != null && _files.source != SongSource.Embedded && _files.audio != null) Destroy(_files.audio);
            _files = null;
        }

        private void OnLoaded(SongFiles files)
        {
            _loading = null;
            _files = files;
            var markers = new List<ChartMarker>();
            var chart = ChartBuilder.Build(MidiChartReader.Read(files.chart, markers), markers);
            if (chart.Count == 0)
            {
                OnLoadFailed($"{Song.id}: the chart has no playable notes.");
                return;
            }

            spawner.Begin(chart, _world);
            var leadIn = Mathf.Max(minLeadIn, spawner.TravelTime - chart.notes[0].time + 0.2f);
            _endTime = Mathf.Max(chart.EndTime, files.audio.length) + endDelay;
            clock.Play(files.audio, leadIn);
            _playing = true;
        }

        private void OnLoadFailed(string error)
        {
            _loading = null;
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
            if (grade == HitGrade.Miss) return;
            var tile = _world.tiles[note.lane];
            if (tile == null) return;
            if (note.isHold) tile.BeginHold();
            else tile.Tap();
        }

        private void OnHoldEnded(NoteData note, bool completed)
        {
            var tile = _world.tiles[note.lane];
            if (tile != null) tile.EndHold();
            if (!completed) Score.BreakCombo();
        }
    }
}
