"""Validate X2 Sole Solar and the two native slot pools."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_solar_slots as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SolarSlotComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.samples, cls.managed)

    def test_shared_effect_capacity_and_admission_order(self):
        study.asm.verify(study.documents(self.samples, self.managed, self.hashes), study.DEST)
        for key, (e, s, reverse) in study.TRIALS.items():
            with self.subTest(case=key):
                item = self.results[key]
                a, b = item["cpu"], item["managed"]
                first = item["firstDifference"]
                self.assertEqual(b["minimumFree"], [e, s])
                self.assertTrue(all(row[7:9] == [e, s] for row in self.managed[key]))
                self.assertEqual(b["charge"], [None, None] if e < 2 else [142, 142])
                self.assertEqual(a["charge"], [None, None] if e < 3 else [142, 185 if e == 3 else 142])
                if e in (0, 1):
                    self.assertEqual(first["second"], dict(visit=1, cpu=0, managed=1))
                    self.assertEqual("first" in first, not e)
                if e in (2, 3):
                    self.assertEqual(first["second"], dict(visit=142, cpu=4, managed=5))
                    self.assertEqual("first" in first, e == 2)
                if e == 3:
                    self.assertEqual(first["frameB"]["visit"], 191)
                    self.assertEqual(a["beams"], [206 if reverse else 249])
                    self.assertEqual(a["seekers"], [255] if reverse else [212, 232, 252])
                if e < 3:
                    self.assertEqual(a["beams"] + a["seekers"] + b["beams"] + b["seekers"], [])
                    continue
                self.assertEqual(b["beams"], [206])
                self.assertEqual(b["seekers"], [212, 232, 252])
                if e == 39 or (e == 4 and s == 4):
                    self.assertEqual(set(first), {"effectsFree", "shotsFree"})
                    self.assertEqual(first["effectsFree"], dict(visit=1, cpu=e-2, managed=e))
                    self.assertEqual(first["shotsFree"], dict(visit=206, cpu=s-1, managed=s))

    def test_capacity_failure_suppresses_only_the_remaining_launches(self):
        for s in range(5):
            item = self.results[f"solar-slots-4-{s}-0"]
            first = item["firstDifference"]
            self.assertEqual(item["cpu"]["beams"] + item["cpu"]["seekers"], [206, 212, 232, 252][:s])
            self.assertEqual(item["cpu"]["minimumFree"][1], 0)
            self.assertNotIn("second", first)
            self.assertEqual("commandB" in first, not s)
            if not s:
                self.assertEqual(first["commandB"], dict(visit=206, cpu=0, managed=94))
            if s < 4:
                t = [212, 212, 232, 252][s]
                self.assertEqual(first["commandA"], dict(visit=t, cpu=0, managed=19))
                if s < 3:
                    self.assertEqual(first["first"], dict(visit=t+1, cpu=12, managed=10))
                else:
                    self.assertNotIn("first", first)

    def test_reject_invalid_order_and_pool_records(self):
        key = study.CASES[0]
        for col, value in enumerate((2, 16, -1, 17, True, 94, 19, 40, 8, 4, 2)):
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
            study.analyze(self.samples, data)


if __name__ == "__main__":
    unittest.main()
