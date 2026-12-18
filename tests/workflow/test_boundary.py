import runpy
import unittest
from pathlib import Path

root = Path(__file__).resolve().parents[2]
guard = runpy.run_path(str(root/'scripts/repository-guard.py'))
violations = guard['violations']


class BoundaryTests(unittest.TestCase):
    def test_approved_art_only(self):
        for name in guard['ART_PATHS']:
            self.assertEqual([], violations(name,(root/name).read_bytes()))
            self.assertTrue(violations(name,b'\x89PNG\r\n\x1a\nprivate texture'))

    def test_renamed_media(self):
        for magic in (b'MPQ\x1a', b'BLP2', b'WDBC', b'glTF', b'RIFF', b'\x89PNG', b'SQLite format 3'):
            self.assertTrue(violations('content/war/table.txt',magic+b'payload'))
        self.assertTrue(violations('readme.md',b'data:image/png;base64,'+b'A'*150))

    def test_private_folders_and_links(self):
        for path in ('_work/private.txt', 'outputs/test.json', 'GameData/text.md', 'profiles/hero.json', 'saves/a.json', 'chronicle-v2.json', 'machine.json', '.venv/pyvenv.cfg'):
            self.assertTrue(violations(path,b'{}'))
        self.assertTrue(violations('project.md',b'a file','120000'))
        self.assertEqual([],violations('content/war/branches.txt',b'Warrior|01'))
