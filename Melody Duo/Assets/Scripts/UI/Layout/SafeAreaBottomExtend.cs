using UnityEngine;
using UnityEngine.UI;

namespace MelodyDuo.UI
{
    /// <summary>
    /// For a bar anchored to the very bottom of the screen (outside the SafeArea):
    /// grows the bar by the bottom safe-area inset so its background reaches the screen edge,
    /// and pads the layout so its content stays above the home indicator.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaBottomExtend : MonoBehaviour
    {
        [Tooltip("Bar height without any inset (canvas units).")]
        [SerializeField] private float baseHeight = 220f;
        [Tooltip("Layout whose bottom padding gets the inset. Optional.")]
        [SerializeField] private LayoutGroup layout;
        [Tooltip("Layout bottom padding without any inset.")]
        [SerializeField] private int basePaddingBottom;
        [Tooltip("Children laid out above the inset that must still reach the screen bottom (e.g. tab highlights). Their bottom edge is set to bottomOffset - inset.")]
        [SerializeField] private RectTransform[] reachBottom;
        [SerializeField] private float bottomOffset;

        private float _lastInset = -1f;
        private float _lastParentHeight = -1f;

        private void OnEnable()
        {
            Refresh(force: true);
        }

        private void Update() => Refresh(force: false);

        public void Refresh(bool force = true)
        {
            var rect = (RectTransform)transform;
            var parent = rect.parent as RectTransform;
            if (parent == null) return;

            Rect n = SafeAreaFitter.SimulatedNormalized ?? Normalized(Screen.safeArea, Screen.width, Screen.height);
            float parentHeight = parent.rect.height;
            float inset = Mathf.Round(n.yMin * parentHeight);
            if (!force && Mathf.Approximately(inset, _lastInset) && Mathf.Approximately(parentHeight, _lastParentHeight)) return;
            _lastInset = inset;
            _lastParentHeight = parentHeight;

            rect.sizeDelta = new Vector2(rect.sizeDelta.x, baseHeight + inset);
            if (layout != null)
            {
                layout.padding.bottom = basePaddingBottom + (int)inset;
                LayoutRebuilder.MarkLayoutForRebuild(rect);
            }
            if (reachBottom != null)
            {
                foreach (var r in reachBottom)
                    if (r != null) r.offsetMin = new Vector2(r.offsetMin.x, bottomOffset - inset);
            }
        }

        private static Rect Normalized(Rect safe, int w, int h)
        {
            if (w <= 0 || h <= 0) return new Rect(0, 0, 1, 1);
            return new Rect(safe.x / w, safe.y / h, safe.width / w, safe.height / h);
        }
    }
}
