"""X1 USA homing weapon. The CPU drives the scan, comparison, turn, spread and smoke."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x1_bank83_weapons import WEAPON, M, X, asm, signed, visit, weapon


def torpedo(image, charged=False, right=True):
    p = weapon(image, 16 if charged else 7, right)
    read = p.byte

    def product(addr):
        # $80:CEB0 reads the product of two preceding multiplier writes.
        # No bus time, geometric result or angle is supplied by this fixture.
        if addr == 0x864216:
            (a, x), (b, y) = p.writes[-2:]
            if (a, b) != (0x864202, 0x864203):
                raise AssertionError("Missing SNES multiplier request")
            p.put(0x4216, x*y, 2)
        return read(addr)

    p.byte = product
    return p


def actor(p, slot, x, y):
    a = 0xE68 + 64*slot
    for k, v in ((0,1), (14,129), (39,1), (40,1), (48,0)):
        p.put(a+k, v)
    p.put(a+5, x, 2)
    p.put(a+8, y, 2)
    return a


def point(p, n=0):
    a = WEAPON + n*64
    return (p.word(a+5), p.word(a+8), p.byte(a+4), p.byte(a+7),
            signed(p.word(a+26)), -signed(p.word(a+28)),
            p.byte(a+55), p.byte(a+59), p.byte(a+61))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to X1 USA 1.0")
class HomingTorpedo(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_launch_evaluates_fifteen_slots_and_keeps_first_integer_tie(self):
        for gate, value in [(0,0), (14,0), (39,0x80), (40,0), (48,1), (None,0)]:
            p = torpedo(self.image)
            first = actor(p, 0, 160, 100)
            last = actor(p, 14, 128, 118)
            if gate is not None:
                p.put(first+gate, value)
            visit(p, sweep=True)
            self.assertEqual(p.word(WEAPON+12), first if gate is None else last)
            self.assertEqual(p.word(WEAPON+57), 18)
            self.assertEqual(point(p), (145,109,32,0,288,0,8,8,12))
            self.assertEqual(p.byte(WEAPON+14), 129)

    def test_turning_visits_use_separate_heading_and_acceleration_indices(self):
        for charged, checks in [
            (False, {6:(154,109,128,0,480,0,8,8,12), 7:(156,108,124,242,508,-14,7,6,12),
                     8:(158,108,148,214,536,-28,6,6,13), 36:(220,73,202,248,0,-692,0,0,0)}),
            (True, {14:(189,109,0,0,1216,0,8,8,12), 15:(193,108,254,241,1278,-15,7,7,12),
                    16:(199,108,53,198,1335,-43,6,6,13), 40:(215,50,2,216,-422,15,23,23,4)})]:
            p = torpedo(self.image, charged)
            actor(p, 0, 220, 75)
            for i in range(max(checks)+1):
                visit(p, sweep=True)
                if i in checks:
                    self.assertEqual(point(p), checks[i], (charged,i))
                self.assertEqual(p.word(WEAPON+57), 83)

    def test_recheck_ignores_draw_and_category_then_reacquires_on_following_visit(self):
        p = torpedo(self.image)
        first = actor(p, 0, 160,100)
        second = actor(p, 1, 175,96)
        visit(p, sweep=True)
        p.put(first+14, 0)
        p.put(first+40, 0)
        for i in range(1, 12):
            if i == 9:
                p.put(first+48, 1)
            visit(p, sweep=True)
            self.assertEqual(p.byte(WEAPON+13), first >> 8 if i < 9 else 0 if i == 9 else second >> 8)
            if i == 9:
                self.assertEqual(point(p), (160,108,131,97,527,-81,6,2,13))
            if i == 10:
                self.assertEqual(p.word(WEAPON+12), second)
                self.assertEqual(point(p), (162,107,160,244,541,-109,6,2,13))

    def test_charged_spread_stops_on_allocation_failure_and_counts_each_owner(self):
        expected = [(145,109,64,0,320,0,8,8,12), (144,111,0,64,0,576,10,16,11),
                    (144,106,0,192,0,-576,6,0,13), (145,110,150,150,406,372,9,12,12),
                    (145,107,150,106,406,-372,7,4,12)]
        for free in range(5):
            p = torpedo(self.image, True)
            for i in range(free+1,8):
                p.put(WEAPON+64*i, 1)
                p.put(WEAPON+64*i+10, 7)
            # Visit only the leader when the remaining slots are occupied.
            visit(p, sweep=free == 4)
            self.assertEqual((p.byte(0xBDD),p.byte(0xC25)), (1+free, 0))
            for n in range(1+free):
                self.assertEqual(p.byte(WEAPON+64*n+11), (0,2,254,1,255)[n])
                if free == 4 or n == 0:
                    self.assertEqual(point(p, n), expected[n])

    def test_exhaust_uses_pre_move_point_and_stationary_effect_five(self):
        left = torpedo(self.image, right=False)
        for _ in range(3):
            visit(left, sweep=True)
        self.assertEqual((left.word(0x192D), left.word(0x1930)), (113,109))
        p = torpedo(self.image)
        for i in range(3):
            visit(p, sweep=True)
            self.assertEqual(p.byte(0x1928), int(i == 2))
        a = p.d = 0x1928
        self.assertEqual((p.byte(a+10),p.byte(a+11),p.word(a+5),p.word(a+8)), (9,5,142,109))
        for tick in range(8):
            p.p |= M | X
            p.x &= 255
            p.y &= 255
            p.run(0x81EFF1)
            self.assertEqual(p.byte(a), int(tick < 7))
            self.assertEqual(p.byte(a+23) & 127, (27,28,28,29,29,30,30,30)[tick])
            self.assertEqual(p.byte(a+19), (1,2,1,2,1,1,2,1)[tick])
