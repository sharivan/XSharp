"""Validate Parasitic Bomb trajectories independently of image availability."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_bomb_seek as report


def samples():
    rows = {k: [[t, 32768, 28672, 0, 0, 0] for t in range(13)] for k in report.PATHS}
    return dict(rows, seekLifetime=[[180]], anchorLifetime=[[241]])


class CarrierReport(unittest.TestCase):
    def test_first_difference_and_interval_changes(self):
        source = samples()
        observed = deepcopy(source)
        for row in observed["single"][4:8]:
            row[5] = 1
        observed["single"][5][4] = -1
        observed["anchorLifetime"][0][0] -= 1
        data = report.analyze(source, observed)
        case = data["single"]
        self.assertIsNone(case["position"]["first"])
        self.assertEqual(case["target"]["different"], 4)
        self.assertEqual(case["target"]["first"], dict(t=4, native=[0], managed=[1]))
        self.assertEqual(case["velocity"]["first"]["t"], 5)
        self.assertEqual(case["managed"], [[0, 0], [4, 1], [8, 0]])
        self.assertEqual(data["anchorLifetime"]["difference"], -1)

    def test_reject_bad_ranges_order_and_shape(self):
        for bad_name, replace in (("empty", [[0]]), ("seekLifetime", []),
                                  ("anchorLifetime", [[0]]), ("anchorLifetime", [[False]]),
                                  ("seekLifetime", [[180, 10]])):
            bad = samples()
            bad[bad_name] = replace
            for a, b in ((bad, samples()), (samples(), bad)):
                with self.assertRaises(ValueError):
                    report.analyze(a, b)
        for i, value in ((0, 2), (1, -1), (2, 0x1000000), (3, 32768), (4, -32768),
                         (5, True), (5, 3)):
            bad = samples()
            bad["retired"][3][i] = value
            for a, b in ((bad, samples()), (samples(), bad)):
                with self.assertRaises(ValueError):
                    report.analyze(a, b)

    def test_recorded_inputs_cover_observed_target_switches_and_motion(self):
        managed, _ = report.visits.recorded(report.DEST, report.CASES)
        source = {name: [] for name in report.CASES}
        for row in (report.DEST / "native.csv").read_text(encoding="utf-8").splitlines():
            name, *values = row.split(",")
            source[name].append(list(map(int, values)))
        doc = json.loads((report.DEST / "comparison.json").read_text(encoding="utf-8"))
        data = report.analyze(source, managed)
        self.assertEqual(data, doc["outcomes"])
        self.assertEqual(sum(data[k]["visits"] for k in report.PATHS), 91)
        self.assertEqual(source["empty"][4], [4, 32768, 28672, 46, -186, 0])
        self.assertEqual(source["empty"][5][1:3], [32814, 28486])
        self.assertEqual(source["single"], source["farFirst"])
        self.assertEqual(source["retired"], source["single"])
        self.assertEqual(data["later"]["native"], [[0, 0], [8, 1]])
        self.assertEqual(data["nearFirst"]["native"], [[0, 0], [4, 1]])
        self.assertEqual(data["seekLifetime"]["native"], 180)
        self.assertEqual(data["anchorLifetime"]["native"], 241)
