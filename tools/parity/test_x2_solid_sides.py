"""X2 object blocking directions, the second contact test and the slide request."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class X2SolidSides(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X2")

    def visit(self, x, y, crystal):
        d = 0x10D8 if crystal else 0x1518
        p = Probe(self.image, db=6, d=d)
        for actor, box, left, top in ((d, 0xB69C if crystal else 0xE6BA, 128, 128),
                                      (0x9D8, 0xA153, 128 + x, 128 + y)):
            for offset, value in ((0x20, box), (5, left), (8, top)):
                p.put(actor + offset, value, 2)
        p.put(0x9DC, 192)
        p.put(0x9DF, 64)
        p.put(0x9FF, 16)
        p.put(d + 0x2C, 0x80)
        if crystal:
            p.run(0x018F8E, stop={0x018F96})
        else:
            p.run(0x02DFD1, stop={0x02DFE4})
        self.assertEqual((192, 64), (p.byte(0x9DC), p.byte(0x9DF)))
        return p

    def test_frozen_enemy(self):
        for x, y, new_x, new_y, contact in (
                (-23, 0, -23, 0, 0), (-22, 0, -22, 0, 0x81), (22, 0, 22, 0, 0xC2),
                (23, 0, 23, 0, 0), (-20, -34, -20, -34, 0x84), (20, -33, 20, -34, 0xC4),
                (0, 36, 0, 37, 8), (0, 0, -6, 0, 0x81)):
            with self.subTest(x=x, y=y):
                p = self.visit(x, y, True)
                self.assertEqual((new_x, new_y, contact),
                                 (p.word(0x9DD) - 128, p.word(0x9E0) - 128, p.byte(0xA04)))
                self.assertIn(0x08D651, p.trace)
                p.d = 0x9D8
                p.run(0x0898EE, stop={0x0898FC, 0x08BA47})
                self.assertEqual(bool(contact & 128), 0x0898F9 in p.trace)
                if contact & 128:
                    self.assertEqual(contact & 64, p.y)

    def test_pillar_requires_a_slide_for_the_object_kick(self):
        for x, side in ((-22, 1), (22, 2)):
            p = self.visit(x, 0, False)
            self.assertEqual(side, p.byte(0xA04))
            self.assertNotIn(0x08D651, p.trace)
            p.d = 0x9D8
            p.put(0x9D8 + 0x37, side)
            p.run(0x089436, stop={0x08943C})
            self.assertEqual(side, p.byte(0x9D8 + 0x5E))
            p.run(0x0898EE, stop={0x0898FC, 0x08BA47})
            self.assertNotIn(0x0898F9, p.trace)
            p.run(0x089938, stop={0x08BA57, 0x089949})
            self.assertIn(0x089946, p.trace)
            p.run(0x089C11, stop={0x08BA47})
            self.assertEqual(1, p.byte(0x9D8 + 0x81))
            self.assertIn(0x089C20, p.trace)
