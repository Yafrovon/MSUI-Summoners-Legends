"""Source ownership tests. No pack, recording or credentials required."""
import unittest
from spellcraft import ARCHIVE, CUTS, DETAIL, focus_name, validate_archive


class TakeAssignment(unittest.TestCase):
    def test_mixer(self):
        validate_archive(ARCHIVE, CUTS, DETAIL)
        self.assertEqual(focus_name('c038', 2), 'c038-2')
        self.assertEqual(focus_name('pennon', 3), 'sc-pennon-3')
        self.assertEqual(focus_name('ragfield', 4), 'sc-pennon-4')

    def test_two_new_assignments(self):
        with self.assertRaisesRegex(ValueError, 'shared focus'):
            validate_archive({('a', 1): 'sc-fang-2', ('b', 3): 'sc-fang-2'},
                             {'a': [(1,)], 'b': [(3,)]}, {})

    def test_used_in_original_mix(self):
        with self.assertRaisesRegex(ValueError, 'shared focus'):
            validate_archive({('a', 1): 'sc-fang-2'},
                             {'a': [(1,)], 'fang': [(2,)]}, {})

    def test_used_as_detail(self):
        with self.assertRaisesRegex(ValueError, 'shared focus'):
            validate_archive({('a', 1): 'sc-fang-2'}, {'a': [(1,)]},
                             {'b': [('fang', 2)]})

    def test_missing_recipe(self):
        with self.assertRaisesRegex(ValueError, 'Unassigned'):
            validate_archive({('a', 1): 'sc-fang-2'}, {}, {})

    def test_keep_original_performances(self):
        for label, name in [('a', 'c038-2'), ('c038', 'sc-fang-3'),
                            ('a', 'wolf-answer-3'), ('a', 'rush-charge-1'),
                            ('a', 'axe-raise-3'), ('a', '../raw/sc-fang-2')]:
            with self.subTest(label=label, name=name), self.assertRaises(ValueError):
                validate_archive({(label, 1): name}, {label: [(1,)]}, {})


if __name__ == '__main__':
    unittest.main()
