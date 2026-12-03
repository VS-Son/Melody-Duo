using TMPro;
using UI.Flow;
using UnityEngine;
using UnityEngine.UI;

namespace MelodyDuo.UI
{
    /// <summary>
    /// Placeholder until real gameplay exists: runs the song progress bar and score for a few seconds,
    /// then opens the Result screen. Remove when notes are spawned from music.
    /// </summary>
    public sealed class GameplayDemo : MonoBehaviour
    {
        [SerializeField] private float duration = 6f;
        [SerializeField] private int finalScore = 126500;

        // The HUD lives in UI Common, outside this screen.
        private Slider progress;
        private TextMeshProUGUI score;
        private float _t;
        private bool _done;

        private void OnEnable()
        {
            if (CommonUI.Instance != null)
            {
                progress = CommonUI.Instance.HudProgress;
                score = CommonUI.Instance.HudScore;
            }
            _t = 0f;
            _done = false;
            Apply(0f);
        }

        private void Update()
        {
            if (_done) return;
            _t += Time.deltaTime;
            float k = Mathf.Clamp01(_t / duration);
            Apply(k);
            if (k < 1f) return;
            _done = true;
            if (ScreenManager.Instance != null) ScreenManager.Instance.Navigate(NavAction.Replace, ScreenId.Result);
        }

        private void Apply(float k)
        {
            if (progress != null) progress.value = k;
            if (score != null) score.text = Mathf.RoundToInt(finalScore * k).ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
