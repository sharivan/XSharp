"""X2 USA stage twelve. Probe the marker and pad independently of camera admission."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x2_bank01_pickups import foreground

MARKER, PAD = 0x1818, 0x1518
MASKS = (0x14, 1, 2, 4, 8, 16, 32, 64, 128)


def marker(image, selector):
    p = Probe(image, db=6, d=MARKER)
    p.put(MARKER, 1)
    p.put(MARKER + 10, 0x40)
    p.put(MARKER + 11, selector)
    p.put(MARKER + 5, 341, 2)
    p.put(MARKER + 8, 722, 2)
    p.put(PAD + 4, 199)
    p.put(PAD + 7, 123)
    return p


def interactive(image, selector, dx=0):
    p = marker(image, selector)
    p.run(0x2AF185)
    p.d = PAD
    for a, value in ((0x09D8, 0x0201), (0x09DD, 341 + dx), (0x09E0, 738),
                     (0x09F8, 0xE647), (0x1E5D, 245)):
        p.put(a, value, 2)
    p.put(0x9DC, 21)
    p.put(0x9DF, 83)
    p.put(0x9E6, 0x81)
    p.put(0x9FF, 16)
    p.run(0x2AF02D)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Select a local X2 USA image")
class X2RematchPad(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_markers_skip_completed_rooms_and_attempt_exactly_one_large_record(self):
        for selector, mask in enumerate(MASKS, 1):
            for completed in (0, 1, 2, 4, 8, 16, 32, 64, 128, 255):
                with self.subTest(selector=selector, completed=completed):
                    p = marker(self.image, selector)
                    p.put(0x1FD9, completed)
                    # The separate map edit is outside this allocation probe.
                    p.run(0x2AF185, stop={0x2AF19F})
                    if mask & completed:
                        self.assertEqual(0x2AF19F, p.pc)
                        self.assertNotIn(0xDA7D, p.trace)
                        self.assertEqual((341, 722, 3), (p.word(0x2C), p.word(0x2E), p.a & 255))
                        self.assertEqual(0, p.byte(PAD))
                    else:
                        self.assertEqual((0, 1, 0x0D, selector),
                                         tuple(p.byte(a) for a in (MARKER, PAD, PAD + 10, PAD + 11)))
                        self.assertEqual((341, 722, 199, 123), (p.word(PAD + 5), p.word(PAD + 8),
                                                                p.byte(PAD + 4), p.byte(PAD + 7)))
            p = marker(self.image, selector)
            for a in range(PAD, MARKER, 48):
                p.put(a, 1)
            p.run(0x2AF185)
            self.assertEqual(0, p.byte(MARKER))
            self.assertNotIn(0x2AF1AB, p.trace)

    def test_completed_placement_updates_its_own_three_columns_before_retirement(self):
        p = foreground(self.image, 12)
        p.d = MARKER
        p.put(MARKER, 1)
        p.put(MARKER + 10, 0x40)
        p.put(MARKER + 11, 2)
        p.put(MARKER + 5, 344, 2)
        p.put(MARKER + 8, 634, 2)
        p.put(0x1FD9, 1)

        def panel(center):
            def cell(x, y):
                scene = p.byte(0x7EE800 + (y >> 8) * 32 + (x >> 8))
                return p.word(0x7E2800 + 512 * scene + 2 * ((y & 240) + ((x & 240) >> 4)))
            return tuple(tuple(cell(center + dx, y) for dx in (-16, 0, 16)) for y in range(586, 682, 16))

        old, neighbor = panel(344), panel(680)
        p.run(0x2AF185, limit=20000)
        self.assertEqual(0, p.byte(MARKER))
        self.assertNotIn(0xDA7D, p.trace)
        self.assertEqual(18, p.trace.count(0x2AA8C4))
        self.assertEqual(((26, 27, 28), (29, 75, 76), (90, 91, 92),
                          (0, 0, 0), (0, 0, 0), (93, 94, 95)), panel(344))
        self.assertNotEqual(old, panel(344))
        self.assertEqual(neighbor, panel(680))

    def test_setup_returns_before_contact_and_checks_both_masks_and_the_player_gate(self):
        for selector, mask in enumerate(MASKS, 1):
            for completed, busy, dx, accepted in ((0, 0, -11, False), (0, 0, -10, True),
                                                   (0, 0, 10, True), (0, 0, 11, False),
                                                   (mask, 0, 0, False), (0, 1, 0, False)):
                with self.subTest(selector=selector, completed=completed, busy=busy, x=dx):
                    p = interactive(self.image, selector, dx)
                    self.assertEqual((1, 0, 0xE696), (p.byte(PAD + 1), p.byte(PAD + 2), p.word(PAD + 32)))
                    p.put(0x1FD9, completed)
                    p.put(0x0A60, busy)
                    p.run(0x2AF02D)
                    self.assertEqual((2, 0x9E, 341, 722) if accepted else (0, 0, 341 + dx, 738),
                                     (p.byte(PAD + 2), p.byte(0xA7B), p.word(0x09DD), p.word(0x09E0)))
                    self.assertEqual((21, 83), (p.byte(0x9DC), p.byte(0x9DF)))

    def test_floor_then_24_ramp_and_24_countdown_preserve_selector_even_under_pressure(self):
        for selector in range(1, 10):
            for full in (False, True):
                with self.subTest(selector=selector, full=full):
                    p = interactive(self.image, selector)
                    p.run(0x2AF02D)
                    p.run(0x2AF02D)
                    self.assertEqual((2, 0, 0), (p.byte(PAD + 2), p.word(0x1E6E), p.word(0x1E70)))
                    p.put(0xA03, 4)
                    p.run(0x2AF02D)
                    self.assertEqual((4, 245, 245), (p.byte(PAD + 2), p.word(0x1E6E), p.word(0x1E70)))
                    if full:
                        for a in range(MARKER, 0x1D18, 32):
                            p.put(a, 1)
                    for turn in range(1, 49):
                        tick = (selector + turn + 247) & 255
                        p.put(0x9CC, tick)
                        p.run(0x2AF02D)
                        if turn not in (24, 48):
                            x = 341 + (1 if tick % 2 == 0 else -1) * min(turn, 24)
                        self.assertEqual((x, 21, 722), (p.word(0x09DD), p.byte(0x09DC), p.word(0x09E0)))
                        self.assertEqual(0x81 if turn < 24 else 0, p.byte(0x09E6))
                        if turn == 24:
                            self.assertEqual((selector << 8) | 0x40 if full else 0x2C10, p.word(MARKER + 10))
                        self.assertEqual((selector, 128) if turn == 48 else (0, 0),
                                         (p.byte(0x1FB4), p.byte(0x1F36)))


if __name__ == "__main__":
    unittest.main()
