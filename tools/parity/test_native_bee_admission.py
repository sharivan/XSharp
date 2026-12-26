"""Verify the recorded X1 ship admission and rotor reservation comparison."""
from copy import deepcopy
import csv
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_bee_admission as report
import native_visit_reports as visits


class AdmissionComparison(unittest.TestCase):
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

    def test_recorded_and_controlled_boundaries(self):
        r = report.analyze(self.samples, self.observations)
        self.assertEqual(len(r), 32)
        self.assertEqual(sum(map(len, self.observations.values())), 162)
        for clip in (0, 1):
            cases = {d["control"]: d for d in r.values() if d["clip"] == clip}
            self.assertEqual({k for k, d in cases.items() if d["firstDifference"] is None},
                             {"recorded", "front", "threshold", "last", "actorsFull", "lastTop"})
            for side in ("native", "managed"):
                control = cases["recorded"][side]
                self.assertEqual((control["descent"], control["motion"]), (14 + clip, 15 + clip))
                self.assertEqual(cases["last"][side]["child"], 0x1CE8)
                self.assertEqual(cases["actorsFull"][side]["reservation"], 0)
            for test, age in (("retry", 2), ("retryLate", 3)):
                self.assertEqual(cases[test]["native"]["birth"], age)
                self.assertIsNone(cases[test]["managed"]["birth"])
            self.assertEqual(cases["early"]["firstDifference"], dict(visit=1, values={"phase": [2, 4]}))
            self.assertEqual(cases["pastTop"]["firstDifference"], dict(visit=2, values={"phase": [2, 4]}))
            self.assertEqual(cases["leaveOnRetry"]["native"]["release"], 2)
            self.assertIsNone(cases["leaveOnRetry"]["managed"]["release"])

    def test_crossing_equality_between_scan_and_dispatch_reverses_the_decision(self):
        r = report.analyze(self.samples, self.observations)
        for clip in (0, 1):
            prefix = f"bee_admit_{clip}_"
            enter = r[prefix + "enter"]
            leave = r[prefix + "leave"]
            self.assertEqual(enter["firstDifference"]["visit"], 0)
            self.assertEqual(enter["firstDifference"]["values"]["slot"], [0x0E68, 0])
            self.assertEqual(enter["native"]["birth"], 1)
            self.assertEqual(leave["firstDifference"]["visit"], 1)
            self.assertEqual(leave["firstDifference"]["values"]["slot"], [0, 0x0E68])
            self.assertEqual(leave["managed"]["birth"], 1)
            # The 'past' pair ends with exactly equal rows but still missed the reservation.
            self.assertEqual(self.samples[prefix + "past"][1:], self.observations[prefix + "past"][1:])
            self.assertEqual(r[prefix + "past"]["firstDifference"]["visit"], 0)

    def test_inconsistent_counts_links_and_samples_are_rejected(self):
        key = "bee_admit_0_last"
        for row, index, value in ((0, 0, 1), (0, 1, 0x0E68), (1, 2, 8), (2, 3, -1), (0, 4, 1 << 24),
                                  (2, 5, 0x1928), (3, 6, 0x0E68), (1, 7, 1), (2, 8, 1)):
            with self.subTest(row=row, index=index):
                trial = deepcopy(self.observations)
                trial[key][row][index] = value
                with self.assertRaises(ValueError):
                    report.analyze(self.samples, trial)
        with self.assertRaises(ValueError):
            report.analyze(self.samples, {k: v for k, v in self.observations.items() if k != key})

    def test_recorded_files_are_consistent(self):
        files = report.documents(self.samples, self.observations, self.hashes)
        for name, value in files.items():
            self.assertEqual((report.DEST / name).read_text(encoding="utf-8"), value)


if __name__ == "__main__":
    unittest.main()
