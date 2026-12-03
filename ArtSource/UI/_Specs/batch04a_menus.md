# Batch 04a — Menu screens (Songs, Shop, Settings, Event, Rank)

Style reference: `ArtSource/UI/_Design/design_v1.png` — top row screen 3 (Songs), bottom row (Shop, Settings, Event, Rank) and the asset strip at the bottom.
Output folders: `ArtSource/UI/Common/` and `ArtSource/UI/Covers/`

## Global rules
- One element per PNG, RGBA, **real** alpha transparency (except the full-screen background, which is opaque).
- **Exact pixel size** as listed. Element centred, small transparent padding (4-8 px).
- **No text and no numbers** in any image (all labels are TextMeshPro in Unity).
- "white glyph" icons: pure white (#FFFFFF) shape, soft anti-aliased edges, no outline, no shadow (tinted in Unity).
- Do NOT touch existing files in `Common/` other than the ones listed here.

## Common/
| File | Size (px) | Description |
|---|---|---|
| bg_menu.png | 1080x1920 | Opaque. Plain menu background like the Songs/Settings/Event/Rank screens: smooth violet-to-indigo vertical gradient, very subtle soft vignette, a few faint tiny sparkles. No clouds, no city, no objects. |
| btn_circle_yellow.png | 160x160 | Glossy yellow circular button base (the play button at the right of each song row), darker orange lower rim, no icon. |
| icon_support.png | 128x128 | white glyph: headset with microphone. |
| icon_privacy.png | 128x128 | white glyph: shield with a check mark. |
| icon_restore.png | 128x128 | white glyph: shopping bag with a circular arrow. |
| icon_coins_stack.png | 128x128 | Coloured: small pile of three gold coins (as next to "x5,000" in the Shop). |
| icon_vinyl.png | 160x160 | Coloured: purple vinyl record disc with pink label (Music Event card). |
| rank_crown_gold.png | 128x128 | Coloured: gold crown medal with an EMPTY round space in the middle for a number (rank 1). |
| rank_crown_silver.png | 128x128 | Coloured: silver/lilac crown medal, same shape, empty middle (rank 2). |
| rank_crown_bronze.png | 128x128 | Coloured: bronze/orange crown medal, same shape, empty middle (rank 3). |
| rank_circle_blue.png | 112x112 | Coloured: light-blue circle badge with darker blue ring, empty centre (the "5" next to "You"). |

## Covers/
| File | Size (px) | Description |
|---|---|---|
| cover_dancing_in_the_sky.png | 256x256 | Rounded-square (radius ~32) song cover, transparent corners: purple-pink sunset sky over a city skyline, sparkles. No text, no border. |
| cover_night_dream.png | 256x256 | Same format: deep blue night sky, big crescent moon, stars, dark hills. |
| cover_summer_beats.png | 256x256 | Same format: tropical beach, palm tree, turquoise sea, bright sky. |
| cover_pixel_world.png | 256x256 | Same format: purple neon pixel-art city at night. |
