# Batch 10 — Bottom nav: add a Home tab in the middle

Style reference: `ArtSource/UI/_Design/bottom_nav_v3.png` (1672x941), the current approved bar with 4 tabs (Shop, Event, Reward, Rank).
The bar gets a 5th tab, **Home**, placed in the MIDDLE: Shop, Event, **Home**, Reward, Rank.

Output folders:
- `ArtSource/UI/Home/`: keep every other file there untouched; UPDATE manifest.json instead of replacing it.
- `ArtSource/UI/_Design/`: only write the mockup file listed below; do NOT create a manifest.json there.

Already available, do NOT generate: bar background (`nav_bar_bg`), selected-tab highlight panel (`nav_tab_selected`), divider line, the 4 existing tab icons, labels (TextMeshPro).

## Global rules
- One element per PNG, RGBA, **real** alpha transparency (the mockup is the exception: full opaque image).
- **Exact pixel size** as listed. Icons: centred, ~6 px transparent padding, the icon fills the rest.
- **No text** in any element image (the mockup MAY show the tab labels, as in the reference).
- Do NOT touch any other file or folder.

## Home/
| File | Size (px) | Description |
|---|---|---|
| nav_icon_home.png | 160x160 | Home icon in exactly the same family as the 4 existing nav icons (glossy, chunky, soft 3D, same lighting from top-left, same outline weight, same saturation). A small cosy house: glossy pink-magenta roof (like the gift box pink), white walls, a round warm-yellow window or door with a small glossy yellow music note on it (ties to the rhythm-game theme). Front view, slightly from above, like the shop icon. No ground, no trees, no extra items. |

## _Design/
| File | Size (px) | Description |
|---|---|---|
| bottom_nav_v4_draft.png | 1672x941 | Full mockup of the new bar for review, same composition, background, clouds and bar style as the reference. 5 equal-width tabs with thin dividers: Shop, Event, Home, Reward, Rank, each icon with its white bold label under it. The **Home tab is the selected one** (bright violet glowing highlight panel, slightly overlapping the bottom edge, exactly like Reward in the reference); every other tab is unselected. Use the new Home icon above for the Home tab and keep the other 4 icons looking like the reference. |
