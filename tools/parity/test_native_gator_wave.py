"""Boundary and replay checks for the X2 Wheel Gator comparison."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_gator_wave as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class GatorWaveComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rows = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.rows, cls.managed)

    def test_approach_and_two_separate_admission_conditions(self):
        docs = study.documents(self.rows, self.managed, self.hashes)
        study.asm.verify(docs, study.DEST)
        self.assertEqual(self.results["gator2-approach"]["changedRows"], 0)
        self.assertEqual(self.managed["gator2-crossing"], self.managed["gator2-waiting"])
        for case in ("gator2-crossing", "gator2-waiting"):
            result = self.results[case]
            self.assertEqual((result["count"], result["changedRows"], result["first"]), (146, 146, 204))
            self.assertEqual((result["firstLanding"], result["different"]["ring"]), (216, 140))
            self.assertEqual(self.rows[case][-1][:11], [349, 0, 0, 92, 10, 5, 65071, 18, 253, 1469, 0])
            self.assertEqual(self.managed[case][-1][:11], [349, 0, 0, 126, 4, 5, 65581, 45, 0, 1472, 0])

    def test_edge_on_the_zeroing_call_preserves_the_previous_wave(self):
        for case in ("gator2-held", "gator2-three", "gator2-five"):
            self.assertEqual(self.results[case]["changedRows"], 0)
        for case in ("gator2-four", "gator2-swap"):
            result = self.results[case]
            self.assertEqual((result["changedRows"], result["first"], result["firstLanding"]), (46, 684, 705))
            self.assertEqual(result["different"], dict(t=0, pressed=0, delay=4, cursor=46, phase=2, profile=1,
                                                        height256=45, velocity=46, sample=11, landing=11, wave=0, ring=46))
            a, b = self.rows[case], self.managed[case]
            self.assertEqual((a[4][2:4], b[4][2:4]), ([4, 66], [0, 64]))
            self.assertEqual(a[4][11:], a[3][11:])
            self.assertEqual((a[25][8:10], b[25][8:10]), ([248, 1464], [249, 1465]))

    def test_reject_partial_and_inconsistent_trials(self):
        for key in study.CASES:
            with self.subTest(truncated=key), self.assertRaises(ValueError):
                study.analyze(self.rows, {**self.managed, key: self.managed[key][1:]})
        for index, bad in ((0, 683), (1, 32), (2, 5), (3, 127), (4, 1), (5, 6), (6, -1), (7, 32768),
                           (8, 256), (9, 1), (10, True), (11, 1 << 31)):
            with self.subTest(index=index), self.assertRaises(ValueError):
                rows = deepcopy(self.managed)
                rows["gator2-swap"][4][index] = bad
                study.analyze(self.rows, rows)
        with self.assertRaises(ValueError):
            study.analyze(self.rows, {})


if __name__ == "__main__":
    unittest.main()
