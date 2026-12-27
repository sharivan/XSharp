"""Validate X2 Sole Solar and projectile flight, player contact and retirement."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_solar_flight as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SolarFlightComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.samples, cls.managed)

    def test_player_contact_and_empty_terrain_controls(self):
        study.asm.verify(study.documents(self.samples, self.managed, self.hashes), study.DEST)
        for key, (kind, left, light, mode) in study.TRIALS.items():
            with self.subTest(case=key):
                item = self.results[key]
                a, b = item["cpu"], item["managed"]
                diff = item["firstDifference"]
                self.assertFalse({"heading", "power", "vx256", "vy256", "y256"} & diff.keys())
                self.assertEqual(item["compared"], min(a["retirement"], b["retirement"]))
                self.assertEqual(a["finalHP"], b["finalHP"])
                if mode:
                    self.assertIsNone(a["contact"])
                    self.assertIsNone(b["firstTouch"])
                    self.assertIsNone(b["firstRequest"])
                    self.assertEqual(b["finalHP"], 16)
                    self.assertEqual(a["retirement"], b["retirement"])
                    if kind == 8:
                        self.assertEqual(a["retirement"], 72 if left else 201)
                        self.assertEqual(diff, {})
                        self.assertEqual(item["differingFields"], {})
                else:
                    self.assertEqual(b["firstTouch"], 30 if kind == 8 else 12)
                    self.assertEqual(b["firstRequest"], b["firstTouch"]+1)
                    self.assertEqual(b["firstRequest"], b["contact"])
                    self.assertEqual(diff["hp"]["age"], a["contact"])
                    if kind == 8:
                        self.assertEqual((a["contact"], a["retirement"], a["finalHP"]), (29, 29, 14))
                        self.assertEqual(b["retirement"], 72 if left else 201)
                        self.assertEqual(diff["active"], dict(age=29, cpu=0, managed=1))
                    else:
                        self.assertEqual(a["contact"], 11 if light else 9)
                        self.assertEqual((a["retirement"], b["retirement"]), (48+left, 13))
                        self.assertEqual(diff["active"], dict(age=13, cpu=1, managed=0))
                        self.assertEqual(b["finalHP"], 13 if light else 11)

    def test_beam_frame_and_the_last_move(self):
        for key, (kind, left, light, mode) in study.TRIALS.items():
            if kind != 7:
                continue
            item = self.results[key]
            a, b = item["cpu"], item["managed"]
            self.assertEqual(a["frames"], [18] if light else [19, 20, 21, 22])
            self.assertEqual(b["frames"], [18])
            diff = item["firstDifference"]
            if light:
                self.assertNotIn("frame", diff)
            else:
                self.assertEqual(diff["frame"], dict(age=1, cpu=19, managed=18))
            if mode == 1:
                self.assertEqual(a["retirement"], 48 + left)
                self.assertNotIn("x256", diff)
            elif mode == 2:
                self.assertEqual(a["retirement"], 97)
                self.assertEqual(diff["x256"]["age"], 97)
                self.assertEqual(item["differingFields"]["x256"], 1)
                self.assertEqual(a["finalX256"]-b["finalX256"], -1024 if left else 1024)

    def test_reject_missing_terminal_and_malformed_fields(self):
        key = study.CASES[0]
        for i, value in enumerate((2, 212, -1, 2048*256, -1025, 1025, 55, 5, 17, 0, 8192, 8, 3)):
            data = deepcopy(self.managed)
            data[key][0][i] = value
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
