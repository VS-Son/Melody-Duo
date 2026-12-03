# Batch 05 — Action Phase screen (pre-play: song card, booster select, thumb pads)

Style reference: `ArtSource/UI/_Design/action_phase.png` (941x1672; sizes below are already scaled x1.148 to the 1080x1920 canvas).
Output folder: `ArtSource/UI/ActionPhase/`

Already available, do NOT generate: pause button (purple square + pause glyph), coin pill + coin icon, song cover "Sunset Harmony", round play overlay, "Normal" chip, stars, white music notes, sparkles.

## Global rules
- One element per PNG, RGBA, **real** alpha transparency (except the full-screen background, which is opaque).
- **Exact pixel size** as listed. Element centred, small transparent padding (4-8 px).
- **No text and no numbers** in any image (all labels such as "Select Booster", "x2", "Hold & Drag to Play" are TextMeshPro in Unity).
- "white glyph" icons: pure white (#FFFFFF) shape, soft anti-aliased edges, no outline, no shadow (tinted in Unity).
- Do NOT touch any other folder.

## ActionPhase/
| File | Size (px) | Description |
|---|---|---|
| bg_action_phase.png | 1080x1920 | Opaque. Scene behind the UI: purple-violet dusk sky at the top, soft pink-violet clouds at the left and right edges around the middle, a city skyline with small lit windows and a little arched bridge on the far left along the horizon (horizon at ~58% height), a big soft yellow setting sun half behind the skyline in the centre, calm lake below with sun reflection and light streaks fading to violet at the bottom. NO podium/steps, NO cherry blossoms, NO UI, NO text. |
| stage_steps.png | 1080x330 | Bottom podium: wide glowing translucent lilac stage with two centred stepped tiers (glass-like, white-pink neon top edges), a bright neon horizontal light line across the full width at the top edge, soft violet cloud puffs and small semicircular light arches along the very bottom. Transparent above the stage. |
| sakura_top_left.png | 180x300 | Pink cherry-blossom branch entering from the left edge (5-petal flowers, small buds, thin dark branch), soft glow. Must look natural when cut by the screen's left edge. |
| sakura_bottom_right.png | 180x300 | Pink cherry-blossom cluster entering from the bottom-right corner, same style. |
| panel_song_card.png | 840x340 | Large rounded-rectangle song card (corner radius ~70): deep translucent violet fill, thick glowing lilac/pink neon border with outer soft glow. Empty inside (no divider lines). Must work as a 9-slice: plain edges between the corners. |
| booster_panel.png | 440x210 | Rounded-rectangle frosted glass panel (radius ~40), light lilac semi-transparent fill, soft white-lilac border and glow. Empty inside. 9-slice friendly. |
| booster_label_plate.png | 300x52 | Small dark-purple label plate with pointed (hexagonal) left and right ends, thin lilac border, a tiny four-point sparkle near each end. Empty middle for text. |
| booster_magnet.png | 140x140 | Booster tile: glossy orange-yellow rounded square (radius ~26) with a red-and-blue horseshoe magnet and small yellow lightning sparks. No badge. |
| booster_heart.png | 140x140 | Booster tile: brown/bronze glossy rounded square (same shape) with a pink-red heart in the middle (leave the heart's centre clean: an "x2" label is placed over it in Unity). No badge. |
| badge_video.png | 48x48 | Small pink rounded-square badge with white border and a white play triangle (watch-ad marker, bottom-right corner of a booster). |
| badge_lock.png | 48x48 | Small lilac rounded-square badge with white border and a dark-purple padlock. |
| btn_square_lilac.png | 128x128 | Light lilac glossy rounded-square button base (radius ~28), white top highlight, slightly darker lilac lower rim, soft shadow. No icon. |
| icon_sliders.png | 128x128 | white glyph: three horizontal slider bars with round knobs (settings/tuning). |
| icon_palette.png | 128x128 | white glyph: artist paint palette with four round paint holes cut out. |
| pad_blue.png | 160x112 | Thumb pad: glossy cyan-blue rounded rectangle key (3D, lighter top face, darker lower rim, soft cyan glow), seen slightly from above. |
| pad_pink.png | 160x112 | Same thumb pad in hot pink/magenta with pink glow. |
| hand_pointer.png | 96x96 | White cartoon glove hand pointing UP with the index finger (tutorial cursor), lilac outline and soft shadow. |
| hint_banner.png | 620x110 | Instruction banner: dark-violet rounded band with pointed arrow-like left and right ends, thin lilac neon border, a white four-point sparkle inside each pointed end. Empty middle for two lines of text. |
