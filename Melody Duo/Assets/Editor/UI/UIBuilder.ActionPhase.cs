using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static MelodyDuo.EditorTools.UIBuilderKit;

namespace MelodyDuo.EditorTools
{
    /// <summary>
    /// Action Phase (pre-play) screen: song card, booster select, side buttons, two thumb pads + hint banner, podium.
    /// Layout measured from ArtSource/UI/_Design/action_phase.png (941x1672 -> 1080x1920, x1.148).
    /// The top bar (pause + coins) is UI Common's TopBarAction.
    /// </summary>
    public static partial class UIBuilder
    {
        public const string ScreenActionPhase = ScreenDir + "Screen_ActionPhase.prefab";
        private const float DesignScale = 1080f / 941f;
        private const string AP = "ActionPhase/";

        /// <summary>Design pixel (top-left origin) -> anchoredPosition for a child anchored at the top centre.</summary>
        private static Vector2 FromTop(float x, float y) => new Vector2((x - 470.5f) * DesignScale, -y * DesignScale);

        /// <summary>Design pixel -> anchoredPosition for a child anchored at the bottom centre.</summary>
        private static Vector2 FromBottom(float x, float y) => new Vector2((x - 470.5f) * DesignScale, (1672f - y) * DesignScale);

        private static GameObject TopItem(Transform parent, string name, string sprite, float x, float y, Vector2 size)
        {
            var go = Node(name, parent);
            Place(go, new Vector2(0.5f, 1f), FromTop(x, y), size, new Vector2(0.5f, 0.5f));
            if (sprite != null) Img(go, sprite);
            return go;
        }

        private static GameObject BottomItem(Transform parent, string name, string sprite, float x, float y, Vector2 size)
        {
            var go = Node(name, parent);
            Place(go, new Vector2(0.5f, 0f), FromBottom(x, y), size, new Vector2(0.5f, 0.5f));
            if (sprite != null) Img(go, sprite);
            return go;
        }

        private static void BuildActionPhaseScreen()
        {
            var (root, safe) = ScreenRoot("Screen_ActionPhase", AP + "bg_action_phase.png");

            // --- Decor bleeding to the screen edges (between background and safe area)
            var decor = Node("Decor", root.transform);
            Stretch(decor);
            decor.transform.SetSiblingIndex(1);
            var stage = Node("Stage", decor.transform);
            // x1.2 to match the podium height in the design; the neon line may overflow the sides.
            Place(stage, new Vector2(0.5f, 0f), Vector2.zero, new Vector2(1296, 396), new Vector2(0.5f, 0f));
            Img(stage, AP + "stage_steps.png");
            var sakuraTl = Node("SakuraTopLeft", decor.transform);
            Place(sakuraTl, new Vector2(0, 1), new Vector2(0, -130 * DesignScale), new Vector2(180, 300), new Vector2(0, 1));
            Img(sakuraTl, AP + "sakura_top_left.png");
            var sakuraBr = Node("SakuraBottomRight", decor.transform);
            Place(sakuraBr, new Vector2(1, 0), Vector2.zero, new Vector2(180, 300), new Vector2(1, 0));
            Img(sakuraBr, AP + "sakura_bottom_right.png");

            // --- Song card
            var card = TopItem(safe, "SongCard", AP + "panel_song_card.png", 470, 311, new Vector2(840, 330));
            BuildSongCardContent(card.transform);

            TopItem(safe, "Note_L", "Loading/note_float_white.png", 88, 490, new Vector2(84, 84));
            TopItem(safe, "Note_R", "Loading/note_float_white.png", 875, 490, new Vector2(84, 84));

            // --- Booster select
            var booster = TopItem(safe, "BoosterPanel", AP + "booster_panel.png", 470, 645, new Vector2(440, 210));
            AddBooster(booster.transform, "Booster_Magnet", AP + "booster_magnet.png", AP + "badge_video.png", -88, -4, null);
            AddBooster(booster.transform, "Booster_Heart", AP + "booster_heart.png", AP + "badge_lock.png", 90, -2, "x2");
            var plate = TopItem(safe, "BoosterLabel", AP + "booster_label_plate.png", 470, 550, new Vector2(300, 52));
            var plateLabel = Node("Label", plate.transform);
            Stretch(plateLabel, 40, 40, 0, 4);
            Text(plateLabel, "Select Booster", 28, Color.white);

            // --- Side buttons
            AddSideButton(safe, "TuneButton", AP + "icon_sliders.png", 100, 632);
            AddSideButton(safe, "ThemeButton", AP + "icon_palette.png", 840, 630);

            TopItem(safe, "Sparkle_1", "Common/sparkle.png", 102, 757, new Vector2(30, 30));
            TopItem(safe, "Sparkle_2", "Common/sparkle.png", 136, 790, new Vector2(22, 22));
            TopItem(safe, "Sparkle_3", "Common/sparkle.png", 800, 778, new Vector2(26, 26));

            // --- Thumb pads + hint (anchored to the bottom so they stay above the podium)
            var pads = Node("Pads", safe);
            Stretch(pads);
            var padL = BottomItem(pads.transform, "PadBlue", AP + "pad_blue.png", 355, 1188, new Vector2(190, 133));
            padL.GetComponent<Image>().raycastTarget = true;
            var padR = BottomItem(pads.transform, "PadPink", AP + "pad_pink.png", 585, 1188, new Vector2(190, 133));
            padR.GetComponent<Image>().raycastTarget = true;
            BottomItem(pads.transform, "Hand_L", AP + "hand_pointer.png", 335, 1262, new Vector2(96, 96));
            var handR = BottomItem(pads.transform, "Hand_R", AP + "hand_pointer.png", 605, 1262, new Vector2(96, 96));
            handR.transform.localScale = new Vector3(-1, 1, 1); // mirrored right thumb

            var hint = BottomItem(safe, "HintBanner", AP + "hint_banner.png", 470, 1338, new Vector2(620, 110));
            var line1 = Node("Title", hint.transform);
            Band(line1, top: true, y: -10, height: 52, l: 90, r: 90);
            Text(line1, "Hold & Drag to Play", 42, Color.white);
            var line2 = Node("Subtitle", hint.transform);
            Band(line2, top: false, y: 12, height: 44, l: 90, r: 90);
            var sub = Text(line2, "Use both Thumbs", 36, Hex("#C9B6FF"), bold: false);
            sub.fontStyle = FontStyles.Italic;

            SavePrefab(root, ScreenActionPhase);
        }

