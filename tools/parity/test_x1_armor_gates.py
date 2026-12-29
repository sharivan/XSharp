"""Check when X1 armor actions sample a capture that was already ready at entry."""
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x1_armor_choice import action
from test_x1_armor_motion import B, slot


class ArmorGates(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_both_dash_entries_bypass_capture_on_an_early_punch(self):
        for kind, base, gate in ((0x32, 4, 0x83D755), (0x67, 0, 0x83EEC3)):
            for entry in (base + 8, base + 10):
                for dx in (-32, -31, 31, 32):
                    p = slot(self.image, kind, entry, dx=dx, ready=True)
                    action(p, kind)
                    moving = abs(dx) == 32
                    self.assertEqual(moving, gate in p.trace, (kind, entry, dx))
                    self.assertEqual(base + (22 if moving else 4), p.word(B + 2))
                    self.assertEqual(400 + (4 if dx > 0 else -4) * moving, p.word(B + 5))

    def test_combo_waits_for_the_first_real_movement(self):
        for kind, entry, capture, gate in ((0x32, 38, 26, 0x83D755), (0x67, 24, 22, 0x83EEC3)):
            for sign in (-1, 1):
                p = slot(self.image, kind, entry, dx=sign * 20, ready=True)
                for tick in range(1, 63):
                    action(p, kind)
                    self.assertEqual(tick == 62, gate in p.trace, (kind, sign, tick))
                    self.assertEqual((entry, 2) if tick <= 60 else (entry, 4) if tick == 61 else (capture, 0),
                                     (p.byte(B + 2), p.byte(B + 3)))
                    self.assertEqual(400 if tick <= 61 else 400 + sign * 4, p.word(B + 5))


if __name__ == "__main__":
    unittest.main()
