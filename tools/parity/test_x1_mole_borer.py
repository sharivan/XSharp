"""X1 Mole Borer visits with the original stage 03 foreground.

The two static placements run independently. The player and camera stay fixed,
the map request queue starts empty on each visit and effects stay allocated.
Cart-owner positions for receiver tests are synthetic. Device operations are
boundaries. No command delivery, music, rendering or other actor scheduling.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_placements as placements
from test_x1_bank81_effects import foreground
from test_x1_bank82_successors import motion, select


BODY = 0x0E68
CART = BODY + 64
WEAPON = 0x1228


def fixture(image, event):
    p = foreground(image, 3)
    p.put(0x0B95, layouts.pointer_rows(image, layouts.GAMES["X1"])[3][3], 3)
    p.put(BODY, 1)
    p.put(BODY + 10, 44)
    for address, value in ((BODY + 5, event.x), (BODY + 8, event.y), (0x0BAD, event.x - 56),
                           (0x0BB0, event.y), (0x1E4D, event.x - 128), (0x1E50, event.y - 16)):
        p.put(address, value, 2)
    p.put(0x0BCF, 16)
    p.put(0x0C32, 1)
    return p


def visit(p, tick):
    select(p, BODY)
    p.put(0x0B9C, tick & 255)
    p.put(0x00A5, 0, 2)
    p.put(0x1FA3, p.word(0x1E4D), 2)
    p.put(0x1FA5, p.word(0x1E50), 2)
    p.run(0x80D546, stop=(0x849D07, 0x84A46D), limit=30000)


def cart(p, dx=0, dy=0):
    p.put(CART, 1)
    p.put(CART + 10, 43)
    p.put(CART + 5, p.word(BODY + 5) + dx, 2)
    p.put(CART + 8, p.word(BODY + 8) + dy, 2)
    p.put(WEAPON, 1)
    p.put(WEAPON + 10, 27)
    p.put(WEAPON + 12, CART, 2)
    select(p, WEAPON)
    p.run(0x80D439)


def full_effect_pool(p):
    for slot in range(0x1928, 0x1D08, 32):
        p.put(slot, 1)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class MoleBorerVisits(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        events = placements.decode_directory(cls.image, placements.DIRECTORIES["X1"])[3][2]
        cls.events = [r for r in events if (r.kind, r.selector) == (3, 44)]
        cls.first, cls.second = [fixture(cls.image, event) for event in cls.events]

    def test_activation_band_ignores_player_x_and_preserves_first_marker(self):
        for dy in (-32, -31, 31, 32):
            p = deepcopy(self.first)
            p.put(0x0BAD, 4096, 2)
            p.put(0x0BB0, 2476 + dy, 2)
            visit(p, 1)
            self.assertEqual(p.byte(BODY + 1), 2 if abs(dy) < 32 else 0)
            self.assertEqual((p.byte(BODY + 22), p.byte(BODY + 23)), (0x49, 128))
            if abs(dy) == 32:
                for tick in range(2, 32):
                    visit(p, tick)
                    self.assertNotIn(0x83C0D7, p.trace)
                self.assertEqual((p.byte(0x0BA3), p.byte(BODY + 19)), (0, 5))

    def test_activated_borers_keep_digging_behind_the_camera(self):
        for setup, expected in ((self.first, (576, 2476)), (self.second, (2744, 876))):
            p = deepcopy(setup)
            visit(p, 1)
            x = p.word(BODY + 5)
            p.put(0x0BAD, x + 640, 2)
            p.put(0x1E4D, x + 512, 2)
            for tick in range(2, 130):
                visit(p, tick)
                self.assertEqual(p.byte(BODY), 1)
            self.assertEqual((p.word(BODY + 5), p.word(BODY + 8)), expected)

    def test_original_placements_pause_pose_during_fall(self):
        self.assertEqual([(r.index, r.x, r.y) for r in self.events], [(5, 416, 2476), (48, 2592, 872)])
        for i, setup in enumerate((self.first, self.second)):
            p = deepcopy(setup)
            commands = []
            cuts = []
            p.put(0x7FF230, 0x77)
            p.put(0x7FF231, 0x55)
            for tick in range(1, 54):
                visit(p, tick)
                self.assertEqual((p.pc, p.m, p.ix), (0x80FAA7, 16, 8))
                if 0x83C0D7 in p.trace:
                    cuts.append(tick)
                    self.assertEqual((p.byte(0x7FF230), p.byte(0x7FF231)), (0, 0x55))
                if 0x83C047 in p.trace:
                    commands.append(tick)
                    self.assertLess(p.trace.index(0x83C0D7), p.trace.index(0x8088A2))
                    self.assertLess(p.trace.index(0x8088A2), p.trace.index(0x82823E))
                if i == 1 and 2 <= tick <= 7:
                    self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 19)), (4, 4))
                if i == 1 and tick == 8:
                    self.assertEqual(motion(p, BODY), (663872, 224320, 320, -384))
            delay = 6 * i
            self.assertEqual(cuts, [2] + list(range(6 + delay, 54, 5)))
            self.assertEqual(commands, [16 + delay, 46 + delay])
            self.assertEqual((p.byte(0x0BA3), p.word(0x0B72), p.word(0x0B74)), (4, 0x2442, 0x3742))

    def test_successful_cuts_update_foreground_even_without_effect_capacity(self):
        for full in (False, True):
            p = deepcopy(self.second)
            if full:
                full_effect_pool(p)
            changes = []
            for tick in range(1, 33):
                visit(p, tick)
                if 0x83C0D7 not in p.trace:
                    continue
                count = p.byte(BODY + 61)
                self.assertEqual(p.trace.count(0x849086), count)
                self.assertEqual(p.trace.count(0x84A33C), int(count > 0))
                writes = [addr for addr, _ in p.writes if 0x7E2000 <= addr < 0x7EA600]
                self.assertEqual(len(writes), 2 * p.trace.count(0x849111))
                if count:
                    self.assertEqual((p.byte(0x1E7A), p.byte(0x1E83)), (4, 2))
                    changes.append((tick, count, len(writes) // 2))
                    if full:
                        self.assertEqual(p.trace.count(0x8282D3), count)
                if tick == 22:
                    self.assertLess(p.trace.index(0x84A33C), p.trace.index(0x83C047))
                    self.assertEqual(p.word(0x7E426A), 0)
            self.assertEqual(changes, [(17, 3, 6), (22, 4, 7), (27, 1, 3), (32, 2, 4)])
            self.assertEqual(sum(p.byte(d + 10) == 35 for d in range(0x1928, 0x1D08, 32)), 0 if full else 31)

    def test_body_hits_spend_the_first_recovery_tick_immediately(self):
        p = deepcopy(self.first)
        p.put(0x0BB0, 2476 + 32, 2)
        for tick in range(1, 8):
            # Present a fresh overlapping column one each visit.
            p.put(WEAPON, 1, 2)
            p.put(WEAPON + 48, 0)
            p.put(WEAPON + 5, p.word(BODY + 5), 2)
            p.put(WEAPON + 8, p.word(BODY + 8), 2)
            p.put(WEAPON + 10, 1)
            p.put(WEAPON + 32, 0xBFB6, 2)
            visit(p, tick)
            self.assertEqual(p.byte(BODY + 1), 2)
            self.assertEqual(p.byte(BODY + 39), 58 if tick < 7 else 56)
            self.assertEqual(p.byte(BODY + 44), (6 - tick) % 6)
            self.assertEqual(0x83BF6F in p.trace, tick in (1, 7))

    def test_idle_drill_only_lethal_hit_selects_ordinary_fall(self):
        p = deepcopy(self.first)
        p.put(0x0BB0, 2476 + 32, 2)
        cart(p, 56, 12)
        self.assertEqual((p.word(WEAPON + 32), p.word(WEAPON + 5), p.word(WEAPON + 8)), (0xC036, 472, 2488))
        visit(p, 1)
        self.assertEqual(p.trace.count(0x849E10), 1)
        self.assertLess(p.trace.index(0x83BFA0), p.trace.index(0x849E10))
        self.assertNotIn(0x83BF77, p.trace)
        self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 39), p.byte(BODY + 62)), (4, 128, 1))
        self.assertEqual((p.byte(0x0B72), p.byte(BODY + 51)), (0x21, 180))
        for tick in range(2, 6):
            visit(p, tick)
            self.assertNotIn(0x83C0A4, p.trace)
            self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 39), p.byte(BODY + 51)), (2, 0, 180))
        self.assertEqual((p.byte(0x0BA3), motion(p, BODY)[0]), (2, 107776))

    def test_body_lethal_hit_runs_the_full_breakup_countdown_with_full_pool(self):
        p = deepcopy(self.first)
        p.put(0x0BB0, 2476 + 32, 2)
        full_effect_pool(p)
        cart(p)
        visit(p, 1)
        self.assertIn(0x83BF77, p.trace)
        self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 39), p.byte(BODY + 51)), (6, 0, 180))
        self.assertEqual((p.byte(0x0B72), p.byte(0x0BA3)), (0x21, 2))
        bursts = []
        for tick in range(2, 182):
            visit(p, tick)
            self.assertEqual(p.pc, 0x80FAA7)
            self.assertEqual(p.byte(BODY + 51), 181 - tick)
            self.assertEqual(bool(p.byte(BODY + 14) & 128), bool((181 - tick) & 1))
            self.assertNotIn(0x83BFBA, p.trace)
            if 0x84A462 in p.trace:
                self.assertEqual(p.trace.count(0x849086), 3)
                self.assertEqual(p.trace.count(0x8282D3), 1)
                bursts.append(tick)
        self.assertEqual(bursts, list(range(4, 181, 4)))
        self.assertEqual((p.word(BODY), p.word(BODY + 32)), (0, 0xCE79))

    def test_breakup_in_air_falls_until_ground_or_stops_at_device_boundary(self):
        for full in (False, True):
            p = deepcopy(self.second)
            if full:
                full_effect_pool(p)
            visit(p, 1)
            cart(p)
            for tick in range(2, 9):
                visit(p, tick)
                self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 51)), (8 if tick < 8 else 6, 182 - tick))
                if not full and tick == 4:
                    self.assertEqual(p.pc, 0x84A46D)
                    self.assertEqual(p.trace.count(0x849086), 3)
                    break
                self.assertEqual(p.pc, 0x80FAA7)


if __name__ == "__main__":
    unittest.main()
