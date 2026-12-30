"""X3 $37. Resolve the platform contact after the dispatcher saves its previous position."""
import os
import unittest

from native_probe import Probe
from test_x3_task_resume import asm


def contact(image, dx, dy, *, carry=0, flags=0, hp=16, vy=0):
    page = 0x0D18
    p = Probe(image, d=page, db=6)
    for at, value, width in ((0, 1, 1), (5, 1080, 2), (8, 896, 2), (10, 0x37, 1)):
        p.put(page + at, value, width)
    p.run(0x01CBBB, limit=5000)
    p.d = page
    for at, value, width in ((0x09D8, 1, 1), (0x09DD, 1080 + dx, 2), (0x09E0, 896 + dy, 2),
                             (0x09DC, 224, 1), (0x09DF, 64, 1), (0x09E9, 98, 1), (0x09F4, vy & 0xFFFF, 2),
                             (0x09F8, 0xB404, 2), (0x09FF, hp, 1), (0x0A04, flags, 1),
                             (page + 0x22, 1080 - carry, 2), (page + 0x24, 896, 2),
                             (0x1E5D, 960, 2), (0x1E60, 768, 2)):
        p.put(at, value, width)
    p.run(0x01CBA9, limit=5000)
    return (p.word(0x09DD) - 1080 - dx, p.word(0x09E0) - 896 - dy, p.byte(0x0A04),
            p.byte(page + 0x2C), p.byte(0x09DC), p.byte(0x09DF), p.word(0x09F4))


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3GravityPlatformEdges(unittest.TestCase):
    def test_depth_equality_and_opposite_edges(self):
        image = asm.load_game("X3")
        for x, y, dx, dy, flags in (
                (-39, 0, 0, 0, 0), (-38, 0, 0, 0, 1), (-37, 0, -1, 0, 1), (-32, 0, -6, 0, 1),
                (0, -30, 0, 0, 0), (0, -29, 0, 0, 4), (0, -23, 0, -2, 4), (0, -22, -6, 0, 1),
                (0, 0, -6, 0, 1), (0, 24, -6, 0, 1), (0, 25, 0, 3, 8), (0, 29, 0, 3, 8),
                (0, 30, 0, 2, 8), (0, 31, 0, 1, 8), (0, 32, 0, 0, 0), (1, 0, 6, 0, 2),
                (32, 0, 6, 0, 2), (37, 0, 1, 0, 2), (38, 0, 0, 0, 2), (39, 0, 0, 0, 0)):
            for vy in (-320, 0, 192):
                with self.subTest(x=x, y=y, vy=vy):
                    expected = (dx, dy, flags, 0x81 if flags == 4 else 0x80, 224, 64, vy & 0xFFFF)
                    self.assertEqual(expected, contact(image, x, y, vy=vy))

    def test_only_the_rider_moves_with_the_platform(self):
        image = asm.load_game("X3")
        for carry in (-1, 0, 1):
            with self.subTest(carry=carry):
                self.assertEqual((carry, 0, 4, 0x81), contact(image, 0, -29, carry=carry)[:4])
                self.assertEqual((0, 3, 8, 0x80), contact(image, 0, 29, carry=carry)[:4])
                self.assertEqual((6, 0, 6, 0x80), contact(image, 32, 0, carry=carry, flags=4)[:4])
