"""Run with python tools/roster-map/design/visuals/test_spell_colour.py."""
import json
import re
import tempfile
import unittest
from colorsys import hsv_to_rgb, rgb_to_hsv
from pathlib import Path
from unittest.mock import patch

import numpy as np
from PIL import Image

import spell_colour as sc

KEPT = sc.HOME/'examples'


def painted(folder, *patches):
    """Sixteen moments of a spell made of patches: (hue, saturation, brightness, width in points)."""
    frame = np.zeros((108, 192, 3), np.float32)
    x = 4
    for h, s, v, wide in patches:
        frame[30:70, x:x+wide] = hsv_to_rgb(h/360, s, v)
        x += wide+2
    path = Path(folder)/'p.webp'
    Image.fromarray((np.tile(frame, (4, 4, 1))*255).astype(np.uint8)).save(path, lossless=True)
    return path


def record(element, *pieces):
    return dict(key='k', element=element, pieces=[dict(dict(k='piece', s='sculpt_solid', nat=0, off=0, sum=100, most=50, seen=5, to=2, f={}), **p)
                                                  for p in pieces])


FIRE, WATER = [(8, .9, .5, 20), (25, .85, .9, 20), (45, .6, 1, 12)], [(230, .8, .4, 20), (205, .8, .8, 20), (180, .4, 1, 12)]


