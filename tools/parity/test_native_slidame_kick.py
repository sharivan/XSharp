"""Compare fresh Jump after X2 Slidame field displacement."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_slidame_kick as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SlidameKickComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rows = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.rows, cls.managed)

    def test_grid_controls_and_contact_only_wall_kicks(self):
        study.asm.verify(study.documents(self.rows, self.managed, self.hashes), study.DEST)
        for key, (visit, side, delta) in study.TRIALS.items():
            with self.subTest(visit=visit, side=side, distance=delta):
                rom, host = self.rows[key][0], self.managed[key][0]
                self.assertEqual(host[9], rom[9])
                self.assertEqual(host[3:6], rom[3:6])
                self.assertEqual(host[7], rom[7])
                grid = visit in (181, 213)
                self.assertEqual((rom[10], host[10]), (int(grid or delta < 18), int(grid)))
                expected = []
                if grid and delta == 12:
                    self.assertEqual((host[6], host[8]), (550, 550))
                    expected = ["beforeY", "afterY"]
                if not grid and delta < 18:
                    expected = ["kick"]
                self.assertEqual(self.results[key]["differences"], expected)

    def test_reject_malformed_kick_records(self):
        for key in study.CASES:
            with self.subTest(case=key), self.assertRaises(ValueError):
                study.analyze(self.rows, {**self.managed, key: []})
        for i, value in ((0, 181), (1, 0), (2, 18), (3, 0), (4, -1), (5, 65536),
                         (6, True), (7, -1), (8, -1), (9, 2048), (10, 2)):
            with self.subTest(column=i), self.assertRaises(ValueError):
                bad = deepcopy(self.managed)
                bad["slidame-kick-196-1-17"][0][i] = value
                study.analyze(self.rows, bad)
