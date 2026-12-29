"""X1 USA. A second body sees the weapon result even when HP is restored."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x1_bank83_weapons import M, X, PLAYER, WEAPON, visit, weapon


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class StormRecovery(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X1")

    def attack(self, selector):
        p = weapon(self.image, selector, True)
        for _ in range(3):
            visit(p)
        p.put(PLAYER + 5, 512, 2)  # move X outside the body before its contact pass
        p.put(WEAPON + 64, 0)  # isolate the primary weapon
        return p

    def receiver(self, p, slot, hp, recovery, distance=0):
        p.d = slot
        p.p |= M | X
        p.x &= 255
        p.y &= 255
        for offset, value in ((0, 1), (14, 0x81), (39, hp), (44, recovery)):
            p.put(slot + offset, value)
        p.put(slot + 5, p.word(WEAPON + 5) + distance, 2)
        p.put(slot + 8, p.word(WEAPON + 8), 2)
        p.put(slot + 32, 0xCE79, 2)
        p.run(0x83BF4F, stop={0x83BF83}, limit=6000)
        self.assertEqual(0x83BF83, p.pc)
        return p.byte(slot + 39) & 127

    def test_tentative_lethal_hit_remains_available_on_recovery(self):
        # Ordinary and charged columns for Storm Tornado, Fire Wave and Homing Torpedo.
        for selector, damage in ((11, 1), (20, 2), (10, 3), (19, 4), (7, 1), (16, 2)):
            for hp in (1, 2, 3, 4, 5, 60):
                for recovery in (0, 1, 5):
                    with self.subTest(selector=selector, hp=hp, recovery=recovery):
                        p = self.attack(selector)
                        first = self.receiver(p, 0x0E68, hp, recovery)
                        self.assertEqual(hp if recovery else max(0, hp - damage), first)
                        self.assertEqual(recovery - 1 if recovery else 5, p.byte(0x0E68 + 44))
                        self.assertEqual((6, 0) if hp <= damage else (8, 1),
                                         (p.byte(WEAPON + 1), p.byte(WEAPON + 48)))
                        second = self.receiver(p, 0x0EA8, 60, 0)
                        self.assertEqual(60 - damage if hp <= damage else 60, second)

    def test_upper_storm_includes_the_last_body_pixel(self):
        for side in (-1, 1):
            for distance in (66, 67, 68):
                with self.subTest(side=side, distance=distance):
                    p = self.attack(20)
                    self.assertEqual(58 if distance <= 67 else 60,
                                     self.receiver(p, 0x0E68, 60, 0, side * distance))


if __name__ == "__main__":
    unittest.main()
