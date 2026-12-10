using MelodyDuo.UI;
using UI.Base;
using UI.Core;
using UI.State;
using UnityEngine;

namespace UI.Screen_Root
{
    public class ActionPhaseScreen : UIScreen
    {
        [SerializeField] private HoldPad leftPad;
        [SerializeField] private HoldPad rightPad;
        [SerializeField] private float holdTime = 0.3f;

        private float _held;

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
