import runpy
import unittest
from pathlib import Path

root = Path(__file__).resolve().parents[2]
guard = runpy.run_path(str(root/'scripts/repository-guard.py'))
violations = guard['violations']


class BoundaryTests(unittest.TestCase):
    def test_root_launcher_only(self):
        launcher = (root/'.play.cmd').read_bytes()
        self.assertEqual([], violations('.play.cmd',launcher))
        self.assertTrue(violations('other.cmd',launcher))
        self.assertTrue(violations('tools/.play.cmd',launcher))
        self.assertTrue(violations('.play.cmd',b'MZbinary'))

    def test_approved_art_only(self):
        for name in guard['ART_PATHS']:
            self.assertEqual([], violations(name,(root/name).read_bytes()))
            self.assertTrue(violations(name,b'\x89PNG\r\n\x1a\nprivate texture'))

    def test_readme_screenshots(self):
        readme=(root/'README.md').read_text(encoding='utf-8')
        self.assertEqual(6,len(guard['SCREENSHOTS']))
        for name in guard['RETIRED_SCREENSHOTS']:
            self.assertNotIn(name,readme)
            self.assertFalse((root/name).exists())
            self.assertTrue(violations(name,b'\x89PNG\r\n\x1a\nother image',historical=True))
        for name in guard['SCREENSHOTS']:
            image=(root/name).read_bytes()
            self.assertIn(f']({name})]({name})',readme)
            self.assertEqual([],violations(name,image))
            self.assertTrue(violations(name,image+b'changed'))
            self.assertTrue(violations('docs/screenshots/private.png',image))

    def test_design_tables_and_study_scripts(self):
        for folder in ('tools/roster-map/design', 'tools/roster-map/design/books',
                       'tools/roster-map/design/visuals', 'tools/sound'):
            path = folder + '/sample.psv'
            self.assertEqual([], violations(path, b'name|element\nWolf|Wind\n'))
            self.assertTrue(violations(path, b'plain text'))
            self.assertTrue(violations(path, b'RIFF|audio'))
            self.assertTrue(violations(path, b'name|element\nWolf|\x00'))
        for script in ('ink.cjs', 'studio.cjs'):
            path = 'tools/colour-studies/' + script
            self.assertEqual([], violations(path, b'module.exports = {};'))
            self.assertTrue(violations(path, b'PK\x03\x04archive'))
        self.assertTrue(violations('tools/other.psv', b'name|element'))
        self.assertTrue(violations('tools/colour-studies/other.cjs', b'const a = 0;'))

    def test_renamed_media(self):
        for magic in (b'MPQ\x1a', b'BLP2', b'WDBC', b'glTF', b'RIFF', b'\x89PNG', b'SQLite format 3'):
            self.assertTrue(violations('content/war/table.txt',magic+b'payload'))
        self.assertTrue(violations('readme.md',b'data:image/png;base64,'+b'A'*150))

    def test_private_folders_and_links(self):
        for path in ('_work/private.txt', 'outputs/test.json', 'GameData/text.md', 'profiles/hero.json', 'saves/a.json', 'chronicle-v2.json', 'machine.json', '.venv/pyvenv.cfg'):
            self.assertTrue(violations(path,b'{}'))
        self.assertTrue(violations('project.md',b'a file','120000'))
        self.assertEqual([],violations('content/war/branches.txt',b'Warrior|01'))
