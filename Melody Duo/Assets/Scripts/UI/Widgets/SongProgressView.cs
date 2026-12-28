using Gameplay.Flow;
using UI.Core;
using UI.Screen_Root;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Widgets
{
    /// <summary>
    /// Progress bar of the gameplay HUD: follows GameSession.Progress (the eaten notes) and slides to each new value.
    /// </summary>
    public sealed class SongProgressView : MonoBehaviour
    {
        [SerializeField] private Slider bar;
        [Tooltip("Seconds the bar takes to slide to a new value. 0 = at once.")]
        [SerializeField, Range(0f, 1f)] private float slideTime = 0.12f;

        private GameSession _session;
        private float _velocity;

        // The HUD is shown after the Gameplay screen opened, so the screen is always loaded here.
        private void OnEnable()
        {
            var screen = UIManager.GetScreen<GameplayScreen>();
            _session = screen != null ? screen.Session : null;
            Jump(Target);
        }

        private float Target => _session != null ? _session.Progress : 0f;

        private void LateUpdate()
        {
            if (bar == null) return;
            var target = Target;
            // Backwards only happens when a song starts again.
            if (slideTime <= 0f || target < bar.value - 0.001f) Jump(target);
            else bar.value = Mathf.SmoothDamp(bar.value, target, ref _velocity, slideTime);
        }

        private void Jump(float value)
        {
            _velocity = 0f;
            if (bar != null) bar.value = value;
        }
    }
}
