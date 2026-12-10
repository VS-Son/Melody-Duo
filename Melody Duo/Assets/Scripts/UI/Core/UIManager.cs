using System;
using System.Collections.Generic;
using Core;
using UI.Base;
using UnityEngine;

namespace UI.Core
{
    public enum UIScreenType {None = -1, HomeScreen, ActionPhaseScreen, GameplayScreen, LoadingScreen, SongsScreen, ResultScreen, ShopScreen, SettingsScreen, EventScreen, RankScreen}

    public enum UIPopupType {}

    // Append new values at the end: configs and screens store the enum as an int.
    public enum UICommonType {StatusBar, NavBar}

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
        private const string FolderPopup = "UI/Popup_Root/";
        private const string FolderCommon = "UI/Common_Root/";

        private static readonly Dictionary<UIScreenType, string> ScreenPaths = new();
        private static readonly Dictionary<UIPopupType, string> PopupPaths = new();
        private static readonly Dictionary<UICommonType, string> CommonUIPaths = new();

        private static readonly Dictionary<UIScreenType, UIScreen> ScreenCache = new();
        private static readonly Dictionary<UIPopupType, UIPopup> PopupCache = new();
        private static readonly Dictionary<UICommonType, UICommon> CommonCache = new();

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
            ScreenPaths.Clear();
            PopupPaths.Clear();
            CommonUIPaths.Clear();
            for (var i = 0; i <ListScreenConfig.Count; i++)
            {
                ScreenPaths[ListScreenConfig[i].screenUIType] = ListScreenConfig[i].path;
                OrderScreen[ListScreenConfig[i].screenUIType] = i;

            }
            if (commonUIConfig != null)
            {
                foreach (var c in commonUIConfig.commonUIConfigs)
                    CommonUIPaths[c.commonUIType] = c.path;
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

        private static bool IsOpenedUI<TKey, TValue>(TKey type, Dictionary<TKey, TValue> caches) where TValue :  UIBase
        {
            return IsLoadedUI(type, caches) && caches[type].gameObject.activeInHierarchy;;
        }

        private static bool IsLoadedUI<TKey, TValue>(TKey type, Dictionary<TKey, TValue> caches) where TValue :  UIBase
        {
            return caches.ContainsKey(type) && caches[type] != null;
        }

        // Screen

        public static UIScreen GetScreen(UIScreenType screenType)
        {
            if (ScreenCache.TryGetValue(screenType, out var cache)) return cache;
            var screen = LoadUI<UIScreen, UIScreenType>(screenType, ScreenPaths, FolderScreen, UIScreenRoot );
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
            ApplyCommons(screen);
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
        // Common

        public static UICommon GetCommon(UICommonType commonType)
        {
            return GetOrLoadUI(commonType, CommonCache, CommonUIPaths, FolderCommon, UICommonRoot);
        }

        public static UICommon OpenCommon(UICommonType commonType)
        {
            var common = GetCommon(commonType);
            if (common == null) return null;
            if (!common.gameObject.activeSelf) common.Open();
            return common;
        }

        public static void CloseCommon(UICommonType commonType)
        {
            if (IsOpenedUI(commonType, CommonCache)) CommonCache[commonType].Close();
        }

        private static void ApplyCommons(UIScreen screen)
        {
            var wanted = screen.Commons;
            foreach (var type in new List<UICommonType>(CommonCache.Keys))
            {
                if (Array.IndexOf(wanted, type) < 0) CloseCommon(type);
            }
            foreach (var type in wanted) OpenCommon(type);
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
