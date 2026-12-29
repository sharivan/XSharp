"""P04. X3 horizontal recovery, fall selector and dry Frost Shield release."""
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
from native_probe import C, M, X, Probe
from test_x3_catfish_landing_order import advance
from test_x3_frost_scan import ARM, D, arm_ready


def recovery(base, steer):
    """Reuse the stage 01 dry scan. Move it above the floor in a fixed viewport."""
    p = deepcopy(base)
    for a in (0x1E5D, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 2304, 2)
    for a in (0x1E60, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, 1280, 2)
    p.put(ARM + 1, 6 if steer else 2)
    p.put(D + 2, 0x0056 if steer else 0x0156, 2)
    for off, value in ((5, 2495), (8, 1360), (0x22, 2495), (0x24, 1360),
                       (43, 0), (26, 0), (28, -448), (0x5C, 885)):
        p.put(D + off, value, 2)
    for off, value in ((0x50, 32), (0x6F, 0), (0x87, 0), (0x5E, 0),
                       (0x1E, 64), (0x2F, 8), (0x4E, 1), (0x4F, 3)):
        p.put(D + off, value)
    p.d, p.a = D, 0x1E
    p._status(M | X)
    p.run(0x04B8F4)
    advance(p, 0, 0x0200 if steer else 0)
    return p


def watch(p, replace=False):
    events = []

    class Trace(list):
        def append(self, pc):
            if replace and pc == 0x0484FB and p.d == D:
                if (p.a & 255, p.m, p.ix) != (0x57, 8, 8):
                    raise AssertionError("Expected the recovery selector in byte A")
                p.a = (p.a & 0xFF00) | 7
            if pc == 0x04B8F4 and p.d == D:
                events.append(("select", p.a & 255))
            if pc == 0x01BBF7 and p.d == ARM:
                events.append(("socket", p.p & C))
            super().append(pc)

    p.trace = Trace()
    return events


def row(p):
    return p.word(D + 20), p.byte(D + 23) & 127, p.byte(D + 19)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class FallSelector(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.ready = arm_ready(cls.image)

    def test_steering_and_expiry_reach_the_same_selector_with_different_speeds(self):
        for steer in (True, False):
            p = recovery(self.ready, steer)
            self.assertEqual(0x048BC0 in p.trace, steer)
            self.assertEqual(0x048B84 in p.trace, steer)
            self.assertIn(0x048BB7, p.trace)
            self.assertEqual((p.byte(D + 0x4E), p.byte(D + 0x4F)), (7 if steer else 0, 0))
            self.assertEqual((p.word(D + 2), p.byte(D + 0x87), p.byte(D + 80)), (8, 4, 33))
            self.assertEqual(p.word(D + 28), 0 if steer else 0xFE40)
            self.assertEqual((p.byte(ARM + 1), p.word(ARM + 58)), (6 if steer else 2, 358))
            events = watch(p)
            advance(p, 1, 0x0200 if steer else 0)
            self.assertEqual(events, [("select", 0x57), ("socket", 1)])
            self.assertLess(p.trace.index(0x0484F7), p.trace.index(0x0484FB))
            self.assertNotIn(0x0484F0, p.trace)
            self.assertNotIn(0x048505, p.trace)
            self.assertEqual(p.byte(D + 0x87), 0)
            self.assertEqual(p.word(D + 28), 0xFFC0 if steer else 0xFE00)
            self.assertEqual((row(p), p.byte(D + 80)), ((0xCF2A, 27, 3), 33))
            self.assertEqual((p.word(ARM + 1), p.word(ARM + 58)), (10, 357))
            self.assertLess(p.trace.index(0x018C42), p.trace.index(0x01BC02))

    def test_changing_only_the_row_preserves_motion_and_keeps_the_weapon(self):
        for steer in (True, False):
            normal = recovery(self.ready, steer)
            alternate = deepcopy(normal)
            events = watch(alternate, True)
            for t in range(1, 7):
                for p in (normal, alternate):
                    advance(p, t, 0x0200 if steer else 0)
                self.assertEqual(events, ([("select", 7)] if t == 1 else []) + [("socket", 0)])
                events.clear()
                for off in (2, 4, 5, 7, 8, 26, 28):
                    self.assertEqual(normal.word(D + off), alternate.word(D + off), (steer, t, off))
                self.assertEqual(row(normal), (0xCF2A, 27, 4 - t % 4))
                self.assertEqual(row(alternate), (0xCFF2, 36, 4 - t % 4))
                self.assertEqual((normal.byte(D + 80), alternate.byte(D + 80)), (34 - t, 33))
                self.assertEqual((normal.word(ARM + 58), alternate.word(ARM + 58)), (357, 358 - t))
                self.assertEqual(alternate.word(ARM + 1), 0x0406 if steer else 0x0402)

    def test_ordinary_fall_speed_shot_gate_and_firing_underflow(self):
        for variant in ("clear", "shot", "expiry"):
            with self.subTest(variant=variant):
                p = recovery(self.ready, False)
                events = watch(p)
                if variant == "clear":
                    p.put(D + 0x87, 0)
                if variant == "expiry":
                    p.put(D + 0x50, 0)
                key = 0x4000 if variant == "shot" else 0
                advance(p, 1, key, key)
                if variant == "clear":
                    self.assertEqual(events, [("select", 5), ("socket", 0)])
                    self.assertLess(p.trace.index(0x0484F0), p.trace.index(0x048505))
                    self.assertEqual((row(p), p.word(D + 28)), ((0xCFEC, 34, 3), 0xFFC0))
                elif variant == "shot":
                    self.assertIn(0x048514, p.trace)
                    self.assertNotIn(0x04A39D, p.trace)
                    self.assertEqual(events, [("select", 0x57), ("socket", 1)])
                else:
                    self.assertEqual(events, [("select", 0x57), ("select", 0x57), ("socket", 1)])
                    self.assertEqual((p.byte(D + 0x50), p.byte(D + 0x6F)), (0, 0x50))
                    self.assertLess(p.trace.index(0x04A5E6), p.trace.index(0x01BBF1))

    def test_socket_table_masks_high_bit_sign_extends_and_preserves_fractions(self):
        # Player image, displacement index, left-facing integer displacements.
        cells = ((27, 0, 0, 0), (34, 26, -22, -9), (35, 28, -23, -8),
                 (36, 30, -23, -7), (37, 32, -25, -6), (57, 50, -30, -4))
        for image, index, dx, dy in cells:
            for facing in (0, 64):
                for flag in (0, 128):
                    p = Probe(self.image, db=6, d=ARM, p=M | X | C)
                    for a, v in ((D + 5, 1500), (D + 8, 1120), (ARM + 5, 500), (ARM + 8, 600)):
                        p.put(a, v, 2)
                    for a, v in ((D + 17, facing), (D + 23, image | flag), (ARM + 17, 0x93),
                                 (ARM + 4, 61), (ARM + 7, 37)):
                        p.put(a, v)
                    p.run(0x018C24)
                    self.assertEqual((p.m, p.ix, p.x, p.p & C), (8, 8, index, int(not index)))
                    self.assertEqual((p.byte(ARM + 4), p.byte(ARM + 7)), (61, 37))
                    self.assertEqual(p.byte(ARM + 17), 0x93 | facing)
                    pos = (1500 + (-dx if facing else dx), 1120 + dy) if index else (500, 600)
                    self.assertEqual((p.word(ARM + 5), p.word(ARM + 8)), pos)


if __name__ == "__main__":
    unittest.main()
