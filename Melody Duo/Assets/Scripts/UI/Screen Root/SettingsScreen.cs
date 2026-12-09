using System;
using UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Screen_Root
{
    /// <summary>Music / SFX / Vibration toggles save themselves (PrefToggle).</summary>
    public class SettingsScreen : UIScreen
    {
        [SerializeField] private Button supportButton;
        [SerializeField] private Button privacyButton;
        [SerializeField] private string supportUrl;
        [SerializeField] private string privacyUrl;
        // Language and Restore Purchase have no logic yet.

        private void Awake()
        {
            BindUrl(supportButton, () => supportUrl);
            BindUrl(privacyButton, () => privacyUrl);
        }

        private static void BindUrl(Button button, Func<string> url)
        {
            if (button == null) return;
            button.onClick.AddListener(() =>
            {
                var u = url();
                if (!string.IsNullOrEmpty(u)) Application.OpenURL(u);
            });
        }
    }
}
