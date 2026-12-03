# Batch 06 — Gameplay v2 (free-falling notes, thumb pads, dusk lake stage)

Style reference: `ArtSource/UI/_Design/gameplay_v2.png` (941x1672; sizes below are already scaled x1.148 to the 1080x1920 canvas).
Output folder: `ArtSource/UI/Gameplay/` (add the new files; keep every existing file there untouched, and UPDATE manifest.json instead of replacing it).

Already available, do NOT generate: background lake scene, podium/steps, cherry blossoms, thumb pads, note tiles, pause button, song cover, progress bar, stars, white music notes, sparkles.

## Global rules
- One element per PNG, RGBA, **real** alpha transparency.
- **Exact pixel size** as listed. Element centred, small transparent padding (4-8 px), the element should fill ~90% of the canvas.
- **No text and no numbers** in any image (score is TextMeshPro in Unity).
- Do NOT touch any other file or folder.

## Gameplay/
| File | Size (px) | Description |
|---|---|---|
| hud_panel.png | 650x136 | Top HUD panel: wide rounded-rectangle (radius ~30) of frosted translucent violet glass, glowing lilac neon border with soft outer glow. Empty inside (a song cover thumbnail and the progress bar are placed on it in Unity). 9-slice friendly: plain edges between the corners. |
| score_pill.png | 230x72 | Score capsule: fully rounded pill, dark translucent violet fill, thin bright lilac neon outline with soft glow. Empty inside. 9-slice friendly. |
| speaker.png | 150x270 | Stage loudspeaker cabinet seen from the front-left, standing at the LEFT edge of the screen and angled toward the centre: dark purple box, two round woofers (small top, big bottom) with lilac rims, a glowing pink neon strip along its base. Its left side may be cut by the image edge. (The right speaker is the same image mirrored in Unity.) |
| hit_splash.png | 240x160 | Hit effect: bright golden-white liquid splash bursting UPWARD from a flat bottom centre, curved droplets flying left and right, small glowing sparkles, warm light core at the bottom centre. Transparent background, additive-looking glow. |
