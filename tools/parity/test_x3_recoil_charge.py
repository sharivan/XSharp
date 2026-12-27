"""X3 USA. A pending hurt request and an active charged weapon gate different visits."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x3_player_actions import D, player, visit


def incoming(image, weapon, arms, state):
    p = player(image, action=6)
    p.put(0x1FD1, arms)
    if weapon:
        p.put(0x1FB9+weapon, 0x5C00, 2)
    for off, value in ((0xA3, 0x8E), (0x30, 1), (0x33, weapon), (0x37, 64), (0x39, 64), (0x67, 3)):
        p.put(D+off, value)
    for off, value in zip(FIELDS, state, strict=True):
        p.put(D+off, value)
    return p


FIELDS = (0x57, 0x58, 0x5B, 0x5A, 0x82, 0x8E, 0x8F)


def charge(p):
    return tuple(p.byte(D+i) for i in FIELDS)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3 to the X3 USA image")
class X3RecoilCharge(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_pending_request_holds_the_counter_then_all_hurt_visits_and_the_idle_request_charge(self):
        for weapon, arms in ((0, 0), (0, 2), (14, 2), (16, 2)):
            with self.subTest(weapon=weapon, arms=arms):
                p = incoming(self.image, weapon, arms, (2, 2, 0, 0, 12, 0, 0))
                for age in range(1, 32):
                    visit(p, 4)
                    self.assertLess(p.trace.index(0x048207), p.trace.index(0x048613))
                    self.assertEqual(age+1, p.byte(D+0x57))
                    self.assertEqual(14 if age <= 30 else 0, p.byte(D+2))
                self.assertEqual((32, 4, 4, 2, 2, 0, 0), charge(p))

    def test_palette_ticks_on_impact_then_release_consumes_the_correct_stock(self):
        for weapon in (0, 14):
            with self.subTest(weapon=weapon):
                p = incoming(self.image, weapon, 2, (140, 8, 1, 1, 12, 1, 1))
                p.put(D+0x37, 0)
                visit(p, 4)
                self.assertEqual((140, 8, 1, 2, 14, 1, 1), charge(p))
                visit(p, 4)
                self.assertEqual((140, 0, 0, 0, 14, 0, 0) if weapon else (140, 0, 1, 1, 14, 0, 1), charge(p))
                self.assertEqual(0, p.byte(0x10D8))

    def test_charged_ice_and_input_lock_hold_the_counter_even_after_impact(self):
        for offset, value in ((0x7D, 1), (0x7D, 2), (0x6E, 1)):
            with self.subTest(offset=offset, value=value):
                idle = (201, 0, 0, 0, 12, 0, 0)
                p = incoming(self.image, 14, 2, idle)
                visit(p, 4)
                # Entry clears +$6E. Apply the independent lock after it.
                p.put(D+offset, value)
                visit(p, 4)
                self.assertEqual(idle, charge(p))
                p.put(D+offset, 0)
                visit(p, 4)
                self.assertEqual((0, 2, 0, 0, 12, 0, 0), charge(p))


if __name__ == "__main__":
    unittest.main()
