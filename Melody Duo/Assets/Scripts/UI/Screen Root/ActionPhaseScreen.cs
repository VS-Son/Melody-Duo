using Gameplay;
using MelodyDuo.UI;
using UI.Base;
using UI.Core;
using UI.State;
using UI.Widgets;
using UnityEngine;

namespace UI.Screen_Root
{
    public class ActionPhaseScreen : UIScreen
    {
        [SerializeField] private HoldPad leftPad;
        [SerializeField] private HoldPad rightPad;
        [SerializeField] private float holdTime = 0.3f;

        [Header("Gameplay tiles (scene object GameplayWorld), centred on the pads. Size: GameplayWorld.tileScale")]
        [SerializeField] private TileSkinConfig skinConfig;

        private float _held;
        private GameplayWorld _world;
        private readonly bool[] _pressed = new bool[2];

        private GameplayWorld World => _world != null ? _world : _world = FindObjectOfType<GameplayWorld>(true);

        public void OnClickPlay() => UIStateMachine.ChangeState(UIScreenType.GameplayScreen);

        public void OnClickTune() => UIStateMachine.ChangeState(UIScreenType.SettingsScreen);

        public void OnClickBoosterMagnet()
        {
        }

        public void OnClickBoosterHeart()
        {
        }

        public void OnClickTheme()
        {
        }

        public override void Open()
        {
            base.Open();
            _held = 0f;
            _pressed[0] = _pressed[1] = false;
            if (World != null) World.Show(skinConfig, new[] { Rect(leftPad), Rect(rightPad) });
            else Debug.LogError("GameplayWorld not found in the scene.", this);
            // Load Gameplay now (inactive) so starting it does not hitch.
            UIManager.GetScreen(UIScreenType.GameplayScreen);
            // Free the menu tile animations (Customize) before gameplay.
            TileIdleView.ReleaseHidden();
        }

        public override void Close()
        {
            // Stop the hold effects; Gameplay starts with the tiles at rest.
            Press(0, leftPad, false);
            Press(1, rightPad, false);
            if (World != null) World.Hide();
            base.Close();
        }

        private static RectTransform Rect(Component pad) => pad != null ? (RectTransform)pad.transform : null;

        // Holding a pad plays the tile's hold effect, like in gameplay; dragging moves the tile left and right.
        private void Press(int lane, HoldPad pad, bool held)
        {
            if (World == null) return;
            if (held && _pressed[lane]) World.Drag(lane, pad.Position.x);
            if (_pressed[lane] == held) return;
            _pressed[lane] = held;
            if (held) World.BeginDrag(lane, pad.Position.x);
            var tiles = World.tiles;
            var tile = tiles != null && lane < tiles.Length ? tiles[lane] : null;
            if (tile == null) return;
            if (held) tile.BeginHold();
            else tile.EndHold();
        }

        private void Update()
        {
            bool left = leftPad != null && leftPad.Held;
            bool right = rightPad != null && rightPad.Held;
            Press(0, leftPad, left);
            Press(1, rightPad, right);
            bool ready = Input.touchSupported ? left && right : left || right;

            _held = ready ? _held + Time.unscaledDeltaTime : 0f;
            if (_held < holdTime) return;

            _held = 0f;
            if (leftPad != null) leftPad.Release();
            if (rightPad != null) rightPad.Release();
            UIStateMachine.ChangeState(UIScreenType.GameplayScreen);
        }
    }
}
