"""Rebuild X3 current motor contacts from numeric receipts alone."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_current_motors as report


def recorded():
    samples = {key: [] for key in report.CASES}
    for row in (report.DEST / "native.csv").read_text(encoding="utf-8").splitlines():
        key, *values = row.split(",")
        samples[key].append(list(map(int, values)))
    observed, hashes = report.visits.recorded(report.DEST, report.CASES)
    return samples, observed, hashes


class CurrentMotorReport(unittest.TestCase):
    def test_reproduce_contacts_and_distinguish_edge_delay_from_dispatch_order(self):
        docs = report.documents(*recorded())
        for name, data in docs.items():
            self.assertEqual((report.DEST / name).read_text(encoding="utf-8"), data)
        cases = json.loads(docs["comparison.json"])["outcomes"]
        self.assertEqual(sum(x["visits"] for x in cases.values()), 144)
        self.assertEqual(sum(x["positionVisits"] for x in cases.values()), 120)
        for key, row in cases.items():
            with self.subTest(key=key):
                x, y, first, last = report.INPUTS[key]
                n, m = row["native"], row["managed"]
                t = 41 - (x - 3888) if y == 1120 else 57
                dx = 25 if y == 1120 else 24 - (x - 3888)
                self.assertEqual(row["visits"], last - first + 1)
                self.assertEqual(row["positionVisits"], t - first + 1)
                self.assertIsNone(row["firstPositionMismatch"])
                self.assertEqual(n["startQ8"], m["startQ8"])
                self.assertEqual((n["dx"], n["firstBox"], n["damage"], n["signal"]), (dx, t, t, t + 1))
                self.assertLessEqual(abs(n["dy"]), 37)
                hit = t + 1 + int(dx == 25)
                self.assertEqual(m["firstBox"], hit - 1)
                for field in ("canHit", "afterShot", "damage", "signal", "marked"):
                    self.assertEqual(m[field], hit, field)
                self.assertEqual(row["firstMismatch"], t)
                changes = {str(t): ["hp"]}
                if dx == 25:
                    changes[str(t + 1)] = ["hp", "signal"]
                self.assertEqual(row["different"], changes)

    def test_only_compare_positions_through_the_first_defeat(self):
        samples, observed, _ = recorded()
        key = "motor_upper"
        changed = deepcopy(observed)
        changed[key][42 - 14][1] += 1
        self.assertEqual(report.analyze(samples, observed), report.analyze(samples, changed))
        changed[key][41 - 14][2] -= 1
        outcome = report.analyze(samples, changed)[key]
        self.assertEqual(outcome["firstPositionMismatch"], 41)
        self.assertEqual(outcome["different"][41], ["yQ8", "hp"])
        for left, right in zip(samples[key], changed[key]):
            right[2], right[7], right[8] = left[2], left[4], left[7]
        self.assertIsNone(report.analyze(samples, changed)[key]["firstMismatch"])

    def test_reject_wrong_window_missing_cases_and_bad_payloads(self):
        samples, observed, _ = recorded()
        for field, bad in ((0, 15), (1, -1), (3, 2), (4, True), (6, 16), (8, -1)):
            changed = deepcopy(observed)
            changed["motor_upper"][0][field] = bad
            with self.assertRaises(ValueError):
                report.analyze(samples, changed)
        for field, bad in ((0, 14), (2, 1 << 24), (4, 16), (7, 2), (9, -1)):
            changed = deepcopy(samples)
            changed["motor_lower"][0][field] = bad
            with self.assertRaises(ValueError):
                report.analyze(changed, observed)
        observed["motor_upper"].pop()
        with self.assertRaises(ValueError):
            report.analyze(samples, observed)
        with self.assertRaises(ValueError):
            report.analyze({}, {})


if __name__ == "__main__":
    unittest.main()
