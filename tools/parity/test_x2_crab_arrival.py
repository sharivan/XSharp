"""B220. X2 USA checkpoint 1, from player admission through the first breath."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_bank01_pickups import foreground

PLAYER = 0x09D8
EFFECT = 0x1818  # first free record in the isolated small-effect pool


def entry(image):
    p = foreground(image, 3)
    p.run(0xCE41, limit=1400)
    for i, mask in enumerate((64, 128, 32, 8, 4, 1)):
        p.put(0x7EFFC0 + i, mask)
    for address, value in ((0x1FB4, 1), (0x1FD1, 18), (0x9FF, 18), (0x1F23, 4)):
        p.put(address, value)
    # Hold the checkpoint view. Leave coordinates, spawn delay, pose and
    # water flags to the ROM. No preloaded floor result or moving actors.
    for address, value in ((0x1E5D, 272), (0x1E60, 992), (0x1E68, 512), (0x1E6C, 1824)):
        p.put(address, value, 2)
    return p


def step(p):
    p.db, p.d, p.p = 6, 0, M | X
    for addr in (0xA1, 0xA2, 0xA4, 0x1F38):
        p.put(addr, 0)
    p.run(0xE52E, limit=700)
    p.run(0xCE73, stop={0xCF49}, limit=18000)


def breath(p):
    return (p.word(EFFECT + 10), p.word(EFFECT + 5),
            256 * p.word(EFFECT + 8) + p.byte(EFFECT + 7))


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2")
class CrabArrival(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_contact_latches_after_the_beam_and_counts_on_the_next_frame(self):
        p = entry(self.image)
        cells = []
        for t in range(67):
            step(p)
            self.assertIn(0x08C12D, p.trace)
            self.assertEqual(368, p.word(PLAYER + 5))
            self.assertEqual(min(1119, 992 + 8 * max(0, t - 1)), p.word(PLAYER + 8))
            self.assertEqual((0x20, 0x20), (p.byte(PLAYER + 0x11) & 0x30, p.byte(PLAYER + 0xA2)))
            self.assertEqual(int(t >= 5), p.byte(PLAYER + 0x70))
            self.assertEqual(max(t - 5, 0) % 60, p.byte(PLAYER + 0x71))
            if t < 18:
                self.assertEqual((0x22, 0 if t == 0 else 2, 60, max(0, 4 - max(t - 1, 0))),
                                 (p.byte(PLAYER + 2), p.byte(PLAYER + 3),
                                  p.byte(PLAYER + 0x17) & 127, p.byte(PLAYER + 0x64)))
            elif t <= 25:
                cells.append((p.byte(PLAYER + 0x17) & 127, p.byte(PLAYER + 0x13), p.word(PLAYER + 0x14)))
            if t < 65:
                self.assertEqual(0, p.byte(EFFECT))
            else:
                self.assertEqual((0x030C, 375, 1113 * 256 - (t - 64) * 320), breath(p))
        self.assertEqual([(61, 2, 0xA4A3), (61, 1, 0xA4A3), (66, 1, 0xA4A6), (65, 1, 0xA4A9),
                          (64, 1, 0xA4AC), (63, 1, 0xA4AF), (62, 1, 0xA4B2), (62, 255, 0xA4B5)], cells)

    def test_counter_ending_on_landing_samples_the_uncorrected_position(self):
        p = entry(self.image)
        for _ in range(17):
            step(p)
        self.assertEqual((1112, 11), (p.word(PLAYER + 8), p.byte(PLAYER + 0x71)))
        p.put(PLAYER + 0x71, 59)
        step(p)
        order = [0x08C12D, 0x08C141, 0xCF12, 0x08D261, 0x01EB6A, 0x01EBD7]
        self.assertEqual(order, [pc for pc in p.trace if pc in order])
        self.assertEqual((1119, 0), (p.word(PLAYER + 8), p.byte(PLAYER + 0x71)))
        self.assertEqual((0x030C, 375, (1120 - 6) * 256 - 320), breath(p))
