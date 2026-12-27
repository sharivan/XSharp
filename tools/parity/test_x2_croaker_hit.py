"""X2 USA Croaker Hopper, lethal body hits and the companion in the same actor scan."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_damage_rows as damage
from annotated_routines import load_game
from test_x2_croaker_weather import (
    BODY, CHILD, SCENE, SHOT, SMALL, Watch, advance, aim, clear, fork, markers, place, point, stage,
)
from test_x2_croaker_hop import coordinate
from test_x2_croaker_retreat import target
from test_x2_bank08_charge_switch import PLAYER, arm


TRIALS = ((0, -16, 0, 0), (1, -16, 0, 0), (1, -32, 0, 0),
          (1, -16, 4, 0), (1, -16, 5, 0), (1, -16, 0, 1), (1, -32, 0, 1))
FIELDS = "visit bodyHP childHP bodyLive childLive childGate childY256 shotX shotY".split()


def initial(image, retreat):
    """Real stage 02 map and markers. The switch changes the second admission's selector."""
    if retreat:
        return target(image)
    p = stage(image)
    events, controller, _ = markers(image)
    e = events[0]
    aim(p, e.x, e.y, e.x-34, e.y, 0x0D37)
    place(p, SMALL, controller)
    place(p, BODY, e)
    return p


def launch(p, control, dx, t, finish):
    if t == 4:
        # Prepare a stationary player, facing right. No second reset at t35.
        for off in (0, 1, 17, 30, 39, 43, 51, 55, 103, 105, 32, 33, 92, 93, 95, 96):
            p.put(PLAYER+off, control.byte(PLAYER+off))
        x, y = point(p, BODY)
        p.put(PLAYER+5, x+dx, 2)
        p.put(PLAYER+8, y+1, 2)
    p.put(PLAYER+89, 4 if t == 4 else finish)
    p.d = PLAYER
    p.run(0x08B711, limit=5000)
    if 0x08B737 not in p.trace or 0x08B86A not in p.trace:
        raise AssertionError("Missed buster allocation or ID write")
    return p.trace[:]


def visit(p, t, retreat, control, dx, finish=2):
    """One request, if due, then the active projectile, enemy and small-object passes."""
    sources, reads, draws = [], [], []

    def watch(pc):
        if pc in (0x00DA28, 0x07A673, 0x08B86A, 0x07A6EB):
            sources.append((pc, p.d, p.y if pc == 0x08B86A else p.x if pc == 0x07A6EB else p.d, p.a & 255))
        if pc == 0x08DAD4:
            reads.append((p.d, p.x, p.byte(p.d+40), p.byte(p.x+10), (p.db << 16) | (0xF3A4+p.y),
                          p.byte(p.x+1), p.byte(p.x+48), p.byte(p.d+39), p.m, p.ix))
        if pc == 0x08CB42:
            draws.append((p.d, p.word(0x09D6)))

    p.trace = Watch(watch)
    tick = t + 20*retreat
    clear(p, tick)
    request = launch(p, control, dx, t, finish) if t in (4, 35) else []
    trace, _ = advance(p, tick)
    p.trace = request + trace
    alive = p.byte(CHILD+1) == 2
    row = [t, p.byte(BODY+39) & 127, p.byte(CHILD+39) & 127,
           int(p.byte(BODY+1) == 2), int(alive), int(0x07AC3D in trace),
           coordinate(p, CHILD, 8) if alive else -1,
           *(point(p, SHOT) if p.byte(SHOT) else (-1, -1))]
    return row, (sources, reads, draws)


def scenario(image, retreat, dx):
    p = initial(image, retreat)
    control = arm(image, 0)
    rows, log, states = [], {}, {}
    for t in range(51):
        row, log[t] = visit(p, t, retreat, control, dx)
        if t:
            rows.append(row)
        if t <= 6 or 34 <= t <= 39 or 44 <= t <= 47:
            states[t] = fork(p)
    return rows, log, states


def offsets(image, prefix):
    """Sweep the first request, retaining the original slot bytes and step order."""
    control = arm(image, 0)
    rows = []
    for d in range(-32, 33):
        p = fork(prefix)
        row = [d]
        for t in range(4, 7):
            sample, _ = visit(p, t, 1, control, d-16)
            row.extend(sample[1:])
        rows.append(row)
    return rows


