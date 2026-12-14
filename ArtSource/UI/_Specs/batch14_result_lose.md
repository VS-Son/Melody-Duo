# Batch 14 — Result screen v2, fail state ("Try Again!")

Style reference: `ArtSource/UI/_Design/result_lose_v2.png` (941x1672; Unity canvas is 1080x1920, scale x1.148).
Output folders: `ArtSource/UI/Result/` and `ArtSource/UI/Common/` (keep every other file there untouched; UPDATE each manifest.json instead of replacing it). All files below are NEW names: do not overwrite anything.

Already available, do NOT generate: song cover and its frame, "Normal" chip, coin pill, gold star, yellow pill button, purple outline pill button, retry glyph, sparkles, the progress bar track. All text ("Try Again!", "YOUR SCORE", score, "Best Score: ...", "Song Progress", "42%", button labels) is TextMeshPro.

## Global rules
- One element per PNG, RGBA, **real** alpha transparency (the background is the exception: fully opaque).
- **Exact pixel size** as listed. Element centred, small transparent padding (4-8 px).
- **No text and no numbers** in any image.
- 9-slice images: the edges between the corners must be perfectly uniform so they can be stretched.
- Do NOT touch any other file or folder.

## Result/
| File | Size (px) | Description |
|---|---|---|
| bg_result_lose.png | 1080x1920 | Opaque. Background exactly like the design: deep violet (#3A1670) with a large very soft lighter-purple dome / radial glow behind the top half, soft violet clouds at the left edge (~48% height) and right edge (~38% and ~55% height), a violet-pink dusk glow above the horizon, a city skyline with small warm lit windows and a small arched bridge on the far left, warm lamp dots along the shore, a soft yellow setting sun half behind the skyline in the centre, **horizon at 71% of the height**, calm dark-violet lake below with a soft sun reflection, plain darker violet towards the bottom (space for buttons). NO stars, NO UI, NO text. |
| result_star_empty.png | 160x160 | Star not earned, exactly like the two empty stars in the design: same chunky 5-point shape as a big gold result star, filled very dark violet (#2E1260), with a ~6 px lilac-purple (#7B4FD0) outline, slight inner shading, no glow. |

## Common/
| File | Size (px) | Description |
|---|---|---|
| icon_grid.png | 96x96 | White glyph (pure #FFFFFF, soft anti-aliased edges, no outline, no shadow): 2 rows x 3 columns of small rounded squares (like the "All Songs" button icon in the design). |
| progress_fill_pink.png | 120x40 | Progress fill exactly like the design: fully rounded hot-pink pill (#FF5FA8 to #FF7FBF), glossy lighter top highlight. 9-slice with 20 px left/right, 12 px top/bottom. |
