"""X2 USA. Serges Tank requests action $1E after the moving support pass.

Only the hull's request, the fourth platform and the player's controller
run here. The entry positions exercise different jump phases from an
independent packaged-stage regression, not a recorded playthrough.
"""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_bank08_charge_switch import PLAYER, arm, empty_queues
from test_x2_boss_exceptions import BODY, actor_call, clear_queues

SUPPORT = 0x15A8


def approach(image, x, y, vx, vy, charged, grounded):
    p = arm(image, 0)
    p.put(0x1FD0, 0)
    p.put(0x1FD1, 32)
    for address in (0xA8, 0xAA, PLAYER + 0x36):
        p.put(address, 0x4000 if charged else 0, 2)
    for off, value in ((2, 0x18), (3, 0), (15, 0x82), (17, 0x72), (19, 4), (23, 0x1B), (39, 32),
                       (0x2B, 4 if grounded else 0), (0x5E, 4 if grounded else 0), (0x57, 92 if charged else 0),
                       (0x58, 6 if charged else 0), (0x5A, 2 if charged else 0), (0x5B, 2 if charged else 0),
                       (0x82, 2 if charged else 0), (0xA4, 0x1B), (0xA5, int(charged))):
        p.put(PLAYER + off, value)
    for off, value in ((5, 2460), (20, 0xA530), (26, vx), (28, -vy), (0x31, 0x9609)):
        p.put(PLAYER + off, value & 65535, 2)
    p.put(PLAYER + 7, y, 3)
    p.put(0x1E5D, 2687, 2)
    p.put(0x1E60, 256, 2)
    p.put(0x1FAD, 10)
    p.put(BODY, 1)
    p.put(BODY + 10, 0x61)
    actor_call(p, BODY, 0x03D114)
    for _ in range(130):
        clear_queues(p)
        actor_call(p, SUPPORT, 0xCFF1)
    p.put(PLAYER + 4, x, 3)
    p.put(0x1E5D, 2688, 2)
    clear_queues(p)
    actor_call(p, BODY)
    return p


def state(p):
    def q8(offset):
        return 256 * p.word(PLAYER + offset + 1) + p.byte(PLAYER + offset)

    return (q8(4), q8(7), p.word(PLAYER + 26), -p.word(PLAYER + 28) & 65535,
            p.byte(PLAYER + 2), p.byte(PLAYER + 3), p.byte(PLAYER + 23) & 127, p.byte(PLAYER + 0x57))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class SergesWait(unittest.TestCase):
    def test_camera_equality_posts_air_or_ground_wait_before_the_next_support_visit(self):
        image = load_game("X2")
        for x, y, vx, vy, charged, landing in ((721611, 88110, 376, 1024, True, 13),
                                               (722574, 80148, 885, -467, False, 21),
                                               (721419, 80060, 376, 384, True, 21),
                                               (2818 * 256, 361 * 256, 376, 0, True, 0)):
            p = approach(image, x, y, vx, vy, charged, landing == 0)
            self.assertIn(0x03D25A, p.trace)
            self.assertIn(0x08DCDD, p.trace)
            self.assertEqual((0x9E, 0x80), (p.byte(0x0A7B), p.byte(0x0A46)))
            self.assertEqual((x, y, vx, vy & 65535), state(p)[:4])
            self.assertEqual((2816, 384), (p.word(SUPPORT + 5), p.word(SUPPORT + 8)))
            expected, speed = y, 0
            for visit in range(1, 26):
                with self.subTest(y=y, visit=visit):
                    p.d = 0
                    p.p |= M | X
                    empty_queues(p)
                    p.run(0x089428, limit=16000)
                    self.assertIn(0x08A73E, p.trace)
                    self.assertEqual(1 < visit <= landing, 0x08C61A in p.trace)
                    clear_queues(p)
                    actor_call(p, SUPPORT, 0xCFF1)
                    self.assertIn(0x02E0E5, p.trace)
                    if 1 < visit <= landing:
                        speed += 64
                        expected += speed
                    if visit >= landing:
                        # $08:CC7F lifts by at most two whole pixels per
                        # support pass. Fast falls need the first idle pass.
                        expected = max(361, (expected >> 8) - 2) * 256 + (expected & 255)
                    air = visit <= landing
                    self.assertEqual((x, expected, 0 if landing else vx, speed, 0x1E, 2 if air else 4,
                                      0x1B if air else 0, 92 if charged else 0), state(p))
                    self.assertEqual(visit >= landing, bool(p.byte(0x0A04) & 4))


if __name__ == "__main__":
    unittest.main()
