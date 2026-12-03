using System.Collections;
using System.Collections.Generic;
using MelodyDuo.UI;
using UnityEngine;

namespace UI.Flow
{
    // Append new values at the end: screens store the enum as an index.
    public enum ScreenId { Loading, Home, Songs, Gameplay, Result, Shop, Settings, Event, Rank, ActionPhase }

    /// <summary>How a navigation changes the back history.</summary>
    public enum NavAction
    {
        /// <summary>Open the target; Back returns to the current screen.</summary>
        Push,
        /// <summary>Open the target in place of the current screen (current is not kept in history).</summary>
        Replace,
        /// <summary>Clear the history and open the target.</summary>
        Root,
        /// <summary>Return to the previous screen.</summary>
        Back,
    }

    /// <summary>
    /// Shows one screen at a time (children with <see cref="ScreenView"/>), keeps a back history and fades screens in.
    /// Android back / Escape calls <see cref="Back"/>.
    /// </summary>
    public sealed class ScreenManager : MonoBehaviour
    {
        public static ScreenManager Instance { get; private set; }

        /// <summary>Raised after a screen becomes the current one (UI Common listens to switch its bars).</summary>
        public static event System.Action<ScreenView> ScreenShown;

        [SerializeField] private ScreenId startScreen = ScreenId.Loading;
        [SerializeField] private float fadeDuration = 0.15f;

        private readonly Dictionary<ScreenId, ScreenView> _screens = new Dictionary<ScreenId, ScreenView>();
        private readonly List<ScreenId> _history = new List<ScreenId>();
        private ScreenView _current;
        private Coroutine _fade;

        public ScreenId? Current => _current != null ? _current.Id : (ScreenId?)null;

        private void Awake()
        {
            Instance = this;
            foreach (var view in GetComponentsInChildren<ScreenView>(true))
            {
                if (_screens.ContainsKey(view.Id))
                    Debug.LogWarning($"[ScreenManager] Duplicate screen {view.Id} on '{view.name}'", view);
                _screens[view.Id] = view;
                view.gameObject.SetActive(false);
            }
        }

        private void Start() => Navigate(NavAction.Root, startScreen);

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            // Android back button maps to Escape.
            if (Input.GetKeyDown(KeyCode.Escape) && Current != ScreenId.Loading) Back();
        }

        public void Show(ScreenId id) => Navigate(NavAction.Push, id);

        public void Back() => Navigate(NavAction.Back, default);

        public void Navigate(NavAction action, ScreenId target)
        {
            switch (action)
            {
                case NavAction.Back:
                    if (_history.Count == 0) return; // at a root screen: stay (no accidental quit)
                    target = _history[_history.Count - 1];
                    _history.RemoveAt(_history.Count - 1);
                    break;
                case NavAction.Push:
                    if (Current == target) return;
                    if (_current != null) _history.Add(_current.Id);
                    break;
                case NavAction.Replace:
                    break;
                case NavAction.Root:
                    _history.Clear();
                    break;
            }

            // Never return to the screen we are opening (e.g. Result -> Songs when Songs is already in history).
            while (_history.Count > 0 && _history[_history.Count - 1] == target)
                _history.RemoveAt(_history.Count - 1);

            Activate(target);
        }

        private void Activate(ScreenId id)
        {
            if (!_screens.TryGetValue(id, out var next))
            {
                Debug.LogError($"[ScreenManager] No screen registered for {id}");
                return;
            }

            if (_current != null && _current != next) _current.gameObject.SetActive(false);
            _current = next;
            next.gameObject.SetActive(true);
            ScreenShown?.Invoke(next);

            if (_fade != null) StopCoroutine(_fade);
            _fade = StartCoroutine(FadeIn(next.Group));
        }

        private IEnumerator FadeIn(CanvasGroup group)
        {
            if (group == null || fadeDuration <= 0f) yield break;
            group.blocksRaycasts = false;
            for (float t = 0f; t < fadeDuration; t += Time.unscaledDeltaTime)
            {
                group.alpha = t / fadeDuration;
                yield return null;
            }
            group.alpha = 1f;
            group.blocksRaycasts = true;
            _fade = null;
        }
    }
}
