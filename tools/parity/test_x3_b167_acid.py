"""B167. Acid Burst contact clocks, delayed receivers and reused X3 slots."""

from functools import cache
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from test_x3_bank01_successors import _idle, _input, PLAYER, SECOND, W
from test_x3_b167_blade import advance, CRAB, GUARD, encounters
from test_x3_b167_fang import BODY, OTHER, health

SPLASH = SECOND + 64
DROPS = tuple(SECOND + i * 64 for i in range(4))


def fork(base):
    p = Probe(base.image, db=6)
    p._ram.update(base._ram)
    return p


@cache
def samples(charged):
    p = _idle(asm.load_game("X3"), 2)
    if charged:
        p.put(PLAYER + 0x59, 4)
    _input(p, 1, 0x40, 0 if charged else 0x40)
    result = {1: fork(p)}
    wanted = (31, 32, 40) if charged else (44, 65, 75)
    for t in range(2, wanted[-1] + 1):
        _input(p, t, 0x40)
        if t in wanted:
            result[t] = fork(p)
    return result


def position(p, slot):
    return p.word(slot + 5), p.word(slot + 8)


def insert(p, slot, xy, hp=None, actor=CRAB):
    if p.byte(slot):
        raise ValueError("Receiver occupied")
    p.put(slot, 1)
    p.put(slot + 10, actor)
    p.put(slot + 5, xy[0], 2)
    p.put(slot + 8, xy[1], 2)
    p.d = slot
    p.run({CRAB: 0x07B68F, GUARD: 0x07F1AD}[actor], limit=5000)
    if hp is not None:
        p.put(slot + 39, hp)


def trial(charged, hp=(12,), t=1, slot=W):
    p = fork(samples(charged)[t])
    for i, value in enumerate(hp):
        insert(p, BODY + 64 * i, position(p, slot), value)
    return p


def state(p, slot):
    return tuple(p.byte(slot + offset) for offset in (0, 1, 2, 48))


