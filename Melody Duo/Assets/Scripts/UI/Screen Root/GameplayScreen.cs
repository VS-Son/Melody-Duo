using Gameplay;
using TileTrioL3;
using UI.Base;
using UI.Core;
using UI.State;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI.Screen_Root
{
    public class GameplayScreen : UIScreen
    {
        [Tooltip("Placeholder until real gameplay exists: open Result after this many seconds. 0 = off.")]
        [SerializeField] private float autoFinishAfter = 6f;

        [Header("Gameplay world (scene object GameplayWorld: background + lane tiles)")]
        [Tooltip("Tile skins. Each lane keeps the skin of the tile placed in the scene unless the player chose one (TileSkinSelection).")]
        [SerializeField] private TileSkinConfig skinConfig;
        [Tooltip("UI rects marking where each tile is centred (left lane, right lane). Keep them on the Action Phase pads so tiles do not jump between the two screens. Size: GameplayWorld.tileScale.")]
        [SerializeField] private RectTransform[] tileAnchors;

        private GameplayWorld _world;
        // Finger id -> lane it drags. Mouse uses MouseId.
        private readonly Dictionary<int, int> _dragLanes = new();
        private const int MouseId = -1;
        private float _time;
        private bool _finished;

        /// <summary>Lane tiles (index 0 = left lane). Gameplay calls Tap / BeginHold / EndHold on them.</summary>
        public TrioTilePlayer[] Tiles => World != null ? World.tiles : null;

        private GameplayWorld World
        {
            get
            {
                if (_world == null) _world = FindObjectOfType<GameplayWorld>(true);
                return _world;
            }
        }

        public override void Open()
        {
            base.Open();
            // Menu tile animations are not needed in gameplay (usually already freed by Action Phase).
            UI.Widgets.TileIdleView.ReleaseHidden();
            _time = 0f;
            _finished = false;
            _dragLanes.Clear();
            ShowWorld(true);
        }

        public override void Close()
        {
            ShowWorld(false);
            base.Close();
        }

        private void ShowWorld(bool visible)
        {
            var world = World;
            if (world == null)
            {
                if (visible) Debug.LogError("GameplayWorld not found in the scene.", this);
                return;
            }
            // Coming from Action Phase (still the current screen while this one opens): keep the tiles where the player dragged them.
            if (visible) world.Show(skinConfig, tileAnchors, UIManager.CurrentScreen == UIScreenType.ActionPhaseScreen);
            else world.Hide();
        }

        private void Update()
        {
            DragTiles();
            if (_finished || autoFinishAfter <= 0f) return;
            _time += Time.deltaTime;
            if (_time >= autoFinishAfter) Finish();
        }

        // A finger on one half of the screen drags that half's tile left and right until it lifts.
        private void DragTiles()
        {
            var world = World;
            if (world == null) return;
            if (Input.touchCount > 0)
            {
                for (var i = 0; i < Input.touchCount; i++)
                {
                    var t = Input.GetTouch(i);
                    Track(world, t.fingerId, t.position.x, t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled);
                }
            }
            else if (Input.GetMouseButton(0) || Input.GetMouseButtonUp(0))
            {
                Track(world, MouseId, Input.mousePosition.x, Input.GetMouseButtonUp(0));
            }
        }

        // A finger is taken the first time it is seen, also one already down when the screen opened
        // (the player holds the Action Phase pads into Gameplay and keeps dragging).
        private void Track(GameplayWorld world, int id, float x, bool ended)
        {
            if (!_dragLanes.ContainsKey(id) && !ended)
            {
                var lane = x < Screen.width * 0.5f ? 0 : 1;
                // Buttons (Pause) keep their touch; a lane already dragged ignores a second finger.
                var overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(id == MouseId ? -1 : id);
                if (overUI || _dragLanes.ContainsValue(lane)) return;
                _dragLanes[id] = lane;
                world.BeginDrag(lane, x);
            }
            if (!_dragLanes.TryGetValue(id, out var dragged)) return;
            world.Drag(dragged, x);
            if (ended) _dragLanes.Remove(id);
        }

        /// <summary>Call when the song ends.</summary>
        public void Finish()
        {
            if (_finished) return;
            _finished = true;
            UIStateMachine.ChangeState(UIScreenType.ResultScreen);
        }
    }
}
