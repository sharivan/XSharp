"""Check per-visit Slidame field and terrain observations in ten trials and one clock control."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_slidame_exit as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SlidameExitComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rows = study.native()
        cls.measured, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.rows, cls.measured)

    def test_matching_clocks_and_cumulative_map_digests(self):
        study.asm.verify(study.documents(self.rows, self.measured, self.hashes), study.DEST)
        self.assertEqual(sum(self.results[key]["count"] for key in study.CASES[:-1]), 1049)
        for case in study.CASES[:-1]:
            with self.subTest(case=case):
                self.assertIsNone(self.results[case]["first"])
                self.assertEqual(self.results[case]["changedRows"], 0)
                self.assertEqual(self.rows[case], self.measured[case])
        for case, cells, movement, closure in zip(study.CASES[:5], (278, 336, 376, 328, 384),
                                                   (16, 16, 16, 12, 16), (8, 8, 8, 40, 8), strict=True):
            result = self.results[case]
            self.assertEqual((result["finalCells"], result["movement"], result["closure"]),
                             (cells, movement, closure))
        # The gate may truncate different areas of the field, but the final reset agrees.
        for case in study.CASES[5:]:
            self.assertEqual(self.rows[case][-1][10:], self.rows[study.CASES[0]][-1][10:])

    def test_late_dispatcher_changes_only_the_gate_clock(self):
        normal, late = "slidame-exit-221", study.CASES[-1]
        self.assertEqual(self.rows[late], self.rows[normal])
        result = self.results[late]
        self.assertEqual((result["first"], result["changedRows"]), (221, 1))
        self.assertEqual({k: v for k, v in result["different"].items() if v}, {"movement": 1})
        self.assertEqual((self.measured[normal][1][8], self.measured[late][1][8]), (2, 0))

    def test_reject_incomplete_or_impossible_exit_rows(self):
        for case in study.CASES:
            with self.subTest(case=case), self.assertRaises(ValueError):
                study.analyze(self.rows, {**self.measured, case: self.measured[case][:-1]})
        case = study.CASES[0]
        for i, bad in ((0, 178), (1, 7), (2, -1), (3, 1 << 24), (4, 1), (5, -2), (6, 1 << 24),
                       (7, 17), (8, 3), (9, True), (10, 4097), (11, 1 << 31), (18, -(1 << 31) - 1)):
            with self.subTest(index=i), self.assertRaises(ValueError):
                row = self.measured[case][0].copy()
                row[i] = bad
                study.analyze(self.rows, {**self.measured, case: [row, *self.measured[case][1:]]})
        changed = deepcopy(self.measured)
        changed[case][4][13] ^= 1
        result = study.analyze(self.rows, changed)[case]
        self.assertEqual((result["first"], result["different"]["mapDigest"]), (183, 1))
