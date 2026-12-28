"""Draw the Revive popup sprites into Melody Duo/Assets/Art/UI/Revive.

Run: python -P scripts/draw_revive_art.py      Needs: Pillow, numpy
Sizes are canvas units (1080 x 1920), measured on the mock-up Melody-Duo-Revive-B.png (720 px wide, x 1.5).
9-slice borders of btn_continue are in Assets/Art/UI/ui_sprite_borders.json.
"""
import os

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Melody Duo', 'Assets', 'Art', 'UI', 'Revive')
S = 4  # supersampling
K = 1.5  # mock-up px -> canvas units


def rgb(h):
    return np.array([int(h[i:i + 2], 16) for i in (1, 3, 5)], float)


def ramp(t, stops):
    """Colours for t (array 0..1) along [(position, '#rrggbb')]."""
    pos = [p for p, _ in stops]
    cols = np.array([rgb(c) for _, c in stops])
    return np.stack([np.interp(t, pos, cols[:, i]) for i in range(3)], -1)


class Layer:
    def __init__(self, w, h):
        self.w, self.h = w, h
        self.c = np.zeros((h * S, w * S, 3))
        self.a = np.zeros((h * S, w * S))
        self.y, self.x = np.mgrid[0:h * S, 0:w * S] / S + 0.5 / S

    def over(self, mask, colour, alpha=1.0):
        m = np.clip(mask, 0, 1) * alpha
        out = m + self.a * (1 - m)
        safe = np.where(out > 0, out, 1)[..., None]
        self.c = (np.asarray(colour) * m[..., None] + self.c * (self.a * (1 - m))[..., None]) / safe
        self.a = out

    def save(self, name):
        # Shrink with premultiplied alpha, so edges get no dark fringe.
        def shrink(v):
            return v.reshape(self.h, S, self.w, S).mean((1, 3))
        a = shrink(self.a)
        c = np.stack([shrink(self.c[..., i] * self.a) for i in range(3)], -1) / np.where(a > 0, a, 1)[..., None]
        im = np.dstack([c, a * 255]).round().clip(0, 255).astype('uint8')
        os.makedirs(OUT, exist_ok=True)
        Image.fromarray(im, 'RGBA').save(os.path.join(OUT, name))


def edge(d):
    """Signed distance (inside < 0, canvas units) -> coverage."""
    return np.clip(0.5 - d * S, 0, 1)


def rounded(l, x0, y0, x1, y1, r):
    qx = np.abs(l.x - (x0 + x1) / 2) - (x1 - x0) / 2 + r
    qy = np.abs(l.y - (y0 + y1) / 2) - (y1 - y0) / 2 + r
    return np.hypot(np.maximum(qx, 0), np.maximum(qy, 0)) + np.minimum(np.maximum(qx, qy), 0) - r


RING = 400
MID, WIDTH = 112 * K, 20.6 * K  # track centre line and thickness


def ring_base():
    l = Layer(RING, RING)
    dx, dy = l.x - RING / 2, l.y - RING / 2
    r = np.hypot(dx, dy)
    v = l.y / RING
    disc = lambda radius: edge(r - radius * K)
    l.over(disc(131), ramp(v, [(0, '#FFFFFF'), (0.55, '#E9D8FF'), (0.95, '#A98BEF'), (1, '#A98BEF')]))
    l.over(edge(np.abs(r - 128.5 * K) - 1.2 * K), rgb('#FFFFFF'))
    l.over(disc(125), rgb('#3F2A86'))
    l.over(edge(np.abs(r - 123 * K) - 0.5 * K), rgb('#9A7BE6'), 0.8)
    l.over(disc(122.3), ramp(v, [(0, '#3F2783'), (1, '#5A399C')]))
    l.over(disc(101.7), rgb('#351F74'))
    # Orb: diagonal light, blue at the top left, a pink glow low on the right.
    l.over(disc(98.5), ramp(v, [(0, '#C9B8FF'), (0.5, '#7A5BC8'), (0.8, '#B98AE0'), (1, '#E2B0F0')]))
    orb = disc(96.5)
    l.over(orb, ramp((dx * 0.35 + dy) / (200 * K) + 0.5, [(0, '#8C74E6'), (0.45, '#6A40BE'), (1, '#4C2C98')]))
    glow = lambda x, y, size: np.exp(-((dx - x * K) ** 2 + (dy - y * K) ** 2) / (size * K) ** 2)
    l.over(orb * glow(-66, -52, 62), rgb('#7FA0F2'), 0.75)
    l.over(orb * glow(-28, -66, 42), rgb('#A99BF8'), 0.6)
    l.over(orb * glow(38, 88, 42), rgb('#A050B0'), 0.6)
    # Highlight strokes near the top left edge (degrees clockwise from the top).
    ang = np.degrees(np.arctan2(dx, -dy))
    for a0, a1, alpha in ((-48, -17, 0.6), (-11, -7, 0.65)):
        mid, half = (a0 + a1) / 2, (a1 - a0) / 2
        along = np.maximum(np.abs(ang - mid) - half, 0) * np.pi / 180 * r
        l.over(edge(np.hypot(along, r - 87 * K) - 2 * K), rgb('#DAD6FF'), alpha)
    l.save('ring_base.png')


