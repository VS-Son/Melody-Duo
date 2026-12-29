using System;
using TMPro;
using UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Popup_Root
{
    /// <summary>Song name and a ring filled by the real load progress. The caller closes it.</summary>
    public class LoadingPopup : UIPopup
    {
        [SerializeField] private TextMeshProUGUI songLabel;
        [Tooltip("Coloured ring: Filled, Radial 360, from the top, clockwise.")]
        [SerializeField] private Image ringFill;
        [Tooltip("Turned around the ring centre; its child is the white dot at the end of the coloured part.")]
        [SerializeField] private RectTransform ringHead;
        [SerializeField] private TextMeshProUGUI percentLabel;
        [Tooltip("The ring moves at most this much per second (1 = the whole ring), so it does not jump.")]
        [SerializeField, Min(0.1f)] private float speed = 2f;

        private Func<float> _progress;
        private float _shown;

        public void Show(string songName, Func<float> progress)
        {
            songLabel.text = songName;
            _progress = progress;
            _shown = 0f;
            Refresh();
        }

        public override void Close()
        {
            _progress = null;
            base.Close();
        }

        private void Update()
        {
            if (_progress == null) return;
            _shown = Mathf.MoveTowards(_shown, Mathf.Clamp01(_progress()), speed * Time.unscaledDeltaTime);
            Refresh();
        }

        private void Refresh()
        {
            ringFill.fillAmount = _shown;
            ringHead.localRotation = Quaternion.Euler(0f, 0f, -360f * _shown);
            percentLabel.SetText("{0}%", Mathf.FloorToInt(_shown * 100f));
        }
    }
}
