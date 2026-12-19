"""Draw the tile upgrade popup sprites (flat vector shapes) into ArtSource/UI/Popup.

Run: python -P scripts/draw_popup_art.py      Needs: Pillow, numpy
Sizes, colours and 9-slice borders follow ArtSource/UI/_Specs/batch18_popup_upgrade.md.
"""
import math
import os

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'ArtSource', 'UI', 'Popup')
S = 4  # supersampling


def rgb(h):
    return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5))


class Canvas:
    def __init__(self, w, h):
        self.w, self.h = w, h
        self.im = Image.new('RGBA', (w * S, h * S), (0, 0, 0, 0))

    def mask(self, box, radii):
        """Rounded rectangle mask; radii = one value or (top, bottom)."""
        top, bottom = radii if isinstance(radii, tuple) else (radii, radii)
        x0, y0, x1, y1 = [v * S for v in box]
        m = Image.new('L', self.im.size, 0)
        d = ImageDraw.Draw(m)
        mid = (y0 + y1) / 2
        for r, ya, yb, clip in ((top, y0, y1, (0, mid)), (bottom, y0, y1, (mid, self.h * S))):
            part = Image.new('L', self.im.size, 0)
            ImageDraw.Draw(part).rounded_rectangle((x0, ya, x1 - 1, yb - 1), r * S, fill=255)
            region = (0, int(clip[0]), self.w * S, int(clip[1]))
            m.paste(part.crop(region), region[:2])
        return m

    def fill(self, mask, stops, alpha=1.0, y0=0, y1=None):
        """Composite a vertical gradient; stops = [(0..1, '#rrggbb')] between y0 and y1."""
        y1 = self.h if y1 is None else y1
        t = np.clip((np.arange(self.h * S) / S - y0) / max(1e-6, y1 - y0), 0, 1)
        col = np.stack([np.interp(t, [s[0] for s in stops], [rgb(s[1])[c] for s in stops]) for c in range(3)], 1)
        layer = np.repeat(col[:, None], self.w * S, 1).round().astype(np.uint8)
        layer = Image.fromarray(layer, 'RGB').convert('RGBA')
        layer.putalpha(mask.point(lambda v: int(v * alpha + .5)))
        self.im.alpha_composite(layer)

    def rrect(self, box, radii, stops, alpha=1.0):
        if isinstance(stops, str):
            stops = [(0, stops)]
        self.fill(self.mask(box, radii), stops, alpha, box[1], box[3])

    def stroke(self, points, width, color, alpha=1.0):
        m = Image.new('L', self.im.size, 0)
        d = ImageDraw.Draw(m)
        pts = [(x * S, y * S) for x, y in points]
        r = width * S / 2
        d.line(pts, fill=255, width=int(width * S), joint='curve')
        for x, y in pts:
            d.ellipse((x - r, y - r, x + r, y + r), fill=255)
        self.fill(m, [(0, color)], alpha)

    def gloss(self, cx, cy, length, thick, angle):
        m = Image.new('L', self.im.size, 0)
        ImageDraw.Draw(m).ellipse([v * S for v in (cx - length / 2, cy - thick / 2, cx + length / 2, cy + thick / 2)], fill=255)
        self.fill(m.rotate(angle, Image.BICUBIC, center=(cx * S, cy * S)), [(0, '#FFFFFF')], .75)

    def save(self, name):
        a = np.asarray(self.im, np.float64)
        al = a[..., 3:] / 255
        pm = np.concatenate([a[..., :3] * al, a[..., 3:]], 2)  # premultiply so edges keep their colour
        pm = pm.reshape(self.h, S, self.w, S, 4).mean((1, 3))
        al = pm[..., 3:] / 255
        rgb_ = np.where(al > 0, pm[..., :3] / np.maximum(al, 1e-6), 0)
        out = np.concatenate([rgb_, pm[..., 3:]], 2).round().clip(0, 255).astype(np.uint8)
        Image.fromarray(out, 'RGBA').save(os.path.join(OUT, name), optimize=True)


def panel():
    c = Canvas(320, 640)
    c.rrect((0, 0, 320, 640), 76, '#A463F5')
    c.rrect((10, 10, 310, 630), 66, '#FFFFFF')
    c.rrect((15, 15, 305, 625), 61, [(0, '#F6EDFC'), (.16, '#F6EDFC'), (1, '#DDBBFD')])
    c.save('popup_panel.png')


def header():
    c = Canvas(320, 200)
    c.rrect((0, 0, 320, 200), (64, 44), '#B57BF2')
    c.rrect((0, 0, 320, 192), (64, 40), '#FFFFFF')
    c.rrect((4, 4, 316, 188), (60, 36), [(0, '#BC74FF'), (.65, '#7F1FE0'), (1, '#6A1FCB')])
    c.save('popup_header.png')


