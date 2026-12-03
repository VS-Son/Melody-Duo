using UI.Flow;
using UnityEngine;
using UnityEngine.UI;

namespace MelodyDuo.UI
{
    /// <summary>Fills the loading bar, then opens Home. Replace the timer with real loading work later.</summary>
    public sealed class LoadingScreen : MonoBehaviour
    {
        [SerializeField] private Slider progress;
        [SerializeField] private float duration = 1.5f;

        private float _t;
        private bool _done;

        private void OnEnable()
        {
            _t = 0f;
            _done = false;
            if (progress != null) progress.value = 0f;
        }

        private void Update()
        {
            if (_done) return;
            _t += Time.unscaledDeltaTime;
            if (progress != null) progress.value = Mathf.Clamp01(_t / duration);
            if (_t < duration) return;
            _done = true;
            if (ScreenManager.Instance != null) ScreenManager.Instance.Navigate(NavAction.Root, ScreenId.Home);
        }
    }
}
