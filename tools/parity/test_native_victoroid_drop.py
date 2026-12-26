"""Validate the two-body comparison without a private image or game assemblies."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_victoroid_drop as report


def sample():
    return {"pairs": [[*key, 30, 22, 1, 257 + key[-1], 0, 1, 1] for key in report.KEYS]}


class VictoroidReportTests(unittest.TestCase):
    def test_same_tick_reversed_order_and_distinct_release_evidence(self):
        source = sample()
        managed = deepcopy(source)
        i = report.KEYS.index((1, 0, 13, 65, 126))
        source["pairs"][i][9] = 1
        managed["pairs"][i - 2][10] = 0
        result = report.analyze(source, managed)
        self.assertEqual(result["item"]["first"], dict(inputs=[1, 0, 13, 65, 126], native=1, managed=0))
        self.assertEqual(result["release65"]["first"]["inputs"], [0, 0, 13, 65, 126])
        self.assertEqual(result["release66"]["different"], 0)
        self.assertIsNone(result["rngWord"]["first"])

    def test_missing_or_invalid_observations(self):
        for change in (lambda rows: rows.pop(), lambda rows: rows[0].pop(),
                       lambda rows: rows.__setitem__(0, rows[1]),
                       lambda rows: rows[0].__setitem__(3, 1),
                       lambda rows: rows[0].__setitem__(5, 31),
                       lambda rows: rows[0].__setitem__(8, -1),
                       lambda rows: rows[0].__setitem__(9, 5),
                       lambda rows: rows[0].__setitem__(10, True)):
            m = sample()
            change(m["pairs"])
            for left, right in ((sample(), m), (m, sample())):
                with self.assertRaises(ValueError):
                    report.analyze(left, right)

    def test_recorded_outcomes_and_order_controls(self):
        measured, _ = report.visits.recorded(report.DEST, report.CASES)
        source = {"pairs": []}
        for row in (report.DEST / "native.csv").read_text(encoding="utf-8").splitlines():
            case, *values = row.split(",")
            source[case].append(list(map(int, values)))
        doc = json.loads((report.DEST / "comparison.json").read_text(encoding="utf-8"))
        self.assertEqual(report.analyze(source, measured), doc["outcomes"])
        self.assertEqual(len(source["pairs"]), 24)
        for owner, fatal, other, t, seed, hp, posts, draws, word, item, released, later in source["pairs"]:
            column = other if other >= 0 and (t < 65 or owner) else fatal
            self.assertEqual(item, {0: 0, 13: 1, 7: 3}[column] + seed - 126)
            self.assertEqual((posts, draws, word, released, later), (22, 1, seed + 257, 1, 1))
