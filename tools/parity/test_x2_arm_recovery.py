"""X2 USA. $98AB can transfer an unfinished arm jump into a standing fall."""

import os
import unittest

from annotated_routines import load_game
from test_x2_airborne_buster_work import PLAYER, dispatch, player


def falling(image, sign, *, carry=True, active=True, timer=1, held=True, dash=False, flags=0):
    direction = 0x0100 if sign > 0 else 0x0200
    facing = 0x40 if sign > 0 else 0
    buttons = direction | (0x8000 if held else 0)
    p = player(image, script=0xA530 if dash else 0xA3AF, ticks=2 if dash else 255,
               charge=200, buttons=buttons, vx=0 if dash else 376 * sign, vy=-621 if dash else 19,
               facing=facing, x=580 * 256, y=927 * 256, active=int(active))
    for k, v in ((2, 8), (3, 2 if dash else 0), (0x58, 0), (0x5A, timer), (0x5B, 1),
                 (0x7D, int(active)), (0x7E, 0), (0x82, 4), (0x87, flags | (4 if carry and not dash else 0)),
                 (0x55, 16), (0x54, 2 if dash else 0), (0x51, 2 if dash else 0),
                 (0x53, direction >> 8), (0x52, 8), (0x8F, 2), (0xA5, 2)):
        p.put(PLAYER + k, v)
    # The probe needs the real tile reader, cached frame and non-firing
    # base selector. Leaving +31 or +6F zero runs a different loader.
    p.put(0x09C2, 0x7EB000, 3)
    p.put(PLAYER + 0x50, 255)
    p.put(PLAYER + 0x10, 255)
    p.put(PLAYER + 0x6F, 0x49)
    p.put(PLAYER + 0x31, 0x9609, 2)
    p.put(PLAYER + 0x11, 0x22 | facing)
    p.put(PLAYER + 0x80, 9)
    p.put(0x09CC, 160 if dash else 150)
    p.put(PLAYER + 0x38, buttons & ~direction if dash else buttons, 2)
    p.put(PLAYER + 0x3A, direction if dash else 0, 2)
    return p


