"""B99. A low-health standing script can survive recovery and the HUD's dirty-bit writeback."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_health_stance import PLAYER, RIGHT, actor, fields, pose, supported, visit


def update_hud(p):
    """Call the active health meter with the same widths as $00:D25F."""
    before = p.p
    p._status((before | M) & ~X)
    p.run(0x00D4A7, limit=3000)
    p._status(before)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
class TiredStance(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.small = supported(cls.image, 1)
        cls.large = supported(cls.image, 0)

    def test_marked_award_hud_writeback_and_next_player_read(self):
        for hp, size, edge in ((2, 2, None), (3, 2, 9), (4, 2, 5), (4, 8, 5), (5, 2, None)):
            with self.subTest(hp=hp, amount=size):
                p = actor(self.large if size == 8 else self.small, 126, hp=hp)
                p.put(0x1F22, 2)
                last = 4*size
                tired = hp <= 4
                for t in range(last+3):
                    visit(p, 0)
                    marked = 0 < t <= last and t % 4 == 0
                    current = hp+t//4
                    self.assertEqual(p.byte(PLAYER+0x27), current | (128 if marked else 0))
                    self.assertEqual(0x08BFCB in p.trace, t == edge)
                    self.assertEqual(0x08BFCD in p.trace, t == edge)
                    self.assertEqual(p.byte(PLAYER+0x73), 30 if tired and (edge is None or t < edge) else 0)
                    self.assertEqual(p.byte(PLAYER+0xA6), 2)
                    if t == 0:
                        self.assertIn(0x0896CE, p.trace)
                        initial = pose(p)
                        self.assertEqual(fields(p, 0x17, 0x13), (30, 1) if tired else (0x80, 80))
                    elif t <= last+1:
                        self.assertIn(0x08A734, p.trace)
                        self.assertEqual(pose(p), initial)
                        self.assertEqual(fields(p, 2, 3), (0x18, 0))
                    else:
                        self.assertIn(0x08962B, p.trace)
                        self.assertNotIn(0x0896CE, p.trace)
                        self.assertEqual(fields(p, 2, 3), (0, 2))
                        self.assertEqual(fields(p, 0x17, 0x13), (0x9E, 9) if tired else (0x80, 79))
                        if tired:
                            self.assertEqual(p.word(PLAYER+0x14), 0xA54B)
                    update_hud(p)
                    self.assertEqual(0x00D518 in p.trace, marked)
                    self.assertEqual(0x00D566 in p.trace, marked)
                    self.assertEqual(p.byte(PLAYER+0x27), current)

    def test_next_low_health_cell_returns_after_the_marker_clears(self):
        p = actor(self.small, 126, hp=4)
        p.put(0x1F22, 2)
        expected = {10: (0x9E, 9), 20: (0, 9), 30: (31, 9), 40: (0, 9),
                    49: (30, 1), 50: (0x9E, 9)}
        for t in range(51):
            visit(p, 0)
            if t in expected:
                self.assertEqual(fields(p, 0x17, 0x13), expected[t])
            if t >= 10:
                self.assertEqual(fields(p, 2, 3, 0x27, 0x73), (0, 2, 6, 0))
                self.assertNotIn(0x0896CE, p.trace)
            update_hud(p)

    def test_motion_breaks_the_saved_idle_cycle_after_a_quarter_health_pickup(self):
        p = actor(self.small, 126, hp=4)
        p.put(0x1F22, 2)
        for _ in range(11):
            visit(p, 0)
            update_hud(p)
        self.assertEqual(fields(p, 0x17, 0x13, 0x27, 0x73), (0x9E, 9, 6, 0))
        for pad in (RIGHT, RIGHT, 0, 0):
            visit(p, pad)
            update_hud(p)
        self.assertEqual(fields(p, 2, 3, 0x17, 0x13), (0, 2, 0, 79))

    def test_standing_initializer_uses_inclusive_integer_quarter(self):
        for capacity in (16, 18, 20, 28, 32):
            for step in (-1, 0, 1):
                hp = capacity//4 + step
                with self.subTest(capacity=capacity, hp=hp):
                    p = actor(self.small, 64, hp=hp)
                    p.put(0x1FD1, capacity)
                    visit(p, 0)
                    self.assertIn(0x0896CE, p.trace)
                    self.assertEqual(fields(p, 0x73, 0x17, 0x13), (30, 30, 1) if step <= 0 else (0, 0x80, 80))


if __name__ == "__main__":
    unittest.main()
