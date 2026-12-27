"""Recorded Mandrill ceiling comparison and optional native controller replay."""
from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_mandrill_climb as report
import native_visit_reports as visits


class MandrillClimbComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.measured, cls.hashes = visits.recorded(report.DEST, report.CASES)
        cls.samples = {k: [] for k in report.CASES}
        with (report.DEST / "native.csv").open(encoding="utf-8", newline="") as f:
            rows = csv.reader(f)
            if next(rows) != ["case", *report.COLUMNS]:
                raise ValueError("Unexpected Mandrill ceiling record header")
            for key, *values in rows:
                cls.samples[key].append(list(map(int, values)))
        cls.result = report.analyze(cls.samples, cls.measured)

    def test_initial_side_sample_and_release_timing(self):
        for name, first, original, managed in (
                ("room", None, (587, 7576, 614), (587, 7576, 614)),
                ("right", 539, (539, 7631, 566), (555, 7645, 590)),
                ("left", 547, (547, 7481, 574), (555, 7458, 582))):
            item = self.result[f"climb_{name}_live"]
            self.assertEqual((item["firstDifference"], item["firstPosition"]), (524, first))
            for source, expected in (("native", original), ("managed", managed)):
                observed = item[source]
                self.assertEqual((observed["release"], observed["x"]//256, observed["landing"]), expected)
        room = self.result["climb_room_live"]
        self.assertEqual(room["native"]["firstPoint"], [7604, 815])
        self.assertEqual(room["managed"]["firstPoint"], [7632, 871])

    def test_right_wall_is_sampled_as_a_floor_in_the_live_case(self):
        rows = self.measured["climb_right_live"]
        at = {r[0]: r for r in rows}
        self.assertEqual([r[0] for r in rows if r[4] == 6 and r[10]], [547, 548, 549, 550])
        for t, y in ((547, 830), (548, 815), (549, 799), (550, 783)):
            record = at[t]
            self.assertEqual(record[13], 3 if t < 550 else 1)
            hit = 14 + 2*(record[13]-1)
            self.assertEqual(record[hit:hit+2], [7664 if t < 550 else 7652, y])
        self.assertEqual(at[546][2] - at[550][2], 63*256)
        self.assertEqual(at[550][2], at[555][2])

    def test_individual_and_combined_input_changes(self):
        for name in report.climb.STARTS:
            both = f"climb_{name}_both"
            self.assertEqual(self.samples[both], self.measured[both])
            self.assertEqual(self.result[both]["differences"], 0)
            for mode in ("bias", "fields"):
                self.assertGreater(self.result[f"climb_{name}_{mode}"]["differences"], 0)
        self.assertEqual(self.result["climb_right_bias"]["managed"]["release"], 547)
        self.assertEqual(self.result["climb_left_bias"]["managed"]["release"], 555)
        for side in ("left", "right"):
            self.assertEqual(self.result[f"climb_{side}_fields"]["managed"]["landing"], 556)

    def test_reject_unpaired_traces_invalid_samples_and_stale_markers(self):
        for t, field, value, reason in (
                (431, 0, 430, "Invalid visit"),
                (432, 2, 238200, "pre-sweep history"),
                (524, 8, 1, "old marker"),
                (524, 13, 7, "terrain probe list"),
                (524, 14, 0, "Outside measured"),
                (524, 25, 1, "terrain probe list")):
            changed = deepcopy(self.measured)
            changed["climb_right_fields"][t-430][field] = value
            with self.subTest(t=t, field=field), self.assertRaisesRegex(ValueError, reason):
                report.analyze(self.samples, changed)
        samples = deepcopy(self.samples)
        samples["climb_room_bias"][4][2] += 1
        with self.assertRaisesRegex(ValueError, "histories"):
            report.analyze(samples, self.measured)

    def test_regenerate_from_recorded_inputs(self):
        report.asm.verify(report.documents(self.samples, self.measured, self.hashes), report.DEST, False)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
    def test_replay_native_visits(self):
        self.assertEqual(report.native(), self.samples)


if __name__ == "__main__":
    unittest.main()
