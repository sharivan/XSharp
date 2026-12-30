"""X2 USA weapon-meter control, from $00:D5D1 through its own RTS."""

import os
import unittest

from annotated_routines import load_game
from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace
from test_x2_airborne_search import clocks


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class WeaponMeter(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.game = load_game("X2")

    def run_meter(self, weapon, energy, mode):
        p = Probe(self.game, db=6, ix=16)
        p.trace = PlayerTrace(p)
        p.put(0x1F23, mode)
        p.put(0xA0B, weapon)
        p.put(0x1FB9 + weapon, energy)
        p.run(0xD5D1, limit=500)
        self.assertEqual(mode, p.byte(0x1F23))
        return p, sum(clocks(p)) - 128

    def test_selected_weapon_refreshes_even_without_dirty_bit(self):
        for weapon, energy, expected in (
            (2, 0x40, 5242), (4, 0x41, 5614), (6, 0x47, 5272),
            (8, 0x48, 5258), (10, 0x49, 5630), (12, 0x50, 5274),
            (14, 0x58, 5290), (16, 0x5B, 5662), (16, 0x5C, 5726),
            (20, 0xDC, 5726), (20, 0xFF, 5726),
        ):
            with self.subTest(weapon=weapon, energy=energy):
                p, work = self.run_meter(weapon, energy, 0)
                self.assertEqual(0xD6D0, p.pc)
                self.assertEqual(expected, work)
                self.assertEqual(min(28, energy & 63) | 64, p.byte(0x1FB9 + weapon))
                self.assertEqual(9, p.trace.count(0xD5FA))

    def test_hidden_bar_does_not_consume_weapon_stock(self):
        for weapon in (0, 16, 20):
            p, work = self.run_meter(weapon, 0xDC, 4)
            self.assertEqual(0xD6E4, p.pc)
            self.assertEqual(1164, work)
            self.assertEqual(0xDC, p.byte(0x1FB9 + weapon))
            self.assertNotIn(0xD5FA, p.trace)
