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
    /// The screen width is split into 6 equal lanes (left tile: 0-2, right tile: 3-5); a note sits in the middle of its lane.
    /// When a note reaches the line it is judged by its distance from the tile (HitJudge). See Docs/cong-thuc-not-roi.md.
    /// </summary>
    public sealed class NoteSpawner : MonoBehaviour
    {
        public const int LaneCount = 6;

        [SerializeField] private SongClock clock;
        [SerializeField] private NotePool pool;
        [SerializeField] private HitJudge judge;
        [Tooltip("World units per second.")]
        [SerializeField] private float speed = 4.5f;
        [Tooltip("Hit line height above the tiles' centre (world units).")]
        [SerializeField] private float hitLineOffset = 0.4f;
        [Tooltip("Lane width in the skin art (px). Note sprites are drawn at the size they have in a lane this wide.")]
        [SerializeField] private float artLaneWidth = 180f;
        [Tooltip("Pulls the two outer notes of each side towards its middle note. 1 = even lanes, higher = closer, lower = further apart (distance = lane width x (2 - value)). The middle note stays in place. The catch zone is set apart, on HitJudge.")]
        [SerializeField, Range(0.5f, 1.5f)] private float laneOffset = 1f;
        [Tooltip("Notes appear this far above the top of the camera view (world units). Higher = created earlier; when they reach the hit line does not change.")]
        [SerializeField, Min(0f)] private float spawnMargin = 1.5f;
        [Tooltip("Missed notes are removed this far below the camera view (world units).")]
        [SerializeField] private float screenMargin = 0.5f;
        [Tooltip("For checking: a green line on each tile, at the height where notes are judged and as wide as its catch zone. A note is caught when its centre is within the line. Editor and Development Build only.")]
        [SerializeField] private bool showHitLines = true;

        private readonly List<NoteView> _active = new();
        private SongChart _chart;
        private NoteSkinEntry _skin;
        private GameplayWorld _world;
        private Transform _root;
        private SpriteMask _hitMask;
        private readonly float[] _previousTileX = new float[2]; // per tile, at _previousNow
        private double _previousNow;
        private int _next;
        private float _hitY, _topY, _bottomY, _left, _laneWidth, _scale;

        /// <summary>Seconds a note takes from where it appears (above the screen) to the hit line.</summary>
        public float TravelTime => (_topY - _hitY) / speed;

        public float LaneWidth => _laneWidth;

        public void Begin(SongChart chart, GameplayWorld world, NoteSkinEntry skin)
        {
            Clear();
            _chart = chart;
            _world = world;
            _skin = skin;
            _next = 0;

            if (_root == null)
            {
                _root = new GameObject("Notes").transform;
                _root.SetParent(world.transform, false);
            }
            pool.SetRoot(_root);
            SetVisible(true);

            var cam = Camera.main;
            var camPos = cam.transform.position;
            var halfWidth = cam.orthographicSize * cam.aspect;
            _topY = camPos.y + cam.orthographicSize + spawnMargin;
            _bottomY = camPos.y - cam.orthographicSize - screenMargin;
            _left = camPos.x - halfWidth;
            _laneWidth = halfWidth * 2f / LaneCount;
            _scale = 100f * _laneWidth / artLaneWidth;
            _hitY = HitLineY();
            PlaceHitMask();
            _previousNow = clock.Now;
            RememberTiles();
        }

        /// <summary>Remove every note from the screen.</summary>
        public void Clear()
        {
            foreach (var view in _active) pool.Release(view);
            _active.Clear();
            _chart = null;
        }

        /// <summary>Hide or show every note at once (behind the revive popup).</summary>
        public void SetVisible(bool visible)
        {
            if (_root != null) _root.gameObject.SetActive(visible);
        }

        /// <summary>
        /// Revive: a missed tap can be caught again, like the notes not judged yet; a missed hold is gone for good.
        /// A hold that was being held at the mistake falls again from its start. Notes already eaten do not come back.
        /// </summary>
        public void ForgetMiss()
        {
            for (var i = _active.Count - 1; i >= 0; i--)
            {
                var view = _active[i];
                if (view.State == NoteState.Holding || (view.State == NoteState.Missed && !view.Data.isHold)) view.SetFalling();
                if (view.State == NoteState.Falling) continue;
                pool.Release(view);
                _active.RemoveAt(i);
            }
        }

        /// <summary>Place the notes for a song time without judging them (they slide back up while the clock is stopped).</summary>
        public void ShowAt(double songTime)
        {
            foreach (var view in _active)
            {
                var y = _hitY + (float)(view.Data.time - songTime) * speed;
                view.Place(LaneX(view.Data), y);
                if (view.Bottom(y) >= _hitY) view.ShowWhole();
            }
        }

        /// <summary>Lane 0..5 from left to right. Left tile: outer, middle, inner; right tile: inner, middle, outer.</summary>
        public static int ScreenLane(NoteData note) => note.lane == 0 ? 2 - note.column : 3 + note.column;

        private float LaneX(NoteData note)
        {
            var lane = ScreenLane(note);
            var middle = note.lane == 0 ? 1 : 4; // middle lane of this side: the fixed centre
            return _left + (middle + 0.5f) * _laneWidth + (lane - middle) * LaneSpacing;
        }

        /// <summary>Distance between neighbouring notes of one side.</summary>
        private float LaneSpacing => _laneWidth * (2f - laneOffset);

        private void Update()
        {
            if (_chart == null) return;
            FollowTiles();
            if (!clock.IsRunning) // paused: notes stay where they are
            {
                RememberTiles(); // a tile moved during the pause did not slide there while the song played
                return;
            }
            var now = clock.Now;
            var notes = _chart.notes;
            while (_next < notes.Count && notes[_next].time <= now + TravelTime) Spawn(notes[_next++]);

            // A miss stops the clock: the notes left in this frame wait too and are judged after the revive.
            for (var i = _active.Count - 1; i >= 0 && clock.IsRunning; i--)
            {
                if (!Step(_active[i], now)) continue;
                pool.Release(_active[i]);
                _active.RemoveAt(i);
            }
            _previousNow = now;
            RememberTiles();
        }

        private float HitLineY() => (_world.TileY(0) + _world.TileY(1)) * 0.5f + hitLineOffset;

        // The line is tied to the tiles all the time, not only when a song starts: a changed Hit Line Offset or a tile
        // placed again shows at once, instead of making the line jump at the next replay.
        private void FollowTiles()
        {
            var y = HitLineY();
            if (Mathf.Approximately(y, _hitY)) return;
            _hitY = y;
            PlaceHitMask();
        }

        private void RememberTiles()
        {
            for (var lane = 0; lane < _previousTileX.Length; lane++) _previousTileX[lane] = _world.TileX(lane);
        }

        /// <summary>
        /// Distance from the tile to the note at the exact moment the note met the line, which is between the previous frame
        /// and this one: after a freeze the tile may already have left. The tile is assumed to slide evenly in between.
        /// The position now counts too (the nearer one wins), because the real finger path during a freeze is unknown.
        /// </summary>
        private float HitDistance(NoteData note, float x, double now)
        {
            var tileX = _world.TileX(note.lane);
            var distance = Mathf.Abs(tileX - x);
            if (now <= _previousNow || note.time < _previousNow) return distance; // first frame or a rewind
            var t = (float)((note.time - _previousNow) / (now - _previousNow));
            return Mathf.Min(distance, Mathf.Abs(Mathf.Lerp(_previousTileX[note.lane], tileX, t) - x));
        }

        private void Spawn(NoteData note)
        {
            var view = pool.Get();
            view.Bind(note, _skin.Side(note.lane), _skin.holdFill, _scale, note.duration * speed);
            _active.Add(view);
        }

        /// <summary>Judge and place one note. True when it is done and can go back to the pool.</summary>
        private bool Step(NoteView view, double now)
        {
            var note = view.Data;
            var x = LaneX(note);
            var y = _hitY + (float)(note.time - now) * speed;
            var distance = Mathf.Abs(_world.TileX(note.lane) - x);

            switch (view.State)
            {
                case NoteState.Falling when now >= note.time:
                {
                    var grade = judge.Grade(HitDistance(note, x, now), _world.TileWidth(note.lane));
                    judge.Report(note, grade);
                    if (grade == HitGrade.Miss) view.SetMissed();
                    else if (note.isHold) view.SetHolding();
                    else return true; // caught tap: gone into the tile
                    break;
                }
                case NoteState.Holding:
                    if (now >= note.EndTime)
                    {
                        judge.ReportHoldEnd(note, true);
                        return true;
                    }
                    if (!judge.InCatchZone(distance, _world.TileWidth(note.lane)))
                    {
                        judge.ReportHoldEnd(note, false);
                        view.SetDropped(now);
                    }
                    break;
                case NoteState.Dropped when view.FadeDropped(now):
                    return true;
                case NoteState.Missed when view.Top(y) < _bottomY:
                    return true;
            }

            view.Place(x, y);
            return false;
        }

        // Everything below the hit line, so a held strip slides into the tile instead of being squashed.
        private void PlaceHitMask()
        {
            var halfWidth = _laneWidth * LaneCount * 0.5f;
            var centreX = _left + halfWidth;
            if (_hitMask == null)
            {
                _hitMask = new GameObject("HitMask").AddComponent<SpriteMask>();
                _hitMask.sprite = UnitSquare("HitMask");
                _hitMask.transform.SetParent(_root, false);
            }
            var height = _hitY - _bottomY;
            _hitMask.transform.position = new Vector3(centreX, _bottomY + height * 0.5f, 0f);
            _hitMask.transform.localScale = new Vector3(halfWidth * 2f + 1f, height, 1f);
        }

        // White 1 x 1 world unit sprite.
        private static Sprite UnitSquare(string spriteName)
        {
            var texture = Texture2D.whiteTexture;
            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), texture.width);
            sprite.name = spriteName;
            return sprite;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private const float HitLineThickness = 0.04f;
        private const int HitLineOrder = 2000; // above the tiles and the notes
        private readonly SpriteRenderer[] _hitLines = new SpriteRenderer[2];

        // After the tiles were dragged this frame.
        private void LateUpdate()
        {
            var visible = showHitLines && _chart != null;
            for (var lane = 0; lane < _hitLines.Length; lane++)
            {
                var line = _hitLines[lane];
                if (line == null)
                {
                    if (!visible) continue;
                    line = _hitLines[lane] = new GameObject("HitLine_" + lane).AddComponent<SpriteRenderer>();
                    line.transform.SetParent(_world.transform, false);
                    line.sprite = UnitSquare("HitLine");
                    line.color = Color.green;
                    line.sortingOrder = HitLineOrder;
                }
                line.enabled = visible;
                if (!visible) continue;
                line.transform.position = new Vector3(_world.TileX(lane), _hitY, 0f);
                line.transform.localScale = new Vector3(judge.CatchReach(_world.TileWidth(lane)) * 2f, HitLineThickness, 1f);
            }
        }
#endif

#if UNITY_EDITOR
        // Play mode, Gizmos on: each tile's catch zone (green) and Perfect zone (yellow) on the hit line, and the 6 note centres (white).
        // A note is caught when its white line is inside the green frame.
        private void OnDrawGizmos()
        {
            if (!Application.isPlaying || _chart == null || _world == null || judge == null) return;
            const float height = 0.6f;
            for (var lane = 0; lane < 2; lane++)
            {
                var width = _world.TileWidth(lane);
                var centre = new Vector3(_world.TileX(lane), _hitY, 0f);
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(centre, new Vector3(judge.CatchReach(width) * 2f, height, 0f));
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireCube(centre, new Vector3(judge.PerfectReach(width) * 2f, height * 0.8f, 0f));

                Gizmos.color = Color.white;
                var middle = _left + ((lane == 0 ? 1 : 4) + 0.5f) * _laneWidth;
                for (var side = -1; side <= 1; side++)
                {
                    var x = middle + side * LaneSpacing;
                    Gizmos.DrawLine(new Vector3(x, _hitY - height * 0.5f), new Vector3(x, _hitY + height * 0.5f));
                }
            }
        }
#endif
    }
}
