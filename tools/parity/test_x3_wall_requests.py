"""P04. X3 wall kick requests, preparation and launch on stage 05 and stage 0A terrain."""
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
from test_x3_bank01_pickups import foreground
from test_x3_player_actions import D, available, player
from test_x3_bank03_successors import setup_jobs
from test_x3_vehicle_controls import DASH, JUMP, LEFT, RIGHT, SHOT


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

    def test_outgoing_slide_flips_even_when_it_requests_a_wall_kick(self):
        # Start at $12/00 so that the native animation owns the age.
        # Stage 05 has a right wall and stage 0A a left wall.
        for stage, x, y, left, top, wall, horizontal in (
                (5, 1625, 1124, 1497, 1024, 64, RIGHT),
                (10, 2587, 684, 2560, 512, 0, LEFT)):
            base = self.base if stage == 5 else foreground(self.image, stage, stage)
            for elapsed in (0, 4, 5, 6, 8, 10, 11, 12):
                with self.subTest(stage=stage, elapsed=elapsed):
                    p = player(self.image, 0x0012, x=x, y=y, stage=stage, base=base)
                    setup_jobs(p)
                    p.put(0x4210, 0x82)
                    p.d = D
                    p.put(0x1E5D, left, 2)
                    p.put(0x1E60, top, 2)
                    p.put(D + 0x6F, 0)
                    p.run(0x04A63C)
                    p.a = 0x16
                    p.run(0x04B8F4)
                    for offset, value in ((4, 17), (7, 33), (0x11, wall | 0x22), (0x2B, 1 if wall else 2),
                                          (0x2D, 0x3B), (0x4E, 64), (0x4F, wall), (0x5E, 1), (0x69, wall)):
                        p.put(D + offset, value)
                    p.put(D + 26, 256 if wall else -256, 2)
                    for t in range(elapsed):
                        step(p, t, horizontal, 0)
                    for weapon in (0, 16):
                        with self.subTest(weapon=weapon):
                            self.check_kick_shot(deepcopy(p), elapsed, horizontal, wall, weapon)
                    step(p, elapsed, horizontal | JUMP, JUMP)
                    self.assertIn(0x0489B2, p.trace)
                    self.assertIn(0x04A786, p.trace)
                    facing = wall if elapsed < 5 else wall ^ 64
                    self.assertEqual((p.word(D + 2), p.byte(D + 0x69), p.byte(D + 17) & 64,
                                      p.byte(D + 0x4F)), (0x10, facing, facing, wall))
                    step(p, elapsed + 1, horizontal | JUMP, 0)
                    self.assertIn(0x048858, p.trace)
                    self.assertEqual((p.word(D + 2), p.byte(D + 0x69), p.byte(D + 17) & 64),
                                     (0x0210, wall, wall))

    def check_kick_shot(self, p, elapsed, horizontal, wall, weapon):
        # $04:89B2 applies the cell flip before the kick takes over. The
        # weapon uses the launch position before the later player correction.
        p.put(D + 0x33, weapon)
        p.put(D + 0x67, 3)
        if weapon:
            p.put(0x1FC9, 0x5C00, 2)
        available(p)
        p.put(D + 0x36, horizontal | JUMP | SHOT, 2)
        p.put(D + 0x3A, JUMP | SHOT, 2)
        p.put(0x09CB, elapsed)
        x, y = p.word(D + 5), p.word(D + 8)
        p.run(0x00D957, limit=26000)
        self.assertLess(p.trace.index(0x0489B2), p.trace.index(0x04A786))
        self.assertLess(p.trace.index(0x04A786), p.trace.index(0x018BA0))
        facing = wall if elapsed < 5 else wall ^ 64
        image, dx, dy = (44, 23, -7) if elapsed < 5 else (45, 20, -4) if elapsed < 11 else (46, 18, -2)
        sign = 1 if facing else -1
        self.assertEqual((p.word(D + 2), p.byte(D + 0x4F), p.byte(D + 0x69), p.byte(D + 23)),
                         (0x10, wall, facing, image))
        w = 0x10D8
        self.assertEqual((p.word(w), p.byte(w + 10), p.byte(w + 17) & 64,
                          p.word(w + 5), p.word(w + 8), p.word(w + 26)),
                         (0x0241 if weapon else 0x0201, 14 if weapon else 0, facing,
                          x + sign * dx, y + dy, sign * (512 if weapon else 1024) & 0xFFFF))

    def test_falling_shot_uses_the_previous_facing_until_wall_preparation(self):
        # $04:8523 accepts Jump before horizontal steering. $04:A786
        # records the wall separately. The next $04:8858 restores it.
        for stage, x, y, left, top, wall in ((10, 2587, 684, 2560, 512, 0),
                                             (5, 1625, 1124, 1497, 1024, 64)):
            base = self.base if stage == 5 else foreground(self.image, stage, stage)
            for facing in (0, 64):
                for horizontal in (0, LEFT, RIGHT):
                    with self.subTest(stage=stage, facing=facing, horizontal=horizontal):
                        p = player(self.image, 0x0208, x=x, y=y, stage=stage, base=base)
                        setup_jobs(p)
                        p.put(0x4210, 0x82)
                        p.put(0x1E5D, left, 2)
                        p.put(0x1E60, top, 2)
                        p.d = D
                        p.put(D + 0x6F, 0)
                        p.put(D + 0x67, 3)
                        p.run(0x04A63C)
                        p.a = 0x0E
                        p.run(0x04B8F4)
                        for offset, value in ((4, 24), (7, 173), (15, 1), (17, 0x22 | facing),
                                              (19, 4), (20, 0x27), (23, 26), (0x69, facing)):
                            p.put(D + offset, value)
                        keys = JUMP | SHOT | horizontal
                        sign = 1 if facing else -1
                        for t in range(2):
                            available(p)
                            p.put(D + 0x36, keys, 2)
                            p.put(D + 0x3A, keys if not t else 0, 2)
                            p.put(0x09CB, 50 + t)
                            p.run(0x00D957, limit=24000)
                            if not t:
                                self.assertLess(p.trace.index(0x048523), p.trace.index(0x04A786))
                                self.assertLess(p.trace.index(0x04A786), p.trace.index(0x018BA0))
                            else:
                                self.assertIn(0x048858, p.trace)
                            self.assertEqual((p.word(D + 2), p.byte(D + 0x4F), p.byte(D + 0x69),
                                              p.byte(D + 0x17)),
                                             (0x0210 if t else 0x10, wall, wall if t else facing,
                                              47 if t else 35))
                            dx = (27 if facing else -28) if t else 23 * sign
                            self.assertEqual((p.word(0x10D8), p.word(0x10DD), p.word(0x10E0), p.word(0x10F2)),
                                             (0x0201, x + dx, y - 8, sign * (1024 + 64*t) & 0xFFFF))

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
