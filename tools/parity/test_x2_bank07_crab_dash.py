"""X2 USA Bubble Crab decision, Spin Wheel recovery and dash boundaries."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, M, X, Probe
from test_x2_bank01_pickups import foreground
from test_x2_boss_victory import BODY, SHOT, body_visit, clear_queues, stage_fixture


def crab(base, *, x=128, player=256, hp=16, action=22, attack=4, right=True, flight=0):
    """Seed one active receiver on the actual stage 3 or rematch foreground."""
    p = deepcopy(base)
    cx, cy = (3840, 512) if p.byte(0x1FAD) == 3 else (256, 1024)
    p.d = BODY
    p.put(BODY, 1)
    p.put(BODY + 10, 0x1E)
    p.run(0xDA22)
    for offset, value in (
        (1, 2), (2, action), (3, attack), (4, 128), (7, 32), (14, 1),
        (17, 6 | (64 if right else 0)), (18, 4), (39, 32), (40, 8), (43, 4), (47, flight), (55, 96),
    ):
        p.put(BODY + offset, value)
    for offset, value in ((5, cx + x), (8, cy + 175), (32, 0xC644), (53, cx + 16)):
        p.put(BODY + offset, value, 2)
    for address, value in (
        (0x9DD, cx + player), (0x9E0, cy + 95), (0x1E5D, cx),
        (0x1E60, cy), (0x1F40, cy + 175), (0x9D6, 0x0D37),
    ):
        p.put(address, value, 2)
    for address, value in (
        (0x9FF, hp), (0x1FD1, 16), (0xA03, 4), (0x1F22, 2), (0x1E58, 1),
        (0x1F44, 2), (0x9D9, 2), (0x7FCD92, 2),
    ):
        p.put(address, value)
    p.a = 0
    p.run(0x08C690)
    return p


def phase(p):
    return tuple(p.byte(BODY + i) for i in (2, 3, 0x3B))


def wheel(p, direction, weapon):
    """Place the regular or charged weapon on an expiring dash, then run weapon before boss."""
    p.put(0x09E0, p.word(BODY + 8), 2)
    p.put(0x09E9, 64 if direction < 0 else 0)
    p.put(0x0A0D, 1)
    p.put(0x0A0F, 64)
    p.put(SHOT, 1)
    p.put(SHOT + 10, weapon)
    p.put(SHOT + 0x3C, 2)
    p.put(BODY + 0x3B, 2)
    p.put(BODY + 0x34, 1)
    p.d = 0
    p.p |= M | X
    p.run(0xCEAB, stop={0xCEBD}, limit=9000)
    if p.byte(SHOT + 0x30) != 1:
        raise ValueError("Expected the first visit to inhibit collision")
    for t in range(21):
        p.d = 0
        p.p |= M | X
        clear_queues(p)
        p.put(0x09CC, t)
        p.put(0x1F38, 0)
        p.run(0xCEAB, stop={0xCEF1}, limit=9000)
        yield t


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank07CrabDash(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.stage = stage_fixture(cls.image, 3)[1]
        cls.rematch = foreground(cls.image, 12)

    def test_c38d_carry_crosses_the_two_rng_windows(self):
        choices = (2, 2, 2, 8, 8, 8, 4, 4) + (22,) * 8 + (6, 6, 4, 4, 14, 14, 12, 12, 10) + (22,) * 7
        self.assertEqual(tuple(read(self.image, 0x06C658, 32)), choices)
        visited = set()
        for dx, base, carry in ((-1, 0, 1), (0, 0, 0), (31, 0, 0), (32, 16, 0),
                                (191, 16, 0), (192, 0, 1), (193, 0, 1)):
            for nibble in range(16):
                with self.subTest(offset=dx, nibble=nibble):
                    p = Probe(self.image, d=BODY, db=6, p=C if not carry else 0)
                    # 3*seed stays below 256, hence the returned low byte is the seed.
                    p.put(0x9D6, nibble, 2)
                    p.put(0x01, 0xA5)
                    p.put(BODY + 3, 0xFE)
                    p.put(BODY + 5, 3856 + dx, 2)
                    p.put(BODY + 0x35, 3856, 2)
                    p.run(0x07C38D)
                    index = base + nibble + carry
                    self.assertEqual((p.byte(0), p.byte(1), p.x, p.word(BODY + 2)), (base, 0xA5, index, choices[index]))
                    self.assertEqual((p.m, p.ix, p.trace.count(0x08CB42)), (8, 8, 1))
                    visited.add(index)
        self.assertEqual(visited, set(range(32)))

    def test_choice_then_barrier_then_dash_never_in_one_body_visit(self):
        for roll, attack in ((3, 4), (8, 6)):
            for barrier in (0, 2):
                p = crab(self.stage, action=0, attack=0)
                p.put(0x09D6, 15, 2)
                p.put(0x7FCD92, barrier)
                body_visit(p, 0)
                self.assertEqual(phase(p), (22, 0, 0))
                self.assertIn(0x07C38D, p.trace)
                self.assertNotIn(0x07C779, p.trace)
                p.put(0x09D6, roll, 2)
                body_visit(p, 1)
                self.assertEqual(phase(p), (22, attack, 0) if barrier else (24, 0, 0))
                self.assertEqual(p.trace.count(0x08CB42), 1)
                self.assertNotIn(0x07C846, p.trace)
                if barrier:
                    body_visit(p, 2)
                    self.assertIn(0x07C846, p.trace)
                    self.assertNotIn(0x08CB42, p.trace)
                    self.assertEqual(phase(p), (22, attack, 2))
                    self.assertEqual(p.byte(BODY + 52), 31 if attack == 4 else 20)

    def test_c6ea_wheel_column_survives_recoil_and_controls_dash(self):
        for terrain in (self.stage, self.rematch):
            for weapon, damage in ((10, 3), (19, 4)):
                for sign, flight, landing, finish, fraction in ((-1, 0, 9, 18, 215), (1, 1, 11, 15, 117)):
                    with self.subTest(room=terrain.byte(0x1FAD), weapon=weapon, side=sign):
                        p = crab(terrain, player=128 + sign * 46, right=sign < 0, flight=flight)
                        p.put(0x7FCD92, 0)
                        for t in wheel(p, sign, weapon):
                            self.assertEqual(p.word(0x09D6), 0x0D37)
                            self.assertNotIn(0x08CB42, p.trace)
                            self.assertEqual((p.byte(BODY + 39) & 127, p.byte(BODY + 62), p.byte(BODY + 57)),
                                             (32 - damage, weapon, 59 - t))
                            if t == 0:
                                self.assertLess(p.trace.index(0x07C892), p.trace.index(0x07C310))
                                self.assertEqual(phase(p), (20, 0, 2))
                                self.assertEqual(p.byte(BODY + 17) & 64, 64 if sign > 0 else 0)
                            elif t == 1:
                                self.assertEqual(phase(p), (20, 2, 2))
                                self.assertEqual((p.word(BODY + 26), p.word(BODY + 28), p.byte(BODY + 23)),
                                                 ((-sign * 256) & 65535, 0x1C1, 189 if flight else 153))
                                self.assertLess(p.trace.index(0x07C6F5), p.trace.index(0x07C720))
                            elif t < landing:
                                self.assertEqual(phase(p), (20, 2, 2))
                            elif t < finish:
                                self.assertEqual(phase(p), (20, 4, 2))
                                self.assertEqual((p.word(BODY + 5) - p.word(0x1E5D), p.byte(BODY + 7),
                                                  p.word(BODY + 8) - p.word(0x1E60), p.word(BODY + 28)),
                                                 (128 - sign * landing, fraction, 175, 0))
                                self.assertEqual(0x07C732 in p.trace, t == landing)
                                self.assertEqual(bool(p.byte(BODY + 15) & 128), t == finish - 1)
                            elif t == finish:
                                self.assertEqual(phase(p), (22, 4, 0) if weapon == 10 else (0, 0, 2))
                                self.assertEqual(0x07C75D in p.trace, weapon == 10)
                                self.assertNotIn(0x07C846, p.trace)
                            else:
                                self.assertEqual(weapon, 10)
                                self.assertEqual(phase(p), (22, 4, 2))
                                self.assertEqual(p.byte(BODY + 52), 31)
                                self.assertEqual(p.word(BODY + 5) - p.word(0x1E5D), 128 + sign * (3 - landing))
                            if t == finish + (weapon == 10):
                                break
                        self.assertEqual(t, finish + (weapon == 10))

    def test_c720_floor_contact_has_priority_over_wall(self):
        for x, right, last, contacts, motion in ((33, True, 3, 2, (0, 161)), (222, False, 3, 1, (0, 161)),
                                                 (217, False, 8, 5, (256, 0))):
            p = crab(self.stage, action=20, attack=0, x=x, right=right)
            for t in range(last + 1):
                body_visit(p, t)
                self.assertEqual(p.byte(BODY + 43), contacts if t == last else 0)
            self.assertEqual((p.word(BODY + 26), p.word(BODY + 28)), motion)
            self.assertEqual(0x07C742 in p.trace, not (contacts & 4))
            self.assertEqual(phase(p), (20, 4 if contacts & 4 else 2, 0))

    def test_c846_countdown_and_normal_exit_in_both_rooms(self):
        for terrain in (self.stage, self.rematch):
            for attack, duration, sign in ((4, 32, 1), (6, 21, -1)):
                p = crab(terrain, player=128 + sign * 127, attack=attack, right=sign < 0, flight=1)
                for t in range(duration):
                    body_visit(p, t)
                    active = t < duration - 1
                    self.assertEqual(phase(p), (22, attack, 2) if active else (0, 0, 2))
                    self.assertEqual(p.byte(BODY + 52), duration - 1 - t)
                    self.assertEqual(0x07C846 in p.trace, t == 0)
                    self.assertEqual(0x07C884 in p.trace, active)
                    self.assertEqual(0x07C888 in p.trace, active)
                    self.assertIn(0x07C89C, p.trace)
                    self.assertEqual((p.byte(BODY + 47), p.byte(0x7FCD93)), (0, int(active)))
                    self.assertEqual((p.word(BODY + 26), p.word(BODY + 28), p.word(BODY + 32)),
                                     ((sign * 768) & 65535, 0, 0xC644))
                    self.assertEqual((p.byte(BODY + 4), p.word(BODY + 5) - p.word(0x1E5D)),
                                     (128, 128 + sign * 3 * min(t + 1, duration - 1)))

    def test_c880_wall_and_post_motion_guard_are_separate_exits(self):
        for x, player, last, final, flags in ((40, 0, 2, 34, 6), (211, 256, 3, 221, 5)):
            p = crab(self.stage, x=x, player=player)
            for t in range(last + 1):
                body_visit(p, t)
                self.assertEqual(0x07C892 in p.trace, t == last)
            self.assertEqual(phase(p), (0, 0, 2))
            self.assertEqual((p.byte(BODY + 52), p.word(BODY + 5) - 3840, p.byte(BODY + 43),
                              p.byte(0x7FCD93)), (31 - last, final, flags, 0))
        for dx, hp, guard in ((26, 16, True), (-26, 16, True), (27, 16, False), (-27, 16, False),
                              (0, 16, True), (0, 0, False), (0, 128, False)):
            p = crab(self.stage, player=128 + dx, hp=hp)
            body_visit(p, 0)
            self.assertEqual(phase(p), (16, 0, 2) if guard else (22, 4, 2))
            self.assertEqual(0x07C2EB in p.trace, guard)
            self.assertNotIn(0x07C892, p.trace)
            self.assertEqual(p.word(BODY + 5) - 3840, 131 if dx >= 0 else 125)
            self.assertEqual((p.byte(BODY + 52), p.byte(0x7FCD93)), (31, 1))

    def test_c6ea_first_hit_depends_on_previous_facing_and_real_weapon_radius(self):
        self.assertEqual(tuple(read(self.image, 0x06C644, 4)), (254, 0, 16, 16))
        for sign in (-1, 1):
            for weapon, descriptor, radius in ((10, 0xB754, 9), (19, 0xB9DD, 7)):
                self.assertEqual(tuple(read(self.image, 0x060000 + descriptor, 4)), (0, 0, radius, radius))
                for facing in (-1, 1):
                    # First enabled sample is 25 pixels from the player. The body center is mirrored.
                    limit = 25 + 16 + radius + 2 * facing * sign
                    for dx in (limit, limit + 1):
                        with self.subTest(sign=sign, weapon=weapon, facing=facing, dx=dx):
                            p = crab(self.stage, player=128 + sign * dx, right=facing > 0)
                            p.put(0x7FCD92, 0)
                            self.assertEqual(next(wheel(p, sign, weapon)), 0)
                            self.assertEqual((p.word(SHOT + 5) - p.word(0x09DD), p.word(SHOT + 8) - p.word(0x09E0)),
                                             (-sign * 25, -6))
                            self.assertEqual((p.word(SHOT + 32), p.word(BODY + 32)), (descriptor, 0xC644))
                            self.assertEqual(0x07C310 in p.trace, dx == limit)
                            self.assertEqual(phase(p), (20, 0, 2) if dx == limit else (0, 0, 2))
