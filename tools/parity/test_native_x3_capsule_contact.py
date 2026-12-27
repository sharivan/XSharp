"""Rebuild the X3 capsule contact comparison without private ROMs."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_capsule_contact as report


def recorded():
    samples = {key: [] for key in report.CASES}
    for row in (report.DEST / "native.csv").read_text(encoding="utf-8").splitlines():
        key, *values = row.split(",")
        samples[key].append(list(map(int, values)))
    observed, hashes = report.visits.recorded(report.DEST, report.CASES)
    return samples, observed, hashes


class CapsuleContactTests(unittest.TestCase):
    def test_recorded_rows_rebuild_and_isolate_the_first_difference(self):
        docs = report.documents(*recorded())
        for name, data in docs.items():
            self.assertEqual((report.DEST / name).read_text(encoding="utf-8"), data)
        cases = json.loads(docs["comparison.json"])["outcomes"]
        self.assertEqual(sum(x["visits"] for x in cases.values()), 36)
        self.assertEqual(sum(len(x["different"]) for x in cases.values()), 14)
        for key, observed in cases.items():
            with self.subTest(case=key):
                case = key.removeprefix("x3capsule_")
                early = case in ("inside", "right", "left", "depart", "upper", "lower", "column")
                self.assertEqual(observed["firstMismatch"], 1 if early else None)
                self.assertEqual(observed["native"]["entry"], 2 if case == "late" or early and case != "depart" else None)
                self.assertEqual(observed["managed"]["entry"], 1 if early else 2 if case == "late" else None)
                self.assertEqual(observed["native"]["dxAfterSolids"], observed["managed"]["dxAfterSolids"])
                if early:
                    self.assertEqual(observed["different"]["1"], ["phase", "request", "control"])
                    later = ["phase", "remaining", "control"] if case == "depart" else ["remaining", "request"]
                    self.assertEqual(observed["different"]["2"], later)
                    self.assertEqual((observed["native"]["remaining"], observed["managed"]["remaining"]), (8, 9))
                else:
                    self.assertEqual(observed["different"], {})
                    self.assertEqual(observed["native"], observed["managed"])

    def test_new_difference_and_matching_records_are_derived_from_data(self):
        samples, _, _ = recorded()
        self.assertTrue(all(not i["different"] for i in report.analyze(samples, samples).values()))
        other = deepcopy(samples)
        other["x3capsule_left"][1][1] -= 1
        changed = report.analyze(samples, other)
        self.assertEqual(changed["x3capsule_left"]["different"], {1: ["dx"]})

    def test_reject_missing_or_shifted_updates_and_invalid_fields(self):
        original, observations, _ = recorded()
        short, long = "x3capsule_late", "x3capsule_upper"
        for edit in (lambda d: d.pop(short), lambda d: d[long].pop(), lambda d: d[short].reverse(),
                     lambda d: d[short][1].pop(), lambda d: d[short][2].__setitem__(0, 1),
                     lambda d: d[long][0].__setitem__(3, 20), lambda d: d[long][1].__setitem__(6, 2),
                     lambda d: d[short][0].__setitem__(5, 1.0), lambda d: d[long][2].__setitem__(4, -1)):
            invalid = deepcopy(original)
            edit(invalid)
            with self.assertRaises(ValueError):
                report.analyze(invalid, observations)
            with self.assertRaises(ValueError):
                report.analyze(original, invalid)


if __name__ == "__main__":
    unittest.main()
