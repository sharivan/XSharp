"""Controlled X2 Rabbit fist receiver ordering and one-visit inhibition."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X, Probe


ARMOR, FIRST, SECOND, FIST = 0xCC8, 0xD18, 0xD58, 0x10D8


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class RabbitPunchImpactTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def arrange(self, row, hp, promoted=False):
        p = Probe(self.image, d=FIST, db=6)
        p.put(ARMOR + 5, 100, 2)
        p.put(ARMOR + 8, 100, 2)
        p.put(ARMOR + 17, 64)
        p.put(FIST, 1)
        p.put(FIST + 10, 0x19)
        p.put(FIST + 48, 0x7F)
        self.weapon(p, 0x48 if promoted else 0x40)
        self.assertEqual((p.byte(FIST + 1), p.byte(FIST + 10), p.byte(FIST + 48)),
                         (2, 0x1A if promoted else 0x19, 0))
        for actor, selector, health in ((FIRST, row, hp), (SECOND, 3, 64)):
            p.put(actor, 0x0201, 2)
            p.put(actor + 5, 125, 2)
            p.put(actor + 8, 104, 2)
            p.put(actor + 14, 0x81)
            p.put(actor + 32, 0xCD9E, 2)
            p.put(actor + 39, health)
            p.put(actor + 40, selector)
        return p

    @staticmethod
    def weapon(p, flags):
        p.put(ARMOR + 15, flags)
        p.d = FIST
        p.p |= M | X
        p.run(0x01A8DE)

    @staticmethod
    def receive(p, actor):
        p.d = actor
        p.p |= M | X
        p.run(0x08D79A, limit=4000)
        return p.byte(actor + 39) & 0x7F

    def test_surviving_numeric_response_inhibits_the_next_record_even_at_zero_damage(self):
        for promoted, power in ((False, 16), (True, 32)):
            for row in (3, 5):
                p = self.arrange(row, 48, promoted)
                self.assertEqual(self.receive(p, FIRST), 48 if row == 5 else 48 - power)
                self.assertEqual(0x08DAE9 in p.trace, row == 5)
                self.assertIn(0x08DB23, p.trace)
                self.assertEqual((p.byte(FIST + 1), p.byte(FIST + 48)), (8, 1))
                self.assertEqual(self.receive(p, SECOND), 64)
                self.assertNotIn(0x08D865, p.trace)
                self.weapon(p, 0x40)
                self.assertEqual(p.byte(FIST + 48), 0)
                self.assertEqual(self.receive(p, SECOND), 64 - power)
                self.weapon(p, 0)
                self.assertEqual((p.word(FIST), p.byte(FIST + 48)), (0, 8))

    def test_depletion_allows_a_second_receiver_and_release_keeps_the_last_phase(self):
        for promoted, power in ((False, 16), (True, 32)):
            for health in (power - 1, power):
                for also_hit_second in (False, True):
                    p = self.arrange(3, health, promoted)
                    self.assertEqual(self.receive(p, FIRST), 0)
                    self.assertNotIn(0x08DB23, p.trace)
                    self.assertEqual((p.byte(FIST + 1), p.byte(FIST + 48)), (6, 0))
                    if also_hit_second:
                        self.assertEqual(self.receive(p, SECOND), 64 - power)
                        self.assertIn(0x08D865, p.trace)
                    self.weapon(p, 0)
                    self.assertEqual((p.word(FIST), p.byte(FIST + 48)), (0, 8 if also_hit_second else 6))

    def test_untouched_fist_retains_phase_two_on_release(self):
        p = self.arrange(3, 48)
        p.put(FIRST + 14, 0)
        self.assertEqual(self.receive(p, FIRST), 48)
        self.assertNotIn(0x08D865, p.trace)
        self.weapon(p, 0)
        self.assertEqual((p.word(FIST), p.byte(FIST + 48)), (0, 2))


if __name__ == "__main__":
    unittest.main()
