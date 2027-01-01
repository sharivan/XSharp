"""B235/B236. X2 USA Raider Killer response, starting at the post-movement scan."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x23_buster_contact import boss2, D, W


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class RaiderContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        # Reuse the initialized pellet, replacing its target before contact.
        cls.base = boss2(load_game("X2"), 1)

    def visit(self, descriptor, dx, dy, right=False, timer=0, column=0):
        p = deepcopy(self.base)
        for off, value in ((10, 0x33), (17, 64 if right else 0), (39, 32),
                           (40, 5 if timer else 22), (55, timer)):
            p.put(D + off, value)
        p.put(D + 32, descriptor, 2)
        p.put(W + 5, p.word(D + 5) + dx, 2)
        p.put(W + 8, p.word(D + 8) + dy, 2)
        # Change only the damage selector for the resistance trials.
        p.put(W + 10, column)
        p.run(0x03A0FF, limit=3000)
        self.assertIn(0x08D79A, p.trace)
        return (p.byte(D + 39) & 127, p.byte(D + 40), p.byte(D + 55), p.byte(W + 48))

    def test_window_opens_and_fades_on_odd_ticks_only(self):
        from native_probe import Probe
        p = Probe(load_game("X2"), d=D, db=6)
        ports = {}
        colors = ((0, 1, 1), (0, 1, 0), (1, 0, 1), (1, 1, 1), (1, 1, 0), (0, 0, 1), (1, 0, 0))
        for t in range(144):
            p.put(0x09CC, t)
            p.run(0x039F2E if not t else 0x039F7C if t <= 80 else 0x039FAB)
            ports.update((a & 0xFFFF, v) for a, v in p.writes)
            step = (t + 1) // 2
            radius = min(step, 40)
            level = min(31, 72 - step)
            self.assertEqual((184 - radius, 184 + radius, 0, 136, 1, 16),
                             tuple(ports[a] for a in (0x2126, 0x2127, 0x2128, 0x2129, 0x212B, 0x212E)))
            self.assertEqual((15, 0, 16, *(level*c for c in colors[step % 7])),
                             tuple(p.byte(a) for a in range(0xC8, 0xCE)))
        p.run(0x03A0AF)
        ports.update((a & 0xFFFF, v) for a, v in p.writes)
        self.assertEqual((0, 0, 0, 0), (ports[0x212B], ports[0x212E], p.byte(0xC8), p.byte(0xCA)))

    def test_both_edges_and_corners_use_the_first_record(self):
        for shape, left, right, top, bottom in (
                (0xCE26, -38, 28, -37, 31), (0xCE30, -29, 19, -35, 45),
                (0xCE3A, -37, 33, -29, 23), (0xCE44, -30, 28, -27, 25)):
            for sign in (1, -1):
                for x in (left, right):
                    for y in (top, bottom):
                        with self.subTest(shape=hex(shape), sign=sign, x=x, y=y):
                            self.assertEqual((31, 5, 29, 1), self.visit(shape, sign*x, y, sign < 0))
                            for dx, dy in ((x + (1 if x > 0 else -1), y), (x, y + (1 if y > 0 else -1))):
                                self.assertEqual((32, 22, 0, 0), self.visit(shape, sign*dx, dy, sign < 0))

    def test_hit_gate_is_set_even_at_zero_damage(self):
        for timer in range(1, 30):
            self.assertEqual((32, 22 if timer == 1 else 5, timer - 1, 1),
                             self.visit(0xCE26, 0, 0, timer=timer))
        for column, hp in ((4, 24), (29, 31)):
            self.assertEqual((hp, 5, 29, 1), self.visit(0xCE26, 0, 0, timer=1, column=column))


if __name__ == "__main__":
    unittest.main()
