"""B167. Triad Thunder contact, slot order, interruptions and charged markers."""

from functools import cache
import os
import unittest

import annotated_routines as asm
from test_x3_bank01_successors import _idle, _input, PLAYER, SECOND, W
from test_x3_b167_acid import fork, insert, position, state
from test_x3_b167_blade import advance, CRAB, GUARD, encounters
from test_x3_b167_fang import BODY, OTHER, health

NODES = W, SECOND, SECOND + 64
ARCS = tuple(slot + 192 for slot in NODES)
FIELD_BODY = (2378, 1454)


@cache
def snapshots(charged):
    p = _idle(asm.load_game("X3"), 6)
    if charged:
        p.put(PLAYER + 0x59, 4)
    _input(p, 1, 0x40, 0 if charged else 0x40)
    times = (25, 81, 82, 83, 84) if charged else (7, 8, 38, 43)
    samples = {}
    for t in range(2, times[-1] + 1):
        _input(p, t, 0x40)
        if t in times:
            samples[t] = fork(p)
    return samples


def ready(charged, first, actors, xy=None):
    p = fork(snapshots(charged)[first - 1])
    if xy is None:
        xy = FIELD_BODY if charged else position(p, W)
    for i, actor in enumerate(actors):
        insert(p, BODY + 64 * i, xy, actor=actor)
    return p


