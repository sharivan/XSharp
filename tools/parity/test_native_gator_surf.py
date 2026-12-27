"""Measured Wheel Gator launch, scheduling and admission controls."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_gator_surf as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class GatorSurfComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rows = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.rows, cls.managed)

    def test_order_alone_and_then_retained_speed(self):
        docs = study.documents(self.rows, self.managed, self.hashes)
        study.asm.verify(docs, study.DEST)
        for key, changed, y in (("before", 130, 181), ("after", 167, 191)):
            result = self.results[f"gator2-surf-{key}"]
            self.assertEqual((result["count"], result["changedRows"], result["first"]), (194, 194, 787))
            self.assertEqual(result["changedLiveCenters"], changed)
            self.assertEqual(result["different"], dict(t=0, phase=2, x256=80, y256=y, horizontal=1,
                                                        upward=51, timer=0, delay=12, holds=0))
        self.assertEqual(self.rows["gator2-surf-before"], self.managed["gator2-surf-retain"])
        self.assertEqual(self.results["gator2-surf-retain"]["changedRows"], 0)
        cpu = self.rows["gator2-surf-before"]
        managed = self.managed["gator2-surf-before"]
        self.assertEqual((cpu[0][5], managed[0][5]), (832, 0))
        self.assertEqual((cpu[1][3] & 255, managed[1][3] & 255), (128, 192))
        for t, phase, other in ((889, 8, 6), (900, 10, 8), (933, 12, 12), (979, 0, 0)):
            self.assertEqual((cpu[t-787][1], managed[t-787][1]), (phase, other))
        self.assertEqual(cpu[933-787][2] - managed[933-787][2], 832)
        self.assertEqual((cpu[-1][2] & 255, cpu[-1][3] & 255), (64, 128))
        self.assertEqual((managed[-1][2] & 255, managed[-1][3] & 255), (0, 192))

    def test_lure_runs_or_retires_before_snap(self):
        clear, blocked, cursor = ("gator2-surf-" + s for s in study.cpu.LURES)
        self.assertEqual(self.rows[clear], self.managed[clear])
        self.assertEqual(self.managed[clear], self.managed[blocked])
        self.assertEqual(self.rows[blocked], self.rows[cursor])
        for key in (blocked, cursor):
            self.assertEqual((self.results[key]["changedRows"], self.results[key]["first"]), (3, 1134))
            self.assertEqual(self.results[key]["different"]["holds"], 3)
            self.assertEqual([r[1] for r in self.rows[key]], [0, 0, 0])
        self.assertEqual([r[1] for r in self.managed[cursor]], [2, 6, 6])
        self.assertEqual(self.managed[cursor][1][1:], self.managed[clear][0][1:])

    def test_incomplete_clocks_and_invalid_states_are_rejected(self):
        for case in study.CASES:
            with self.subTest(case=case), self.assertRaises(ValueError):
                study.analyze(self.rows, {**self.managed, case: self.managed[case][1:]})
        for index, bad in ((0, 788), (1, 3), (2, 1 << 24), (3, -1), (4, -32769), (5, 32768),
                           (6, 256), (7, -1), (8, 0), (8, True)):
            with self.subTest(index=index), self.assertRaises(ValueError):
                changed = deepcopy(self.managed)
                changed["gator2-surf-before"][0][index] = bad
                study.analyze(self.rows, changed)
        with self.assertRaises(ValueError):
            study.analyze(self.rows, {})


if __name__ == "__main__":
    unittest.main()
