"""P04. X3 Crablaster animation displacement and the two forward terrain probes."""
from functools import cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, M, V, X, Z, Probe
from native_x3_frost_post import catfish


BODY = 0x0D58
SHIFT, SIGN, STORE, CHECK, REST = 0x07B8C4, 0x07B8D7, 0x07B8EA, 0x07B8EE, 0x07B786
NEAR, FAR, MAP = 0x07B8F6, 0x07B913, 0x04BE4F


@cache
def image():
    return asm.load_game("X3")


def walker(attr, x=2128, y=1168):
    p = Probe(image(), db=6, d=BODY, a=0xFE7F, x=0x80, p=C | V)
    p.put(BODY + 17, attr)
    p.put(BODY + 5, x, 2)
    p.put(BODY + 8, y, 2)
    p.put(BODY + 4, 206)
    p.put(BODY + 19, 5)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class CrablasterStride(unittest.TestCase):
    def test_flag_bit_survives_rep_and_selects_subtraction(self):
        for attr in (0x2D, 0x6D, 0xAD, 0xED):
            for magnitude in (1, 2, 7, 15):
                for origin in (0, 2128, 65535):
                    p = walker(attr, origin)
                    p.put(BODY + 15, 0x30 | magnitude)
                    p.run(SHIFT, stop=(SIGN,))
                    self.assertEqual((p.pc, p.x, p.byte(BODY + 53)), (SIGN, magnitude, 1))
                    self.assertEqual(p.p & (M | X | Z), X if attr & 64 else X | Z)
                    p.run(SIGN)
                    self.assertIn(STORE, p.trace)
                    self.assertEqual(0x07B8DA in p.trace, bool(attr & 64))
                    change = -magnitude if attr & 64 else magnitude
                    self.assertEqual(p.word(BODY + 5), (origin + change) & 65535)
                    self.assertEqual(p.byte(BODY + 4), 206)
                    self.assertEqual(p.p & (M | X), M | X)

    def test_one_stride_waits_for_duration_one_before_rearming(self):
        p = walker(0x6D)
        for flags, remaining, x, latch in (
            (0, 5, 2128, 0), (2, 5, 2126, 1), (2, 4, 2126, 1),
            (2, 2, 2126, 1), (2, 1, 2126, 0), (2, 5, 2124, 1),
            (4, 0, 2124, 1), (4, 1, 2124, 0), (3, 1, 2121, 0),
        ):
            p.put(BODY + 15, flags)
            p.put(BODY + 19, remaining)
            p.run(SHIFT)
            self.assertEqual((p.word(BODY + 5), p.byte(BODY + 53)), (x, latch))
            self.assertEqual(CHECK in p.trace, flags != 0)
            self.assertEqual(p.byte(BODY + 4), 206)

    def test_both_probe_offsets_point_in_the_direction_of_the_shift(self):
        for attr in (0x2D, 0x6D, 0xAD, 0xED):
            p = walker(attr)
            p._ram.update(catfish(image()))
            p.put(0x1F18, 5)
            p.put(0x1F1E, 0)
            dx = -24 if attr & 64 else 24
            for pc, depth in ((NEAR, 9), (FAR, 17)):
                p.run(pc, limit=2000)
                self.assertIn(MAP, p.trace)
                dy = -depth if attr & 128 else depth
                self.assertEqual((p.byte(BODY + 41), p.byte(BODY + 42)), (dx & 255, dy & 255))

    def test_seventh_stride_turns_before_terrain_and_preserves_the_mount(self):
        for attr in (0x2D, 0x6D, 0xAD, 0xED):
            for broken in (0, 1):
                p = walker(attr)
                p.put(BODY + 54, 1)
                p.put(BODY + 57, 7)
                p.put(BODY + 58, broken)
                p.run(REST)
                self.assertNotIn(MAP, p.trace)
                self.assertEqual((p.byte(BODY + 16), p.byte(BODY + 17)), (attr ^ 64, attr ^ 64))
                self.assertEqual((p.byte(BODY + 55), p.byte(BODY + 57), p.byte(BODY + 2)),
                                 (1, 0, 6 if broken else 4))


if __name__ == "__main__":
    unittest.main()
