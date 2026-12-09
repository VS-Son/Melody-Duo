using UI.Base;
using UI.Core;
using UI.State;
using UnityEngine;

namespace UI.Screen_Root
{
    public class GameplayScreen : UIScreen
    {
        [Tooltip("Placeholder until real gameplay exists: open Result after this many seconds. 0 = off.")]
        [SerializeField] private float autoFinishAfter = 6f;

        private float _time;
        private bool _finished;

        public override void Open()
        {
            base.Open();
            _time = 0f;
            _finished = false;
        }

        private void Update()
        {
            if (_finished || autoFinishAfter <= 0f) return;
            _time += Time.deltaTime;
            if (_time >= autoFinishAfter) Finish();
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
