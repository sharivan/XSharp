"""Rebuild the Drill Waying slot comparison without private ROMs."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_drill_release as report


def recorded():
    samples = {key: [] for key in report.CASES}
    for row in (report.DEST / "native.csv").read_text(encoding="utf-8").splitlines():
        key, *values = row.split(",")
        samples[key].append(list(map(int, values)))
    observed, hashes = report.visits.recorded(report.DEST, report.CASES)
    return samples, observed, hashes


class X3DrillReleaseTests(unittest.TestCase):
    def test_unchanged_recordings_rebuild_tables_and_match_slots(self):
        docs = report.documents(*recorded())
        for name, data in docs.items():
            self.assertEqual((report.DEST / name).read_text(encoding="utf-8"), data)
        outcomes = json.loads(docs["comparison.json"])["outcomes"]
        self.assertEqual(sum(r["count"] for r in outcomes.values()), 383)
        for key, (early, lag) in report.ORDERS.items():
            case = outcomes[key]
            self.assertEqual(case["nativeRelease"], dict(body=96, hub=97, bit=97, shaft=98))
            self.assertEqual(case["managedRelease"], dict(body=96, hub=97, bit=early + 1, shaft=98))
            for c in ("bitHeld", "free"):
                self.assertEqual(case["changes"][c], dict(first=early + 1, last=96, count=96 - early))
            self.assertEqual("bitY" in case["changes"], not (early or lag))

    def test_position_only_compares_two_occupied_records(self):
        a, _, _ = recorded()
        baseline = report.analyze(a, a)
        self.assertTrue(all(x["count"] == 0 and x["firstDifference"] is None for x in baseline.values()))
        b = deepcopy(a)
        key = "drill-1-1"
        self.assertEqual(a[key][2][4], -2)
        b[key][2][4] = 0
        self.assertEqual(report.analyze(a, b)[key]["changes"], {"bitY": dict(first=1, last=1, count=1)})
        b[key][2][7] = 0
        b[key][2][9] += 1
        self.assertEqual(set(report.analyze(a, b)[key]["changes"]), {"bitHeld", "free"})

    def test_reject_invalid_visits_labels_and_reservations(self):
        a, b, _ = recorded()
        key = report.CASES[0]
        for change in (lambda d: d.pop(key), lambda d: d[key].pop(), lambda d: d[key].reverse(),
                       lambda d: d[key][1].pop(), lambda d: d[key][1].__setitem__(2, 1),
                       lambda d: d[key][3].__setitem__(1, False), lambda d: d[key][1].__setitem__(7, 2),
                       lambda d: d[key][-1].__setitem__(4, 1), lambda d: d[key][-1].__setitem__(9, 9),
                       lambda d: d[key][0].__setitem__(3, -1)):
            for index in (0, 1):
                pair = deepcopy([a, b])
                change(pair[index])
                with self.assertRaises(ValueError):
                    report.analyze(*pair)


if __name__ == "__main__":
    unittest.main()
