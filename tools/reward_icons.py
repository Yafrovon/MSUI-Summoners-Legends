"""Prepare UI artwork from the player's own client, independent of ability assignments."""
import argparse
from hashlib import sha256
from pathlib import Path
import subprocess
from tempfile import TemporaryDirectory

from PIL import Image


def prepare_icons(root, client, out):
    builder = root / "tools/extractor/Arpg.PackBuilder/bin/Release/net9.0/Arpg.PackBuilder.dll"
    catalog = root / "content/war/reward-icons.txt"
    prepared = set()
    with TemporaryDirectory(dir=out.parent) as folder:
        subprocess.run(["dotnet", builder, "war-icons", client, catalog, folder], check=True)
        seen = {}
        for path in sorted(Path(folder).glob("mark-*.png")):
            with Image.open(path) as image:
                if image.size != (64, 64):
                    raise ValueError(f"Unexpected icon size for {path.name}: {image.size}")
                pixels = image.convert("RGBA").tobytes()
                if pixels in seen:
                    raise ValueError(f"Duplicate icon art: {seen[pixels]} and {path.name}")
                seen[pixels] = path.name
        for name in seen.values():
            target = out / name
            (Path(folder) / name).replace(target)
            prepared.add(target)
    return prepared


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="Update icons in an existing local media pack")
    parser.add_argument("--client-data", type=Path, required=True)
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[1]
    out = root / "_work/war-media"
    index = out / "manifest.sha256"
    rows = {name: digest for digest, name in
            (line.split("  ", 1) for line in index.read_text().splitlines())}
    for icon in prepare_icons(root, args.client_data.resolve(), out):
        rows[icon.name] = sha256(icon.read_bytes()).hexdigest()
    temp = index.with_suffix(".tmp")
    temp.write_bytes("".join(f"{rows[key]}  {key}\n" for key in sorted(rows)).encode())
    temp.replace(index)
