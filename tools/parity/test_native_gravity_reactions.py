"""Validate the two Gravity Well recordings and event counts without a ROM."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_gravity_reactions as report


def samples():
    result = {}
    for key, (_, charged, _, lost) in report.cpu.CASES.items():
        n = 2 if lost == 1 else 67 if charged else 61
        result[key] = [[i, 0, 0, 0, 0, 0, 0x5678, 0, 0, 0] for i in range(n)]
    return result


class GravityReactionReport(unittest.TestCase):
    def test_rng_word_divergence_is_separate_from_cost(self):
        source = samples()
        measured = deepcopy(source)
        row = source["pullRight"]
        row[38][5] = 1
        for item in row[38:]:
            item[6] = 0x037B
        data = report.analyze(source, measured)["pullRight"]
        self.assertEqual(data["native"]["draws"], [38])
        self.assertEqual(data["rng"]["different"], 23)
        self.assertEqual(data["rng"]["first"]["t"], 38)
        self.assertEqual(data["parts"]["different"], 0)

    def test_check_phase_order_seed_and_flags_on_both_sides(self):
        for change in (lambda r: r.pop(), lambda r: r[0].pop(),
                       lambda r: r[1].__setitem__(0, 0),
                       lambda r: r[1].__setitem__(1, 0x800000),
                       lambda r: r[1].__setitem__(5, 1),
                       lambda r: r[1].__setitem__(6, 0x037B),
                       lambda r: r[1].__setitem__(7, -1),
                       lambda r: r[1].__setitem__(8, 2),
                       lambda r: r[1].__setitem__(9, True)):
            bad = samples()
            change(bad["shake"])
            for left, right in ((bad, samples()), (samples(), bad)):
                with self.assertRaises(ValueError):
                    report.analyze(left, right)

    def test_recorded_rows_match_outcomes_and_critical_boundary_visits(self):
        measured, _ = report.visits.recorded(report.DEST, report.CASES)
        source = {name: [] for name in report.CASES}
        for row in (report.DEST / "native.csv").read_text(encoding="utf-8").splitlines():
            case, *values = row.split(",")
            source[case].append(list(map(int, values)))
        doc = json.loads((report.DEST / "comparison.json").read_text(encoding="utf-8"))
        data = report.analyze(source, measured)
        self.assertEqual(data, doc["outcomes"])
        self.assertEqual(sum(result["visits"] for result in data.values()), 506)
        self.assertEqual(data["pullNoParts"]["native"]["draws"], [38, 46])
        self.assertEqual(data["pullNoParts"]["native"]["parts"], [])
        self.assertEqual(data["lift"]["native"]["parts"], [8, 16])
        self.assertEqual(data["lift"]["native"]["defeat"], [66])
        self.assertEqual(data["liftLost"]["native"]["normal"], [])
        self.assertEqual(source["pullRight"], source["pullLate"])
        self.assertEqual(source["lift"], source["liftLate"])
