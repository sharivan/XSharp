"""B167. Ray Splasher while held, during impact and through the final eligible scan."""
from functools import cache
import os
import unittest

import annotated_routines as asm
from test_x3_bank01_successors import _idle, _input, PLAYER, SECOND, W
from test_x3_b167_acid import fork, insert, position, state
from test_x3_b167_blade import advance, encounters
from test_x3_b167_fang import BODY, OTHER, health, read_cells

HOLD = (2497, 1395)
ARM_RAY = (2465, 1438)
ORB_RAY = (2473, 1383)
CONTACTS = ((False, 8, SECOND, ARM_RAY, 5), (True, 2, W, HOLD, 9), (True, 71, SECOND, ORB_RAY, 5))


@cache
def snapshots(charged):
    p = _idle(asm.load_game("X3"), 10)
    if charged:
        p.put(PLAYER + 0x59, 4)
    before = {1: fork(p)}
    wanted = (2, 36, 37, 38, 61, 69, 71) if charged else (7, 8)
    for t in range(1, wanted[-1]):
        _input(p, t, 0x40, 0x40 if t == 1 and not charged else 0)
        if t + 1 in wanted:
            before[t + 1] = fork(p)
    return before


def start(charged, t, at, hp):
    p = fork(snapshots(charged)[t])
    for i, value in enumerate(hp):
        insert(p, BODY + 64 * i, at, value)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class RayContacts(unittest.TestCase):
    def test_first_charged_cast_debits_before_throw_even_with_display_zero(self):
        p = start(True, 1, HOLD, (12,))
        self.assertFalse(p.byte(W))
        rows = read_cells(p, lambda: _input(p, 1, 0x40))
        self.assertEqual(encounters(rows), [(BODY, W, 2, 9)])
        self.assertEqual((rows[0].column, rows[0].display, rows[0].gate, rows[0].cell),
                         (20, 0, 0, 0x06E571))
        self.assertLess(p.trace.index(0x01B7B6), p.trace.index(0x04CF0E))
        self.assertEqual((position(p, W), state(p, W), health(p)), (HOLD, (1, 8, 0, 1), (3, 0)))
        self.assertFalse(advance(p, 2))
        self.assertIn(0x01B890, p.trace)
        self.assertEqual((state(p, W), position(p, W)), ((1, 10, 0, 1), (2505, 1395)))
        advance(p, 3)
        self.assertFalse(p.byte(W))
        for t, action, y in ((2, 0, 1395), (36, 0, 1395), (37, 2, 1395),
                             (38, 2, 1392), (61, 4, 1360)):
            p = fork(snapshots(True)[t])
            self.assertFalse(advance(p, t))
            self.assertEqual((state(p, W), position(p, W)), ((1, 2, action, 0), (2497, y)))
            q = start(True, t, position(p, W), (12,))
            self.assertEqual(encounters(advance(q, t)), [(BODY, W, 2, 9)])
            self.assertEqual(health(q), (3, 0))

    def test_arm_after_enemies_and_charged_orb_before_enemies(self):
        p = start(False, 7, ARM_RAY, (12,))
        self.assertFalse(advance(p, 7))
        self.assertLess(p.trace.index(0x00D9CB), p.trace.index(0x01A210))
        self.assertEqual((p.byte(W + 10), p.byte(W + 48)), (11, 1))
        self.assertEqual((p.byte(SECOND + 10), position(p, SECOND)), (28, (2481, 1435)))
        self.assertEqual(encounters(advance(p, 8)), [(BODY, SECOND, 2, 5)])
        self.assertLess(p.trace.index(0x04CF0E), p.trace.index(0x01A243))
        self.assertEqual(position(p, SECOND), (2481, 1435))
        for hp in ((12, 12), (1, 12), (12, 1)):
            p = start(True, 69, (2497, 1360), hp)
            both = advance(p, 69)
            self.assertLess(p.trace.index(0x01A243), p.trace.index(0x00D9CB))
            lethal = hp[0] == 1
            self.assertEqual(encounters(both), [(BODY, W, 2, 9),
                                                (OTHER, W, 6, 9) if lethal else (OTHER, SECOND, 2, 5)])
            self.assertEqual(health(p), {(12, 12): (3, 7), (1, 12): (0, 3), (12, 1): (3, 0)}[hp])
            if lethal:
                self.assertEqual(encounters(advance(p, 70)), [(OTHER, SECOND, 2, 5)])
                self.assertEqual(health(p), (0, 0))

    def test_ordinary_pairs_reflection_zero_and_disabled_first_receiver(self):
        for charged, t, slot, at, debit in CONTACTS:
            column, cell = (20, 0x06E571) if slot == W else (28, 0x06E579)
            for hp in ((12, 12), (1, 12), (12, 1)):
                p = start(charged, t, at, hp)
                rows = advance(p, t)
                wanted = [(BODY, slot, 2, debit)]
                if hp[0] == 1:
                    wanted.append((OTHER, slot, 6, debit))
                self.assertEqual(encounters(rows), wanted)
                self.assertTrue(all((r.column, r.cell, r.row, r.gate) == (column, cell, 2, 0) for r in rows))
                self.assertEqual(health(p), (max(0, hp[0] - debit), hp[1] - (debit if hp[0] == 1 else 0)))
                self.assertEqual(state(p, slot)[1::2], (8, 1))
            for row, response in ((1, 0), (13, 128)):
                p = start(charged, t, at, (12, 12))
                p.put(BODY + 40, row)
                self.assertEqual(encounters(advance(p, t)), [(BODY, slot, 2, response)])
                self.assertEqual(health(p), (12, 12))
                self.assertEqual(p.byte(BODY + 39), 12 if response else 140)
                self.assertEqual(state(p, slot)[1::2], (4 if response else 8, 1))
            p = start(charged, t, at, (12, 12))
            p.put(BODY + 48, 1)
            self.assertEqual(encounters(advance(p, t)), [(OTHER, slot, 2, debit)])
            self.assertEqual(health(p), (12, 12 - debit))

    def test_first_explosion_can_hit_a_new_body_in_retirement_mode(self):
        for hp in (1, 12):
            p = start(True, 2, HOLD, (hp,))
            self.assertEqual(encounters(advance(p, 2)), [(BODY, W, 2, 9)])
            q = fork(p)
            insert(q, OTHER, HOLD)
            rows = advance(q, 3)
            self.assertIn(0x01B890, q.trace)
            self.assertEqual(encounters(rows), [(OTHER, W, 10, 9)] if hp == 1 else [])
            self.assertEqual(health(q)[1], 3 if hp == 1 else 12)
            self.assertFalse(advance(p, 3))
            insert(p, OTHER, HOLD)
            self.assertFalse(advance(p, 4))
            self.assertEqual((p.byte(W), health(p)[1]), (0, 12))

    def test_stationary_ray_last_contact_in_both_dispatch_orders(self):
        for charged, first, at, drain, last in ((False, 8, ARM_RAY, 30, 31), (True, 71, ORB_RAY, 94, 94)):
            for hp in (1, 12):
                p = start(charged, first, at, (hp,))
                self.assertEqual(encounters(advance(p, first)), [(BODY, SECOND, 2, 5)])
                xy = position(p, SECOND)
                p.put(W, 0, 2)  # Suppress later emissions only after contact.
                for t in range(first + 1, drain + 11):
                    if t in (first + 1, last - 1, last, last + 1):
                        q = fork(p)
                        insert(q, OTHER, at)
                        rows = advance(q, t)
                        hit = hp == 1 and t <= last
                        expected = [(OTHER, SECOND, 10 if t == last else 6, 5)] if hit else []
                        self.assertEqual(encounters(rows), expected)
                        self.assertEqual(health(q)[1], 7 if hit else 12)
                    self.assertFalse(advance(p, t))
                    self.assertEqual(position(p, SECOND), xy)
                    if t == drain:
                        self.assertIn(0x01A2FF, p.trace)
                        self.assertEqual(state(p, SECOND), (1, 10, 0, int(hp == 12)))
                    elif t == drain + 1:
                        self.assertIn(0x01A316, p.trace)
                        self.assertEqual(state(p, SECOND), (1, 10, 1, 1 + int(hp == 12)))
                self.assertFalse(p.byte(SECOND))
