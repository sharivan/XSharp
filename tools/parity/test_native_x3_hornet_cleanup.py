"""Rebuild the X3 Hornet projectile cleanup comparison without private ROMs."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_hornet_cleanup as report


def recorded():
    samples = {key: [] for key in report.CASES}
    for row in (report.DEST / "native.csv").read_text(encoding="utf-8").splitlines():
        key, *values = row.split(",")
        samples[key].append(list(map(int, values)))
    observed, hashes = report.visits.recorded(report.DEST, report.CASES)
    return samples, observed, hashes


class HornetCleanupTests(unittest.TestCase):
    def test_recorded_rows_rebuild_and_isolate_the_first_difference(self):
        docs = report.documents(*recorded())
        for name, data in docs.items():
            self.assertEqual((report.DEST / name).read_text(encoding="utf-8"), data)
        cases = json.loads(docs["comparison.json"])["outcomes"]
        self.assertEqual(sum(x["visits"] for x in cases.values()), 18)
        self.assertEqual(sum(len(x["different"]) for x in cases.values()), 8)
        for key, row in cases.items():
            with self.subTest(key=key):
                role, _, early = report.INPUTS[key]
                n, m = row["native"], row["managed"]
                self.assertEqual(n["removed"], 2)
                self.assertEqual(n["commands"], [[2, 0x23]])
                self.assertEqual(n["effect"], 2)
                self.assertEqual(n["callbacks"], [0, 0, 0])
                self.assertEqual(n["callbacks"], m["callbacks"])
                self.assertEqual(m["removed"], 1 if early else 2)
                if early:
                    self.assertEqual(row["firstMismatch"], 1)
                    self.assertEqual(m["commands"], [[1, 0x23]] if role == "volley" else [])
                elif role == "tracker":
                    self.assertEqual(row["firstMismatch"], 2)
                    self.assertEqual(row["different"], {"2": ["command", "effect", "effectX", "effectY"]})
                    self.assertIsNone(m["effect"])
                    self.assertIsNone(m["origin"])
                    self.assertEqual(m["commands"], [])
                else:
                    self.assertIsNone(row["firstMismatch"])
                    self.assertEqual(n, m)
                    self.assertEqual(row["different"], {})

    def test_new_difference_and_matching_records_are_derived_from_data(self):
        samples, _, _ = recorded()
        self.assertTrue(all(not i["different"] for i in report.analyze(samples, samples).values()))
        other = deepcopy(samples)
        other["hornet_tracker_left"][1][1] -= 1
        changed = report.analyze(samples, other)
        self.assertEqual(changed["hornet_tracker_left"]["different"], {2: ["x"]})

    def test_reject_missing_or_shifted_updates_and_invalid_fields(self):
        original, observations, _ = recorded()
        short, long = "hornet_bee_left", "hornet_volley_right"
        for edit in (lambda d: d.pop(short), lambda d: d[long].pop(), lambda d: d[short].reverse(),
                     lambda d: d[short][1].pop(), lambda d: d[short][1].__setitem__(0, 1),
                     lambda d: d[long][0].__setitem__(3, 20), lambda d: d[long][1].__setitem__(9, 2),
                     lambda d: d[short][0].__setitem__(5, 1.0), lambda d: d[long][0].__setitem__(4, -1)):
            invalid = deepcopy(original)
            edit(invalid)
            with self.assertRaises(ValueError):
                report.analyze(invalid, observations)
            with self.assertRaises(ValueError):
                report.analyze(original, invalid)


if __name__ == "__main__":
    unittest.main()
