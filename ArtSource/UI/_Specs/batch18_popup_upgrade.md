# Batch 18 — Tile upgrade popup

Style reference: `ArtSource/UI/_Design/popup_upgrade_v1.png` (1038x1332). Match it very closely: clean vector look, same colours, gradients, outlines and shadows.

Output folder:
- `ArtSource/UI/Popup/`: create it if missing, write manifest.json there.

Already available, do NOT generate: coin icon, padlock, chevrons, tile pictures, all texts (TextMeshPro).

## Global rules
- One element per PNG, RGBA, **real** alpha transparency, **exact pixel size** as listed.
- **No text, letters or numbers.** No tile, coin, padlock or chevron inside buttons or frames.
- Items with a border (left,right,top,bottom px) are 9-sliced: rounded corners, gloss and shadow stay inside the border; the centre column must be identical across the width and the centre row band uniform or a smooth vertical gradient.
- Do NOT touch any other file or folder.

## Popup/
| File | Size (px) | Description | Border |
|---|---|---|---|
| popup_panel.png | 320x640 | Popup body, fills the image: rounded rectangle radius 76, outer band 10 px medium purple (#A463F5), then a 5 px white outline, inside a smooth vertical gradient from near-white lilac (#F6EDFC) at the top to lavender (#DDBBFD) at the bottom. | 100,100,100,100 |
| popup_header.png | 320x200 | Popup title bar, fills the image: vertical gradient from #BC74FF at the top through #7F1FE0 at 65% to #6A1FCB at the bottom, top corners radius 64, bottom corners radius 40, 4 px white outline all around, and an 8 px lighter purple (#B57BF2) lip below the bottom outline. | 80,80,70,70 |
| btn_close_pink.png | 124x132 | Close button: rounded square (radius 34) with a pink-to-crimson vertical gradient (#FF9DC4 to #E0157A), 5 px white outline, 8 px dark crimson lower edge, a thick rounded white X in the centre. | |
| preview_frame.png | 320x320 | Preview window, fills the image: rounded rectangle radius 44, 6 px white outline, inside a deep blue-violet (#2E1C86) fill, slightly darker at the top, no objects. | 64,64,64,64 |
| preview_glow.png | 800x460 | Soft elliptical blue glow (#2F6FD0, about 75% opacity in the centre, fading smoothly to fully transparent before the image edge). | |
| preview_platform.png | 632x72 | Thin flat ellipse in perspective: translucent sky-blue fill (about 35% opacity) with a 2 px light-cyan outline. | |
| level_btn_on.png | 284x190 | Selected level button: rounded rectangle radius 44, purple gradient (#C07CFF top to #7420D6 bottom), 4 px white outline, 6 px vivid purple outer ring (#9A2BE8), dark purple lower edge. | 64,64,64,70 |
| level_btn_off.png | 272x180 | Available level button: rounded rectangle radius 44, near-white fill (#FFFFFF to #F3EAFD), 4 px lilac outline (#B98BEF), 8 px lilac lower edge. | 64,64,64,70 |
| level_btn_locked.png | 272x180 | Same button, disabled: grey-lilac fill (#E4DDF0 to #CFC6DE), 4 px grey-purple outline (#B5A9CB), 8 px grey-purple lower edge. | 64,64,64,70 |
| badge_check.png | 76x76 | Green circle (#5FD62F) with a 4 px white outline and a white rounded check mark. | |
| btn_upgrade.png | 320x180 | Large yellow button: rounded rectangle radius 50, gradient #FFF07A top, #FFC90F middle, #FFA90A bottom, thin pale yellow outline, 14 px orange lower edge (#D97410), small white gloss stroke near the top-left corner. | 100,100,70,80 |
| btn_upgrade_off.png | 320x180 | Same button, inactive: lavender gradient (#EBDCFC to #C79CF2), thin white outline, 14 px purple lower edge (#A06BD6), small white gloss stroke near the top-left corner. | 100,100,70,80 |
| icon_replay.png | 82x82 | Thin light-lilac circle outline (3 px) with a translucent fill, a white counter-clockwise replay arrow inside. | |
