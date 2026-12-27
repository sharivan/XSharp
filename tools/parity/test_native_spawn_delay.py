"""Check X1 checkpoint comparisons, including the absent-map control."""
from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_spawn_delay as report
import native_visit_reports as visits


class SpawnDelayComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.observed, cls.hashes = visits.recorded(report.DEST, report.CASES)
        cls.samples = {}
        with (report.DEST / "native.csv").open(encoding="utf-8", newline="") as f:
            rows = csv.reader(f)
            if next(rows) != ["case", *report.COLUMNS]:
                raise ValueError("Unexpected spawn header")
            for name, *values in rows:
                key = tuple(map(int, name.removeprefix("spawn_delay_").split("_")))
                cls.samples.setdefault(key, []).append(list(map(int, values)))
        cls.results = report.analyze(cls.samples, cls.observed)

    def test_explicit_maps_match_the_strict_profile_through_the_pose_change(self):
        for (s, i), d in report.GUARD.items():
            strict = report._key(s, i, d, 1, 1)
            self.assertEqual(self.samples[s, i, d], self.observed[strict])
            result = self.results[strict]
            self.assertIsNone(result["firstDifference"])
            self.assertEqual(result["unpairedTicks"], 0)
            c = report.spawn.CONTACT[s][i]
            self.assertEqual(result["managed"]["firstLanding"], c + 1)
            self.assertEqual(self.observed[strict][-1], [c + 1, 0, (8 * c - 1) * 256, 2048, 0, 1, 1, 4])

    def test_standard_physics_first_differs_when_the_delay_reaches_zero(self):
        for (s, i), d in report.GUARD.items():
            result = self.results[report._key(s, i, d, 1, 0)]
            self.assertEqual(result["firstDifference"], d)
            a, b = result["native"], result["managed"]
            self.assertEqual((a["firstWorld"], b["firstWorld"]), (d, d + 1))
            self.assertEqual(a["finalY256"], b["finalY256"])
            on_expiry = (s, i) in ((0, 0), (6, 1))
            self.assertEqual(b["finalVY256"], 0 if on_expiry else 2048)
            self.assertEqual(a["firstLanding"] - b["firstLanding"], int(not on_expiry))
            self.assertEqual(result["fields"]["dy256"], int(on_expiry))
            self.assertEqual(result["unpairedTicks"], int(not on_expiry))

    def test_only_sparse_gaps_catch_the_old_foot(self):
        labels = {(6, 2): (18, 131, 56, 9), (7, 0): (53, 0, 47, None), (11, 5): (262, 203, 88, 13)}
        for (s, i), d in report.GUARD.items():
            sparse = self.results[report._key(s, i, d, 0, 1)]
            if (s, i) not in labels:
                self.assertIsNone(sparse["firstDifference"])
                continue
            old, new, y, landing = labels[s, i]
            cp, material = report._package(s)
            x0, y0 = [int(cp[i]["spawn"][axis]) for axis in ("x", "y")]
            self.assertEqual(material(x0, y0 + 16 + 8 * (d - 1)), (old, 59))
            self.assertEqual(material(x0, y0 + 16 + 8 * d), (new, 0))
            self.assertEqual(sparse["firstDifference"], d)
            self.assertEqual(sparse["managed"]["firstFloor"], d)
            self.assertEqual(sparse["managed"]["firstLanding"], landing)
            self.assertEqual(sparse["managed"]["finalY256"], y * 256)

    def test_forcing_zero_can_move_the_first_floor_test_to_initialization(self):
        for s, i in report.GUARD:
            result = self.results[report._key(s, i, 0, 1, 1)]
            a, b = result["native"], result["managed"]
            self.assertEqual((a["firstWorld"], b["firstWorld"]), (0, 1))
            initial = (s, i) in ((6, 1), (6, 2), (11, 5))
            self.assertEqual((a["firstFloor"] == 0, b["firstFloor"] == 1), (initial, initial))
            if initial:
                self.assertEqual((a["firstLanding"], a["finalY256"]), (1, -256))
                self.assertEqual((b["firstLanding"], b["finalY256"]), (2, 0))

    def test_reject_incomplete_reordered_and_invalid_controls(self):
        with self.assertRaisesRegex(ValueError, "Incomplete"):
            report.analyze(self.samples, {})
        for t, index, value in ((1, 0, 2), (1, 2, True), (3, 4, 15), (2, 6, -1), (4, 7, 4)):
            bad = deepcopy(self.observed)
            bad[report.CASES[0]][t][index] = value
            with self.assertRaises(ValueError):
                report.analyze(self.samples, bad)
        bad = deepcopy(self.observed)
        bad["spawn_delay_7_0_8_0_1"].pop()
        with self.assertRaisesRegex(ValueError, "Missing last"):
            report.analyze(self.samples, bad)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
    def test_every_material_and_tick_from_the_original_image(self):
        fresh = report.native()
        self.assertEqual(fresh, self.samples)
        report.asm.verify(report.documents(fresh, self.observed, self.hashes), report.DEST, False)


if __name__ == "__main__":
    unittest.main()
