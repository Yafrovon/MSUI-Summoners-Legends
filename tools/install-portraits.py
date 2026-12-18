"""Add the client-rendered family sheet to the local media manifest."""
import hashlib
from pathlib import Path
import struct

work = Path(__file__).resolve().parents[1] / "_work"
pack = work / "war-media"
manifest = pack / "manifest.sha256"
name = "family-portraits.png"
sheet = (work / "review" / "kept" / name).read_bytes()
if sheet[:8] != b"\x89PNG\r\n\x1a\n" or struct.unpack(">II", sheet[16:24]) != (1280, 1280):
    raise ValueError("Expected ten rows of ten family portraits at 128px")
lines = [line for line in manifest.read_text(encoding="utf8").splitlines() if line[66:] != name]
lines.append(f"{hashlib.sha256(sheet).hexdigest()}  {name}")
(pack / name).write_bytes(sheet)
manifest.write_bytes(("\n".join(sorted(lines, key=lambda s: s[66:].lower())) + "\n").encode())
