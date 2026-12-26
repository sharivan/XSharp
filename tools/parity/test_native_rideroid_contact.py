"""Controlled X2 comparisons and invalid evidence checks."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_rideroid_contact as probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set X2 USA")
class RideroidContactTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = probe.native()
        cls.rows, cls.hashes = probe.visits.recorded(probe.DEST, probe.CASES)

    def test_reproduce_reports(self):
        probe.asm.verify(probe.documents(self.native, self.rows, self.hashes), probe.DEST)

    def test_the_claimed_armor_keeps_the_arc_before_the_final_tile_snap(self):
        r, rows, _, _ = probe.analyze(self.native, self.rows)
        self.assertEqual(len(rows), 4)
        self.assertEqual(r["landingDifferences"], [
            [-32, 1, 94, 20, 0, 256, 832, 94, 20, 0, 0, 0],
            [32, 1, 96, 20, 0, -256, 960, 96, 20, 0, 0, 0],
        ])
        self.assertEqual([q[5:7] for q in rows if not q[1]], [[0, -2048]]*2)

    def test_both_sides_centers_and_corners_of_each_reach(self):
        r, _, points, _ = probe.analyze(self.native, self.rows)
        self.assertEqual(len(points), 534)
        expected = set()
        for side in (-1, 1):
            for reach, rx in ((6, 15), (35, 15), (37, 19)):
                for x in (-rx, 0, rx):
                    for y in (-21, 0, 21):
                        if x or y:
                            expected.add((side, reach, side*reach+x, 5+y, 140, 1, 0))
        self.assertEqual(set(map(tuple, r["contactDifferences"])), expected)
        self.assertEqual(r["nativeHit"]-r["managedHit"], 48)

    def test_the_decision_and_number_of_draws_for_every_wall_and_shot_combination(self):
        r, _, _, steps = probe.analyze(self.native, self.rows)
        self.assertEqual(len(steps), 48)
        self.assertEqual(r["motionDifferences"], [
            [318, 77, 1, 1, 3, 12, -376, -1299, 1, 12, 376, -1299, 0],
            [571, 77, 1, 1, 3, 12, 376, -1299, 1, 12, 376, -1299, 0],
        ])
        steps3 = [q for q in steps if q[4] == 3]
        self.assertEqual([q[:4] for q in steps3 if q[8]],
                         [[seed, 77, wall, 1] for seed in (318, 571) for wall in (0, 1)])

    def test_missing_duplicate_underspecified_and_invalid_probes(self):
        for i, j, value in ((0, 2, 7), (1, 1, -32), (2, 5, 2), (3, 3, False), (-1, 5, 4)):
            other = deepcopy(self.rows)
            other["rider-2"][i][j] = value
            with self.assertRaises(ValueError):
                probe.analyze(self.native, other)
        for row in (None, [1, -1], self.rows["rider-0"][1]):
            other = deepcopy(self.rows)
            other["rider-0"].pop(0)
            if row:
                other["rider-0"].append(row)
            with self.assertRaises(ValueError):
                probe.analyze(self.native, other)

    def test_the_report_tracks_new_measurements(self):
        other = deepcopy(self.rows)
        other["rider-0"][1][-2:] = [256, 832]
        other["rider-2"][-1][-1] += 1
        r = probe.analyze(self.native, other)[0]
        self.assertEqual([q[0] for q in r["motionDifferences"]], [318])
        self.assertEqual([row[0] for row in r["landingDifferences"]], [32])


if __name__ == "__main__":
    unittest.main()
