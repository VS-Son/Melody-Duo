# Batch 09 — Home screen v3 (song carousel)

Style reference: `ArtSource/UI/_Design/home_v3.png` (941x1672) — the new Home screen. Match its look closely. Unity canvas is 1080x1920 (scale ~1.15x from the design).
Output folder: `ArtSource/UI/Home/` (keep every other file there untouched; UPDATE manifest.json instead of replacing it).

Already available, do NOT generate: coin icon, currency pill, purple square buttons, plus/settings/back/next icons, yellow pill button, play icon, song covers, stars, sparkles, music notes, difficulty chip, bottom nav (bar, icons, dividers), all text (TextMeshPro).

## Global rules
- One element per PNG, RGBA, **real** alpha transparency (except the full-screen background, which is opaque).
- **Exact pixel size** as listed. Element centred, small transparent padding (4-8 px) unless noted.
- **No text** in any image.
- Do NOT touch any other file or folder.

## Home/
| File | Size (px) | Description |
|---|---|---|
| bg_home_v3.png | 1080x1920 | Opaque. Like the design background: smooth purple gradient (violet #6A2FD0-ish in the centre, deeper indigo #2A1270 at the top and edges), a soft lighter radial glow behind the centre (around 35% height), soft rounded lilac-purple clouds ONLY on the lower part: left and right edges from about 68% to 85% height, plus a faint cloud band above the bottom. A few faint tiny sparkles. NO rings, covers, buttons, icons, bars or text. |
| orbit_dial.png | 760x760 | Transparent. The circular dial behind the covers: a thin dotted/tick-mark ring (small dashes like a clock dial) on the outer radius, plus two smooth glowing arcs on a slightly smaller radius — the left/top arc cyan-blue, the right/top arc pink-magenta, fading out at their ends — and a very faint thin inner circle. Bottom part of the circle mostly faded/empty. Centre fully transparent. |
| glow_platform.png | 1000x220 | Transparent. Flat neon ellipse platform under the covers seen in perspective: a bright glowing ellipse ring, gradient from cyan-blue (left) through violet to pink-magenta (right), with a second fainter concentric ellipse inside and a soft violet glow filling the inside. Very wide and flat (ellipse ~ 960x150). |
| waveform_blue.png | 240x220 | Transparent. Audio equalizer bars (about 9 thin vertical rounded bars, varying heights, tallest near the right/centre, small square dots at the far left end), glowing gradient cyan-blue at the top to violet/magenta at the bottom. Left-side waveform of the design. |
| waveform_pink.png | 240x220 | Transparent. Mirror of waveform_blue: bars tallest near the left, dots at the far right end, glowing pink-magenta gradient. Right-side waveform of the design. |
| cover_frame_glow.png | 360x360 | Transparent. Neon frame for the centre cover: rounded square (radius ~48), thick bright white-pink stroke ~12 px with a strong pink-magenta outer glow ~16 px. Centre fully transparent (the cover image shows through). |
| cover_frame_side.png | 300x300 | Transparent. Frame for the side covers: rounded square (radius ~40), thin light-lilac semi-transparent stroke ~6 px with a soft lilac glow. Centre fully transparent. |
| btn_outline_purple.png | 240x120 | Transparent. The "All Songs" button background: rounded pill (radius 50), dark translucent violet fill (~#4A2398 at 85% opacity), lilac neon outline ~5 px (#C9A2FF) with a slight inner glow. Used as 9-slice with 56 px left/right, 56 px top/bottom border, so the straight middle part must be perfectly uniform. |
| icon_list.png | 96x96 | Transparent. White list icon: three rows, each a small round dot on the left and a thick rounded horizontal bar on the right. Flat white, slight soft shadow. |
| icon_dropdown.png | 48x48 | Transparent. Small solid dark-navy (#1B1E5E) downward-pointing triangle with rounded corners, for the difficulty chip. |
| title_line.png | 160x8 | Transparent. Thin horizontal light-lilac line (~3 px tall), fading to transparent at both ends, slightly brighter in the middle. Used left and right of the artist name. |
