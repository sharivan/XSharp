"""B61. X2 USA Morgun camera admission and ground response in stage 04.

Use the stage foreground and event readers. Hold the camera and player
after crossing a column. Visits count from zero, the actor setup pass.
No player simulation, interrupts or display transfers are assumed.
"""

from collections import namedtuple
import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_placements as placements
from test_x2_beetron_walls import (
    PLAYER, Watch, clear, clear_queues, fork, load_game, origin, place, stage,
)


ACTORS = tuple(range(0x0D18, 0x10D8, 64))
SHOTS = tuple(range(0x1318, 0x1518, 64))
PathCase = namedtuple("PathCase", "event x y facing look side stop_x stop_y")
PATHS = (
    PathCase(70, 2626, 601, 64, 53, 55, 2742, 662),
    PathCase(71, 2642, 720, 64, 48, 59, 2774, 782),
    PathCase(76, 2672, 264, 0, 2, 21, 2649, 297),
    PathCase(79, 2678, 408, 0, 21, 32, 2633, 454),
    PathCase(86, 2712, 896, 0, 42, 49, 2617, 955),
    PathCase(87, 2690, 1068, 0, 27, 37, 2633, 1119),
)


def directory(image):
    return placements.decode_directory(image, placements.DIRECTORIES["X2"])[4][2]


def approach(prefix, event, *, reverse=False, seed=0x0D37):
    """Use a one-pixel horizontal camera crossing with the actual column and record positions."""
    p = fork(prefix)
    column = event.column << 5
    x, y = (column + 31 if reverse else column - 256), event.y - 112
    previous = x + (1 if reverse else -1)
    for at, value in ((0x1E7A, previous), (0x1E5D, x), (0x1E7C, y), (0x1E60, y)):
        p.put(at, value, 2)
    p.run(0x00DC50, limit=10000)
    if (0x00DC70 if reverse else 0x00DC86) not in p.trace:
        raise AssertionError("Missed the selected camera edge")
    d = next(slot for slot in ACTORS if p.byte(slot) and origin(p, slot) == (event.x, event.y))
    if (p.byte(d + 10), p.byte(d + 11)) != (0x1F, event.parameter):
        raise AssertionError("Missed type 3 ID $1F")
    x, y = event.x + (80 if reverse else -80), event.y - 50
    place(p, x, y)
    p.put(0x09E9, 0 if reverse else 64)
    for at, value in ((0x1E5D, event.x - 128), (0x1E60, event.y - 112),
                      (0x09FA, x), (0x09FC, y), (0x09D6, seed)):
        p.put(at, value, 2)
    return p, d


def visit(p, tick, slot=None):
    """Advance all early actors and small slots or dispatch one actor with its previous-position copy."""
    clear(p, tick)
    clear_queues(p)
    if slot is not None:
        p.d = slot
        p.run(0x00D211, limit=20000)
        return p.trace[:]
    p.d = 0
    p.run(0x00CEAB, stop={0x00CF10}, limit=50000)
    trace = p.trace[:]
    p.d = 0
    p.run(0x00D008, limit=50000)
    return trace + p.trace


def start(prefix, event, **kwargs):
    p, d = approach(prefix, event, **kwargs)
    for tick in (0, 1):
        visit(p, tick)
    return p, d


def phase(p, d):
    return p.byte(d + 2), p.byte(d + 3)


def facing(p, d):
    return p.byte(d + 17) & 64


def pose(p, d):
    return p.byte(d + 23) & 127, p.byte(d + 19), p.byte(d + 15)


def point(p, d):
    return p.word(d + 5) * 256 + p.byte(d + 4), p.word(d + 8) * 256 + p.byte(d + 7)


def signed(word):
    return (word ^ 32768) - 32768


def speed(p, d):
    return signed(p.word(d + 26)), signed(p.word(d + 28))


