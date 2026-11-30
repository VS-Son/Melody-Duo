"""Combine Temp/UIPreview/<Screen>__<Device>.png into one contact sheet per screen.

Usage: python -P scripts/ui_preview_sheet.py [preview_dir] [out_dir]
Requires: Pillow
"""
import sys
from collections import defaultdict
from pathlib import Path

from PIL import Image, ImageDraw

REPO = Path(__file__).resolve().parent.parent
SRC = Path(sys.argv[1]) if len(sys.argv) > 1 else REPO / "Melody Duo" / "Temp" / "UIPreview"
OUT = Path(sys.argv[2]) if len(sys.argv) > 2 else SRC / "sheets"
CELL_H = 900  # every device is scaled to this height so aspect ratios are comparable


def main() -> None:
    groups = defaultdict(list)
    for p in sorted(SRC.glob("*__*.png")):
        screen, device = p.stem.split("__", 1)
        groups[screen].append((device, p))

    OUT.mkdir(parents=True, exist_ok=True)
    for screen, items in groups.items():
        cells = []
        for device, path in items:
            im = Image.open(path).convert("RGB")
            w = round(im.width * CELL_H / im.height)
            cells.append((device, im.resize((w, CELL_H), Image.LANCZOS)))
        gap, label_h = 24, 40
        width = sum(c.width for _, c in cells) + gap * (len(cells) + 1)
        sheet = Image.new("RGB", (width, CELL_H + label_h + gap * 2), (40, 40, 40))
        draw = ImageDraw.Draw(sheet)
        x = gap
        for device, cell in cells:
            sheet.paste(cell, (x, gap + label_h))
            draw.text((x, gap + 8), device, fill=(255, 255, 255))
            x += cell.width + gap
        out = OUT / f"{screen}.png"
        sheet.save(out)
        print(out)


if __name__ == "__main__":
    main()
