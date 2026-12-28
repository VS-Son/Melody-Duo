"""Turn a one-piece hold strip into cap + seamless middle + cap, so Unity can repeat the middle instead of stretching it.

Usage: python -P scripts/make_hold_tile.py <Hold750.png> <output.png> <min tile px> <max tile px>
Needs: pillow, numpy. The source file is never changed.
"""
import sys
import numpy as np
from PIL import Image

CAP = 44      # sprite border, top and bottom
BLEND = 28    # rows cross-faded where the pattern meets itself


def flatten(a):
    """Remove the slow top-to-bottom brightness change of the middle (it would show as bands), fading out into the caps."""
    h = len(a)
    y = np.arange(h)
    inner = a[:, 12:-12, :3].mean(1)
    coef = [np.polyfit(y[CAP:-CAP], inner[CAP:-CAP, c], 2) for c in range(3)]
    trend = np.stack([np.polyval(k, y) for k in coef], 1)
    offset = trend[CAP:-CAP].mean(0) - trend
    fade = np.clip(np.minimum(y, h - 1 - y) / CAP, 0, 1)[:, None]
    out = a.copy()
    out[:, :, :3] = np.clip(a[:, :, :3] + (offset * fade)[:, None], 0, 255)
    return out


def best_cut(a, low, high):
    """Start and length whose two ends look most alike."""
    h, best = len(a), None
    for length in range(low, high + 1):
        for start in range(CAP, h - CAP * 2 - length + 1, 2):
            d = np.abs(a[start:start + BLEND] - a[start + length:start + length + BLEND]).mean()
            if best is None or d < best[0]:
                best = (d, start, length)
    return best


def make(source, low, high):
    a = flatten(np.asarray(Image.open(source).convert('RGBA')).astype(float))
    diff, s, n = best_cut(a, low, high)
    tile = a[s:s + n].copy()
    t = np.linspace(0, 1, BLEND)
    t = (t * t * (3 - 2 * t))[:, None, None]
    tile[:BLEND] = a[s + n:s + n + BLEND] * (1 - t) + tile[:BLEND] * t
    # Caps: near the middle they take over the pattern that really comes before / after the tile.
    w = np.clip((np.arange(CAP) - 16) / (CAP - 17), 0, 1)
    w = (w * w * (3 - 2 * w))[:, None, None]
    top = a[:CAP] * (1 - w) + a[s + n - CAP:s + n] * w
    # At the wrap the pattern continues with tile[0:], which is what follows the last tile row.
    bottom = a[-CAP:] * (1 - w[::-1]) + tile[:CAP] * w[::-1]
    return np.concatenate([top, tile, bottom]).round().astype('uint8'), (round(diff, 1), s, n)


if __name__ == '__main__':
    image, info = make(sys.argv[1], int(sys.argv[3]), int(sys.argv[4]))
    Image.fromarray(image).save(sys.argv[2])
    print(sys.argv[2], 'size', image.shape[1], 'x', image.shape[0], 'cut (difference, start, length):', info)
