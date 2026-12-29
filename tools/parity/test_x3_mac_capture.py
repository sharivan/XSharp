"""X3 $62/00. The fixed record tests the previous $1C/80 centre."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe, C

FIXED = 0x0CC8
SHOT = 0x1318


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Private X3 USA image required")
class MacCapture(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_both_extents_are_inclusive_ignoring_fraction(self):
        for dx, dy, hit in (
                (-15, -1, False), (-14, -1, True), (14, -1, True), (15, -1, False),
                (0, -24, False), (0, -23, True), (0, 21, True), (0, 22, False),
                (14, 21, True), (-14, -23, True)):
            p = Probe(self.image, db=6, d=FIXED, ix=16)
            p.x = SHOT
            for entity, x, y, shape, fraction in (
                    (FIXED, 160, 120, 0xB404, 255), (SHOT, 160 + dx, 120 + dy, 0xD4C7, 0)):
                p.put(entity + 4, fraction)
                p.put(entity + 7, fraction)
                p.put(entity + 5, x, 2)
                p.put(entity + 8, y, 2)
                p.put(entity + 0x20, shape, 2)
            p.run(0x04CC5C)
            self.assertEqual(bool(p.p & C), hit, (dx, dy))

    def test_dialogue_defers_font_and_palette_while_an_object_transfer_is_pending(self):
        for start, admitted in ((0, 0x02FA00), (2, 0x02FA16)):
            for queued in (1, 0x1C, 0xFF):
                effect = 0x1818
                p = Probe(self.image, db=6, d=effect)
                p.put(effect + 2, start)
                p.put(0x1F38, queued)
                p.run(0x02F9E3, stop=(admitted,))
                self.assertNotIn(admitted, p.trace)
                self.assertEqual(p.byte(effect + 2), start)
                p.put(0x1F38, 0)
                p.run(0x02F9E3, stop=(admitted,))
                self.assertEqual((p.pc, p.byte(effect + 2)), (admitted, start + 2))

    def test_fixed_checks_before_advancing_the_projectile(self):
        p = Probe(self.image, db=6, d=FIXED)
        for a, v in ((FIXED, 1), (FIXED + 1, 2), (FIXED + 2, 2), (FIXED + 0x13, 8),
                     (SHOT, 1), (SHOT + 1, 2), (SHOT + 2, 4), (SHOT + 10, 0x1C),
                     (SHOT + 11, 0x80), (SHOT + 0x13, 8), (SHOT + 14, 0x81)):
            p.put(a, v)
        for a, v in ((FIXED + 5, 100), (FIXED + 8, 100), (FIXED + 0x20, 0xB404),
                     (FIXED + 0x0C, SHOT), (FIXED + 0x1E, 0x0D18), (SHOT + 5, 115),
                     (SHOT + 8, 89), (SHOT + 0x20, 0xD4C7), (SHOT + 0x1A, 0xF800)):
            p.put(a, v, 2)
        p.run(0x03AA02)
        self.assertIn(0x04CC5C, p.trace)
        self.assertEqual((p.byte(FIXED + 2), p.word(SHOT + 5), p.byte(SHOT + 1)), (2, 115, 2))
        p.d = SHOT
        p.run(0x08D4A2)
        self.assertNotIn(0x04CC5C, p.trace)
        self.assertEqual((p.word(SHOT + 5), p.byte(SHOT + 1)), (107, 2))
        p.d = FIXED
        p.run(0x03AA02)
        self.assertIn(0x04CC5C, p.trace)
        self.assertEqual((p.byte(FIXED + 2), p.byte(SHOT + 1), p.byte(FIXED + 0x3C)), (4, 4, 120))


if __name__ == "__main__":
    unittest.main()
