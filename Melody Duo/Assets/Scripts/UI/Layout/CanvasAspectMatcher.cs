using UnityEngine;
using UnityEngine.UI;

namespace MelodyDuo.UI
{
    /// <summary>
    /// Portrait layouts: screens taller than the reference (19.5:9, 20:9) match WIDTH so nothing is squeezed sideways;
    /// wider screens (tablets, 4:3) match HEIGHT so content does not overflow vertically.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(CanvasScaler))]
    public sealed class CanvasAspectMatcher : MonoBehaviour
    {
        private CanvasScaler _scaler;
        private Canvas _canvas;
        private Vector2 _lastSize;

        private void OnEnable() => Apply(force: true);

        private void Update() => Apply(force: false);

        public void Apply(bool force = true)
        {
            if (_scaler == null) _scaler = GetComponent<CanvasScaler>();
            if (_canvas == null) _canvas = GetComponent<Canvas>();

            Vector2 size = _canvas != null ? _canvas.pixelRect.size : new Vector2(Screen.width, Screen.height);
            if (!force && size == _lastSize) return;
            if (size.x <= 0 || size.y <= 0) return;
            _lastSize = size;

            Vector2 reference = _scaler.referenceResolution;
            _scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            _scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            _scaler.matchWidthOrHeight = size.x / size.y <= reference.x / reference.y ? 0f : 1f;
        }
    }
}
