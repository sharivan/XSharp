"""P04. X3 wall kick requests, preparation and launch on stage 05 terrain."""
import os
import unittest

import annotated_routines as asm
from test_x3_bank01_pickups import foreground
from test_x3_player_actions import D, available, player
from test_x3_vehicle_controls import DASH, JUMP, RIGHT


def slide(image, base):
    """Supply a right wall, contact, a sliding player, fixed camera and mapped controls."""
    p = player(image, 0x0212, x=1625, y=1124, stage=5, base=base)
    p.d = D
    p.put(0x1E5D, 1497, 2)
    p.put(0x1E60, 1024, 2)
    p.put(D + 0x6F, 0)
    p.run(0x04A63C)
    p.a = 0x16
    p.run(0x04B8F4)
    for offset, value in ((4, 17), (7, 33), (0x11, 0x22), (0x2B, 1), (0x2D, 0x3B),
                          (0x4E, 64), (0x5E, 1), (0x69, 0), (0x4F, 0)):
        p.put(D + offset, value)
    p.put(D + 26, 256, 2)
    return p


def step(p, visit, buttons, pressed):
    """Run just the player. The slot outputs and mapped words are external here."""
    available(p)
    p.put(D + 0x36, buttons, 2)
    p.put(D + 0x3A, pressed, 2)
    p.put(0x09CB, visit)
    p.run(0x048000, limit=12000)


def coordinates(p):
    return tuple(p.word(D + i + 1) * 256 + p.byte(D + i) for i in (4, 7))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA image")
class WallRequests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.base = foreground(cls.image, 5, 5)

    def test_request_leads_preparation_and_the_impulse_leads_movement(self):
        for dash, velocity in ((0, -376), (DASH, -885)):
            for released in (False, True):
                with self.subTest(dash=dash, released=released):
                    p = slide(self.image, self.base)
                    x, y = coordinates(p)
                    self.assertEqual((x, y), (416017, 287777))
                    previous = RIGHT
                    for t in range(14):
                        held = RIGHT | dash | (0 if t and released else JUMP)
                        step(p, t, held, held & ~previous)
                        previous = held
                        if t == 0:
                            self.assertIn(0x04A78A, p.trace)
                            self.assertNotIn(0x048837, p.trace)
                            self.assertEqual((p.word(D + 2), p.byte(D + 0x4F)), (0x0010, 64))
                        elif t < 5:
                            self.assertEqual(0x048873 in p.trace, t == 1)
                            self.assertIn(0x04887E, p.trace)
                            self.assertEqual((p.word(D + 2), p.byte(D + 0x4E)), (0x0210, 4 - t))
                        elif t == 5:
                            self.assertIn(0x048898, p.trace)
                            self.assertEqual(0x0488B3 in p.trace, bool(dash))
                            self.assertEqual((p.word(D + 2), p.byte(D + 0x4E)), (0x0410, 8))
                            self.assertEqual((p.word(D + 26), p.word(D + 28)), (velocity & 65535, 1363))
                        elif t < 13:
                            self.assertIn(0x048940, p.trace)
                            self.assertEqual((p.word(D + 2), p.byte(D + 0x4E)), (0x0410, 13 - t))
                            x += velocity
                            y -= 1363 - (t - 5) * 64
                        else:
                            self.assertNotIn(0x048940, p.trace)
                            self.assertIn(0x04893D if released else 0x04892E, p.trace)
                            self.assertEqual(p.word(D + 2), 8 if released else 0x0206)
                        self.assertEqual(coordinates(p), (x, y), t)

    def test_a_second_jump_edge_can_restart_preparation_before_the_next_displacement(self):
        p = slide(self.image, self.base)
        previous = RIGHT
        for t in range(15):
            old = coordinates(p)
            held = RIGHT | (JUMP if t < 4 or t >= 9 else 0)
            step(p, t, held, held & ~previous)
            previous = held
            if t == 9:
                self.assertIn(0x0488F5, p.trace)
                self.assertLess(p.trace.index(0x04890B), p.trace.index(0x04A78A))
                self.assertNotIn(0x048922, p.trace)
                self.assertEqual((p.word(D + 2), p.byte(D + 0x4E)), (0x0010, 5))
            if t >= 9:
                self.assertEqual(coordinates(p), old)
        self.assertEqual((p.word(D + 2), p.byte(D + 0x4E), p.word(D + 28)), (0x0410, 8, 1363))


if __name__ == "__main__":
    unittest.main()
