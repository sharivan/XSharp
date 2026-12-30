"""X2 USA. $08:D5B5 clearance vs. the unguarded $08:9DC1 recovery jump."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_layouts as layouts
from test_x2_bank01_pickups import foreground
from test_x2_bank08_landing import D, signed
from test_x2_boss_victory import clear_queues


def passage():
    image = load_game("X2")
    p = foreground(image, 7)
    row = layouts.pointer_rows(image, layouts.GAMES["X2"])[7]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    for a in range(0x7F80, 0x7F92):
        p.put(a, 0)
    # The two $66/$1E objects call replacement 11, leaving the roof intact.
    for x in (6944, 6976):
        p.a, p.d = 11, 0
        p.put(0x2C, x, 2)
        p.put(0x2E, 4816, 2)
        p.run(0x2AA811, limit=5000)
    for off, value in ((0, 1), (1, 2), (0x0E, 0x81), (0x11, 64), (0x1E, 64), (0x27, 16),
                       (0x2B, 4), (0x2E, 0x3B), (0x69, 64)):
        p.put(D + off, value)
    for off, value in ((5, 6960), (8, 4831), (0x20, 0xA153), (0x31, 0x9609), (0x5C, 376), (0x5F, 0xFA80)):
        p.put(D + off, value, 2)
    for a, value in ((0x1E5D, 6832), (0x1E60, 4704), (0x09D6, 0x634B), (0x1E70, 6980), (0x1E7E, 4896)):
        p.put(a, value, 2)
    p.put(0x1FD1, 16)
    return p


def update(p, t, held):
    p.d = 0
    clear_queues(p)
    p.put(0x09CB, t)
    p.put(0x1F38, 0)
    p.put(0xA5, 0)
    # Already normalized actions. $CE73 saves integer X/Y before the
    # player, both object passes and the late terrain update at $08:C314.
    for offset, value in ((0x36, held >> 8), (0x37, held & 255)):
        p.put(D + offset + 4, value & ~p.byte(D + offset))
        p.put(D + offset, value)
    # Skip the camera and audio calls but keep the balanced $CF4C..4E return.
    hooks = dict.fromkeys((0x8457, 0x849D, 0xDDDC, 0xD228, 0xDEDC, 0xCF80), lambda c: None)
    p.run(0xCE73, limit=42000, hooks=hooks)
    return (p.word(D + 5) * 256 + p.byte(D + 4), p.word(D + 8) * 256 + p.byte(D + 7),
            signed(p.word(D + 26)), signed(p.word(D + 28)), p.byte(D + 2), p.byte(D + 3),
            p.byte(D + 43), p.word(D + 32), p.byte(D + 23))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the USA image")
class JumpClearance(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.room = passage()

    def test_first_solid_at_center_right_or_left_rejects_the_idle_request(self):
        for x in (6921, 6922, 6960, 7013, 7014):
            with self.subTest(x=x):
                p = deepcopy(self.room)
                p.put(D + 5, x, 2)
                update(p, 0, 0)
                update(p, 1, 0)
                sample = update(p, 2, 128)
                self.assertIn(0x08D5B5, p.trace)
                clear = x in (6921, 7014)
                self.assertEqual(clear, 0x08B9C8 in p.trace)
                self.assertEqual((x * 256, 4831 * 256, 0, 1363 if clear else 0, 6 if clear else 0,
                                  0 if clear else 2, 0 if clear else 4, 0xA153, 128), sample)

    def test_active_dash_keeps_moving_and_requires_a_new_jump_edge(self):
        for start, direction, vx in ((6960, 1, 885), (6959, 2, -885)):
            with self.subTest(vx=vx):
                p = deepcopy(self.room)
                p.put(D + 5, start, 2)
                if vx < 0:
                    p.put(D + 0x11, 0)
                    p.put(D + 0x69, 0)
                update(p, 0, 0)
                for t in range(1, 18 if vx > 0 else 13):
                    buttons = 0x8000 | direction | (128 if 4 <= t < 17 else 0)
                    sample = update(p, t, buttons)
                    self.assertEqual((start * 256 + t * vx, 4831 * 256, vx, 0, 20, 1, 4, 0xB045), sample[:8])
                    if t == 4:
                        self.assertIn(0x08D5B5, p.trace)
                        self.assertNotIn(0x08B9C8, p.trace)
                        self.assertEqual(56, sample[8])
                if vx > 0:
                    self.assertEqual((start * 256 + 17 * vx, 4831 * 256, 0, 1363, 6, 0, 0, 0xA153),
                                     update(p, 18, 0x8081)[:8])

    def test_first_release_with_and_without_the_retained_fall_speed(self):
        q = deepcopy(self.room)
        q.put(D + 5, 7014, 2)
        for t, mask in enumerate((0, 0x8001, 0x8001, 0x8081)):
            sample = update(q, t, mask)
        self.assertEqual((1797354, 1236736, 0, 1363, 6, 0, 0), sample[:7])
        for flags, vy, frame in ((0, -64, 25), (4, 1299, 27), (12, 1299, 27)):
            with self.subTest(flags=flags):
                p = deepcopy(q)
                p.put(D + 0x87, flags)
                x, y = sample[:2]
                for t in (4, 5):
                    x += 885
                    y -= vy
                    self.assertEqual((x, y, 885, vy, 8, 2, 0, 0xA153, frame), update(p, t, 0x8001))
                    self.assertEqual(flags & ~4, p.byte(D + 0x87))
                    if t == 4:
                        self.assertIn(0x089878, p.trace)
                        self.assertIn(0x0898BA if flags else 0x08BE74, p.trace)
                    vy -= 64

    def test_recovery_jump_without_steering_returns_to_stand_while_held(self):
        p = deepcopy(self.room)
        for t, mask in enumerate((0, 0x8001, 0, 0)):
            update(p, t, mask)
        x = 6960 * 256 + 885
        for t, expected in enumerate(((4834, 0, 1363, 6, 0, 8), (4834, 0, 1363, 8, 0, 0),
                                      (4831, 64, -64, 8, 2, 4), (4831, 64, -64, 10, 2, 4)), 4):
            y, fraction, vy, state, step, flags = expected
            self.assertEqual((x, y * 256 + fraction, 0, vy, state, step, flags), update(p, t, 128)[:7])
        for t in range(8, 16):
            sample = update(p, t, 128)
        self.assertEqual((x, 4831 * 256 + 64, 0, 0, 0, 2, 4), sample[:7])

    def test_recovery_jump_keeps_the_head_contact_then_dispatches_fall_and_walk(self):
        p = deepcopy(self.room)
        for t, mask in enumerate((0, 0x8001, 0, 0)):
            update(p, t, mask)
        x = 6960 * 256 + 885
        self.assertEqual((x, 4834 * 256, 0, 1363, 6, 0, 8, 0xA153, 182), update(p, 4, 0x8081))
        self.assertIn(0x089DC1, p.trace)
        self.assertNotIn(0x08D5B5, p.trace)
        self.assertEqual((x, 4834 * 256, 885, 1363, 8, 0, 0, 0xA153, 23), update(p, 5, 0x8081))
        self.assertEqual((x + 885, 4831 * 256 + 64, 885, -64, 8, 2, 4, 0xA153, 25), update(p, 6, 0x8081))
        self.assertEqual((x + 1261, 4831 * 256 + 64, 376, 0, 4, 2, 4, 0xA153, 3), update(p, 7, 0x8081))


if __name__ == "__main__":
    unittest.main()
