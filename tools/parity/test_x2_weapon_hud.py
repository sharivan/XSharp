"""X2 USA weapon-meter and shoulder-selection palette controls."""

from hashlib import sha256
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

    def test_every_packed_stock_uses_the_same_nine_oam_slots(self):
        digest = sha256()
        for energy in range(256):
            p, _ = self.run_meter(16, energy, 0)
            writes = dict(p.writes)
            slots = bytes(writes[0x06601C+i] for i in range(36))
            self.assertEqual(slots[:4], bytes((24, 80, 0x28, 0x36)))
            self.assertNotIn(0x066040, writes)
            digest.update(slots)
        self.assertEqual(digest.hexdigest(), "d0ad93fadf0337b1b5cb878a27db76486d54e15a8af82fda06d6faeff7da17f1")

    def test_selection_stages_both_rows_for_each_weapon_and_stock(self):
        from test_x2_bank08_charge_switch import PLAYER

        digest = sha256()
        for edge in (16, 32, 48):
            for weapon in range(0, 22, 2):
                for stock in (0, 1):
                    p = Probe(self.game, db=6, d=PLAYER)
                    if weapon:
                        p.put(0x1FB9+weapon, 64)
                    p.put(PLAYER+0x36, edge)
                    p.put(PLAYER+0x3A, edge)
                    p.put(PLAYER+0x8E, stock)
                    p.run(0x08BECC, limit=9000)
                    self.assertEqual(p.byte(PLAYER+0x33), 0 if edge == 48 else weapon)
                    self.assertEqual((p.trace.count(0x08BF8E), p.trace.count(0x08BF9D)), (1, 1))
                    self.assertTrue(p.byte(0xA2))
                    digest.update(bytes(p.byte(i) for i in range(0x300, 0x500)))
        self.assertEqual(digest.hexdigest(), "eeafceb6d0eaee508278b09f5fce7209bdaa5e35cb8575e6cacc740238c128f8")

    def test_hidden_bar_does_not_consume_weapon_stock(self):
        for weapon in (0, 16, 20):
            p, work = self.run_meter(weapon, 0xDC, 4)
            self.assertEqual(0xD6E4, p.pc)
            self.assertEqual(1164, work)
            self.assertEqual(0xDC, p.byte(0x1FB9 + weapon))
            self.assertNotIn(0xD5FA, p.trace)
