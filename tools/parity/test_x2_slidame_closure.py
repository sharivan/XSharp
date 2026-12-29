"""B37 and B38. Actuator positions, moving fronts and player input on the closing floor.

The optional --replay starts from each open shaft. Compare the head, both
attachments and all six, eight or ten moving fields on every scheduler visit.
The same arithmetic is used by the independent .NET fixture.
"""
import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_slidame_approach import JUMP, LEFT, RIGHT, P, _cell, _start, _state, _visit, fork, markers
from test_x2_slidame_contact import Watch
from test_x2_slidame_exit import BODY, FIELDS, RISE, SIDES, raw
from test_x2_slidame_motion import CASES, MARKERS, STATES, approach, pad


# Entrance records at $06:BF3D. Left type, Y offset from the device,
# left and right grid offsets and right type. The initial grid offset
# of each bank is 80 pixels away from the marker.
BANKS = (
    ((0, 8, 0, 0, 0), (1, 136, 16, -16, 1), (2, 280, 16, -16, 2)),
    ((3, 16, 0, 0, 3), (4, 112, 16, -16, 4), (5, 240, 16, -16, 5), (16, 368, 16, -16, 16)),
    ((7, 24, 0, 0, 7), (8, 120, 16, -16, 11), (4, 248, 32, 0, 5),
     (9, 344, 32, 0, 12), (10, 440, 16, -16, 13)),
)
ANCHORS = (410, 3338, 2466)
ACTIONS = {**STATES, 6: "JUMP", 12: "DYING", 18: "WALL_SLIDE"}


# Five foreground rows relative to the marker. The final row for event
# 55 falls just beyond its last column. Use the released cells as the
# baseline so cells outside the affected columns must stay unchanged.
ROWS = (-208, -112, -16, 16, 32)
COLUMN_IDS = ((5, 3, 5, 4, 5), (13, 15, 15, 12, None), (13, 13, 14, 13, 12))


def row_after(case, initial, row, step):
    i = ROWS.index(row)
    value = COLUMN_IDS[case.layout][i]
    if value is None or step == 0:
        return initial
    result = list(initial)
    if case.layout == 0 and i == 0:
        # The last row of type zero overlaps the first of type one.
        result[0] = result[-1] = 5
    # Every initial write claims one 16-pixel column. A right step
    # reaches the next integer grid value after 31 visits. The left
    # reaches it one visit later. Only the leading row can claim
    # the final column on the endpoint visit.
    upper = case.layout == 2 and i <= 1
    left = -4 if upper else -5
    right = 5 if upper else 4
    for n in range(5):
        if step >= max(1, 32 * n) and (n < 4 or (case.layout == 0 and i <= 1) or (case.layout == 2 and i == 0)):
            result[6 + left + n] = value
        if step >= max(1, 32 * n - 1) and (n < 4 or (case.layout == 0 and i <= 1)):
            result[6 + right - n] = value
    return tuple(result)


def native_row(p, case, row):
    mx, my = MARKERS[case.marker]
    return tuple(p.word(_cell(p, mx + 16*i, my + row)) for i in range(-6, 6))


def positions(case, t):
    """Sorted (kind, subpixel X, subpixel Y, previous-range bit for next contact).

    Kind 0 denotes the body, 1 each attachment and 2+type the field.
    """
    mx, my = MARKERS[case.marker]
    age = t - RISE[case.layout]
    if age < 0:
        return ((0, mx * 256, my * 256 - t * 672, 0),)
    anchor = ANCHORS[case.layout]
    rows = [(0, mx * 256, anchor * 256, 0)]
    y_device = anchor + 5
    # Two pixels outward on 33 visits, then 41 stationary visits
    # before the first half-pixel return. The two devices finish
    # the return after 133 displacements.
    advance = min(133, max(0, age - 74))
    travel = min(age, 33) * 512 - advance * 128
    rows.extend(((1, (mx - 16) * 256 - travel, y_device * 256, 0),
                 (1, (mx + 14) * 256 + travel, y_device * 256, 0)))
    if age >= 74:
        for i, (left, offset, dl, dr, right) in enumerate(BANKS[case.layout]):
            y = y_device + offset
            for sign, kind, grid in ((1, left, mx - 80 + dl), (-1, right, mx + 80 + dr)):
                x = grid * 256
                if advance:
                    # Right reaches its integer endpoint one visit earlier.
                    # A stop suppresses the remaining steps on that side
                    # immediately, before the next field in slot order.
                    leader = 2 if case.layout == 2 and sign == 1 else 1
                    # The head clears a one-sided stop at +127. Right
                    # field zero therefore moves once more at +128.
                    limit = (128 - min(i, 2)) if sign == -1 else (128 - (i > leader))
                    steps = min(advance, limit)
                    x += sign * (steps * 128 - 2048)
                visible = advance > 0 and -80 <= y - (my - 112) < 304
                rows.append((2 + kind, x, y * 256, int(visible)))
    return tuple(sorted(rows))


def positions_at_cpu(p):
    rows = [(0, raw(p, BODY + 5), raw(p, BODY + 8), 0)]
    rows.extend((1, raw(p, s + 5), raw(p, s + 8), 0) for s in SIDES if p.byte(s))
    rows.extend((2 + p.byte(s + 11), raw(p, s + 5), raw(p, s + 8), p.byte(s + 14) & 1)
                for s in FIELDS if p.byte(s))
    return tuple(sorted(rows))


