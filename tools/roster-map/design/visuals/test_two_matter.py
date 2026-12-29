"""Run with python tools/roster-map/design/visuals/test_two_matter.py."""
import unittest
from unittest.mock import patch
from pathlib import Path
import two_matter as m


class MatterTests(unittest.TestCase):
    def row(self,**k):return {'a':{**dict.fromkeys(m.FIELDS,'x'),'key':'a','revision':'v1','result':'Pass',**k}}
    def test_only_own_casts_are_held(self):
        self.assertEqual(m.blocks('b','v1',{},{'a'}),[])
        self.assertTrue(m.blocks('a','v1',{},{'a'}))
        self.assertEqual(len(m.owned()),236)
        self.assertEqual(m.owned(), set(m.records()))
    def test_each_gap_blocks(self):
        with patch.object(Path,'is_file',return_value=True):
            self.assertEqual(m.blocks('a','v1',self.row(),{'a'},'TwoGround('),[])
            for bad in (dict(material=''),dict(builds=' '),dict(consumes=''),dict(compared=''),dict(revision='v0'),dict(result='Fail'),dict(observation='')):
                self.assertTrue(m.blocks('a','v1',self.row(**bad),{'a'},'TwoGround('),bad)
        with patch.object(Path,'is_file',return_value=False):self.assertTrue(m.blocks('a','v1',self.row(),{'a'},'TwoGround('))
    def test_ground_is_asked_for(self):
        self.assertEqual(m.grounded('A pool opens, then closes','TwoGround('),[])
        self.assertEqual(m.grounded(m.ALOFT+'it flies',''),[])
        for note,body in (('','TwoGround('),('',''),('A pool opens',''),('A pool opens','TwoGround( TwoTurf('),(m.ALOFT+'it flies','TwoGround('),(m.ALOFT+'it flies','TwoTurf(')):
            self.assertTrue(m.grounded(note,body),(note,body))
    def test_every_cast_has_a_method(self):
        for key in [*m.FIRST,*m.routes()]:self.assertIn('Casting c',m.source(key),key)

if __name__=='__main__':unittest.main()
