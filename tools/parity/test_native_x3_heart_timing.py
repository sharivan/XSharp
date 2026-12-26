"""Validate X3 Heart Tank timing rows and the paired recording without a ROM."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_heart_timing as report


def samples():
    return {name: [[t, hp, capacity, int(t < 89)] for t in range(92)]
            for name, (hp, capacity) in report.cpu.HEART_CASES.items()}


class X3HeartTimingTests(unittest.TestCase):
    def test_hp_capacity_and_hold_are_independent(self):
        first = samples()
        other = deepcopy(first)
        other["heart-partial"][84][1] = 9
        other["heart-partial"][85][2] = 17
        other["heart-partial"][89][3] = 1
        row = report.analyze(first, other)["heart-partial"]
        self.assertEqual(row["hp"], {"different": 1, "first": [84, 8, 9]})
        self.assertEqual(row["capacity"]["first"], [85, 16, 17])
        self.assertEqual(row["hold"]["first"], [89, 0, 1])
        self.assertEqual((row["native"]["firstFree"], row["managed"]["firstFree"]), (89, 90))
        self.assertEqual(row["managed"]["hpChanges"], [84, 85])

    def test_invalid_inputs_rejected_on_either_side(self):
        for mutate in (lambda rows: rows.pop(), lambda rows: rows[1].pop(),
                       lambda rows: rows[0].__setitem__(1, 1), lambda rows: rows[1].__setitem__(0, 0),
                       lambda rows: rows[2].__setitem__(2, 256), lambda rows: rows[2].__setitem__(3, 2)):
            for side in (0, 1):
                pair = samples(), samples()
                mutate(pair[side]["heart-full"])
                with self.assertRaises(ValueError):
                    report.analyze(*pair)
        missing = samples()
        missing.pop("heart-odd")
        with self.assertRaises(ValueError):
            report.analyze(samples(), missing)

    def test_recorded_visits_reconstruct_every_result(self):
        doc = json.loads((report.DEST / "comparison.json").read_text(encoding="utf-8"))
        measured, _ = report.visits.recorded(report.DEST, report.CASES)
        source = {key: [] for key in report.CASES}
        for row in (report.DEST / "native.csv").read_text(encoding="utf-8").splitlines():
            key, *values = row.split(",")
            source[key].append(list(map(int, values)))
        results = report.analyze(source, measured)
        self.assertEqual(results, doc["outcomes"])
        self.assertEqual(sum(len(rows) for rows in source.values()), 460)
        self.assertEqual(results["heart-last"]["native"]["capacityChanges"], [84, 88])
        self.assertEqual(results["heart-odd"]["native"]["firstFree"], 85)
        self.assertEqual(results["heart-capped"]["native"]["held"], 0)


if __name__ == "__main__":
    unittest.main()
