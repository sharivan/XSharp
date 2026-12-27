"""Verify the Buffalo visit pairs and their comparison without a private ROM."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_buffalo_grab as report


def recorded():
    source = {key: [] for key in report.CASES}
    for row in (report.DEST / "native.csv").read_text(encoding="utf-8").splitlines():
        key, *values = row.split(",")
        source[key].append(list(map(int, values)))
    observed, hashes = report.visits.recorded(report.DEST, report.CASES)
    return source, observed, hashes


class X3BuffaloGrabTests(unittest.TestCase):
    def test_stored_pairs_reconstruct_the_record_and_both_exit_paths(self):
        source, observed, hashes = recorded()
        docs = report.documents(source, observed, hashes)
        for name, data in docs.items():
            self.assertEqual((report.DEST / name).read_text(encoding="utf-8"), data)
        result = json.loads(docs["comparison.json"])["outcomes"]
        self.assertEqual(sum(d["count"] for d in result.values()), 2516)
        for key, (_, pulses) in report.SETUP.items():
            native = result[key]["native"]
            self.assertEqual(native["grab"], 450)
            if pulses == 4:
                self.assertEqual((native["escape"], native["slam"], native["recovery"]), (480, None, 575))
                self.assertEqual(source[key][575][6], 3)
            else:
                self.assertEqual((native["escape"], native["slam"], native["recovery"]), (None, 575, 579))
                self.assertEqual([r[6] for r in source[key][575:630]], [5] * 54 + [3])

    def test_nonconsecutive_differences_use_actual_visits_and_both_endpoints(self):
        source, _, _ = recorded()
        changes = deepcopy(source)
        changed = changes["buffalo_stage02"]
        changed[579][6] = 3
        changed[614][6] = 2
        changed[612][11] = 0
        row = report.analyze(source, changes)["buffalo_stage02"]
        self.assertEqual(row["damage"], dict(different=2, first=[579, 5, 3], last=[614, 5, 2]))
        self.assertEqual(row["rngLow"]["first"], [612, 44, 0])
        self.assertEqual(row["step"], dict(different=0, first=None, last=None))

    def test_missing_duplicate_misaligned_or_out_of_range_rows(self):
        a, b, _ = recorded()
        for mutate in (lambda v: v.pop(), lambda v: v[3].pop(), lambda v: v[1].__setitem__(0, 0),
                       lambda v: v[0].__setitem__(2, 0), lambda v: v[0].__setitem__(1, 65536),
                       lambda v: v[4].__setitem__(5, 128), lambda v: v[6].__setitem__(6, -1),
                       lambda v: v[8].__setitem__(11, 256)):
            for first in (True, False):
                data = dict(a if first else b)
                data["buffalo_three"] = deepcopy(data["buffalo_three"])
                mutate(data["buffalo_three"])
                with self.assertRaises(ValueError):
                    report.analyze(data if first else a, b if first else data)
        b.pop("buffalo_four")
        with self.assertRaises(ValueError):
            report.analyze(a, b)


if __name__ == "__main__":
    unittest.main()
