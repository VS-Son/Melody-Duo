using UnityEngine;
using UnityEngine.UI;

namespace MelodyDuo.UI
{
    /// <summary>Visual for an on/off switch: swaps the track sprite and slides the knob when the Toggle changes.</summary>
    [ExecuteAlways]
    [RequireComponent(typeof(Toggle))]
    public sealed class ToggleSwitch : MonoBehaviour
    {
        [SerializeField] private Image track;
        [SerializeField] private Sprite onSprite;
        [SerializeField] private Sprite offSprite;
        [SerializeField] private RectTransform knob;
        [Tooltip("Knob x offset from the centre of the track when on (negative when off).")]
        [SerializeField] private float travel = 40f;

        private Toggle _toggle;

        private void OnEnable()
        {
            _toggle = GetComponent<Toggle>();
            _toggle.onValueChanged.AddListener(Apply);
            Apply(_toggle.isOn);
        }

        private void OnDisable()
        {
            if (_toggle != null) _toggle.onValueChanged.RemoveListener(Apply);
        }

        public void Apply(bool on)
        {
            if (track != null) track.sprite = on ? onSprite : offSprite;
            if (knob != null) knob.anchoredPosition = new Vector2(on ? travel : -travel, knob.anchoredPosition.y);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_toggle == null) _toggle = GetComponent<Toggle>();
            if (_toggle != null) Apply(_toggle.isOn);
        }
#endif
    }
}