def player(case, mode, t):
    """Motion in 1/256 pixel with positive Y down, action and low seven health bits."""
    if t < 7 or mode == "survive":
        return approach(case, t)
    mx, my = MARKERS[case.marker]
    x = (mx + case.dx) * 256
    y = (my + case.dy) * 256 + 128
    if case.layout:
        x += min(40, max(0, (t - case.first) // 2)) * 256
    if mode == "side" and t > case.first:
        age = t - case.first
        # Field correction replaces the integer word. The retained
        # fraction follows leftward air control up to the wall slide.
        n = min(age - 1, 23)
        x += (-376 * n) & 255
        vx = 0 if age == 1 else -376 if age <= 24 else -256
        if age <= 23:
            return x, y + n * (-1363 + 32 * (n + 1)), vx, -1363 + 64 * n, "JUMP", 16
        slide = max(0, age - 32)
        vy = 64 if age == 24 else 512 if slide else 0
        return x, y - 13730 + slide * 512, vx, vy, "WALL_SLIDE", 16
    jumping = t >= case.crush and mode != "idle"
    action = "DYING" if t > case.crush else "JUMP" if jumping else "STAND"
    return x, y, 0, -1363 if jumping else 0, action, 0 if t >= case.crush else 16


REPLAY = __name__ == "__main__" and sys.argv[1:] == ["--replay"]


@unittest.skipUnless(REPLAY and os.environ.get("XSHARP_TEST_ROM_X2"), "Requires --replay and the approved X2 image")
class SlidameClosure(unittest.TestCase):
    def check_endpoint(self, p, case, t, keys, step):
        count = len(BANKS[case.layout])
        leader = 2 if case.layout == 2 else 1
        events = []

        def observe(pc):
            if pc in (0x01D7A3, 0x01D7D3, 0x01D7E1, 0x01D76F):
                events.append((p.d, pc, p.m, p.ix))

        with patch.object(p, "trace", Watch(observe)):
            _visit(p, case, t, keys)
        expected = []
        for i, slot in enumerate(FIELDS[:count * 2]):
            last = count + 1 if i >= count else leader if step == 128 else count
            if i > last:
                expected.append((slot, 0x01D76F, 8, 16))
            else:
                expected.extend(((slot, 0x01D7A3, 8, 8), (slot, 0x01D7D3, 16, 16)))
                if i == last:
                    expected.append((slot, 0x01D7E1, 8, 16))
        self.assertEqual(events, expected, (case.marker, t))
        paired = int(step == 128)
        self.assertEqual([p.byte(s + 0x37) & 1 for s in SIDES], [paired, paired])
        self.assertEqual(p.word(FIELDS[count + 1] + 26), 0)

    def check_visit(self, p, case, mode, t, keys):
        step = t - RISE[case.layout] - 74
        if mode == "survive" and step in (127, 128):
            self.check_endpoint(p, case, t, keys, step)
        else:
            _visit(p, case, t, keys)
        x, y, fx, fy, state, up, hp = _state(p)
        vx = (p.word(P + 26) ^ 32768) - 32768
        current = 256*x + fx, 256*y + fy, vx, -up, ACTIONS[state & 255], hp & 127
        key = case.marker, mode, t
        self.assertEqual(current, player(case, mode, t), key)
        live = t if mode == "survive" else min(t, case.crush)
        self.assertEqual(positions_at_cpu(p), positions(case, live), key)
        if mode in ("jump", "survive") and step >= 0:
            for row in ROWS:
                cells = native_row(p, case, row)
                if step == 0:
                    self.initial[case.marker, mode, row] = cells
                baseline = self.initial[case.marker, mode, row]
                expected = row_after(case, baseline, row, live - RISE[case.layout] - 74)
                self.assertEqual(cells, expected, (*key, row))
        if t > case.crush and mode != "survive":
            self.assertEqual((p.byte(P + 0x8B), p.byte(BODY + 1)), (31 - (t - case.crush), 6), key)
            self.assertEqual([p.byte(a) for a in range(0x1F25, 0x1F2C)], [1] * 6 + [9], key)
            self.assertNotIn(0x01D69B, p.trace)
        if t == case.crush and mode != "survive":
            self.assertEqual((hp, p.byte(P + 44), p.byte(0x0A7B)), (128, 0x83, 0x8C))
            self.assertIn(0x01ADEF, p.trace)
            if keys & JUMP:
                self.assertLess(p.trace.index(0x08B9DD), p.trace.index(0x01ADEF))
        if mode == "side":
            self.assertEqual(p.byte(P + 44), 0xC2, key)

    def test_open_approach_to_stopped_fields(self):
        self.initial = {}
        image = load_game("X2")
        places = markers(image)
        for case in CASES:
            p, _ = _start(image, places, case)
            for t in range(case.parked + 1):
                keys = JUMP if t - case.crush in (0, 1, 3) else 0
                self.check_visit(p, case, "jump", t, keys)
                if t == case.walk - 1:
                    q = fork(p)
                    for tick in range(t + 1, case.parked + 1):
                        self.check_visit(q, case, "survive", tick, pad(case, tick))
                    self.assertEqual(q.byte(BODY + 1), 10)
                if case.layout and t == case.first:
                    q = fork(p)
                    for i in range(1, 45):
                        self.check_visit(q, case, "side", t + i, LEFT | JUMP)
                if t == case.crush - 1:
                    for mode, first in (("idle", 0), ("left", LEFT | JUMP), ("right", RIGHT | JUMP)):
                        q = fork(p)
                        for i, buttons in enumerate((first, JUMP, 0, JUMP)):
                            self.check_visit(q, case, mode, t + 1 + i, buttons)


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else None)