        /// <summary>Card content, positions in design px relative to the card centre (470, 311).</summary>
        private static void BuildSongCardContent(Transform card)
        {
            Vector2 C(float x, float y) => new Vector2((x - 470) * DesignScale, (311 - y) * DesignScale);

            var cover = Node("Cover", card);
            Place(cover, new Vector2(0.5f, 0.5f), C(227, 307), new Vector2(222, 230));
            var art = Node("Art", cover.transform);
            Stretch(art, 6, 6, 6, 6);
            Img(art, "Covers/cover_sunset_harmony.png", preserveAspect: false);
            var coverFrame = Node("Frame", cover.transform);
            Stretch(coverFrame);
            Img(coverFrame, "Home/cover_frame.png", preserveAspect: false);
            var play = Node("PlayButton", cover.transform);
            Place(play, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(112, 112));
            var playImg = Img(play, "Home/play_overlay.png", raycast: true);
            play.AddComponent<Button>().targetGraphic = playImg;

            AddCardDivider(card, "Divider_L", C(343, 307), 200);

            var title = Node("Title", card);
            Place(title, new Vector2(0.5f, 0.5f), C(363, 240), new Vector2(470, 62), new Vector2(0, 0.5f));
            Text(title, "Sunset Harmony", 50, Color.white, align: TextAlignmentOptions.Left);
            var artist = Node("Artist", card);
            Place(artist, new Vector2(0.5f, 0.5f), C(365, 288), new Vector2(280, 46), new Vector2(0, 0.5f));
            Text(artist, "Luna Fields", 38, MutedLilac, bold: false, align: TextAlignmentOptions.Left);

            var chip = Node("DifficultyChip", card);
            Place(chip, new Vector2(0.5f, 0.5f), C(367, 359), new Vector2(188, 64), new Vector2(0, 0.5f));
            Img(chip, "Home/chip_difficulty.png").pixelsPerUnitMultiplier = 1.28f;
            var chipLabel = Node("Label", chip.transform);
            Stretch(chipLabel);
            Text(chipLabel, "Normal", 36, DarkText);

            AddCardDivider(card, "Divider_R", C(590, 337), 145);

            var best = Node("BestScore", card);
            Place(best, new Vector2(0.5f, 0.5f), C(715, 333), new Vector2(240, 150));
            var bestLabel = Node("Label", best.transform);
            Band(bestLabel, top: true, y: 0, height: 42);
            Text(bestLabel, "Best Score", 34, MutedLilac, bold: false);
            var bestValue = Node("Value", best.transform);
            Band(bestValue, top: true, y: -38, height: 60);
            Text(bestValue, "982,340", 52, Color.white, outline: true);
            var stars = Node("Stars", best.transform);
            Band(stars, top: false, y: 0, height: 52);
            var sh = stars.AddComponent<HorizontalLayoutGroup>();
            sh.childAlignment = TextAnchor.MiddleCenter;
            sh.spacing = 8;
            sh.childControlWidth = sh.childControlHeight = true;
            sh.childForceExpandWidth = sh.childForceExpandHeight = false;
            for (int i = 1; i <= 3; i++)
            {
                var s = Node("Star" + i, stars.transform);
                Img(s, "Common/icon_star_filled.png");
                Fixed(s, 48, 48);
            }
        }

        private static void AddCardDivider(Transform parent, string name, Vector2 pos, float height)
        {
            var d = Node(name, parent);
            Place(d, new Vector2(0.5f, 0.5f), pos, new Vector2(4, height));
            var img = d.AddComponent<Image>();
            img.color = new Color(0.85f, 0.78f, 1f, 0.7f);
            img.raycastTarget = false;
        }

        private static void AddBooster(Transform panel, string name, string tile, string badge, float x, float y, string label)
        {
            var b = Node(name, panel);
            Place(b, new Vector2(0.5f, 0.5f), new Vector2(x, y), new Vector2(136, 136));
            var img = Img(b, tile, raycast: true);
            b.AddComponent<Button>().targetGraphic = img;
            if (label != null)
            {
                var l = Node("Label", b.transform);
                Stretch(l, 20, 20, 30, 34);
                Text(l, label, 40, Color.white, outline: true);
            }
            var badgeGo = Node("Badge", b.transform);
            Place(badgeGo, new Vector2(0.5f, 0.5f), new Vector2(45, -44), new Vector2(44, 44));
            Img(badgeGo, badge);
        }

        private static void AddSideButton(Transform parent, string name, string icon, float x, float y)
        {
            var b = TopItem(parent, name, AP + "btn_square_lilac.png", x, y, new Vector2(124, 124));
            var img = b.GetComponent<Image>();
            img.raycastTarget = true;
            b.AddComponent<Button>().targetGraphic = img;
            var iconGo = Node("Icon", b.transform);
            Place(iconGo, new Vector2(0.5f, 0.5f), new Vector2(0, 4), new Vector2(74, 74));
            Img(iconGo, icon, Hex("#6A3FD0"));
        }
    }
}
