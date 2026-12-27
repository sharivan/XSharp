"""Validate Croaker Hopper gate timing and end positions."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_croaker_hop as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CroakerHopComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.samples, cls.managed)

    def test_first_and_second_marker_have_distinct_clocks(self):
        study.asm.verify(study.documents(self.samples, self.managed, self.hashes), study.DEST)
        for key, (x, dx) in study.TRIALS.items():
            with self.subTest(x=x, dx=dx):
                data = self.results[key]
                rom, host = data["cpu"], data["managed"]
                first = data["firstDifference"]
                self.assertEqual(self.samples[key][2][1], self.managed[key][2][1])
                if abs(dx) == 64:
                    self.assertEqual((rom["markers"], host["markers"]), ([8], [8]))
                    self.assertEqual((rom["bodyStarts"], host["bodyStarts"]), ([10], [4]))
                    self.assertEqual((rom["nextDecision"], host["nextDecision"]), (42, 37))
                    self.assertEqual((rom["landings"], host["landings"]), ([31], [26]))
                    self.assertEqual(first["vy"], dict(visit=4, cpu=-768, managed=-704))
                    continue
                self.assertEqual((rom["bodyStarts"], host["bodyStarts"]), ([14, 45], [14, 40]))
                self.assertEqual((rom["markers"], host["markers"]), ([12, 43], [8, 18, 44]))
                self.assertEqual((rom["companionStart"], host["companionStart"]), (13, 9))
                self.assertEqual(first["frame"], dict(visit=7, cpu=3, managed=5))
                self.assertEqual(first["marker"], dict(visit=8, cpu=0, managed=1))
                self.assertEqual(first["vy"], dict(visit=7, cpu=-512, managed=0))
                self.assertEqual(first["y"]["visit"], 27)
                self.assertEqual(self.samples[key][14][4:8], self.managed[key][14][4:8])
                if x == 432:
                    sign = 1 if dx == 0 else -1
                    self.assertEqual(first["y"], dict(visit=27, cpu=948*256+64, managed=946*256+64))
                    self.assertEqual(rom["finalXY"], [432*256+sign*18144, 948*256])
                    self.assertEqual(host["finalXY"], [432*256+sign*20160, 948*256])
                elif dx == 0:
                    self.assertEqual((rom["companionLoss"], host["companionLoss"]), (67, 62))
                    self.assertEqual(rom["finalXY"], host["finalXY"])
                else:
                    self.assertEqual((rom["companionLoss"], host["companionLoss"]), (None, 65))
                    self.assertEqual((rom["nextDecision"], host["nextDecision"]), (81, 77))
                    self.assertEqual(rom["finalXY"], [1313*256+160, 932*256+128])
                    self.assertEqual(host["finalXY"], [1308*256+96, 932*256+192])

    def test_reject_invalid_positions_unfinished_cycles_or_missing_rows(self):
        key = "croaker-hop-432-0"
        with self.assertRaises(ValueError):
            study.analyze(self.samples, {k: v for k, v in self.managed.items() if k != key})
        with self.assertRaises(ValueError):
            study.events(key, self.managed[key][:-1])
        for index, column, value in ((0, 0, 1), (0, 1, 8), (0, 2, 27), (0, 3, False), (0, 4, 0),
                                     (0, 9, 1), (1, 8, 2), (3, 1, 8), (7, 6, 32768), (8, 10, -1)):
            with self.subTest(visit=index, field=column), self.assertRaises(ValueError):
                bad = deepcopy(self.managed[key])
                bad[index][column] = value
                study.events(key, bad)
