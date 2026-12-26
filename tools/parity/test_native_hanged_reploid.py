"""Check every integer boundary and preserve the input box across both implementations."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_hanged_reploid as reploid


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set X2 USA")
class HangedPriority(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rows, cls.hashes = reploid.recorded()
        cls.samples = reploid.native(reploid.asm.load_game("X2"))

    def test_preserve_contiguous_runs_and_all_243_boxes(self):
        report = reploid.report(self.samples, self.rows, self.hashes)
        self.assertEqual(report["count"], 243)
        self.assertEqual(sum(r["last"]-r["first"]+1 for r in report["runs"]), 243)
        self.assertEqual(set(self.hashes), set(reploid.FILES))
        reploid.asm.verify(reploid.documents(self.samples, self.rows, self.hashes), reploid.DEST)

    def test_zone_and_post_hit_transitions_are_separate_from_the_managed_choice(self):
        for r in self.samples:
            y = r["shotY"]
            split = 863 if r["step"] == 0 else 845
            zone = 0 if y < 814 or y > 873 else 1 if y < split else 2
            self.assertEqual(r["zone"], zone)
            if r["step"] and zone == 2:
                self.assertEqual((r["nextRoutine"], r["nextState"], r["drop"], r["seed"], r["item"]),
                                 (4, 4, 1, 0x02D2, 0x0202))
            else:
                self.assertEqual((r["drop"], r["seed"]), (0, 0xD0))
        same = [[r["step"], r["shotY"], r["zone"]] for r in self.samples]
        self.assertEqual(reploid.report(self.samples, same, {})["differences"], 0)

    def test_reject_missing_rows_wrong_edges_and_unknown_managed_zone(self):
        rows = deepcopy(self.rows)
        rows[-1][2] = 4
        for invalid in (rows, self.rows[:-1], self.rows[::-1], self.rows+self.rows[:1]):
            with self.assertRaises(ValueError):
                reploid.report(self.samples, invalid, {})
        samples = deepcopy(self.samples)
        samples[-1]["boxX"] += 1
        with self.assertRaises(ValueError):
            reploid.report(samples, self.rows, {})


if __name__ == "__main__":
    unittest.main()
