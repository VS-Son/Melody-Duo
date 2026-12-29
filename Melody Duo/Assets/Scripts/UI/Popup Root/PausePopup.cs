using System;
using System.Collections;
using TMPro;
using UI.Base;
using UI.Core;
using UnityEngine;

namespace UI.Popup_Root
{
    /// <summary>The song is paused: Resume counts down, then plays on; Quit asks first (GameplayScreen).</summary>
    public class PausePopup : UIPopup
    {
        [SerializeField] private GameObject panel;
        [Tooltip("Shown instead of the panel after Resume.")]
        [SerializeField] private GameObject countdown;
        [SerializeField] private TextMeshProUGUI countLabel;
        [Tooltip("Seconds between Resume and the music. 0 = at once.")]
        [SerializeField, Min(0)] private int seconds = 3;

        private const float LongestFrame = 0.1f; // back from the home button: the time away does not count

        private Action _resume, _quit;

        public void Ask(Action resume, Action quit)
        {
            _resume = resume;
            _quit = quit;
            panel.SetActive(true);
            countdown.SetActive(false);
        }

        public override void Close()
        {
            StopAllCoroutines();
            _resume = _quit = null;
            base.Close();
        }

        public void OnClickResume() => StartCoroutine(CountDown());

        public void OnClickQuit() => Answer(_quit);

        private IEnumerator CountDown()
        {
            panel.SetActive(false);
            countdown.SetActive(true);
            for (float left = seconds; left > 0f; left -= Mathf.Min(Time.unscaledDeltaTime, LongestFrame))
            {
                countLabel.SetText("{0}", Mathf.CeilToInt(left));
                yield return null;
            }
            Answer(_resume);
        }

        private void Answer(Action action)
        {
            UIManager.ClosePopup(this);
            action?.Invoke();
        }
    }
}
