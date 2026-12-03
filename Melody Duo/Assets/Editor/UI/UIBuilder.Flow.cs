using System;
using MelodyDuo.UI;
using TMPro;
using UI.Flow;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static MelodyDuo.EditorTools.UIBuilderKit;

namespace MelodyDuo.EditorTools
{
    /// <summary>
    /// Adds the runtime flow components (ScreenView, NavButton, TabGroup, PrefToggle, LoadingScreen, GameplayDemo)
    /// to the generated screen prefabs, and builds the "UI Common" layer of the Main scene. Runs after the layout builders, so layout code stays free of behaviour.
    /// </summary>
    public static partial class UIBuilder
    {
        [MenuItem("Melody Duo/UI/3b. Wire Screen Flow", priority = 13)]
        public static void BuildFlow()
        {
            EditPrefab(ScreenLoading, root =>
            {
                View(root, ScreenId.Loading);
                var loading = Add<LoadingScreen>(root);
                SetRef(loading, "progress", Need(root, "SafeArea/LoadingGroup/ProgressBar").GetComponent<Slider>());
            });

            EditPrefab(ScreenHome, root =>
            {
                View(root, ScreenId.Home, CommonBar.TopBarHome);
                Nav(root, "SafeArea/PlayButton", NavAction.Push, ScreenId.ActionPhase);
                Nav(root, "SafeArea/SongListPanel/Cover/PlayButton", NavAction.Push, ScreenId.ActionPhase);

                // Tapping the Song List card (outside its play button) opens the full song list.
                var panel = Need(root, "SafeArea/SongListPanel");
                var frame = Need(panel, "Frame").GetComponent<Image>();
                frame.raycastTarget = true;
                var panelBtn = Add<Button>(panel);
                panelBtn.targetGraphic = frame;
                panelBtn.transition = Selectable.Transition.None;
                Nav(root, "SafeArea/SongListPanel", NavAction.Push, ScreenId.Songs);

                Nav(root, "SafeArea/BottomNav/ShopButton", NavAction.Push, ScreenId.Shop);
                Nav(root, "SafeArea/BottomNav/EventButton", NavAction.Push, ScreenId.Event);
                Nav(root, "SafeArea/BottomNav/RewardButton", NavAction.Push, ScreenId.Event); // daily reward lives in Event for now
                Nav(root, "SafeArea/BottomNav/RankButton", NavAction.Push, ScreenId.Rank);
            });

            EditPrefab(ScreenSongs, root =>
            {
                View(root, ScreenId.Songs, CommonBar.Header, "Songs");
                Tabs(root, "SafeArea/Tabs");
                foreach (Transform row in Need(root, "SafeArea/List/Viewport/Content").transform)
                    Nav(row.gameObject, "PlayButton", NavAction.Push, ScreenId.ActionPhase);
            });

            EditPrefab(ScreenGameplay, root =>
            {
                View(root, ScreenId.Gameplay, CommonBar.GameplayHud);
                Add<GameplayDemo>(root); // drives the HUD in UI Common
            });

            EditPrefab(ScreenActionPhase, root =>
            {
                View(root, ScreenId.ActionPhase, CommonBar.TopBarAction);
                Nav(root, "SafeArea/TuneButton", NavAction.Push, ScreenId.Settings);
                var left = Add<HoldPad>(Need(root, "SafeArea/Pads/PadBlue"));
                var right = Add<HoldPad>(Need(root, "SafeArea/Pads/PadPink"));
                var hold = Add<HoldToStart>(root);
                SetRef(hold, "leftPad", left);
                SetRef(hold, "rightPad", right);
            });

            EditPrefab(ScreenResult, root =>
            {
                View(root, ScreenId.Result);
                Nav(root, "SafeArea/Buttons/HomeButton", NavAction.Root, ScreenId.Home);
                Nav(root, "SafeArea/Buttons/RetryButton", NavAction.Replace, ScreenId.Gameplay);
                Nav(root, "SafeArea/Buttons/NextButton", NavAction.Replace, ScreenId.Songs);
            });

            EditPrefab(ScreenShop, root =>
            {
                View(root, ScreenId.Shop, CommonBar.TopBarShop);
                Tabs(root, "SafeArea/Tabs");
            });

            EditPrefab(ScreenSettings, root =>
            {
                View(root, ScreenId.Settings, CommonBar.Header, "Settings");
                Pref(root, "SafeArea/AudioGroup/Row_Music/Toggle", GameSettings.MusicKey, true);
                Pref(root, "SafeArea/AudioGroup/Row_SFX/Toggle", GameSettings.SfxKey, true);
                Pref(root, "SafeArea/AudioGroup/Row_Vibration/Toggle", GameSettings.VibrationKey, false);
            });

            EditPrefab(ScreenEvent, root =>
            {
                View(root, ScreenId.Event, CommonBar.Header, "Event");
            });

            EditPrefab(ScreenRank, root =>
            {
                View(root, ScreenId.Rank, CommonBar.Header, "Rank");
                Tabs(root, "SafeArea/Tabs");
            });

            AssetDatabase.SaveAssets();
            Debug.Log("[UIBuilder] Screen flow wired.");
        }

