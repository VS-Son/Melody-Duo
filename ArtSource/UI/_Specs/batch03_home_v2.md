# Batch 03 — Home screen v2

Style reference: `ArtSource/UI/_Design/home_v2.png` (the attached image) — the new Home screen. Match its look closely.
Output folders: `ArtSource/UI/Home/` and `ArtSource/UI/Covers/`

## Global rules
- One element per PNG, RGBA, **real** alpha transparency (except the full-screen background, which is opaque).
- **Exact pixel size** as listed. Element centred, small transparent padding (4-8 px) unless noted.
- **No text** in any image (titles, numbers, labels are TextMeshPro in Unity).
- Do not merge elements: no buttons, icons, stars, chips or text inside frames/backgrounds.
- Overwrite `Home/bg_home.png` (old version is archived).

## Home/
| File | Size (px) | Description |
|---|---|---|
| bg_home.png | 1080x1920 | Opaque. Like the design background: purple gradient (lighter violet in the middle, deep indigo at the edges), soft rounded lilac-purple clouds along the left and right edges around 35% and 70% height, a few faint sparkles. NO tiles, rings, panels, buttons, icons or text. |
| tile_slab_blue.png | 400x520 | Transparent. The blue music tile exactly as in the design: thick glossy 3D slab, leaning to the right in perspective (top edge shifted right), neon cyan rim glow, white music note on the face. No stem, no pad. |
| tile_slab_pink.png | 400x520 | Transparent. The pink tile as in the design: same slab style, leaning slightly to the right, neon pink rim glow, white music note. No stem, no pad. |
| beam_blue.png | 48x160 | Transparent. Thin vertical glowing cyan light beam (the stem between the blue tile and its pad), brightest in the centre line, fading at the top. |
| beam_pink.png | 48x160 | Transparent. Same in pink. |
| icon_music_blue.png | 128x128 | Transparent. Glowing light-blue single eighth note (the note at top-right of the design). |
| songlist_frame.png | 980x420 | Transparent. The "Song List" container frame from the design WITHOUT any text/icon/content: a folder-like shape = a tab on the top-left (tab spans x 0..470, y 0..100, top corners rounded, right side slanted down into the body) joined to a wide rounded body (y 80..420, corner radius ~40). Violet fill, bright lilac neon outline around the whole shape, and an inner darker indigo rounded panel inset ~24 px inside the body (this is where the song info sits). |
| cover_frame.png | 256x256 | Transparent. White rounded-square border only (radius ~32, stroke ~10 px, soft outer glow), centre fully transparent. Placed on top of song cover art. |
| play_overlay.png | 128x128 | Transparent. Round play button from the cover: violet circle with white outer ring, white play triangle in the centre. |
| chip_difficulty.png | 240x76 | Transparent. Light sky-blue glossy rounded pill chip (behind "Normal" label), no star, no text. 9-slice border 38 left/right, 30 top/bottom. |

## Covers/
| File | Size (px) | Description |
|---|---|---|
| cover_sunset_harmony.png | 256x256 | Transparent corners. Song cover art: sunset over the sea, pink/orange clouds, golden reflection, purple hills; rounded-square shape (radius ~32), no border, no play button, no text. |
