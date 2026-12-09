using System;
using System.Collections.Generic;
using Core;
using UI.Base;
using UnityEngine;

namespace UI.Core
{
    public enum UIScreenType {None = -1, HomeScreen, ActionPhaseScreen, GameplayScreen, LoadingScreen, SongsScreen, ResultScreen, ShopScreen, SettingsScreen, EventScreen, RankScreen}

    public enum UIPopupType {}

    public enum UICommonType {StatusBar}

    [Serializable]
    public class UIScreenConfig
    {
        public UIScreenType screenUIType;
        public string path;
    }
    [Serializable]
    public class PopupUIConfig
    {
        public UIPopupType popupUIType;
        public string path;
    }
    [Serializable]
    public class UICommonConfig
    {
        public UICommonType commonUIType;
        public string path;
    }
    // ScriptableObject configs live in their own files (UIListScreenConfig.cs, ...):
    // Unity needs the file name to match the class name to save the asset.
    public class UIManager : Singleton<UIManager>
    {
        [SerializeField] private Transform uiScreenRoot;
        [SerializeField] private Transform uiPopupRoot;
        [SerializeField] private Transform uiCommonRoot;
        private static Transform UIScreenRoot => Instance.uiScreenRoot;

        [SerializeField] private UIListScreenConfig  uiScreenConfig;
        [SerializeField] private ListUIPopupConfig popupUIConfig;
        [SerializeField] private ListUICommonConfig commonUIConfig;

        private List<UIScreenConfig> ListScreenConfig => uiScreenConfig.screenUIConfigs;
        private static Transform UIPopupRoot => Instance.uiPopupRoot;
        private static Transform UICommonRoot => Instance.uiCommonRoot;

        private const string FolderScreen = "UI/Screen_Root/";
        private const string FolderPopup = "UI/Popup/";
        private const string FolderCommon = "UI/Common/";

        private static readonly Dictionary<UIScreenType, string> ScreenPath = new();
        private static readonly Dictionary<UIPopupType, string> PopupPath = new();
        private static readonly Dictionary<UICommonType, string> CommonUIPath = new();

        private static readonly Dictionary<UIScreenType, UIScreen> ScreenCache = new();
        private static readonly Dictionary<UICommonType, UIPopup> PopupCache = new();
        private static readonly Dictionary<UIPopupType, UICommon> CommonCache = new();

        private static readonly Dictionary<UIScreenType, int> OrderScreen = new();
        private List<UIPopup> _popupStack = new();

        public static UIScreenType? CurrentScreen;
        public static UIScreenType? PreviousScreen;


        private void Awake()
        {
            InitConfig();
        }

        private void InitConfig()
        {
            ScreenPath.Clear();
            PopupPath.Clear();
            CommonUIPath.Clear();
            for (var i = 0; i <ListScreenConfig.Count; i++)
            {
                ScreenPath[ListScreenConfig[i].screenUIType] = ListScreenConfig[i].path;
                OrderScreen[ListScreenConfig[i].screenUIType] = i;

            }
        }

        private static T LoadUI<T, TKey>(TKey type, Dictionary<TKey, string> paths, string folder, Transform root) where T : UIBase
        {
            if (!paths.TryGetValue(type, out var path))
            {
                Debug.LogError($"[UIManager] {type} not found");
                return null;
            }
            var prefab = Resources.Load<GameObject>(folder + path);
            if (prefab == null)
            {
                Debug.LogError($"[UIManager] Cannot load prefab at path: UI Screen/{path}");
                return null;
            }
            var instance = Instantiate(prefab, root);
            var ui = instance.GetComponent<T>();
            if (ui == null)
            {
                Debug.LogError($"[UIManager] Prefab {type} missing component {typeof(T).Name}");
                Destroy(ui);
                return null;
            }
            ui.gameObject.SetActive(false);
            return ui;
        }

        private static bool IsOpenedUI<TKey, TUI>(TKey type, Dictionary<TKey, TUI> caches) where TUI :  UIBase
        {
            return IsLoadedUI(type, caches) && caches[type].gameObject.activeInHierarchy;;
        }

        private static bool IsLoadedUI<TKey, TUI>(TKey type, Dictionary<TKey, TUI> caches) where TUI :  UIBase
        {
            return caches.ContainsKey(type) && caches[type] != null;
        }

        // Screen

        public static UIScreen GetScreen(UIScreenType screenType)
        {
            if (ScreenCache.TryGetValue(screenType, out var cache)) return cache;
            var screen = LoadUI<UIScreen, UIScreenType>(screenType, ScreenPath, FolderScreen, UIScreenRoot );
            if (screen == null) return null;
            ScreenCache[screenType] = screen;
            SortLoadUIConfig();
            return screen;
        }

        public static UIScreen OpenScreen(UIScreenType screenType)
        {
            if (CurrentScreen.HasValue && CurrentScreen.Value != screenType)
            {
                CloseScreen (CurrentScreen.Value);
            }
            var screen = GetScreen(screenType);
            if (screen == null) return null;
            screen.Open();
            PreviousScreen   = CurrentScreen;
            CurrentScreen = screenType;
            return screen;
        }

        private static void CloseScreen(UIScreenType screenType)
        {
            if (ScreenCache.TryGetValue(screenType, out var screen) && IsOpenedUI(screenType, ScreenCache))
            {
                screen.Close();
            }
        }
        private static TUI GetOrLoadUI<TUI, TKey>(TKey type, Dictionary<TKey, TUI> cache, Dictionary<TKey, string> paths, string folder, Transform root) where TUI : UIBase
        {
            if (cache.TryGetValue(type, out var ui) && ui != null)
                return ui;

            cache.Remove(type);

            ui = LoadUI<TUI, TKey>(type, paths, folder, root);

            if (ui != null)
                cache[type] = ui;

            return ui;
        }
        private static void SortLoadUIConfig()
        {
            var list = new List<KeyValuePair<UIScreenType, UIScreen>>(ScreenCache);
            list.Sort((a, b) =>
            {
                int orderA = OrderScreen.TryGetValue(a.Key, out var indexA) ? indexA : int.MaxValue;
                int orderB = OrderScreen.TryGetValue(b.Key, out var indexB) ? indexB : int.MaxValue;
                return orderA.CompareTo( orderB);
            });
        }
    }


}
