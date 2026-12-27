"""Validate X2 projectile ownership, recycled positions and both clock phases."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_croaker_volley as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CroakerVolleyComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.samples, cls.managed)

    def test_slots_recycled_fractions_and_phase(self):
        study.asm.verify(study.documents(self.samples, self.managed, self.hashes), study.DEST)
        for key, (sign, mask, recycled, bias) in study.TRIALS.items():
            with self.subTest(key=key):
                data = self.results[key]
                free = [i for i in range(8) if mask & (1 << i)][:3]
                self.assertEqual(data["nativeLaunch"], [len(free), mask-sum(1 << i for i in free)])
                self.assertEqual(data["managedLaunch"], [3, mask])
                first = data["firstDifference"]
                self.assertNotIn("logic", first)
                self.assertNotIn("cues", first)
                self.assertEqual(data["differentVisits"], 98 if recycled else 97 if bias else 100)
                if len(free) < 3:
                    self.assertEqual(first["admitted"], dict(visit=87, cpu=len(free), managed=3))
                for i, slot in enumerate(free):
                    for key_field in ("vx", "vy", "timer", "alive"):
                        self.assertNotIn(f"{key_field}{i}", first)
                    if bias:
                        self.assertEqual(first[f"draw{i}"], dict(visit=169, cpu=1, managed=0))
                        self.assertEqual(data["differingFields"][f"draw{i}"], 15)
                        for t in range(169, 184):
                            self.assertEqual(self.samples[key][t-87][11+7*i], t % 2)
                            self.assertEqual(self.managed[key][t-87][11+7*i], 1-t % 2)
                    else:
                        self.assertNotIn(f"draw{i}", first)
                    if not recycled and (bias or i == 2):
                        self.assertNotIn(f"x{i}", first)
                        self.assertNotIn(f"y{i}", first)
                        continue
                    dx = 16+16*slot if recycled else (32*sign & 255, 96*sign & 255)[i]
                    dy = 240-16*slot if recycled else (160, 128)[i]
                    for name, origin, delta in (("x", 432*256, dx), ("y", 938*256, dy)):
                        self.assertEqual(first[f"{name}{i}"],
                                         dict(visit=87 if recycled else 222, cpu=origin+delta, managed=origin))
                        self.assertEqual(data["differingFields"][f"{name}{i}"], 98 if recycled else 3)

    def test_invalid_pool_counts_clocks_and_missing_fields(self):
        key = study.CASES[0]
        for i, col, value in ((1, 0, 87), (1, 1, 256), (1, 3, 4), (1, 4, -1), (1, 5, 32768),
                              (1, 7, -1), (1, 9, 256), (1, 10, True), (1, 11, 2), (100, 5, 0)):
            data = deepcopy(self.managed)
            data[key][i][col] = value
            with self.assertRaises(ValueError):
                study.analyze(self.samples, data)
        for partial in ({}, {key: self.managed[key]}):
            with self.assertRaises(ValueError):
                study.analyze(partial, self.managed)


if __name__ == "__main__":
    unittest.main()
