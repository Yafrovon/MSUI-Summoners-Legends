"""Stable race/class/sex palettes bound to spell IDs, with complete icon and emitter recipes."""
import colorsys
import hashlib
import json
from pathlib import Path
root = Path(__file__).resolve().parents[1]
path = root / "content/visuals/spell-variants.json"
data = json.loads(path.read_text())
base = dict(fire=15, water=207, earth=106, light=45, dark=277)
def color(hue, saturation, lightness):
    rgb = colorsys.hls_to_rgb((hue % 360) / 360, lightness, saturation)
    return "#" + "".join(f"{round(channel * 255):02x}" for channel in rgb)
for variant in data["variants"]:
    identity = "/".join(str(variant.get(k) or "") for k in ["familyId", "playerRace", "playerClass", "playerSex"])
    digest = hashlib.sha256(identity.encode()).digest()
    hue = base[variant["element"]] + (int.from_bytes(digest[:2], "big") / 65535 - .5) * 26
    sat = .58 + digest[2] / 255 * .25
    light = .5 + digest[3] / 255 * .1
    variant["icon"].update(targetColor=color(hue, sat, light), strength=round(.7 + digest[4] / 255 * .17, 4),
                           saturationMultiplier=round(.9 + digest[5] / 255 * .2, 4), lightnessMultiplier=round(.9 + digest[6] / 255 * .2, 4))
    variant["emitters"] = []
    for phase, factor in [("cast", .7), ("travel", .85), ("impact", 1)]:
        variant["emitters"].append(dict(phase=phase, emitterIndex=None, birthColor=color(hue - 4, sat, min(.8, light + .15)),
            midColor=color(hue, sat, light), deathColor=color(hue + 7, sat * .8, .27),
            intensity=round((.85 + digest[7] / 255 * .6) * factor, 4),
            emissionRateMultiplier=round(.8 + digest[8] / 255 * .5, 4),
            sizeMultiplier=round((.85 + digest[9] / 255 * .35) * factor, 4),
            lifetimeMultiplier=round(.85 + digest[10] / 255 * .35, 4),
            speedMultiplier=round(.85 + digest[11] / 255 * .4, 4)))
data["revision"] = "alpha-spell-art-3-family-palettes-and-phases"
path.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
print(f"Authored {len(data['variants'])} icon recipes and {sum(len(v['emitters']) for v in data['variants'])} phased emitter recipes")
