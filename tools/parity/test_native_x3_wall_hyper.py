"""Verify the Hyper Charge wall visits and their comparison without a private ROM."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_wall_hyper as report


def recorded():
    source = {key: [] for key in report.CASES}
    for row in (report.DEST / "native.csv").read_text(encoding="utf-8").splitlines():
        key, *values = row.split(",")
        source[key].append(list(map(int, values)))
    observed, hashes = report.visits.recorded(report.DEST, report.CASES)
    return source, observed, hashes


class X3WallHyperReportTests(unittest.TestCase):
    def test_stored_pairs_rebuild_full_and_reserved_observations(self):
        source, observed, hashes = recorded()
        docs = report.documents(source, observed, hashes)
        for name, content in docs.items():
            self.assertEqual((report.DEST / name).read_text(encoding="utf-8"), content)
        result = json.loads(docs["comparison.json"])["outcomes"]
        self.assertEqual(sum(d["count"] for d in result.values()), 56)
        for key, (start, spare, release) in report.SETUP.items():
            native = result[key]["native"]
            if start == 0 or spare:
                self.assertEqual((native["core"], native["buster"]), ([1], [3]))
                self.assertEqual(native["finalEnergy"], 6144 if key.endswith("discount") else 5120)
            elif start == 1:
                self.assertEqual(native["core"], [])
                self.assertEqual(native["buster"], [3] if release else [])
                self.assertEqual(native["finalStocks"], [0, 0] if release else [0, 2])
            else:
                self.assertEqual((native["core"], native["buster"]), ([1], []))
                self.assertEqual(native["finalEnergy"], 6144)

    def test_differences_use_all_visits_and_report_changed_stocks_before_energy(self):
        source, _, _ = recorded()
        changes = deepcopy(source)
        changed = changes["hyper_wall_full3"]
        changed[3][3] = 2
        changed[5][4] = 5120
        changed[6][4] = 5120
        result = report.analyze(source, changes)["hyper_wall_full3"]
        self.assertEqual(result["changed"], [3, 5, 6])
        self.assertEqual(result["second"]["first"], [3, 0, 2])
        self.assertEqual(result["energy"], dict(different=2, first=[5, 6144, 5120], last=[6, 6144, 5120]))
        self.assertEqual(result["newCore"]["different"], 0)

    def test_invalid_or_missing_cases_on_either_side(self):
        a, b, _ = recorded()
        for mutate in (lambda v: v.pop(), lambda v: v[3].pop(), lambda v: v[1].__setitem__(0, 0),
                       lambda v: v[1].__setitem__(1, 3), lambda v: v[1].__setitem__(2, 3),
                       lambda v: v[2].__setitem__(3, -1), lambda v: v[3].__setitem__(4, 7169),
                       lambda v: v[4].__setitem__(5, 2), lambda v: v[5].__setitem__(6, False)):
            for first in (True, False):
                data = deepcopy(a if first else b)
                mutate(data["hyper_wall_open"])
                with self.assertRaises(ValueError):
                    report.analyze(data if first else a, b if first else data)
        b.pop("hyper_wall_one1")
        with self.assertRaises(ValueError):
            report.analyze(a, b)


if __name__ == "__main__":
    unittest.main()
