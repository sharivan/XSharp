"""Validate the two-toss trajectory and the inclusive return edges."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_croaker_toss as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CroakerTossComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.samples, cls.managed)

    def test_second_return_separates_fractional_copy_from_height_gate(self):
        study.asm.verify(study.documents(self.samples, self.managed, self.hashes), study.DEST)
        for key, (dx, mode) in study.TRIALS.items():
            if key == study.EDGES:
                continue
            with self.subTest(dx=dx, mode=mode):
                data = self.results[key]
                first = data["firstDifference"]
                self.assertEqual(set(first) - {"childY", "returned", "recovering"}, set())
                for side in ("cpu", "managed"):
                    second = 130 if mode == "lower" or side == "cpu" and mode != "clear" else 131
                    self.assertEqual(data[side]["returns"], [42, second])
                    self.assertEqual(data[side]["recoveries"], [43, second+1])
                    self.assertEqual(data[side]["ready"], [1, 90, 179])
                if mode == "clear":
                    self.assertEqual(data["differentVisits"], 0)
                    self.assertEqual(self.samples[key], self.managed[key])
                    continue
                self.assertEqual(first["childY"], dict(visit=43, cpu=900*256+128, managed=900*256))
                y = self.samples[key][129][5]
                self.assertEqual(y, (889 if mode == "lower" else 888)*256+32)
                if mode == "base":
                    self.assertEqual(self.managed[key][129][5], y-128)
                else:
                    self.assertEqual(self.managed[key][129][5], y)
                if mode == "lower":
                    self.assertEqual(set(first), {"childY"})
                else:
                    self.assertEqual(first["returned"], dict(visit=130, cpu=1, managed=0))
                    self.assertEqual(first["recovering"], dict(visit=131, cpu=1, managed=0))

    def test_geometry_disagrees_only_at_the_two_sides_and_top_edge(self):
        edges = self.results[study.EDGES]
        self.assertEqual((edges["nearCPU"], edges["nearManaged"], edges["differentNear"]), (792, 792, []))
        self.assertEqual((edges["returnedCPU"], edges["returnedManaged"]), (403, 348))
        self.assertEqual(edges["managedOnly"], [])
        expected = {(u, h) for u in range(-15, 16) for h in range(13) if abs(u) == 15 or h == 12}
        self.assertEqual(set(edges["cpuOnly"]), expected)

    def test_reject_bad_geometry_and_incomplete_replays(self):
        masks = self.managed[study.EDGES]
        for field, value in ((0, 1), (1, -17), (2, -1), (2, 1 << 26), (3, 1)):
            with self.subTest(field=field), self.assertRaises(ValueError):
                bad = deepcopy(masks)
                bad[0][field] = value
                study._pairs(bad)
        flight = self.managed["croaker-toss-64-base"]
        with self.assertRaises(ValueError):
            study._flight(flight[1:])
        for field, value in ((0, 0), (1, 4), (2, 27), (3, False), (4, 12), (5, -1), (6, 2), (7, 2), (8, 65536)):
            with self.subTest(field=field), self.assertRaises(ValueError):
                bad = deepcopy(flight)
                bad[0][field] = value
                study._flight(bad)
