"""Tile every PNG in the given folders onto a checkerboard so alpha problems are visible.

Usage: python -P scripts/ui_art_sheet.py <out.png> <folder> [<folder> ...]
Requires: Pillow
"""
import sys
from pathlib import Path

from PIL import Image, ImageDraw

CELL = 256
LABEL = 22


def checker(w, h, s=16):
    im = Image.new("RGB", (w, h), (70, 70, 80))
    d = ImageDraw.Draw(im)
    for y in range(0, h, s):
        for x in range(0, w, s):
            if (x // s + y // s) % 2:
                d.rectangle([x, y, x + s - 1, y + s - 1], fill=(110, 110, 120))
    return im


def main():
    out = Path(sys.argv[1])
    files = [p for f in sys.argv[2:] for p in sorted(Path(f).glob("*.png"))]
    cols = 6
    rows = (len(files) + cols - 1) // cols
    sheet = Image.new("RGB", (cols * CELL, rows * (CELL + LABEL)), (30, 30, 30))
    draw = ImageDraw.Draw(sheet)
    for i, p in enumerate(files):
        im = Image.open(p).convert("RGBA")
        im.thumbnail((CELL - 8, CELL - 8), Image.LANCZOS)
        x, y = (i % cols) * CELL, (i // cols) * (CELL + LABEL)
        bg = checker(CELL, CELL)
        bg.paste(im, ((CELL - im.width) // 2, (CELL - im.height) // 2), im)
        sheet.paste(bg, (x, y + LABEL))
        draw.text((x + 4, y + 4), f"{p.parent.name}/{p.name}", fill=(255, 255, 255))
    out.parent.mkdir(parents=True, exist_ok=True)
    sheet.save(out)
    print(out)


if __name__ == "__main__":
    main()