def charges(p):
    return [(p.byte(s + 1), p.byte(s + 2), p.byte(s + 48), p.byte(s + 58)) for s in NODES]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class TriadContacts(unittest.TestCase):
    def test_node_survivor_interrupts_all_three_links(self):
        for actors in ((GUARD, CRAB), (CRAB, GUARD), (CRAB, CRAB)):
            p = ready(False, 9, actors)
            self.assertEqual(health(p), tuple(12 if i == CRAB else 31 for i in actors))
            self.assertEqual(charges(p), [(2, 0, 1, 128)] * 3)
            cells = advance(p, 9)
            expected = [(BODY, W, 2, 15)]
            if actors[0] == CRAB:
                expected.append((OTHER, W, 6, 15))
            self.assertEqual(encounters(cells), expected)
            self.assertTrue(all((c.column, c.cell) == (9, 0x06E566) for c in cells))
            self.assertEqual(p.trace.count(0x019B09), 3)
            self.assertLess(p.trace.index(0x019B09), p.trace.index(0x04CF0E))
            hp = (16, 12) if actors[0] == GUARD else (0, 16 if actors[1] == GUARD else 0)
            self.assertEqual(health(p), hp)
            both_dead = actors == (CRAB, CRAB)
            self.assertEqual(state(p, W), (1, 6, 2, 0) if both_dead else (1, 8, 0, 1))
            self.assertEqual(advance(p, 10), [])
            self.assertEqual(health(p), hp)
            if both_dead:
                self.assertIn(0x019CC5, p.trace)
                self.assertEqual(charges(p), [(2, 2, 0, 128)] * 3)
            else:
                self.assertIn(0x019CD0, p.trace)
                self.assertEqual(p.trace.count(0x019B7E), 3)
                self.assertEqual(charges(p), [(2, 6, 2, 0), (2, 6, 1, 0), (2, 6, 1, 0)])
                self.assertEqual([p.byte(s + 10) for s in ARCS], [27] * 3)

    def test_delayed_entry_after_lethal_and_surviving_hits(self):
        for charged, start in ((False, 9), (True, 26)):
            for first in (CRAB, GUARD):
                p = ready(charged, start, (first,))
                self.assertEqual(encounters(advance(p, start)), [(BODY, W, 2, 15)])
                xy = FIELD_BODY if charged else position(p, W)
                insert(p, OTHER, xy, actor=GUARD)
                cells = advance(p, start + 1)
                if first == CRAB:
                    self.assertEqual(encounters(cells), [(OTHER, W, 6 if charged else 2, 15)])
                    self.assertEqual(health(p), (0, 16))
                else:
                    self.assertEqual((cells, health(p)), ([], (16, 31)))

    def test_node_and_field_differ_on_reflection(self):
        for charged, start in ((False, 9), (True, 26)):
            for row, response in ((1, 0), (13, 128)):
                p = ready(charged, start, (CRAB, CRAB))
                p.put(BODY + 40, row)
                cells = advance(p, start)
                expected = [(BODY, W, 2, response)]
                if charged and row == 13:
                    expected.append((OTHER, W, 4, 15))
                    self.assertEqual(state(p, W), (1, 6, 0, 0))
                    self.assertNotIn(0x04CFFE, p.trace)
                    self.assertEqual(health(p), (12, 0))
                else:
                    self.assertEqual(state(p, W), (1, 4 if row == 13 else 8, 0, 1))
                    self.assertEqual(health(p), (12, 12))
                self.assertEqual(encounters(cells), expected)

    def test_linked_arcs_enter_a_different_damage_column(self):
        p = fork(snapshots(False)[38])
        self.assertEqual(advance(p, 39), [])
        self.assertEqual(p.trace.count(0x019B45), 3)
        for t in range(40, 44):
            self.assertEqual([p.byte(s + 48) for s in ARCS], [1] * 3)
            self.assertEqual(advance(p, t), [])
        for hp in ((12, 12), (1, 12), (12, 1)):
            q = fork(p)
            for slot, initial in zip((BODY, OTHER), hp):
                insert(q, slot, position(q, ARCS[0]), initial)
            cells = advance(q, 44)
            self.assertEqual(encounters(cells), [
                (BODY, ARCS[0], 2, 5),
                (OTHER, ARCS[0], 6, 5) if hp[0] == 1 else (OTHER, ARCS[1], 2, 5)])
            self.assertEqual([c.cell for c in cells], [0x06E578] * 2)
            self.assertEqual(health(q), tuple(max(0, value - 5) for value in hp))
            receiver = OTHER if hp[0] == 1 else BODY
            expected = ARCS[2] if hp == (12, 12) else ARCS[1]
            self.assertEqual(encounters(advance(q, 45)), [(receiver, expected, 2, 5)])
            self.assertEqual(health(q), {(12, 12): (2, 7), (1, 12): (0, 2), (12, 1): (2, 0)}[hp])
            hits = advance(q, 46)
            self.assertEqual([c.weapon for c in hits], [SECOND] * (2 if hp == (12, 12) else 1))
            self.assertEqual(health(q), (0, 0))

    def test_charged_field_rearms_on_alternate_visits_after_survival(self):
        for actors in ((GUARD, CRAB), (CRAB, GUARD), (GUARD,)):
            p = ready(True, 26, actors)
            self.assertEqual((p.word(W + 32), state(p, W)), (0xBA72, (1, 2, 2, 1)))
            guard = OTHER if actors[0] == CRAB else BODY
            for t in range(26, 31):
                cells = advance(p, t)
                self.assertEqual(p.byte(PLAYER + 15), 0x20)
                self.assertEqual(p.byte(W + 57), (t - 24) // 2)
                if t % 2:
                    self.assertIn(0x01B1C2, p.trace)
                    self.assertNotIn(0x01B1EC, p.trace)
                    self.assertEqual((cells, state(p, W)), ([], (1, 8, 2, 1)))
                else:
                    self.assertLess(p.trace.index(0x01B1EC), p.trace.index(0x04CF0E))
                    expected = [(guard, W, 8 if t > 26 else 2, 15)]
                    if t == 26 and guard == OTHER:
                        expected = [(BODY, W, 2, 15), (OTHER, W, 6, 15)]
                    if t == 30 and actors == (GUARD, CRAB):
                        expected.append((OTHER, W, 6, 15))
                    self.assertEqual(encounters(cells), expected)
                    self.assertTrue(all(c.cell == 0x06E56F and c.gate == 0 for c in cells))
                    if t < 30:
                        self.assertIn(0x04CF51, p.trace)
                        self.assertEqual(state(p, W), (1, 8, 0, 1))
                    else:
                        self.assertIn(0x04CF60, p.trace)
                        self.assertEqual(state(p, W), (1, 6, 2, 0))
                self.assertEqual(p.byte(guard + 39) & 127, (16, 16, 1, 1, 0)[t - 26])
            self.assertEqual(health(p), (0, 0))

    def test_marker_edge_and_an_isolated_one_visit_pulse(self):
        for first in (82, 83, 84):
            p = ready(True, first, (GUARD,))
            visits = []
            for t in range(first, 90):
                for c in advance(p, t):
                    self.assertEqual((c.weapon, c.response), (W, 15))
                    visits.append(t)
                self.assertEqual(p.byte(PLAYER + 15), 0x20 if t < 85 else 0x40)
                if first == 84 and t == 85:
                    control = fork(p)
                    control.put(PLAYER + 15, 0x60)
                    self.assertEqual(advance(control, 86), [])
                    self.assertEqual(state(control, W), (1, 8, 2, 1))
                    control.put(PLAYER + 15, 0x40)
                    self.assertEqual(encounters(advance(control, 87)), [(BODY, W, 8, 15)])
                    self.assertEqual(advance(control, 88), [])
                    self.assertEqual(advance(control, 89), [])
                    self.assertEqual(health(control)[0], 1)
            self.assertEqual(visits, [first, first + 2] if first < 84 else [84])
            self.assertEqual((p.byte(W + 48), health(p)[0]), (1, 1 if first < 84 else 16))

    def test_late_survivor_takes_an_independent_ground_hit(self):
        p = ready(True, 84, (GUARD,))
        self.assertEqual(encounters(advance(p, 84)), [(BODY, W, 2, 15)])
        self.assertEqual(health(p)[0], 16)
        for t in range(85, 212):
            cells = advance(p, t)
            self.assertIn(0x01B1C2, p.trace)
            self.assertNotIn(0x01B1EC, p.trace)
            self.assertEqual((state(p, W), p.byte(W + 57)), ((1, 8, 0, 1), 59))
            self.assertEqual(position(p, BODY), FIELD_BODY)
            self.assertEqual(health(p)[0], 16 if t < 107 else 7)
            if t == 107:
                self.assertEqual(encounters(cells), [(BODY, SECOND, 2, 9)])
                self.assertEqual((cells[0].cell, cells[0].column), (0x06E56C, 15))
            else:
                self.assertFalse(cells)
        self.assertEqual(advance(p, 212), [])
        self.assertIn(0x01B1B6, p.trace)
        self.assertEqual(state(p, W), (1, 10, 0, 2))
        self.assertEqual(advance(p, 213), [])
        self.assertEqual((p.word(W), health(p)[0]), (0, 7))

    def test_masked_field_does_not_block_the_ground_pair(self):
        for hp in ((12, 12), (1, 12), (12, 1)):
            p = ready(True, 85, (CRAB, CRAB), position(snapshots(True)[84], SECOND))
            for slot, value in zip((BODY, OTHER), hp):
                p.put(slot + 39, value)
                p.put(slot + 47, 1)
            cells = advance(p, 85)
            self.assertEqual(p.trace.count(0x01B2DA), 2)
            self.assertEqual(encounters(cells), [
                (BODY, SECOND, 2, 9),
                (OTHER, SECOND, 6, 9) if hp[0] == 1 else (OTHER, NODES[2], 2, 9)])
            self.assertEqual(health(p), tuple(max(0, h - 9) for h in hp))
            follow = advance(p, 86)
            if hp == (12, 12):
                self.assertEqual((follow, health(p)), ([], (3, 3)))
            else:
                receiver, mode = (OTHER, 2) if hp[0] == 1 else (BODY, 10)
                self.assertEqual(encounters(follow), [(receiver, NODES[2], mode, 9)])
                self.assertEqual(health(p), (0, 0))


if __name__ == "__main__":
    unittest.main()
