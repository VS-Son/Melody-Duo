using System;
using System.Collections.Generic;
using Core;
using UI.Base;
using UI.Config;
using UI.Screen_Root;
using UnityEngine;

namespace UI.Core
{
    public enum UIScreenType {None = -1, HomeScreen, ActionPhaseScreen, GameplayScreen, LoadingScreen, SongsScreen, ResultScreen, ShopScreen, SettingsScreen, EventScreen, RankScreen, CustomizeScreen, ReviveScreen}

    // Append new values at the end: PopupUIConfig stores the enum as an int.
    public enum UIPopupType {TileUpgradePopup, LoadingPopup, PausePopup, QuitPopup, SurePopup, RestartPopup, NoInternetPopup, CoinsPopup, AdUnavailablePopup, CoinsAddedPopup, UnlockPopup}

    // Append new values at the end: configs and screens store the enum as an int.
    public enum UICommonType {TopBar, NavBar}

    [Serializable]
    public class UIScreenConfig
    {
        public UIScreenType screenUIType;
        public string path;
        [Tooltip("Opens on top of the current screen, which stays open below (Revive over Gameplay).")]
        public bool overlay;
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
        private readonly List<UIPopup> _popupStack = new();

        public static UIScreenType? CurrentScreen;
        public static UIScreenType? PreviousScreen;

        private static readonly HashSet<UIScreenType> OverlayScreens = new();
        private static UIScreenType? _below; // the screen kept open under an overlay screen

        /// <summary>The current screen, or the one below it when the current one is an overlay.</summary>
        public static UIScreenType? BaseScreen => _below ?? CurrentScreen;

        public static bool IsOverlay(UIScreenType screenType) => OverlayScreens.Contains(screenType);


        private void Awake()
        {
            InitConfig();
        }

        private void InitConfig()
        {
            ScreenPaths.Clear();
            OverlayScreens.Clear();
            _below = null;
            PopupPaths.Clear();
            CommonUIPaths.Clear();
            for (var i = 0; i <ListScreenConfig.Count; i++)
            {
                ScreenPaths[ListScreenConfig[i].screenUIType] = ListScreenConfig[i].path;
                OrderScreen[ListScreenConfig[i].screenUIType] = i;
                if (ListScreenConfig[i].overlay) OverlayScreens.Add(ListScreenConfig[i].screenUIType);

            }
            if (popupUIConfig != null)
            {
                foreach (var p in popupUIConfig.popupUIConfigs)
                    PopupPaths[p.popupUIType] = p.path;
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
                Debug.LogError($"[UIManager] Cannot load prefab at path: Resources/{folder}{path}");
                return null;
            }
            var instance = Instantiate(prefab, root);
            var ui = instance.GetComponent<T>();
            if (ui == null)
            {
                Debug.LogError($"[UIManager] Prefab {type} missing component {typeof(T).Name}");
                Destroy(instance);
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
        private static class UITypeCache<T, TKey> where T : UIBase where TKey : struct, Enum
        {
            public static readonly TKey Type;
            public static readonly bool IsValid;

            static UITypeCache()
            {
                var name = typeof(T).Name;
                if (name.EndsWith("Common")) name = name.Substring(0, name.Length - "Common".Length);
                IsValid = Enum.TryParse<TKey>(name, out var type);
                Type = type;

                if (!IsValid)
                {
                    Debug.LogError($"[UIManager] {typeof(T).Name} not found in {typeof(TKey).Name}");
                }
            }
        }
        // Screen

        public static UIScreen OpenScreen(UIScreenType screenType)
        {
            var overlay = IsOverlay(screenType);
            var below = BaseScreen;
            if (CurrentScreen.HasValue && CurrentScreen.Value != screenType && !(overlay && CurrentScreen == below))
            {
                CloseScreen (CurrentScreen.Value);
            }
            // Back from an overlay to the screen below it: that one never closed, so it is not opened again.
            var stillOpen = !overlay && _below == screenType;
            if (!overlay && _below.HasValue && !stillOpen) CloseScreen(_below.Value);
            _below = null;

            var screen = GetScreen(screenType);
            if (screen == null) return null;
            CloseAllPopups();
            if (overlay)
            {
                _below = below;
                screen.transform.SetAsLastSibling();
            }
            if (!stillOpen) screen.Open();
            ApplyCommons(screen);
            PreviousScreen   = CurrentScreen;
            CurrentScreen = screenType;
            return screen;
        }
        public static UIScreen GetScreen(UIScreenType screenType)
        {
            return GetOrLoadUI(screenType, ScreenCache, ScreenPaths, FolderScreen, UIScreenRoot);
        }

        public static T GetScreen<T>() where T : UIScreen
        {
            if (!UITypeCache<T, UIScreenType>.IsValid) return null;
            return GetScreen(UITypeCache<T, UIScreenType>.Type) as T;
        }
        private static void CloseScreen(UIScreenType screenType)
        {
            if (ScreenCache.TryGetValue(screenType, out var screen) && IsOpenedUI(screenType, ScreenCache))
            {
                screen.Close();
            }
        }
        // Popup

        /// <summary>Open a popup on top of the current screen and of any popup already open.</summary>
        public static UIPopup OpenPopup(UIPopupType popupType)
        {
            var popup = GetOrLoadUI(popupType, PopupCache, PopupPaths, FolderPopup, UIPopupRoot);
            if (popup == null) return null;
            var stack = Instance._popupStack;
            stack.Remove(popup);
            stack.Add(popup);
            popup.transform.SetAsLastSibling();
            popup.Open();
            return popup;
        }

        public static void ClosePopup(UIPopup popup)
        {
            if (popup == null || !Instance._popupStack.Remove(popup)) return;
            popup.Close();
        }

        /// <summary>Close the popup on top. Returns false when none is open.</summary>
        public static bool CloseTopPopup()
        {
            var stack = Instance._popupStack;
            if (stack.Count == 0) return false;
            ClosePopup(stack[stack.Count - 1]);
            return true;
        }

        public static void CloseAllPopups()
        {
            while (CloseTopPopup()) {}
        }

        // Common

        public static UICommon OpenCommon(UICommonType commonType)
        {
            var common = GetCommon(commonType);
            if (common == null) return null;
            if (!common.gameObject.activeSelf) common.Open();
            return common;
        }

        public static UICommon GetCommon(UICommonType commonType)
        {
            return GetOrLoadUI(commonType, CommonCache, CommonUIPaths, FolderCommon, UICommonRoot);
        }

        public static T GetCommon<T>() where T : UICommon
        {
            if (!UITypeCache<T, UICommonType>.IsValid) return null;
            return GetCommon(UITypeCache<T, UICommonType>.Type) as T;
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
            foreach (var type in wanted)
            {
                var common = OpenCommon(type);
                if (common != null) common.Refresh(screen);
            }
        }

        private static TValue GetOrLoadUI<TValue, TKey>(TKey type, Dictionary<TKey, TValue> cache, Dictionary<TKey, string> paths, string folder, Transform root) where TValue : UIBase
        {
            if (cache.TryGetValue(type, out var ui) && ui != null)
                return ui;

            cache.Remove(type);

            ui = LoadUI<TValue, TKey>(type, paths, folder, root);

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
