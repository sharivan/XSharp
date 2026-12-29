"""X1 USA. Probe the ordinary split and the charged contact latch."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x1_bank83_weapons import M, X, WEAPON, visit, weapon


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class SparkInhibit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X1")

    def opened(self, selector):
        p = weapon(self.image, selector, True)
        for _ in range(2):
            visit(p, sweep=True)
        return p

    def contact(self, p, shot, row, hp):
        actor = 0x0E68
        p.d = actor
        p.p |= M | X
        p.x &= 255
        p.y &= 255
        for offset, value in ((0, 1), (14, 0x81), (39, hp), (40, row)):
            p.put(actor + offset, value)
        p.put(actor + 5, p.word(shot + 5) + (0 if row else 44), 2)
        p.put(actor + 8, p.word(shot + 8) - (0 if row else 12), 2)
        p.put(actor + 32, 0xCE79 if row else 0xCE83, 2)
        p.run(0x849B43, limit=6000)
        self.assertEqual(shot, p.word(0x1F1E))
        return p.byte(actor + 39) & 127

    def test_reflected_primary_and_fragment_retain_the_inhibit(self):
        p = self.opened(12)
        self.assertEqual(60, self.contact(p, WEAPON, 0, 60))
        self.assertEqual(4, p.byte(WEAPON + 1))
        child = WEAPON + 64
        for age in range(2, 9):
            visit(p, sweep=True)
            self.assertEqual(10 if age == 8 else 2, p.byte(WEAPON + 1))
            self.assertEqual(1, p.byte(WEAPON + 48))
            self.assertEqual(int(age == 8), p.byte(child))
        self.assertEqual(2, p.byte(child + 48))
        visit(p, sweep=True)
        self.assertEqual(0, p.byte(child + 48))
        self.assertEqual(60, self.contact(p, child, 0, 60))
        for _ in range(2):
            visit(p, sweep=True)
            self.assertEqual((2, 4, 1), tuple(p.byte(child + i) for i in (1, 2, 48)))

    def test_lethal_response_is_open_only_until_the_following_visit_for_ordinary_shots(self):
        for selector, damage in ((12, 1), (21, 2)):
            for hp in (damage, damage + 1):
                with self.subTest(selector=selector, hp=hp):
                    p = self.opened(selector)
                    self.assertEqual(hp - damage, self.contact(p, WEAPON, 9, hp))
                    response = 6 if hp == damage else 8
                    self.assertEqual((response, int(hp > damage)),
                                     (p.byte(WEAPON + 1), p.byte(WEAPON + 48)))
                    visit(p, sweep=True)
                    expected = (response, 1) if selector == 12 else (2, 0)
                    self.assertEqual(expected, (p.byte(WEAPON + 1), p.byte(WEAPON + 48)))


if __name__ == "__main__":
    unittest.main()
