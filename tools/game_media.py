"""Install the original artwork and sound packs from the project's GitHub release."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import shutil
import sys
import tempfile
from urllib.request import urlopen
from zipfile import BadZipFile, ZipFile

ROOT = Path(__file__).resolve().parents[1]
WORK = ROOT / "_work"
RELEASE = json.loads(Path(__file__).with_name("game-media.json").read_bytes())
BASE = "https://github.com/Yafrovon/MSUI-Summoners-Legends/releases/download/" + RELEASE["tag"]
PACKS = RELEASE["packs"]


def digest(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def present_files(directory):
    """A partial effects bank can't be read. Other media have per-file fallbacks."""
    for pack in PACKS.values():
        files = [directory / name for name in pack["files"]]
        if "effects.json" in pack["files"] and not all(p.is_file() for p in files):
            continue
        yield from (p for p in files if p.is_file())


def fetch(archive, pack, offline):
    if not archive.exists():
        if offline:
            raise FileNotFoundError(f"Missing offline pack {archive}")
        archive.parent.mkdir(parents=True, exist_ok=True)
        print(f"Downloading {archive.name} ({pack['bytes'] / 1048576:.0f} MiB)", flush=True)
        with tempfile.TemporaryDirectory(dir=archive.parent) as tmp:
            download = Path(tmp) / archive.name
            with urlopen(f"{BASE}/{archive.name}", timeout=120) as response, download.open("xb") as out:
                shutil.copyfileobj(response, out, 1024 * 1024)
            verify_archive(download, pack)
            download.replace(archive)
    else:
        verify_archive(archive, pack)


def verify_archive(path, pack):
    if path.stat().st_size != pack["bytes"] or digest(path) != pack["sha256"]:
        raise ValueError(f"Release checksum mismatch for {path}. Move it aside and retry.")


def install(archive, pack, directory, *, offline=False, check=False):
    missing = []
    for name, expected in pack["files"].items():
        if not re.fullmatch(r"[\w-]+\.(png|wav|json)", name, re.ASCII):
            raise ValueError(f"Unexpected media filename {name}")
        target = directory / name
        if target.is_symlink():
            raise ValueError(f"Refusing linked media file {target}")
        if not target.exists():
            missing.append(name)
        elif digest(target) != expected:
            raise ValueError(f"Local file differs from release: {target}. Back it up and move it aside "
                             "to install the release, or use -SkipGameMedia to keep your own mix.")
    if not missing:
        return 0
    if check:
        raise FileNotFoundError(f"{len(missing)} missing files in {directory}, including {missing[0]}")
    fetch(archive, pack, offline)
    directory.mkdir(parents=True, exist_ok=True)
    with ZipFile(archive) as source, tempfile.TemporaryDirectory(dir=directory) as tmp:
        if sorted(source.namelist()) != sorted(pack["files"]):
            raise ValueError(f"Unexpected contents in {archive}")
        for name in missing:
            stage = Path(tmp) / name
            with source.open(name) as src, stage.open("xb") as dst:
                shutil.copyfileobj(src, dst, 1024 * 1024)
            if digest(stage) != pack["files"][name]:
                raise ValueError(f"Checksum mismatch for {name}")
        for name in missing:
            (Path(tmp) / name).rename(directory / name)
    return len(missing)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--cache", type=Path, default=WORK / "media-cache" / RELEASE["tag"])
    parser.add_argument("--output", type=Path, default=WORK / "war-media")
    parser.add_argument("--offline", action="store_true", help="Use cached ZIP files only")
    parser.add_argument("--check", action="store_true", help="Verify installed files without writing")
    args = parser.parse_args()
    for name, pack in PACKS.items():
        count = install(args.cache / name, pack, args.output, offline=args.offline, check=args.check)
        print(f"{name}: {len(pack['files'])} verified, {count} newly installed")


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, BadZipFile) as error:
        sys.exit(f"Game media: {error}")
