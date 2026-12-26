"""Separate local callback results from native scene aliases and X3 branch exceptions."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_door_geometry as geometry
from native_door_geometry import asm


class DoorComparisonShapeTests(unittest.TestCase):
    def setUp(self):
        self.query = {"Key": "X1/01#60", "Cells": [[i, 0, 1, 5] for i in range(7)]}
        self.expected = {"key": self.query["Key"], "cells": {k: [(5, 61)] * 7 for k in geometry.STEPS}}
        self.actual = {"key": self.query["Key"], "ready": [5] * 7, "opened": [5] * 7, "restored": [5] * 7}

    def compare(self):
        return geometry.differences([self.query], [self.expected], [self.actual])

    def test_remote_points_start_at_six_and_share_a_callback_sample(self):
        self.actual["opened"][-2:] = [4, 6]
        totals, rows = self.compare()
        self.assertEqual([row[1:3] for row in rows], [
            ["initial", 5], ["initial", 6], ["repeat", 5], ["repeat", 6]])
        self.assertEqual(totals["X1"]["initial"], {"local": 1, "remote": 1})

    def test_missing_positions_bad_ids_and_reordered_cases_are_rejected(self):
        self.actual["restored"].pop()
        with self.assertRaises(ValueError):
            self.compare()
        self.actual["restored"].append(1024)
        with self.assertRaisesRegex(ValueError, "map number"):
            self.compare()
        self.actual["key"] = "X1/01#64"
        with self.assertRaisesRegex(ValueError, "placement keys"):
            self.compare()


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in geometry.maps.GAMES),
                     "Requires all three pinned USA images")
class DoorGeometryTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        images = {game: asm.load_game(game) for game in geometry.maps.GAMES}
        cls.result = geometry.recorded(images)

    def test_native_results_and_fixture_fingerprints_match_the_receipt(self):
        asm.verify(geometry.documents(self.result), geometry.DEST, False)
        self.assertEqual(len(self.result["observed"]), 89)
        self.assertEqual([(r["placements"], r["local"], r["remote"]) for r in self.result["summary"]],
                         [(28, 168, 6), (21, 126, 0), (40, 240, 24)])

    def test_repeated_opening_agrees_locally_but_only_native_edits_spread_to_aliases(self):
        rows = [r for r in self.result["changes"] if r[1] == "repeat"]
        self.assertEqual({r[0] for r in rows},
                         {"X1/01#60", "X1/01#64", "X3/10#105", "X3/10#107", "X3/10#122", "X3/10#124"})
        self.assertEqual(len(rows), 30)
        self.assertTrue(all(r[2] >= 6 for r in rows))
        self.assertIn(["X1/01#60", "repeat", 7, 7176, 423, 20, 595, 13, 337], rows)

    def test_only_x3_bypasses_affect_local_open_or_restore_id(self):
        local = [r for r in self.result["changes"] if r[2] < 6]
        self.assertEqual([(r[0], r[2], r[6:]) for r in local if r[1] == "initial"],
                         [("X3/10#43", 2, [424, 0, 308])])
        ending = [r for r in local if r[1] == "restore"]
        self.assertEqual([r[0] for r in ending], ["X3/09#32"] * 6)
        self.assertEqual([r[-1] for r in ending], [13, 14, 15] * 2)
        self.assertTrue(all(r[-2] == 0 for r in ending))
        initial = [r for r in local if r[1] == "before"]
        self.assertEqual(len(initial), 12)
        self.assertEqual({r[0] for r in initial}, {"X1/10#75", "X3/10#43", "X3/10#105"})


if __name__ == "__main__":
    unittest.main()
