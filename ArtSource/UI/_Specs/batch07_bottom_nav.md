# Batch 07 — Home bottom navigation bar v2 (one connected neon bar, highlighted selected tab)

Style reference: `ArtSource/UI/_Design/bottom_nav_v2.png` (2172x724). The bar is ~2007 px wide there and ~984 px in Unity, so sizes below are already scaled x0.49 to the 1080x1920 canvas.
Output folder: `ArtSource/UI/Home/` (add the new files; keep every existing file there untouched, and UPDATE manifest.json instead of replacing it).

Already available, do NOT generate: the four icons (shop, event, gift, trophy), labels (TextMeshPro), the purple sky background and clouds.

## Global rules
- One element per PNG, RGBA, **real** alpha transparency.
- **Exact pixel size** as listed. Element centred, small transparent padding (4-8 px) only where a glow needs it.
- **No text, no icons** in any image.
- All three are stretched in Unity with 9-slice: keep the edges between the corners perfectly plain and uniform (no gradient along the long edges, no highlights that only appear once).
- Do NOT touch any other file or folder.

## Home/
| File | Size (px) | Description |
|---|---|---|
| nav_bar_bg.png | 400x210 | Background of the whole bar: rounded rectangle, corner radius ~62 px, fill dark translucent indigo-violet (about #3E1E8C, ~85% opaque, very slightly lighter at the top). Border: glowing pink-lilac neon line ~5 px (about #E6A6FF core) with a soft outer glow ~8 px. Empty inside. |
| nav_tab_selected.png | 250x214 | Highlight panel of the selected tab, drawn on top of the bar: rounded rectangle, top corners radius ~10, bottom corners radius ~24. Fill bright glossy violet-magenta (about #A24DF0 at the top to #C46BFF at the bottom), thin light lilac inner edge (~3 px, #F0C8FF), soft white-pink glow line hugging the inside of the bottom edge, faint outer glow. Empty inside. |
| nav_divider.png | 8x180 | Thin vertical divider between two tabs: a 3 px wide lilac line (about #B370F5) centred, fading to transparent over the last 15 px at the top and bottom. |
