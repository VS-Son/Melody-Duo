# Batch 02 — Loading + Home screens

Style reference: `ArtSource/UI/_Design/design_v1.png` — screens 1 (Loading) and 2 (Home), top row, left.
Output folders: `ArtSource/UI/Loading/` and `ArtSource/UI/Home/`

## Global rules
- One element per PNG, RGBA, **real** alpha transparency (except full-screen backgrounds, which are opaque).
- **Exact pixel size** as listed. Element centred.
- **No text** in any image except the logo.
- Do not include buttons, icons, counters or bars in backgrounds — those are separate UI elements.

## Loading/
| File | Size (px) | Description |
|---|---|---|
| bg_loading.png | 1080x1920 | Opaque. Purple-to-pink sunset sky, glowing sun on horizon, city skyline silhouette, sun reflection on water, soft clouds, a few faint sparkles. No logo, no notes, no bar. Keep top 40% calmer (logo goes there) and bottom 20% calm (loading bar). |
| logo.png | 900x520 | Transparent. Game logo, two lines "Duet" / "Tiles", chunky white rounded letters with thick dark-purple outline and purple 3D depth, small blue and pink music notes attached, as in the design. |
| note_float_white.png | 128x128 | Transparent. Single white glowing music note (eighth note) for floating decoration. |

## Home/
| File | Size (px) | Description |
|---|---|---|
| bg_home.png | 1080x1920 | Opaque. Deep purple gradient background, soft radial light behind centre, faint sparkles. No tiles, no buttons, no icons. |
| tile_card_blue.png | 360x480 | Transparent. Glossy blue tilted-free (upright, not rotated) rounded card with white music note, neon blue edge glow. Rotation is applied in Unity. |
| tile_card_pink.png | 360x480 | Transparent. Same as above in pink. |
| ring_pad_blue.png | 480x200 | Transparent. Glowing blue neon elliptical ring pad (seen in perspective, like a stage platform). |
| ring_pad_pink.png | 480x200 | Transparent. Same in pink. |
| orbit_ring.png | 900x300 | Transparent. Thin glowing blue-to-pink elliptical orbit ring that goes around both cards. |
| bottom_nav_bg.png | 220x220 | Transparent. Rounded-square translucent purple slot behind each bottom-nav icon (Shop, Event, Reward, Rank). 9-slice border 48 each side. |
