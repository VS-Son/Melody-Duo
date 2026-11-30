using UnityEngine;

namespace MelodyDuo.UI
{
    /// <summary>
    /// Fits this RectTransform to the device safe area (notch / punch-hole / home indicator).
    /// Put it on a full-stretch child of the Canvas; place backgrounds outside it so they bleed to the edges.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        /// <summary>Editor/testing override: safe area in normalized (0..1) screen coordinates. Null = use Screen.safeArea.</summary>
        public static Rect? SimulatedNormalized;

        [SerializeField] private bool applyTop = true;
        [SerializeField] private bool applyBottom = true;
        [SerializeField] private bool applyLeft = true;
        [SerializeField] private bool applyRight = true;

        private RectTransform _rect;
        private Rect _last = new Rect(-1, -1, -1, -1);

        private void OnEnable()
        {
            _rect = (RectTransform)transform;
            Refresh(force: true);
        }

        private void Update() => Refresh(force: false);

        public void Refresh(bool force = true)
        {
            Rect n = SimulatedNormalized ?? Normalized(Screen.safeArea, Screen.width, Screen.height);
            if (!force && n == _last) return;
            _last = n;

            if (_rect == null) _rect = (RectTransform)transform;
            _rect.anchorMin = new Vector2(applyLeft ? n.xMin : 0f, applyBottom ? n.yMin : 0f);
            _rect.anchorMax = new Vector2(applyRight ? n.xMax : 1f, applyTop ? n.yMax : 1f);
            _rect.offsetMin = Vector2.zero;
            _rect.offsetMax = Vector2.zero;
        }

        private static Rect Normalized(Rect safe, int w, int h)
        {
            if (w <= 0 || h <= 0) return new Rect(0, 0, 1, 1);
            return new Rect(safe.x / w, safe.y / h, safe.width / w, safe.height / h);
        }
    }
}