class ColourTests(unittest.TestCase):
    def verdict(self, element, *patches, pieces=(), listed=()):
        with tempfile.TemporaryDirectory() as tmp:
            return sc.judge(record(element, *pieces), painted(tmp, *patches), listed)[:2]

    def test_right_and_wrong_element(self):
        self.assertTrue(self.verdict('Fire', *FIRE)[0])
        self.assertTrue(self.verdict('Water', *WATER)[0])
        self.assertFalse(self.verdict('Water', *FIRE)[0])
        self.assertFalse(self.verdict('Fire', *WATER)[0])
        for element in ('Wind', 'Light', 'Dark'):
            self.assertFalse(self.verdict(element, *WATER)[0], element)

    def test_a_wrong_part_fails_a_mostly_right_spell(self):
        self.assertFalse(self.verdict('Fire', *FIRE, *FIRE, (200, .8, .9, 26))[0])

    def test_quiet_stone_and_iron_pass_in_every_element(self):
        for element, magic in (('Fire', FIRE), ('Water', WATER)):
            self.assertTrue(self.verdict(element, *magic, (30, .15, .5, 40), (220, .12, .3, 30))[0], element)

    def test_second_colours_are_right_only_while_pale_or_dull(self):
        gold = [(32, .8, .5, 24), (44, .6, 1, 24)]
        self.assertTrue(self.verdict('Light', *gold, (200, .4, 1, 10))[0])
        self.assertFalse(self.verdict('Light', *gold, (222, .9, .9, 24))[0])
        violet = [(262, .7, .5, 24), (285, .6, 1, 24)]
        self.assertTrue(self.verdict('Dark', *violet, (215, .4, .5, 10))[0])
        self.assertFalse(self.verdict('Dark', *violet, (200, .6, 1, 24))[0])

    def test_one_flat_colour_fails(self):
        ok, why = self.verdict('Fire', (20, .9, .8, 60))
        self.assertFalse(ok)
        self.assertIn('flat', why[0])

    def test_white_and_grey_wear_no_element(self):
        white = [(60, .04, 1, 30), (200, .05, .5, 30)]
        self.assertIn('wears no colour', ' '.join(self.verdict('Wind', *white)[1]))
        self.assertNotIn('wears no colour', ' '.join(self.verdict('Light', *white)[1]))

    def test_a_plain_patch_from_across_the_wheel_is_seen_in_a_big_spell(self):
        wide = [(230, .8, .5, 60), (205, .8, .8, 60), (180, .4, 1, 40)]
        self.assertTrue(self.verdict('Water', *wide)[0])
        self.assertFalse(self.verdict('Water', *wide, (30, .9, .9, 3))[0])

    def test_nothing_drawn_is_never_a_pass(self):
        self.assertFalse(self.verdict('Fire', (20, .9, .8, 0))[0])

    def test_lamp_and_tint_are_judged_without_the_picture(self):
        lamp = dict(n='lamp', k='lamp', s='lamp', c={'light': [.2, .5, 1, 1]})
        self.assertIn('lamplight', self.verdict('Fire', *FIRE, pieces=[lamp])[1][0])
        tint = dict(n='body', k='overlay', s='standard', c={'albedo': [.2, .5, 1, 1]})
        self.assertIn('tints a fighter', self.verdict('Fire', *FIRE, pieces=[tint])[1][0])

    def test_exception_needs_a_plain_piece_and_a_reason(self):
        feather = dict(n='Feather', c={'tint': [*hsv_to_rgb(205/360, .8, .8), 1]})
        patches = [*FIRE, (205, .8, .8, 26)]
        self.assertFalse(self.verdict('Fire', *patches, pieces=[feather])[0])
        self.assertTrue(self.verdict('Fire', *patches, pieces=[feather], listed=['Feather'])[0])
        for glowing in (dict(feather, s='sculpt_glow'), dict(feather, s='enchanted_solid'), dict(feather, k='sparks')):
            with self.assertRaisesRegex(ValueError, 'glowing'):
                self.verdict('Fire', *patches, pieces=[glowing], listed=['Feather'])
        with self.assertRaisesRegex(ValueError, 'no piece'):
            self.verdict('Fire', *patches, pieces=[feather], listed=['Beak'])
        with tempfile.TemporaryDirectory() as tmp:
            path = Path(tmp)/'e.psv'
            path.write_text('|'.join(sc.EXCEPTIONS)+'\nk|Feather||a real owl\n', 'utf8')
            with self.assertRaisesRegex(ValueError, 'reason'):
                sc.exceptions(path)

    def test_the_games_own_palette_belongs(self):
        """Both ramps of every element, as they are written in the game."""
        text = (sc.SCRIPTS/'ElementTones.cs').read_text('utf8')
        text = text[text.index('Tones=['):text.index('Enabled=true')]
        number = lambda x: float(x.strip().rstrip('f'))
        sets = re.findall(r'new\(\[(.*?)\],\s*\[(.*?)\],', text, re.S)
        self.assertEqual(len(sets), 5)
        for element, ramps in zip(sc.ELEMENTS, sets):
            for ramp in ramps:
                hues = re.findall(r'H\(([^,]+),([^,]+),([^)]+)\)', ramp)
                self.assertEqual(len(hues), 12)
                for h, s, v in hues:
                    self.assertFalse(sc.foreign(element, hsv_to_rgb(number(h) % 360/360, number(s), number(v))), (element, h, s, v))

    def test_never_a_fourth_window(self):
        for asked, already in ((4, 0), (3, 1), (1, 3)):
            with patch('spell_colour.open_windows', lambda: already), self.assertRaisesRegex(SystemExit, 'three game windows'):
                sc.play([], Path('.'), asked)

    def test_a_result_expires_with_the_code_it_was_made_from(self):
        homes = frozenset(['SculptedThreeWyrm.cs', 'SculptedAppeal.cs'])
        now = sc.stamp('SculptedThreeWyrm.cs', homes, ['three_worked'])
        sums, calls = sc.code_map()
        for name in ('SculptedThreeWyrm.cs', 'ElementTones.cs', 'Sculpt.cs', 'SculptedThreeMatter.cs'):
            with patch('spell_colour.code_map', lambda: (dict(sums, **{name: 'edited'}), calls)):
                self.assertNotEqual(sc.stamp('SculptedThreeWyrm.cs', homes, ['three_worked']), now, name)
        for name in ('SculptedAppeal.cs',):
            with patch('spell_colour.code_map', lambda: (dict(sums, **{name: 'edited'}), calls)):
                self.assertEqual(sc.stamp('SculptedThreeWyrm.cs', homes, ['three_worked']), now, name)
        self.assertNotEqual(sc.stamp('SculptedThreeWyrm.cs', homes, ['three_hem_soft']), now)

    def test_a_few_new_pictures_do_not_make_the_old_ones_new(self):
        with tempfile.TemporaryDirectory() as t:
            folder, old, new = Path(t), {'A.cs': 'old'}, {'A.cs': 'new'}
            with patch.object(sc, 'snapshot', lambda: new):
                sc.keep(folder, old, True, True)
                self.assertFalse(sc.current(folder))
                sc.keep(folder, new, True, False)
                self.assertFalse(sc.current(folder), 'a few spells were drawn again after the code changed')
                sc.keep(folder, new, False, True)
                self.assertFalse(sc.current(folder), 'the run lost a picture')
                sc.keep(folder, new, True, True)
                self.assertTrue(sc.current(folder))

    @unittest.skipUnless((KEPT/'examples.json').is_file(), 'NOT CHECKED: the kept example pictures are not on this computer')
    def test_the_sixteen_known_spells(self):
        """Six spells known to be wrong and ten looked at and found right. If one turns, the check is wrong and not the example."""
        known = json.loads((KEPT/'examples.json').read_text('utf8'))
        read = sc.readings(KEPT)
        self.assertEqual((len(known['bad']), len(known['good'])), (6, 10))
        for want, names in ((False, known['bad']), (True, known['good'])):
            for name in names:
                key, element = name.rsplit('@', 1)
                ok, why, seen = sc.judge(read[key, element], KEPT/(sc.file_name(key, element)+'.webp'))
                self.assertEqual(ok, want, (name, why, seen))


if __name__ == '__main__':
    unittest.main()
