"""Rebuild the controlled Doppler III placement comparison without private ROMs."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_gauntlet as report


def recorded():
    samples = {key: [] for key in report.CASES}
    for row in (report.DEST / "native.csv").read_text(encoding="utf-8").splitlines():
        key, *values = row.split(",")
        samples[key].append(list(map(int, values)))
    observed, hashes = report.visits.recorded(report.DEST, report.CASES)
    return samples, observed, hashes


class X3GauntletComparisonTests(unittest.TestCase):
    def test_both_trials_rebuild_and_only_stage_twelve_differs(self):
        docs = report.documents(*recorded())
        for name, data in docs.items():
            self.assertEqual((report.DEST / name).read_text(encoding="utf-8"), data)
        outcomes = json.loads(docs["comparison.json"])["outcomes"]
        self.assertEqual(len(outcomes), 8)
        for item in outcomes.values():
            self.assertEqual(item["native"], [1, 1])
            self.assertEqual(item["managed"], [1, 0])
            self.assertEqual(item["mismatches"], [12])
        self.assertEqual([item["selector"] for item in outcomes.values() if item["checkpoint"] == 6],
                         [7, 11, 6, 9])

    def test_matching_and_ordinary_only_mismatch_stay_separate(self):
        samples, _, _ = recorded()
        same = report.analyze(samples, samples)
        self.assertFalse(any(i["mismatches"] for i in same.values()))
        other = deepcopy(samples)
        other["pad_8"][0][-1] = 0
        self.assertEqual(report.analyze(samples, other)["pad_8"]["mismatches"], [6])

    def test_reject_shifted_subtypes_origins_and_malformed_trials(self):
        samples, observations, _ = recorded()
        for edit in (lambda d: d.pop("pad_7"), lambda d: d["pad_2"].reverse(), lambda d: d["pad_3"].pop(),
                     lambda d: d["pad_4"][0].pop(), lambda d: d["pad_5"][0].__setitem__(7, 1),
                     lambda d: d["pad_6"][1].__setitem__(4, 0x57), lambda d: d["pad_8"][1].__setitem__(5, 2),
                     lambda d: d["pad_1"][1].__setitem__(2, 1), lambda d: d["pad_1"][1].__setitem__(3, 61),
                     lambda d: d["pad_1"][1].__setitem__(9, True), lambda d: d["pad_8"][1].__setitem__(9, -1)):
            for k in (0, 1):
                pair = deepcopy((samples, observations))
                edit(pair[k])
                with self.assertRaises(ValueError):
                    report.analyze(*pair)


if __name__ == "__main__":
    unittest.main()
