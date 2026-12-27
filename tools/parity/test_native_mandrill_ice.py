"""Recorded Mandrill ice comparison and optional native controller replay."""
from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_mandrill_ice as report
import native_visit_reports as visits


class MandrillIceComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.measured, cls.hashes = visits.recorded(report.DEST, report.CASES)
        cls.samples = {k: [] for k in report.CASES}
        with (report.DEST / "native.csv").open(encoding="utf-8", newline="") as f:
            rows = csv.reader(f)
            if next(rows) != ["case", *report.COLUMNS]:
                raise ValueError("Unexpected Mandrill ice record header")
            for key, *values in rows:
                cls.samples[key].append(list(map(int, values)))
        cls.result = report.analyze(cls.samples, cls.measured)

    def test_only_side_y_samples_differ_in_production(self):
        for key, data in self.result.items():
            expected = {"ice_ground_live": 49, "ice_air_live": 9, "ice_charged_live": 49}.get(key, 0)
            self.assertIsNone(data["firstStateDifference"])
            self.assertEqual(data["differentVisits"], expected)
            self.assertEqual(data["firstDifference"], 451 if expected else None)
            changed = {field: n for field, n in data["fields"].items() if n}
            self.assertEqual(changed, {"probeY2": expected, "probeY3": expected} if expected else {})
        original = self.samples["ice_ground_live"][21]
        live = self.measured["ice_ground_live"][21]
        self.assertEqual(original[18:24], [7613, 923, 7613, 902, 7613, 944])
        self.assertEqual(live[18:24], [7613, 923, 7613, 894, 7613, 952])

    def test_timing_with_ground_and_air_contacts(self):
        for name, hit, landing, thaw, burst, draw in (
                ("ground", 550, 506, 612, 624, [550, 654]),
                ("charged", 550, 506, 612, 624, [550, 654]),
                ("air", 460, 482, 522, 534, [564])):
            data = self.result[f"ice_{name}_live"]
            for side in ("native", "managed"):
                row = data[side]
                self.assertEqual((row["startFreeze"], row["landing"], row["startThaw"],
                                  row["burst"], row["choice"]), (hit, landing, thaw, burst, draw))
        self.assertEqual(self.result["ice_air_live"]["controls"]["managedContactColumns"], {"460": 14})
        self.assertEqual(self.result["ice_charged_live"]["controls"]["managedContactColumns"], {"550": 23})
        self.assertEqual(self.result["ice_empty_live"]["controls"]["managedContactColumns"], {})

    def test_repeated_primary_is_a_branch_of_the_single_hit_run(self):
        for t, hp, substate, hit_timer, draw in (
                (609, 29, 4, 0, -1), (610, 26, 4, 59, -1),
                (653, 26, 8, 59, -1), (654, 26, 0, 59, 6)):
            key = f"ice_again{t}_live"
            controls = self.result[key]["controls"]
            self.assertEqual(controls["managedContactColumns"], {"550": 14, str(t): 14})
            for source in (self.samples, self.measured):
                row, = source[key]
                self.assertEqual((row[0], row[6], row[7], row[9], row[10], row[13]),
                                 (t, 10, substate, hit_timer, hp, draw))

    def test_reject_missing_visits_bad_points_and_unpaired_controls(self):
        for i, field, value, reason in (
                (2, 0, 430, "Invalid visit"), (2, 1, 0, "windup"),
                (3, 17, 7, "terrain samples"), (3, 19, 5, "terrain samples"),
                (21, 18, 0, "Outside measured"), (22, 11, 0, "ice state")):
            changed = deepcopy(self.measured)
            changed["ice_air_fields"][i][field] = value
            with self.subTest(i=i, field=field), self.assertRaisesRegex(ValueError, reason):
                report.analyze(self.samples, changed)
        samples = deepcopy(self.samples)
        samples["ice_ground_fields"][21][2] += 1
        with self.assertRaisesRegex(ValueError, "histories"):
            report.analyze(samples, self.measured)

    def test_regenerate_from_recorded_inputs(self):
        report.asm.verify(report.documents(self.samples, self.measured, self.hashes), report.DEST, False)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
    def test_replay_native_visits(self):
        self.assertEqual(report.native(), self.samples)


if __name__ == "__main__":
    unittest.main()
