"""X2 USA $08:D79A. Two overlapping receivers, one buster and an optional later fist."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X, Probe
from test_x2_bank01_buster import SHOT, buster, visit


ARMOR, FIRST, SECOND, FIST = 0xCC8, 0xD18, 0xD58, SHOT + 64


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2BusterHandoffTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def arrange(self, source, row, hp, fist):
        # Keep the live descriptor, flags and velocity published by the
        # ordinary bank-01 update. Both actors overlap the same shot.
        p = Probe(self.image, db=6)
        for offset in range(64):
            p.put(SHOT + offset, source.byte(SHOT + offset))
        x, y = p.word(SHOT + 5), p.word(SHOT + 8)
        if fist:
            p.put(ARMOR + 5, x, 2)
            p.put(ARMOR + 8, y, 2)
            p.put(ARMOR + 15, 0x40)
            p.put(ARMOR + 17, 0x40)
            p.put(FIST, 1)
            p.put(FIST + 10, 0x19)
            p.d = FIST
            p.run(0x01A8DE)
            self.assertEqual((p.word(FIST), p.byte(FIST + 0x30)), (0x0201, 0))
        for actor, selector, health in ((FIRST, row, hp), (SECOND, 3, 48)):
            p.put(actor, 0x0201, 2)
            p.put(actor + 5, x, 2)
            p.put(actor + 8, y, 2)
            p.put(actor + 14, 0x81)
            p.put(actor + 32, 0xCD9E, 2)
            p.put(actor + 39, health)
            p.put(actor + 40, selector)
        return p

    @staticmethod
    def receive(p, actor):
        p.d = actor
        p.p |= M | X
        p.run(0x08D79A, limit=4000)
        return p.byte(actor + 39) & 0x7F

    def test_only_depletion_keeps_the_buster_eligible_for_the_next_receiver(self):
        # Row 3, $06:F4C8. Sample semi/full while still preparing.
        for weapon, power, visits in ((0, 3, 1), (1, 5, 9), (3, 8, 6), (6, 5, 1)):
            source = buster(self.image, weapon)
            for _ in range(visits):
                visit(source)
            self.assertEqual((source.byte(SHOT + 1), source.byte(SHOT + 10), source.byte(SHOT + 0x30)),
                             (2, weapon, 0))
            for row, health in ((3, power - 1), (3, power), (3, power + 1), (5, 48)):
                for fist in (False, True):
                    with self.subTest(weapon=weapon, row=row, health=health, fist=fist):
                        p = self.arrange(source, row, health, fist)
                        lethal = row == 3 and health <= power
                        self.assertEqual(self.receive(p, FIRST), health if row == 5 else max(0, health - power))
                        self.assertEqual((p.word(0x1F30), p.byte(0x1F2F)), (SHOT, weapon))
                        self.assertEqual((p.byte(SHOT + 1), p.byte(SHOT + 0x30)), (6, 0) if lethal else (8, 1))
                        self.assertEqual(0x08DB23 in p.trace, not lethal)
                        self.assertEqual(p.word(SHOT + 0x20), source.word(SHOT + 0x20))
                        # No weapon update between the two receiver visits.
                        self.assertEqual(self.receive(p, SECOND), 48 - (power if lethal else 16 if fist else 0))
                        if lethal or fist:
                            self.assertEqual(p.word(0x1F30), SHOT if lethal else FIST)
                        else:
                            self.assertNotIn(0x08D865, p.trace)
                        self.assertEqual((p.byte(SHOT + 1), p.byte(SHOT + 0x30)), (8, 1))
                        if fist:
                            self.assertEqual((p.byte(FIST + 1), p.byte(FIST + 0x30)), (2, 0) if lethal else (8, 1))


if __name__ == "__main__":
    unittest.main()