def displacement(sign, steps):
    return sign * (128 * steps + 8 * steps * (steps + 1)), 512 * steps - 4 * steps * (steps + 1)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class MorgunPath(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X2")
        cls.prefix = stage(image)
        cls.events = directory(image)

    def test_six_markers_from_both_sides_and_separate_setup_visit(self):
        self.assertEqual([(e.index, e.x, e.y, e.parameter) for e in self.events if (e.kind, e.selector) == (3, 0x1F)],
                         [path[:4] for path in PATHS])
        for path in PATHS:
            for reverse in (False, True):
                with self.subTest(event=path.event, reverse=reverse):
                    p, d = approach(self.prefix, self.events[path.event], reverse=reverse)
                    self.assertEqual(origin(p, PLAYER), (path.x + (80 if reverse else -80), path.y - 50))
                    if path.event == 76:
                        self.assertEqual([(p.byte(a + 10), origin(p, a)) for a in ACTORS if p.byte(a)],
                                         [(0x1F, (2672, 264)), (0x30, (2662, 295)), (0x30, (2666, 343))])
                    trace = visit(p, 0)
                    self.assertIn(0x02B952, trace)
                    self.assertNotIn(0x02BC0F, trace)
                    self.assertEqual((phase(p, d), speed(p, d), pose(p, d), p.word(d + 32)),
                                     ((0, 0), (0, 0), (0, 0, 0), 0))
                    self.assertEqual((facing(p, d), p.byte(d + 51) & 64), (path.facing, path.facing))
                    self.assertEqual((p.byte(d + 38), p.byte(d + 39), p.byte(d + 40)), (1, 1, 3))
                    trace = visit(p, 1)
                    self.assertIn(0x02BC0F, trace)
                    sign = 1 if path.facing else -1
                    self.assertEqual((phase(p, d), speed(p, d), pose(p, d), p.byte(d + 54)),
                                     ((2, 0), (sign * 128, -512), (0, 3, 9), 0))
                    self.assertEqual((origin(p, d), p.word(d + 32)), ((path.x, path.y), 0xC87D))
                    visit(p, 2, d)
                    self.assertEqual((speed(p, d), p.byte(d + 4), p.byte(d + 7)),
                                     ((sign * 144, -504), 144 if sign > 0 else 112, 248))

    def test_look_ahead_first_sweep_wall_and_return_for_each_marker(self):
        for path in PATHS:
            p, d = start(self.prefix, self.events[path.event])
            sign = 1 if path.facing else -1
            for tick in range(2, path.side + 1):
                with self.subTest(event=path.event, tick=tick):
                    material, raw = [], []

                    def watch(pc):
                        if pc == 0x02B9F8:
                            material.append((p.byte(d + 41), p.byte(d + 42), p.a & 255))
                        elif pc == 0x02BA10:
                            raw.append(point(p, d))

                    with patch.object(p, "trace", Watch(watch)):
                        trace = visit(p, tick, d)
                    dx, dy = displacement(sign, tick - 1)
                    expected = path.x * 256 + dx, path.y * 256 + dy
                    self.assertEqual((p.word(d + 34), p.word(d + 36)),
                                     (path.x, path.y) if tick == 2 else previous)
                    self.assertEqual(speed(p, d), (sign * (128 + 16 * (tick - 1)), -512 + 8 * (tick - 1)))
                    self.assertEqual(0x08CD5E in trace, tick > path.look)
                    if tick <= path.look:
                        self.assertEqual(len(material), 1)
                        self.assertEqual(material[0][:2], ((sign * 32) & 255, 24))
                        self.assertEqual(material[0][2] == 0x3B, tick == path.look)
                    else:
                        self.assertEqual((material, raw), ([], [expected]))
                    if tick < path.side:
                        self.assertEqual(point(p, d), expected)
                        self.assertEqual(phase(p, d), (2, 0 if tick < path.look else 2))
                    else:
                        self.assertEqual((phase(p, d), origin(p, d), p.byte(d + 43)),
                                         ((2, 4), (path.stop_x, path.stop_y), 1 if sign > 0 else 2))
                        self.assertEqual((p.byte(d + 4), p.byte(d + 7)), (expected[0] & 255, expected[1] & 255))
                    previous = origin(p, d)

            anchor = point(p, d)
            for wait in range(1, 17):
                visit(p, path.side + wait, d)
                self.assertEqual(point(p, d), anchor)
                self.assertEqual((phase(p, d), p.byte(d + 15) & 64),
                                 ((2, 4), 64) if wait < 16 else ((2, 6), 0))
            self.assertEqual(speed(p, d), (-sign * 128, -512))
            for age in range(1, 11):
                trace = visit(p, path.side + 16 + age, d)
                self.assertNotIn(0x08CD5E, trace)
                self.assertNotIn(0x08CB5C, trace)
                dx, dy = displacement(-sign, age)
                self.assertEqual(point(p, d), (anchor[0] + dx, anchor[1] + dy))
                self.assertEqual(speed(p, d), (-sign * (128 + age * 16), -512 + age * 8))
                self.assertEqual(0x02BA65 in trace, age == 10)
            self.assertEqual((phase(p, d), facing(p, d), p.byte(d + 51) & 64),
                             ((2, 0), path.facing ^ 64, path.facing))
            control = fork(p)
            control.put(d + 51, control.byte(d + 51) & ~64)
            values = []

            def restored(pc):
                if pc in (0x02B984, 0x02B986):
                    values.append(facing(p, d))

            with patch.object(p, "trace", Watch(restored)):
                visit(p, path.side + 27, d)
            visit(control, path.side + 27, d)
            self.assertEqual(values, [path.facing ^ 64, 64])
            self.assertEqual(speed(p, d), (16 - sign * 288, -424))
            self.assertEqual(speed(control, d), (-sign * 304, -424))
            self.assertEqual(point(p, d)[0] - point(control, d)[0], 32 if path.facing else 0)
            if path.event == 71:
                self.assertEqual((phase(p, d), phase(control, d)), ((2, 2), (2, 0)))

    def test_two_vents_both_edges_complete_passes_and_animation(self):
        for reverse in (False, True):
            p, d = start(self.prefix, self.events[76], reverse=reverse)
            transitions, ignitions = [], []
            last = pose(p, d)[0]
            for tick in range(2, 88):
                def watch(pc):
                    if pc == 0x02CB9D:
                        ignitions.append((tick, p.d))

                with patch.object(p, "trace", Watch(watch)):
                    visit(p, tick)
                frame, duration, flags = pose(p, d)
                if frame != last:
                    transitions.append((tick, frame, duration, flags))
                    last = frame
                if tick == 21:
                    self.assertEqual((origin(p, d), speed(p, d)), ((2649, 297), (-448, -352)))
                if tick == 47:
                    self.assertEqual((origin(p, d), speed(p, d), facing(p, d)), ((2658, 315), (288, -432), 64))
                    self.assertEqual(transitions, [
                        (2, 14, 3, 10), (5, 15, 3, 138), (8, 14, 3, 10), (11, 15, 3, 138),
                        (14, 14, 3, 10), (17, 15, 3, 138), (20, 14, 3, 10),
                        (21, 16, 3, 64), (24, 17, 4, 64), (28, 18, 3, 64),
                        (31, 19, 3, 65), (34, 20, 3, 65), (37, 21, 3, 2),
                        (40, 22, 4, 2), (44, 23, 3, 2), (47, 0, 3, 9),
                    ])
                if tick == 61:
                    self.assertEqual((origin(p, d), speed(p, d)), ((2678, 336), (512, -320)))
            self.assertEqual((origin(p, d), speed(p, d), facing(p, d)), ((2670, 354), (-288, -432), 0))
            self.assertEqual(ignitions, [(37, 0x0D58), (43, 0x0D98)])

    def test_saved_direction_leads_to_floor_and_jump_then_restart(self):
        p, d = start(self.prefix, self.events[71])
        for tick in range(2, 147):
            trace = visit(p, tick, d)
            if tick == 86:
                self.assertEqual((origin(p, d), p.byte(d + 4), speed(p, d), phase(p, d)),
                                 ((2765, 802), 112, (-272, -424), (2, 2)))
            elif tick == 87:
                self.assertEqual((origin(p, d), p.byte(d + 43), phase(p, d)), ((2764, 803), 4, (4, 0)))
            elif 88 <= tick <= 118:
                self.assertEqual((origin(p, d), p.word(d + 52), p.byte(d + 55)), ((2764, 803), 803, 118 - tick))
                self.assertEqual((speed(p, d), phase(p, d)), ((-512, 896), (4, 2 if tick < 118 else 4)))
                if tick == 118:
                    self.check_jump_contacts(p, d)
            elif 119 <= tick <= 145:
                count = tick - 118
                self.assertIn(0x08CD5E, trace)
                self.assertEqual(speed(p, d), (-512, 896 - 64 * count))
                self.assertEqual(point(p, d), ((2764 - 2 * count) * 256 + 112,
                                               803 * 256 + 24 - 896 * count + 32 * count * (count + 1)))
                self.assertEqual(phase(p, d), (4, 4) if tick < 145 else (0, 0))
            elif tick == 146:
                self.assertEqual((origin(p, d), speed(p, d), phase(p, d)), ((2710, 803), (128, -512), (2, 0)))

    def check_jump_contacts(self, prefix, d):
        """Move the takeoff state beside real terrain and supply downward speed."""
        for x, y, contact, vx, direction, corrected in (
                (2645, 778, 2, 512, 0, (2644, 779)),
                (2778, 803, 4, -512, 64, (2776, 803)),
                (2792, 803, 6, -512, 0, (2804, 803))):
            p = fork(prefix)
            p.put(d + 5, x, 2)
            p.put(d + 8, y, 2)
            p.put(d + 28, 0xFF00, 2)
            trace = visit(p, 119, d)
            self.assertEqual((p.byte(d + 43), origin(p, d), facing(p, d)), (contact, corrected, direction))
            self.assertEqual((speed(p, d), phase(p, d)), ((vx, -320), (4, 6 if contact & 4 else 4)))
            self.assertEqual(0x02BADE in trace, contact == 2)
            if contact == 6:
                for tick in range(120, 147):
                    visit(p, tick, d)
                    self.assertEqual(facing(p, d), 64)
                    self.assertEqual(phase(p, d), (4, 6 if tick < 145 else 0 if tick == 145 else 2))

    def test_identical_velocity_with_and_without_the_sweep(self):
        prefix, d = start(self.prefix, self.events[76])
        prefix.put(d + 5, 2649, 2)
        prefix.put(d + 8, 297, 2)
        for step in (0, 2):
            p = fork(prefix)
            p.put(d + 3, step)
            trace = visit(p, 2, d)
            self.assertEqual((speed(p, d), p.byte(d + 4), p.byte(d + 7)), ((-144, -504), 112, 248))
            self.assertEqual((0x08CB5C in trace, 0x08CD5E in trace), (step == 0, step == 2))
            self.assertEqual((origin(p, d), phase(p, d), p.byte(d + 43)),
                             ((2648, 298), (2, 2), 0) if step == 0 else ((2649, 298), (2, 4), 2))

    def test_all_packed_body_selections_reach_terrain_fields(self):
        """Select each low marker before a downward sweep. This does not imply all appear during a walk."""
        prefix, d = start(self.prefix, self.events[76])
        bodies = (0, 0, 1, 3, 3, 3, 3, 6, 6, 5, 0, 2, 6, 4)
        for selector, row in enumerate(bodies):
            with self.subTest(marker=selector):
                p = fork(prefix)
                p.put(d + 3, 2)
                p.put(d + 15, selector)
                indices, fields = [], []

                def watch(pc):
                    if pc == 0x02BC69:
                        indices.append((p.db, p.x))
                    elif pc in (0x08CDFD, 0x08CE01, 0x08CE06, 0x08CE2A):
                        fields.append((pc, p.y))

                with patch.object(p, "trace", Watch(watch)):
                    visit(p, 2, d)
                self.assertEqual(indices, [(6, selector)])
                self.assertEqual(fields, [(pc, 0xC805 + 10 * row)
                                          for pc in (0x08CDFD, 0x08CE01, 0x08CE06, 0x08CE2A)])

    def test_camera_retirement_precedes_unsigned_death_plane(self):
        for y, near in ((1263, True), (1264, True), (1264, False)):
            p, d = start(self.prefix, self.events[87])
            p.put(d + 8, y, 2)
            p.put(0x1E60, y - 112 if near else 0, 2)
            trace = visit(p, 2, d)
            self.assertEqual(0x02BCAD in trace, near)
            self.assertEqual(0x02B9A5 in trace, y == 1264 and near)
            self.assertEqual(p.byte(d + 1), 2 if y == 1263 else 6)
            if y == 1264:
                self.assertIn(0x02BC09, visit(p, 3, d))
                self.assertEqual(p.byte(d), 0)


if __name__ == "__main__":
    unittest.main()
