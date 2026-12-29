"""Install all ten locally rendered collection sheets together."""
import argparse
import hashlib
from pathlib import Path
import struct

work = Path(__file__).resolve().parents[1] / "_work"
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--source", type=Path, default=work / "review" / "kept")
source = parser.parse_args().source
pack = work / "war-media"
manifest = pack / "manifest.sha256"
# The original sheet was Water. Preserve its filename for older builds.
names = [form + "-portraits" + suffix + ".png" for form in ("family", "recruit")
         for suffix in ("", "-fire", "-wind", "-light", "-dark")]
sheets = {name: (source / name).read_bytes() for name in names}
for name, sheet in sheets.items():
    if sheet[:8] != b"\x89PNG\r\n\x1a\n" or struct.unpack(">II", sheet[16:24]) != (1280, 1280):
        raise ValueError(f"Expected ten rows of ten 128px portraits in {name}")
if len(set(sheets.values())) != len(names):
    raise ValueError("Two schools have identical portrait sheets")
lines = [line for line in manifest.read_text(encoding="utf8").splitlines() if line[66:] not in sheets]
for name, sheet in sheets.items():
    lines.append(f"{hashlib.sha256(sheet).hexdigest()}  {name}")
    (pack / name).write_bytes(sheet)
manifest.write_bytes(("\n".join(sorted(lines, key=lambda s: s[66:].lower())) + "\n").encode())
