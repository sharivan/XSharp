"""Verify the recorded X1 deck and event capacity comparison."""
from copy import deepcopy
import csv
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_bee_capacity as report
import native_visit_reports as visits


class ImpactComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.observations, cls.hashes = visits.recorded(report.DEST, report.CASES)
        cls.samples = {key: [] for key in report.CASES}
        with (report.DEST / "native.csv").open(encoding="utf-8", newline="") as f:
            reader = csv.reader(f)
            if next(reader) != ["case", *report.bee.COLUMNS]:
                raise ValueError("Unexpected native header")
            for key, *row in reader:
                cls.samples[key].append(list(map(int, row)))

    def test_managed_boundaries_and_positive_controls(self):
        r = report.analyze(self.samples, self.observations)
        for clip, contact, landed, bounce, retirement in ((0, 24, 82, 86, 107), (1, 22, 73, 78, 98)):
            for objects, events, slot in ((0, 0, 0x1628), (15, 0, 0x18F8), (0, 15, 0x1628)):
                trial = r[f"bee_{clip}_{objects}_{events}"]
                self.assertIsNone(trial["firstDifference"])
                for key in ("native", "managed"):
                    a = trial[key]
                    self.assertEqual((a["birth"], a["slot"], a["landed"], a["bounce"], a["retired"]),
                                     (contact, slot, landed, bounce, retirement))
            full = r[f"bee_{clip}_16_0"]
            self.assertEqual(full["native"]["bounce"], 30 - 2 * clip)
            self.assertEqual(full["native"]["bounceY"], 352 + 32 * clip)
            self.assertEqual(full["native"]["birth"], -1)
            blocked = r[f"bee_{clip}_0_16"]
            self.assertEqual(blocked["native"]["bounce"], 148 - 8 * clip)
            self.assertEqual(blocked["native"]["bounceY"], 896)
            self.assertEqual(blocked["native"]["landed"], -1)

    def test_first_difference_respects_each_event_and_the_length_of_the_trace(self):
        reference = self.samples["bee_0_0_0"]
        trial = deepcopy(reference)
        trial[23][7] = -1
        self.assertEqual(report._first(reference, trial, report.bee.COLUMNS),
                         dict(age=24, fields=["birth"], native=24, managed=-1))
        self.assertIsNone(report._first(reference, trial, report.bee.COLUMNS[:7]))
        self.assertEqual(report._first(reference, reference[:-1], report.bee.COLUMNS),
                         dict(age=107, fields=["visits"], native=107, managed=106))

    def test_bad_phases_occupancy_or_timestamps_cannot_become_matches(self):
        for row, index, value in ((0, 0, 0), (0, 1, 12), (0, 2, 8), (0, 6, 17),
                                  (0, 7, 2), (0, -2, 16), (0, -1, 15), (2, 1, 0)):
            with self.subTest(row=row, index=index):
                trial = deepcopy(self.observations)
                trial["bee_0_15_0"][row][index] = value
                with self.assertRaises(ValueError):
                    report.analyze(self.samples, trial)

    def test_recorded_files_are_consistent(self):
        files = report.documents(self.samples, self.observations, self.hashes)
        for name, value in files.items():
            self.assertEqual((report.DEST / name).read_text(encoding="utf-8"), value)


if __name__ == "__main__":
    unittest.main()
