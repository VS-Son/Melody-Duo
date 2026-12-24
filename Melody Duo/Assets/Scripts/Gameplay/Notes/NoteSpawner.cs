using System.Collections.Generic;
using Gameplay.Clock;
using Gameplay.Judge;
using Song.Chart;
using UnityEngine;

namespace Gameplay.Notes
{
    /// <summary>
    /// Shows the notes near the hit line and places them from the song time every frame:
    /// y = hitY + (note.time - clock.Now) * speed. Notes are never moved step by step, so pause and rewind need no extra work.
    /// When a note reaches the line it is judged by where the lane's tile is (HitJudge).
    /// </summary>
    public sealed class NoteSpawner : MonoBehaviour
    {
        [SerializeField] private SongClock clock;
        [SerializeField] private NotePool pool;
        [SerializeField] private HitJudge judge;
        [Tooltip("World units per second.")]
        [SerializeField] private float speed = 4.5f;
        [Tooltip("Hit line height above the tiles' centre (world units).")]
        [SerializeField] private float hitLineOffset = 0.2f;
        [Tooltip("Outer / inner columns, as a fraction in from each end of the range a lane's tile can be dragged. Middle is halfway.")]
        [Range(0f, 0.5f)]
        [SerializeField] private float columnInset = 0.15f;
        [Tooltip("Notes appear / are removed this far outside the camera view (world units).")]
        [SerializeField] private float screenMargin = 0.5f;

        private readonly List<NoteView> _active = new();
        private readonly float[,] _columnX = new float[2, 3]; // [lane, NoteData.Inner/Middle/Outer]
        private SongChart _chart;
        private GameplayWorld _world;
        private Transform _root;
        private int _next;
        private float _hitY, _topY, _bottomY;

        /// <summary>Seconds a note takes from the top of the screen to the hit line.</summary>
        public float TravelTime => (_topY - _hitY) / speed;

        public void Begin(SongChart chart, GameplayWorld world)
        {
            Clear();
            _chart = chart;
            _world = world;
            _next = 0;

            if (_root == null)
            {
                _root = new GameObject("Notes").transform;
                _root.SetParent(world.transform, false);
            }
            pool.SetRoot(_root);

            var cam = Camera.main;
            _topY = cam.transform.position.y + cam.orthographicSize + screenMargin;
            _bottomY = cam.transform.position.y - cam.orthographicSize - screenMargin;
            _hitY = (world.TileY(0) + world.TileY(1)) * 0.5f + hitLineOffset;
            for (var lane = 0; lane < 2; lane++)
            {
                world.LaneRange(lane, out var min, out var max);
                // Left lane: outer = near the left edge. Right lane: outer = near the right edge.
                var innerEdge = lane == 0 ? max : min;
                var outerEdge = lane == 0 ? min : max;
                for (var column = 0; column < 3; column++)
                    _columnX[lane, column] = Mathf.Lerp(innerEdge, outerEdge, Mathf.Lerp(columnInset, 1f - columnInset, column * 0.5f));
            }
        }

        /// <summary>Remove every note from the screen.</summary>
        public void Clear()
        {
            foreach (var view in _active) pool.Release(view);
            _active.Clear();
            _chart = null;
        }

        // TODO (Bài 7): public void ResetTo(double songTime) for revive: clear, set _next to the first note after songTime.

        private float ColumnX(NoteData note) => _columnX[note.lane, Mathf.Clamp(note.column, 0, 2)];

        private void Update()
        {
            if (_chart == null || !clock.IsRunning) return; // paused: notes stay where they are
            var now = clock.Now;
            var notes = _chart.notes;
            while (_next < notes.Count && notes[_next].time <= now + TravelTime) Spawn(notes[_next++]);

            for (var i = _active.Count - 1; i >= 0; i--)
            {
                if (!Step(_active[i], now)) continue;
                pool.Release(_active[i]);
                _active.RemoveAt(i);
            }
        }

        private void Spawn(NoteData note)
        {
            var view = pool.Get();
            view.Bind(note);
            _active.Add(view);
        }

        /// <summary>Judge and place one note. True when it is done and can go back to the pool.</summary>
        private bool Step(NoteView view, double now)
        {
            var note = view.Data;
            var x = ColumnX(note);
            var headY = _hitY + (float)(note.time - now) * speed;
            var endY = note.isHold ? _hitY + (float)(note.EndTime - now) * speed : headY;

            switch (view.State)
            {
                case NoteState.Falling when now >= note.time:
                {
                    var grade = judge.Grade(Mathf.Abs(_world.TileX(note.lane) - x));
                    judge.Report(note, grade);
                    if (grade == HitGrade.Miss) view.SetMissed();
                    else if (note.isHold) view.State = NoteState.Holding;
                    else return true; // caught tap: gone into the tile
                    break;
                }
                case NoteState.Holding:
                    if (now >= note.EndTime)
                    {
                        judge.ReportHoldEnd(note, true);
                        return true;
                    }
                    if (Mathf.Abs(_world.TileX(note.lane) - x) > judge.CatchDistance)
                    {
                        judge.ReportHoldEnd(note, false);
                        view.SetMissed();
                    }
                    break;
                case NoteState.Missed when endY < _bottomY:
                    return true;
            }

            if (view.State == NoteState.Holding) view.Place(x, _hitY, endY, false);
            else view.Place(x, headY, endY, true);
            return false;
        }
    }
}