def held_arm(image, sign, entering, timer=2, dash_time=4):
    direction = 0x100 if sign == 1 else 0x200
    facing = 64 if sign == 1 else 0
    p = player(image, script=0xA407 if entering else 0xA61D, ticks=2 if entering else 1,
               charge=0 if entering else 200, buttons=0xC000 | direction,
               vx=sign * 885, vy=1363 if entering else -109, facing=facing)
    p.put(0x09C2, 0x7EB000, 3)
    p.put(0x09CC, 161)
    p.put(PLAYER + 0x20, 0xB045, 2)
    p.put(PLAYER + 0x31, 0x9609, 2)
    p.put(PLAYER + 0x38, (0xC000 if entering else 0) | direction, 2)
    p.put(PLAYER + 0x3A, 0 if entering else 0xC000, 2)
    p.put(PLAYER + 0x5C, 376 if entering else 885, 2)
    for i, v in ((2, 0x50 if entering else 0x54), (3, 0 if entering else 1),
                 (0x10, 255), (0x11, 0x22 | facing), (0x50, 255), (0x52, dash_time),
                 (0x53, direction >> 8), (0x55, 16), (0x58, 2 if entering else 0),
                 (0x5A, timer), (0x5B, 1), (0x6F, 0x49), (0x7E, int(entering)),
                 (0x80, 9), (0x82, 4), (0xA2, 0x20), (0xA4, 0x56 if entering else 0x38), (0xA5, 2)):
        p.put(PLAYER + i, v)
    return p


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the supplied X2 USA image")
class ArmRecovery(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_alt_fall_keeps_incoming_velocity(self):
        for sign, base, normal in ((1, 24292, 24816), (-1, 24288, 24844)):
            for carry in (True, False):
                for held in (True, False):
                    for active in (True, False):
                        p = falling(self.image, sign, carry=carry, held=held, active=active, flags=8)
                        self.assertEqual((base if carry else normal) + (0 if active else 808), dispatch(p))
                        self.assertEqual(carry, 0x0898BA in p.trace)
                        self.assertEqual(not carry, 0x08BE74 in p.trace)
                        self.assertEqual(8, p.byte(PLAYER+0x87))
                        self.assertEqual((0x0208, 0xA530 if carry else 0xA52A, sign*376 & 65535,
                                          0xFFD3 if carry else 0xFFC0),
                                         tuple(p.word(PLAYER+i) for i in (2, 20, 26, 28)))
                        self.assertEqual(3, p.byte(PLAYER+19))

    def test_dash_from_free_fall_reuses_the_jump_direction_timer(self):
        for sign, base in ((1, 47836), (-1, 47924)):
            for active in (True, False):
                for held in (True, False):
                    for timer in (1, 2):
                        p = falling(self.image, sign, active=active, held=held, dash=True, timer=timer)
                        self.assertEqual(base + (0 if active else 808) - (0 if timer == 1 else 5502), dispatch(p))
                        self.assertIn(0x08BB24, p.trace)
                        self.assertIn(0x08BB65, p.trace)
                        self.assertEqual((0x0154, 0xA614, sign*885 & 65535, 0xFF93, 0xB045),
                                         tuple(p.word(PLAYER+i) for i in (2, 20, 26, 28, 32)))
                        self.assertEqual((1, 2, 15), tuple(p.byte(PLAYER+i) for i in (19, 0x51, 0x52)))

    def test_button_dash_in_free_fall_keeps_the_tap_timer_and_the_charged_parts(self):
        for sign, base in ((1, (41406, 15916, 11818, 16600)), (-1, (41548, 15952, 11854, 16636))):
            direction = 0x100 if sign == 1 else 0x200
            for stored in (False, True):
                for latch in (0, 128):
                    for tap in (0, 2):
                        p = falling(self.image, sign, dash=True, timer=2)
                        p.put(PLAYER + 0x20, 0xB045, 2)
                        parts = 1 if stored else 3
                        held = direction | 0x8080 | (0 if stored else 0x4000)
                        p.put(PLAYER + 0x36, held, 2)
                        p.put(PLAYER + 0x38, held & ~0x80, 2)
                        p.put(PLAYER + 0x3A, 0x80, 2)
                        for k, v in ((0x2C, latch), (0x35, parts), (0x51, 8), (0x54, tap), (0x57, 200),
                                     (0x58, 0 if stored else 2), (0x5B, int(stored)), (0x7D, parts),
                                     (0x8F, 2 if stored else 0)):
                            p.put(PLAYER + k, v)
                        for i, pose in enumerate((0xA614, 0xA617, 0xA61A, 0xA61D)):
                            if i:
                                p.put(PLAYER + 0x3A, 0, 2)
                                p.put(PLAYER + 0x36, held & 0x7FFF, 2)
                                p.put(0x09CC, 160 + i)
                            cost = base[i] + (80 if tap else 0)
                            if latch:
                                cost += 38 if i else -16562
                            if stored:
                                cost += (754, 5718, 216, 5716)[i]
                            self.assertEqual(cost, dispatch(p))
                            self.assertEqual(i == 0, 0x08BBCB in p.trace)
                            self.assertNotIn(0x08BB24, p.trace)
                            self.assertEqual(i == 0 and not latch, 0x08D673 in p.trace)
                            self.assertEqual((0x0154, pose, sign * 885 & 65535, 0xFF93, 0xB045),
                                             tuple(p.word(PLAYER + k) for k in (2, 20, 26, 28, 32)))
                            self.assertEqual((parts, 7-i if tap else 8, 15-i, 10-i if latch else 0, parts, 64),
                                             tuple(p.byte(PLAYER + k) for k in (0x35, 0x51, 0x52, 0x56, 0x7D, 0x7E)))

    def test_compact_receiver_and_saved_contact(self):
        for sign, active, latched in ((1, 47836, 31274), (-1, 47924, 31362)):
            for contact in (0, 128):
                p = falling(self.image, sign, dash=True)
                p.put(PLAYER + 0x20, 0xB045, 2)
                p.put(PLAYER + 0x2C, contact)
                self.assertEqual(latched if contact else active, dispatch(p))
                self.assertEqual(not contact, 0x08D673 in p.trace)
                self.assertEqual(0, p.byte(PLAYER + 0x2C))
                self.assertEqual(0 if contact else 2, p.byte(PLAYER + 0x81))
                self.assertEqual(10 if contact else 0, p.byte(PLAYER + 0x56))
            p = falling(self.image, sign)
            p.put(PLAYER + 0x20, 0xB045, 2)
            self.assertEqual(24292 if sign > 0 else 24288, dispatch(p))
            self.assertEqual(0xB045, p.word(PLAYER + 0x20))

    def test_double_press_and_successor_keep_motion_until_the_next_airborne_visit(self):
        for sign in (1, -1):
            for entering in (False, True):
                for time in (1, 4):
                    for timer in (1, 2):
                        with self.subTest(sign=sign, entering=entering, time=time, timer=timer):
                            p = held_arm(self.image, sign, entering, timer, time)
                            start = [p.byte(PLAYER + i) for i in range(4, 10)]
                            clocks = dispatch(p)
                            self.assertEqual((15080 if entering else 16684) + (10 if sign < 0 else 0)
                                             + (5502 if timer == 1 else 0), clocks)
                            self.assertIn(0x08AF07 if entering else 0x08A83F, p.trace)
                            self.assertEqual(start, [p.byte(PLAYER + i) for i in range(4, 10)])
                            self.assertEqual(0x250 if entering else 0x50, p.word(PLAYER + 2))
                            self.assertEqual(0xA3C8 if entering else 0xA407, p.word(PLAYER + 20))
                            self.assertEqual((sign * 885) & 0xFFFF, p.word(PLAYER + 26))
                            self.assertEqual(1363, p.word(PLAYER + 28))
                            self.assertEqual(376, p.word(PLAYER + 0x5C))
                            self.assertEqual([98 if sign > 0 else 34, 2, 95 if entering else 86,
                                              time, int(entering), 2, 1, 2, 2],
                                             [p.byte(PLAYER + i) for i in
                                              (17, 19, 23, 0x52, 0x57, 0x58, 0x7E, 0x8F, 0xA5)])

    def test_only_a_fresh_jump_on_the_fire_edge_supplies_a_launch_velocity(self):
        for sign in (1, -1):
            direction = 0x100 if sign > 0 else 0x200
            for hold, edge, third in ((0x4000, 0x4000, 13772), (0xC000, 0x4000, 13718),
                                      (0xC000, 0xC000, 13678)):
                p = held_arm(self.image, sign, False)
                p.put(PLAYER + 0x57, 85)
                p.put(PLAYER + 0x36, direction | hold, 2)
                p.put(PLAYER + 0x38, direction | (hold & ~edge), 2)
                p.put(PLAYER + 0x3A, edge, 2)
                launch = 1363 if edge == 0xC000 else 0
                for i, expected in enumerate((16684 if launch else 16812, 20582, third)):
                    p.put(0x9CC, 161 + i)
                    if i:
                        p.put(PLAYER + 0x38, direction | hold, 2)
                        p.put(PLAYER + 0x3A, 0, 2)
                    self.assertEqual(expected + (0 if sign > 0 else 10 if i < 2 else -4), dispatch(p))
                    self.assertEqual((launch - (64 if i == 2 else 0)) & 0xFFFF, p.word(PLAYER + 28))
                    self.assertEqual(98 if sign == 1 else 34, p.byte(PLAYER + 17))
                    self.assertEqual(i, p.byte(PLAYER + 0x57))
