"""X1 Ride Armor action tests beyond the range decision.

These operate at action-call boundaries with supplied contacts. The fortress
retreat also runs from the actual placement on the stage 09 foreground.
"""
from copy import deepcopy
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x1_armor_choice import action
from test_x1_armor_motion import B, slot
from test_x1_bank81_actors import SHOT
from test_x1_bank83_riders import actor, level, motion, placements, visit


# kind, decision offset, combo offset, masked HP threshold
ACTORS = ((0x32, 4, 38, 4), (0x67, 0, 24, 7))


class Dash(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_both_dash_words_allow_63_steps_and_a_separate_recovery(self):
        for kind, base, _, _ in ACTORS:
            for phase in (base + 8, base + 10):
                for direction in (-1, 1):
                    p = slot(self.image, kind, phase, dx=301 * direction)
                    for tick in range(1, 65):
                        action(p, kind)
                        self.assertEqual(64 - tick, p.byte(B + 52))
                        self.assertIn(0x83CDB3, p.trace)
                        self.assertEqual(tick < 64, 0x82823E in p.trace)
                        self.assertEqual(tick == 1, 0x8088A2 in p.trace)
                        self.assertEqual(400 + 4 * direction * min(tick, 63), p.word(B + 5))
                    self.assertEqual(base + 14, p.word(B + 2))
                    for _ in range(8):
                        action(p, kind)
                        self.assertEqual(1, p.byte(B + 3))
                    self.assertTrue(p.byte(B + 15) & 128)
                    action(p, kind)
                    self.assertEqual(base, p.word(B + 2))

    def test_dash_near_draw_and_the_inherited_punch_clock(self):
        for kind, base, _, threshold in ACTORS:
            for hp in (threshold - 1, threshold):
                for seed in range(8):
                    p = slot(self.image, kind, base + 10, dx=31, hp=hp, seed=seed)
                    action(p, kind)
                    expected = 20 if hp < threshold else 12 if seed == 5 else 4
                    self.assertEqual((base + expected, 63, 400, 1024),
                                     (p.word(B + 2), p.byte(B + 52), p.word(B + 5), p.word(B + 26)))
                    self.assertEqual(1, p.trace.count(0x849086))
                    if expected == 12:
                        for n in range(1, 64):
                            action(p, kind)
                            self.assertEqual(63 - n, p.byte(B + 52))
                            self.assertEqual(n < 63, 0x83CB6C in p.trace)
                            self.assertNotIn(0x83CDB3, p.trace)
                        self.assertEqual((base + 14, 648), (p.word(B + 2), p.word(B + 5)))
            p = slot(self.image, kind, base + 10, dx=32)
            action(p, kind)
            self.assertEqual((base + 10, 404), (p.byte(B + 2), p.word(B + 5)))
            self.assertNotIn(0x849086, p.trace)
            action(p, kind)
            self.assertEqual((base + 4, 404), (p.byte(B + 2), p.word(B + 5)))

    def test_combo_windup_and_first_active_marker(self):
        for kind, base, combo, _ in ACTORS:
            for sign in (-1, 1):
                # Distance below 32 does not interrupt this dash variant.
                p = slot(self.image, kind, combo, dx=sign * 20)
                markers = []
                for t in range(1, 126):
                    action(p, kind)
                    moved = min(max(t - 61, 0), 63)
                    self.assertEqual(400 + sign * 4 * moved, p.word(B + 5))
                    self.assertEqual(61 - t if t <= 60 else 125 - t, p.byte(B + 52))
                    self.assertEqual(t == 61, 0x8088A2 in p.trace)
                    self.assertEqual(t > 61, 0x83CDB3 in p.trace)
                    self.assertEqual(62 <= t <= 124, 0x83CB6C in p.trace)
                    self.assertNotIn(0x849086, p.trace)
                    if 61 <= t <= 68:
                        markers.append((p.byte(B + 15), p.byte(B + 19)))
                self.assertEqual([(64, 1), (80, 2), (80, 1), (96, 2), (96, 1), (0, 2), (0, 1), (64, 2)],
                                 markers)
                self.assertEqual(base + 14, p.word(B + 2))

    def test_expiry_precedes_floor_then_side_then_capture(self):
        for kind, base, combo, _ in ACTORS:
            for phase in (base + 10, base + 12, combo):
                for count, contact, result in ((1, 0, 14), (2, 0, 16), (2, 5, 6), (2, 4, 22)):
                    p = slot(self.image, kind, phase, dx=50, contact=contact, up=-890, ready=True)
                    p.put(B + 3, 4 if phase == combo else 1)
                    p.put(B + 52, count)
                    if result == 22:
                        # A real entry gives the script a valid cursor for its active visit.
                        q = slot(self.image, kind, phase, dx=300)
                        q.put(B + 52, 64)
                        for _ in range(61 if phase == combo else 1):
                            action(q, kind)
                        q.put(0x0C26, 128)
                        q.put(B + 52, count)
                        q.put(B + 28, -890 & 65535, 2)
                        p = q
                    action(p, kind)
                    expected = 14 if result == 6 and phase != base + 10 else result
                    self.assertEqual((base + expected, count - 1),
                                     (p.word(B + 2), p.byte(B + 52)), (kind, phase, count, contact))
                    self.assertEqual(0 if result == 16 else -890, motion(p, B)[3])


class FortressShot(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        p = level(cls.image, 9)
        events = placements.decode_directory(cls.image, placements.DIRECTORIES["X1"])[9][2]
        r = events[48]
        if (r.kind, r.selector, r.x, r.y) != (3, 0x67, 2864, 1422):
            raise ValueError("Expected Vile in the first fortress")
        actor(p, B, r.selector, 256 * r.x, 256 * r.y)
        for addr, value in ((0x0BAD, r.x - 56), (0x0BB0, r.y), (0x1E4D, r.x - 128),
                            (0x1E50, r.y - 16), (0x1E56, r.x - 128)):
            p.put(addr, value, 2)
        p.put(0x0BCF, 6)
        p.put(0x0C2F, 1)
        visit(p, 0)
        visit(p, 1)
        p.put(0x1F2C, 5)  # Supply the dialogue completion, as in test_x1_bank83_riders.
        visit(p, 2)
        cls.initial = p

    def test_retreat_on_the_fortress_floor_and_pool_failure(self):
        for sign in (-1, 1):
            p = deepcopy(self.initial)
            p.put(0x0BAD, 2864 + 24 * sign, 2)
            p.put(0x0BA6, 1, 2)
            visit(p, 3)
            self.assertEqual((0x14, 64 if sign == 1 else 0), (p.word(B + 2), p.byte(B + 51)))
            for t in range(1, 53):
                visit(p, t + 3)
                self.assertEqual((0x80FBCE, 2 if t < 44 else 4), (p.pc, p.byte(B + 3)))
                self.assertEqual(0, p.byte(SHOT))
                self.assertEqual(t in range(2, 45), 0x828174 in p.trace)
            self.assertTrue(p.byte(B + 15) & 128)
            self.assertEqual((2864 * 256 - sign * 43 * 376, 364175, -376 * sign, -1389), motion(p, B))
            p.put(0x0C26, 128)
            for busy in (0, 7, 8):
                q = deepcopy(p)
                for i in range(8):
                    # An occupied high byte alone prevents reuse.
                    q.put(SHOT + 64 * i, 256 if i < busy else 0, 2)
                    q.put(SHOT + 64 * i + 4, 87)
                    q.put(SHOT + 64 * i + 7, 179)
                visit(q, 56)
                self.assertIn(0x83EE93, q.trace)
                self.assertEqual((0, 8, 8), (q.word(B + 2), q.m, q.ix))
                self.assertNotIn(0x83EEC3, q.trace)
                if busy == 8:
                    self.assertNotIn(0x83EE99, q.trace)
                    self.assertTrue(all(q.word(SHOT + i * 64) == 256 for i in range(8)))
                else:
                    dest = SHOT + 64 * busy
                    self.assertEqual((1, 22, p.byte(B + 51), 87, 179, p.word(B + 5) + sign * 22, 1392),
                                     (q.word(dest), q.byte(dest + 10), q.byte(dest + 17),
                                      q.byte(dest + 4), q.byte(dest + 7), q.word(dest + 5), q.word(dest + 8)))
                visit(q, 57)
                self.assertEqual(0x16, q.word(B + 2))
                self.assertIn(0x83EEC3, q.trace)

    def test_zero_roll_keeps_the_retreat_stationary_in_x(self):
        p = slot(self.image, 0x67, 20, seed=0, vx=376)
        action(p, 0x67)
        self.assertEqual((0, 1363), motion(p, B)[2:])


if __name__ == "__main__":
    unittest.main()
