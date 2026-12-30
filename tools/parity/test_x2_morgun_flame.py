"""B61. X2 USA Morgun projectile publication, player contact and retirement.

Use a real release from each facing. The projectile runs in its ordinary
bank-zero slot wrapper after allocation. Boundary controls position the
player after a reference movement or change the fixed camera.
"""

import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x2_morgun_contacts import SHOT, armed, bullet, edges
from test_x2_morgun_fire import prelock
from test_x2_morgun_path import (
    PLAYER, SHOTS, Watch, clear, clear_queues, directory, facing, fork, load_game,
    origin, place, point, pose, speed, stage, visit,
)


SLOT = SHOTS[0]


def first_release(prefix, event, tick, reverse):
    p, d = prelock(prefix, event, tick, reverse=reverse)
    visit(p, tick, d)
    visit(p, tick + 1, d)
    if (p.word(SLOT), p.byte(SLOT + 10)) != (1, 14):
        raise AssertionError("Expected the first reserved flame")
    return p


def flight(p, tick, slot=SLOT):
    clear(p, tick)
    clear_queues(p)
    p.d = slot
    p.run(0x00D1AA, limit=12000)
    return p.trace[:]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class MorgunFlame(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X2")
        prefix = stage(image)
        events = directory(image)
        cls.right = first_release(prefix, events[76], 94, True)
        cls.left = first_release(prefix, events[71], 131, False)
        cls.normal = bullet(image, 0)

    def test_initialization_first_move_and_first_eligible_player_hit(self):
        for prefix, tick, face, code, muzzle, velocity in (
                (self.right, 96, 64, 3, (2659, 273), (284, 425)),
                (self.left, 133, 0, 25, (2764, 757), (-501, 99))):
            p = fork(prefix)
            self.assertEqual((origin(p, SLOT), facing(p, SLOT), p.byte(SLOT + 11)), (muzzle, face, code))
            x, y = muzzle
            for age in range(3):
                before = origin(p, SLOT)
                place(p, *before)
                trace = flight(p, tick + age)
                self.assertEqual((p.word(SLOT + 34), p.word(SLOT + 36)), before)
                self.assertEqual((p.word(SLOT), p.word(SLOT + 32), p.byte(SLOT + 55)), (0x0101, 0xDF25, 90 - age))
                self.assertEqual((p.byte(SLOT + 38), p.byte(SLOT + 39)), (3, 3))
                self.assertEqual((speed(p, SLOT), pose(p, SLOT)), (velocity, (28, 3 - age, 0)))
                self.assertEqual(point(p, SLOT), (x * 256 + age * velocity[0], y * 256 - age * velocity[1]))
                self.assertEqual((0x00D9AF in trace, 0x08D76E in trace), (age > 0, age == 2))
                self.assertEqual(p.byte(0x09FF), 0x8D if age == 2 else 16)
                self.assertEqual(p.byte(SLOT + 14), 0x81 if age else 0)

    def test_both_mirrored_player_edges_and_no_weapon_scan(self):
        for prefix, tick, cx in ((self.right, 96, 1), (self.left, 133, -1)):
            live = fork(prefix)
            flight(live, tick)
            flight(live, tick + 1)
            after = fork(live)
            flight(after, tick + 2)
            x, y = origin(after, SLOT)
            for player, cy, ry in ((0xA153, 1, 18), (0xB045, -5, 12)):
                for dx, dy, hit in edges(cx, cy, 10, ry):
                    with self.subTest(face=facing(live, SLOT), player=player, dx=dx, dy=dy):
                        p = fork(live)
                        place(p, x + dx, y + dy)
                        p.put(PLAYER + 32, player, 2)
                        armed(p, self.normal, x, y)
                        tests = []

                        def watch(pc):
                            if pc == 0x08D8A5:
                                tests.append((p.x, p.y))

                        with patch.object(p, "trace", Watch(watch)):
                            trace = flight(p, tick + 2)
                        self.assertEqual(tests, [(0xDF25, player)])
                        self.assertNotIn(0x08D79A, trace)
                        self.assertEqual((p.word(SHOT), p.byte(SLOT + 39)), (0x0201, 3))
                        self.assertEqual(p.byte(0x09FF), 0x8D if hit else 16)

    def test_nonzero_fractions_survive_setup_and_shift_first_integer_position(self):
        p = fork(self.right)
        p.put(SLOT + 4, 240)
        p.put(SLOT + 7, 200)
        flight(p, 96)
        self.assertEqual((p.byte(SLOT + 4), p.byte(SLOT + 7)), (240, 200))
        flight(p, 97)
        self.assertEqual((origin(p, SLOT), p.byte(SLOT + 4), p.byte(SLOT + 7)), ((2661, 272), 12, 31))
        q = fork(self.right)
        flight(q, 96)
        flight(q, 97)
        self.assertEqual((origin(q, SLOT), q.byte(SLOT + 4), q.byte(SLOT + 7)), ((2660, 271), 28, 87))

    def test_controlled_velocity_indices_signed_rotation_and_integration(self):
        # Dedicated table controls. The real aim fold selects only a subset of these codes.
        velocities = []
        for code in range(32):
            p = fork(self.right)
            p.put(SLOT + 11, code)
            indexes = []

            def watch(pc):
                if pc in (0x15FA40, 0x15FA45):
                    indexes.append((pc, p.x, p.m, p.ix))

            with patch.object(p, "trace", Watch(watch)):
                flight(p, 96)
            self.assertEqual(indexes, [(0x15FA40, code * 4, 16, 8), (0x15FA45, code * 4, 16, 8)])
            vx, vy = speed(p, SLOT)
            velocities.append((vx, vy))
            flight(p, 97)
            self.assertEqual(point(p, SLOT), (2659 * 256 + vx, 273 * 256 - vy))
        self.assertEqual(velocities[::8], [(0, 512), (512, 0), (0, -512), (-512, 0)])
        for i, (vx, vy) in enumerate(velocities):
            self.assertEqual(velocities[(i + 8) % 32], (vy, -vx))
            self.assertLessEqual(260642, vx * vx + vy * vy)
            self.assertLessEqual(vx * vx + vy * vy, 262144)

    def test_screen_admission_before_motion_and_submission_after_motion(self):
        live = fork(self.right)
        flight(live, 96)
        for horizontal, lo, hi in ((True, -64, 319), (False, -64, 287)):
            axis = 0 if horizontal else 1
            for delta in (lo - 1, lo, hi, hi + 1):
                p = fork(live)
                p.put(0x1E5D if horizontal else 0x1E60, origin(p, SLOT)[axis] - delta, 2)
                trace = flight(p, 97)
                accepted = lo <= delta <= hi
                self.assertEqual((0x00D9AF in trace, p.byte(SLOT + 55)), (accepted, 89 if accepted else 90))
                self.assertEqual((p.word(SLOT), p.byte(SLOT + 14)), (0x0101 if accepted else 0, 0))
        for horizontal, lo, hi, corrected in ((True, -32, 287, 2660), (False, -16, 239, 271)):
            for delta in (lo - 1, lo, hi, hi + 1):
                p = fork(live)
                p.put(0x1E5D if horizontal else 0x1E60, corrected - delta, 2)
                trace = flight(p, 97)
                self.assertIn(0x00D859, trace)
                self.assertEqual((origin(p, SLOT), p.word(SLOT)), ((2660, 271), 0x0101))
                self.assertEqual(p.byte(SLOT + 14), 0x81 if lo <= delta <= hi else 0)

    def test_89_integrations_blink_and_last_eligible_contact(self):
        p = fork(self.right)
        flight(p, 96)
        for age in range(1, 91):
            tick = 96 + age
            q = fork(p)
            trace = flight(p, tick)
            moved = min(age, 89)
            self.assertEqual(point(p, SLOT), (2659 * 256 + 284 * moved, 273 * 256 - 425 * moved))
            self.assertEqual(p.byte(SLOT + 55), 90 - age)
            self.assertEqual(0x00D9AF in trace, age < 90)
            self.assertEqual(0x00D859 in trace, age < 90 and (age <= 60 or bool(tick & 1)))
            if age < 90:
                self.assertEqual(pose(p, SLOT)[:2], (28 + (age // 3) % 4, 3 - age % 3))
            if tick in (156, 157, 158, 159, 178, 179, 180, 185, 186):
                place(q, *origin(p, SLOT))
                witness = flight(q, tick)
                self.assertEqual(0x08D76E in witness, tick <= 179)
                self.assertEqual(q.byte(0x09FF), 0x8D if tick <= 179 else 16)
                self.assertEqual(p.byte(SLOT + 14), 0 if tick >= 179 else 1 if tick in (158, 178) else 0x81)
        self.assertIn(0x00DB67, trace)
        self.assertEqual((p.word(SLOT), p.word(SLOT + 14)), (0, 0))
        self.assertEqual((origin(p, SLOT), p.byte(SLOT + 4), p.byte(SLOT + 7)), ((2757, 125), 188, 63))


if __name__ == "__main__":
    unittest.main()
