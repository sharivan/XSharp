"""B99. Ordinary X2 health pickups through the first two resumed player visits."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import C, N, V, Probe
from test_x2_bank01_pickups import ITEM, flat, step
from test_x2_bank08_spikes import prepare

PLAYER = 0x09D8
RIGHT = 0x0100
SHOT = 0x4000


def supported(image, size):
    """Drop a real health slot on a synthetic flat floor. A player arrives later."""
    p = flat(image, 2, size)
    for _ in range(48):
        step(p)
    p.d = 0
    if (p.byte(ITEM), p.byte(ITEM+2), p.word(ITEM+5)) != (1, 4, 128):
        raise ValueError("Expected an active supported health drop")
    return p


def actor(base, x, y=111, hp=8):
    p = deepcopy(base)
    prepare(p, x, y, x, y, 0, False)
    for a, v in ((0x1F18, 9), (0x09D8, 1), (0x09D9, 2), (0x09E6, 1), (0x09E9, 64),
                 (0x09F6, 64), (0x09FF, hp), (0x0A03, 4 if y == 111 else 0), (0x0A41, 64)):
        p.put(a, v)
    p.put(0x09D6, 0x0D37, 2)
    return p


def visit(p, held):
    # Supply the mapped held and fresh buttons. Clear asynchronous queue cursors.
    for a in (0x09D3, 0xA4, 0x1F38, *range(0xE8, 0xEE)):
        p.put(a, 0)
    p.put(PLAYER+0x3A, held & ~p.word(PLAYER+0x36), 2)
    p.put(PLAYER+0x36, held, 2)
    p.run(0x00CE73, limit=20000)
    if (p.d, p.db, p.m, p.ix, p.s) != (0, 6, 8, 8, 0x1FF):
        raise ValueError("Unbalanced object pass")


def fields(p, *offsets):
    return tuple(p.byte(PLAYER+i) for i in offsets)


def pose(p):
    # Script index, time, pointer, raw image and last submitted image index.
    return fields(p, 0x0F, 0x13, 0x14, 0x15, 0x16, 0x17, 0xA4)


def body(p):
    return (pose(p), fields(p, 4, 5, 6, 7, 8, 9, 0x1A, 0x1B, 0x1C, 0x1D, 0x52))


def walk(base, large=False, hp=8, charge=False):
    """Stop one movement before contact, with the second pose-7 tick due."""
    p = actor(base, 96 if large else 98, hp=hp)
    pad = RIGHT
    if charge:
        pad |= SHOT
        p.put(PLAYER+0x36, SHOT, 2)
        for offset, value in ((0x57, 30), (0x58, 4), (0x5A, 1), (0x5B, 1)):
            p.put(PLAYER+offset, value)
    for _ in range(16):
        visit(p, pad)
        if 0x08DC64 in p.trace:
            raise ValueError("Premature pickup")
    return p


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the pinned X2 image")
class HealthStance(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.small = supported(cls.image, 1)
        cls.large = supported(cls.image, 0)

    def test_walk_holds_until_release_and_consumes_the_next_ordinary_script_tick(self):
        for large, hp, n in ((False, 15, 1), (False, 8, 2), (True, 8, 8)):
            with self.subTest(large=large, hp=hp):
                p = walk(self.large if large else self.small, large, hp)
                free = deepcopy(p)
                free.put(ITEM, 0)
                visit(free, RIGHT)
                visit(p, RIGHT)
                order = (0x089428, 0x0897B1, 0x08C673, 0x01D59A, 0x01D5EE, 0x08DC64)
                self.assertEqual(tuple(pc for pc in p.trace if pc in order), order)
                self.assertEqual((p.word(PLAYER+5), p.byte(PLAYER+4), p.word(PLAYER+8)),
                                 (116 if large else 118, 40, 111))
                self.assertEqual(fields(p, 2, 3, 0x6A, 0xA6, 0xA3, 0x6E), (4, 2, 4, 2, 0x98, 1))
                self.assertEqual(pose(p), (4, 2, 3, 0xA5, 0, 7, 7))
                held = body(p)
                self.assertEqual(held, body(free))
                budget = 8 if large else 2
                for t in range(4*n+2):
                    if t:
                        visit(p, RIGHT)
                        self.assertIn(0x08A734, p.trace)
                        self.assertNotIn(0x08C624, p.trace)
                        self.assertNotIn(0x08C673, p.trace)
                        self.assertEqual(fields(p, 2, 3), (0x18, 0))
                        self.assertEqual(body(p), held)
                    release = t == 4*n+1
                    self.assertEqual(0x01D64D in p.trace, t > 0 and t % 4 == 0)
                    self.assertEqual(0x08DC9C in p.trace, release)
                    self.assertEqual(0x08C314 in p.trace, release)
                    self.assertEqual(p.byte(0x09FF), hp+t//4 | (128 if t >= 4 else 0))
                    self.assertEqual(p.byte(ITEM+0x27), budget-t//4)
                    self.assertEqual(p.byte(ITEM+0x26), 4 if release else 4-t%4)
                    self.assertEqual(p.byte(ITEM+3), 4 if t >= 4*n else 2)
                    self.assertEqual(p.byte(ITEM+1), 4 if release else 2)
                    self.assertEqual(p.byte(ITEM), 1 if release else 0x81)
                    self.assertEqual(p.byte(ITEM+14) >> 7, int(t == 0))
                    self.assertEqual(p.byte(0x1F24), 0)
                    self.assertEqual([p.byte(a) for a in range(0x1F25, 0x1F2C)], [int(not release)]*7)
                    self.assertEqual(p.byte(0x1F4F), 0 if release else 127)
                self.assertEqual(fields(p, 0xA3, 0xA5, 0xA6, 0x6E), (0x84, 0x80, 2, 0))
                for image, time in ((7, 1), (8, 2)):
                    visit(p, RIGHT)
                    visit(free, RIGHT)
                    self.assertEqual(0x08962B in p.trace, image == 7)
                    self.assertEqual(fields(p, 2, 3, 0x17, 0x13, 0xA3, 0xA5), (4, 2, image, time, 0, 0))
                    self.assertEqual(body(p), body(free))
                    self.assertEqual(p.byte(ITEM), 0)

    def test_idle_startup_dash_jump_request_and_fall_keep_the_outgoing_cell(self):
        for x, y, pad, warm, contact, resumed in (
                (126, 111, 0, 0, (0, 2, 0x80, 80), (0, 2, 0x80, 79)),
                (116, 111, RIGHT, 2, (2, 2, 0x51, 6), (2, 2, 0x51, 5)),
                (98, 111, 0x0180, 5, (0x14, 1, 0xB8, 2), (0x14, 1, 0xB8, 1)),
                (126, 111, 0x8100, 0, (6, 0, 0x31, 5), (6, 2, 0x17, 3)),
                (126, 90, 0, 11, (8, 2, 0x1B, 1), (8, 2, 0x9B, 4))):
            with self.subTest(state=contact[:2]):
                p = actor(self.small, x, y)
                for _ in range(warm):
                    visit(p, pad)
                    self.assertNotIn(0x08DC64, p.trace)
                visit(p, pad)
                self.assertIn(0x08DC64, p.trace)
                self.assertEqual(fields(p, 2, 3, 0x17, 0x13), contact)
                self.assertEqual(fields(p, 0x6A, 0xA6), contact[:2])
                held = body(p)
                for t in range(1, 10):
                    visit(p, pad)
                    self.assertEqual(body(p), held)
                    self.assertEqual(fields(p, 2, 3), (0x18, 0))
                    self.assertEqual(0x08DC9C in p.trace, t == 9)
                visit(p, pad)
                self.assertIn(0x08962B, p.trace)
                self.assertEqual(fields(p, 2, 3, 0x17, 0x13), resumed)
                if contact[0] == 0x14:
                    self.assertEqual((held[1][-1], p.byte(PLAYER+0x52)), (26, 25))

    def test_charge_display_timer_runs_while_charge_count_and_walk_stay_put(self):
        p = walk(self.small, charge=True)
        for t in range(11):
            visit(p, RIGHT | SHOT)
            self.assertEqual(fields(p, 0x57, 0x58, 0x5A, 0x5B, 0x82),
                             (47 + int(t == 10), 4, 2-t%2, 1, 2 if t%4 < 2 else 0))
            self.assertEqual(fields(p, 0x17, 0x13), (7, 1 if t == 10 else 2))
            self.assertIn(0x08BE18, p.trace)
            self.assertEqual(0x08BE30 in p.trace, t%4 == 0)
            self.assertEqual(0x08BE46 in p.trace, t%4 == 2)
            self.assertEqual(0x08BC08 in p.trace, t in (0, 10))
            if 0 < t < 10:
                self.assertLess(p.trace.index(0x08BE18), p.trace.index(0x08BC04))
                self.assertLess(p.trace.index(0x08BC04), p.trace.index(0x08A734))

    def test_full_hp_without_storage_uses_neither_hold_nor_recovery(self):
        for base in (self.small, self.large):
            p = actor(base, 126, hp=16)
            visit(p, 0)
            self.assertIn(0x01D59A, p.trace)
            self.assertNotIn(0x01D5EE, p.trace)
            self.assertNotIn(0x08DC64, p.trace)
            self.assertEqual(fields(p, 0x27, 0x6E, 0xA3), (16, 0, 0))
            self.assertEqual((p.byte(ITEM+1), p.byte(0x1F2B)), (4, 0))
            visit(p, 0)
            self.assertEqual((p.byte(ITEM), p.byte(PLAYER+0x13)), (0, 79))

    def test_pending_action_wins_and_repeated_hold_does_not_overwrite_saved_step(self):
        for width in (8, 16):
            self.check_save_release(width)

    def check_save_release(self, width):
        for action, pending, saved, queued, step_value in (
                (4, 0, 4, 0x98, 2), (4, 0x88, 0x88, 0x98, 0), (0x18, 0x84, 0x14, 4, 1)):
            p = Probe(self.image, d=ITEM, db=6, m=width, ix=width, p=N | V | C)
            for a, v in ((2, action), (3, 2), (0xA3, pending), (0x6A, 0x14), (0xA6, 1),
                         (0xA5, 0x85), (0x6E, int(action == 0x18))):
                p.put(PLAYER+a, v)
            state = p.p
            p.run(0x08DC64)
            self.assertEqual((p.d, p.p, p.db, p.s), (ITEM, state, 6, 0x1FF))
            self.assertEqual(fields(p, 0x6A, 0xA6, 0x6E, 0xA3, 0xA5),
                             (saved, step_value, 1, queued, 0x85 if action == 0x18 else 5))
            p.run(0x08DC9C)
            self.assertEqual((p.d, p.p, p.db, p.s), (ITEM, state, 6, 0x1FF))
            self.assertEqual(fields(p, 0xA3, 0xA5, 0xA6, 0x6E), (saved | 128, 0x85, step_value, 0))


if __name__ == "__main__":
    unittest.main()
