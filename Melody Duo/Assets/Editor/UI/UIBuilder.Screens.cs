using MelodyDuo.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static MelodyDuo.EditorTools.UIBuilderKit;

namespace MelodyDuo.EditorTools
{
    /// <summary>
    /// Songs, Gameplay, Level Complete, Shop, Settings, Event and Rank screens.
    /// Layout measured from ArtSource/UI/_Design/design_v1.png, scaled to the 1080x1920 reference.
    /// </summary>
    public static partial class UIBuilder
    {
        public const string PartsDir = "Assets/Prefabs/UI/Parts/";
        public const string ScreenHeader = PartsDir + "ScreenHeader.prefab";
        public const string TabButton = PartsDir + "TabButton.prefab";
        public const string ToggleSwitchPrefab = PartsDir + "ToggleSwitch.prefab";
        public const string SongRow = PartsDir + "SongRow.prefab";
        public const string ShopPackRow = PartsDir + "ShopPackRow.prefab";
        public const string SettingsRow = PartsDir + "SettingsRow.prefab";
        public const string EventCard = PartsDir + "EventCard.prefab";
        public const string RankRow = PartsDir + "RankRow.prefab";
        public const string ResultRow = PartsDir + "ResultRow.prefab";

        public const string ScreenSongs = ScreenDir + "Screen_Songs.prefab";
        public const string ScreenGameplay = ScreenDir + "Screen_Gameplay.prefab";
        public const string ScreenResult = ScreenDir + "Screen_Result.prefab";
        public const string ScreenShop = ScreenDir + "Screen_Shop.prefab";
        public const string ScreenSettings = ScreenDir + "Screen_Settings.prefab";
        public const string ScreenEvent = ScreenDir + "Screen_Event.prefab";
        public const string ScreenRank = ScreenDir + "Screen_Rank.prefab";

        /// <summary>Screens added to the Main scene after Loading and Home (inactive by default).</summary>
        public static readonly string[] ExtraScreens =
            { ScreenSongs, ScreenGameplay, ScreenResult, ScreenShop, ScreenSettings, ScreenEvent, ScreenRank };

        public const string PinkOutlineMaterial = FontRoot + "Fredoka-Bold SDF Outline Pink.mat";

        private static readonly Color RowText = Hex("#2B1366");
        private static readonly Color RowSubText = Hex("#5B3FA0");
        private static readonly Color IconTint = Hex("#3A1F86");
        private static readonly Color Separator = new Color(0.55f, 0.42f, 0.85f, 0.35f);
        private static readonly Color PinkTop = Hex("#FFFFFF");
        private static readonly Color PinkBottom = Hex("#FF6FD0");

        // ================================================================ Shared parts
        public static void BuildMenuParts()
        {
            EnsureOutlineMaterial(PinkOutlineMaterial, Hex("#B0127A"), 0.26f);
            BuildScreenHeader();
            BuildTabButton();
            BuildToggleSwitch();
            BuildSongRow();
            BuildShopPackRow();
            BuildSettingsRow();
            BuildEventCard();
            BuildRankRow();
            BuildResultRow();
            AssetDatabase.SaveAssets();
        }

