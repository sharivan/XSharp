"""X1 USA horizontal extension and vertical halves, one native weapon sweep per visit."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x1_bank83_weapons import WEAPON, asm, signed, visit, weapon


def step(p, tick, contact=None):
    p.put(0x0B9C, tick)
    if contact:
        p.put(WEAPON + 1, contact)
        p.put(WEAPON + 2, 0, 2)
    visit(p, sweep=True)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to X1 USA 1.0")
class StormTornado(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_horizontal_wind_grows_in_place_then_travels_even_after_contacts(self):
        for right in (False, True):
            sign = 1 if right else -1
            p = weapon(self.image, 11, right, pose=2)
            for tick in range(90):
                step(p, tick, {4: 4, 36: 8, 66: 6}.get(tick))
                x = 128 + sign * (16 + 8 * max(0, tick-65))
                if not p.byte(WEAPON):
                    self.assertEqual(tick, 84 if right else 85)
                    self.assertEqual(p.byte(0x0BDD), 0)
                    break
                self.assertEqual((signed(p.word(WEAPON+5)), p.word(WEAPON+8)), (x, 112))
                self.assertEqual(signed(p.word(WEAPON+26)), sign * 2048)
                self.assertEqual(p.trace.count(0x82808F), int(tick > 0 and not tick % 2))
                if tick:
                    self.assertEqual(p.word(WEAPON+32), 0xBF14 + 4 * min(7, tick // 8))
                self.assertEqual(p.byte(WEAPON+2), 4 if x < -32 or x >= 288 else 2 if tick >= 65 else 0)
            else:
                self.fail("No retirement after leaving the extended camera bounds")

    def test_two_halves_have_separate_drawing_and_hit_regions_but_one_owner(self):
        p = weapon(self.image, 20, True, y=50)
        for tick in range(56):
            step(p, tick, {4: 4, 30: 8, 51: 6}.get(tick))
            if tick == 55:
                self.assertEqual((p.byte(WEAPON), p.byte(WEAPON+64), p.byte(0x0BDD), p.byte(0x0C25)), (0,)*4)
                continue
            self.assertEqual((p.byte(0x0BDD), p.byte(0x0C25)), (1, 1))
            self.assertEqual(p.trace.count(0x82808F), 2 * int(tick > 0 and not tick % 2))
            for lower, at in enumerate((WEAPON, WEAPON+64)):
                self.assertEqual((p.byte(at+10), p.byte(at+11)), (20, 20 * lower))
                self.assertEqual((p.word(at+5), signed(p.word(at+8))), (128, 146 if lower else -46))
                phase = 0 if tick <= 12 else 2 if tick <= 42 else 4 if tick <= 53 else 6
                self.assertEqual(p.byte(at+2), phase)
                if 14 <= tick <= 43:
                    self.assertEqual(p.byte(at+55), 43-tick)
                if tick:
                    self.assertEqual(p.word(at+32), 0xBFD4 + 4 * (p.byte(at+15) & 15))

    def test_charged_setup_tolerates_a_full_pool(self):
        p = weapon(self.image, 20, False)
        for k in range(1, 8):
            p.put(WEAPON + 64*k, 1)
        visit(p)
        self.assertEqual((p.byte(WEAPON+1), p.byte(0x0C25), p.byte(0x0BDD)), (2, 1, 1))
        self.assertTrue(all(p.byte(WEAPON + 64*k + 10) == 0 for k in range(1, 8)))

    def test_hitbox_tables_follow_the_animation_flags(self):
        for address, entries in (
                (0x86BF14, [(-5, 0, 22, 18), (-9, 0, 27, 18), (-17, 0, 33, 18), (-25, 0, 42, 18),
                            (-33, 0, 50, 18), (-41, 0, 58, 18), (-50, 0, 67, 18), (-56, 0, 72, 18)]),
                (0x86BFD4, [(0, 0, 40, 83), (0, 14, 40, 66), (0, 27, 40, 54), (0, 43, 40, 38),
                            (0, 59, 40, 22), (0, -16, 40, 100), (0, -32, 40, 83), (0, -44, 40, 70),
                            (0, -60, 40, 53), (0, -76, 40, 36), (0, -91, 40, 21)])):
            for i, row in enumerate(entries):
                self.assertEqual(asm.read(self.image, address+4*i, 4), bytes(value & 255 for value in row))
