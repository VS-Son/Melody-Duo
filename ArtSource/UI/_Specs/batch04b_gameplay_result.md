# Batch 04b — Gameplay + Level Complete

Style reference: `ArtSource/UI/_Design/design_v1.png` — top row screen 4 (gameplay with two glowing lanes) and screen 5 (Level Complete).
Output folders: `ArtSource/UI/Gameplay/` and `ArtSource/UI/Result/`

## Global rules
- One element per PNG, RGBA, **real** alpha transparency (except the full-screen background, which is opaque).
- **Exact pixel size** as listed. Element centred, small transparent padding (4-8 px) unless noted.
- **No text and no numbers** in any image ("Perfect x32", "Level Complete", "New Record!", scores are TextMeshPro).
- Do not merge elements: lanes, targets, tiles, stars, ribbons are separate files.

## Gameplay/
| File | Size (px) | Description |
|---|---|---|
| bg_gameplay.png | 1080x1920 | Opaque. Dark violet night sky gradient, faint purple city silhouette along the bottom 30%, soft pink-violet haze above the city, a few faint sparkles. NO lanes, tiles, targets, notes or text. |
| lane_blue.png | 300x1600 | Transparent. One vertical glowing lane: translucent cyan-blue light column with brighter neon edges, slightly wider at the bottom than the top (perspective), fading out at the top. Fully vertical (not tilted). |
| lane_pink.png | 300x1600 | Same as lane_blue in pink/magenta. |
| hit_target_blue.png | 420x230 | Transparent. Glowing blue neon ellipse target pad at the bottom of the lane (perspective ring with inner ring and a small cross-hair sparkle in the middle), like in the design. |
| hit_target_pink.png | 420x230 | Same in pink. |
| note_tile_blue.png | 260x260 | Transparent. Falling note tile: glossy light-blue rounded square with thicker darker-blue bottom edge (3D), white music note in the centre, soft cyan glow. |
| note_tile_pink.png | 260x260 | Same in pink. |
| hit_spark.png | 160x160 | Transparent. White-to-cyan starburst flash (hit effect), soft glow, no ring. |

## Result/
| File | Size (px) | Description |
|---|---|---|
| stars_burst.png | 900x560 | Transparent. Three glossy gold stars in an arc (middle star bigger and higher), golden light rays fanning behind them, a few small coloured sparkles and music notes around. No ribbon, no text. |
| ribbon_wide.png | 1000x240 | Transparent. Wide purple ribbon banner with folded ends, slightly arched, empty (the "Level Complete" text is placed on it in Unity). |
| badge_record.png | 500x120 | Transparent. Yellow ribbon badge with small folded ends, empty ("New Record!" text goes on it). |
| star_empty_big.png | 220x220 | Transparent. Big lilac/grey empty star, same shape and gloss as the gold stars (shown when a star is not earned). |
