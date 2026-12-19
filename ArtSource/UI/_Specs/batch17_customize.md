# Batch 17 — Customize screen (tile skins)

Style reference: `ArtSource/UI/_Design/customize_v1.png` (1080x1920). Match it closely: same colours, proportions and lighting.

Output folder:
- `ArtSource/UI/Customize/`: create it if missing, write manifest.json there.

Already available, do NOT generate: top bar, avatar, bottom navigation bar, coin icon, pink music note icon, sparkles, all texts (TextMeshPro).

## Global rules
- One element per PNG, RGBA, **real** alpha transparency (except the opaque background).
- **Exact pixel size** as listed.
- **No text, no letters, no numbers** in any image.
- Buttons, panel and tabs are 9-sliced (border column = left,right,top,bottom px): corners and gloss must stay inside the border, the middle must be uniform horizontally.
- Do NOT touch any other file or folder.

## Customize/
| File | Size (px) | Description | Border |
|---|---|---|---|
| bg_customize.png | 1080x1920 | Opaque full-screen background. Neon sunset city over water like the top of the design: deep violet-blue sky, pink/purple flat clouds at left and right (y 170-325), half sun centred on the horizon at x=540, horizon line exactly at y=422, dark city silhouettes with lit windows at left and right, glowing street lamps, water with sun reflection from y=422 to about y=600, then fading smoothly to plain dark indigo (#2A1580) down to the bottom. No tiles, no UI. | |
| tile_aqua.png | 360x190 | Tile seen in perspective (trapezoid with rounded corners, narrower at the top, thick lower side edge), glossy aqua-blue top face, plain, near-white cyan rim, darker blue side. The tile body is 322 px wide and 124 px tall, centred horizontally, its bottom edge at y=178. Soft thin cyan outer glow. | |
| tile_rose.png | 360x190 | Same shape, size and position as tile_aqua; hot pink plain top face, near-white pink rim, dark crimson side, thin pink glow. | |
| tile_fire.png | 360x190 | Same shape, size and position; orange-red molten top with golden lava swirls at both sides and a pale flame emblem in the centre, pale yellow rim, dark cracked lava side, small flames rising from both top corners (above the body). | |
| tile_ice.png | 360x190 | Same shape, size and position; blue ice top with faceted crystal corners and a pale snowflake emblem in the centre, white-cyan rim, faceted crystal side. | |
| tile_galaxy.png | 360x190 | Same shape, size and position; dark navy top with a glowing blue spiral galaxy and small stars, pale cyan-lilac rim, dark blue side. | |
| tile_blackhole.png | 360x190 | Same shape, size and position; dark purple top with a black hole and glowing magenta accretion disk, two small grey rocks at the top corners, pink-violet rim, purple crystal side. | |
| panel_customize.png | 240x240 | Light lavender (#DCC8FA) rounded panel, corner radius about 44 px, 4 px near-white lilac outline, very subtle inner glow, fills the whole image. | 60,60,60,60 |
| tab_custom_on.png | 200x110 | Selected tab: light lavender (#DCC8FA, same as the panel), only the two TOP corners rounded (radius 34), straight bottom edge touching the image bottom with no outline there, thin near-white outline on top and sides. Fills the image. | 44,44,44,20 |
| tab_custom_off.png | 200x110 | Same shape, medium purple (#6A3FC0 to #5A30AE vertical gradient), thin lilac outline on top and sides. | 44,44,44,20 |
| shelf.png | 984x92 | Wide translucent glass shelf in light perspective: pale lilac top surface (trapezoid, about 52 px tall, slanted left and right ends) plus a front edge strip about 34 px tall, thin near-white outline, soft and semi-transparent. | |
| divider_dashed.png | 980x6 | Horizontal dashed line, purple (#B27BEA), dashes 14 px long, 4 px thick, 11 px gaps, rounded ends. | |
| btn_equipped.png | 270x74 | Glossy purple rounded button (#6A2FD0), corner radius 26, darker lower edge, light top highlight. | 36,36,32,34 |
| btn_select.png | 270x74 | Same button, bright green (#5FCB2A). | 36,36,32,34 |
| btn_ad.png | 270x74 | Same button, orange (#FF9A1F). | 36,36,32,34 |
| btn_coin.png | 270x74 | Same button, golden yellow (#FFBC1E). | 36,36,32,34 |
| btn_locked.png | 270x74 | Same button, grey-lavender (#A9A6C0). | 36,36,32,34 |
| icon_tab_tile.png | 124x80 | Two small glossy perspective tiles overlapping: a pink one behind at top-left, a cyan one in front at bottom-right with a white sparkle. | |
| icon_tab_theme.png | 84x68 | Picture icon: rounded frame with white-blue outline, blue sky, small yellow sun, blue mountains. | |
| icon_check.png | 56x48 | White thick check mark, rounded, faint purple shadow. | |
| icon_video_ad.png | 60x48 | Film-strip clip icon: dark orange-brown rounded rectangle with perforations on both sides, white outline and a white play triangle in the centre. | |
| icon_lock_dark.png | 48x56 | Closed padlock, dark slate purple (#57527A), flat with a lighter keyhole. | |
| icon_swap.png | 84x68 | Two white horizontal arrows: upper one pointing right, lower one pointing left, rounded, soft purple shadow. | |
| chevron_on.png | 44x28 | One chevron pointing up, glossy green (#4FD02A), thick, rounded, thin dark green outline. | |
| chevron_off.png | 44x28 | Same chevron, dull grey-purple (#6E6390). | |
