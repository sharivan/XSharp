"""Validate X2 Sole Solar contact and transported player coordinates."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_solar_rider as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SolarRiderComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.samples, cls.managed)

    def test_touch_and_rise_control_first_differences(self):
        study.asm.verify(study.documents(self.samples, self.managed, self.hashes), study.DEST)
        for key, (x, mode) in study.TRIALS.items():
            with self.subTest(case=key):
                item = self.results[key]
                a, b = item["cpu"], item["managed"]
                first = item["firstDifference"]
                self.assertFalse({"light", "phase", "frame", "command"} & first.keys())
                if mode == 1:
                    self.assertEqual(first, {})
                    self.assertEqual(b["launches"], [[206, 883]])
                    self.assertEqual((b["starts"], b["requestCount"]), ([], 0))
                    continue
                self.assertEqual((b["starts"], b["firstRequest"]), ([48], [49, 2]))
                self.assertEqual(b["requestCount"], 457 if x == 1312 else 165 if mode == 0 else 136)
                if mode == 0:
                    self.assertEqual(first["playerY256"], dict(visit=53, cpu=887*256+33, managed=888*256+33))
                if x == 1312:
                    if mode == 2:
                        self.assertEqual(first["playerY256"], dict(visit=143, cpu=860*256+33, managed=859*256+33))
                    self.assertEqual(first["bodyY256"], dict(visit=143, cpu=889*256, managed=888*256))
                    self.assertEqual(first["beamY"], dict(visit=206, cpu=925, managed=883))
                    self.assertEqual(a["bodyRange"], [888*256, 953*256])
                    self.assertEqual(a["launches"], [[206, 925], [305, 930], [404, 888], [503, 919]])
                    self.assertEqual(b["launches"], [[t, 883] for t in (206, 305, 404, 503)])
                    self.assertEqual(b["exits"], [])
                else:
                    if mode == 2:
                        self.assertEqual(first["playerY256"], dict(visit=179, cpu=860*256+33, managed=859*256+33))
                    self.assertEqual(a["playerEnd"], 923*256+33)
                    self.assertEqual((a["launches"], b["launches"]), ([], []))
                    self.assertEqual(b["exits"], [214] if mode == 0 else [185])
                    self.assertEqual(set(first), {"playerY256"})

    def test_reject_invalid_contact_and_beam_fields(self):
        key = study.CASES[0]
        for col, value in enumerate((0, 4, 16, -1, 1 << 24, 17, 19, 888, 8, True, 2)):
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
