"""Recorded Mandrill dash comparison and optional native controller replay."""
from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_mandrill_dash as report
import native_visit_reports as visits


class MandrillDashComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.measured, cls.hashes = visits.recorded(report.DEST, report.CASES)
        cls.samples = {k: [] for k in report.CASES}
        with (report.DEST / "native.csv").open(encoding="utf-8", newline="") as f:
            rows = csv.reader(f)
            if next(rows) != ["case", *report.COLUMNS]:
                raise ValueError("Unexpected Mandrill dash record header")
            for key, *values in rows:
                cls.samples[key].append(list(map(int, values)))
        cls.result = report.analyze(cls.samples, cls.measured)

    def test_shape_changes_side_probe_before_committed_motion(self):
        for side, native, live, first in (
                ("left", (470, 7488, [7580, 926]), (471, 7481, [7587, 902]), 470),
                ("right", (461, 7615, [7556, 926]), (463, 7622, [7549, 902]), 461)):
            item = self.result[f"dash_{side}_live"]
            self.assertEqual((item["firstDifference"], item["firstPosition"]), (434, first))
            for name, data in (("native", native), ("managed", live)):
                self.assertEqual(item[name], dict(first=434, impact=data[0], x=data[1]*256, probe=data[2]))
            self.assertEqual(item["fields"]["fist"], 0)
            self.assertEqual(item["fields"]["marker"], 0)
            self.assertEqual(item["fields"]["shake"], 2)

    def test_tie_and_the_three_measured_field_controls(self):
        self.assertEqual(self.result["dash_tie_live"]["managed"],
                         dict(first=None, impact=460, x=7632*256, probe=None))
        for key in (*[k for k in report.CASES if k.endswith("_fields")], "dash_tie_live"):
            self.assertEqual(self.samples[key], self.measured[key])
            self.assertEqual(self.result[key]["differences"], 0)

    def test_invalid_and_mismatched_controls(self):
        with self.assertRaisesRegex(ValueError, "scenario"):
            report.analyze({}, self.measured)
        for index, field, value, reason in ((0, 1, 0, "entrance"), (0, 2, 0, "entrance"),
                                            (1, 10, 1, "without a stride"), (1, 9, 2, "state"),
                                            (4, 10, 7700, "measured cells"), (4, 12, 0, "sweep"),
                                            (1, 4, 1, "windup"), (40, 8, 0, "impact")):
            edited = deepcopy(self.measured)
            edited["dash_left_fields"][index][field] = value
            with self.subTest(field=field), self.assertRaisesRegex(ValueError, reason):
                report.analyze(self.samples, edited)
        samples = deepcopy(self.samples)
        samples["dash_left_fields"][4][10] += 1
        with self.assertRaisesRegex(ValueError, "histories"):
            report.analyze(samples, self.measured)

    def test_regenerate_from_recorded_inputs(self):
        report.asm.verify(report.documents(self.samples, self.measured, self.hashes), report.DEST, False)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
    def test_replay_native_visits(self):
        self.assertEqual(report.native(), self.samples)


if __name__ == "__main__":
    unittest.main()
