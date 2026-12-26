"""Cross-check the rotor response report without device or ROM inputs."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_frost_rotor as report


def fixture():
    native = {d: [[d, -12, 12, d - 17, d - 9, 0, 3, 0, int(d <= 34)]] for d in (33, 34, 35)}
    measured = {key: deepcopy(native[int(key[-2:])]) for key in report.CASES}
    return native, measured


class RotorReportTests(unittest.TestCase):
    def test_contact_response_and_removal_are_separate(self):
        native, measured = fixture()
        measured["rotor34"][0][6] = 0
        measured["rotor34"][0][8] = 0
        measured["probe34"][0][5] = 3
        out = report.analyze(native, measured)
        self.assertTrue(out["rotor34"]["contactEqual"])
        self.assertFalse(out["rotor34"]["responseEqual"])
        self.assertFalse(out["rotor34"]["removalEqual"])
        self.assertFalse(out["probe34"]["contactEqual"])
        self.assertTrue(out["probe34"]["responseEqual"])
        self.assertTrue(out["probe34"]["removalEqual"])
        self.assertTrue(all(out["explicit34"].values()))

    def test_distinct_inputs_and_flag_ranges_are_enforced(self):
        for change in (lambda a, b: a.pop(35), lambda a, b: b.pop("rotor34"),
                       lambda a, b: b["rotor34"][0].__setitem__(0, 33),
                       lambda a, b: b["probe35"][0].__setitem__(2, -12),
                       lambda a, b: b["explicit34"][0].__setitem__(-1, 2)):
            a, b = fixture()
            change(a, b)
            with self.assertRaises(ValueError):
                report.analyze(a, b)

    def test_unexpected_shape_is_visible_in_the_comparison(self):
        a, b = fixture()
        b["rotor34"][0][3] += 1
        data = report.documents(a, b, {p: "0" * 64 for p in (*report.FILES, *report.visits.SUPPORT)})
        row = json.loads(data["comparison.json"])["outcomes"]["rotor34"]
        self.assertFalse(row["boundsEqual"])
        self.assertTrue(row["removalEqual"])
        self.assertEqual(len(data["managed.csv"].splitlines()), 9)
        self.assertEqual(len(data["native.csv"].splitlines()), 4)


if __name__ == "__main__":
    unittest.main()
