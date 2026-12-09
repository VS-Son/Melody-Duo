using UI.Base;
using UI.Core;
using UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Screen_Root
{
    /// <summary>Fills the progress bar, then opens Home. Replace the timer with real loading work later.</summary>
    public class LoadingScreen : UIScreen
    {
        [SerializeField] private Slider progress;
        [SerializeField] private float duration = 1.5f;

        private float _time;
        private bool _done;

        public override void Open()
        {
            base.Open();
            _time = 0f;
            _done = false;
            if (progress != null) progress.value = 0f;
        }

        private void Update()
        {
            if (_done) return;
            _time += Time.unscaledDeltaTime;
            if (progress != null) progress.value = Mathf.Clamp01(_time / duration);
            if (_time < duration) return;
            _done = true;
            UIStateMachine.ChangeState(UIScreenType.HomeScreen);
        }
    }
}
