import importlib.util
import json
from pathlib import Path
import subprocess
import tempfile
import unittest

ROOT=Path(__file__).resolve().parents[2]
def module(name):
    spec=importlib.util.spec_from_file_location(name,ROOT/'scripts'/f'{name}.py')
    loaded=importlib.util.module_from_spec(spec);spec.loader.exec_module(loaded);return loaded
guard=module('repository-guard');catalog=module('game-catalog')

class SourceBoundaryTests(unittest.TestCase):
    def test_disguised_mpq_and_media_are_rejected(self):
        for magic in [b'MPQ\x1a',b'BLP2',b'WDBC',b'RIFF',b'\x89PNG',b'PK\x03\x04']:
            self.assertTrue(guard.violations('content/facts.json',magic+b'fake payload'))
    def test_source_metadata_is_permitted(self):
        self.assertFalse(guard.violations('content/item.json',b'{"sourceItemEntry":16914,"displayId":123,"sourcePath":"Sound/music.mp3"}'))
    def test_assets_saves_and_local_exports_are_rejected(self):
        for name in ['client.MpQ','icons/example.png','_work/profile.json','docs/data/export.json','tools/game-atlas/dist/Game Atlas.html']:
            self.assertTrue(guard.violations(name,b'{}'))
    def test_embedded_media_and_credentials_are_rejected(self):
        payload=('data:image/png;base64,'+'A'*150).encode()
        self.assertTrue(guard.violations('tools/page.html',payload))
        token=('gh'+'p_'+'x'*36).encode()
        self.assertTrue(guard.violations('content/private.json',token))
    def test_symlinks_are_rejected(self):
        self.assertTrue(guard.violations('content/item.json',b'../outside','120000'))

class CatalogueTests(unittest.TestCase):
    def test_new_definitions_and_rule_changes_invalidate_snapshot(self):
        with tempfile.TemporaryDirectory() as folder:
            root=Path(folder);(root/'content/items').mkdir(parents=True);(root/'src/Game.Core').mkdir(parents=True)
            item=root/'content/items/items.json';item.write_text('{"items":[{"id":"sword","displayName":"Sword","slot":"mainHand"}]}')
            rule=root/'src/Game.Core/Gear.cs';rule.write_text('// original\n')
            first,manifest,entities=catalog.materialize(root)
            self.assertEqual(entities[0]['kind'],'item');self.assertEqual(entities[0]['pointer'],'/items/0')
            self.assertEqual(first,catalog.materialize(root)[0])
            rule.write_text('// changed\n');self.assertNotEqual(manifest['sourceFingerprint'],catalog.materialize(root)[1]['sourceFingerprint'])
            item.write_text('{"items":[{"id":"axe"},{"id":"shield"}]}')
            self.assertEqual(catalog.materialize(root)[1]['counts']['item'],2)
            item.unlink();self.assertNotIn('item',catalog.materialize(root)[1]['counts'])
    def test_checked_in_catalogue_is_fresh(self):
        subprocess.run(['python',str(ROOT/'scripts/game-catalog.py'),'check'],check=True,cwd=ROOT)
    def test_equipment_snapshot_is_plain_metadata(self):
        data=json.loads((ROOT/'content/planning/authoring/equipment-source.json').read_text(encoding='utf-8'))
        self.assertEqual(data['schemaVersion'],1)
        required={'entry','name','class','subclass','displayid','Quality','InventoryType','ItemLevel','RequiredLevel','itemset',
                  'sourceSetId','sourceSetName','sourceMaps','heroic','displayAvailable'}
        for era in ['vanilla','tbc']:
            self.assertTrue(data['records'][era])
            self.assertTrue(all(set(row)==required for row in data['records'][era]))

if __name__=='__main__':unittest.main()
