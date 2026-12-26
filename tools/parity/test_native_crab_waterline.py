"""Controlled X2 comparisons and invalid evidence checks."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_crab_waterline as probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set X2 USA")
class CrabWaterlineTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = probe.native()
        cls.rows, cls.hashes = probe.visits.recorded(probe.DEST, probe.CASES)

    def test_reproduce_reports(self):
        probe.asm.verify(probe.documents(self.native, self.rows, self.hashes), probe.DEST)

    def test_long_run_is_an_independent_cycle_control(self):
        cases = probe.analyze(self.native, self.rows)
        control = cases["waterline--1"]
        self.assertEqual(control["visits"], 4600)
        self.assertEqual(control["firstPublication"], 1)
        self.assertTrue(all(n == 0 for n in control["different"].values()))
        self.assertEqual(len(control["holds"]), 18)
        self.assertEqual(control["holds"][0], [129, 1, 180, 1136, 0])
        self.assertEqual(control["holds"][4], [942, 5, 90, 1088, 192])
        self.assertEqual(control["holds"][15], [3939, 16, 240, 1184, 192])
        self.assertEqual(self.native["waterline--1"][129][2:5], [1136, 1, 180])

    def test_inherited_value_is_tested_before_the_first_local_store(self):
        cases = probe.analyze(self.native, self.rows)
        for value in (1136, 1392):
            key = f"waterline-{value}"
            self.assertIsNone(cases[key]["firstPublication"])
            self.assertEqual(cases[key]["first"]["line"], dict(visit=1, cpu=1264, managed=1263))
            self.assertEqual(cases[key]["first"]["wait"], dict(visit=1, cpu=180, managed=0))
            self.assertEqual([r[2] for r in self.native[key]], [value]*4)
            self.assertEqual([r[1] for r in self.native[key]], [1264*256]*4)
        for value in (0, 1135, 1137):
            trial = cases[f"waterline-{value}"]
            self.assertEqual(trial["firstPublication"], 1)
            self.assertFalse(trial["first"])

    def test_invalid_preconditions_or_inconsistent_publication(self):
        bad = deepcopy(self.native)
        bad["waterline-1136"][0][2] = 1135
        with self.assertRaisesRegex(ValueError, "starting waterline"):
            probe.analyze(bad, self.rows)
        bad = deepcopy(self.native)
        bad["waterline--1"][1][2] = 1264
        with self.assertRaisesRegex(ValueError, "publication"):
            probe.analyze(bad, self.rows)
        changed = deepcopy(self.rows)
        del changed["waterline--1"][42]
        with self.assertRaisesRegex(ValueError, "4601"):
            probe.analyze(self.native, changed)


if __name__ == "__main__":
    unittest.main()
