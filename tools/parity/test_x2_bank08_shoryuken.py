"""X2 USA. The last Shoryuken hit, player hold and release during Violen's defeat."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_layouts import GAMES, pointer_rows
from native_probe import M, X
from test_x2_bank08_landing import signed
from test_x2_bank29_violen import PLAYER, room, tick
from test_x2_boss_victory import clear_queues


def encounter(image):
    p, d, _ = room(image, 9)
    row = pointer_rows(image, GAMES["X2"])[9]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0xCE41, limit=1400)
    for t in range(1, 167):
        tick(p, t)
    p.put(d + 0x27, 1)
    for off, value in ((0, 1), (1, 2), (2, 0x42), (3, 0), (14, 0x81), (0x11, 0x40), (0x1E, 64),
                       (0x27, 16), (0x2B, 4), (0x2E, 0x3B), (0x50, 0), (0x69, 64), (0x6E, 0),
                       (0xA3, 0), (0xA5, 0)):
        p.put(PLAYER + off, value)
    for off, value in ((5, p.word(d + 5) - 8), (8, 175), (0x20, 0xA153), (0x31, 0x9609),
                       (0x5C, 376), (0x5F, 0xFA80)):
        p.put(PLAYER + off, value, 2)
    p.put(0x1FD1, 16)
    p.put(0x1FD0, 15)
    return p, d


def visit(p, t):
    p.d = 0
    p.p |= M | X
    clear_queues(p)
    p.put(0x09CB, t)
    p.put(0x1F38, 0)
    p.put(0xA5, 0)
    # Keep the player, weapon, both object passes and late tile pass together.
    hooks = dict.fromkeys((0x8457, 0x849D, 0x8707, 0xDDDC, 0xD228, 0xDEDC, 0xCF80), lambda c: None)
    p.run(0xCE73, limit=62000, hooks=hooks)
    return (p.word(PLAYER + 2), p.word(PLAYER + 5), p.word(PLAYER + 8), signed(p.word(PLAYER + 26)),
            signed(p.word(PLAYER + 28)), p.byte(PLAYER + 23))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the USA image")
class ShoryukenDefeat(unittest.TestCase):
    def test_real_weapon_suspends_then_finishes_the_same_action_before_wait(self):
        p, d = encounter(load_game("X2"))
        checkpoints = {
            0: (0x0242, 2760, 175, 0, 0, 29),
            6: (0x0442, 2760, 175, 1633, 2227, 109),
            7: (0x0442, 2766, 166, 1559, 2163, 109),
            8: (0x0442, 2771, 158, 1485, 2099, 109),
            69: (0x0442, 2777, 150, 1411, 2035, 109),
            90: (0x0642, 2792, 41, 0, 691, 109),
            100: (0x0642, 2792, 34, 0, 51, 109),
            101: (0x0842, 2792, 35, 0, -13, 110),
            136: (0x0842, 2792, 175, 0, -1485, 110),
            137: (0x0A42, 2792, 175, 0, -1485, 111),
            142: (0x001E, 2792, 175, 0, -1485, 239),
        }
        for t in range(143):
            sample = visit(p, t)
            if t in checkpoints:
                self.assertEqual(checkpoints[t], sample, t)
            if t == 6:
                # $B489 writes $54, then $D0D0 samples the dry tile on the same visit.
                self.assertIn(0x08B489, p.trace)
                self.assertIn(0x08D0D0, p.trace)
                self.assertEqual(64, p.byte(PLAYER + 0x1E))
            if t == 7:
                self.assertIn(0x29A3D0, p.trace)
                self.assertEqual(0x80, p.byte(d + 0x27))
            if t == 8:
                self.assertIn(0x29A75A, p.trace)
                self.assertEqual(0x98, p.byte(PLAYER + 0xA3))
            if 9 <= t <= 68:
                self.assertEqual((0x18, *checkpoints[8][1:]), sample, t)
            if t == 68:
                self.assertIn(0x08DCDD, p.trace)
                self.assertEqual(0xC2, p.byte(PLAYER + 0xA3))
            if 69 <= t < 142:
                self.assertEqual(0x30, p.byte(PLAYER + 0xA5))
            if t == 137:
                self.assertEqual(0x81, p.byte(0x1F3F))


if __name__ == "__main__":
    unittest.main()
