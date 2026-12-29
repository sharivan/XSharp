"""B37/B38, X2. Reproduce three uninterrupted ladder routes at the CPU.

The optional --replay checks a compact movement model shared with the
managed controls. It repeats each CPU visit from admission through the
first falling displacement after Jump, including the long stationary wait.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_slidame_approach import CASES, P, DOWN, JUMP, RIGHT, UP, _material, _start, _state, _visit, fork, markers


MARKERS = {56: (6528, 688), 55: (1408, 3744), 40: (896, 2928)}
STATES = {0x00: "STAND", 0x02: "PRE_WALK", 0x04: "WALK", 0x08: "FALL", 0x0A: "LAND",
          0x28: "TOP_LADDER_DESCEND", 0x2A: "LADDER"}


def approach(case, t):
    """X, Y, VX and downward VY in 1/256 pixel, player action and HP."""
    mx, my = MARKERS[case.marker]
    x = (mx + case.dx)*256
    y = (my + case.dy)*256
    if t < 7:
        state = "FALL" if t < 3 else "LAND" if t < 6 else "STAND"
        return x, y + (64 if t == 0 else 192 if t == 1 else 128), 0, min(t + 1, 3)*64, state, 16
    y += 128
    walk = max(7, case.walk)
    if t < walk:
        return x, y, 0, 0, "STAND", 16
    # Four pre-walk displacements. The action handoff at +5 retains
    # the preceding speed, without a fifth displacement.
    elapsed = min(t, case.descend - 1) - walk
    x += min(elapsed, 4)*256 + max(0, elapsed - 5)*376
    vx = 0 if not elapsed else 256 if elapsed <= 5 else 376
    if t < case.descend:
        return x, y, vx, 0, "PRE_WALK" if elapsed < 5 else "WALK", 16
    descent = t - case.descend
    if descent == 0:
        return x, y, vx, 0, "STAND", 16
    if descent >= 2:
        x = case.ladder*256 + case.fraction
    if descent <= 10:
        return x, y, 0, 0, "TOP_LADDER_DESCEND", 16
    # Descend 24 pixels on entry, then one 376-unit step on each of
    # the remaining 33 Down visits. Stay on the ladder while idle.
    y += 24*256 + min(33, descent - 10)*376
    if t <= case.parked:
        return x, y, 0, 376 if descent < 44 else 0, "LADDER", 16
    age = t - case.parked
    y -= min(24, age)*376
    if age <= 26:
        return x, y, 0, -376 if age <= 24 else 0, "LADDER", 16
    if age in (27, 28):
        return x, y + (64 if age == 28 else 0), 0, 64 if age == 28 else 0, "FALL", 16
    raise ValueError("Outside the measured ladder route")


def cells(case, t):
    return (59 if t >= case.rewrite else 0, 19, 18)


def pad(case, t):
    if case.walk <= t < case.descend:
        return RIGHT
    if case.descend <= t < case.descend + 44:
        return DOWN
    if t > case.parked:
        return UP if t <= case.parked + 26 else JUMP
    return 0


REPLAY = __name__ == "__main__" and sys.argv[1:] == ["--replay"]


@unittest.skipUnless(REPLAY and os.environ.get("XSHARP_TEST_ROM_X2"), "Requires --replay and the approved X2 image")
class SlidameMotion(unittest.TestCase):
    def check_long_hold(self, p, case):
        # Continue the observed X2/09 event 40 state for a full 64
        # held-Up visits. A fresh Jump should still request falling.
        for age in range(27, 67):
            t = case.parked + age
            _visit(p, case, t, UP if age <= 64 else JUMP)
            x, y, fx, fy, state, up, hp = _state(p)
            vx = (p.word(P + 26) ^ 32768) - 32768
            row = 256*x + fx, 256*y + fy, vx, -up, STATES[state & 255], hp
            reference_age = 26 if age <= 64 else age - 38
            self.assertEqual(row, approach(case, case.parked + reference_age), age)
            if age <= 64:
                self.assertIn(0x08B339, p.trace)
                self.assertNotIn(0x08B34D, p.trace)

    def test_fall_walk_descend_wait_return_and_jump(self):
        image = load_game("X2")
        placements = markers(image)
        for case in CASES:
            p, marker = _start(image, placements, case)
            self.assertEqual((marker.x, marker.y), MARKERS[case.marker])
            top = marker.y + case.dy + 17
            for t in range(case.parked + 29):
                key = case.marker, t
                _visit(p, case, t, pad(case, t))
                x, y, fx, fy, state, up, hp = _state(p)
                vx = (p.word(P + 26) ^ 32768) - 32768
                row = 256*x + fx, 256*y + fy, vx, -up, STATES[state & 255], hp
                self.assertEqual(row, approach(case, t), key)
                self.assertEqual(tuple(_material(p, case.ladder, top + delta) for delta in (-1, 0, 16)),
                                 cells(case, t), key)
                if case.parked < t <= case.parked + 26:
                    self.assertEqual(0x08B34D in p.trace, t <= case.parked + 24, key)
                if case.marker == 40 and t == case.parked + 26:
                    self.check_long_hold(fork(p), case)


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else None)
