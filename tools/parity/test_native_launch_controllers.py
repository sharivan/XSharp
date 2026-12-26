"""Validation tests for paired launch vectors and uneven flight lengths."""
from copy import deepcopy
import csv
from io import StringIO
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_launch_controllers as launch


def measurements():
    a, b = {}, {}
    for key, count in launch.AIMS.items():
        values = [[i, 2, 3, 4, 5, 0, 1536, 11, 12, 64] for i in range(1, count + 1)]
        a[key] = values
        b[key] = [x[:-1] + ([] if key == "head" else x[7:9]) for x in values]
    for key, count in launch.FLIGHTS.items():
        state = [4, 2, 0] if key == "diveFlight" else []
        a[key] = [[i, 90, 120, 11, -12, *state] for i in range(1, count + 1)]
        b[key] = deepcopy(a[key])
    return a, b


class LaunchComparisonTests(unittest.TestCase):
    def test_actor_and_reference_differences_stay_independent(self):
        a, b = measurements()
        b["seed"][1][7] += 1
        b["dive"][2][-1] -= 1
        b["head"][7][-1] += 2
        result = launch.analyze(a, b)["velocities"]
        self.assertEqual(result["seed"], dict(count=8, differing=[2], commonDiffering=[]))
        self.assertEqual(result["dive"], dict(count=7, differing=[], commonDiffering=[3]))
        self.assertEqual(result["head"], dict(count=50, differing=[8], commonDiffering=[8]))

    def test_velocity_can_change_before_position(self):
        a, b = measurements()
        b["diveFlight"][24][3] = 5
        b["diveFlight"][25][1] = 95
        result = launch.analyze(a, b)["trajectories"]["diveFlight"]
        self.assertEqual(result["differing"], [25, 26])
        self.assertEqual(result["first"]["vx"], dict(visit=25, cpu=11, managed=5))
        self.assertEqual(result["first"]["x256"], dict(visit=26, cpu=90, managed=95))
        self.assertIsNone(result["first"]["step"])

    def test_missing_reordered_or_incompatible_cases_fail(self):
        for mutate in (lambda a, b: a.pop("head"),
                       lambda a, b: b["seedFlight"].pop(),
                       lambda a, b: b["seed"].reverse(),
                       lambda a, b: a["head"][4].__setitem__(1, 17),
                       lambda a, b: a["dive"][1].__setitem__(-1, 63),
                       lambda a, b: b["diveFlight"][0].append(9)):
            a, b = measurements()
            mutate(a, b)
            with self.assertRaises(ValueError):
                launch.analyze(a, b)

    def test_round_trip_tables_cover_every_row(self):
        a, b = measurements()
        stamps = {name: "0" * 64 for name in (*launch.FILES, *launch.visits.SUPPORT)}
        files = launch.documents(a, b, stamps)
        self.assertEqual(json.loads(files["comparison.json"])["outcomes"], launch.analyze(a, b))
        rows = list(csv.DictReader(StringIO(files["native.csv"])))
        self.assertEqual(len(rows), 103)
        self.assertEqual((rows[0]["family"], rows[0]["visit"], rows[0]["vx"]), ("seed", "", "11"))
        self.assertEqual((rows[-1]["family"], rows[-1]["row"], rows[-1]["motionVY"]), ("diveFlight", "", "-12"))
        managed = list(csv.reader(StringIO(files["managed.csv"])))
        self.assertEqual(managed, [[key, *map(str, sample)] for key in launch.CASES for sample in b[key]])


if __name__ == "__main__":
    unittest.main()
