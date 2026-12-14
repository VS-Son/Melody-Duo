# Batch 11 — Action Phase v2 (new background, flat 3D pads, tap lines)

Style reference: `ArtSource/UI/_Design/action_phase_v2.png` (941x1672; Unity canvas is 1080x1920, scale x1.148).
Output folder: `ArtSource/UI/ActionPhase/` (keep every other file there untouched; UPDATE manifest.json instead of replacing it). All files below are NEW names: do not overwrite anything.

Already available, do NOT generate: song card, booster panel/tiles/badges, lilac square buttons and their icons, hand pointer, sakura branches, stage steps (podium), sparkles, music notes, pause button, coin pill. All labels ("Hold & Drag to Play", "Use both thumbs") are TextMeshPro.

## Global rules
- One element per PNG, RGBA, **real** alpha transparency (the background is the exception: fully opaque).
- **Exact pixel size** as listed. Element centred, small transparent padding (4-8 px).
- **No text and no numbers** in any image.
- Do NOT touch any other file or folder.

## ActionPhase/
| File | Size (px) | Description |
|---|---|---|
| bg_stage_v2.png | 1080x1920 | Opaque. Same scene as the design behind the UI: violet dusk sky, soft pink-violet clouds at the left and right edges around 45-55% height and a few small white birds, a city skyline with small lit windows and a small arched bridge at the far left sitting on the horizon, warm lamp dots along the shore, big soft yellow setting sun half behind the skyline in the centre. **Horizon (water line) at 68% of the height (y ~1305)**, marked by a thin bright lilac light line across the full width. Calm lake below with sun reflection, fading to violet towards the bottom. NO podium/steps, NO cherry blossoms, NO UI, NO text. This background is shared by Action Phase and Gameplay. |
| pad_blue_v2.png | 240x140 | Thumb pad exactly like the design (left): a thick, rounded, pill-shaped 3D slab seen slightly from above, glossy bright cyan (#3FD8FF) top face with a recessed lighter oval in the middle, darker blue side band, white-cyan rim light, soft cyan outer glow. Flat and wide (about 2:1 for the top face). |
| pad_pink_v2.png | 240x140 | Same pad, hot pink / magenta (#FF4FB8) version. Identical shape and lighting. |
| tap_lines.png | 96x96 | Three short white rounded strokes radiating up-left from the bottom-right corner (like the "tap" motion marks above each pad in the design: one vertical-ish, one diagonal, one more horizontal), soft white glow. It is mirrored in Unity for the right side and around "PERFECT". |
