"""Sunset clock controls on the two observed initial offsets, with and without holds."""
from copy import deepcopy
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_sunset_clock as timing
from native_visit_reports import recorded


class SunsetClock(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.records, cls.hashes = recorded(timing.DEST, timing.CASES)
        cls.original = timing.schedules(timing.asm.read_note(timing.cpu.DEST/"x2.json"))
        cls.results = timing.analyze(cls.original, cls.records)

    def test_frame_and_hold_sequence(self):
        for name, count in (("sunset_start0", 11), ("sunset_start4", 7),
                            ("sunset_hp", 11), ("sunset_hold", 11)):
            row = self.results[name]
            self.assertEqual(row["advances"], count)
            self.assertEqual(row["final"], [10, 1])
            self.assertEqual(row["delta"], [-3]+[-2]*10 if name == "sunset_hp" else [0]*count)
        self.assertEqual(self.results["sunset_start4"]["lastManaged"], 12007)
        self.assertEqual(self.results["sunset_hold"]["lastManaged"], 16815)
        for name, values in (("sunset_hp", [0, 0, 1201, 1200, 1200, 1199]),
                             ("sunset_hold", [-1, -1, 0, 0, 0, 1201])):
            self.assertEqual([r[2] for r in self.records[name] if 4800 <= r[0] <= 4805], values)

    def test_missing_or_invalid_controls_are_rejected(self):
        for i, v in ((0, -1), (1, 11), (2, 1202), (3, 7), (4, 1), (5, 0)):
            obs = deepcopy(self.records)
            row = next(r for r in obs["sunset_hold"] if r[0] == 4800)
            row[i] = v
            with self.subTest(i=i), self.assertRaises(ValueError):
                timing.analyze(self.original, obs)
        obs = deepcopy(self.records)
        obs["sunset_hold"].pop()
        with self.assertRaises(ValueError):
            timing.analyze(self.original, obs)

    def test_reports_rebuild(self):
        files = timing.documents(self.original, self.records, self.hashes)
        timing.asm.verify(files, timing.DEST, False)


if __name__ == "__main__":
    unittest.main()