        private static void EnsureOutlineMaterial(string path, Color outline, float width)
        {
            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) return;
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BoldFont);
            var mat = new Material(font.material) { name = System.IO.Path.GetFileNameWithoutExtension(path) };
            mat.EnableKeyword(ShaderUtilities.Keyword_Outline);
            mat.SetFloat(ShaderUtilities.ID_OutlineWidth, width);
            mat.SetColor(ShaderUtilities.ID_OutlineColor, outline);
            mat.EnableKeyword(ShaderUtilities.Keyword_Underlay);
            mat.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0.2f, 0f, 0.2f, 0.55f));
            mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.8f);
            mat.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.2f);
            AssetDatabase.CreateAsset(mat, path);
        }

        private static void PinkText(TextMeshProUGUI tmp)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(PinkOutlineMaterial);
            if (mat != null) tmp.fontSharedMaterial = mat;
            tmp.enableVertexGradient = true;
            tmp.colorGradient = new VertexGradient(PinkTop, PinkTop, PinkBottom, PinkBottom);
            tmp.color = Color.white;
        }

        /// <summary>Back button on the left + title ribbon in the centre. Header band is 230 tall.</summary>
        private static void BuildScreenHeader()
        {
            var root = Node("ScreenHeader", null);
            Place(root, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1080, 230));

            var back = Instance(BtnIcon, root.transform, "BackButton");
            Place(back, new Vector2(0, 0.5f), new Vector2(30, 20), new Vector2(110, 110), new Vector2(0, 0.5f));
            Img(back.transform.Find("Icon").gameObject, "Common/icon_back.png");

            var title = Instance(TitleRibbon, root.transform, "Title");
            Place(title, new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(620, 170));
            title.transform.Find("Label").GetComponent<TextMeshProUGUI>().fontSize = 80;

            SavePrefab(root, ScreenHeader);
        }

        private static GameObject AddHeader(Transform safe, string title, bool back = true)
        {
            var header = Instance(ScreenHeader, safe, "Header");
            Band(header, top: true, y: 0, height: 230);
            header.transform.Find("Title/Label").GetComponent<TextMeshProUGUI>().text = title;
            if (!back) header.transform.Find("BackButton").gameObject.SetActive(false);
            return header;
        }

        private static void BuildTabButton()
        {
            var root = Node("TabButton", null);
            Place(root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(240, 96));
            var bg = Img(root, "Common/tab_off.png", raycast: true);
            var label = Node("Label", root.transform);
            Stretch(label, 10, 10, 0, 6);
            Text(label, "Tab", 46, Color.white, outline: false);
            var icon = Node("Icon", root.transform);
            Place(icon, new Vector2(0.5f, 0.5f), new Vector2(0, 2), new Vector2(64, 64));
            Img(icon, "Common/icon_search.png");
            icon.SetActive(false);
            root.AddComponent<Button>().targetGraphic = bg;
            SavePrefab(root, TabButton);
        }

        /// <summary>Adds a tab. Selected tabs use the yellow chip and dark text.</summary>
        private static GameObject AddTab(Transform parent, string name, string label, bool on, float width, float height = 96, string icon = null)
        {
            var tab = Instance(TabButton, parent, name);
            Fixed(tab, width, height);
            Img(tab, on ? "Common/tab_on.png" : "Common/tab_off.png", raycast: true);
            var text = tab.transform.Find("Label").GetComponent<TextMeshProUGUI>();
            text.text = label;
            text.color = on ? RowText : Color.white;
            if (icon != null)
            {
                tab.transform.Find("Label").gameObject.SetActive(false);
                var iconGo = tab.transform.Find("Icon").gameObject;
                iconGo.SetActive(true);
                Img(iconGo, icon);
            }
            return tab;
        }

        private static GameObject TabBar(Transform parent, float y, float height, float width, float spacing = 18)
        {
            var bar = Node("Tabs", parent);
            Place(bar, new Vector2(0.5f, 1f), new Vector2(0, y), new Vector2(width, height));
            var h = bar.AddComponent<HorizontalLayoutGroup>();
            h.childAlignment = TextAnchor.MiddleCenter;
            h.spacing = spacing;
            h.childControlWidth = h.childControlHeight = true;
            h.childForceExpandWidth = h.childForceExpandHeight = false;
            return bar;
        }

        private static void BuildToggleSwitch()
        {
            var root = Node("ToggleSwitch", null);
            Place(root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(160, 80));
            var track = Node("Track", root.transform);
            Stretch(track);
            var trackImg = Img(track, "Common/toggle_track_on.png", raycast: true);
            var knob = Node("Knob", root.transform);
            Place(knob, new Vector2(0.5f, 0.5f), new Vector2(40, 0), new Vector2(68, 68));
            Img(knob, "Common/toggle_knob.png");

            var toggle = root.AddComponent<Toggle>();
            toggle.targetGraphic = trackImg;
            toggle.transition = Selectable.Transition.None;
            toggle.isOn = true;

            var sw = root.AddComponent<ToggleSwitch>();
            var so = new SerializedObject(sw);
            so.FindProperty("track").objectReferenceValue = trackImg;
            so.FindProperty("onSprite").objectReferenceValue = LoadSprite("Common/toggle_track_on.png");
            so.FindProperty("offSprite").objectReferenceValue = LoadSprite("Common/toggle_track_off.png");
            so.FindProperty("knob").objectReferenceValue = Rt(knob);
            so.FindProperty("travel").floatValue = 40f;
            so.ApplyModifiedPropertiesWithoutUndo();
            SavePrefab(root, ToggleSwitchPrefab);
        }

        private static void SetToggle(GameObject toggleGo, bool on)
        {
            toggleGo.GetComponent<Toggle>().SetIsOnWithoutNotify(on);
            Img(toggleGo.transform.Find("Track").gameObject, on ? "Common/toggle_track_on.png" : "Common/toggle_track_off.png", raycast: true);
            var knob = Rt(toggleGo.transform.Find("Knob").gameObject);
            knob.anchoredPosition = new Vector2(on ? 40 : -40, 0);
        }

        /// <summary>Scrollable vertical list stretched between top and bottom insets. Returns the Content transform.</summary>
        private static Transform ScrollList(Transform parent, float top, float bottom, float side, float spacing, int padTop = 10, int padBottom = 40)
        {
            var scroll = Node("List", parent);
            Stretch(scroll, side, side, top, bottom);
            var sr = scroll.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.movementType = ScrollRect.MovementType.Elastic;
            sr.scrollSensitivity = 30;

            var viewport = Node("Viewport", scroll.transform);
            Stretch(viewport);
            viewport.AddComponent<RectMask2D>();
            var hit = viewport.AddComponent<Image>();
            hit.color = new Color(1, 1, 1, 0);

            var content = Node("Content", viewport.transform);
            var crt = Rt(content);
            crt.anchorMin = new Vector2(0, 1);
            crt.anchorMax = new Vector2(1, 1);
            crt.pivot = new Vector2(0.5f, 1);
            crt.anchoredPosition = Vector2.zero;
            crt.sizeDelta = Vector2.zero;
            var v = content.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.padding = new RectOffset(0, 0, padTop, padBottom);
            v.childAlignment = TextAnchor.UpperCenter;
            v.childControlWidth = v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.viewport = Rt(viewport);
            sr.content = crt;
            return content.transform;
        }

        private static TextMeshProUGUI SetText(GameObject parent, string child, string text)
        {
            var t = parent.transform.Find(child).GetComponent<TextMeshProUGUI>();
            t.text = text;
            return t;
        }

        // ---------------------------------------------------------------- Song row (1000 x 260)
        private static void BuildSongRow()
        {
            var root = Node("SongRow", null);
            Place(root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1000, 260));
            Fixed(root, 1000, 250).flexibleWidth = 1;
            Img(root, "Common/panel_card.png", raycast: true);

            var cover = Node("Cover", root.transform);
            AtTopLeft(cover, 135, 125, 214, 214);
            Img(cover, "Covers/cover_dancing_in_the_sky.png");

            var title = Node("Title", root.transform);
            AtTopLeft(title, 272, 78, 560, 70, pivotX: 0f);
            Text(title, "Song Title", 54, RowText, align: TextAlignmentOptions.Left);

            var stars = Node("Stars", root.transform);
            AtTopLeft(stars, 272, 170, 320, 60, pivotX: 0f);
            var sh = stars.AddComponent<HorizontalLayoutGroup>();
            sh.spacing = 6;
            sh.childAlignment = TextAnchor.MiddleLeft;
            sh.childControlWidth = sh.childControlHeight = true;
            sh.childForceExpandWidth = sh.childForceExpandHeight = false;
            for (int i = 1; i <= 4; i++)
            {
                var s = Node("Star" + i, stars.transform);
                Img(s, "Common/icon_star_filled.png");
                Fixed(s, 54, 54);
            }

            var diff = Node("Difficulty", root.transform);
            AtTopLeft(diff, 680, 172, 64, 64);
            Img(diff, "Common/icon_signal.png", Hex("#7A4FE0"));

            var fav = Node("FavoriteButton", root.transform);
            AtTopLeft(fav, 772, 172, 72, 72);
            var favImg = Img(fav, "Common/icon_heart_outline.png", IconTint, raycast: true);
            fav.AddComponent<Button>().targetGraphic = favImg;

            var play = Node("PlayButton", root.transform);
            AtTopLeft(play, 905, 130, 150, 150);
            var playImg = Img(play, "Common/btn_circle_yellow.png", raycast: true);
            play.AddComponent<Button>().targetGraphic = playImg;
            var playIcon = Node("Icon", play.transform);
            Place(playIcon, new Vector2(0.5f, 0.5f), new Vector2(6, 4), new Vector2(66, 66));
            Img(playIcon, "Common/icon_play.png", RowText);

            SavePrefab(root, SongRow);
        }

        private static void AddSongRow(Transform list, string name, string title, string cover, int stars)
        {
            var row = Instance(SongRow, list, name);
            SetText(row, "Title", title);
            Img(row.transform.Find("Cover").gameObject, cover);
            for (int i = 1; i <= 4; i++)
                Img(row.transform.Find("Stars/Star" + i).gameObject, i <= stars ? "Common/icon_star_filled.png" : "Common/icon_star_empty.png");
        }

        // ---------------------------------------------------------------- Shop pack row (980 x 200)
        private static void BuildShopPackRow()
        {
            var root = Node("ShopPackRow", null);
            Place(root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(980, 200));
            Fixed(root, 980, 200).flexibleWidth = 1;
            Img(root, "Common/panel_card.png");

            var gift = Node("PackIcon", root.transform);
            AtTopLeft(gift, 130, 100, 170, 170);
            Img(gift, "Common/icon_reward.png");

            var coinIcon = Node("CoinIcon", root.transform);
            AtTopLeft(coinIcon, 300, 66, 70, 70);
            Img(coinIcon, "Common/icon_coins_stack.png");
            var coin = Node("CoinAmount", root.transform);
            AtTopLeft(coin, 346, 66, 300, 64, pivotX: 0f);
            Text(coin, "x5,000", 52, RowText, align: TextAlignmentOptions.Left);

            var gemIcon = Node("GemIcon", root.transform);
            AtTopLeft(gemIcon, 300, 138, 62, 62);
            Img(gemIcon, "Common/icon_gem.png");
            var gem = Node("GemAmount", root.transform);
            AtTopLeft(gem, 346, 138, 300, 64, pivotX: 0f);
            Text(gem, "x100", 52, RowText, align: TextAlignmentOptions.Left);

            var price = Instance(BtnPillYellow, root.transform, "PriceButton");
            AtTopLeft(price, 805, 100, 300, 124);
            price.transform.Find("Content/Icon").gameObject.SetActive(false);
            var label = SetText(price, "Content/Label", "$0.99");
            label.fontSize = 62;

            SavePrefab(root, ShopPackRow);
        }

        // ---------------------------------------------------------------- Settings row (980 x 108)
        private static void BuildSettingsRow()
        {
            var root = Node("SettingsRow", null);
            Place(root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(980, 108));
            Fixed(root, 980, 108).flexibleWidth = 1;
            var hit = root.AddComponent<Image>();
            hit.color = new Color(1, 1, 1, 0);

            var icon = Node("Icon", root.transform);
            Place(icon, new Vector2(0, 0.5f), new Vector2(50, 0), new Vector2(64, 64), new Vector2(0, 0.5f));
            Img(icon, "Common/icon_music_note.png", IconTint);

            var label = Node("Label", root.transform);
            Stretch(label, 150, 300, 0, 4);
            Text(label, "Setting", 52, RowText, align: TextAlignmentOptions.Left);

            var value = Node("Value", root.transform);
            Place(value, new Vector2(1, 0.5f), new Vector2(-110, 2), new Vector2(260, 70), new Vector2(1, 0.5f));
            Text(value, "English", 48, RowText, align: TextAlignmentOptions.Right);

            var chevron = Node("Chevron", root.transform);
            Place(chevron, new Vector2(1, 0.5f), new Vector2(-40, 0), new Vector2(56, 56), new Vector2(1, 0.5f));
            Img(chevron, "Common/icon_next.png", IconTint);

            var toggle = Instance(ToggleSwitchPrefab, root.transform, "Toggle");
            Place(toggle, new Vector2(1, 0.5f), new Vector2(-40, 0), new Vector2(160, 80), new Vector2(1, 0.5f));

            var line = Node("Separator", root.transform);
            Band(line, top: false, y: 0, height: 3, l: 30, r: 30);
            var li = line.AddComponent<Image>();
            li.color = Separator;
            li.raycastTarget = false;

            SavePrefab(root, SettingsRow);
        }

        private enum RowKind { Toggle, Value, Link }

        private static void AddSettingsRow(Transform parent, string name, string icon, string label, RowKind kind,
            bool on = true, string value = "", bool separator = true)
        {
            var row = Instance(SettingsRow, parent, name);
            Img(row.transform.Find("Icon").gameObject, icon, IconTint);
            SetText(row, "Label", label);
            row.transform.Find("Toggle").gameObject.SetActive(kind == RowKind.Toggle);
            row.transform.Find("Value").gameObject.SetActive(kind == RowKind.Value);
            row.transform.Find("Chevron").gameObject.SetActive(kind != RowKind.Toggle);
            row.transform.Find("Separator").gameObject.SetActive(separator);
            if (kind == RowKind.Toggle) SetToggle(row.transform.Find("Toggle").gameObject, on);
            if (kind == RowKind.Value) SetText(row, "Value", value);
            if (kind != RowKind.Toggle) row.AddComponent<Button>().targetGraphic = row.GetComponent<Image>();
        }

        private static Transform SettingsGroup(Transform parent, string name, float top, int rows)
        {
            var group = Node(name, parent);
            float h = rows * 108 + 24;
            Band(group, top: true, y: -top, height: h, l: 50, r: 50);
            Img(group, "Common/panel_card.png");
            var v = group.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(0, 0, 12, 12);
            v.childControlWidth = v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            return group.transform;
        }

        // ---------------------------------------------------------------- Event card (970 x 220)
        private static void BuildEventCard()
        {
            var root = Node("EventCard", null);
            Place(root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(970, 220));
            Fixed(root, 970, 220).flexibleWidth = 1;
            var bg = Img(root, "Common/panel_card.png", raycast: true);
            root.AddComponent<Button>().targetGraphic = bg;

            var icon = Node("Icon", root.transform);
            AtTopLeft(icon, 140, 110, 175, 175);
            Img(icon, "Common/icon_reward.png");

            var title = Node("Title", root.transform);
            AtTopLeft(title, 280, 78, 560, 72, pivotX: 0f);
            Text(title, "Event", 58, RowText, align: TextAlignmentOptions.Left);

            var sub = Node("Subtitle", root.transform);
            AtTopLeft(sub, 280, 160, 590, 100, pivotX: 0f); // two lines of 36 pt
            var st = Text(sub, "Description", 36, RowSubText, bold: false, align: TextAlignmentOptions.TopLeft);
            st.enableWordWrapping = true;
            st.overflowMode = TextOverflowModes.Ellipsis; // at most two lines fit

            var chevron = Node("Chevron", root.transform);
            Place(chevron, new Vector2(1, 0.5f), new Vector2(-50, 0), new Vector2(64, 64), new Vector2(1, 0.5f));
            Img(chevron, "Common/icon_next.png", IconTint);

            SavePrefab(root, EventCard);
        }

        // ---------------------------------------------------------------- Rank row (960 x 110)
        private static void BuildRankRow()
        {
            var root = Node("RankRow", null);
            Place(root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(960, 110));
            Fixed(root, 960, 110).flexibleWidth = 1;

            var highlight = Node("Highlight", root.transform);
            Stretch(highlight, 0, 0, 4, 4);
            Img(highlight, "Common/list_row_highlight.png");
            highlight.SetActive(false);

            var badge = Node("Badge", root.transform);
            Place(badge, new Vector2(0, 0.5f), new Vector2(40, 0), new Vector2(100, 100), new Vector2(0, 0.5f));
            Img(badge, "Common/rank_crown_gold.png");
            var number = Node("Number", badge.transform);
            Stretch(number, 0, 0, 14, 0);
            Text(number, "1", 40, RowText);

            var name = Node("Name", root.transform);
            Stretch(name, 200, 360, 0, 4);
            Text(name, "Player", 50, RowText, align: TextAlignmentOptions.Left);

            var score = Node("Score", root.transform);
            Place(score, new Vector2(1, 0.5f), new Vector2(-40, 2), new Vector2(340, 70), new Vector2(1, 0.5f));
            Text(score, "0", 50, RowText, align: TextAlignmentOptions.Right);

            var line = Node("Separator", root.transform);
            Band(line, top: false, y: 0, height: 3, l: 30, r: 30);
            var li = line.AddComponent<Image>();
            li.color = Separator;
            li.raycastTarget = false;

            SavePrefab(root, RankRow);
        }

        private static void AddRankRow(Transform parent, int rank, string player, string score, bool you = false)
        {
            var row = Instance(RankRow, parent, you ? "Row_You" : "Row_" + rank);
            SetText(row, "Name", player);
            SetText(row, "Score", score);
            SetText(row, "Badge/Number", rank.ToString());
            var badge = row.transform.Find("Badge").gameObject;
            if (you)
            {
                row.transform.Find("Highlight").gameObject.SetActive(true);
                row.transform.Find("Separator").gameObject.SetActive(false);
                Img(badge, "Common/rank_circle_blue.png");
                Place(badge, new Vector2(0, 0.5f), new Vector2(46, 0), new Vector2(88, 88), new Vector2(0, 0.5f));
                Stretch(row.transform.Find("Badge/Number").gameObject, 0, 0, 0, 4);
            }
            else if (rank <= 3)
            {
                Img(badge, rank == 1 ? "Common/rank_crown_gold.png" : rank == 2 ? "Common/rank_crown_silver.png" : "Common/rank_crown_bronze.png");
            }
            else
            {
                badge.GetComponent<Image>().enabled = false; // plain number, no medal
                Stretch(row.transform.Find("Badge/Number").gameObject, 0, 0, 0, 4);
                row.transform.Find("Badge/Number").GetComponent<TextMeshProUGUI>().fontSize = 48;
            }
        }

        // ---------------------------------------------------------------- Result row (name ... value)
        private static void BuildResultRow()
        {
            var root = Node("ResultRow", null);
            Place(root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760, 92));
            Fixed(root, 760, 92).flexibleWidth = 1;
            var name = Node("Name", root.transform);
            Stretch(name, 0, 300, 0, 0);
            Text(name, "Perfect", 58, Color.white, align: TextAlignmentOptions.Left);
            var value = Node("Value", root.transform);
            Stretch(value, 300, 0, 0, 0);
            Text(value, "0", 58, Color.white, align: TextAlignmentOptions.Right);
            SavePrefab(root, ResultRow);
        }

        // ================================================================ Screens
        private static void BuildSongsScreen()
        {
            var (root, safe) = ScreenRoot("Screen_Songs", "Common/bg_menu.png");
            AddHeader(safe, "Songs");

            var tabs = TabBar(safe, -306, 116, 1000);
            AddTab(tabs.transform, "Tab_All", "All", true, 236, 116);
            AddTab(tabs.transform, "Tab_Hot", "Hot", false, 236, 116);
            AddTab(tabs.transform, "Tab_Favorite", "Favorite", false, 300, 116);
            AddTab(tabs.transform, "Tab_Search", "", false, 136, 116, icon: "Common/icon_search.png");

            var list = ScrollList(safe, top: 450, bottom: 20, side: 40, spacing: 36);
            AddSongRow(list, "Song_DancingInTheSky", "Dancing in the Sky", "Covers/cover_dancing_in_the_sky.png", 2);
            AddSongRow(list, "Song_NightDream", "Night Dream", "Covers/cover_night_dream.png", 3);
            AddSongRow(list, "Song_SummerBeats", "Summer Beats", "Covers/cover_summer_beats.png", 3);
            AddSongRow(list, "Song_PixelWorld", "Pixel World", "Covers/cover_pixel_world.png", 3);
            AddSongRow(list, "Song_SunsetHarmony", "Sunset Harmony", "Covers/cover_sunset_harmony.png", 4);

            SavePrefab(root, ScreenSongs);
        }

        private static void BuildGameplayScreen()
        {
            var (root, safe) = ScreenRoot("Screen_Gameplay", "Gameplay/bg_gameplay.png");

            // Playfield sits under the HUD and bleeds to the screen edges (not inside the safe area).
            var field = Node("Playfield", root.transform);
            Stretch(field);
            field.transform.SetSiblingIndex(1);
            AddLane(field.transform, "LaneBlue", "Gameplay/lane_blue.png", "Gameplay/hit_target_blue.png", -265);
            AddLane(field.transform, "LanePink", "Gameplay/lane_pink.png", "Gameplay/hit_target_pink.png", 247);

            // Sample notes so the screen can be judged visually; gameplay code will spawn real ones.
            var notes = Node("SampleNotes", field.transform);
            Stretch(notes);
            AddDecorTop(notes.transform, "Note_Blue", "Gameplay/note_tile_blue.png", -265, -805, 250);
            AddDecorTop(notes.transform, "Note_Pink_1", "Gameplay/note_tile_pink.png", 247, -760, 250);
            AddDecorTop(notes.transform, "Note_Pink_2", "Gameplay/note_tile_pink.png", 247, -1300, 270);

            // --- HUD
            var hud = Node("TopHUD", safe);
            Band(hud, top: true, y: -30, height: 120, l: 40, r: 40);
            var pause = Instance(BtnIcon, hud.transform, "PauseButton");
            Place(pause, new Vector2(0, 0.5f), Vector2.zero, new Vector2(100, 100), new Vector2(0, 0.5f));
            Img(pause.transform.Find("Icon").gameObject, "Common/icon_pause.png");

            var bar = Instance(ProgressBar, hud.transform, "SongProgress");
            Place(bar, new Vector2(0, 0.5f), new Vector2(140, 0), new Vector2(560, 46), new Vector2(0, 0.5f));
            Img(bar.transform.Find("FillArea/Fill").gameObject, "Common/progress_fill_yellow.png");
            bar.GetComponent<Slider>().value = 0.72f;
            var markers = Node("StarMarkers", bar.transform);
            Stretch(markers);
            foreach (var (name, x) in new[] { ("Star1", 0.33f), ("Star2", 0.66f), ("Star3", 1f) })
            {
                var m = Node(name, markers.transform);
                var rt = Rt(m);
                rt.anchorMin = rt.anchorMax = new Vector2(x, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(62, 62);
                Img(m, x < 0.7f ? "Common/icon_star_filled.png" : "Common/icon_star_empty.png");
            }

            var score = Node("Score", hud.transform);
            Place(score, new Vector2(1, 0.5f), new Vector2(0, 2), new Vector2(300, 90), new Vector2(1, 0.5f));
            Text(score, "126,500", 60, Color.white, outline: true, align: TextAlignmentOptions.Right);

            // --- Judgement text ("Perfect" + combo)
            var judge = Node("Judgement", safe);
            Place(judge, new Vector2(0.5f, 1f), new Vector2(20, -380), new Vector2(560, 260));
            judge.transform.localRotation = Quaternion.Euler(0, 0, 6);
            var word = Node("Word", judge.transform);
            Band(word, top: true, y: 0, height: 140);
            PinkText(Text(word, "Perfect", 128, Color.white));
            var combo = Node("Combo", judge.transform);
            Band(combo, top: false, y: 0, height: 120);
            PinkText(Text(combo, "x32", 112, Color.white));

            AddDecor(safe, "Note_L", "Common/icon_music_pink.png", new Vector2(-412, 560), 110, -8);
            AddDecor(safe, "Note_R", "Loading/note_float_white.png", new Vector2(430, 560), 110, 8);
            AddDecor(safe, "Sparkle_L", "Common/sparkle.png", new Vector2(-460, -150), 56, 0);
            AddDecor(safe, "Sparkle_R", "Common/sparkle.png", new Vector2(470, -40), 48, 0);

            SavePrefab(root, ScreenGameplay);
        }

        private static void AddLane(Transform parent, string name, string lane, string target, float x)
        {
            var laneGo = Node(name, parent);
            var rt = Rt(laneGo);
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(x, 250);
            rt.sizeDelta = new Vector2(330, -250);
            Img(laneGo, lane, preserveAspect: false);

            var targetGo = Node("HitTarget", laneGo.transform);
            var trt = Rt(targetGo);
            trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 0f);
            trt.pivot = new Vector2(0.5f, 0.5f);
            trt.anchoredPosition = new Vector2(0, 78);
            trt.sizeDelta = new Vector2(420, 230);
            Img(targetGo, target);
        }

        private static void AddDecorTop(Transform parent, string name, string sprite, float x, float yFromTop, float size)
        {
            var go = Node(name, parent);
            Place(go, new Vector2(0.5f, 1f), new Vector2(x, yFromTop), new Vector2(size, size), new Vector2(0.5f, 0.5f));
            Img(go, sprite);
        }

        private static void BuildResultScreen()
        {
            var (root, safe) = ScreenRoot("Screen_Result", "Common/bg_menu.png");

            AddDecorTop(safe, "StarsBurst", "Result/stars_burst.png", 0, -330, 0);
            Rt(safe.Find("StarsBurst").gameObject).sizeDelta = new Vector2(900, 560);

            var ribbon = Node("TitleRibbon", safe);
            Place(ribbon, new Vector2(0.5f, 1f), new Vector2(0, -560), new Vector2(1000, 240), new Vector2(0.5f, 0.5f));
            Img(ribbon, "Result/ribbon_wide.png");
            var title = Node("Label", ribbon.transform);
            Stretch(title, 130, 130, 40, 70);
            var lc = Text(title, "Level Complete", 96, Color.white);
            lc.enableAutoSizing = true;
            lc.fontSizeMin = 60;
            lc.fontSizeMax = 96;
            PinkText(lc);

            var score = Node("Score", safe);
            Place(score, new Vector2(0.5f, 1f), new Vector2(0, -760), new Vector2(900, 170), new Vector2(0.5f, 0.5f));
            Text(score, "126,500", 150, Color.white, outline: true);

            var record = Node("NewRecord", safe);
            Place(record, new Vector2(0.5f, 1f), new Vector2(0, -925), new Vector2(640, 154), new Vector2(0.5f, 0.5f));
            Img(record, "Result/badge_record.png");
            var recordLabel = Node("Label", record.transform);
            Stretch(recordLabel, 110, 110, 30, 46);
            var rl = Text(recordLabel, "New Record!", 46, RowText);
            rl.enableAutoSizing = true;
            rl.fontSizeMin = 30;
            rl.fontSizeMax = 46;

            var panel = Node("ResultsPanel", safe);
            Place(panel, new Vector2(0.5f, 1f), new Vector2(0, -1015), new Vector2(880, 440), new Vector2(0.5f, 1f));
            Img(panel, "Common/panel_dark.png");
            var v = panel.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(80, 80, 36, 36);
            v.spacing = 6;
            v.childControlWidth = v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            foreach (var (name, value) in new[] { ("Perfect", "320"), ("Great", "18"), ("Good", "5"), ("Miss", "0") })
            {
                var row = Instance(ResultRow, panel.transform, "Row_" + name);
                SetText(row, "Name", name);
                SetText(row, "Value", value);
            }

            var buttons = Node("Buttons", safe);
            Place(buttons, new Vector2(0.5f, 0f), new Vector2(0, 200), new Vector2(940, 200), new Vector2(0.5f, 0f));
            var h = buttons.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 36;
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childControlWidth = h.childControlHeight = true;
            h.childForceExpandWidth = h.childForceExpandHeight = false;
            AddSquareButton(buttons.transform, BtnSquarePurple, "HomeButton", "Common/icon_home.png", Color.white, 260);
            AddSquareButton(buttons.transform, BtnSquarePurple, "RetryButton", "Common/icon_retry.png", Color.white, 260);
            AddSquareButton(buttons.transform, BtnSquareYellow, "NextButton", "Common/icon_play.png", RowText, 340);

            SavePrefab(root, ScreenResult);
        }

        private static void AddSquareButton(Transform parent, string prefab, string name, string icon, Color tint, float width)
        {
            var b = Instance(prefab, parent, name);
            Fixed(b, width, 190);
            Img(b.transform.Find("Icon").gameObject, icon, tint);
            Place(b.transform.Find("Icon").gameObject, new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(110, 110));
        }

        private static void BuildShopScreen()
        {
            var (root, safe) = ScreenRoot("Screen_Shop", "Common/bg_menu.png");

            var top = Node("TopBar", safe);
            Band(top, top: true, y: -24, height: 120, l: 30, r: 30);
            var back = Instance(BtnIcon, top.transform, "BackButton");
            Place(back, new Vector2(0, 0.5f), Vector2.zero, new Vector2(110, 110), new Vector2(0, 0.5f));
            Img(back.transform.Find("Icon").gameObject, "Common/icon_back.png");
            var coins = Instance(CurrencyCounter, top.transform, "CoinCounter");
            Place(coins, new Vector2(0.5f, 0.5f), new Vector2(-165, 0), new Vector2(320, 90));
            SetupCounter(coins, "Common/icon_coin.png", "5,000");
            var gems = Instance(CurrencyCounter, top.transform, "GemCounter");
            Place(gems, new Vector2(0.5f, 0.5f), new Vector2(175, 0), new Vector2(290, 90));
            SetupCounter(gems, "Common/icon_gem.png", "320");

            var tabs = TabBar(safe, -200, 100, 900, 8);
            AddTab(tabs.transform, "Tab_Pack", "Pack", true, 218, 100);
            AddTab(tabs.transform, "Tab_Coin", "Coin", false, 218, 100);
            AddTab(tabs.transform, "Tab_Gem", "Gem", false, 218, 100);
            AddTab(tabs.transform, "Tab_Item", "Item", false, 218, 100);

            var list = ScrollList(safe, top: 330, bottom: 20, side: 50, spacing: 32);
            foreach (var (coin, gem, price) in new[] { ("x5,000", "x100", "$0.99"), ("x12,000", "x260", "$2.99"), ("x25,000", "x600", "$4.99"), ("x60,000", "x1,500", "$9.99") })
            {
                var row = Instance(ShopPackRow, list, "Pack_" + price.Replace("$", "").Replace(".", "_"));
                SetText(row, "CoinAmount", coin);
                SetText(row, "GemAmount", gem);
                SetText(row, "PriceButton/Content/Label", price);
            }

            SavePrefab(root, ScreenShop);
        }

        private static void BuildSettingsScreen()
        {
            var (root, safe) = ScreenRoot("Screen_Settings", "Common/bg_menu.png");
            AddHeader(safe, "Settings");

            var g1 = SettingsGroup(safe, "AudioGroup", 260, 4);
            AddSettingsRow(g1, "Row_Music", "Common/icon_music_note.png", "Music", RowKind.Toggle, on: true);
            AddSettingsRow(g1, "Row_SFX", "Common/icon_sound.png", "SFX", RowKind.Toggle, on: true);
            AddSettingsRow(g1, "Row_Vibration", "Common/icon_vibration.png", "Vibration", RowKind.Toggle, on: false);
            AddSettingsRow(g1, "Row_Language", "Common/icon_language.png", "Language", RowKind.Value, value: "English", separator: false);

            var g2 = SettingsGroup(safe, "InfoGroup", 260 + 4 * 108 + 24 + 40, 3);
            AddSettingsRow(g2, "Row_Support", "Common/icon_support.png", "Support", RowKind.Link);
            AddSettingsRow(g2, "Row_Privacy", "Common/icon_privacy.png", "Privacy Policy", RowKind.Link);
            AddSettingsRow(g2, "Row_Restore", "Common/icon_restore.png", "Restore Purchase", RowKind.Link, separator: false);

            SavePrefab(root, ScreenSettings);
        }

        private static void BuildEventScreen()
        {
            var (root, safe) = ScreenRoot("Screen_Event", "Common/bg_menu.png");
            AddHeader(safe, "Event");

            var list = ScrollList(safe, top: 250, bottom: 20, side: 55, spacing: 34);
            foreach (var (name, title, sub, icon) in new[]
            {
                ("Event_Daily", "Daily Reward", "Claim rewards every day!", "Common/icon_reward.png"),
                ("Event_Music", "Music Event", "Complete quests to get special rewards!", "Common/icon_vinyl.png"),
                ("Event_Limited", "Limited Event", "Join now!", "Common/icon_star_filled.png"),
            })
            {
                var card = Instance(EventCard, list, name);
                SetText(card, "Title", title);
                SetText(card, "Subtitle", sub);
                Img(card.transform.Find("Icon").gameObject, icon);
            }

            SavePrefab(root, ScreenEvent);
        }

        private static void BuildRankScreen()
        {
            var (root, safe) = ScreenRoot("Screen_Rank", "Common/bg_menu.png");
            AddHeader(safe, "Rank");

            var tabs = TabBar(safe, -300, 100, 700, 24);
            AddTab(tabs.transform, "Tab_Global", "Global", true, 300, 100);
            AddTab(tabs.transform, "Tab_Friends", "Friends", false, 300, 100);

            var panel = Node("Leaderboard", safe);
            Stretch(panel, 50, 50, 380, 40);
            Img(panel, "Common/panel_card.png");
            var list = ScrollList(panel.transform, top: 20, bottom: 20, side: 10, spacing: 0, padTop: 0, padBottom: 0);
            AddRankRow(list, 1, "Player001", "1,256,800");
            AddRankRow(list, 2, "Melody", "1,198,400");
            AddRankRow(list, 3, "RhythmX", "1,102,600");
            AddRankRow(list, 4, "NoteStar", "986,320");
            AddRankRow(list, 5, "You", "956,400", you: true);
            AddRankRow(list, 6, "BeatQueen", "901,250");
            AddRankRow(list, 7, "TileMaster", "876,900");

            SavePrefab(root, ScreenRank);
        }
    }
}
