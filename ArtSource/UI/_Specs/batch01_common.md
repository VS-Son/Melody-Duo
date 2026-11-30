# Batch 01 — Common UI kit

Style reference: `ArtSource/UI/_Design/design_v1.png` (neon purple, glossy, rounded, soft glow).
Output folder: `ArtSource/UI/Common/`

## Global rules
- One element per PNG, RGBA, **real** alpha transparency (no checkerboard, no background colour, no drop-shadow box).
- **Exact pixel size** as listed. Element centred; keep transparent padding small (about 4-8 px) unless noted.
- **No text** baked into any image (labels are added in Unity with TextMeshPro).
- Buttons are bases only: **no icon on the base**. Icons are separate files.
- "white glyph" icons: pure white (#FFFFFF) shape with soft anti-aliased edges, no outline, no shadow, so Unity can tint them.
- 9-slice items: corners must be identical radius and the middle stretch area must be flat/uniform (no gradient across the width, vertical gradient OK).

## Files
| File | Size (px) | Description | 9-slice border (L,R,T,B) |
|---|---|---|---|
| btn_pill_yellow.png | 480x160 | Glossy yellow pill button base (like "Play"), darker orange bottom edge | 80,80,70,70 |
| btn_pill_purple.png | 480x160 | Glossy purple pill button base (like "Songs") | 80,80,70,70 |
| btn_pill_blue.png | 480x160 | Glossy light-blue pill button base | 80,80,70,70 |
| btn_square_yellow.png | 200x200 | Glossy yellow rounded-square button base (radius ~40) | 56,56,56,56 |
| btn_square_purple.png | 200x200 | Glossy purple rounded-square button base | 56,56,56,56 |
| tab_on.png | 240x88 | Yellow rounded tab/chip, selected state ("All", "Global") | 40,40,40,40 |
| tab_off.png | 240x88 | Muted purple rounded tab/chip, unselected | 40,40,40,40 |
| currency_pill_bg.png | 320x88 | Dark translucent purple pill behind coin/gem counters | 44,44,40,40 |
| panel_card.png | 512x200 | Light lavender rounded card (list item background, radius ~28) | 40,40,40,40 |
| panel_dark.png | 512x256 | Dark translucent purple rounded panel (results list, settings group) | 40,40,40,40 |
| title_ribbon.png | 640x150 | Purple ribbon banner with folded ends (screen titles "Songs", "Settings") | — |
| progress_bg.png | 400x48 | Dark navy rounded track | 24,24,22,22 |
| progress_fill_blue.png | 400x48 | Bright blue rounded fill (loading bar) | 24,24,22,22 |
| progress_fill_yellow.png | 400x48 | Yellow-to-purple rounded fill (score progress) | 24,24,22,22 |
| toggle_track_on.png | 160x80 | Green rounded switch track | — |
| toggle_track_off.png | 160x80 | Light grey-lavender rounded switch track | — |
| toggle_knob.png | 72x72 | White circle knob with subtle shading | — |
| list_row_highlight.png | 512x96 | Light-blue rounded highlight row ("You" in Rank) | 40,40,40,40 |
| icon_play.png | 128x128 | white glyph: play triangle, rounded corners | — |
| icon_pause.png | 128x128 | white glyph: pause (two bars) | — |
| icon_home.png | 128x128 | white glyph: house | — |
| icon_retry.png | 128x128 | white glyph: circular retry arrow | — |
| icon_back.png | 128x128 | white glyph: left chevron "<" | — |
| icon_next.png | 128x128 | white glyph: right chevron ">" | — |
| icon_search.png | 128x128 | white glyph: magnifier | — |
| icon_settings.png | 128x128 | white glyph: gear | — |
| icon_plus.png | 64x64 | white glyph: plus | — |
| icon_music_note.png | 128x128 | white glyph: double music note | — |
| icon_sound.png | 128x128 | white glyph: speaker with waves | — |
| icon_vibration.png | 128x128 | white glyph: vibrating phone | — |
| icon_language.png | 128x128 | white glyph: speech bubble / globe | — |
| icon_heart_outline.png | 128x128 | white glyph: heart outline only | — |
| icon_heart_filled.png | 128x128 | white glyph: filled heart | — |
| icon_signal.png | 128x128 | white glyph: 4 ascending bars (difficulty) | — |
| icon_coin.png | 128x128 | Coloured: gold coin with star | — |
| icon_gem.png | 128x128 | Coloured: blue diamond gem | — |
| icon_gem_pink.png | 128x128 | Coloured: pink diamond gem | — |
| icon_lightning.png | 128x128 | Coloured: yellow lightning bolt | — |
| icon_star_filled.png | 128x128 | Coloured: glossy yellow star | — |
| icon_star_empty.png | 128x128 | Coloured: lavender/grey star | — |
| icon_music_pink.png | 128x128 | Coloured: pink-purple glossy double music note | — |
| icon_shop.png | 160x160 | Coloured: shop stall with pink/white awning | — |
| icon_event.png | 160x160 | Coloured: calendar with gold star | — |
| icon_reward.png | 160x160 | Coloured: pink gift box with gold ribbon | — |
| icon_rank.png | 160x160 | Coloured: gold trophy | — |
| sparkle.png | 64x64 | Coloured: 4-point white/lilac sparkle star, soft glow | — |
