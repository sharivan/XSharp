"""X2 USA Wheel Gator projectile contact and reuse. No graphics or sound output."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x2_gator_wave import BODY


SHOT = 0x1318


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class GatorProjectileContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def emit(self, p, subtype, x, y):
        p.d = BODY
        p.put(BODY + 5, 1024 + x, 2)
        p.put(BODY + 8, 512 + y, 2)
        p.put(0, subtype)
        p.put(2, 0, 2)
        p.put(4, 0, 2)
        p.put(6, 0x29)
        p.run(0x03C008)
        self.assertEqual((p.byte(SHOT), p.byte(SHOT + 11)), (1, subtype))
        p.d = SHOT

    @staticmethod
    def dispatch(p, impact):
        # The terrain bit isolates a wall collision at a chosen display
        # edge. Run the real contact gate and stop at the player box test.
        p.run(0x80D1B4, stop={0x08D865}, limit=6000, hooks={
            0x08CD5E: lambda c: c.put(SHOT + 0x2B, int(impact)),
            0x00851E: lambda c: None,
            0x008549: lambda c: None,
        })

    def shot(self, subtype, x, y):
        p = Probe(self.image, db=6, d=BODY)
        p.put(0x7F8362, 0x29)
        p.put(0x09FF, 16)
        p.put(0x1E5D, 1024, 2)
        p.put(0x1E60, 512, 2)
        self.emit(p, subtype, x + 4, y + (3 if subtype == 10 else 0))
        self.assertEqual(p.byte(SHOT + 0x0E), 0)
        return p

    def test_fresh_slot_precedes_first_display(self):
        for subtype in (8, 10):
            p = self.shot(subtype, 124, 120)
            self.dispatch(p, False)
            self.assertNotIn(0x08D76E, p.trace)
            self.assertLess(p.trace.index(0x08D752), p.trace.index(0x00D859))
            self.assertEqual(p.byte(SHOT + 0x0E), 0x81)
            self.dispatch(p, False)
            self.assertIn(0x08D76E, p.trace)
            self.assertEqual(p.byte(SHOT + 0x0E), 1)

    def test_spit_impact_writes_a_display_flag_after_freeing_the_slot(self):
        for subtype in (8, 10):
            for x, y, inside in (
                    (-33, 80, False), (-32, 80, True), (287, 80, True), (288, 80, False),
                    (80, -17, False), (80, -16, True), (80, 239, True), (80, 240, False)):
                with self.subTest(subtype=subtype, x=x, y=y):
                    p = self.shot(subtype, x, y)
                    self.dispatch(p, True)
                    self.assertLess(p.trace.index(0x00DB67), p.trace.index(0x00D859))
                    self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8)), (1024 + x, 512 + y))
                    self.assertEqual(p.word(SHOT), 0)
                    self.assertEqual(p.byte(SHOT + 0x0E), 0x81 if inside else 0)
                    self.emit(p, subtype, 128, 120)
                    self.assertEqual(p.byte(SHOT + 0x0E), 0x81 if inside else 0)
                    self.dispatch(p, False)
                    self.assertEqual(0x08D76E in p.trace, inside)


if __name__ == "__main__":
    unittest.main()
