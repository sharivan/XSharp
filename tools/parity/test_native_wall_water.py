"""Validate wall-fluid recording boundaries and observed first changes."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_wall_water as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2WallWaterComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.records, cls.hashes = study.visits.recorded(study.DEST, study.CASES)

    def test_verified_recording(self):
        study.asm.verify(study.documents(self.samples, self.records, self.hashes), study.DEST)

    def test_admission_and_descent(self):
        report = study.analyze(self.samples, self.records)
        self.assertEqual(22, len(report))
        self.assertEqual(12, sum(r["cpu"]["particle"] != r["managed"]["particle"] for r in report.values()))
        for key, r in report.items():
            with self.subTest(case=key):
                y, right = r["y"], r["right"]
                cpu, managed, changes = r["cpu"], r["managed"], r["differentVisits"]
                self.assertEqual((3, 3), (cpu["slide"], managed["slide"]))
                self.assertEqual(39965 if y <= 168 else 35201, cpu["rng11"])
                self.assertEqual(39965 if y <= 174 else 35201, managed["rng11"])
                self.assertEqual(512 if y <= 168 else 256, cpu["vy12"])
                self.assertEqual(512 if y <= 174 else 256, managed["vy12"])
                if y == 160:
                    self.assertEqual({}, changes)
                if y == 168:
                    self.assertEqual((12, 13), (changes["wet"][0], changes["vy"][0]))
                if y == 169:
                    self.assertEqual((3, 11, 12), (changes["wet"][0], changes["rng"][0], changes["y"][0]))
                    self.assertEqual([], cpu["particle"])
                    self.assertEqual([[11, 151 if right else 122, 182, int(not right)]], managed["particle"])
                if y in range(170, 176):
                    self.assertEqual((1, 2), (changes["wet"][0], changes["vy"][0]))
                self.assertFalse({"x", "vx", "slide", "requestedX"} & changes.keys())

    def test_reject_missing_case_bad_clock_and_invalid_water_flag(self):
        key = study.CASES[0]
        for i in range(3):
            records = deepcopy(self.records)
            if i == 0:
                del records[key]
            elif i == 1:
                records[key][1][0] = 1
            else:
                records[key][0][study.MANAGED.index("wet")] = 2
            with self.assertRaises(ValueError):
                study.analyze(self.samples, records)
