# Batch 15 — Bottom nav: replace the Reward tab icon with "Customize"

Style reference: `ArtSource/UI/_Design/nav_customize_ref.png` (210x216), a crop of the approved design showing the new **Customize** tab (selected state, label under the icon).
Match the icon in that crop: a painter's palette with a paintbrush.

Output folder:
- `ArtSource/UI/Home/`: keep every other file there untouched; UPDATE manifest.json instead of replacing it.

Already available, do NOT generate: bar background, selected-tab highlight panel, divider, labels (TextMeshPro), the other nav icons (`nav_icon_shop`, `nav_icon_event`, `nav_icon_home`, `nav_icon_reward`, `nav_icon_rank`).

## Global rules
- One element per PNG, RGBA, **real** alpha transparency (no background, no highlight panel, no glow box).
- **Exact pixel size** as listed. Centred, ~6 px transparent padding, the icon fills the rest.
- **No text** in the image (the "Customize" label is TextMeshPro).
- Same family as the existing nav icons in `ArtSource/UI/Home/` (look at `nav_icon_home.png` and `nav_icon_shop.png`): glossy, chunky, soft 3D, light from top-left, same dark outline weight, same saturation.
- Do NOT touch any other file or folder.

## Home/
| File | Size (px) | Description |
|---|---|---|
| nav_icon_customize.png | 160x160 | Painter's palette like the reference: rounded cream/peach palette with a thumb hole, five glossy paint blobs (pink, yellow, blue, purple, green or teal), and a paintbrush lying diagonally from bottom-left to top-right across the palette: golden-yellow handle, silver ferrule, dark brush tip with a little paint. Slight 3D tilt, front view from slightly above. |
