"""X2 USA first stored arm shot. Admit the real $F968 handler at $CEAB."""

import os
import unittest

from annotated_routines import load_game
from test_x2_bank01_buster import buster, SHOT
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x2_arm_flight_work import flight


def first(image, right):
    p = buster(image, 3, right)
    p.put(SHOT + 0x3C, 0x78)
    p.put(SHOT + 0x1A, 0x0178, 2)
    p.put(SHOT + 0x1C, 0xFF13, 2)
    p.put(0x09E9, 0x42 if right else 2)
    p.put(0x0A0D, 1)
    p.trace = PlayerTrace(p)
    return p


def tick(p, i, sign):
    p.put(0x09DD, 144 + i * sign, 2)
    p.put(0x09E0, 120 - i, 2)
    p.put(0x09CC, 117 + i)
    p.put(0xA4, 0)
    p.put(0x1F38, 0)
    p.db = 6
    flight(p)
    start, end = p.trace.index(0xF968), p.trace.index(0xF96C)
    cycles = sum(cost(*p.trace.operations[j], p.trace[j + 1]) for j in range(start, end + 1))
    return cycles, p.byte(0xA4), p.byte(0x1F38)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "requires the X2 USA image")
class FirstArmFlight(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_in_range_preparation_flight_and_loop(self):
        for sign in (1, -1):
            p = first(self.image, sign == 1)
            for i, base in enumerate((1452, 6892, 5082, 2754, 5082, 2824, 6178, 2604,
                                      5992, 2604, 5992, 2604, 6100, 2604, 5992)):
                extra = 32 if i < 6 else 18 if i == 6 else 6
                units = (0, 9, 3, 0, 3, 0, 12, 0, 12, 0, 11, 0, 12, 0, 12)[i]
                self.assertEqual((base + (extra if sign < 0 else 0), 16 if units > 3 else 8 if units else 0, units),
                                 tick(p, i, sign), (sign, i))
                # Launch leaves the vacant record's fractions, VX and VY intact.
                x = 144 + sign * (24 + min(i, 5) + 8 * max(0, i - 6))
                self.assertEqual((x, 117, 128, 64), (p.word(SHOT + 5), p.word(SHOT + 8),
                                                       p.byte(SHOT + 4), p.byte(SHOT + 7)))
                self.assertEqual(0x178 if i < 6 else sign * 2048 & 65535, p.word(SHOT + 26))
                self.assertEqual(0xFF13, p.word(SHOT + 28))
                self.assertEqual((0x46 if sign > 0 else 6, 0, 0x9E), tuple(p.byte(SHOT + j) for j in (17, 18, 22)))
                self.assertEqual((0, 0, 1, 1, 1, 1, 3, 3, 4, 4, 2, 2, 3, 3, 4)[i], p.byte(SHOT + 23))
                self.assertEqual((1, 1, int(i != 0)), (p.byte(0xA0D), p.byte(0xA55), p.byte(0xE9)))

    def test_release_after_a_lethal_receiver_preserves_the_animation(self):
        # $01:8AFE returns to routine 2 before the original action.
        # Exercise the preparation pose, script change and moving shot.
        for sign in (1, -1):
            live = first(self.image, sign == 1)
            hit = first(self.image, sign == 1)
            for i in range(15):
                if i > 1:
                    hit.put(SHOT + 1, 6)
                clocks, count, units = tick(live, i, sign)
                self.assertEqual((clocks + (76 if i > 1 else 0), count, units), tick(hit, i, sign))
                self.assertEqual(2, hit.byte(SHOT + 1))
                self.assertEqual([live.byte(SHOT + j) for j in range(48)],
                                 [hit.byte(SHOT + j) for j in range(48)])

    def test_camera_rejects_after_upload_and_releases_on_the_following_scan(self):
        for sign in (1, -1):
            for edge, saving in ((0x1E5D, 432), (0x1E60, 268)):
                for last in (1, 5, 6, 7, 10, 12):
                    p = first(self.image, sign == 1)
                    q = first(self.image, sign == 1)
                    for i in range(last):
                        self.assertEqual(tick(p, i, sign), tick(q, i, sign))
                    q.put(edge, 500, 2)
                    cycles, size, units = tick(p, last, sign)
                    self.assertEqual((cycles - saving, size, units), tick(q, last, sign))
                    self.assertEqual((8, 0, 1, 1), (q.byte(SHOT + 1), q.byte(0xE9), q.byte(0xA0D), q.byte(0xA55)))
                    self.assertEqual((752, 0, 0), tick(q, last + 1, sign))
                    self.assertEqual((0, 0, 0), (q.word(SHOT), q.byte(0xA0D), q.byte(0xA55)))