def observations(image):
    runs = {(retreat, dx): scenario(image, retreat, dx) for retreat, dx, _, _ in TRIALS[:3]}
    return ({k: v[0] for k, v in runs.items()}, offsets(image, runs[1, -16][2][3]))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CroakerHitTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_numeric_reads_from_real_header_and_shot_writes(self):
        spec = damage.PROFILES["X2"]
        starts = damage.layout(self.image, spec)
        rows, log, s = scenario(self.image, 1, -16)
        self.assertEqual([s[t].byte(SCENE) for t in (0, 1, 2)], [1, 0, 0])
        self.assertEqual(log[0][0], [(0x00DA28, BODY, BODY, 3), (0x07A673, BODY, BODY, 2)])
        self.assertEqual(log[1][0], [(0x00DA28, CHILD, CHILD, 3)])
        self.assertEqual(log[4][0], [(0x08B86A, PLAYER, SHOT, 3)])
        self.assertEqual(log[35][0], [(0x08B86A, PLAYER, SHOT, 1), (0x07A6EB, BODY, CHILD, 4)])
        self.assertEqual([t for t in log if log[t][1]], [5, 35])
        self.assertEqual(log[5][1], [(BODY, SHOT, 2, 3, 0x06F4A5, 2, 0, 12, 8, 16)])
        self.assertEqual(log[35][1], [(BODY, SHOT, 2, 1, 0x06F4A3, 2, 0, 4, 8, 16),
                                      (CHILD, SHOT, 3, 1, 0x06F4C9, 6, 0, 3, 8, 16)])
        for t in (5, 35):
            for _, _, r, c, addr, *_ in log[t][1]:
                self.assertEqual(damage.cell_address(spec, starts, r, c), addr)
                self.assertEqual(s[t].byte(addr), 8 if c == 3 else 5)
        self.assertEqual([s[t].word(SHOT+32) for t in (3, 4, 5, 35)], [0xB5DE, 0xB5DE, 0xB688, 0xB5DE])
        self.assertEqual([(s[t].byte(SHOT+1), s[t].byte(SHOT+48), s[t].byte(BODY+39))
                          for t in (4, 5, 6, 35)], [(2, 2, 12), (8, 1, 132), (8, 2, 4), (6, 0, 128)])
        self.assertIn(0x08DB09, s[5].trace)
        self.assertEqual(rows[3][7:], [656, 882])
        self.assertEqual(rows[34][7:], [656, 882])
        self.assertEqual(rows[34][1:6], [0, 0, 0, 0, 1])
        self.assertEqual(s[35].byte(CHILD+39), 128)
        self.assertEqual(coordinate(s[35], CHILD, 8), 884*256 + 64)
        self.assertEqual(s[35].word(BODY+55), 0)
        self.assertEqual((s[35].word(BODY), s[35].word(CHILD)), (0x0401, 0x0401))
        self.assertEqual((s[36].word(BODY), s[36].word(CHILD), s[37].word(CHILD)), (0, 0x0401, 0))
        self.assertEqual(log[35][2], [(BODY, 0x1DB1), (SMALL, 0x590A)])
        self.assertEqual(s[35].word(0x09D6), 0x0B15)
        order = (0x08DAD4, 0x08DB28, 0x07A6CD, 0x08DFF5, 0x08CB42, 0x07A6EB, 0x07AC25, 0x07AD91,
                 0x07AC3D, 0x08DAD4, 0x08DB28, 0x07AC55, 0x08CB42)
        self.assertEqual([pc for pc in s[35].trace if pc in order], list(order))
        self.assertIn(0x07AB32, s[36].trace)

    def test_visibility_survives_command_four_until_the_floor(self):
        _, log, s = scenario(self.image, 0, -16)
        self.assertEqual([t for t in log if log[t][1]], [5, 35])
        self.assertEqual(s[4].word(SHOT+32), 0)
        self.assertEqual(log[35][0][-1], (0x07A6EB, BODY, CHILD, 4))
        self.assertEqual(log[35][2], [(BODY, 0xC236), (SMALL, 0x467C)])
        self.assertEqual(s[35].word(0x09D6), 0xD34F)
        self.assertEqual(point(s[35], SHOT), (432, 946))
        for t in (35, 36, 37, 38, 39, 44):
            self.assertEqual((s[t].byte(CHILD+2), s[t].byte(CHILD+60)), (6, 1))
            self.assertIn(0x07AD91, s[t].trace)
            self.assertIn(0x07AC38, s[t].trace)
            self.assertNotIn(0x07AC3D, s[t].trace)
        self.assertEqual(coordinate(s[35], CHILD, 8), 948*256+64)
        self.assertEqual(coordinate(s[44], CHILD, 8), 961*256+192)
        self.assertEqual(coordinate(s[45], CHILD, 8), 961*256+192)
        self.assertIn(0x07AD9C, s[45].trace)
        self.assertEqual([s[t].word(CHILD) for t in (44, 45, 46, 47)], [0x0201, 0x0401, 0x0401, 0])
        self.assertEqual([s[t].byte(CHILD+39) for t in (35, 44, 45, 46, 47)], [3]*5)

    def test_left_edge_delays_the_second_contact(self):
        rows, log, s = scenario(self.image, 1, -32)
        self.assertEqual([t for t in log if log[t][1]], [5, 35, 37])
        self.assertEqual(log[35][1], [(BODY, SHOT, 2, 1, 0x06F4A3, 2, 0, 4, 8, 16)])
        self.assertEqual(log[37][1], [(CHILD, SHOT, 3, 1, 0x06F4C9, 2, 0, 3, 8, 16)])
        self.assertEqual([r[1:3] for r in rows[34:37]], [[0, 3], [0, 3], [0, 0]])
        self.assertEqual([point(s[t], SHOT) for t in (35, 36, 37)], [(640, 882)]*3)
        self.assertEqual([s[t].byte(SHOT+1) for t in (35, 36, 37)], [6, 2, 6])
        self.assertEqual(s[39].word(CHILD), 0)

    def test_full_shot_then_semi_edges_and_nonlethal_control(self):
        p = initial(self.image, 1)
        control = arm(self.image, 0)
        for t in range(35):
            visit(p, t, 1, control, -16)
            if t == 3:
                edge = offsets(self.image, p)
        self.assertEqual([row[0] for row in edge], list(range(-32, 33)))
        for index, bounds in ((1, []), (9, list(range(-24, 21))), (17, list(range(-24, 21)))):
            self.assertEqual([row[0] for row in edge if row[index] != 12], bounds)
            self.assertEqual({row[index+1] for row in edge}, {3})
        self.assertEqual((p.byte(BODY+39), p.byte(CHILD+39), p.byte(SHOT)), (4, 3, 0))
        for shift_x, body_range, child_range in ((True, (-17, 19), (-15, 15)),
                                                 (False, (-33, 15), (-18, 8))):
            hits = [[], []]
            for d in range(-36, 37):
                q = fork(p)
                # Only reposition the requesting hand. Leave receivers, slots and history intact.
                q.put(PLAYER+5, 640 + d*shift_x, 2)
                q.put(PLAYER+8, 887 + d*(not shift_x), 2)
                _, (_, reads, _) = visit(q, 35, 1, control, -16)
                self.assertEqual(point(q, SHOT), (656+d*shift_x, 884+d*(not shift_x)))
                for receiver, *_ in reads:
                    hits[int(receiver == CHILD)].append(d)
            for xs, (lo, hi) in zip(hits, (body_range, child_range)):
                self.assertEqual(xs, list(range(lo, hi+1)))
        q = fork(p)
        _, (_, reads, draws) = visit(q, 35, 1, control, -16, 0)
        self.assertEqual(reads, [(BODY, SHOT, 2, 0, 0x06F4A2, 2, 0, 4, 8, 16)])
        self.assertEqual((q.byte(BODY+39), q.byte(CHILD+39), q.word(BODY+55)), (129, 3, CHILD))
        self.assertEqual((q.byte(SHOT+1), q.byte(SHOT+48)), (8, 1))
        self.assertEqual(draws, [(SMALL, 0x1DB1)])
        self.assertNotIn(0x07A6CD, q.trace)
        self.assertNotIn(0x07A6EB, q.trace)


if __name__ == "__main__":
    unittest.main()
