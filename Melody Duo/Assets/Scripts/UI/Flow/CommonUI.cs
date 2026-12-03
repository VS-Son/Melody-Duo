using TMPro;
using UI.Flow;
using UnityEngine;
using UnityEngine.UI;

namespace MelodyDuo.UI
{
    /// <summary>Which shared bar a screen wants on top of it.</summary>
    // Append new values at the end: screens store the enum as an index.
    public enum CommonBar { None, TopBarHome, TopBarShop, Header, GameplayHud, TopBarAction }

    /// <summary>
    /// "UI Common" layer above all screens: holds one instance of each shared bar (top bars, header, gameplay HUD)
    /// and shows the one the current screen asks for (<see cref="ScreenView.Bar"/>).
    /// </summary>
    public sealed class CommonUI : MonoBehaviour
    {
        public static CommonUI Instance { get; private set; }

        [SerializeField] private GameObject topBarHome;
        [SerializeField] private GameObject topBarShop;
        [SerializeField] private GameObject topBarAction;
        [SerializeField] private GameObject header;
        [SerializeField] private TextMeshProUGUI headerTitle;
        [SerializeField] private GameObject gameplayHud;
        [SerializeField] private Slider hudProgress;
        [SerializeField] private TextMeshProUGUI hudScore;

        public Slider HudProgress => hudProgress;
        public TextMeshProUGUI HudScore => hudScore;

        private void Awake()
        {
            Instance = this;
            ScreenManager.ScreenShown += Apply;
        }

        private void OnDestroy()
        {
            ScreenManager.ScreenShown -= Apply;
            if (Instance == this) Instance = null;
        }

        public void Apply(ScreenView view) => Show(view != null ? view.Bar : CommonBar.None, view != null ? view.Title : null);

        public void Show(CommonBar bar, string title = null)
        {
            Set(topBarHome, bar == CommonBar.TopBarHome);
            Set(topBarShop, bar == CommonBar.TopBarShop);
            Set(topBarAction, bar == CommonBar.TopBarAction);
            Set(header, bar == CommonBar.Header);
            Set(gameplayHud, bar == CommonBar.GameplayHud);
            if (bar == CommonBar.Header && headerTitle != null) headerTitle.text = title ?? "";
        }

        private static void Set(GameObject go, bool on)
        {
            if (go != null && go.activeSelf != on) go.SetActive(on);
        }
    }
}