        /// <summary>
        /// "UI Common": layer above all screens with one instance of each shared bar. CommonUI shows the bar the
        /// current screen asks for. Default state matches Home (the screen active in the editor).
        /// </summary>
        private static void BuildCommonLayer(Transform canvas)
        {
            var common = Node(CommonNode, canvas);
            Stretch(common);
            var safe = Node("SafeArea", common.transform);
            Stretch(safe);
            safe.AddComponent<SafeAreaFitter>();

            var homeBar = Instance(TopBar, safe.transform, "TopBarHome");
            Band(homeBar, top: true, y: -24, height: 120, l: 56, r: 40);

            // Shop layout: back on the left, counters centred, no settings.
            var shopBar = Instance(TopBar, safe.transform, "TopBarShop");
            Band(shopBar, top: true, y: -24, height: 120, l: 30, r: 30);
            Need(shopBar, "BackButton").SetActive(true);
            Need(shopBar, "SettingsButton").SetActive(false);
            Place(Need(shopBar, "CoinCounter"), new Vector2(0.5f, 0.5f), new Vector2(-165, 0), new Vector2(320, 90));
            Place(Need(shopBar, "GemCounter"), new Vector2(0.5f, 0.5f), new Vector2(175, 0), new Vector2(290, 90));

            // Action Phase layout: purple square pause button on the left, coins only on the right.
            var actionBar = Instance(TopBar, safe.transform, "TopBarAction");
            Band(actionBar, top: true, y: -24, height: 120, l: 36, r: 24);
            var pause = Need(actionBar, "BackButton");
            pause.SetActive(true);
            pause.name = "PauseButton";
            Place(pause, new Vector2(0, 0.5f), Vector2.zero, new Vector2(100, 92), new Vector2(0, 0.5f));
            StylePauseSquare(pause); // UIBuilder.Gameplay.cs
            Need(actionBar, "SettingsButton").SetActive(false);
            Need(actionBar, "GemCounter").SetActive(false);
            Need(actionBar, "CoinCounter/PlusButton").SetActive(false);
            Place(Need(actionBar, "CoinCounter"), new Vector2(1, 0.5f), Vector2.zero, new Vector2(270, 90), new Vector2(1, 0.5f));

            var header = Instance(ScreenHeader, safe.transform, "Header");
            Band(header, top: true, y: 0, height: 230);

            var hud = Instance(GameplayHud, safe.transform, "GameplayHUD");
            Band(hud, top: true, y: -9, height: 150, l: 32, r: 32); // gameplay_v2 layout

            // Buttons
            Nav(homeBar, "SettingsButton", NavAction.Push, ScreenId.Settings);
            Nav(homeBar, "CoinCounter/PlusButton", NavAction.Push, ScreenId.Shop);
            Nav(homeBar, "GemCounter/PlusButton", NavAction.Push, ScreenId.Shop);
            Nav(shopBar, "BackButton", NavAction.Back);
            Nav(actionBar, "PauseButton", NavAction.Back);
            Nav(header, "BackButton", NavAction.Back);
            Nav(hud, "PauseButton", NavAction.Back); // no pause menu yet

            var ui = common.AddComponent<CommonUI>();
            var so = new SerializedObject(ui);
            so.FindProperty("topBarHome").objectReferenceValue = homeBar;
            so.FindProperty("topBarShop").objectReferenceValue = shopBar;
            so.FindProperty("topBarAction").objectReferenceValue = actionBar;
            so.FindProperty("header").objectReferenceValue = header;
            so.FindProperty("headerTitle").objectReferenceValue = Need(header, "Title/Label").GetComponent<TextMeshProUGUI>();
            so.FindProperty("gameplayHud").objectReferenceValue = hud;
            so.FindProperty("hudProgress").objectReferenceValue = Need(hud, "SongProgress").GetComponent<Slider>();
            so.FindProperty("hudScore").objectReferenceValue = Need(hud, "ScorePill/Score").GetComponent<TextMeshProUGUI>();
            so.ApplyModifiedPropertiesWithoutUndo();
            ui.Show(CommonBar.TopBarHome);
        }

        private static void EditPrefab(string path, Action<GameObject> edit)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                edit(root);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static GameObject Need(GameObject root, string path)
        {
            var t = root.transform.Find(path);
            if (t == null) throw new Exception($"[UIBuilder] '{root.name}' has no child '{path}' (layout renamed?)");
            return t.gameObject;
        }

        private static T Add<T>(GameObject go) where T : Component => go.GetComponent<T>() ?? go.AddComponent<T>();

        private static void SetRef(UnityEngine.Object target, string field, UnityEngine.Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void View(GameObject root, ScreenId id, CommonBar bar = CommonBar.None, string title = "")
        {
            var so = new SerializedObject(Add<ScreenView>(root));
            so.FindProperty("id").enumValueIndex = (int)id;
            so.FindProperty("bar").enumValueIndex = (int)bar;
            so.FindProperty("title").stringValue = title;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Nav(GameObject root, string path, NavAction action, ScreenId target = ScreenId.Home)
        {
            var go = Need(root, path);
            if (go.GetComponent<Button>() == null)
                throw new Exception($"[UIBuilder] '{root.name}/{path}' has no Button");
            var so = new SerializedObject(Add<NavButton>(go));
            so.FindProperty("action").enumValueIndex = (int)action;
            so.FindProperty("target").enumValueIndex = (int)target;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Tabs(GameObject root, string path)
        {
            var so = new SerializedObject(Add<TabGroup>(Need(root, path)));
            so.FindProperty("onSprite").objectReferenceValue = LoadSprite("Common/tab_on.png");
            so.FindProperty("offSprite").objectReferenceValue = LoadSprite("Common/tab_off.png");
            so.FindProperty("onTextColor").colorValue = RowText;
            so.FindProperty("offTextColor").colorValue = Color.white;
            so.FindProperty("selected").intValue = 0;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Pref(GameObject root, string path, string key, bool fallback)
        {
            var so = new SerializedObject(Add<PrefToggle>(Need(root, path)));
            so.FindProperty("key").stringValue = key;
            so.FindProperty("defaultValue").boolValue = fallback;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
