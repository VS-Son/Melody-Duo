using System;
using TMPro;
using UI.Base;
using UI.Core;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Popup_Root
{
    public class RevivePopup : UIPopup
    {
        [Tooltip("Seconds to answer.")]
        [SerializeField, Min(1f)] private float seconds = 5f;
        [SerializeField] private TextMeshProUGUI countLabel;
        [Tooltip("Coloured ring: Filled, Radial 360, from the top, clockwise.")]
        [SerializeField] private Image ringFill;
        [Tooltip("Turned around the ring centre; its child is the white dot at the end of the coloured part.")]
        [SerializeField] private RectTransform ringHead;
        [SerializeField] private CanvasGroup group;
        [SerializeField, Min(0f)] private float fadeIn = 0.2f;

        private const float LongestFrame = 0.1f;

        private Action _revive, _endSong;
        private float _left;
        private bool _waiting;

        public void Ask(Action revive, Action endSong)
        {
            _revive = revive;
            _endSong = endSong;
            _left = seconds;
            _waiting = true;
            if (group != null) group.alpha = fadeIn > 0f ? 0f : 1f;
            Refresh();
        }

        public override void Close()
        {
            _waiting = false;
            _revive = _endSong = null;
            base.Close();
        }

        public void OnClickWatchAd()
        {
            Answer(_revive);
        }

        public void OnClickEndSong() => Answer(_endSong);

        private void Update()
        {
            if (!_waiting) return;
            var dt = Mathf.Min(Time.unscaledDeltaTime, LongestFrame);
            if (group != null && group.alpha < 1f) group.alpha += dt / fadeIn;
            _left -= dt;
            Refresh();
            if (_left <= 0f) Answer(_endSong);
        }

        private void Answer(Action action)
        {
            if (!_waiting) return;
            _waiting = false;
            UIManager.ClosePopup(this);
            action?.Invoke();
        }

        private void Refresh()
        {
            var part = Mathf.Clamp01(_left / seconds);
            ringFill.fillAmount = part;
            ringHead.localRotation = Quaternion.Euler(0f, 0f, -360f * part);
            countLabel.SetText("{0}", Mathf.Max(0, Mathf.CeilToInt(_left)));
        }
    }
}
