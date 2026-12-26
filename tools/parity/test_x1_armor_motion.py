"""X1 Vile walk, punch, jump and fall, stopped at each return to the action caller.

Contact bits and the target are inputs. Gravity, integer/fraction carry, animation
and bounded effect requests are native. Tests that keep an action airborne for
several visits supply no terrain until the named contact sample.
"""
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x1_bank83_riders import ACTOR as B, actor, motion
from test_x1_armor_choice import action


def slot(image, kind, phase, *, dx=0, hp=16, seed=1, contact=4, flags=0, vx=0, up=0, ready=False):
    p = Probe(image, d=B, db=0x86)
    actor(p, B, kind, 400 * 256, 414 * 256)
    p.put(0x1F7A, 0 if kind == 0x32 else 9)
    p.put(0x0BAD, 400 + dx, 2)
    p.put(0x0BB0, 431, 2)
    p.put(0x0BCF, hp)
    p.put(0x0C26, 0x80 if ready else 0)
    p.put(0x0C32, 1)
    p.put(0x0BA6, seed, 2)
    for n, value in ((1, 2), (2, phase), (16, flags), (22, 0x52), (30, 64), (39, 127),
                     (43, contact), (51, 64 if dx >= 0 else 0)):
        p.put(B + n, value)
    for n, value in ((26, vx), (28, up), (32, 0xCF3B)):
        p.put(B + n, value & 65535, 2)
    return p


class ArmorMotion(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_walk_checks_distance_again_after_fractional_motion(self):
        # The actor starts on an integer pixel. Going left moves the integer
        # coordinate by two, while going right moves it by one.
        for kind, base, gate in ((0x32, 4, 0x83D755), (0x67, 0, 0x83EEC3)):
            for dx in (-162, -161, -160, -159, -34, -33, -32, 32, 33, 159, 160, 161):
                p = slot(self.image, kind, base + 2, dx=dx)
                action(p, kind)
                vx = -376 if dx < 0 else 376
                self.assertEqual((400 * 256 + vx, 414 * 256, vx, 0), motion(p, B))
                near = abs(dx - vx // 256) < 32
                crossing = abs(dx) >= 160 and abs(dx - vx // 256) < 160
                expected = base + 4 if near else base + 256 if crossing else base + 258
                self.assertEqual(expected, p.word(B + 2), (kind, dx))
                self.assertEqual(not near, gate in p.trace)
                if crossing:
                    # STA +2 leaves step one. Reverse the target between
                    # visits to expose the skipped facing update.
                    face = p.byte(B + 0x33)
                    p.put(0x0BAD, 400 - dx, 2)
                    action(p, kind)
                    self.assertNotIn(0x83CB05, p.trace)
                    self.assertEqual(face, p.byte(B + 0x33))
                    self.assertEqual(0, p.byte(B + 3))

    def test_walk_marker_order_and_early_exits(self):
        for kind, base in ((0x32, 4), (0x67, 0)):
            p = slot(self.image, kind, base + 2, dx=150)
            commands = []
            for t in range(1, 52):
                action(p, kind)
                if 0x8088A2 in p.trace:
                    commands.append((t, p.byte(B + 15) & 3))
            self.assertEqual([(12, 1), (36, 2)], commands)
            for contact, dx, result in ((0, 100, 16), (4, 32, 20), (4, 33, 22)):
                p = slot(self.image, kind, base + 2, dx=dx, hp=3, contact=contact, up=-640, ready=True)
                action(p, kind)
                self.assertEqual(base + result, p.word(B + 2))
                self.assertEqual(0 if not contact else -640, motion(p, B)[3])

    def test_punch_wait_decrements_on_entry_and_bypasses_capture_until_execution(self):
        for kind, base, gate in ((0x32, 4, 0x83D755), (0x67, 0, 0x83EEC3)):
            for seed in (0, 15):
                p = slot(self.image, kind, base + 4, dx=96, seed=seed)
                delay = seed + 15
                for t in range(1, delay + 1):
                    action(p, kind)
                    self.assertEqual(delay - t, p.byte(B + 0x34))
                    self.assertEqual(2 if t < delay else 4, p.byte(B + 3))
                    self.assertEqual(t == 1, 0x849086 in p.trace)
                    self.assertNotIn(gate, p.trace)
                for t in range(1, 25):
                    action(p, kind)
                    self.assertEqual(base + 4, p.byte(B + 2))
                    self.assertIn(0x83CB6C, p.trace)
                    self.assertIn(gate, p.trace)
                self.assertTrue(p.byte(B + 15) & 128)
                p.put(0x0C26, 0x80)
                action(p, kind)
                self.assertEqual(base, p.word(B + 2))
                self.assertNotIn(gate, p.trace)
                p = slot(self.image, kind, base + 4, dx=96, seed=seed, ready=True)
                for _ in range(delay):
                    action(p, kind)
                self.assertEqual(4, p.byte(B + 3))
                action(p, kind)
                self.assertEqual(base + 22, p.word(B + 2))

    def test_jump_reads_the_high_byte_of_a_word_starting_at_the_marker(self):
        for kind, base in ((0x32, 4), (0x67, 0)):
            for vx in (-1024, -376, 376, 1024):
                for flag in (0x40, 0xC0):
                    p = slot(self.image, kind, base + 6, vx=vx, flags=flag, contact=0)
                    p.put(B + 15, 0x80 if flag == 0x40 else 0)
                    action(p, kind)
                    speed = -vx if flag & 128 else vx
                    self.assertEqual((0x40, 1, 8, 8, 0x1FF),
                                     (p.byte(B + 16), p.byte(B + 3), p.m, p.ix, p.s))
                    self.assertEqual((400 * 256 + speed, 414 * 256 - 1299, speed, 1299), motion(p, B))
                    self.assertIn(0x83CD18, p.trace)
                    action(p, kind)
                    self.assertEqual(speed, motion(p, B)[2])
                    self.assertNotIn(0x83CD18, p.trace)

    def test_ceiling_and_negative_velocity_stop_for_one_visit_before_fall(self):
        for kind, base in ((0x32, 4), (0x67, 0)):
            for ticks, contact, up in ((1, 8, 1299), (22, 0, -45)):
                p = slot(self.image, kind, base + 6, vx=376, contact=0)
                for _ in range(ticks):
                    action(p, kind)
                before = motion(p, B)
                self.assertEqual(up, before[3])
                p.put(B + 43, contact)
                action(p, kind)
                self.assertEqual((base + 16, before), (p.word(B + 2), motion(p, B)))
                action(p, kind)
                self.assertEqual((before[0] + 376, before[1] - up + 64, 376, up - 64), motion(p, B))

    def test_fall_caps_before_gravity_and_lands_before_another_move(self):
        for kind, base in ((0x32, 4), (0x67, 0)):
            for up in (-1344, -1389, -1408, -1472, -1600):
                p = slot(self.image, kind, base + 16, vx=176, up=up, contact=0)
                action(p, kind)
                speed = max(up, -1408) - 64
                before = motion(p, B)
                self.assertEqual((400 * 256 + 176, 414 * 256 - speed, 176, speed), before)
                p.put(B + 43, 4)
                action(p, kind)
                self.assertEqual((base + 18, before), (p.word(B + 2), motion(p, B)))


if __name__ == "__main__":
    unittest.main()
