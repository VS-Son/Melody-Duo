# Batch 08 — Home bottom nav v3 (sharp corners, new tab icons)

Style reference: `ArtSource/UI/_Design/bottom_nav_v3.png` (1672x941). The bar now spans the full screen width (1080 px in Unity) and sits on the bottom edge of the screen.
Output folder: `ArtSource/UI/Home/` (keep every other file there untouched; UPDATE manifest.json instead of replacing it). `nav_bar_bg.png` already exists with rounded corners: OVERWRITE it.

Already available, do NOT generate: selected-tab highlight panel, divider line, labels (TextMeshPro), background and clouds.

## Global rules
- One element per PNG, RGBA, **real** alpha transparency.
- **Exact pixel size** as listed. Icons: centred, ~6 px transparent padding, the icon fills the rest.
- **No text** in any image.
- Do NOT touch any other file or folder.

## Home/
| File | Size (px) | Description |
|---|---|---|
| nav_bar_bg.png | 200x220 | Background of the whole bar, **sharp 90-degree corners** (no rounding at all): fill dark translucent indigo-violet (about #3E1E8C, ~88% opaque). Border: glowing pink-lilac neon line ~5 px (about #E6A6FF core) running along all four edges, flush with the image edges (no outer glow outside the line, the bar touches the screen edges); soft inner glow ~6 px just inside the line. Plain inside. Used as 9-slice with a 24 px border on every side, so the edges between the corners must be perfectly uniform. |
| nav_icon_shop.png | 160x160 | Shop icon exactly like the design: small glossy 3D shop front, white walls, rounded awning with pink and white vertical stripes (pink outer stripes, white middle), pink arched door. Chunky, soft, no extra items (no stars, no bags). |
| nav_icon_event.png | 160x160 | Event icon exactly like the design: glossy 3D calendar page, purple header band with two light-blue ring binders on top, white body with one big glossy yellow star in the middle. |
| nav_icon_reward.png | 160x160 | Reward icon exactly like the design: glossy 3D pink gift box with a thick white outline, yellow-gold vertical ribbon and a big yellow-gold bow on top. |
| nav_icon_rank.png | 160x160 | Rank icon exactly like the design: glossy 3D golden trophy cup with two handles, a lighter yellow star embossed on the cup, short stem and a flat base. |
