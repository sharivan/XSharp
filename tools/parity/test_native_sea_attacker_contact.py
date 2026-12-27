"""Recorded sea attacker contact comparison and optional native controller replay."""
from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_sea_attacker_contact as report
import native_visit_reports as visits


class SeaAttackerContactComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.measured, cls.hashes = visits.recorded(report.DEST, report.CASES)
        cls.samples = {k: [] for k in report.CASES}
        with (report.DEST / "native.csv").open(encoding="utf-8", newline="") as f:
            rows = csv.reader(f)
            if next(rows) != ["case", *report.COLUMNS]:
                raise ValueError("Unexpected sea attacker contact record header")
            for key, *values in rows:
                cls.samples[key].append(list(map(int, values)))
        cls.result = report.analyze(cls.samples, cls.measured)

    def test_neutral_controls_match_and_equality_differs(self):
        self.assertEqual(sum(self.result[k]["rows"] for k in report.ROUTES), 277)
        for last, terminal, gap in ((33, 147, 12), (34, 146, 14), (35, 146, 13)):
            name = f"sea_route{last}"
            item = self.result[name]
            self.assertEqual(item["nativeHits"], [terminal])
            self.assertEqual(item["managedHits"], [] if last == 34 else [terminal])
            self.assertEqual(item["changed"], [146] if last == 34 else [])
            self.assertEqual({k: n for k, n in item["fields"].items() if n},
                             {"contact": 1} if last == 34 else {})
            end = self.samples[name][-1]
            self.assertEqual(end[6]//256 - end[10]//256, gap)
            self.assertEqual(self.samples[name][84-55][1:6], [4, 4, 40, 1, 0])

    def test_axis_and_corner_disagreements_are_all_equalities(self):
        for name in report.EDGES:
            item = self.result[name]
            self.assertEqual(item["rows"], 24)
            self.assertEqual(item["nativeHits"], [t for t in range(1, 25) if t % 3])
            self.assertEqual(item["managedHits"], list(range(1, 25, 3)))
            self.assertEqual(item["changed"], list(range(2, 25, 3)))
            self.assertEqual({k: n for k, n in item["fields"].items() if n}, {"contact": 8})

    def test_reject_missing_shifted_or_mislabelled_cases(self):
        with self.assertRaisesRegex(ValueError, "Expected 92"):
            report._check("sea_route34", self.samples["sea_route34"][1:])
        for key, index, value, text in (("sea_route33", -1, 0, "eligibility"),
                                        ("sea_route35", 10, 1806*256, "target"),
                                        ("sea_sphere_left", 4, 0, "edge"),
                                        ("sea_tall_right", 11, 632*256, "Unpaired")):
            modified = deepcopy(self.measured)
            modified[key][0][index] = value
            with self.assertRaisesRegex(ValueError, text):
                report.analyze(self.samples, modified)

    def test_regenerate_from_measured_inputs(self):
        report.asm.verify(report.documents(self.samples, self.measured, self.hashes), report.DEST, False)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
    def test_replay_native_visits_and_edges(self):
        self.assertEqual(report.native(), self.samples)


if __name__ == "__main__":
    unittest.main()
