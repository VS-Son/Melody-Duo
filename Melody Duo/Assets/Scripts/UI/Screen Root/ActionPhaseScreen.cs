using MelodyDuo.UI;
using UI.Base;
using UI.Core;
using UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Screen_Root
{
    /// <summary>
    /// Pre-game screen. The player holds both pads (use both thumbs) to start;
    /// with a mouse (editor/PC) one pad is enough.
    /// </summary>
    public class ActionPhaseScreen : UIScreen
    {
        [SerializeField] private HoldPad leftPad;
        [SerializeField] private HoldPad rightPad;
        [SerializeField] private float holdTime = 0.3f;
        [SerializeField] private Button coverPlayButton;
        [SerializeField] private Button tuneButton;
        // Booster and Theme buttons have no logic yet.

        private float _held;

        private void Awake()
        {
            ScreenButton.Bind(coverPlayButton, UIScreenType.GameplayScreen);
            ScreenButton.Bind(tuneButton, UIScreenType.SettingsScreen);
        }

        public override void Open()
        {
            base.Open();
            _held = 0f;
        }

        private void Update()
        {
            bool left = leftPad != null && leftPad.Held;
            bool right = rightPad != null && rightPad.Held;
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
