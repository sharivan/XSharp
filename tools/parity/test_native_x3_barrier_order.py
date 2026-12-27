"""Rebuild the Frost Shield and barrier clock comparison without private ROMs."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_barrier_order as report


def recorded():
    samples = {key: [] for key in report.CASES}
    for row in (report.DEST / "native.csv").read_text(encoding="utf-8").splitlines():
        key, *values = row.split(",")
        samples[key].append(list(map(int, values)))
    observed, hashes = report.visits.recorded(report.DEST, report.CASES)
    return samples, observed, hashes


class BarrierOrderTests(unittest.TestCase):
    def test_recorded_rows_rebuild_and_isolate_the_first_difference(self):
        docs = report.documents(*recorded())
        for name, data in docs.items():
            self.assertEqual((report.DEST / name).read_text(encoding="utf-8"), data)
        cases = json.loads(docs["comparison.json"])["outcomes"]
        self.assertEqual(sum(x["updates"] for x in cases.values()), 406)
        self.assertEqual(sum(len(x["different"]) for x in cases.values()), 18)
        for key, observed in cases.items():
            with self.subTest(case=key):
                active = not key.endswith(("_idle", "_full"))
                release = 148 if key.endswith("_held") else 10
                self.assertEqual(observed["firstMismatch"], release if active else None)
                self.assertEqual(observed["native"]["shield"], int(active))
                self.assertEqual(observed["managed"]["shield"], int(active))
                if active:
                    self.assertEqual(list(map(int, observed["different"])), list(range(release, release + 3)))
                    self.assertEqual(observed["different"][str(release)],
                                     ["lifetime", "flicker", "visible", "remaining"])
                    self.assertEqual(observed["different"][str(release + 2)],
                                     ["lifetime", "flicker", "script", "remaining"])
                    for name, spent, flicker, visible in [("native", 2, 3, 1), ("managed", 1, 1, 0)]:
                        at = observed[name]
                        self.assertEqual((at["spent"], at["flicker"], at["visible"]), (spent, flicker, visible))
                else:
                    self.assertEqual(observed["different"], {})
                    self.assertEqual(observed["native"], observed["managed"])

    def test_new_difference_and_matching_records_are_derived_from_data(self):
        samples, _, _ = recorded()
        self.assertTrue(all(not i["different"] for i in report.analyze(samples, samples).values()))
        other = deepcopy(samples)
        other["x3barrier_normal_idle"][1][9] -= 1
        changed = report.analyze(samples, other)
        self.assertEqual(changed["x3barrier_normal_idle"]["different"], {1: ["free"]})

    def test_reject_missing_or_shifted_updates_and_invalid_fields(self):
        original, observations, _ = recorded()
        short, long = "x3barrier_normal_last", "x3barrier_enhanced_held"
        for edit in (lambda d: d.pop(short), lambda d: d[long].pop(), lambda d: d[short].reverse(),
                     lambda d: d[short][1].pop(), lambda d: d[short][2].__setitem__(0, 1),
                     lambda d: d[long][88].__setitem__(9, 10), lambda d: d[long][133].__setitem__(6, 2),
                     lambda d: d[short][0].__setitem__(5, 1.0), lambda d: d[long][148].__setitem__(7, -1)):
            invalid = deepcopy(original)
            edit(invalid)
            with self.assertRaises(ValueError):
                report.analyze(invalid, observations)
            with self.assertRaises(ValueError):
                report.analyze(original, invalid)


if __name__ == "__main__":
    unittest.main()
