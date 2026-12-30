"""Dry-run checks that do not require client media or generated files."""
import sys
import unittest
from pathlib import Path
from unittest.mock import patch

import numpy as np

sys.path.insert(0, str(Path(__file__).resolve().parent))
import battle
from check import battle_levels
from render import rows


class BattleEdits(unittest.TestCase):
    def test_retained_actions(self):
        source = {r[0]:r[3] for r in rows("casts.txt")}
        retained = list(rows("retained.txt"))
        self.assertEqual(len(retained), len({r[1] for r in retained}))
        self.assertEqual(len(retained), len({r[0] for r in retained}))
        for code, take, key in retained:
            self.assertEqual(source[code], key)
            self.assertTrue(take.startswith("sc-"))
        self.assertTrue(set(battle.SCENES) <= set(source.values()))

    def test_stage_sources(self):
        names = {k for k, _, _ in rows("foley.txt")}
        names.update("battle-"+k for k, _, _ in rows("battle.txt"))
        names.update(("axe-swing", "rush-hit", "spark-cast", "spark-hit", "tide-rise", "tide-splash"))
        for stage in battle.STAGE.values():
            self.assertFalse(set(stage[:5])-names)

    def test_stage_clear(self):
        # Test the envelope and the separation of music and effects without
        # requiring the private recordings.
        dry = np.random.default_rng(7).normal(size=(48000, 2)).astype(np.float32)
        score = np.tile(dry, (4, 1))*5000
        with patch.object(battle, "source", return_value=dry), patch.object(battle, "pcm", return_value=score):
            events = dict(battle.events())
        theme = np.frombuffer(events["event:triumph"], "<i2")
        self.assertEqual(len(theme), 2*battle.frame(4))
        self.assertLessEqual(abs(theme).max(), 32767*.71)
        self.assertTrue((theme[-2:] == 0).all())
        self.assertLess(len(events["event:encore"]), len(events["event:victory"]))
        for i in (1, 2, 3):
            # Consecutive star reveals are 180 ms apart.
            cue = events[f"event:star{i}"]
            self.assertLess(len(cue), 4*battle.frame(.18))

    def test_timing_uses_live_slot(self):
        # The source is 1.45 seconds long, but Rally uses a second-slot animation.
        fixture = np.random.default_rng(3).normal(size=(48000, 1)).astype(np.float32).repeat(2, axis=1)
        for key, slot, contact in (("rule:Rally", 1, 1.05), ("boss:11121", 2, 2.05)):
            row = next(r for r in rows("casts.txt") if r[3] == key)
            with patch.object(battle, "source", return_value=fixture), patch.object(battle, "direct", return_value=fixture):
                clips = dict(battle.edit(row, "subject", "Stand", slot, .16))
            for speed in (1, 2, 3):
                self.assertEqual(len(clips[key+f":rise{speed}"]), 4*battle.frame(contact/speed))
                if slot == 2:
                    self.assertEqual(len(clips[key+f":wide{speed}"]), 4*battle.frame((contact+.3)/speed))
                hit = key+(":hit" if speed == 1 else f":hit{speed}")
                battle_levels(hit, np.frombuffer(clips[hit], "<i2").astype(float)/32768)
            self.assertGreater(len(clips[key+":hit"]), len(clips[key+":hit2"]))
            self.assertGreater(len(clips[key+":hit2"]), len(clips[key+":hit3"]))

    def test_reject_missing_attack_cut_tail_and_phase_cancellation(self):
        for broken in ("late", "cut", "phase"):
            signal = np.ones((9600, 2))*.15
            if broken != "cut":
                signal[-5:] = 0
            if broken == "late":
                signal[:4800] = 0
            if broken == "phase":
                signal[:, 1] *= -1
            with self.assertRaises(ValueError):
                battle_levels("fixture:hit", signal.ravel())


if __name__ == "__main__":
    unittest.main()
