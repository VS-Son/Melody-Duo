# Batch 12 — Gameplay v3 (flat notes, hold notes, capsule hit pads, new HUD bar)

Style reference: `ArtSource/UI/_Design/gameplay_v3.png` (941x1672; Unity canvas is 1080x1920, scale x1.148).
Output folder: `ArtSource/UI/Gameplay/` (keep every other file there untouched; UPDATE manifest.json instead of replacing it). All files below are NEW names: do not overwrite anything.

Already available, do NOT generate: background (generated separately), stage steps (podium), sakura branches, pause button, score pill, gold stars, sparkles, "tap lines" marks around PERFECT. All text ("COMBO", "256", "PERFECT", score) is TextMeshPro.

## Global rules
- One element per PNG, RGBA, **real** alpha transparency.
- **Exact pixel size** as listed. Element centred, small transparent padding (4-8 px).
- **No text and no numbers** in any image.
- 9-slice images: the edges between the corners must be perfectly uniform (straight, same thickness), so they can be stretched.
- Do NOT touch any other file or folder.

## Gameplay/
| File | Size (px) | Description |
|---|---|---|
| note_flat_blue.png | 220x104 | Falling note exactly like the design: flat rounded rectangle (corner radius ~30), bright cyan (#3FE0FF) glossy fill, slightly lighter top half, thin white-cyan rim, soft cyan outer glow. No icon. |
| note_flat_pink.png | 220x104 | Same note, hot pink (#FF5CC0) version. |
| note_hold_blue.png | 100x240 | Body of a hold note (the tall trail above the cyan head in the design): vertical translucent column, rounded top corners (radius ~20), cyan-blue gradient that is more transparent at the top (~25% alpha) and stronger at the bottom (~60% alpha), thin soft lighter edge. Bottom edge flat (the head note covers it). 9-slice: border 24 left/right/top, 8 bottom. |
| note_hold_pink.png | 100x240 | Same hold body, pink-violet version (as the right hold note in the design). |
| hit_pad_blue.png | 320x150 | Hit target at the horizon exactly like the design (left): wide glossy capsule (stadium shape), bright cyan rim, recessed lighter oval in the middle of the top face, slightly darker lower body, strong soft cyan glow around it. |
| hit_pad_pink.png | 320x150 | Same hit pad, hot pink version. |
| hit_beam_blue.png | 240x280 | Hit effect above the pad (as above the cyan pad under "PERFECT"): vertical soft light rays and streaks rising from a bright base at the bottom centre, cyan-white, fading to transparent at the top, a few tiny light particles. Additive-looking, mostly transparent. |
| hit_beam_pink.png | 240x280 | Same effect, pink-white. |
| lane_divider.png | 16x512 | Thin vertical light line in the centre (2-3 px core, very light lilac-white, ~70% alpha) with a faint soft glow, fading out at the top and bottom ends. |
| hud_progress_track.png | 240x80 | Song progress bar track: long dark translucent violet pill (fully rounded ends), lilac-pink glowing neon border ~4 px, soft outer glow. Empty inside. 9-slice with 40 px left/right, 30 px top/bottom. |
| hud_progress_fill.png | 120x40 | Fill of the bar: fully rounded yellow-gold pill (#FFC83A to #FFE06A), glossy top highlight. 9-slice with 20 px left/right, 12 px top/bottom. |
| icon_star_purple.png | 96x96 | Star not reached yet (last marker on the bar in the design): chunky 5-point star, glossy violet-purple (#8A4DFF), lighter lilac rim, same shape and lighting as the game's gold stars. |
