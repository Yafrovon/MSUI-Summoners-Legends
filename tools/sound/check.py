"""Validate the rendered audio and install a complete pack into private media."""
from pathlib import Path
import argparse
import hashlib
import json
import shutil
import wave

import numpy as np
from render import ROOT, FIVE, WORLD, RITUAL, ritual, catalogue, database_check


def verify(folder):
    _, recipes, _ = catalogue()
    keys = set(FIVE) | {r[3] for r in recipes}
    database_check(keys)
    index = json.loads((folder/"effects.json").read_text())
    expected = {"event:"+name for name in [*WORLD, *RITUAL]}
    if index["event:unseal"][2]:
        expected.update("event:" + name for name in ritual.EVENTS)
        for name in ritual.EVENTS:
            if index["event:" + name][2] != 1:
                raise ValueError("Missing stereo summoning cue " + name)
    for key in keys:
        for speed in range(1,4):
            expected.add(key+f":rise{speed}")
            expected.add(key+(":hit"+str(speed) if key in FIVE else ":hit"))
            if FIVE.get(key) in ("axe","tide","rush"):
                expected.add(key+f":wide{speed}")
    if set(index) != expected:
        raise ValueError("Unexpected clips " + str(set(index)^expected))
    digests = {}
    levels = []
    for i, name in enumerate(["effects.wav","effects-stereo.wav"]):
        with wave.open(str(folder/name)) as f:
            assert (f.getnchannels(), f.getframerate(), f.getsampwidth()) == (i+1,24000*(i+1),2)
        cursor = 44
        with (folder/name).open("rb") as f:
            f.seek(cursor)
            for key,(offset,size,wide) in index.items():
                if wide != i:
                    continue
                assert offset == cursor and size % (2*(i+1)) == 0 and size > 1000
                a = f.read(size)
                assert len(a)==size
                samples = np.frombuffer(a,"<i2").astype(np.float32)/32768
                peak = np.max(np.abs(samples))
                if not .008 < peak < 1:
                    raise ValueError((key,peak))
                levels.append(20*np.log10(peak))
                cursor += size
                digests[key] = hashlib.sha256(a).digest()
            assert f.read(1)==b""
    heard = {}
    for key in sorted(keys):
        pair = (digests[key+":rise1"],digests[key+(":hit1" if key in FIVE else ":hit")])
        if pair in heard:
            raise ValueError("Repeated sound "+key+" and "+heard[pair])
        heard[pair]=key
    hit = [d for key,d in digests.items() if key.endswith((":hit",":hit1"))]
    if len(set(hit)) != len(keys):
        raise ValueError("Impacts must be distinct across cast keys")
    print(len(index),"non-silent cues,", len(heard),"unique casts,",len(set(hit)),"unique impacts")
    print("Peak range %.2f to %.2f dBFS"%(min(levels), max(levels)))


def install(folder):
    media = ROOT/"_work/war-media"
    index = media/"manifest.sha256"
    old = index.read_text(encoding="utf8").splitlines()
    files = ["effects.wav","effects-stereo.wav","effects.json"]
    entries = [l for l in old if l.split("  ")[-1] not in files]
    for name in files:
        tmp = media/(name+".new")
        if tmp.exists() or tmp.is_symlink():
            raise FileExistsError(tmp)
        shutil.copyfile(folder/name,tmp)
        with tmp.open("rb") as f:
            entries.append(hashlib.file_digest(f,"sha256").hexdigest()+"  "+name)
        tmp.replace(media/name)
    new = index.with_suffix(".sha256.new")
    with new.open("x", encoding="utf8",newline="\n") as f:
        for line in sorted(entries,key=lambda l:l.split("  ")[-1]):
            print(line,file=f)
    new.replace(index)
    print("Installed local sound pack", media)


if __name__ == "__main__":
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--install", action="store_true")
    args = p.parse_args()
    path = ROOT/"_work/vineyard-sfx/pack"
    verify(path)
    if args.install:
        install(path)
