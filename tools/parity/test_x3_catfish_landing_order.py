"""P04. Stage 05 floor correction, subsequent landing and player requests."""
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
from native_probe import M, X
from test_x3_player_actions import D, available, foreground, player


def descending(image, base, x=2081, x_fraction=28, y=1167, fraction=97, vy=-768, timer=22, ticks=4):
    """Enter the ongoing fall with row $57. Fix the view around the approach."""
    p = player(image, 0x0208, x=x, y=y, stage=5, base=base)
    for a in (0x1E5D, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, x - 128, 2)
    for a in (0x1E60, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, 1024, 2)
    p.d, p.a = D, 0x57
    p._status(M | X)
    p.run(0x04B8F4)
    for off, value in ((4, x_fraction), (7, fraction), (0x11, 0x22), (0x13, ticks), (0x1E, 64),
                       (0x2F, 8), (0x50, timer), (0x6F, 0 if timer < 128 else 0x50), (0x0F, 0x82),
                       (0x17, 0x9B), (0x4E, 7)):
        p.put(D + off, value)
    p.put(D + 0x1C, vy, 2)
    return p


def advance(p, t, key=0, fresh=0):
    available(p)
    p.put(0x09CB, t)
    p.put(D + 0x36, key, 2)
    p.put(D + 0x3A, fresh, 2)
    p.run(0x00D957, hooks={0x01802B: lambda _: None, 0x018000: lambda _: None}, limit=26000)


def signature(p):
    return p.word(D + 2), p.byte(D + 0x17) & 127, p.byte(D + 0x13), p.byte(D + 0x50)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class LandingOrder(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.base = foreground(cls.image, 5, 5)

    def test_one_fractional_unit_selects_the_first_contact_and_next_dispatch(self):
        for fraction, override, hit in ((191, 8, False), (192, 8, True), (191, 0, True)):
            with self.subTest(fraction=fraction, override=override):
                p = descending(self.image, self.base, y=1164, fraction=fraction)
                p.put(D + 0x2F, override)
                advance(p, 0)
                self.assertLess(p.trace.index(0x048599), p.trace.index(0x04B597))
                self.assertEqual(p.word(D + 8), 1167)
                self.assertEqual(p.byte(D + 7), (fraction + 64) & 255)
                self.assertEqual(0x04C18C in p.trace, bool(override))
                self.assertEqual(p.byte(D + 0x2B) & 4, 4 if hit else 0)
                self.assertEqual((p.byte(D + 0x5E), p.word(D + 2)), (0, 0x0208))
                advance(p, 1)
                self.assertEqual(0x04851D in p.trace, hit)
                self.assertEqual((p.byte(D + 0x5E) & 4, p.word(D + 2)),
                                 (4, 0x020A) if hit else (0, 0x0208))

    def test_first_floor_correction_and_steering_on_the_second_landing_visit(self):
        p = descending(self.image, self.base)
        advance(p, 0)
        self.assertEqual(signature(p), (0x0208, 27, 3, 21))
        self.assertEqual((p.word(D + 8), p.byte(D + 7), p.word(D + 28)), (1167, 161, 0xFCC0))
        self.assertEqual(p.byte(D + 0x2B), 4)
        self.assertEqual(p.byte(D + 0x5E), 0)
        advance(p, 1)
        self.assertEqual(signature(p), (0x020A, 37, 2, 20))
        self.assertEqual((p.byte(D + 0x4E), p.byte(D + 0x5E)), (3, 4))
        self.assertLess(p.trace.index(0x048012), p.trace.index(0x04851D))
        self.assertLess(p.trace.index(0x0485D1), p.trace.index(0x0485F0))
        advance(p, 2, 0x0200, 0x0200)
        self.assertIn(0x04860B, p.trace)
        self.assertEqual(signature(p), (0x0204, 13, 2, 19))
        self.assertEqual((p.word(D + 5), p.byte(D + 4), p.word(D + 26)), (2079, 164, 0xFE88))
        self.assertEqual((p.word(D + 8), p.byte(D + 7), p.word(D + 28)), (1167, 161, 0))

    def test_timer_underflow_rebinds_the_first_landing_image(self):
        for timer, image in ((1, 28), (2, 37)):
            with self.subTest(timer=timer):
                p = descending(self.image, self.base, timer=timer)
                advance(p, 0)
                self.assertEqual(p.byte(D + 0x50), timer - 1)
                advance(p, 1)
                self.assertEqual(signature(p), (0x020A, image, 2, (timer - 2) & 255))
                self.assertEqual(0x04A5E6 in p.trace, timer == 1)
                self.assertEqual(p.trace.count(0x04B8F4), 1 + int(timer == 1))
                self.assertEqual(p.byte(D + 0x6F), 0x50 if timer == 1 else 0)

    def test_no_input_preserves_velocity_through_request_and_pauses_the_firing_timer_twice(self):
        p = descending(self.image, self.base, 1542, 71, 1166, 62, -1280, 9, 3)
        expected = [
            (0x0208, 27, 2, 8), (0x020A, 37, 2, 7), (0x020A, 37, 1, 6),
            (0x020A, 38, 3, 5), (0, 38, 3, 5), (0x0200, 49, 5, 5),
            (0x0200, 49, 4, 4), (0x0200, 49, 3, 3), (0x0200, 49, 2, 2),
            (0x0200, 49, 1, 1), (0x0200, 50, 2, 0), (0x0200, 0, 80, 255),
        ]
        for t, row in enumerate(expected):
            advance(p, t)
            self.assertEqual(signature(p), row, t)
            self.assertEqual((p.word(D + 8), p.byte(D + 7)), (1167, 126), t)
            self.assertEqual(p.word(D + 28), 0xFAC0 if t < 5 else 0, t)
            self.assertEqual(0x0485F6 in p.trace, t == 4)
            self.assertEqual(0x0482F4 in p.trace, t == 5)
            self.assertEqual(0x04A5E0 in p.trace, t < 4, t)
            self.assertEqual(0x04A61B in p.trace, t >= 6, t)
            self.assertEqual(p.byte(D + 0x6F), 0x50 if t == 11 else 0)

    def test_jump_precedes_steering_at_three_opportunities_and_expires_on_the_fourth(self):
        start = descending(self.image, self.base)
        advance(start, 0)
        for when in (1, 2, 3, 4):
            with self.subTest(when=when):
                p = deepcopy(start)
                for t in range(1, when):
                    advance(p, t)
                advance(p, when, 0x8200, 0x8200)
                self.assertEqual(p.byte(D + 0x4E), 4 - when)
                self.assertEqual(0x0485FF in p.trace, when < 4)
                self.assertEqual(0x0485F6 in p.trace, when == 4)
                self.assertNotIn(0x048608, p.trace)
                self.assertEqual(p.word(D + 2), 6 if when < 4 else 0)


if __name__ == "__main__":
    unittest.main()
