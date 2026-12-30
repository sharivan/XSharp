"""P04. Earth Commander arcs project once more before release in X3 USA."""
from functools import cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, Probe


BODY = 0x0D58
ARC = 0x1398


@cache
def image():
    return asm.load_game("X3")


def arc(variant, attributes):
    p = Probe(image(), db=6, d=ARC)
    # The parent has already released its header. Its position, velocity and
    # attributes are still readable through the child's +$3E link.
    for a, v in ((ARC, 1), (ARC + 10, 4), (ARC + 11, variant), (ARC + 4, 96),
                 (ARC + 7, 192), (BODY + 17, attributes), (BODY + 4, 231),
                 (BODY + 7, 7), (BODY + 10, 6)):
        p.put(a, v)
    for a, v in ((ARC + 62, BODY), (BODY + 5, 2077), (BODY + 8, 1164),
                 (ARC + 5, 2077), (ARC + 8, 1164), (0x1E5D, 1800), (0x1E60, 1024)):
        p.put(a, v, 2)
    step(p)
    return p


def step(p, carry=0):
    p.d = ARC
    p.p = (p.p & ~C) | carry
    p.run(0x04EC0A, limit=5000)


def fractions(p):
    return p.byte(ARC + 4), p.byte(ARC + 7)


def reserve_again(p):
    p.d = BODY
    for m in (0x1318, 0x1358):
        p.put(m, 1)
    p.put(BODY, 1)
    p.put(BODY + 1, 2)
    p.put(BODY + 5, 2000, 2)
    p.put(BODY + 8, 1096, 2)
    p.run(0x079CF1, limit=5000)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class EarthArcReturn(unittest.TestCase):
    def test_turn_compare_carry_survives_release_and_reallocation(self):
        for variant in (128, 129):
            for attributes in (0x2B, 0x6B):
                for incoming in (0, 1):
                    with self.subTest(variant=variant, attributes=attributes, incoming=incoming):
                        p = arc(variant, attributes)
                        self.assertEqual((p.word(ARC), fractions(p)), (0x0201, (96, 192)))
                        self.assertEqual((p.byte(ARC + 56), p.byte(ARC + 57)), (attributes ^ 64, 5))
                        step(p, incoming)
                        route = (0x04ECC3, 0x04ED1A, 0x04ED31, 0x04ED55, 0x04EC85, 0x04EC8C, 0x04ECA5)
                        self.assertEqual([pc for pc in p.trace if pc in route], list(route))
                        self.assertNotIn(0x04EC9B, p.trace)
                        expected = (231 + int(attributes == 0x6B), 7)
                        self.assertEqual((p.word(ARC), fractions(p)), (0x0401, expected))
                        self.assertEqual((p.byte(ARC + 56), p.byte(ARC + 57)), (attributes, 4))
                        self.assertEqual(p.byte(ARC + 17), 64 | ((variant & 1) << 7))
                        step(p)
                        self.assertIn(0x04ECD5, p.trace)
                        self.assertIn(0x02D933, p.trace)
                        self.assertEqual((p.word(ARC), fractions(p)), (0, expected))
                        reserve_again(p)
                        self.assertEqual((p.word(ARC), p.byte(ARC + 11), p.word(ARC + 62)), (1, 0, BODY))
                        self.assertEqual((p.word(ARC + 5), p.word(ARC + 8)), (2000, 1096))
                        self.assertEqual(fractions(p), expected)
                        step(p)
                        self.assertEqual((p.word(ARC), fractions(p), p.byte(ARC + 57)), (0x0201, expected, 7))

    def test_regular_pair_still_decrements_on_parent_retirement(self):
        for variant in (0, 1):
            for incoming in (0, 1):
                with self.subTest(variant=variant, incoming=incoming):
                    p = arc(variant, 0x2B)
                    p.put(BODY, 1)
                    p.put(BODY + 1, 4)
                    p.put(BODY + 2, 4)
                    p.put(BODY + 14, 129)
                    p.put(ARC + 57, 6)
                    step(p, incoming)
                    route = (0x04ED13, 0x04ECB3, 0x04ED55, 0x04EC85, 0x04ECA5)
                    self.assertEqual([pc for pc in p.trace if pc in route], list(route))
                    self.assertNotIn(0x04EC8C, p.trace)
                    self.assertEqual(p.byte(ARC + 57), 5)
                    self.assertEqual((p.word(ARC), fractions(p)), (0x0401, (231 + incoming, 7)))

    def test_word_and_high_byte_carry_are_independent_of_vertical_borrow(self):
        for attributes in (0x2B, 0x6B):
            for vx, vy in ((0x0101, 0x0101), (-0x0101, -0x0101)):
                with self.subTest(attributes=attributes, vx=vx, vy=vy):
                    p = arc(128, attributes)
                    p.put(BODY + 5, 2047 if vx > 0 else 2048, 2)
                    p.put(BODY + 8, 1024 if vy > 0 else 1023, 2)
                    p.put(BODY + 26, vx, 2)
                    p.put(BODY + 28, vy, 2)
                    x = (p.word(BODY + 5) << 8) + 231 + vx + int(attributes == 0x6B)
                    y = (p.word(BODY + 8) << 8) + 7 - vy
                    step(p)
                    self.assertEqual((p.word(ARC + 5) << 8) + p.byte(ARC + 4), x)
                    self.assertEqual((p.word(ARC + 8) << 8) + p.byte(ARC + 7), y)
