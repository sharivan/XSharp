"""Validate X2 Sole Solar and the weather queue publication boundary."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_solar_light as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SolarLightComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.samples, cls.managed)

    def test_first_charge_and_phase_divergences(self):
        study.asm.verify(study.documents(self.samples, self.managed, self.hashes), study.DEST)
        for key, (x, mode) in study.TRIALS.items():
            with self.subTest(case=key):
                item = self.results[key]
                a, b = item["cpu"], item["managed"]
                first = item["firstDifference"]
                self.assertEqual(a["light"], [[1, 1], [2, 0], [119, 1], [203, 2]])
                self.assertEqual(a["launches"], [305, 325] if x == 904 else [])
                self.assertEqual(a["markers"], [t-1 for t in a["launches"]])
                self.assertEqual(b["markers"], [t-1 for t in b["launches"]])
                self.assertFalse({"candidate", "region"} & first.keys())
                if mode == 1:
                    self.assertEqual(first, {})
                    self.assertEqual(item["differingFields"], {})
                    self.assertEqual(a, b)
                    continue
                if mode == 0:
                    self.assertEqual(first["strength"], dict(visit=142, cpu=1, managed=0))
                    self.assertEqual(first["charge"], dict(visit=143, cpu=3, managed=6))
                    self.assertEqual(first["phase"], dict(visit=185, cpu=5, managed=6))
                    self.assertEqual(b["launches"], [212, 232, 252] if x == 904 else [206, 305])
                elif mode == 2:
                    self.assertEqual(item["differingFields"]["light"], 3)
                    self.assertEqual(first["charge"], dict(visit=202, cpu=180, managed=178 if x == 904 else 177))
                    self.assertEqual(first["phase"]["visit"], 278 if x == 904 else 202)
                    self.assertEqual(b["launches"], [307, 327] if x == 904 else [])
                else:
                    self.assertEqual(first["charge"], dict(visit=203, cpu=181 if x == 904 else 180, managed=183))
                    self.assertEqual(first["phase"]["visit"], 228 if x == 904 else 203)
                    self.assertEqual(b["launches"], [255, 275] if x == 904 else [249])

    def test_reject_invalid_schedule_fields(self):
        key = study.CASES[0]
        for col, value in enumerate((2, 3, 1, 4, 16, -1, 17, 2, 256, True, 94)):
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
