"""Regress moving rail support, lift eligibility and the last-link replacement race."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_airport_returns as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class AirportReturns(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = study.asm.load_game("X1")
        cls.data = study.describe(cls.image)

    @classmethod
    def tearDownClass(cls):
        study.describe.cache_clear()

    def test_two_animated_decks_and_no_local_solid_cell(self):
        self.assertEqual(len(self.data["cells"]), 68)
        self.assertEqual(set(self.data["cells"].values()), {0})
        for slot in study.RAILS:
            self.assertEqual(self.data["pictures"][slot], (10, 308, -15, 14, -16, -1, 30))

    def test_both_edges_top_corner_and_secondary_box(self):
        rows = self.data["contacts"]
        for slot in study.RAILS:
            for side, flag, side_bit in ((-1, 0x80, 1), (1, 0xC0, 2)):
                def contact(x, y):
                    return rows[slot, side*x, y][:4]
                self.assertEqual(contact(21, -32), (side*21, -32, 4, 1))
                self.assertEqual(contact(22, -32), (side*22, -32, 0, 0))
                self.assertEqual(contact(20, -31), (side*20, -32, 4, 1))
                self.assertEqual(contact(20, -30), (side*21, -30, flag | side_bit, 0))
                self.assertEqual(contact(21, -31), (side*21, -31, flag | side_bit, 0))
                for x in (22, 24, 29):
                    self.assertEqual(contact(x, -31), (side*x, -31, flag, 0))
                self.assertEqual(contact(30, -31), (side*30, -31, 0, 0))
            self.assertEqual(rows[slot, 0, 8][:4], (0, 8, 8, 0))
            self.assertEqual(rows[slot, 0, 9][:4], (0, 9, 0, 0))

    def test_old_rider_moves_once_after_leaving(self):
        for slot, (_, _, direction) in study.RAILS.items():
            for side in (-1, 1):
                last, next_visit = self.data["releases"][slot, side*21]
                self.assertEqual(last, (side*22, -32, 0, 0, 1, direction))
                flag = (0x80 if side < 0 else 0xC0) if direction < 0 else 0
                self.assertEqual(next_visit, (side*22, -32-direction, flag, 0, 0, 0))

    def test_both_edges_admit_the_individual_item_then_follow(self):
        lifts = self.data["lifts"]
        self.assertEqual([r[0] for r in lifts], list(range(12)))
        self.assertEqual([r[1] for r in lifts], list(range(0x1838, 0x1627, -48)))
        self.assertEqual([r[2] for r in lifts], [1968, 2048, 2128, 2224, 2304, 2624,
                                                  2720, 2816, 2912, 3024, 3120, 728])
        for parameter, _, _, y, height, passenger in lifts:
            self.assertEqual(height, y + (11 if parameter % 2 else -11))
            self.assertEqual(passenger, height - 19)
        self.assertEqual(lifts[-1][-1], -6)

    def test_vacancy_does_not_retry_without_new_return(self):
        rows = self.data["full"]
        self.assertEqual(rows[0][1:5], (1, 1, 0, 1))
        self.assertEqual(rows[1][1:5], (0, 0, 0, 0))
        self.assertEqual([r[3] for r in rows[2:-1]], list(range(1, 11)))
        self.assertEqual(rows[-1], (13, 1, 1, 0, 1, study.CARRIER))

    def test_last_links_veto_replacement_on_their_retirement_visit(self):
        self.assertEqual(self.data["survivor"], (1, 5, study.CARRIER))
        early, late = self.data["early"], self.data["late"]
        self.assertEqual([r[5] for r in early], [2]*11 + [0]*14)
        self.assertEqual(early[11][1:7], (1729, 0, 1, 0, 0, 0))
        self.assertEqual(early[12][1:7], (1729, 0, 0, 0, 0, 0))
        self.assertEqual(late[11][1:7], (1728, 31, 0, 0, 0, 0))
        self.assertEqual(late[12][1:7], (1729, 0, 1, 1, 0, study.SECOND))
        self.assertEqual([r[2] for r in early[13:23]], list(range(1, 11)))
        self.assertEqual(early[23][1:7], (1729, 0, 1, 1, 0, study.SECOND))

    def test_reused_slot_retains_coordinates_until_follow(self):
        for branch, first in (("early", 23), ("late", 12)):
            rows = self.data[branch]
            self.assertEqual(rows[first][6:9], (study.SECOND, 1968, 690))
            for row in rows[first+1:]:
                self.assertEqual(row[6:9], (study.SECOND, 2048, row[9]-19))

    def test_regenerable_report(self):
        self.assertEqual(study.render(self.image, self.data), study.DEST.read_text(encoding="utf8"))


if __name__ == "__main__":
    unittest.main()
