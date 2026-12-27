"""Regress the field-release distinction on each original-slot pressure control."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_slidame_pressure as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SlidamePressureComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rows = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.rows, cls.managed)

    def test_initialization_and_coincident_stop_controls(self):
        study.asm.verify(study.documents(self.rows, self.managed, self.hashes), study.DEST)
        for key in study.CASES:
            with self.subTest(key=key):
                rom, host = self.rows[key], self.managed[key]
                self.assertEqual([rom[0][i] for i in (4, 8, 10, 14)], [0, 0, 0, 0])
                self.assertEqual([host[0][i] for i in (4, 8, 10, 14)], [2, 3, 2, 3])
                self.assertEqual(rom[1], host[1])
                if key in ("slidame2-0", "slidame2-16", "slidame2-18", "slidame2-38"):
                    self.assertEqual(rom[1:], host[1:])
                    self.assertEqual(self.results[key]["changedRows"], 1)
                    self.assertIsNone(self.results[key]["firstStop"])
                    self.assertIsNone(self.results[key]["firstFieldCount"])

    def test_left_right_and_single_side_pressure(self):
        for key, first, left, right, release, native, host in (
                ("slidame2-1", 107, 40, 44, 150, 6, 0),
                ("slidame2-17", 139, 0, 41, 179, 6, 3)):
            with self.subTest(key=key):
                item = self.results[key]
                self.assertEqual((item["firstStop"], item["firstFieldCount"]), (first, release))
                self.assertEqual((item["cpuFields"], item["managedFields"]), (native, host))
                expected = dict(leftState=1, leftTimer=1, leftStop=left, rightState=1, rightTimer=1,
                                rightStop=right, fields=1)
                self.assertEqual({k: v for k, v in item["different"].items() if v},
                                 {k: v for k, v in expected.items() if v})
                self.assertEqual(self.rows[key][-1][9:16:6], [0, 0])
                self.assertEqual(self.managed[key][-1][9:16:6], [int(bool(left)), 1])

    def test_reject_invalid_pressure_records(self):
        for key in study.CASES:
            with self.subTest(case=key), self.assertRaises(ValueError):
                study.analyze(self.rows, {**self.managed, key: self.managed[key][:-1]})
        for i, bad in ((0, 104), (1, -1), (2, 65536), (3, 1), (4, 8), (7, 10), (8, -1),
                       (9, 2), (10, 3), (13, 10), (14, 41), (15, True), (16, 17)):
            with self.subTest(column=i), self.assertRaises(ValueError):
                wrong = deepcopy(self.managed)
                wrong["slidame2-0"][0][i] = bad
                study.analyze(self.rows, wrong)
