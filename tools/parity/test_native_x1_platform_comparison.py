"""Check the recorded platform and Flamer comparisons without rebuilding the managed engine."""
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_platform_comparison as platforms
from test_x1_crossing_platforms import expected_route


class PlatformComparisonTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.receipt = json.loads((platforms.DEST / "comparison.json").read_text(encoding="utf-8"))
        cls.measured = platforms._unpacked(cls.receipt["observed"])

    def test_fingerprints_and_packed_observations_are_current(self):
        self.assertEqual(self.receipt["hashes"], platforms._hashes())
        self.assertEqual(self.receipt["fixtureSha256"], platforms.sha256(platforms.source().encode()).hexdigest())
        self.assertEqual(self.receipt["observed"], platforms._packed(self.measured))

    def test_malformed_step_repetitions_fail_closed(self):
        for n in (0, -1, 257, 255, 256.0):
            with self.assertRaises(ValueError):
                platforms.decode({"start": [0, 0], "steps": [[1, 0, n]]}, 256)

    def test_managed_fresh_tracks_match_the_route_fields(self):
        count = 0
        cases = [point for group in platforms.GROUPS.values() for point in platforms.points(group)]
        for point, track in zip(cases, self.measured["positions"], strict=True):
            iterator = expected_route(point)
            self.assertEqual([list(next(iterator)) for _ in track], track)
            count += len(track) - 1
        self.assertEqual(count, 18992)
        self.assertEqual([r["differences"] for r in self.receipt["groups"]], [[]] * 4)

    def test_new_children_restart_at_integer_coordinates(self):
        base = self.measured["positions"][22][:121]
        self.assertEqual(self.measured["reuse"], [base] * 3)
        first, second, last = self.receipt["reentry"]
        self.assertEqual([r["changed"] for r in (first, second, last)], [0, 121, 121])
        self.assertEqual(second["deltas"], [[0, 32, 0]])
        self.assertEqual((last["native"], last["managed"]), ([49, 114], [50, 115]))
        self.assertEqual(last["deltas"], [[0, 224, 0], [50, -64, 0], [114, -352, 0]])

    def test_both_directions_keep_the_same_y_history_in_the_paired_fixture(self):
        for side, sign in (("left", -1), ("right", 1)):
            path = self.measured[side]
            self.assertEqual(path[53]["body"], [4, 31, 1968, 646, 646, 647, 648, 649])
            self.assertEqual([part[-2:] for part in path[53]["links"]],
                             [[1968 + sign * (24 + i * 16), 643 + i] for i in range(4)])
            self.assertEqual([part[1] for part in path[83]["links"]], [10] * 4)
            self.assertEqual(path[94]["links"], [])
        self.assertEqual([r["differences"] for r in self.receipt["chains"]], [[], []])


if __name__ == "__main__":
    unittest.main()
