# Batch 16 — Top bar: new back arrow + player avatar

Style reference: `ArtSource/UI/_Design/top_bar_v2.png` (1448x1086). Left part of the bar: a glossy purple rounded-square **back button** with a white arrow, then an **avatar button** (same rounded-square purple button with a round portrait inside a light ring).

Output folder:
- `ArtSource/UI/Common/`: keep every other file there untouched; UPDATE manifest.json instead of replacing it.

Already available, do NOT generate: the rounded-square purple button (`btn_square_purple`), the bar panel, music-note decorations, the circular mask (made separately).

## Global rules
- One element per PNG, RGBA, **real** alpha transparency, except `avatar_default.png`, which is a full opaque square (it is cut to a circle in the game).
- **Exact pixel size** as listed. Centred.
- **No text**.
- Same soft glossy neon-purple style as the design.
- Do NOT touch any other file or folder.

## Common/
| File | Size (px) | Description |
|---|---|---|
| icon_arrow_back.png | 128x128 | White left-pointing arrow exactly like the design's back button: thick rounded stroke, arrow head on the left plus a horizontal shaft, round caps, very subtle soft purple shadow underneath. Only the arrow, no button behind it, ~10 px transparent padding. |
| avatar_ring.png | 200x200 | Circular frame ring only: a glossy light-lilac/white ring about 10 px thick whose outer edge touches the image border (outer diameter 196 px), with a thin darker purple inner edge line. Fully transparent inside the ring and outside it. |
| avatar_default.png | 256x256 | Default player avatar, full opaque square: cute anime girl head-and-shoulders portrait like the design (long magenta-pink hair, violet eyes, winking with a big happy open smile, purple-white headphones with a white music note on the ear cup, a small yellow star hair clip, white hoodie), on a dark purple background. Face centred so it still reads well when cut to a circle of 256 px diameter. Original character, not a copy of any existing character. |
