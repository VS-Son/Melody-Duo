# Batch 13 — Result screen v2, win state ("Song Complete!")

Style reference: `ArtSource/UI/_Design/result_win_v2.png` (941x1672; Unity canvas is 1080x1920, scale x1.148).
Output folder: `ArtSource/UI/Result/` (keep every other file there untouched; UPDATE manifest.json instead of replacing it). All files below are NEW names: do not overwrite anything.

Already available, do NOT generate: song cover and its frame, "Normal" chip, coin pill, coin icon, yellow pill button, purple outline pill button, retry/next glyphs, sparkles. All text ("Song Complete!", "YOUR SCORE", score, "NEW RECORD", "+150", button labels) is TextMeshPro.

## Global rules
- One element per PNG, RGBA, **real** alpha transparency (the background is the exception: fully opaque).
- **Exact pixel size** as listed. Element centred, small transparent padding (4-8 px).
- **No text and no numbers** in any image.
- Do NOT touch any other file or folder.

## Result/
| File | Size (px) | Description |
|---|---|---|
| bg_result_win.png | 1080x1920 | Opaque. Calm deep-violet background exactly like the design: dark violet (#3A1670 to #2A0F5A) with a soft lighter purple radial glow at the top centre, a few faint soft clouds near the bottom left and right, and a dark violet city skyline with small warm lit windows and a small arched bridge on the left along the very bottom (skyline from ~88% to 100% height), a warm yellow-orange setting sun half-hidden behind the skyline at the bottom centre with a short reflection. Everything above the skyline is plain and calm (lots of empty space for UI). NO stars, NO sparkles, NO UI, NO text. |
| result_star_gold.png | 160x160 | Big result star exactly like the design: chunky 5-point star with softly rounded tips, smooth glossy golden-yellow (#FFD23A, lighter top-left highlight, slightly deeper amber at the bottom), no dark outline, soft subtle shadow. |
| ribbon_new_record.png | 500x80 | "NEW RECORD" banner exactly like the design: flat bright yellow-gold (#FFD54A) horizontal band, with V-notched (swallow-tail) cut-outs on both the left and right ends, very slight lighter top edge. Plain middle for the label. |
