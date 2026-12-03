using MelodyDuo.UI;
using TMPro;
using UI.Flow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;
using static MelodyDuo.EditorTools.UIBuilderKit;

namespace MelodyDuo.EditorTools
{
    /// <summary>
    /// Rebuilds fonts, common UI prefabs, screen prefabs and the Main scene from code.
    /// Re-running overwrites the generated prefabs (do layout changes here, not by hand).
    /// Reference resolution: 1080x1920 portrait.
    /// </summary>
    public static partial class UIBuilder
    {
        public const string CommonDir = "Assets/Prefabs/UI/Common/";
        public const string ScreenDir = "Assets/Prefabs/UI/Screens/";
        public const string MainScene = "Assets/Scenes/Main.unity";
        public const string ScreensNode = "UI Screens";
        public const string CommonNode = "UI Common";
        public static readonly Vector2 Reference = new Vector2(1080, 1920);

        // Prefab rule: only parts used on more than one screen are prefabs (Common/), plus list-item templates
        // that code will spawn from data (ListItems/). Anything used on a single screen is built inline.
        public const string BtnPillYellow = CommonDir + "Btn_PillYellow.prefab";
        public const string BtnIcon = CommonDir + "Btn_Icon.prefab";
        public const string CurrencyCounter = CommonDir + "CurrencyCounter.prefab";
        public const string ProgressBar = CommonDir + "ProgressBar.prefab";
        public const string TopBar = CommonDir + "TopBar.prefab";
        public const string GameplayHud = CommonDir + "GameplayHUD.prefab";

        public const string ScreenLoading = ScreenDir + "Screen_Loading.prefab";
        public const string ScreenHome = ScreenDir + "Screen_Home.prefab";

        [MenuItem("Melody Duo/UI/Build All", priority = 0)]
        public static void BuildAll()
        {
            LockPortrait();
            BuildFonts();
            BuildCommon();
            BuildScreens();
            BuildFlow();            // UIBuilder.Flow.cs
            BuildMainScene();
        }

        [MenuItem("Melody Duo/UI/0. Lock Portrait", priority = 10)]
        public static void LockPortrait()
        {
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            AssetDatabase.SaveAssets();
        }

