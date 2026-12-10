using MelodyDuo.UI;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Widgets
{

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
        }

        public void Save(bool on) => GameSettings.Set(key, on);
    }
}
