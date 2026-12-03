using UI.Flow;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MelodyDuo.UI
{
    /// <summary>
    /// Action Phase start: the player puts a thumb on each pad ("Hold &amp; Drag to Play, use both thumbs").
    /// On touch devices both pads must be held for <see cref="holdTime"/>; with a mouse (editor/PC) one pad is enough.
    /// </summary>
    public sealed class HoldToStart : MonoBehaviour
    {
        [SerializeField] private HoldPad leftPad;
        [SerializeField] private HoldPad rightPad;
        [SerializeField] private float holdTime = 0.3f;
        [SerializeField] private ScreenId target = ScreenId.Gameplay;

        private float _held;

        private void OnEnable() => _held = 0f;

        private void Update()
        {
            bool left = leftPad != null && leftPad.Held;
            bool right = rightPad != null && rightPad.Held;
            bool ready = Input.touchSupported ? left && right : left || right;

            _held = ready ? _held + Time.unscaledDeltaTime : 0f;
            if (_held < holdTime) return;

            _held = 0f;
            if (leftPad != null) leftPad.Release();
            if (rightPad != null) rightPad.Release();
            if (ScreenManager.Instance != null) ScreenManager.Instance.Navigate(NavAction.Replace, target);
        }
    }
}