def close():
    c = Canvas(124, 132)
    c.rrect((0, 8, 124, 132), 36, '#8E1050')
    c.rrect((0, 0, 124, 124), 36, '#FFFFFF')
    c.rrect((5, 5, 119, 119), 31, [(0, '#FF9DC4'), (.5, '#FB4B98'), (1, '#E0157A')])
    for dx in (1, -1):
        c.stroke([(62 - 16 * dx, 46), (62 + 16 * dx, 78)], 13, '#FFFFFF')
    c.save('btn_close_pink.png')


def preview():
    c = Canvas(320, 320)
    c.rrect((0, 0, 320, 320), 44, '#FFFFFF')
    c.rrect((6, 6, 314, 314), 38, '#4B34A8')
    c.rrect((11, 11, 309, 309), 33, [(0, '#2C1477'), (.45, '#2E1F93'), (1, '#3527A0')])
    c.save('preview_frame.png')

    y, x = np.mgrid[0:460, 0:800]
    d = np.sqrt(((x + .5 - 400) / 400) ** 2 + ((y + .5 - 230) / 230) ** 2)
    t = np.clip(1 - d, 0, 1)
    a = np.zeros((460, 800, 4))
    a[..., :3] = rgb('#2F6FD0')
    a[..., 3] = 255 * .75 * t * t * (3 - 2 * t)
    a[..., 3] += np.random.default_rng(1).uniform(-.5, .5, t.shape) * (t > 0)  # dither: avoids banding
    Image.fromarray(a.clip(0, 255).round().astype(np.uint8), 'RGBA').save(os.path.join(OUT, 'preview_glow.png'), optimize=True)

    c = Canvas(632, 72)
    for inset, color, alpha in ((1, '#7FD3F7', .8), (3, '#3F97DC', .0)):
        m = Image.new('L', c.im.size, 0)
        d = ImageDraw.Draw(m)
        d.ellipse([v * S for v in (inset, inset, 632 - inset, 72 - inset)], fill=255)
        if inset == 1:
            d.ellipse([v * S for v in (3, 3, 629, 69)], fill=0)
            c.fill(m, [(0, color)], alpha)
        else:
            c.fill(m, [(0, '#3F8FE0'), (1, '#58B4EE')], .42)
    c.save('preview_platform.png')


def levels():
    c = Canvas(284, 190)
    c.rrect((0, 0, 284, 190), 50, '#9A2BE8')
    c.rrect((6, 14, 278, 184), 44, '#4A1399')
    c.rrect((6, 6, 278, 176), 44, '#FFFFFF')
    c.rrect((10, 10, 274, 172), 40, [(0, '#C07CFF'), (.5, '#9440EE'), (1, '#7420D6')])
    c.save('level_btn_on.png')
    for name, edge, fill in (('level_btn_off.png', '#B98BEF', ('#FFFFFF', '#F3EAFD')),
                             ('level_btn_locked.png', '#B5A9CB', ('#E4DDF0', '#CFC6DE'))):
        c = Canvas(272, 180)
        c.rrect((0, 0, 272, 180), 44, edge)
        c.rrect((4, 4, 268, 168), 40, [(0, fill[0]), (1, fill[1])])
        c.save(name)

    c = Canvas(76, 76)
    c.rrect((1, 1, 75, 75), 37, '#FFFFFF')
    c.rrect((5, 5, 71, 71), 33, [(0, '#86EC4A'), (1, '#43C21E')])
    c.stroke([(24, 39), (34, 50), (53, 27)], 8, '#FFFFFF')
    c.save('badge_check.png')


def upgrade():
    for name, edge, rim, stops in (
            ('btn_upgrade.png', '#D97410', '#FFF3A6', [(0, '#FFF07A'), (.5, '#FFC90F'), (1, '#FFA90A')]),
            ('btn_upgrade_off.png', '#A06BD6', '#F8F0FF', [(0, '#EBDCFC'), (.5, '#D6B6F7'), (1, '#C79CF2')])):
        c = Canvas(320, 180)
        c.rrect((0, 10, 320, 180), 50, edge)
        c.rrect((0, 0, 320, 166), 50, rim)
        c.rrect((3, 3, 317, 163), 47, stops)
        c.gloss(60, 23, 52, 12, 12)
        c.save(name)


def replay():
    c = Canvas(82, 82)
    c.rrect((1, 1, 81, 81), 40, '#C9BDF5', .75)
    inner = c.mask((4, 4, 78, 78), 37)
    c.im.paste((0, 0, 0, 0), (0, 0), inner)
    c.fill(inner, [(0, '#8E7BE0')], .35)
    # Counter-clockwise arc that starts at the upper left, where the arrow head is.
    c.stroke([(41 + 18 * math.cos(math.radians(a)), 43 + 18 * math.sin(math.radians(a))) for a in range(-130, 151, 4)], 5.5, '#FFFFFF')
    c.stroke([(24, 20), (25, 33), (38, 32)], 5.5, '#FFFFFF')
    c.save('icon_replay.png')


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    for draw in (panel, header, close, preview, levels, upgrade, replay):
        draw()
    print('\n'.join(sorted(os.listdir(OUT))))
