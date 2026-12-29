using System;
using System.Collections;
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
        [Tooltip("Played instead when the chosen song cannot be loaded (broken link, bad file; without a connection the player is asked to retry). Empty = none.")]
        [SerializeField] private string fallbackSongId = "Believer_ImagineDragons_Tutorial";

        [Header("Revive")]
        [Tooltip("A missed note stops the song and asks to revive. Off = a miss only breaks the combo.")]
        [SerializeField] private bool missEndsSong = true;
        [Tooltip("Seconds the stopped game stays visible before the question, so the player sees which note was missed.")]
        [SerializeField, Min(0f)] private float askDelay = 0.6f;
        [Tooltip("The song goes on from this many seconds before the missed note (or before the start of a hold the other hand was holding).")]
        [SerializeField, Min(0f)] private float reviveRewind = 3f;
        [Tooltip("Seconds the notes take to slide back up after a revive, before the music goes on. 0 = at once.")]
        [SerializeField, Min(0f)] private float slideUpTime = 0.8f;

        private GameplayWorld _world;
        private SongLease _lease;
        private int _generation; // drops callbacks of a song that was stopped or replaced
        private double _endTime;
        private readonly NoteProgress _progress = new();
        private bool _playing;
        private bool _slidingUp;
        private float _missTime;
        private readonly Dictionary<NoteData, HitGrade> _held = new(); // holds being held now, with the grade of their catch
        private float _resumeAt;
        private ScoreKeeper.Snapshot _beforeMiss;

        public ScoreKeeper Score { get; } = new();
        public SongData Song { get; private set; }

        /// <summary>Eaten notes of the song, 0..1 (see NoteProgress: a lost note is made up for by the next caught one).</summary>
        public float Progress => _progress.At(clock.Now);

        /// <summary>Best score on this song before this play.</summary>
        public int PreviousBest { get; private set; }

        /// <summary>Stopped by a missed note, until Revive or GiveUp.</summary>
        public bool IsFailed { get; private set; }

        /// <summary>The song is being loaded; nothing plays yet.</summary>
        public bool IsLoading { get; private set; }

        public float LoadProgress => AudioManager.Instance != null ? AudioManager.Instance.Songs.Progress(Song) : 0f;

        /// <summary>Stopped by the player, until Resume.</summary>
        public bool IsPaused { get; private set; }

        /// <summary>The song ended (result saved).</summary>
        public event Action Finished;

        /// <summary>A note was missed: answer with Revive or GiveUp.</summary>
        public event Action Failed;

        /// <summary>The song has to be downloaded and the server cannot be reached: Retry or leave.</summary>
        public event Action NoConnection;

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
            PreviousBest = SongPrefs.BestScore(song.id);
            _progress.Reset(0);
            _held.Clear();
            Score.Reset();
            var audio = AudioManager.Instance;
            audio.StopPreview();
            var generation = _generation;
            IsLoading = true;
            var lease = audio.Songs.Acquire(song,
                l => { if (generation == _generation) OnLoaded(l); },
                e => { if (generation == _generation) OnLoadFailed(e); });
            if (generation == _generation) _lease = lease;
        }

        /// <summary>Load the same song again after NoConnection.</summary>
        public void Retry() => StartSong(Song, _world);

        /// <summary>False when there is nothing to pause (loading, missed note, end of the song).</summary>
        public bool Pause()
        {
            if (!_playing || IsFailed || _slidingUp || IsPaused) return false;
            IsPaused = true;
            clock.Pause();
            return true;
        }

        public void Resume()
        {
            if (!IsPaused) return;
            IsPaused = false;
            clock.Resume();
        }

        /// <summary>Stop the music, remove the notes, give the song back to the library.</summary>
        public void Stop()
        {
            _generation++;
            _playing = false;
            IsFailed = _slidingUp = IsPaused = IsLoading = false;
            StopAllCoroutines();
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
            IsLoading = false;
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
            IsLoading = false;
            if (error.Contains(SongFileLoader.NoConnection))
            {
                Debug.LogWarning("[GameSession] " + error, this);
                NoConnection?.Invoke();
                return;
            }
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

        private void Fail(NoteData note)
        {
            IsFailed = true;
            _missTime = note.time;
            clock.Pause();
            foreach (var tile in _world.tiles)
                if (tile != null) tile.EndHold();
            StartCoroutine(AskRevive());
        }

        private IEnumerator AskRevive()
        {
            yield return new WaitForSecondsRealtime(askDelay);
            spawner.SetVisible(false);
            Failed?.Invoke();
        }

        /// <summary>Go on after a miss: the miss is forgotten, the notes slide back up and the song plays again from a little before it.</summary>
        public void Revive()
        {
            if (!IsFailed) return;
            IsFailed = false;
            Score.Restore(_beforeMiss);
            // Holds held by the other hand are not lost: they fall again, so their catch is taken back and
            // the song goes back to before their start.
            _resumeAt = _missTime;
            foreach (var held in _held)
            {
                Score.Undo(held.Value);
                _progress.Uncatch(held.Key);
                _resumeAt = Mathf.Min(_resumeAt, held.Key.time);
            }
            _held.Clear();
            _resumeAt -= reviveRewind;
            spawner.ForgetMiss();
            spawner.SetVisible(true);
            StartCoroutine(SlideUp());
        }

        // The tiles can already be dragged here, so the player gets ready while the notes go up.
        private IEnumerator SlideUp()
        {
            _slidingUp = true;
            var from = clock.Now;
            var to = (double)_resumeAt;
            for (var t = 0f; t < slideUpTime; t += Time.unscaledDeltaTime)
            {
                spawner.ShowAt(from + (to - from) * Mathf.SmoothStep(0f, 1f, t / slideUpTime));
                yield return null;
            }
            spawner.ShowAt(to);
            clock.Seek(to);
            clock.Resume();
            _slidingUp = false;
        }

        /// <summary>End the song at the miss: the score counts for the best score, but gives no stars.</summary>
        public void GiveUp()
        {
            if (!IsFailed) return;
            _playing = false;
            SongPrefs.SubmitResult(Song.id, Score.Score, 0);
        }

        // Phone call, home button: the music stops with the app, so the song must wait too.
        private void OnApplicationPause(bool paused)
        {
            if (!_playing || IsFailed || _slidingUp || IsPaused) return;
            if (paused) clock.Pause();
            else clock.Resume();
        }

        private void OnJudged(NoteData note, HitGrade grade)
        {
            var fails = grade == HitGrade.Miss && missEndsSong;
            if (fails) _beforeMiss = new ScoreKeeper.Snapshot(Score);
            Score.Add(grade);
            if (fails)
            {
                // A tap is judged again after a revive. A hold does not come back: the next caught note makes up for its step.
                if (note.isHold) _progress.Judged(note, grade);
                Fail(note);
                return;
            }
            _progress.Judged(note, grade);
            if (grade == HitGrade.Miss) return;
            if (note.isHold) _held[note] = grade;
            var tile = _world.tiles[note.lane];
            if (tile == null) return;
            if (note.isHold) tile.BeginHold();
            else tile.Tap();
        }

        private void OnHoldEnded(NoteData note, bool completed)
        {
            _held.Remove(note);
            _progress.HoldEnded(note, completed, clock.Now);
            var tile = _world.tiles[note.lane];
            if (tile != null) tile.EndHold();
            if (!completed) Score.BreakCombo();
        }
    }
}
