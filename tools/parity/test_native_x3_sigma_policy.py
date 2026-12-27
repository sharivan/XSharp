"""Rebuild the controlled Sigma policy comparison without private ROMs."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_sigma_policy as report


def recorded():
    samples = {key: [] for key in report.CASES}
    for row in (report.DEST / "native.csv").read_text(encoding="utf-8").splitlines():
        key, *values = row.split(",")
        samples[key].append(list(map(int, values)))
    observed, hashes = report.visits.recorded(report.DEST, report.CASES)
    return samples, observed, hashes


class X3SigmaPolicyTests(unittest.TestCase):
    def test_recording_rebuilds_both_matrices(self):
        docs = report.documents(*recorded())
        for name, data in docs.items():
            self.assertEqual((report.DEST / name).read_text(encoding="utf-8"), data)
        outcomes = json.loads(docs["comparison.json"])["outcomes"]
        cap, kaiser = outcomes["sigma_5e"], outcomes["sigma_5f"]
        self.assertEqual(cap["changedWeapons"], [1, 3, 6])
        self.assertEqual(cap["reflectedWeapons"], [])
        self.assertEqual(kaiser["acceptedDelta"], [0, 6])
        self.assertEqual(kaiser["damageDelta"], [1, 3])
        self.assertEqual(kaiser["reflectedWeapons"], [0, 6])

    def test_rejection_and_cost_are_compared_separately(self):
        samples, _, _ = recorded()
        matching = report.analyze(samples, samples)
        self.assertEqual([r["changedWeapons"] for r in matching.values()], [[], []])
        other = deepcopy(samples)
        other["sigma_5e"][0][4] = 2
        other["sigma_5f"][0][3] = 1
        diff = report.analyze(samples, other)
        self.assertEqual(diff["sigma_5e"]["damageDelta"], [0])
        self.assertEqual(diff["sigma_5f"]["acceptedDelta"], [0])
        self.assertEqual(diff["sigma_5f"]["damageDelta"], [])

    def test_reject_malformed_or_displaced_trials_in_both_matrices(self):
        samples, observed, _ = recorded()
        for change in (lambda d: d.pop("sigma_5e"), lambda d: d["sigma_5e"].reverse(),
                       lambda d: d["sigma_5f"].pop(), lambda d: d["sigma_5f"][0].pop(),
                       lambda d: d["sigma_5e"][0].__setitem__(1, 95),
                       lambda d: d["sigma_5e"][1].__setitem__(2, 6),
                       lambda d: d["sigma_5e"][2].__setitem__(3, 0),
                       lambda d: d["sigma_5e"][2].__setitem__(4, False),
                       lambda d: d["sigma_5e"][2].__setitem__(4, -1)):
            for index in (0, 1):
                pair = deepcopy([samples, observed])
                change(pair[index])
                with self.assertRaises(ValueError):
                    report.analyze(*pair)


if __name__ == "__main__":
    unittest.main()
