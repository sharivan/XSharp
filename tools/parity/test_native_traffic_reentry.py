"""Verify the recorded X1 traffic re-entry comparison."""
from copy import deepcopy
import csv
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_traffic_reentry as report
import native_visit_reports as visits


class TrafficComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.observations, cls.hashes = visits.recorded(report.DEST, report.CASES)
        cls.samples = {key: [] for key in report.CASES}
        with (report.DEST / "native.csv").open(encoding="utf-8", newline="") as f:
            reader = csv.reader(f)
            if next(reader) != ["case", *report.cars.COLUMNS]:
                raise ValueError("Unexpected native header")
            for key, *row in reader:
                cls.samples[key].append(list(map(int, row)))

    def test_mismatch_is_limited_to_reentry_after_an_earlier_removal(self):
        outcomes = report.analyze(self.samples, self.observations)
        self.assertEqual(len(outcomes), 18)
        for edge, expiry in (("left", 49), ("right", 192)):
            samples = {r["control"]: r for r in outcomes.values() if r["edge"] == edge}
            self.assertEqual({k for k, r in samples.items() if r["differences"]},
                             {"equal", "past", "leave", "last", "expiry"})
            for case in ("equal", "past", "leave", "last", "expiry"):
                row = samples[case]
                calls = expiry if case == "expiry" else 1
                slot = 0x1CE8 if case == "last" else 0x1928
                self.assertEqual((row["nativeCalls"], row["managedCalls"]), (calls, calls))
                self.assertEqual(row["nativeSlots"], [slot, 0, 0, 0])
                self.assertEqual(row["managedSlots"], [slot, 0, 0, slot])
                self.assertEqual(row["nativeClaims"], [1]*4)
                self.assertEqual([d["checkpoint"] for d in row["differences"]], [3])
                self.assertEqual(row["differences"][0]["values"]["slot"], [0, slot])

    def test_capacity_failure_retries_and_live_owners_stay_unique(self):
        outcomes = report.analyze(self.samples, self.observations)
        for edge in ("left", "right"):
            prefix = f"traffic_{edge}_"
            full = outcomes[prefix + "full"]
            self.assertEqual(full["nativeClaims"], [0, 0, 0, 1])
            self.assertEqual(full["nativeSlots"], [0, 0, 0, 0x1CE8])
            self.assertEqual(full["nativeSlots"], full["managedSlots"])
            for case in ("ahead", "enter", "jump"):
                row = outcomes[prefix + case]
                self.assertEqual(row["nativeSlots"], [0x1928]*4)
                self.assertEqual(row["nativeSlots"], row["managedSlots"])
                self.assertEqual(self.observations[prefix + case][1][3], 381*256 + 144)

    def test_invalid_observations_fail_before_a_comparison(self):
        key = "traffic_left_equal"
        for t, column, value in ((0, 0, 2), (0, 1, 1), (1, 1, -1), (2, 1, 3), (3, 2, 0x1948),
                                 (1, 3, 1), (3, 4, -4), (0, 5, 31)):
            with self.subTest(t=t, column=column):
                other = deepcopy(self.observations)
                other[key][t][column] = value
                with self.assertRaises(ValueError):
                    report.analyze(self.samples, other)
        with self.assertRaises(ValueError):
            report.analyze(self.samples, {k: v for k, v in self.observations.items() if k != key})

    def test_recorded_files_are_consistent(self):
        files = report.documents(self.samples, self.observations, self.hashes)
        for name, value in files.items():
            self.assertEqual((report.DEST / name).read_text(encoding="utf-8"), value)


if __name__ == "__main__":
    unittest.main()
