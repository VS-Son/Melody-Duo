using Gameplay;
using Gameplay.Flow;
using TileTrioL3;
using TMPro;
using UI.Base;
using UI.Core;
using UI.Popup_Root;
using UI.State;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI.Screen_Root
{
    public class GameplayScreen : UIScreen
    {
        [Tooltip("Plays the selected song: music, falling notes, score. Opens Result when the song ends.")]
        [SerializeField] private GameSession session;
        [SerializeField] private TextMeshProUGUI comboValue;

        [Header("Gameplay world (scene object GameplayWorld: background + lane tiles)")]
        [Tooltip("Tile skins. Each lane keeps the skin of the tile placed in the scene unless the player chose one (TileSkinSelection).")]
        [SerializeField] private TileSkinConfig skinConfig;
        [Tooltip("UI rects marking where each tile is centred (left lane, right lane). Keep them on the Action Phase pads so tiles do not jump between the two screens. Size: GameplayWorld.tileScale.")]
        [SerializeField] private RectTransform[] tileAnchors;

        private GameplayWorld _world;
        // Finger id -> lane it drags. Mouse uses MouseId.
        private readonly Dictionary<int, int> _dragLanes = new();
        private const int MouseId = -1;
        private bool _finished;

        /// <summary>Lane tiles (index 0 = left lane). Gameplay calls Tap / BeginHold / EndHold on them.</summary>
        public TrioTilePlayer[] Tiles => World != null ? World.tiles : null;

        public GameSession Session => session;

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
            _finished = false;
            _dragLanes.Clear();
            ShowWorld(true);
            session.Finished += Finish;
            session.Failed += AskRevive;
            session.Score.Changed += ShowCombo;
            ShowCombo();
            if (World != null) session.StartSelected(World);
        }

        public override void Close()
        {
            session.Finished -= Finish;
            session.Failed -= AskRevive;
            session.Score.Changed -= ShowCombo;
            session.Stop();
            ShowWorld(false);
            base.Close();
        }

        private void ShowCombo()
        {
            if (comboValue != null) comboValue.text = session.Score.Combo.ToString();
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

        private void Update() => DragTiles();

        // A finger on one half of the screen drags that half's tile left and right until it lifts.
        private void DragTiles()
        {
            var world = World;
            if (world == null) return;
            if (session.IsFailed)
            {
                _dragLanes.Clear(); // fingers still down take their tile again after the revive
                return;
            }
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
            ShowResult(true);
        }

        private void AskRevive()
        {
            var popup = UIManager.OpenPopup(UIPopupType.RevivePopup) as RevivePopup;
            if (popup != null) popup.Ask(session.Revive, EndSong);
            else EndSong();
        }

        private void EndSong()
        {
            if (_finished) return;
            _finished = true;
            session.GiveUp();
            ShowResult(false);
        }

        private void ShowResult(bool cleared)
        {
            var score = session.Score.Score;
            var data = new ResultData
            {
                cleared = cleared,
                stars = cleared ? session.Score.Stars : 0,
                score = score,
                bestScore = Mathf.Max(score, session.PreviousBest),
                progress = session.Progress,
                isNewRecord = score > session.PreviousBest,
                coinReward = 0, // TODO: no reward rule yet
            };
            UIStateMachine.ChangeState(UIScreenType.ResultScreen);
            var result = UIManager.GetScreen<ResultScreen>();
            if (result != null) result.Show(data);
        }
    }
}
