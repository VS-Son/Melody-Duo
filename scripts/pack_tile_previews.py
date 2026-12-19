"""Pack the tile frames of a TileLab-UI package into sheets for the upgrade popup.

Run: python -P scripts/pack_tile_previews.py <TileLab folder> <manifest output>      Needs: Pillow, numpy
Writes Assets/TileIdle/<Skin>_L<n>/<Skin>_L<n>_Preview_<i>.png and a manifest used to slice them in Unity:
  S|set|sheet|sprite|x|y (from bottom)|w|h
  P|set|fps|px per 224-px unit|anchor x|anchor y (from bottom, in the trimmed frame)|sprite,offset;...|frame:label;...
"""
import csv
import math
import os
import sys

import numpy as np
from PIL import Image

SRC, MANIFEST = sys.argv[1:3]
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')
OUT = os.path.join(ROOT, 'Melody Duo', 'Assets', 'TileIdle')
FPS = 30
MAX_SIZE = 2048
PAD = 2

clips = {}
for r in csv.DictReader(open(os.path.join(SRC, 'FrameMap.csv'), encoding='utf-8-sig')):
    clips.setdefault(r['Tile'], {}).setdefault(r['Clip'], (float(r['FPS']), []))[1].append(r['PNG'])

cache = {}


def load(png):
    if png not in cache:
        cache[png] = Image.open(os.path.join(SRC, png)).convert('RGBA')
    return cache[png]


def rim(png):
    """Height of the tile's outer top edge at its centre, sub-pixel."""
    a = np.asarray(load(png), float)
    h, w = a.shape[:2]
    al = a[:, w // 2 - 40:w // 2 + 40, 3].mean(1)
    return float(np.interp(200, al[:h // 2], np.arange(h // 2)))


def build(name):
    cache.clear()
    c = clips[name]
    scale = load(c['Idle'][1][0]).width / 224
    fps_idle, idle = c['Idle']
    offset = {}
    if name.startswith(('Fire', 'Ice')):  # the only skins that bob
        t = np.array([rim(p) for p in idle])
        f = np.fft.rfft(t - t.mean())
        f[4:] = 0
        for i, v in enumerate(np.fft.irfft(f, len(t)) + t.mean() - rim(c['Single'][1][-1])):
            offset[i] = v / scale

    seq, labels = [], []

    def play(clip, seconds=None, label=None):
        fps, frames = c[clip]
        n = round((seconds or len(frames) / fps) * FPS)
        if not labels or labels[-1][1] != label:
            labels.append((len(seq), label))
        for i in range(n):
            # Idle keeps one clock through the sequence so it ends where the next loop starts.
            t = (len(seq) if clip == 'Idle' else i) / FPS
            k = int(t * fps + 1e-6) % len(frames)
            seq.append((frames[k], offset.get(k, 0.) if clip == 'Idle' else 0.))

    play('Idle', 1.3, 'Idle')
    play('Single', label='Tap')
    play('Idle', .4, 'Idle')
    play('HoldStart', label='Hold')
    play('HoldLoop', label='Hold')
    play('HoldEnd', label='Hold')
    play('Idle', .8, 'Idle')

    uniq = list(dict.fromkeys(p for p, _ in seq))
    m = np.max([np.asarray(load(p))[..., 3] for p in uniq], 0) > 4
    ys, xs = np.where(m.any(1))[0], np.where(m.any(0))[0]
    H, W = m.shape
    x0, x1, y0, y1 = max(0, xs[0] - 1), min(W, xs[-1] + 2), max(0, ys[0] - 1), min(H, ys[-1] + 2)
    w, h = int(x1 - x0), int(y1 - y0)
    cols, rows = MAX_SIZE // (w + 2 * PAD), MAX_SIZE // (h + 2 * PAD)
    lines, names, size = [], {}, 0
    os.makedirs(os.path.join(OUT, name), exist_ok=True)
    for b in range(0, len(uniq), cols * rows):
        part = uniq[b:b + cols * rows]
        sheet = Image.new('RGBA', (min(cols, len(part)) * (w + 2 * PAD), math.ceil(len(part) / cols) * (h + 2 * PAD)))
        fn = f'{name}_Preview_{b // (cols * rows)}.png'
        for j, p in enumerate(part):
            x, y = (j % cols) * (w + 2 * PAD) + PAD, (j // cols) * (h + 2 * PAD) + PAD
            sheet.paste(load(p).crop((x0, y0, x1, y1)), (x, y))
            names[p] = f'{name}_Preview_{b + j:03d}'
            lines.append(f'S|{name}|{fn}|{names[p]}|{x}|{sheet.height - y - h}|{w}|{h}')
        sheet.save(os.path.join(OUT, name, fn), optimize=True)
        size += math.ceil(sheet.width / 6) * math.ceil(sheet.height / 6) * 16 / 1e6
    # Anchor: centred, 72 units above the bottom of the full frame.
    ax, ay = W / 2 - x0, 72 * scale - (H - y1)
    lines.append(f'P|{name}|{FPS}|{scale}|{ax}|{ay}|' + ';'.join(f'{names[p]},{o:.3f}' for p, o in seq) + '|' + ';'.join(f'{i}:{l}' for i, l in labels))
    print(f'{name}: {len(seq) / FPS:.1f} s, {len(uniq)} frames {w}x{h} of {W}x{H}, ASTC 6x6 {size:.1f} MB')
    return lines, size


if __name__ == '__main__':
    out, total = [], 0
    for s in ('Fire', 'Ice', 'Galaxy', 'BlackHole'):
        for level in (1, 2, 3):
            lines, size = build(f'{s}_L{level}')
            out += lines
            total += size
    open(MANIFEST, 'w').write('\n'.join(out))
    print(f'total {total:.1f} MB')
