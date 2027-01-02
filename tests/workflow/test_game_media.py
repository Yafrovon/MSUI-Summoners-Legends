"""Release media checks run without game data, network access or credentials."""
from hashlib import sha256
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / "tools"))
import game_media as media


class GameMediaTests(unittest.TestCase):
    def setUp(self):
        temp = TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        self.dest = self.root / "installed"
        self.archive = self.root / "story.zip"
        self.data = {"road-1.wav": b"voice", "muster-reply.png": b"painting"}
        with ZipFile(self.archive, "w") as z:
            for key, value in self.data.items():
                z.writestr(key, value)
        self.pack = dict(bytes=self.archive.stat().st_size, sha256=media.digest(self.archive),
                         files={k: sha256(v).hexdigest() for k, v in self.data.items()})

    def test_download_and_reuse(self):
        cache = self.root / "cache" / "test.zip"
        with patch.object(media, "urlopen", return_value=self.archive.open("rb")) as get:
            self.assertEqual(media.install(cache, self.pack, self.dest), 2)
            self.assertEqual(media.install(cache, self.pack, self.dest, check=True), 0)
            self.assertEqual(media.install(cache, self.pack, self.dest), 0)
            get.assert_called_once()
        for name, data in self.data.items():
            self.assertEqual((self.dest / name).read_bytes(), data)

    def test_keep_local_recordings(self):
        self.dest.mkdir()
        voice = self.dest / "road-1.wav"
        voice.write_bytes(b"alternate")
        with self.assertRaises(ValueError):
            media.install(self.archive, self.pack, self.dest)
        self.assertEqual(voice.read_bytes(), b"alternate")

    def test_bad_archive_or_file_leaves_no_installed_files(self):
        for key in ("sha256", "files"):
            bad = dict(self.pack)
            bad[key] = "0"*64 if key == "sha256" else {**bad[key], "muster-reply.png": "0"*64}
            with self.assertRaises(ValueError):
                media.install(self.archive, bad, self.dest)
            self.assertFalse(list(self.dest.glob("*")))

    def test_offline_and_unsafe_paths(self):
        with self.assertRaises(FileNotFoundError):
            media.install(self.root / "missing.zip", self.pack, self.dest, offline=True)
        with self.assertRaises(ValueError):
            media.install(self.archive, dict(self.pack, files={"../private.wav": ""}), self.dest)
        self.assertFalse(self.dest.exists())

    def test_release_scope(self):
        names = [name for pack in media.PACKS.values() for name in pack["files"]]
        self.assertEqual(len(names), len(set(names)))
        self.assertNotIn("muster-mara.png", names)
        self.assertNotIn("2523-0.mp3", names)
        self.assertNotIn("852-0.wav", names)
        for name in names:
            self.assertRegex(name, r"^(muster-|road-|growth-|effects[.-])")
        for required in ["effects.json", "effects.wav", "effects-stereo.wav",
                         "muster-reply.png", "muster-memory-voice.wav", "road-home-40-7.wav"]:
            self.assertIn(required, names)
        (self.root / "effects.wav").touch()
        self.assertEqual(list(media.present_files(self.root)), [])
