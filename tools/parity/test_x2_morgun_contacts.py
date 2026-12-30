"""B61. X2 USA Morgun body, player and buster checks on both approaches.

The incoming animation marker selects the body before movement. Use the
post-move integer point to place each candidate on a repeat of the visit.
The gas pipe can inspect the tail only after this pass publishes it.
"""

import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x2_beetron_contacts import SHOT, bullet
from test_x2_morgun_path import (
    PLAYER, Watch, approach, directory, fork, load_game, origin, place, pose, stage, start, visit,
)


# The seven distinct shapes are reached by fourteen packed low markers.
BODIES = ((-6, 2, 10, 11), (0, -2, 10, 10), (0, -1, 8, 10), (-8, 1, 7, 16),
          (15, -6, 16, 10), (0, 1, 16, 10), (8, 1, 9, 10))
ROWS = (0, 0, 1, 3, 3, 3, 3, 6, 6, 5, 0, 2, 6, 4)


def armed(p, record, x, y, slot=SHOT):
    """Move an actual published buster without changing its charge, flags or descriptor."""
    for i, value in enumerate(record):
        p.put(slot + i, value)
    p.put(slot + 5, x, 2)
    p.put(slot + 8, y, 2)


def moved(prefix, d, tick):
    control = fork(prefix)
    visit(control, tick, d)
    return origin(control, d)


def edges(dx, dy, rx, ry):
    for sign in (-1, 1):
        for outside in (0, 1):
            yield dx + sign * (rx + outside), dy, not outside
            yield dx, dy + sign * (ry + outside), not outside


