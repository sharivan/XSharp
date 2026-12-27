"""Validate X2 departure particles, RNG and the first independent companion step."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_croaker_retreat as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CroakerRetreatComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.samples, cls.managed)

    def test_departure_and_bounded_small_pool(self):
        study.asm.verify(study.documents(self.samples, self.managed, self.hashes), study.DEST)
        for key, budget in study.TRIALS.items():
            with self.subTest(free=budget):
                data = self.results[key]
                first, totals = data["firstDifference"], data["differingFields"]
                native, host = data["cpu"], data["managed"]
                self.assertFalse({"body", "retreat", "candidate"} & first.keys())
                self.assertEqual((native["firstContact"], host["firstContact"]), (22, 203))
                self.assertEqual((native["firstOrphan"], host["firstOrphan"]), (204, 203))
                self.assertEqual((native["lastChild"], host["lastChild"]), (213, 212))
                self.assertEqual((native["requests"], host["requests"]), ([203, 215], []))
                self.assertEqual(first["y"], dict(tick=203, cpu=884*256, managed=884*256+64))
                self.assertEqual(first["vy"], dict(tick=203, cpu=0, managed=64))
                self.assertEqual(totals["contacts"], 182)
                self.assertEqual(totals["child"], 1)
                self.assertEqual(totals["orphan"], 2)
                self.assertEqual((native["departureRolls"], host["departureRolls"]),
                                 ({39: 46, 1: 12, 0: 0}[budget], 0))
                self.assertEqual((native["minFree"], host["minFree"]), (max(0, budget-4), budget))
                self.assertEqual((native["finalSeed"], host["finalSeed"]),
                                 ({39: 0x03A1, 1: 0x2A6D, 0: 0x1756}[budget], 0x1756))
                if budget:
                    self.assertEqual(first["rng"], dict(tick=24, cpu=0x2A55, managed=0x5A1D))
                    self.assertEqual(totals["rng"], 193)
                    self.assertEqual(totals["draws"], 23 if budget == 39 else 6)
                else:
                    self.assertFalse({"rng", "draws", "free"} & first.keys())

    def test_reject_missing_children_bad_headers_and_truncation(self):
        key = study.CASES[0]
        for col, value in ((0, 22), (1, 2), (2, 181), (5, 1), (6, 0), (9, 65536), (10, True), (12, 41)):
            data = deepcopy(self.managed)
            data[key][0][col] = value
            with self.assertRaises(ValueError):
                study.analyze(self.samples, data)
        data = deepcopy(self.managed)
        data[key].pop()
        with self.assertRaises(ValueError):
            study.analyze(self.samples, data)
        del data[key]
        with self.assertRaises(ValueError):
            study.analyze(data, self.managed)


if __name__ == "__main__":
    unittest.main()
