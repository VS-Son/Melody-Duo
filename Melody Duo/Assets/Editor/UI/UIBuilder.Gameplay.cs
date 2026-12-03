using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static MelodyDuo.EditorTools.UIBuilderKit;

namespace MelodyDuo.EditorTools
{
    /// <summary>
    /// Gameplay v2: dusk-lake stage shared with the Action Phase, free-falling note tiles, two thumb pads, speakers.
    /// Layout measured from ArtSource/UI/_Design/gameplay_v2.png (941x1672 -> 1080x1920, x1.148).
    /// The HUD (pause, cover + progress, score) is the GameplayHUD prefab, shown by UI Common.
    /// </summary>
    public static partial class UIBuilder
    {
        private const string GP = "Gameplay/";

        /// <summary>Turns a Btn_Icon instance into the purple square pause button (Action Phase, Gameplay).</summary>
        private static void StylePauseSquare(GameObject btn)
        {
            var bg = btn.GetComponent<Image>();
            bg.sprite = LoadSprite("Common/btn_square_purple.png");
            bg.color = Color.white;
            bg.type = Image.Type.Simple;
            bg.preserveAspect = false;
            var icon = btn.transform.Find("Icon").gameObject;
            Img(icon, "Common/icon_pause.png");
            Stretch(icon, 26, 26, 20, 26);
        }

        private static void BuildGameplayScreen()
        {
            var (root, safe) = ScreenRoot("Screen_Gameplay", AP + "bg_action_phase.png");

            // --- Decor bleeding to the screen edges (same stage as the Action Phase)
            var decor = Node("Decor", root.transform);
            Stretch(decor);
            decor.transform.SetSiblingIndex(1);
            var stage = Node("Stage", decor.transform);
            Place(stage, new Vector2(0.5f, 0f), Vector2.zero, new Vector2(1296, 396), new Vector2(0.5f, 0f));
            Img(stage, AP + "stage_steps.png");
            var speakerL = Node("SpeakerLeft", decor.transform);
            Place(speakerL, new Vector2(0, 0), new Vector2(0, (1672 - 1370) * DesignScale), new Vector2(170, 306), new Vector2(0, 0));
            Img(speakerL, GP + "speaker.png");
            var speakerR = Node("SpeakerRight", decor.transform);
            // Pivot on its left side at the right screen edge: the x-flip then extends it back into the screen.
            Place(speakerR, new Vector2(1, 0), new Vector2(0, (1672 - 1370) * DesignScale), new Vector2(170, 306), new Vector2(0, 0));
            Img(speakerR, GP + "speaker.png");
            speakerR.transform.localScale = new Vector3(-1, 1, 1);
            var sakuraTl = Node("SakuraTopLeft", decor.transform);
            Place(sakuraTl, new Vector2(0, 1), new Vector2(0, -140 * DesignScale), new Vector2(180, 300), new Vector2(0, 1));
            Img(sakuraTl, AP + "sakura_top_left.png");
            var sakuraBr = Node("SakuraBottomRight", decor.transform);
            Place(sakuraBr, new Vector2(1, 0), Vector2.zero, new Vector2(180, 300), new Vector2(1, 0));
            Img(sakuraBr, AP + "sakura_bottom_right.png");

            TopItem(safe, "Note_L", "Loading/note_float_white.png", 62, 408, new Vector2(84, 84));
            TopItem(safe, "Note_R", "Loading/note_float_white.png", 893, 550, new Vector2(78, 78));
            TopItem(safe, "Sparkle_1", "Common/sparkle.png", 60, 686, new Vector2(32, 32));
            TopItem(safe, "Sparkle_2", "Common/sparkle.png", 65, 878, new Vector2(26, 26));
            TopItem(safe, "Sparkle_3", "Common/sparkle.png", 878, 913, new Vector2(26, 26));

            // --- Playfield: pads at the bottom, hit effect, falling notes on top.
            var field = Node("Playfield", safe);
            Stretch(field);
            var pads = Node("Pads", field.transform);
            Stretch(pads);
            BottomItem(pads.transform, "PadBlue", AP + "pad_blue.png", 270, 1320, new Vector2(230, 161));
            BottomItem(pads.transform, "PadPink", AP + "pad_pink.png", 565, 1320, new Vector2(230, 161));

            var fx = Node("HitEffects", field.transform);
            Stretch(fx);
            BottomItem(fx.transform, "Splash_Pink", GP + "hit_splash.png", 565, 1232, new Vector2(270, 180));

            // Sample notes so the screen can be judged visually; gameplay code will spawn real ones.
            var notes = Node("SampleNotes", field.transform);
            Stretch(notes);
            foreach (var (name, sprite, x, y) in new[]
            {
                ("Note_Blue_1", "note_tile_blue.png", 162f, 523f),
                ("Note_Blue_2", "note_tile_blue.png", 270f, 738f),
                ("Note_Blue_3", "note_tile_blue.png", 375f, 966f),
                ("Note_Pink_1", "note_tile_pink.png", 780f, 612f),
                ("Note_Pink_2", "note_tile_pink.png", 674f, 838f),
            })
                TopItem(notes.transform, name, GP + sprite, x, y, new Vector2(150, 150));
            // The note being hit sits on the pad, so it follows the bottom-anchored pads on tall screens.
            BottomItem(notes.transform, "Note_Pink_3", GP + "note_tile_pink.png", 568, 1162, new Vector2(150, 150));

            SavePrefab(root, ScreenGameplay);
        }

