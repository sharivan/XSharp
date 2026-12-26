"""X2 seed and dive motion, independent of the managed launch comparison.

Use the ordinary projectile and enemy walkers on separate empty test maps.
The owner is stationary in the seed scenario. The dive scenario starts
with a single admitted Scrambler and a free pool for its rotor.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_launch_solver import ACTOR, SHOT, LaunchProbe


def _map(image, player_x, player_y):
    p = LaunchProbe(image, "X2")
    p.put(0x09DD, player_x, 2)
    p.put(0x09E0, player_y, 2)
    p.put(0x09C2, 0x7F0000, 3)
    return p


def _position(p, d, t):
    def coord(offset):
        return (p.word(d + offset) << 8) | p.byte(d + offset - 1)

    if not p.byte(d) or p.byte(d + 0x2B) & 15:
        raise AssertionError("Expected an active slot and no solid contacts")
    vx, up = p.pair(d + 26)
    return [t, coord(5), coord(8), vx, -up]


def seed_visits(image):
    """The first launch, gravity and movement occur on the same visit."""
    p = _map(image, 148, 128)
    for a, value in ((SHOT, 1), (SHOT + 5, 100), (SHOT + 8, 128),
                     (SHOT + 10, 0x0810), (SHOT + 56, ACTOR),
                     (ACTOR, 1), (ACTOR + 10, 0x23), (0x1FAD, 2)):
        p.put(a, value, 2)
    for t in range(1, 13):
        p.d = 0
        p.run(0x00D15A, limit=6000)
        yield _position(p, SHOT, t), p


def dive_visits(image):
    """Visit zero is the body constructor. Emit 26 action visits thereafter."""
    p = _map(image, 300, 365)
    for a, value in ((ACTOR, 1), (ACTOR + 5, 300), (ACTOR + 8, 300),
                     (ACTOR + 10, 0x0A), (0x1E5D, 172), (0x1E60, 196)):
        p.put(a, value, 2)
    p.run(0x00D1C1, limit=6000)
    if 0x02B19F not in p.trace or p.word(ACTOR + 1) != 2:
        raise AssertionError("Scrambler did not initialize")
    for t in range(1, 27):
        p.d = 0
        p.run(0x00D1C1, limit=6000)
        state = [p.byte(ACTOR + i) for i in (2, 3, 57)]
        yield _position(p, ACTOR, t) + state, p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
class LaunchControllers(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X2")

    def test_projectile_10_parameter_08_launch_gravity_and_twelve_air_visits(self):
        rows = []
        for row, p in seed_visits(self.image):
            rows.append(row)
            t = row[0]
            self.assertEqual(p.trace.count(0x03DA27), 1)
            self.assertEqual(p.trace.count(0x03DA3B), int(t == 1))
            self.assertEqual(p.trace.count(0x0481C1), int(t == 1))
            self.assertEqual(p.trace.count(0x00D98D), 1)
            self.assertEqual(p.trace.count(0x08CD5E), 1)
            self.assertEqual(p.byte(SHOT + 1), 2)
            self.assertEqual(p.rows, [0, 33, 49, 57, 53, 51, 50])
            if t == 1:
                order = [p.trace.index(at) for at in (0x03DA3B, 0x0481C1, 0x00851E, 0x00D98D, 0x08CD5E)]
                self.assertEqual(order, sorted(order))
            self.assertEqual(row[1:], [25600 + 262 * t, 32768 - 1513 * t + 32 * t * (t + 1), 262, 64 * t - 1513])
        self.assertEqual(rows[-1], [12, 28744, 19604, 262, -745])

    def test_scrambler_frame_marker_then_launch_then_first_integration(self):
        rows = []
        for row, p in dive_visits(self.image):
            rows.append(row)
            t = row[0]
            self.assertEqual(p.trace.count(0x02B1E8), 1)
            self.assertEqual(p.trace.count(0x0481C1), int(t == 25))
            if t in (23, 24):
                self.assertEqual(p.byte(ACTOR + 15) & 128, 128 if t == 24 else 0)
            if t == 25:
                self.assertLess(p.trace.index(0x02B558), p.trace.index(0x0481C1))
                self.assertLess(p.trace.index(0x0481C1), p.trace.index(0x02B5A8))
                self.assertNotIn(0x00D9A0, p.trace)
                self.assertEqual(p.rows, [0, 33, 49, 57, 61, 63, 64])
            if t == 26:
                self.assertLess(p.trace.index(0x00D9A0), p.trace.index(0x08CD5E))
        self.assertEqual(rows[-3:], [[24, 76800, 75360, 0, 192, 4, 2, 0],
                                     [25, 76800, 75584, 0, 1664, 4, 4, 1],
                                     [26, 76800, 77184, 0, 1600, 4, 4, 1]])


if __name__ == "__main__":
    unittest.main()
