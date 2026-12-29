"""X2 USA $02:AC08 and $08:E57F with the common overlap and steering services."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_bank01_special import SHOT, projectile, update
from test_x2_sonic_slicer import motion

OTHER = SHOT + 64
TARGET = 0x1318


def tick(p, count):
    p.p |= M | X
    p.x &= 255
    p.y &= 255
    p.put(0x09CC, count & 255)
    update(p)


def target(p, addr, x, y, response=1, mode=2):
    p.put(addr, 1)
    p.put(addr + 1, mode)
    p.put(addr + 5, x, 2)
    p.put(addr + 8, y, 2)
    p.put(addr + 32, 0xB7A6, 2)
    p.put(addr + 40, response)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to X2 USA")
class MagnetMineTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_attachment_releases_the_shot_count_before_expiry_then_redirects_peers(self):
        p = projectile(self.image, 13)
        for t in range(99):
            if t == 1:
                target(p, OTHER, 135, 94)
            if t == 97:
                for i, mode in enumerate((0, 2, 4, 6, 8, 10, 2)):
                    target(p, OTHER + i * 64, 127, 86 if i != 6 else 109, mode=mode)
            tick(p, t)
            if t == 1:
                self.assertEqual((p.byte(SHOT + 2), p.byte(SHOT + 3), motion(p)), (2, 0, (32512, 24064, 512, 0)))
            if t == 2:
                self.assertEqual((p.byte(SHOT + 3), p.byte(SHOT + 23), p.byte(SHOT + 19)), (2, 139, 2))
            if t == 12:
                self.assertEqual((p.byte(SHOT + 15), p.byte(0xA0D)), (128, 1))
            if t in (13, 72):
                self.assertEqual((p.byte(SHOT + 55), p.byte(0xA0D), p.byte(0x1F45)), (73 - t, 0, 1))
            if t in (73, 74):
                self.assertEqual((p.byte(SHOT + 1), p.byte(SHOT + 22)), (8, 15 if t == 73 else 8))
            if t == 96:
                self.assertEqual((p.byte(SHOT + 15), p.byte(SHOT + 1)), (128, 8))
            if t == 97:
                self.assertEqual([p.byte(OTHER + i * 64 + 1) for i in range(7)], [0, 8, 8, 8, 8, 10, 2])
                self.assertEqual(p.byte(SHOT + 1), 10)
        self.assertEqual((p.byte(SHOT), p.byte(0xA0D), p.byte(0x1F45)), (0, 0, 0))

    def test_direct_hit_retires_only_after_the_last_explosion_marker(self):
        p = projectile(self.image, 13)
        for t in range(26):
            if t == 1:
                p.put(SHOT + 1, 6)
            tick(p, t)
            if 1 <= t <= 24:
                self.assertEqual((p.byte(SHOT + 48), p.word(SHOT + 32), p.byte(0xA0D)), (t & 1, 0xB7B0, 1))
                self.assertEqual(p.byte(SHOT + 1), 8 if t < 24 else 10)
        self.assertEqual((p.byte(0x1F45), p.byte(0xA0D)), (0, 0))

    def test_steering_is_additive_and_up_clamps_before_down(self):
        for actor in (13, 22):
            p = projectile(self.image, actor)
            tick(p, 0)
            p.put(0x0A0F, 8)
            for i in range(1, 9):
                tick(p, i)
                self.assertEqual(motion(p)[3], -128 * i)
            p.put(0x0A0F, 12)
            tick(p, 9)
            self.assertEqual(motion(p)[3], -896)
            p.put(0x0A0F, 0)
            tick(p, 10)
            self.assertEqual(motion(p)[3], -896)

    def test_growth_and_body_armor_meter_use_distinct_gates(self):
        for armor in (0, 4):
            p = projectile(self.image, 22)
            p.put(0x1FD0, armor)
            p.put(0x1FCA, 0xDA80, 2)
            tick(p, 0)
            for t in range(1, 67):
                target(p, TARGET, p.word(SHOT + 5), p.word(SHOT + 8))
                tick(p, t)
                count = t // 2
                self.assertEqual((p.byte(TARGET), p.byte(SHOT + 55)), (t & 1, count))
                self.assertEqual(p.word(SHOT + 32), 0xBA2D + 4 * (count // 16))
                self.assertEqual(p.word(0x1FCA), min(0xDC00, 0xDA80 + (count * 256 if armor else 0)))

    def test_displacement_uses_the_sign_of_the_word_difference_and_preserves_fractions(self):
        for selector in (0x03, 0x18, 0x1A, 0x25, 0x26, 0x27):
            for distance, direction in ((0, -1), (0x7FFF, -1), (0x8000, 1), (0xFFFF, 1)):
                p = projectile(self.image, 22)
                tick(p, 0)
                x, y = p.word(SHOT + 5), p.word(SHOT + 8)
                target(p, TARGET, (x + distance) & 65535, (y + distance) & 65535)
                p.put(TARGET + 10, selector)
                p.put(TARGET + 4, 37)
                p.put(TARGET + 7, 255)
                p.d = SHOT
                p.p |= M | X
                p.run(0x08E67A)
                self.assertEqual(((x + distance + 5 * direction) & 65535,
                                  (y + distance + 3 * direction) & 65535, 37, 255),
                                 (p.word(TARGET + 5), p.word(TARGET + 8),
                                  p.byte(TARGET + 4), p.byte(TARGET + 7)))

    def test_all_eligible_targets_move_but_an_earlier_inert_overlap_vetoes_absorption(self):
        p = projectile(self.image, 22)
        tick(p, 0)
        tick(p, 1)
        target(p, TARGET, 125, 94, 0)
        target(p, TARGET + 64, 125, 94)
        target(p, TARGET + 128, 124, 93)
        p.put(TARGET + 68, 37)
        tick(p, 2)
        self.assertEqual([motion(p, TARGET + i * 64)[:2] for i in range(3)],
                         [(125 * 256, 94 * 256), (120 * 256 + 37, 91 * 256), (129 * 256, 96 * 256)])
        self.assertEqual((p.byte(TARGET + 64), p.byte(SHOT + 55)), (1, 0))


if __name__ == "__main__":
    unittest.main()
