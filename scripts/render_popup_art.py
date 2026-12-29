"""Render the popup sprites from the vector art inside the approved demo page.

Run: python -P scripts/render_popup_art.py      Needs: Pillow, Microsoft Edge or Chrome
Source: ArtSource/UI/_Design/popup_demo.html (its script draws every shape as SVG).
Output: Melody Duo/Assets/Art/UI/Popup. 1 demo unit = 3 px = 3 canvas units (360 -> 1080).
Panel and buttons are shortened for 9-slice; their borders are in Assets/Art/UI/ui_sprite_borders.json.
"""
import json
import os
import re
import subprocess
import tempfile

from PIL import Image

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')
DEMO = os.path.join(ROOT, 'ArtSource', 'UI', '_Design', 'popup_demo.html')
ART = os.path.join(ROOT, 'Melody Duo', 'Assets', 'Art', 'UI')
K = 3
BROWSERS = [r'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe',
            r'C:\Program Files\Google\Chrome\Application\chrome.exe']

# name: (JavaScript that returns the SVG, x, y, width, height) in demo units
BTN = "btn(0,0,274,46,'%s','','x')"
PIECES = {
    'msg_panel': ("box('',289,'','',false).replace(/^<g transform=\"[^\"]*\" *>/,'<g>')", 20, -3, 320, 300),
    'wave_purple': ("wave(0,0,1,'#d0a1ff')", -1, -11, 25, 22),
    'wave_cyan': ("wave(0,0,1,'#85edff')", -1, -11, 25, 22),
    'wave_pink': ("wave(0,0,1,'#fface7')", -1, -11, 25, 22),
    'load_dial': ('dialBase(0)', 102, 214, 156, 148),
    'load_ring': ("C(180,282,56,'none',fill('loadColor'),10)+'<g opacity=\".25\">'+C(180,280,56,'none',white,2)+'</g>'", 117, 219, 126, 126),
    'load_cap': ("C(180,226,5,fill('loadColor'))", 174, 220, 12, 12),
    'load_head': ("C(0,0,12,fill('dialLight'))+C(0,0,6,fill('dialDot'))+C(0,0,3.1,'#9580ff')", -13, -13, 26, 26),
    'count_circle': ("C(0,0,51,'#713fba',white,3)", -54, -54, 108, 108),
    'icon_btn_play': ("mark('play',0,0,22,'#194913')", -11, -11, 22, 22),
    'icon_btn_quit': ("mark('quit',0,0,22,'#b83265')", -12, -12, 24, 24),
    'icon_btn_retry': ("mark('restart',0,0,22,'#194913')", -11, -11, 22, 22),
    'icon_btn_film': ("mark('film',0,0,22,'#65340b')", -13, -11, 26, 22),
}
for theme in ('green', 'gold', 'hot', 'violet', 'pale', 'quit'):
    PIECES['btn_msg_' + theme] = (BTN % theme, -1, -1, 276, 52)
for kind in ('sure', 'quit', 'restart', 'retry', 'coins', 'reward', 'ad', 'unlock'):
    PIECES['badge_' + kind] = ("badge('%s')" % kind, -60, -48, 120, 88)

# name: (left/right kept, top kept, bottom kept, middle size after shortening) in px
SLICES = {'msg_panel': (90, 192, 96, 48)}
SLICES.update({n: (54, 54, 66, 36) for n in PIECES if n.startswith('btn_msg_')})


def render():
    script = re.search(r'<script.*?>(.*?)</script>', open(DEMO, encoding='utf-8').read(), re.S)[1]
    script = script[:script.index('const $=id=>')]  # drawing functions only, no page logic
    place, y = {}, 0
    for name, (_, _, _, w, h) in PIECES.items():
        place[name] = y
        y += h * K + 6
    parts = ''.join(
        "s+='<svg style=\"position:absolute;left:0;top:%dpx\" width=\"%d\" height=\"%d\" viewBox=\"%s %s %s %s\">'+(%s)+'</svg>';"
        % (place[n], w * K, h * K, x0, y0, w, h, js) for n, (js, x0, y0, w, h) in PIECES.items())
    page = ('<!DOCTYPE html><meta charset="utf-8"><body style="margin:0;background:transparent"><script>' + script +
            ";let s='<svg width=\"0\" height=\"0\" style=\"position:absolute\">'+defs()+'</svg>';" + parts +
            'document.body.innerHTML=s;</script>')
    browser = next(b for b in BROWSERS if os.path.exists(b))
    with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as tmp:
        html, png = os.path.join(tmp, 'sheet.html'), os.path.join(tmp, 'sheet.png')
        with open(html, 'w', encoding='utf-8') as f:
            f.write(page)
        subprocess.run([browser, '--headless=new', '--disable-gpu', '--hide-scrollbars', '--user-data-dir=' + os.path.join(tmp, 'p'),
                        '--force-device-scale-factor=1', '--default-background-color=00000000', f'--window-size=1000,{y + 200}',
                        '--screenshot=' + png, 'file:///' + html.replace('\\', '/')], check=True, timeout=60, capture_output=True)
        sheet = Image.open(png).convert('RGBA')
        sheet.load()
    return {n: sheet.crop((0, place[n], w * K, place[n] + h * K)) for n, (_, _, _, w, h) in PIECES.items()}


def shorten(im, side, top, bottom, middle):
    """Keep the corners, shrink the parts a 9-slice stretches."""
    w, h = im.size
    out = Image.new('RGBA', (side * 2 + 12, top + middle + bottom))
    for x0, x1, dx in ((0, side, 0), (w // 2 - 6, w // 2 + 6, side), (w - side, w, side + 12)):
        out.paste(im.crop((x0, 0, x1, top)), (dx, 0))
        out.paste(im.crop((x0, top, x1, h - bottom)).resize((x1 - x0, middle), Image.BOX), (dx, top))
        out.paste(im.crop((x0, h - bottom, x1, h)), (dx, top + middle))
    return out


def main():
    borders_file = os.path.join(ART, 'ui_sprite_borders.json')
    borders = json.load(open(borders_file, encoding='utf-8'))
    for name, im in render().items():
        assert im.getbbox(), name + ' is empty'
        if name in SLICES:
            side, top, bottom, middle = SLICES[name]
            im = shorten(im, side, top, bottom, middle)
            path = f'Popup/{name}.png'
            borders['items'] = [i for i in borders['items'] if i['path'] != path]
            borders['items'].append({'path': path, 'l': side, 'r': side, 't': top, 'b': bottom})
        im.save(os.path.join(ART, 'Popup', name + '.png'))
        print(name, im.size)
    with open(borders_file, 'w', encoding='utf-8', newline='\n') as f:
        json.dump(borders, f, indent=4)
        f.write('\n')


if __name__ == '__main__':
    main()
