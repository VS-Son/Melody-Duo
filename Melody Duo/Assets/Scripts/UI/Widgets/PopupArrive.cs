using UnityEngine;

namespace UI.Widgets
{
    /// <summary>Opening animation of a popup: fades in while its panel grows to full size.</summary>
    public sealed class PopupArrive : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform panel;
        [SerializeField, Min(0f)] private float seconds = 0.18f;
        [SerializeField, Range(0.5f, 1f)] private float fromScale = 0.965f;

        private float _time;

        private void OnEnable()
        {
            _time = 0f;
            Apply();
        }

        private void Update()
        {
            if (_time >= seconds) return;
            _time += Time.unscaledDeltaTime;
            Apply();
        }

        private void Apply()
        {
            var t = seconds > 0f ? Mathf.SmoothStep(0f, 1f, _time / seconds) : 1f;
            group.alpha = t;
            panel.localScale = Vector3.one * Mathf.Lerp(fromScale, 1f, t);
        }
    }
}
