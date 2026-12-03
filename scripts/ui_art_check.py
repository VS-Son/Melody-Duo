"""Check (and optionally clean) UI images produced by Codex against a spec file.

Usage:
  python -P scripts/ui_art_check.py ArtSource/UI/_Specs/batch01_common.md          # report only
  python -P scripts/ui_art_check.py ArtSource/UI/_Specs/batch01_common.md --fix    # also clean split errors
  python -P scripts/ui_art_check.py <spec> --fix --only=a.png,b.png                 # limit to some files
  (glow art - lanes, targets, light rays - is meant to have faint alpha: do not --fix it blindly)

Classification:
  REGEN  -> wrong size / missing / fake (checkerboard) background: ask Codex to regenerate.
  FIXED  -> split errors cleaned by this script (stray fragments, faint haze).
  WARN   -> needs a human/Claude look (element touches the edge, 9-slice middle not uniform).
  OK

Requires: Pillow, numpy, scipy
"""
import json
import re
import sys
from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage

REPO = Path(__file__).resolve().parent.parent
ALPHA_ON = 24          # alpha above this counts as "part of the element"
HAZE_MAX = 24          # faint pixels at or below this alpha far from the element are haze
NOISE_FRACTION = 0.004 # components smaller than this share of the main element are stray fragments


def parse_spec(spec: Path):
    text = spec.read_text(encoding="utf-8")
    folders = re.findall(r"`(ArtSource/UI/[^`]+/)`", text.split("## ")[0] + text)
    folders = [f for f in dict.fromkeys(folders) if "_Design" not in f and "_Specs" not in f]
    rows = []
    for line in text.splitlines():
        m = re.match(r"\|\s*([\w\-]+\.png)\s*\|\s*(\d+)x(\d+)\s*\|\s*(.*?)\s*\|(?:\s*([^|]*)\|)?", line)
        if not m:
            continue
        name, w, h, desc, border = m.group(1), int(m.group(2)), int(m.group(3)), m.group(4), (m.group(5) or "").strip()
        b = [int(x) for x in border.split(",")] if re.fullmatch(r"\d+,\d+,\d+,\d+", border) else None
        rows.append({"file": name, "w": w, "h": h, "opaque": desc.lower().startswith("opaque"), "border": b})
    return folders, rows


def find_file(folders, name):
    for f in folders:
        p = REPO / f / name
        if p.exists():
            return p
    return None


def looks_like_checkerboard(rgb: np.ndarray) -> bool:
    """Fake transparency: two alternating light greys in the corners."""
    corner = rgb[:32, :32].reshape(-1, 3).astype(int)
    grey = np.abs(corner.max(1) - corner.min(1)) < 10
    if grey.mean() < 0.95:
        return False
    levels = np.unique((corner[:, 0] // 8) * 8)
    return 2 <= len(levels) <= 4 and corner[:, 0].min() > 150


def check(path: Path, spec: dict, fix: bool):
    issues, fixes = [], []
    im = Image.open(path)
    if im.size != (spec["w"], spec["h"]):
        issues.append(("REGEN", f"size {im.width}x{im.height}, expected {spec['w']}x{spec['h']}"))
    if spec["opaque"]:
        return issues, fixes

    if im.mode != "RGBA":
        im = im.convert("RGBA")
    arr = np.array(im)
    alpha = arr[..., 3]
    if alpha.min() == 255:
        issues.append(("REGEN", "no transparency" + (" (checkerboard background)" if looks_like_checkerboard(arr[..., :3]) else "")))
        return issues, fixes

    mask = alpha > ALPHA_ON
    labels, n = ndimage.label(mask)
    if n == 0:
        issues.append(("REGEN", "image is empty"))
        return issues, fixes
    sizes = ndimage.sum(mask, labels, range(1, n + 1))
    main = sizes.max()
    small = [i + 1 for i, s in enumerate(sizes) if s < main * NOISE_FRACTION]

    # Haze: faint pixels farther than 6 px from any solid pixel.
    near = ndimage.binary_dilation(mask, iterations=6)
    haze = (alpha > 0) & (alpha <= HAZE_MAX) & ~near

    if small or haze.any():
        msg = f"{len(small)} stray fragment(s), {int(haze.sum())} haze px"
        if fix:
            clean = arr.copy()
            for i in small:
                clean[labels == i, 3] = 0
            clean[haze, 3] = 0
            Image.fromarray(clean, "RGBA").save(path)
            fixes.append(("FIXED", msg))
            alpha = clean[..., 3]
            mask = alpha > ALPHA_ON
        else:
            issues.append(("FIX", msg))

    edge = np.concatenate([mask[0], mask[-1], mask[:, 0], mask[:, -1]])
    if edge.any():
        issues.append(("WARN", f"element touches the image edge ({int(edge.sum())} px) - may be clipped"))

    b = spec["border"]
    if b and im.size == (spec["w"], spec["h"]):
        l, r, t, btm = b
        mid = arr[t:spec["h"] - btm, l:spec["w"] - r].astype(float)
        if mid.size and mid.shape[1] > 2:
            spread = np.abs(mid - mid.mean(axis=1, keepdims=True)).mean()
            if spread > 12:
                issues.append(("WARN", f"9-slice middle not uniform across width (avg diff {spread:.1f})"))
    return issues, fixes


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        sys.exit(1)
    spec_path = Path(sys.argv[1])
    if not spec_path.is_absolute():
        spec_path = REPO / spec_path
    fix = "--fix" in sys.argv
    only = next((a.split("=", 1)[1].split(",") for a in sys.argv if a.startswith("--only=")), None)
    folders, rows = parse_spec(spec_path)
    if only:
        rows = [r for r in rows if r["file"] in only]

    report, regen = [], []
    for row in rows:
        path = find_file(folders, row["file"])
        if path is None:
            entry = {"file": row["file"], "status": "REGEN", "notes": ["missing"]}
        else:
            issues, fixes = check(path, row, fix)
            all_items = issues + fixes
            order = ["REGEN", "FIX", "WARN", "FIXED"]
            status = next((s for s in order if any(k == s for k, _ in all_items)), "OK")
            entry = {"file": row["file"], "status": status, "notes": [m for _, m in all_items],
                     "path": str(path.relative_to(REPO)).replace("\\", "/")}
        report.append(entry)
        if entry["status"] == "REGEN":
            regen.append(row["file"])
        print(f"{entry['status']:<6} {row['file']:<28} {'; '.join(entry['notes'])}")

    out = spec_path.with_suffix(".check.json")
    out.write_text(json.dumps({"regen": regen, "items": report}, indent=2), encoding="utf-8")
    print(f"\nREGEN list ({len(regen)}): {','.join(regen)}")
    print(f"Report: {out.relative_to(REPO)}")


if __name__ == "__main__":
    main()