def ring_fill():
    """Full coloured ring; Unity shows part of it (Image type Filled, Radial 360, from the top, clockwise)."""
    l = Layer(RING, RING)
    dx, dy = l.x - RING / 2, l.y - RING / 2
    t = (np.degrees(np.arctan2(dx, -dy)) % 360) / 360
    colours = ramp(t, [(0, '#43D5FF'), (0.015, '#4ECFFF'), (0.07, '#73A2FF'), (0.125, '#9D7EFC'), (0.18, '#CB74EB'), (0.24, '#F26BDA'),
                       (0.31, '#FB64C0'), (0.4, '#FC63BA'), (0.46, '#F768D6'), (0.51, '#DD70E4'), (0.57, '#B479F4'),
                       (0.625, '#878EFF'), (0.68, '#5EB7FF'), (0.74, '#43D5FF'), (0.8, '#4CE0FF'), (1, '#43D5FF')])
    l.over(edge(np.abs(np.hypot(dx, dy) - MID) - WIDTH / 2), colours)
    l.save('ring_fill.png')


def dot(name, diameter, colour):
    l = Layer(40, 40)
    l.over(edge(np.hypot(l.x - 20, l.y - 20) - diameter / 2), rgb(colour))
    l.save(name)


def button():
    """9-slice: gold rim with a lip below, light inner line, warm yellow face."""
    w, h, r = 200, 160, 42
    l = Layer(w, h)
    l.over(edge(rounded(l, 1, 1, w - 1, h - 1, r)), ramp(l.y / h, [(0, '#C9851B'), (0.85, '#C9780C'), (1, '#B96A08')]))
    l.over(edge(rounded(l, 4, 4, w - 4, h - 5, r - 3)), rgb('#E69316'))
    l.over(edge(rounded(l, 4, 4, w - 4, h - 16, r - 3)), rgb('#FFF0AE'))
    l.over(edge(rounded(l, 8.5, 8.5, w - 8.5, h - 21, r - 7)), ramp((l.y - 8) / (h - 29), [(0, '#FFE26C'), (0.5, '#FFD452'), (1, '#FFC43A')]))
    l.save('btn_continue.png')


def icon():
    """Film frame with a play mark, brown line art."""
    w, h, ink = 76, 60, rgb('#65340B')
    l = Layer(w, h)
    l.over(edge(np.abs(rounded(l, 5, 5, w - 5, h - 5, 9)) - 3), ink)
    for x in (16, w - 16):
        for y in (19.5, h - 19.5):
            l.over(edge(rounded(l, x - 2.4, y - 4, x + 2.4, y + 4, 2.4)), ink)
    im = Image.new('L', (w * S, h * S), 0)
    ImageDraw.Draw(im).polygon([(int(x * S), int(y * S)) for x, y in ((31, 20), (31, 40), (48, 30))], fill=255)
    # Blur + threshold rounds the corners of the triangle.
    tri = np.asarray(im.filter(ImageFilter.GaussianBlur(1.4 * S)), float) / 255
    l.over(np.clip((tri - 0.4) * 8, 0, 1), ink)
    l.save('icon_watch_ad.png')


if __name__ == '__main__':
    ring_base()
    ring_fill()
    dot('ring_head.png', 24 * K, '#FFFFFF')
    dot('ring_cap.png', WIDTH, '#43D5FF')
    button()
    icon()
