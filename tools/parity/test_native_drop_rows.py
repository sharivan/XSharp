"""Validate the X3 drop recording without private images."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_drop_rows as report


def fixture():
    samples = {case: [[0, 255, 0, 0, 0, 0]] for case in report.CASES}
    samples["selectors"] = [[i, 0, 2, 3, 4, 5] for i in range(38)]
    return samples


class DropRowsReportTests(unittest.TestCase):
    def test_different_fractions_count_even_when_item_classes_match(self):
        samples = fixture()
        samples["row6"] = [[0, 159, 0, 0, 0, 0], [160, 255, 5, 0x1518, 287, 510]]
        observed = deepcopy(samples)
        observed["row6"][1][-1] -= 1
        observed["selectors"][22][3] = 7
        data = report.analyze(samples, observed)
        self.assertEqual(data["row6"]["native"], data["row6"]["managed"])
        self.assertEqual(data["row6"]["different"], 96)
        self.assertEqual(data["row6"]["first"]["roll"], 160)
        self.assertEqual(data["selectors"]["first"], dict(column=22, default=3, native=3, managed=7))

    def test_reject_gaps_overlaps_invented_slots_and_missing_or_repeated_inputs(self):
        for case in ([], [[1, 255, 0, 0, 0, 0]], [[0, 254, 0, 0, 0, 0]],
                     [[0, 255, 0, 0x1518, 1, 0]], [[0, 255, 2, 0x1519, 1, 0]],
                     [[0, 99, 0, 0, 0, 0], [99, 255, 2, 0x1518, 1, 1]],
                     [[0, 55, 0, 0, 0, 0], [56, 255, 0, 0, 0, 0]],
                     [[0, 255, False, 0, 0, 0]]):
            with self.assertRaises(ValueError):
                report.expand(case)
        for change in (lambda m: m.pop("synthetic9"), lambda m: m["selectors"].pop(),
                       lambda m: m["selectors"].__setitem__(4, m["selectors"][3])):
            m = fixture()
            change(m)
            with self.assertRaises(ValueError):
                report.analyze(fixture(), m)

    def test_checked_in_comparison_covers_every_interval(self):
        samples, _ = report.visits.recorded(report.DEST, report.CASES)
        native = {case: [] for case in report.CASES}
        for row in (report.DEST / "native.csv").read_text(encoding="utf-8").splitlines():
            case, *values = row.split(",")
            native[case].append(list(map(int, values)))
        doc = json.loads((report.DEST / "comparison.json").read_text(encoding="utf-8"))
        data = report.analyze(native, samples)
        self.assertEqual(doc["outcomes"], data)
        self.assertEqual(2560, sum(data[k]["compared"] for k in report.ROWS if k != "synthetic9"))
        self.assertEqual(190, data["selectors"]["compared"])
        self.assertEqual(data["synthetic9"]["native"], [255, 1, 0, 0, 0, 0])