        /// <summary>Gameplay HUD (1016 x 150 band): pause, glass panel with cover + progress + star markers, score pill.</summary>
        private static void BuildGameplayHud()
        {
            var hud = Node("GameplayHUD", null);
            Place(hud, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1016, 150));

            var pause = Instance(BtnIcon, hud.transform, "PauseButton");
            Place(pause, new Vector2(0, 0.5f), Vector2.zero, new Vector2(100, 92), new Vector2(0, 0.5f));
            StylePauseSquare(pause);

            // Panel centre x = 414 design px -> 475 canvas; HUD band starts at 32.
            var panel = Node("Panel", hud.transform);
            Place(panel, new Vector2(0, 0.5f), new Vector2(443, 0), new Vector2(650, 136), new Vector2(0.5f, 0.5f));
            Img(panel, GP + "hud_panel.png");

            var cover = Node("Cover", hud.transform);
            Place(cover, new Vector2(0, 0.5f), new Vector2(443 - 249, 0), new Vector2(112, 104), new Vector2(0.5f, 0.5f));
            var art = Node("Art", cover.transform);
            Stretch(art, 5, 5, 5, 5);
            Img(art, "Covers/cover_sunset_harmony.png", preserveAspect: false);
            var frame = Node("Frame", cover.transform);
            Stretch(frame);
            Img(frame, "Home/cover_frame.png", preserveAspect: false);

            var bar = Instance(ProgressBar, hud.transform, "SongProgress");
            Place(bar, new Vector2(0, 0.5f), new Vector2(443 + 54, 0), new Vector2(444, 40), new Vector2(0.5f, 0.5f));
            Img(bar.transform.Find("FillArea/Fill").gameObject, "Common/progress_fill_yellow.png");
            bar.GetComponent<Slider>().value = 0.68f;
            var markers = Node("StarMarkers", bar.transform);
            Stretch(markers);
            foreach (var (name, x, filled) in new[] { ("Star1", 0.36f, true), ("Star2", 0.65f, true), ("Star3", 0.94f, false) })
            {
                var m = Node(name, markers.transform);
                var rt = Rt(m);
                rt.anchorMin = rt.anchorMax = new Vector2(x, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(58, 58);
                Img(m, filled ? "Common/icon_star_filled.png" : "Common/icon_star_empty.png");
            }

            var pill = Node("ScorePill", hud.transform);
            Place(pill, new Vector2(1, 0.5f), Vector2.zero, new Vector2(250, 78), new Vector2(1, 0.5f));
            Img(pill, GP + "score_pill.png");
            var score = Node("Score", pill.transform);
            Stretch(score, 30, 30, 0, 3);
            Text(score, "125,680", 36, Color.white);

            SavePrefab(hud, GameplayHud);
        }
    }
}
