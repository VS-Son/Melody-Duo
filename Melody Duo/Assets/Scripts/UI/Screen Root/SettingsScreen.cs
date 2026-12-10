using UI.Base;
using UnityEngine;

namespace UI.Screen_Root
{
    /// <summary>
    /// Handlers are wired in each Button's On Click () list.
    /// Music / SFX / Vibration toggles save themselves (PrefToggle).
    /// </summary>
    public class SettingsScreen : UIScreen
    {
        [SerializeField] private string supportUrl;
        [SerializeField] private string privacyUrl;

        public void OnClickLanguage()
        {
        }

        public void OnClickSupport() => OpenUrl(supportUrl);

        public void OnClickPrivacy() => OpenUrl(privacyUrl);

        public void OnClickRestore()
        {
        }

        private static void OpenUrl(string url)
        {
            if (!string.IsNullOrEmpty(url)) Application.OpenURL(url);
        }
    }
}
