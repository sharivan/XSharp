"""B38. Follow a surviving X2/09 ladder dismount to a fresh ground jump.

The optional --replay repeats event 40 from admission using controller
inputs and no position or action changes after the initial placement.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M
from test_x2_slidame_approach import CASES, CLOCK, P, JUMP, _start, _state, fork, markers
from test_x2_slidame_closure import ACTIONS, BODY
from test_x2_slidame_motion import approach, pad


CASE = CASES[2]


def buttons(age):
    if age <= 28:
        return pad(CASE, CASE.parked + age)
    return JUMP if 72 <= age <= 81 else 0


def descent(age, offset=0):
    # Start with the dismount Y. Advance 64 subpixels faster each
    # visit, saturate after 23 visits and retain the low byte at
    # floor correction. Only the integer part is snapped.
    steps = min(39, age - 27)
    ramp = min(steps, 23)
    y = 767160 + offset + 32 * ramp * (ramp + 1) + 1472 * (steps - ramp)
    if y // 256 > 3151:
        y = 3151 * 256 + y % 256
    return y


def motion(age, offset=0):
    if age <= 28:
        return approach(CASE, CASE.parked + age)
    y = descent(age, offset)
    if age < 72:
        vy = 0 if age == 71 else min(1472, 64 * (age - 27))
        state = "FALL" if age < 67 else "LAND" if age <= 69 else "STAND"
    else:
        # Initial stationary jump, nine upward movements and six
        # falling movements after the player releases Jump.
        up, down = min(age - 72, 9), max(0, age - 81)
        y += up * (-1363 + 32*(up + 1)) + 32*down*(down + 1)
        vy = -1363 + 64 * up if not down else 64 * down
        state = "JUMP" if not down else "FALL"
    return 223440, y, 0, vy, state, 16


def below(p, age, keys, *, stop=()):
    # Same scheduler and input boundary as _visit. This trajectory
    # extends beyond the starting view on both focus settings.
    for address in (0x09D3, 0xA4, 0xA5, 0xA6, 0xA7, *range(0xE8, 0xEE), 0x1F38):
        p.put(address, 0)
    p.put(0x09CC, (CASE.parked + age + CLOCK[CASE.layout]) & 255)
    previous = p.word(P + 0x36)
    p.put(0xA8, keys, 2)
    p.run(0x00E52E)
    if (p.word(P + 0x36), p.word(P + 0x38), p.word(P + 0x3A)) != (keys, previous, keys & ~previous):
        raise ValueError(f"Unexpected controller edge on {age}")
    p.run(0x00CE73, stop=stop, limit=90000)
    if p.pc in stop:
        return
    if (p.pc, p.s, p.db) != (0x00CF4E, 0x1FF, 6):
        raise ValueError(f"Scheduler failed to return on {age}")


def focus(previous, age, x, y, wide=False):
    if age == -CASE.parked:
        return previous
    left, top = previous
    if wide:
        return left, max(top, y - 256)
    dx = max(-8, min(8, x - left - 128))
    dy = max(-8, min(0, y - top - 96)) or max(0, min(8, y - top - 128))
    return left + dx, top + dy


REPLAY = __name__ == "__main__" and sys.argv[1:] == ["--replay"]


@unittest.skipUnless(REPLAY and os.environ.get("XSHARP_TEST_ROM_X2"), "Requires --replay and the approved X2 image")
class SlidameLanding(unittest.TestCase):
    def test_dismount_and_ground_jump_with_normal_focus(self):
        self.route(False)

    def test_256_pixel_band_and_forced_scroll_limit(self):
        self.route(True)

    def route(self, wide):
        image = load_game("X2")
        p, _ = _start(image, markers(image), CASE)
        if not wide:
            p.p &= ~M
            p.run(0x009CA7, stop=(0x009CC1,))
            self.assertEqual(tuple(p.word(a) for a in range(0x1E80, 0x1E88, 2)), (96, 128, 128, 128))
        camera = 768, 2816
        for age in range(-CASE.parked, 88):
            keys = buttons(age)
            if wide and age == 52:
                self.assertEqual(p.word(0x1E6C), 3040)
                q = fork(p)
                # Restrict the effective maximum to the current top.
                # Stop at the call into damage, before its downstream effects.
                q.put(0x1E6C, camera[1], 2)
                below(q, age, keys, stop=(0x08DBDF,))
                self.assertEqual((q.pc, q.word(0x1E60), q.byte(P + 38)), (0x08DBDF, 2816, 127))
                self.assertIn(0x00E0F7, q.trace)
            below(p, age, keys)
            x, y, fx, fy, state, up, hp = _state(p)
            vx = (p.word(P + 26) ^ 32768) - 32768
            row = 256*x + fx, 256*y + fy, vx, -up, ACTIONS[state & 255], hp
            self.assertEqual(row, motion(age), age)
            camera = focus(camera, age, x, y, wide)
            self.assertEqual((p.word(0x1E5D), p.word(0x1E60)), camera, age)
            self.assertNotIn(0x00E0F7, p.trace, age)
            if not wide and age in (0, 65, 87):
                self.assertEqual(p.byte(BODY + 1), 10 if not age else 12, age)
            self.assertEqual(0x08B9DD in p.trace, age == 72, age)
            if age in (27, 72):
                self.assertEqual(p.word(P + 0x3A), JUMP)
        self.assertEqual(camera, (768, 2895) if wide else (744, 3019))


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else None)
