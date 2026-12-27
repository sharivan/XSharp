"""Recorded Batton opening comparison and optional native controller replay."""
from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_batton_opening as report
import native_visit_reports as visits


class BattonOpeningComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.measured, cls.hashes = visits.recorded(report.DEST, report.CASES)
        cls.samples = {k: [] for k in report.CASES}
        with (report.DEST / "native.csv").open(encoding="utf-8", newline="") as f:
            rows = csv.reader(f)
            if next(rows) != ["case", *report.COLUMNS]:
                raise ValueError("Unexpected Batton opening record header")
            for key, *values in rows:
                cls.samples[key].append(list(map(int, values)))
        cls.result = report.analyze(cls.samples, cls.measured)

    def test_first_update_on_spawn_yields_aligned_flight_and_earlier_pose(self):
        for marker, mismatches in ((14, [158, 159, 160, 185]), (15, [*range(245, 261), 272]),
                                   (17, [1, 2]), (19, [1, 2, 28])):
            key = f"bat_{marker}_current"
            item = self.result[key]
            self.assertEqual(item["native"], item["managed"])
            self.assertEqual(item["changed"], mismatches)
            self.assertEqual(item["positionChanges"], [])
            self.assertEqual(item["poseChanges"], [260] if marker == 15 else [])
            self.assertEqual(item["fields"]["remaining"], len(mismatches))
        self.assertEqual(self.samples["bat_15_current"][15][4:6], [1, 0])
        self.assertEqual(self.measured["bat_15_current"][15][4:6], [2, 1])

    def test_one_visit_later_starts_bone_movement_late_but_matches_m501(self):
        self.assertEqual(self.samples["bat_17_next"], self.measured["bat_17_next"])
        for marker, start, stop in ((14, 187, 204), (15, 274, 307), (19, 30, 71)):
            item = self.result[f"bat_{marker}_next"]
            self.assertEqual(item["native"]["wake"], item["managed"]["wake"])
            self.assertEqual((item["native"]["movement"], item["managed"]["movement"]), (start, start+1))
            self.assertEqual(item["positionChanges"], list(range(start, stop+1)))

    def test_reject_invalid_inputs_and_misaligned_cases(self):
        with self.assertRaisesRegex(ValueError, "scenario"):
            report.analyze(self.samples, {})
        with self.assertRaisesRegex(ValueError, "visits"):
            report._check(14, self.samples["bat_14_current"][1:])
        for key, index, value, text in (("bat_14_next", 10, 0, "position"),
                                        ("bat_15_next", 12, 1640, "Unpaired"),
                                        ("bat_17_current", 13, 0, "approach"),
                                        ("bat_19_current", 4, -1, "actor field")):
            modified = deepcopy(self.measured)
            modified[key][0][index] = value
            with self.assertRaisesRegex(ValueError, text):
                report.analyze(self.samples, modified)
        native = deepcopy(self.samples)
        native["bat_14_next"][3][4] = 8
        with self.assertRaisesRegex(ValueError, "histories"):
            report.analyze(native, self.measured)

    def test_regenerate_from_measured_inputs(self):
        report.asm.verify(report.documents(self.samples, self.measured, self.hashes), report.DEST, False)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
    def test_replay_native_visits(self):
        self.assertEqual(report.native(), self.samples)


if __name__ == "__main__":
    unittest.main()
