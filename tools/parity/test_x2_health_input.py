"""B99. Apply raw controller changes during ordinary X2 health recovery and on either side of release."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_health_stance import PLAYER, RIGHT, SHOT, actor, fields, supported

DASH, JUMP, LEFT = 0x0080, 0x8000, 0x0200


def advance(p, raw):
    for a in (0x09D3, 0xA4, 0x1F38, *range(0xE8, 0xEE)):
        p.put(a, 0)
    p.put(0xA8, raw, 2)
    p.run(0x0098EE, stop=(0x009902,), limit=30000)
    if (p.d, p.db, p.m, p.ix, p.s, p.pc) != (0, 6, 8, 8, 0x1FF, 0x009902):
        raise ValueError("Expected the return from the actor pass")
    if p.word(PLAYER+0x36) != raw or 0x00E52E not in p.trace:
        raise ValueError("Expected a controller visit with the default bindings")


def contact(image, dash=False):
    p = actor(supported(image, 1), 98)
    # Default mapping and the ordinary Buster's active-shot limit.
    for n, mask in enumerate((64, 128, 32, 8, 4, 1)):
        p.put(0x7EFFC0+n, mask)
    p.d = PLAYER
    p.run(0x08BF7D, stop=(0x08BF86,))
    p.d = 0
    if p.byte(PLAYER+0x67) != 3:
        raise ValueError("Expected three available Buster slots")
    for _ in range(6 if dash else 17):
        advance(p, RIGHT | (DASH if dash else 0))
    if 0x08DC64 not in p.trace:
        raise ValueError("Expected pickup on the last visit")
    return p


def point(p):
    return tuple(256*p.word(PLAYER+j+1)+p.byte(PLAYER+j) for j in (4, 7))


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the pinned X2 image")
class HealthButtons(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X2")
        cls.walk = contact(image)
        cls.dash = contact(image, True)

    def visits(self, raw, change, dash=False):
        p = deepcopy(self.dash if dash else self.walk)
        old = RIGHT | (DASH if dash else 0)
        start = point(p)
        for t in range(1, 13):
            advance(p, raw if t >= change else old)
            self.assertEqual(p.word(PLAYER+0x3A), raw & ~old if t == change else 0)
            if t <= 9:
                self.assertIn(0x08A734, p.trace)
                self.assertEqual(point(p), start)
                self.assertEqual(fields(p, 2, 3, 0x17, 0x13), (0x18, 0, 0xB8 if dash else 7, 2))
            if t == 9:
                self.assertIn(0x08DC9C, p.trace)
                self.assertEqual(p.byte(PLAYER+0xA3), 0x94 if dash else 0x84)
            if t == 10:
                self.assertIn(0x08962B, p.trace)
            x, y = point(p)
            yield p, t, x-start[0], y-start[1]

    def test_dash_edge_hits_the_old_state_gate_on_first_free_visit(self):
        for change in (3, 9, 10, 11):
            for p, t, dx, dy in self.visits(RIGHT | DASH, change):
                if t < 10:
                    continue
                accepted = change == 11 and t >= 11
                self.assertEqual((dx, dy), (376+(t-10)*885 if accepted else 376*(t-9), 0))
                self.assertEqual(fields(p, 2, 3), (0x14, 1) if accepted else (4, 2))
                if t == change == 10:
                    gate = (0x08BB92, 0x08BBB8, 0x08BB49, 0x08BB59, 0x08BB65,
                            0x08BB76, 0x089611, 0x08962B, 0x0897B1)
                    self.assertEqual(tuple(pc for pc in p.trace if pc in gate), gate)
                    self.assertNotIn(0x08BA64, p.trace)
                if t == change == 11:
                    self.assertIn(0x08BB5C, p.trace)
                    self.assertIn(0x08BA64, p.trace)
                    self.assertIn(0x089C70, p.trace)
                if t == 11:
                    self.assertEqual(fields(p, 0x17, 0x13), (0x36, 1) if accepted else (8, 2))

    def test_jump_and_shot_edges_reach_the_restored_walking_handler(self):
        for button in (JUMP, SHOT):
            for change in (3, 9, 10, 11):
                for p, t, dx, dy in self.visits(RIGHT | button, change):
                    if t < 10:
                        continue
                    accepted = 10 <= change <= t
                    age = t-change
                    self.assertEqual(dx, 376*(t-9))
                    if button == JUMP:
                        self.assertEqual(p.byte(PLAYER+2), 6 if accepted else 4)
                        self.assertEqual(dy, (-1299, -2534, -3705)[age] if accepted else 0)
                        if t == change:
                            self.assertLess(p.trace.index(0x0897DB), p.trace.index(0x089827))
                    else:
                        self.assertEqual(dy, 0)
                        self.assertEqual(p.byte(PLAYER+0x35), int(accepted))
                        self.assertEqual(0x08B6E7 in p.trace, t == change)
                        self.assertEqual(p.byte(PLAYER+0x57), max(0, t-max(10, change)))
                        self.assertEqual(p.byte(PLAYER+0x58), 2 if t >= change else 0)
                        if t == 11:
                            self.assertEqual(fields(p, 0x17, 0x13), (0x12, 3) if accepted else (8, 2))
                        if t == change == 10:
                            self.assertLess(p.trace.index(0x08962B), p.trace.index(0x0897D8))
                            self.assertEqual(fields(p, 0x17, 0x13, 0x50), (0x11, 1, 15))

    def test_direction_is_level_sensitive_and_dash_release_precedes_motion(self):
        for raw in (0, LEFT):
            for p, t, dx, dy in self.visits(raw, 3):
                if t >= 10:
                    self.assertEqual((dx, dy), (-376*(t-9) if raw else 0, 0))
                if t == 10:
                    self.assertEqual(fields(p, 2, 3, 0x17, 0x13), (4, 2, 7, 1) if raw else (0, 0, 7, 2))
        for raw in (RIGHT, LEFT):
            for p, t, dx, dy in self.visits(raw, 3, True):
                if t < 10:
                    continue
                self.assertEqual((dx, dy), ((376 if raw == RIGHT else -376) if t == 12 else 0, 0))
                self.assertEqual(fields(p, 2, 3, 0x17, 0x13),
                                 ((0x20, 0, 0xB8, 2), (4, 0, 0x36, 2), (4, 2, 3, 1))[t-10])


if __name__ == "__main__":
    unittest.main()