@cache
def lethal(charged, t=1, slot=W):
    p = trial(charged, (1,), t, slot)
    rows = advance(p, t + 1)
    if len(rows) != 1 or (rows[0].weapon, health(p)[0], p.byte(slot + 1)) != (slot, 0, 6):
        raise ValueError("Missing first lethal contact")
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class AcidContacts(unittest.TestCase):
    def test_normal_survival_zero_and_deflection(self):
        for row, response, mode, first in ((2, 9, 8, 3), (1, 0, 8, 12), (13, 128, 4, 12)):
            p = trial(False, (12, 12))
            self.assertEqual((p.byte(BODY + 40), p.word(W + 32)), (2, 0xB87F))
            p.put(BODY + 40, row)
            cells = advance(p, 2)
            self.assertEqual(encounters(cells), [(BODY, W, 2, response)])
            self.assertEqual(cells[0].column, 7)
            self.assertEqual((health(p), state(p, W)), ((first, 12), (1, mode, 0, 1)))
            self.assertEqual(advance(p, 3), [])
            self.assertIn(0x019279, p.trace)
            self.assertEqual(p.byte(W + 62), 1)

    def test_primary_pairs_and_low_arc_after_first_kill(self):
        for charged in (False, True):
            for hp in ((1, 12), (12, 1), (12, 12)):
                p = trial(charged, hp)
                cells = advance(p, 2)
                expected = [(BODY, W, 2, 9)]
                if hp[0] == 1:
                    expected.append((OTHER, W, 6, 9))
                elif charged:
                    expected.append((OTHER, SECOND, 2, 9))
                self.assertEqual(encounters(cells), expected)
                self.assertEqual(cells[0].cell, 0x06E56D if charged else 0x06E564)
                self.assertEqual(health(p), (max(0, hp[0] - 9),
                                           max(0, hp[1] - 9) if len(cells) == 2 else hp[1]))
                again = advance(p, 3)
                if charged and 1 in hp:
                    receiver, mode = (OTHER, 2) if hp[0] == 1 else (BODY, 6)
                    self.assertEqual(encounters(again), [(receiver, SECOND, mode, 9)])
                    self.assertEqual(health(p), (0, 0))
                else:
                    self.assertFalse(again)

    def test_fresh_body_at_the_stationary_impact_and_release(self):
        for charged in (False, True):
            p = fork(lethal(charged))
            xy = position(p, W)
            for t in range(3, 33):
                self.assertEqual(position(p, W), xy)
                self.assertEqual(state(p, W), (1, 10 if t == 32 else 6, 0, 0))
                if t in (3, 30, 31, 32):
                    q = fork(p)
                    insert(q, OTHER, xy)
                    rows = advance(q, t)
                    if t == 32:
                        self.assertEqual((rows, health(q)), ([], (0, 12)))
                    else:
                        self.assertEqual(encounters(rows), [(OTHER, W, 10 if t == 31 else 6, 9)])
                        self.assertEqual((health(q), state(q, W)), ((0, 3), (1, 8, 0, 1)))
                        if t == 31:
                            self.assertLess(q.trace.index(0x0192BC), q.trace.index(0x04CF0E))
                self.assertEqual(advance(p, t), [])
            if not charged:
                self.assertIn(0x0192C7, p.trace)
                self.assertEqual(p.word(W), 0)

    def test_four_floor_drops_arm_after_ten_steps(self):
        p = fork(samples(False)[44])
        for t in range(45, 67):
            self.assertEqual(advance(p, t), [])
            if t == 45:
                self.assertEqual((position(p, W), state(p, W)), ((2431, 1451), (1, 2, 2, 1)))
            if t < 66:
                self.assertEqual(p.word(SECOND), 0)
        self.assertEqual((p.trace.count(0x0192D8), p.trace.count(0x0193AC)), (1, 4))
        for slot in DROPS:
            self.assertEqual((p.byte(slot + 10), p.word(slot + 32), position(p, slot)),
                             (24, 0xB8A3, (2431, 1451)))
            self.assertEqual((p.byte(slot + 48), p.byte(slot + 57)), (10, 10))
        insert(p, BODY, position(p, W))
        for t in range(67, 76):
            self.assertEqual(advance(p, t), [])
            self.assertEqual([(p.byte(s + 48), p.byte(s + 57)) for s in DROPS], [(76 - t,) * 2] * 4)
        cells = advance(p, 76)
        self.assertEqual(p.trace.count(0x019402), 4)
        self.assertLess(p.trace.index(0x019402), p.trace.index(0x04CF0E))
        self.assertEqual([(c.column, c.cell, c.response, c.gate) for c in cells], [(24, 0x06E575, 5, 0)])
        self.assertEqual(health(p), (7, 0))

    def test_droplet_order_through_a_lethal_hit(self):
        for hp, second_drop, later in (
                ((12,), None, (2, 0)), ((12, 12), 2, (2, 7)), ((1, 12), 0, (0, 2)), ((12, 1), 2, (2, 0))):
            p = trial(False, hp, 75)
            expected = [(BODY, SECOND, 2, 5)]
            if second_drop is not None:
                expected.append((OTHER, DROPS[second_drop], 2 if second_drop else 6, 5))
            self.assertEqual(encounters(advance(p, 76)), expected)
            cells = advance(p, 77)
            receiver = OTHER if hp[0] == 1 else BODY
            slot = DROPS[3] if hp == (12, 12) else DROPS[2]
            self.assertEqual(encounters(cells), [(receiver, slot, 6 if hp == (12, 1) else 2, 5)])
            self.assertEqual(health(p), later)
            expected = [] if hp == (12, 12) else [(receiver, DROPS[3], 2, 5)]
            self.assertEqual(encounters(advance(p, 78)), expected)
            self.assertEqual(health(p), later if not expected else (0, 0))

    def test_charged_low_then_floor_splash_and_linked_guard(self):
        p = fork(samples(True)[31])
        self.assertEqual(advance(p, 32), [])
        self.assertEqual((position(p, SECOND), position(p, SPLASH)), ((2419, 1451),) * 2)
        self.assertEqual((p.word(SECOND + 32), p.word(SPLASH + 32)), (0xB875, 0xB889))
        self.assertLess(p.trace.index(0x019634), p.trace.index(0x019529))
        insert(p, BODY, position(p, SPLASH), actor=GUARD)
        self.assertEqual(encounters(advance(p, 33)), [(BODY, SECOND, 2, 9)])
        self.assertEqual(health(p)[0], 22)
        self.assertEqual(encounters(advance(p, 34)), [(BODY, SPLASH, 2, 9)])
        self.assertEqual(health(p)[0], 13)
        self.assertEqual(advance(p, 35), [])
        self.assertIn(0x019270, p.trace)
        self.assertEqual(state(p, SPLASH), (1, 10, 4, 1))
        self.assertEqual(advance(p, 36), [])
        self.assertEqual(p.word(SPLASH), 0)
        p = fork(samples(True)[40])
        insert(p, BODY, position(p, SPLASH), actor=GUARD)
        cells = advance(p, 41)
        self.assertEqual([(c.weapon, c.row, c.response) for c in cells], [(SPLASH, 2, 9), (SECOND, 13, 128)])
        self.assertEqual((health(p)[0], state(p, SECOND)), (22, (1, 4, 0, 1)))

    def test_charged_splash_same_visit_and_pending_removal(self):
        for hp in ((12, 1), (1, 12)):
            p = trial(True, hp, 40, SPLASH)
            expected = [(BODY, SPLASH, 2, 9)]
            if hp[0] == 1:
                expected.append((OTHER, SPLASH, 6, 9))
            self.assertEqual(encounters(advance(p, 41)), expected)
            self.assertEqual(health(p), (0, 3) if hp[0] == 1 else (3, 1))
            self.assertEqual(advance(p, 42), [])
        for charged, start, slot, final, amount in (
                (False, 75, SECOND, 80, 5), (True, 40, SPLASH, 42, 9)):
            p = fork(lethal(charged, start, slot))
            xy = position(p, slot)
            for t in range(start + 2, final):
                advance(p, t)
            q = fork(p)
            insert(q, OTHER, xy)
            cells = advance(q, final)
            self.assertEqual(encounters(cells), [(OTHER, slot, 10, amount)])
            if charged:
                self.assertEqual(cells[0].display, 1)
            self.assertEqual(advance(p, final), [])
            insert(p, OTHER, xy)
            cells = advance(p, final + 1)
            self.assertEqual(encounters(cells), [] if charged else [(OTHER, DROPS[1], 2, 5)])
            self.assertEqual(p.word(slot), 0)

    def test_reused_earlier_slot_precedes_its_own_initialization(self):
        p = fork(lethal(True))
        for t in range(3, 32):
            self.assertEqual(advance(p, t), [])
        self.assertEqual(state(p, W), (1, 10, 0, 0))
        self.assertEqual((p.word(W + 32), p.byte(W + 62)), (0xB875, 1))

        def reuse(distance=0, gate=0, profile=0xB875):
            q = fork(p)
            q.put(W + 48, gate)
            q.put(W + 32, profile, 2)
            insert(q, OTHER, (2419 + distance, 1451))
            cells = advance(q, 32)
            self.assertLess(q.trace.index(0x01961C), q.trace.index(0x019634))
            self.assertNotIn(0x01948A, q.trace)
            self.assertEqual((q.byte(W + 11), q.word(W + 32), position(q, W)), (7, profile, (2419, 1451)))
            self.assertEqual(counts(q), (1, 1))
            return q, cells

        def counts(q):
            return q.byte(PLAYER + 0x35), q.byte(PLAYER + 0x7D)

        q, rows = reuse(27)
        self.assertEqual(encounters(rows), [(OTHER, W, 0, 9)])
        q, rows = reuse(28)
        self.assertEqual((rows, health(q)), ([], (0, 12)))
        self.assertEqual(encounters(advance(q, 33)), [(OTHER, W, 2, 9)])
        self.assertIn(0x019529, q.trace)
        self.assertEqual((q.word(W + 32), counts(q)), (0xB889, (2, 2)))
        _, rows = reuse(28, profile=0xB889)
        self.assertEqual(encounters(rows), [(OTHER, W, 0, 9)])
        q, rows = reuse(gate=1)
        self.assertEqual(encounters(rows), [(OTHER, SECOND, 2, 9)])
        self.assertEqual(encounters(advance(q, 33)), [(OTHER, W, 2, 9)])
        self.assertEqual(counts(q), (2, 2))

        q, rows = reuse()
        self.assertEqual(encounters(rows), [(OTHER, W, 0, 9)])
        self.assertEqual((rows[0].display, rows[0].gate, health(q)), (0, 0, (0, 3)))
        self.assertEqual((state(q, W), q.byte(W + 19), q.byte(W + 15)), ((1, 8, 0, 1), 1, 0))
        self.assertEqual(encounters(advance(q, 33)), [(OTHER, SECOND, 2, 9)])
        self.assertEqual((health(q), counts(q)), ((0, 0), (1, 1)))
        self.assertIn(0x01960D, q.trace)
        self.assertNotIn(0x019615, q.trace)
        self.assertEqual((q.byte(W + 19), q.byte(W + 15)), (241, 255))
        for t in range(34, 274):
            _input(q, t, 0)
            self.assertEqual(q.byte(W + 19), 274 - t)
            self.assertEqual(q.byte(W + 1), 8 if t < 273 else 10)
            self.assertEqual(counts(q), (1, 1) if t < 63 else (0, 0))
        self.assertIn(0x0192C2, q.trace)
        _input(q, 274, 0)
        self.assertIn(0x01961C, q.trace)
        self.assertEqual((q.word(W), q.word(SECOND), counts(q)), (0, 0, (255, 255)))
        self.assertEqual(q.byte(PLAYER + 0x67), 2)
        for count, charged_count, branch, shot in (
                (255, 255, 0x04A416, 0), (255, 0, 0x04A416, 0),
                (0, 255, 0x04A438, 0), (0, 0, 0x04A456, 7)):
            z = fork(q)
            z.put(0x1F1E, 0)  # $00:D973 lies before the isolated tick.
            z.put(PLAYER + 0x35, count)
            z.put(PLAYER + 0x7D, charged_count)
            _input(z, 275, 0x40, 0x40)
            self.assertIn(branch, z.trace)
            if count:
                self.assertNotIn(0x04A418, z.trace)
            self.assertEqual(z.byte(W + 10) if z.byte(W) else 0, shot)


if __name__ == "__main__":
    unittest.main()