def observe(p, d, tick):
    hits, rows, results, phases = [], [], [], []

    def watch(pc):
        if pc == 0x08D8A5:
            hits.append((p.x, p.y))
        elif pc == 0x08DAD4:
            rows.append((p.x, p.y, p.byte(0x06F3A4 + p.y)))
        elif pc == 0x02B996:
            results.append((p.a & 255, p.p & 0x82))
        elif pc in (0x02B98E, 0x02B992, 0x02B9A1):
            phases.append((pc, p.word(d + 32), p.byte(d + 59), p.byte(d + 15)))

    with patch.object(p, "trace", Watch(watch)):
        trace = visit(p, tick, d)
    return trace, hits, rows, results, phases


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class MorgunContacts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X2")
        cls.prefix = stage(image)
        cls.events = directory(image)
        cls.records = {(code, right): bullet(image, code, age, right)
                       for code, age in ((0, 0), (1, 0), (3, 6)) for right in (False, True)}
        cls.left, cls.actor = start(cls.prefix, cls.events[76])
        cls.wall = fork(cls.left)
        for tick in range(2, 37):
            visit(cls.wall, tick, cls.actor)

    def test_setup_and_first_publication_delay_then_simultaneous_contacts(self):
        for reverse in (False, True):
            prefix, d = approach(self.prefix, self.events[76], reverse=reverse)
            for tick in range(3):
                p = fork(prefix)
                x, y = origin(p, d)
                place(p, x, y)
                armed(p, self.records[0, not reverse], x, y)
                trace, hits, rows, results, phases = observe(p, d, tick)
                if tick < 2:
                    self.assertEqual((hits, rows, p.byte(0x09FF), p.byte(d + 39)), ([], [], 16, 1))
                    self.assertEqual(p.byte(d + 14), 0 if tick == 0 else 0x81)
                    self.assertEqual(phases, [] if tick == 0 else [
                        (0x02B98E, 0xC805, 0, 9), (0x02B992, 0xC805, 0, 9), (0x02B9A1, 0xC87D, 1, 9)])
                else:
                    self.assertEqual(hits[:2], [(0xC837, 0xA153), (0xC837, 0xB5DA)])
                    self.assertEqual(rows, [(SHOT, 0x124, 3)])
                    self.assertEqual(results, [(255, 128)])
                    self.assertEqual(phases, [(0x02B98E, 0xC837, 0, 10), (0x02B992, 0xC837, 0, 10)])
                    self.assertEqual((p.byte(0x09FF), p.byte(d + 39), p.byte(d + 1), p.byte(d + 59)),
                                     (0x8F, 0x80, 4, 0))
                    self.assertLess(trace.index(0x08D963), trace.index(0x08DAD4))
                    self.assertIn(0x02B9AD, trace)
                    self.assertNotIn(0x02BC85, trace)
                    self.assertIn(0x02BC05, visit(p, tick + 1, d))
                    self.assertEqual(p.byte(d), 0)
                visit(prefix, tick)

    def test_same_relative_position_detects_the_body_change(self):
        for reverse in (False, True):
            p, d = start(self.prefix, self.events[76], reverse=reverse)
            for tick in range(2, 39):
                cases = {2: (0xC837, 0xC882, True), 3: (0xC805, 0xC882, False),
                         37: (0xC805, 0xC85A, False), 38: (0xC80F, 0xC85A, True)}
                if tick in cases:
                    body, tail, contact = cases[tick]
                    x, y = moved(p, d, tick)
                    q = fork(p)
                    place(q, x + 16, y)
                    _, hits, _, _, phases = observe(q, d, tick)
                    self.assertEqual((hits, q.byte(0x09FF)), ([(body, 0xA153)], 0x8F if contact else 16))
                    self.assertEqual([r[1:3] for r in phases], [(body, 0), (body, 0), (tail, 1)])
                    q = fork(p)
                    armed(q, self.records[0, not reverse], x + 12, y)
                    _, hits, rows, _, _ = observe(q, d, tick)
                    self.assertIn((body, 0xB5DA), hits)
                    self.assertEqual(rows, [(SHOT, 0x124, 3)] if contact else [])
                visit(p, tick, d)

    def test_each_packed_marker_ordinary_player_edges_and_facing(self):
        for event in (70, 76):
            prefix, d = start(self.prefix, self.events[event])
            x, y = moved(prefix, d, 2)
            for selector, row in enumerate(ROWS):
                dx, dy, w, h = BODIES[row]
                if event == 70:
                    dx = -dx
                for ox, oy, contact in edges(dx, dy + 1, w + 6, h + 14):
                    with self.subTest(event=event, marker=selector, offset=(ox, oy)):
                        p = fork(prefix)
                        p.put(d + 15, selector)
                        place(p, x + ox, y + oy)
                        _, hits, _, _, _ = observe(p, d, 2)
                        self.assertEqual(hits, [(0xC805 + row * 10, 0xA153)])
                        self.assertEqual(p.byte(0x09FF), 0x8F if contact else 16)

    def test_wall_player_dash_and_tail_only_control(self):
        d = self.actor
        for desc, cy, radius in ((0xA153, 3, 25), (0xB045, -3, 19)):
            for dx, dy, contact in edges(-6, cy, 16, radius):
                p = fork(self.wall)
                place(p, 2649 + dx, 297 + dy)
                p.put(PLAYER + 32, desc, 2)
                _, hits, _, _, _ = observe(p, d, 37)
                self.assertEqual((hits, p.byte(0x09FF)), ([(0xC805, desc)], 0x8F if contact else 16))
        # The incoming tail is at (-32,+13) with radii 13,13. The body misses both candidates there.
        p = fork(self.wall)
        self.assertEqual((pose(p, d), p.word(d + 32)), ((20, 1, 65), 0xC855))
        place(p, 2617, 310)
        armed(p, self.records[0, True], 2617, 310)
        _, hits, rows, _, phases = observe(p, d, 37)
        self.assertEqual((hits, rows), ([(0xC805, 0xA153), (0xC805, 0xB5DA)], []))
        self.assertEqual((p.byte(0x09FF), p.byte(d + 39), phases[-1]), (16, 1, (0x02B9A1, 0xC85A, 1, 2)))

    def test_three_charges_at_both_horizontal_and_vertical_edges(self):
        d = self.actor
        for code, shape, damage, cx, cy, rx, ry in (
                (0, 0xB5DA, 3, 0, 0, 4, 4),
                (1, 0xB5DE, 5, 0, 5, 9, 9),
                (3, 0xB68C, 8, 9, 0, 24, 18)):
            for right in (False, True):
                for x, y, contact in edges(-6 + (cx if right else -cx), 2 - cy, 10 + rx, 11 + ry):
                    with self.subTest(code=code, right=right, offset=(x, y)):
                        p = fork(self.wall)
                        armed(p, self.records[code, right], 2649 + x, 297 + y)
                        _, hits, rows, results, _ = observe(p, d, 37)
                        self.assertIn((0xC805, shape), hits)
                        self.assertEqual(rows, [(SHOT, 0x124 + code, damage)] if contact else [])
                        self.assertEqual(results, [(255, 128)] if contact else [(0, 2)])
                        self.assertEqual((p.byte(d + 1), p.byte(d + 59)), (4, 0) if contact else (2, 1))

    def test_weapon_slot_priority_blocked_and_survivor_controls(self):
        d = self.actor
        record = self.records[0, True]
        for blocked in (False, True):
            p = fork(self.wall)
            armed(p, record, 2649, 297)
            armed(p, self.records[1, False], 2649, 297, SHOT + 8 * 64)
            p.put(SHOT + 0x30, int(blocked))
            _, _, rows, _, _ = observe(p, d, 37)
            self.assertEqual(rows, [(SHOT + 8 * 64, 0x125, 5)] if blocked else [(SHOT, 0x124, 3)])
        p = fork(self.wall)
        p.put(d + 39, 4)
        armed(p, record, 2649, 297)
        trace, _, _, results, _ = observe(p, d, 37)
        self.assertEqual(results, [(1, 0)])
        self.assertIn(0x02B99A, trace)
        self.assertEqual((p.byte(d + 39), p.byte(d + 1), p.byte(d + 59)), (0x81, 2, 1))
        exact = fork(self.wall)
        exact.put(d + 39, 3)
        armed(exact, record, 2649, 297)
        trace, _, _, results, _ = observe(exact, d, 37)
        self.assertEqual((results, exact.byte(d + 39), exact.byte(d + 59)), ([(255, 128)], 0x80, 0))
        self.assertIn(0x08DB07, trace)
        self.assertIn(0x08DB28, trace)
        for gate in (14, 48):
            p = fork(self.wall)
            p.put(d + gate, 0 if gate == 14 else 1)
            armed(p, record, 2649, 297)
            _, _, rows, results, _ = observe(p, d, 37)
            self.assertEqual((rows, results), ([], [(0, 2)]))


if __name__ == "__main__":
    unittest.main()