        // ---------------------------------------------------------------- Fonts
        [MenuItem("Melody Duo/UI/1. Build Fonts", priority = 11)]
        public static void BuildFonts()
        {
            CreateFontAsset(FontRoot + "Fredoka-Bold.ttf", BoldFont);
            CreateFontAsset(FontRoot + "Fredoka-SemiBold.ttf", SemiBoldFont);

            if (AssetDatabase.LoadAssetAtPath<Material>(OutlineMaterial) == null)
            {
                var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BoldFont);
                var mat = new Material(font.material) { name = "Fredoka-Bold SDF Outline" };
                mat.EnableKeyword(ShaderUtilities.Keyword_Outline);
                mat.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.22f);
                mat.SetColor(ShaderUtilities.ID_OutlineColor, OutlineColor);
                mat.EnableKeyword(ShaderUtilities.Keyword_Underlay);
                mat.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0.08f, 0f, 0.25f, 0.55f));
                mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.7f);
                mat.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.2f);
                AssetDatabase.CreateAsset(mat, OutlineMaterial);
            }
            AssetDatabase.SaveAssets();
        }

        private static void CreateFontAsset(string ttfPath, string assetPath)
        {
            if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath) != null) return;
            var source = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (source == null) { Debug.LogError($"[UIBuilder] Font not found: {ttfPath}"); return; }

            var fa = TMP_FontAsset.CreateFontAsset(source, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024,
                AtlasPopulationMode.Dynamic);
            fa.name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            AssetDatabase.CreateAsset(fa, assetPath);
            fa.atlasTextures[0].name = fa.name + " Atlas";
            AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
            fa.material.name = fa.name + " Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);
            fa.TryAddCharacters(" !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~");
            EditorUtility.SetDirty(fa);
        }

        // ---------------------------------------------------------------- Common prefabs
        [MenuItem("Melody Duo/UI/2. Build Common Prefabs", priority = 12)]
        public static void BuildCommon()
        {
            BuildPillButton(BtnPillYellow, "Common/btn_pill_yellow.png", "Common/icon_play.png", DarkText, "Play", false);
            BuildIconButton();
            BuildCurrencyCounter();
            BuildProgressBar();
            BuildMenuParts(); // ScreenHeader, TabButton + list-item templates (UIBuilder.Screens.cs)
            BuildTopBar();
            BuildGameplayHud(); // UIBuilder.Screens.cs
            AssetDatabase.SaveAssets();
            Debug.Log("[UIBuilder] Common prefabs built.");
        }

        private static GameObject ButtonRoot(string name, string baseSprite, Vector2 size)
        {
            var root = Node(name, null);
            Place(root, new Vector2(0.5f, 0.5f), Vector2.zero, size);
            var img = Img(root, baseSprite, raycast: true);
            var btn = root.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.ColorTint;
            var colors = btn.colors;
            colors.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            btn.colors = colors;
            return root;
        }

        private static void BuildPillButton(string path, string baseSprite, string icon, Color fg, string label, bool outline)
        {
            var root = ButtonRoot(System.IO.Path.GetFileNameWithoutExtension(path), baseSprite, new Vector2(640, 170));

            var content = Node("Content", root.transform);
            Stretch(content, 40, 40, 10, 22); // bottom inset: base has a thicker lower lip
            var h = content.AddComponent<HorizontalLayoutGroup>();
            h.childAlignment = TextAnchor.MiddleCenter;
            h.spacing = 24;
            h.childControlWidth = h.childControlHeight = true;
            h.childForceExpandWidth = h.childForceExpandHeight = false;

            var iconGo = Node("Icon", content.transform);
            Img(iconGo, icon, fg);
            Fixed(iconGo, 88, 88);

            var labelGo = Node("Label", content.transform);
            Text(labelGo, label, 84, fg, outline);

            SavePrefab(root, path);
        }

        /// <summary>Square button (base + icon), built inline. Only the Result screen uses it.</summary>
        private static GameObject SquareButton(Transform parent, string name, string baseSprite, string icon, Color fg)
        {
            var root = ButtonRoot(name, baseSprite, new Vector2(190, 190));
            root.transform.SetParent(parent, false);
            var iconGo = Node("Icon", root.transform);
            Place(iconGo, new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(110, 110));
            Img(iconGo, icon, fg);
            return root;
        }

        private static void BuildIconButton()
        {
            var root = Node("Btn_Icon", null);
            Place(root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(120, 120));
            var hit = root.AddComponent<Image>(); // invisible, larger touch area
            hit.color = new Color(1, 1, 1, 0);
            var iconGo = Node("Icon", root.transform);
            Stretch(iconGo, 8, 8, 8, 8);
            var icon = Img(iconGo, "Common/icon_settings.png");
            var btn = root.AddComponent<Button>();
            btn.targetGraphic = icon;
            SavePrefab(root, BtnIcon);
        }

        private static void BuildCurrencyCounter()
        {
            var root = Node("CurrencyCounter", null);
            Place(root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300, 84));

            var bg = Node("Bg", root.transform);
            Stretch(bg, 30, 0, 0, 0);
            Img(bg, "Common/currency_pill_bg.png");

            var icon = Node("Icon", root.transform);
            Place(icon, new Vector2(0, 0.5f), new Vector2(0, 0), new Vector2(96, 96), new Vector2(0, 0.5f));
            Img(icon, "Common/icon_coin.png");

            var amount = Node("Amount", root.transform);
            Stretch(amount, 100, 70, 0, 4);
            Text(amount, "5,000", 44, Color.white, outline: false, align: TextAlignmentOptions.Left);

            var plus = Node("PlusButton", root.transform);
            Place(plus, new Vector2(1, 0.5f), new Vector2(-12, 0), new Vector2(56, 56), new Vector2(1, 0.5f));
            var plusHit = plus.AddComponent<Image>();
            plusHit.color = new Color(1, 1, 1, 0);
            var plusIcon = Node("Icon", plus.transform);
            Stretch(plusIcon, 6, 6, 6, 6);
            var pi = Img(plusIcon, "Common/icon_plus.png");
            plus.AddComponent<Button>().targetGraphic = pi;

            SavePrefab(root, CurrencyCounter);
        }

        private static void BuildProgressBar()
        {
            var root = Node("ProgressBar", null);
            Place(root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760, 48));

            var track = Node("Track", root.transform);
            Stretch(track);
            Img(track, "Common/progress_bg.png");

            var area = Node("FillArea", root.transform);
            Stretch(area, 4, 4, 4, 4);
            var fill = Node("Fill", area.transform);
            var fillRt = Rt(fill);
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = new Vector2(0.7f, 1f);
            fillRt.offsetMin = fillRt.offsetMax = Vector2.zero;
            Img(fill, "Common/progress_fill_blue.png");

            var slider = root.AddComponent<Slider>();
            slider.fillRect = fillRt;
            slider.handleRect = null;
            slider.transition = Selectable.Transition.None;
            slider.interactable = false;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0;
            slider.maxValue = 1;
            slider.value = 0.7f;

            SavePrefab(root, ProgressBar);
        }

        /// <summary>Title ribbon (art + label), built inline inside the ScreenHeader prefab.</summary>
        private static GameObject TitleRibbonNode(Transform parent, string name)
        {
            var root = Node(name, parent);
            Place(root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(640, 150));
            Img(root, "Common/title_ribbon.png");
            var label = Node("Label", root.transform);
            Stretch(label, 90, 90, 10, 28);
            Text(label, "Title", 72, Color.white, outline: true);
            return root;
        }

        // ---------------------------------------------------------------- Screens
        [MenuItem("Melody Duo/UI/3. Build Screens", priority = 13)]
        public static void BuildScreens()
        {
            BuildLoadingScreen();
            BuildHomeScreen();
            BuildSongsScreen();
            BuildGameplayScreen();
            BuildResultScreen();
            BuildShopScreen();
            BuildSettingsScreen();
            BuildEventScreen();
            BuildRankScreen();
            BuildActionPhaseScreen(); // UIBuilder.ActionPhase.cs
            AssetDatabase.SaveAssets();
            Debug.Log("[UIBuilder] Screens built.");
        }

        private static (GameObject root, Transform safe) ScreenRoot(string name, string background)
        {
            var root = Node(name, null);
            Stretch(root);
            root.AddComponent<CanvasGroup>();

            // Background bleeds under the notch; keeps aspect by covering the screen.
            var bgHolder = Node("Background", root.transform);
            Stretch(bgHolder);
            var mask = bgHolder.AddComponent<RectMask2D>();
            mask.enabled = true;
            var bg = Node("Image", bgHolder.transform);
            Place(bg, new Vector2(0.5f, 0.5f), Vector2.zero, Reference);
            Img(bg, background, preserveAspect: false);
            var fitter = bg.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = Reference.x / Reference.y;

            var safe = Node("SafeArea", root.transform);
            Stretch(safe);
            safe.AddComponent<SafeAreaFitter>();
            return (root, safe.transform);
        }

        private static void BuildLoadingScreen()
        {
            var (root, safe) = ScreenRoot("Screen_Loading", "Loading/bg_loading.png");

            var logo = Node("Logo", safe);
            Place(logo, new Vector2(0.5f, 1f), new Vector2(0, -200), new Vector2(900, 520));
            Img(logo, "Loading/logo.png");

            // Notes hang below the logo (logo spans y -200..-720 from the top), so they never overlap it.
            var decor = Node("Decor", safe);
            Band(decor, top: true, y: -740, height: 260);
            AddDecor(decor.transform, "Note_L", "Loading/note_float_white.png", new Vector2(-380, 70), 110, -12);
            AddDecor(decor.transform, "Note_M", "Loading/note_float_white.png", new Vector2(-170, -40), 90, 8);
            AddDecor(decor.transform, "Note_R", "Loading/note_float_white.png", new Vector2(330, 30), 110, 10);

            var group = Node("LoadingGroup", safe);
            Place(group, new Vector2(0.5f, 0f), new Vector2(0, 180), new Vector2(800, 160));
            var v = group.AddComponent<VerticalLayoutGroup>();
            v.childAlignment = TextAnchor.MiddleCenter;
            v.spacing = 28;
            v.childControlWidth = v.childControlHeight = true;
            v.childForceExpandWidth = v.childForceExpandHeight = false;

            var label = Node("Label", group.transform);
            Text(label, "Loading...", 54, Color.white, outline: true);

            var bar = Instance(ProgressBar, group.transform, "ProgressBar");
            Fixed(bar, 760, 48);

            SavePrefab(root, ScreenLoading);
        }

        // Home v2 layout, measured from ArtSource/UI/_Design/home_v2.png (941x1672 -> 1080x1920, x1.148).
        private static void BuildHomeScreen()
        {
            var (root, safe) = ScreenRoot("Screen_Home", "Home/bg_home.png");

            // --- Top bar comes from UI Common (ScreenView: bar = TopBarHome).

            // --- Hero: fills the space between the top bar and the song list; stage stays centred in it.
            var hero = Node("Hero", safe);
            Stretch(hero, 0, 0, 140, 1111);
            var stage = Node("Stage", hero.transform);
            Place(stage, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1000, 680));
            AddDecor(stage.transform, "OrbitRing", "Home/orbit_ring.png", new Vector2(0, 30), new Vector2(880, 290), 0);
            AddDecor(stage.transform, "PadBlue", "Home/ring_pad_blue.png", new Vector2(-167, -190), new Vector2(380, 158), 0);
            AddDecor(stage.transform, "PadPink", "Home/ring_pad_pink.png", new Vector2(195, -232), new Vector2(380, 158), 0);
            AddDecor(stage.transform, "BeamBlue", "Home/beam_blue.png", new Vector2(-150, -150), new Vector2(40, 130), 0);
            AddDecor(stage.transform, "BeamPink", "Home/beam_pink.png", new Vector2(190, -195), new Vector2(40, 130), 0);
            // Tiles use the original v1 cards (upright art, tilted here); the v2 slab art is kept in Home/ but unused.
            AddDecor(stage.transform, "TilePink", "Home/tile_card_pink.png", new Vector2(160, 10), new Vector2(315, 420), -9);
            AddDecor(stage.transform, "TileBlue", "Home/tile_card_blue.png", new Vector2(-130, 45), new Vector2(315, 420), 9);
            AddDecor(stage.transform, "Note_Pink", "Common/icon_music_pink.png", new Vector2(-310, 270), 110, -8);
            AddDecor(stage.transform, "Note_Blue", "Home/icon_music_blue.png", new Vector2(300, 280), 100, 8);
            AddDecor(stage.transform, "Sparkle_1", "Common/sparkle.png", new Vector2(-415, 165), 56, 0);
            AddDecor(stage.transform, "Sparkle_2", "Common/sparkle.png", new Vector2(-400, -50), 44, 0);
            AddDecor(stage.transform, "Sparkle_3", "Common/sparkle.png", new Vector2(-350, -80), 40, 0);
            AddDecor(stage.transform, "Sparkle_4", "Common/sparkle.png", new Vector2(345, 200), 56, 0);
            AddDecor(stage.transform, "Sparkle_5", "Common/sparkle.png", new Vector2(390, 110), 48, 0);
            AddDecor(stage.transform, "Sparkle_6", "Common/sparkle.png", new Vector2(380, -40), 40, 0);
            AddDecor(stage.transform, "Sparkle_7", "Common/sparkle.png", new Vector2(355, -120), 40, 0);

            // --- Song list panel (built inline: Home only)
            var songList = BuildSongListPanel(safe);
            Place(songList, new Vector2(0.5f, 0f), new Vector2(0, 697), new Vector2(980, 420), new Vector2(0.5f, 0f));

            // --- Play button
            var play = Instance(BtnPillYellow, safe, "PlayButton");
            Place(play, new Vector2(0.5f, 0f), new Vector2(0, 433), new Vector2(690, 207), new Vector2(0.5f, 0f));
            play.transform.Find("Content/Label").GetComponent<TextMeshProUGUI>().fontSize = 116;
            Fixed(play.transform.Find("Content/Icon").gameObject, 104, 104);
            var playContent = play.transform.Find("Content").GetComponent<HorizontalLayoutGroup>();
            playContent.spacing = 56;

            // --- Bottom navigation
            var nav = Node("BottomNav", safe);
            Band(nav, top: false, y: 106, height: 252, l: 48, r: 48);
            var h = nav.AddComponent<HorizontalLayoutGroup>();
            h.childAlignment = TextAnchor.MiddleCenter;
            h.spacing = 22;
            h.childControlWidth = h.childControlHeight = true;
            h.childForceExpandWidth = true;
            h.childForceExpandHeight = false;
            AddNav(nav.transform, "ShopButton", "Shop", "Common/icon_shop.png");
            AddNav(nav.transform, "EventButton", "Event", "Common/icon_event.png");
            AddNav(nav.transform, "RewardButton", "Reward", "Common/icon_reward.png");
            AddNav(nav.transform, "RankButton", "Rank", "Common/icon_rank.png");

            SavePrefab(root, ScreenHome);
        }

        /// <summary>
        /// Top bar shared by Home and Shop: BackButton (hidden by default), coin + gem counters, SettingsButton.
        /// Default layout is Home's (counters from the left, settings on the right); Shop shows Back and centres the counters.
        /// </summary>
        private static void BuildTopBar()
        {
            var root = Node("TopBar", null);
            Place(root, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(984, 120));

            var back = Instance(BtnIcon, root.transform, "BackButton");
            Place(back, new Vector2(0, 0.5f), Vector2.zero, new Vector2(110, 110), new Vector2(0, 0.5f));
            Img(back.transform.Find("Icon").gameObject, "Common/icon_back.png");
            back.SetActive(false);

            var coins = Instance(CurrencyCounter, root.transform, "CoinCounter");
            Place(coins, new Vector2(0, 0.5f), Vector2.zero, new Vector2(350, 90), new Vector2(0, 0.5f));
            SetupCounter(coins, "Common/icon_coin.png", "5,000");
            var gems = Instance(CurrencyCounter, root.transform, "GemCounter");
            Place(gems, new Vector2(0, 0.5f), new Vector2(408, 0), new Vector2(310, 90), new Vector2(0, 0.5f));
            SetupCounter(gems, "Common/icon_gem.png", "320");

            var settings = Instance(BtnIcon, root.transform, "SettingsButton");
            Place(settings, new Vector2(1, 0.5f), Vector2.zero, new Vector2(130, 130), new Vector2(1, 0.5f));

            SavePrefab(root, TopBar);
        }

        private static void SetupCounter(GameObject counter, string icon, string amount)
        {
            Img(counter.transform.Find("Icon").gameObject, icon);
            Place(counter.transform.Find("Icon").gameObject, new Vector2(0, 0.5f), Vector2.zero, new Vector2(100, 100), new Vector2(0, 0.5f));
            var text = counter.transform.Find("Amount").GetComponent<TextMeshProUGUI>();
            text.text = amount;
            text.fontSize = 50;
            Stretch(counter.transform.Find("Amount").gameObject, 116, 70, 0, 4);
        }

        private static void AddNav(Transform parent, string name, string label, string icon)
        {
            // Nav item (slot + icon + label), built inline: only Home has a bottom nav.
            var item = Node(name, parent);
            Fixed(item, 229, 252); // 4 x 229 + 3 x 22 spacing = 982 = band width

            var slot = Node("Slot", item.transform);
            Stretch(slot);
            var slotImg = Img(slot, "Home/bottom_nav_bg.png", raycast: true);

            var iconGo = Node("Icon", item.transform);
            Place(iconGo, new Vector2(0.5f, 1f), new Vector2(0, -14), new Vector2(150, 150));
            Img(iconGo, icon);

            var labelGo = Node("Label", item.transform);
            Band(labelGo, top: false, y: 16, height: 64);
            Text(labelGo, label, 48, Color.white, outline: true);

            item.AddComponent<Button>().targetGraphic = slotImg;
        }

        // ---------------------------------------------------------------- Home parts
        private static readonly Color MutedLilac = Hex("#B9A3F0");

        /// <summary>"Song List" card: frame, tab label, cover + play overlay, title, artist, difficulty chip, best score.
        /// Positions are measured from the frame's top-left corner (980x420).</summary>
        private static GameObject BuildSongListPanel(Transform parent)
        {
            var root = Node("SongListPanel", parent);
            Place(root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(980, 420));

            var frame = Node("Frame", root.transform);
            Stretch(frame);
            Img(frame, "Home/songlist_frame.png", preserveAspect: false);

            var tab = Node("Tab", root.transform);
            AtTopLeft(tab, 70, 0, 400, 92, pivotX: 0f, pivotY: 1f);
            var tabIcon = Node("Icon", tab.transform);
            Place(tabIcon, new Vector2(0, 0.5f), new Vector2(10, 0), new Vector2(56, 56), new Vector2(0, 0.5f));
            Img(tabIcon, "Common/icon_music_note.png");
            var tabLabel = Node("Label", tab.transform);
            Stretch(tabLabel, 90, 0, 0, 4);
            Text(tabLabel, "Song List", 48, Color.white, outline: true, align: TextAlignmentOptions.Left);

            // Cover art + frame + play button
            var cover = Node("Cover", root.transform);
            AtTopLeft(cover, 156, 250, 246, 246);
            var art = Node("Art", cover.transform);
            Stretch(art, 6, 6, 6, 6);
            Img(art, "Covers/cover_sunset_harmony.png");
            var coverFrame = Node("Frame", cover.transform);
            Stretch(coverFrame);
            Img(coverFrame, "Home/cover_frame.png");
            var playOverlay = Node("PlayButton", cover.transform);
            Place(playOverlay, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(116, 116));
            var po = Img(playOverlay, "Home/play_overlay.png", raycast: true);
            playOverlay.AddComponent<Button>().targetGraphic = po;

            AddDivider(root.transform, "Divider_L", 304, 247, 230);

            // Song info
            var info = Node("Info", root.transform);
            AtTopLeft(info, 330, 140, 420, 230, pivotX: 0f, pivotY: 1f);

            var title = Node("Title", info.transform);
            Band(title, top: true, y: 0, height: 62);
            Text(title, "Sunset Harmony", 50, Color.white, outline: false, align: TextAlignmentOptions.Left);

            var artist = Node("Artist", info.transform);
            Band(artist, top: true, y: -64, height: 48);
            Text(artist, "Luna Fields", 38, MutedLilac, outline: false, bold: false, align: TextAlignmentOptions.Left);

            var chip = Node("DifficultyChip", info.transform);
            Place(chip, new Vector2(0, 1), new Vector2(4, -128), new Vector2(214, 66), new Vector2(0, 1));
            Img(chip, "Home/chip_difficulty.png").pixelsPerUnitMultiplier = 1.28f; // tuned by hand in the editor
            // No star on the chip: removed by hand in the editor, the label alone fills the chip.
            var chipLabel = Node("Label", chip.transform);
            Stretch(chipLabel); // label centred over the whole chip (tuned by hand in the editor)
            Text(chipLabel, "Normal", 36, DarkText, align: TextAlignmentOptions.Center);

            AddDivider(root.transform, "Divider_R", 631, 282, 150);

            // Best score
            var best = Node("BestScore", root.transform);
            AtTopLeft(best, 804, 282, 300, 160);
            var bestLabel = Node("Label", best.transform);
            Band(bestLabel, top: true, y: 0, height: 44);
            Text(bestLabel, "Best Score", 34, MutedLilac, bold: false);
            var bestValue = Node("Value", best.transform);
            Band(bestValue, top: true, y: -40, height: 62);
            Text(bestValue, "982,340", 52, Color.white, outline: true);
            var stars = Node("Stars", best.transform);
            Band(stars, top: false, y: 0, height: 56);
            var sh = stars.AddComponent<HorizontalLayoutGroup>();
            sh.childAlignment = TextAnchor.MiddleCenter;
            sh.spacing = 8;
            sh.childControlWidth = sh.childControlHeight = true;
            sh.childForceExpandWidth = sh.childForceExpandHeight = false;
            for (int i = 1; i <= 3; i++)
            {
                var s = Node("Star" + i, stars.transform);
                Img(s, "Common/icon_star_filled.png");
                Fixed(s, 52, 52);
            }

            return root;
        }

        /// <summary>Place a child by its centre (or chosen pivot) measured from the parent's top-left corner.</summary>
        private static RectTransform AtTopLeft(GameObject go, float x, float y, float w, float h, float pivotX = 0.5f, float pivotY = 0.5f)
        {
            var rt = Rt(go);
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(pivotX, pivotY);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        private static void AddDivider(Transform parent, string name, float x, float centreY, float height)
        {
            var d = Node(name, parent);
            AtTopLeft(d, x, centreY, 4, height);
            var img = d.AddComponent<Image>();
            img.color = new Color(0.72f, 0.62f, 0.95f, 0.55f);
            img.raycastTarget = false;
        }

        private static GameObject AddDecor(Transform parent, string name, string sprite, Vector2 pos, float size, float rotZ)
            => AddDecor(parent, name, sprite, pos, new Vector2(size, size), rotZ);

        private static GameObject AddDecor(Transform parent, string name, string sprite, Vector2 pos, Vector2 size, float rotZ)
        {
            var go = Node(name, parent);
            Place(go, new Vector2(0.5f, 0.5f), pos, size);
            go.transform.localRotation = Quaternion.Euler(0, 0, rotZ);
            Img(go, sprite);
            return go;
        }

        // ---------------------------------------------------------------- Scene
        [MenuItem("Melody Duo/UI/4. Build Main Scene", priority = 14)]
        public static void BuildMainScene()
        {
            var active = EditorSceneManager.GetActiveScene();
            if (active.isDirty && active.path != MainScene)
            {
                Debug.LogError($"[UIBuilder] Active scene '{active.path}' has unsaved changes. Save it first.");
                return;
            }
            if (active.isDirty && active.path == MainScene)
            {
                // The rebuild replaces the scene: keep a copy of unsaved hand edits so they can be recovered.
                string backup = $"Temp/MainBeforeBuild_{System.DateTime.Now:yyyyMMdd_HHmmss}.unity";
                EditorSceneManager.SaveScene(active, backup, saveAsCopy: true);
                Debug.LogWarning($"[UIBuilder] Main had unsaved changes; copy saved to {backup} before rebuilding.");
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Hex("#1B0B3F");
            camGo.transform.position = new Vector3(0, 0, -10);

            var canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.layer = LayerMask.NameToLayer("UI");
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = Reference;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;
            scaler.referencePixelsPerUnit = 100;
            canvasGo.AddComponent<CanvasAspectMatcher>();

            // "UI Screens" (one screen at a time) and "UI Common" (shared bars drawn on top) — names set by hand in the editor.
            var screens = Node(ScreensNode, canvasGo.transform);
            Stretch(screens);
            screens.AddComponent<ScreenManager>(); // starts on Loading at runtime; Home is shown in the editor
            var loading = Instance(ScreenLoading, screens.transform, "Screen_Loading");
            var home = Instance(ScreenHome, screens.transform, "Screen_Home");
            loading.SetActive(false);
            home.SetActive(true);
            foreach (var path in ExtraScreens)
            {
                var s = Instance(path, screens.transform, System.IO.Path.GetFileNameWithoutExtension(path));
                s.SetActive(false);
            }

            BuildCommonLayer(canvasGo.transform); // UIBuilder.Flow.cs

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            System.IO.Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, MainScene);

            var list = new System.Collections.Generic.List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(MainScene, true) };
            foreach (var s in EditorBuildSettings.scenes)
                if (s.path != MainScene) list.Add(s);
            EditorBuildSettings.scenes = list.ToArray();
            Debug.Log("[UIBuilder] Main scene built.");
        }
    }
}
