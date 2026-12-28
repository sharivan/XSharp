"""X2 USA $07:934F and the linked type 3 / small actor passes."""

import hashlib
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x2_boss_exceptions import BODY, SHOT, TARGET, SMALL, cf0_visit, launch, load_game


def opening(image):
    # One input held constant throughout, with no incoming weapons.
    p = launch(image, 7270, 1150, camera_x=7168, camera_y=1000)
    p.put(SHOT, 0)
    p.d = BODY
    p.put(BODY, 1)
    p.put(BODY + 10, 14)
    p.put(0x09DD, 7220, 2)
    p.put(0x09E0, 1200, 2)
    p.put(0x1F18, 10)
    p.put(0x1F1A, 5)
    p.run(0x07937B)
    return p


def observations(image, seed=0, length=830):
    p = opening(image)
    p.put(0x09D6, seed, 2)
    for tick in range(length):
        cf0_visit(p, tick)
        if tick < 34:
            continue
        # The vector at $7F:BE00 follows F, D, C, B, A allocation order.
        def xy(d):
            return [p.word(d + i + 1) * 256 + p.byte(d + i) for i in (4, 7)]

        def speed(i):
            return (p.word(BODY + i) + 32768) % 65536 - 32768

        row = [tick, *xy(BODY), speed(26), speed(28), p.byte(BODY + 2),
               p.byte(BODY + 3), p.byte(BODY + 39) & 127, p.byte(0x1F53), p.byte(0x1F5B),
               p.word(TARGET + 5), p.word(TARGET + 8), p.byte(TARGET + 23) & 127,
               p.byte(SMALL + 2 * 32 + 23) & 127 if p.byte(SMALL + 2 * 32 + 1) == 2 else 0]
        for i in (*range(16, 20), *range(12, 16), *range(7, 12), *range(2, 7), 0, 1):
            d = p.word(0x7FBE00 + i * 2)
            row.extend([*xy(d), p.byte(d + 23) & 127, p.byte(d + 17), p.byte(d + 18), p.byte(d + 25)])
        yield row


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class MechaniloidTests(unittest.TestCase):
    def test_hatch_load_selects_mode_two_and_holds_the_owner_until_the_transfer_finishes(self):
        p = launch(load_game("X2"), 7270, 1150, camera_x=7168, camera_y=767)
        p.put(SHOT, 0)
        p.d = BODY
        for a, v in ((BODY, 1), (BODY + 10, 14), (0x1F39, 0), (0x1FAD, 0),
                     (0x1F18, 9), (0x1F1A, 4), (0xCF, 9)):
            p.put(a, v)
        p.put(0x09DD, 7304, 2)
        p.put(0x09E0, 811, 2)
        p.run(0x07934F, stop={0xB1A8})
        self.assertEqual((2, 10, 5, 2, 0x30, 0x101, 0xAD38),
                         (p.byte(BODY + 1), p.byte(0x1F18), p.byte(0x1F1A), p.byte(0xCF),
                          p.byte(0x0A7A) & 0x30, p.word(0x40), p.word(0x42)))
        # Isolate the gate. The active loader span is a separate observation
        # in x2-mechaniloid.md, not a measurement of decompression here.
        for busy in (1, 2, 0x80, 0xFF):
            p.put(0x40, busy)
            p.run(0x07937B)
            self.assertEqual((2, 0, 0), (p.byte(BODY + 1), p.word(BODY + 5), p.byte(BODY + 51)))
        p.put(0x40, 0)
        p.run(0x07937B)
        self.assertEqual((4, 7424, 688, 33), (p.byte(BODY + 1), p.word(BODY + 5),
                                              p.word(BODY + 8), p.byte(BODY + 51)))

    def test_owner_roles_and_effect_slots_for_each_visit_through_the_first_punch(self):
        states = list(observations(load_game("X2")))
        self.assertEqual(len(states), 796)
        self.assertTrue(all(len(row) == 134 for row in states))
        self.assertEqual([(row[0], row[7]) for row in states if row[0] in (277, 278, 339, 340)],
                         [(277, 0), (278, 1), (339, 31), (340, 32)])
        self.assertEqual([row[0] for row in states if row[5] == 4 and row[6] == 0], [342])
        trace = "".join(" ".join(map(str, row)) + "\n" for row in states)
        self.assertEqual(hashlib.sha256(trace.encode("ascii")).hexdigest().upper(),
                         "4DB59D94FFE9C875263183D30E1C8A07F10C8F2BCEC671BF7429C8438881537A")

    def test_jump_then_short_jump_use_the_signed_player_distance_and_landing_programs(self):
        states = list(observations(load_game("X2"), seed=1, length=1090))
        self.assertEqual([r[0] for r in states if r[5:7] == [14, 0]], [695, 867, 1039])
        self.assertEqual([r[0] for r in states if r[5:7] == [2, 0]], [34, 745, 917, 1089])
        trace = "".join(" ".join(map(str, row)) + "\n" for row in states)
        self.assertEqual(hashlib.sha256(trace.encode("ascii")).hexdigest().upper(),
                         "D9DD9C31383B90A38423F45EA9B9F5A27F63E67E70D3D7CA3CE70D3ADA28D6C9")


if __name__ == "__main__":
    unittest.main()
