"""Regression controls for X1 B343. Use the exact private USA 1.0 image."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_x1_rangda_orders as check


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class RangdaOrders(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.intro, cls.rows = check.describe(cls.image)

    def test_closed_eyes_keep_the_last_index(self):
        self.assertEqual(self.intro["crossing"], 0x85A2A3)
        self.assertEqual(self.intro["colors"],
                         {t: (v, 0x1885) for t, v in ((0, 0), (10, 0x461), (18, 0x8E2), (26, 0xD43), (34, 0xDA3))})
        for t in (3, 9):
            early, late = self.intro["ink"][t]
            self.assertEqual(early[0], (6, 456, 86, 86))
            self.assertEqual(early[2], (8, 1042, 422, 422))
            self.assertEqual(late[0], (6, 456, 86, 456))
            self.assertEqual(late[2], (8, 1042, 422, 1042))
        for t in (10, 18, 26, 34):
            early, late = self.intro["ink"][t]
            self.assertEqual(early, late)

    def test_first_accepted_pellet_can_precede_the_prior_marker(self):
        rows = self.rows["LNR"]["exposure"]
        for start in (131, 280):
            self.assertEqual([rows[start + i] for i in range(3)],
                             [(1, 1, False), (1, 0, True), (0, 0, True)])

    def test_each_victory_waits_for_the_last_retirement(self):
        self.assertEqual({order: row["hits"] for order, row in self.rows.items()}, {
            "LRN": [133, 166, 315], "RLN": [133, 166, 315], "LNR": [133, 282, 316],
            "RNL": [133, 282, 316], "NLR": [414, 448, 483], "NRL": [482, 926, 959]})
        for order, row in self.rows.items():
            self.assertEqual(row["gate"], row["hits"][-1] + 2)
            self.assertEqual(row["nose"], row["closers"][0] + 2)
            self.assertEqual(row["issues"][0][-1], 3)
            self.assertEqual(row["issues"][-1][-1], 2)

    def test_retired_nose_skips_the_opening(self):
        self.assertEqual({k: v["bypass"] for k, v in self.rows.items()},
                         dict(RLN=None, LRN=None, LNR=284, RNL=284, NLR=416, NRL=484))
        self.assertEqual(self.rows["LNR"]["issues"][-1], (286, "R", 6, 4, 2))
        self.assertEqual(self.rows["NRL"]["issues"][1], (486, "L", 2, 2, 3))

    def test_live_return_restores_pairs_only_with_an_eye(self):
        one = self.rows["LNR"]["paired"]
        self.assertEqual(one["points"], {0x88B37B: 492, 0x88B3D1: 577, 0x88ABC6: 579, 0x88AADD: 648})
        self.assertEqual(one["contacts"], [(303, 2), (346, 1), (356, 8), (389, 2), (432, 1), (463, 4), (475, 2)])
        self.assertEqual(one["changes"], [(581 + 16 * k + d, 66 - k * 22) for k in range(4) for d in (0, 1)])
        neither = self.rows["RLN"]["paired"]
        self.assertEqual(neither["points"], {0x88B37B: 525, 0x88B3D1: 610, 0x88ABC1: 612, 0x88ABA9: 613})
        self.assertEqual(neither["changes"], [])

    def test_small_slot_pressure_and_follower(self):
        self.assertEqual(self.rows["NLR"]["debris"], [(16, True, 48), (15, False, 45), (11, False, 33)])
        parts = self.rows["LNR"]["pieces"]
        self.assertEqual(parts[133], (17, 0, 0, 1))
        self.assertEqual(parts[134], (17, 8, 0, 1))
        self.assertEqual(parts[281], (1, 0, 1, 0))
        self.assertEqual(parts[283], (18, 8, 1, 1))
        self.assertEqual(parts[284], parts[283])
        self.assertEqual(parts[285], (17, 8, 0, 1))
        self.assertEqual(parts[316], (31, 8, 0, 0))
        self.assertEqual(parts[317], (31, 16, 0, 0))

    def test_attempts_follow_global_clock_even_when_full(self):
        for order, start, blocked, milestones in (
            ("RLN", 360, (), [318, 358, 632, 868]),
            ("LNR", 361, (364, 368, 372), [319, 359, 633, 870]),
        ):
            row = self.rows[order]
            self.assertEqual(row["activation"], list(range(start, start + 255)))
            self.assertEqual(row["attempts"], [(t, t not in blocked, 3) for t in row["activation"] if not t % 4])
            self.assertEqual(row["transitions"], milestones)
            self.assertEqual(row["terminal"], milestones[-1])

    def test_report_is_current(self):
        self.assertEqual(check.render(self.image, (self.intro, self.rows)), check.DEST.read_text(encoding="utf8"))


if __name__ == "__main__":
    unittest.main()
