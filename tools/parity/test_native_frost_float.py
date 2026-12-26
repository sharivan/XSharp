"""Check the wet contact comparison without ROM or assembly inputs."""
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_frost_float as report


def fixture():
    observed, samples = {}, {}
    for key in report.CASES:
        t, delta = map(int, key[1:].split("d"))
        row = [t, delta, 8 if t == 47 else 10, 100, 250, 100, 248 + delta, 1, 0, 0, 5]
        rects = [84, 226, 116, 274, 92, 240 + delta, 108, 256 + delta]
        samples[key] = [row + rects]
        observed[key] = [row + [2, 0] + rects]
    return samples, observed


class WetContactTests(unittest.TestCase):
    def test_gate_hit_and_hp_are_independent(self):
        a, b = fixture()
        b["t47d12"][0][7:11] = [0, 1, 1, 0]
        b["t47d35"][0][7:9] = [0, 1]
        b["t126d34"][0][9] = 1
        out = report.analyze(a, b)
        self.assertFalse(out["t47d12"]["hpEqual"])
        self.assertFalse(out["t47d35"]["gateEqual"])
        self.assertTrue(out["t47d35"]["hitEqual"])
        self.assertFalse(out["t126d34"]["hitEqual"])
        self.assertTrue(out["t126d34"]["hpEqual"])
        self.assertTrue(all(out["t126d12"].values()))

    def test_reject_missing_mismatched_and_malformed_cases(self):
        for change in (lambda a, b: a.pop("t47d12"),
                       lambda a, b: b["t47d12"].extend(b["t47d12"]),
                       lambda a, b: b["t47d12"][0].__setitem__(1, 35),
                       lambda a, b: b["t126d34"][0].__setitem__(9, 2),
                       lambda a, b: a["t126d12"][0].__setitem__(10, 6),
                       lambda a, b: b["t47d12"][0].__setitem__(-1, 1)):
            a, b = fixture()
            change(a, b)
            with self.assertRaises(ValueError):
                report.analyze(a, b)

    def test_shape_change_is_not_counted_as_damage(self):
        a, b = fixture()
        b["t47d34"][0][-1] += 1
        hashes = {p: "0" * 64 for p in (*report.FILES, *report.visits.SUPPORT)}
        docs = report.documents(a, b, hashes)
        row = json.loads(docs["comparison.json"])["outcomes"]["t47d34"]
        self.assertFalse(row["boundsEqual"])
        self.assertTrue(row["hpEqual"])
        self.assertEqual(len(docs["managed.csv"].splitlines()), 6)
        self.assertEqual(len(docs["native.csv"].splitlines()), 7)


if __name__ == "__main__":
    unittest.main()
