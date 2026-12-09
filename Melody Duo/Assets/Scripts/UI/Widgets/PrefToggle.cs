using UnityEngine;
using UnityEngine.UI;

namespace MelodyDuo.UI
{
    /// <summary>Loads a Toggle's state from <see cref="GameSettings"/> and saves it on change.</summary>
    [RequireComponent(typeof(Toggle))]
    public sealed class PrefToggle : MonoBehaviour
    {
        [SerializeField] private string key = GameSettings.MusicKey;
        [SerializeField] private bool defaultValue = true;

        private void Awake()
        {
            var toggle = GetComponent<Toggle>();
            toggle.SetIsOnWithoutNotify(GameSettings.Get(key, defaultValue));
            var sw = GetComponent<ToggleSwitch>();
            if (sw != null) sw.Apply(toggle.isOn);
            toggle.onValueChanged.AddListener(on => GameSettings.Set(key, on));
        }
    }
}
