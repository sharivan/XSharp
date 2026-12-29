"""B167. X3 Spinning Blade interaction with live ordinary enemy controllers."""

from functools import cache
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from test_x3_bank01_successors import _blade, _idle, _input, PLAYER, SECOND, W
from test_x3_b167_fang import BODY, OTHER, health, read_cells
from test_x3_frost_scan import tick

CABLE = SECOND + 64
CRAB = 0x11
GUARD = 0x2D


@cache
def launch(charged, right=False):
    p = _idle(asm.load_game("X3"), 8)
    if charged:
        p.put(PLAYER + 0x59, 4)
        if right:
            p.put(0x1E5D, 2370, 2)
        _input(p, 1, 0x40 | right)
        if not {0x01B48E, 0x01B490} <= set(p.trace):
            raise ValueError("Missing charged-disc acceleration setup")
    else:
        p = _blade(p)
    for t in range(2, 22 if charged else 6):
        _input(p, t, 0x40)
    return p


def ready(charged, actors=(CRAB,), *, right=False, hp=None):
    base = launch(charged, right)
    p = Probe(base.image, db=6)
    p._ram.update(base._ram)
    for index, actor in enumerate(actors):
        slot = BODY + index * 64
        p.put(slot, 1)
        p.put(slot + 10, actor)
        for offset in (5, 8):
            p.put(slot + offset, p.word(W + offset), 2)
        p.d = slot
        p.run({CRAB: 0x07B68F, GUARD: 0x07F1AD}[actor], limit=5000)
        if hp is not None:
            p.put(slot + 39, hp[index])
    return p


def advance(p, t):
    p.put(PLAYER + 0x37, 0x40)
    p.put(PLAYER + 0x3B, 0)
    return read_cells(p, lambda: tick(p, t))


def modes(p):
    return tuple(p.byte(slot + 1) for slot in (W, SECOND, CABLE))


def encounters(cells):
    return [(c.receiver, c.weapon, c.mode, c.response) for c in cells]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class BladeContacts(unittest.TestCase):
    def test_normal_pair_debits_one_weapon_per_survivor(self):
        p = ready(False, (CRAB, CRAB))
        self.assertEqual((p.word(W + 32), p.word(SECOND + 32)), (0xB9BC, 0xB9BC))
        self.assertEqual(encounters(advance(p, 6)), [(BODY, W, 2, 9), (OTHER, SECOND, 2, 9)])
        self.assertLess(p.trace.index(0x00D9A1), p.trace.index(0x07B72D))
        self.assertEqual((health(p), modes(p)), ((3, 3), (8, 8, 0)))
        self.assertEqual(tuple(p.byte(s + 48) for s in (W, SECOND, BODY, OTHER)), (1, 1, 0, 0))
        self.assertEqual(advance(p, 7), [])
        self.assertEqual((p.trace.count(0x01A150), modes(p), p.byte(PLAYER + 0x35)), (2, (10, 10, 0), 2))
        self.assertEqual(advance(p, 8), [])
        self.assertEqual((p.trace.count(0x01A182), p.byte(PLAYER + 0x35)), (2, 0))
        self.assertEqual((p.word(W), p.word(SECOND)), (0, 0))

    def test_normal_early_kill_preserves_the_peer(self):
        p = ready(False, (CRAB, CRAB), hp=(1, 12))
        self.assertEqual(encounters(advance(p, 6)), [(BODY, W, 2, 9), (OTHER, W, 6, 9)])
        self.assertEqual((health(p), modes(p)), ((0, 3), (8, 2, 0)))
        self.assertEqual(encounters(advance(p, 7)), [(OTHER, SECOND, 2, 9)])
        self.assertEqual((health(p), modes(p)), ((0, 0), (10, 6, 0)))
        p = ready(False, (CRAB, CRAB), hp=(12, 1))
        self.assertEqual(encounters(advance(p, 6)), [(BODY, W, 2, 9), (OTHER, SECOND, 2, 9)])
        self.assertEqual((health(p), modes(p)), ((3, 0), (8, 6, 0)))
        cells = advance(p, 7)
        self.assertEqual(encounters(cells), [(BODY, SECOND, 10, 9)])
        self.assertEqual((health(p), modes(p)), ((0, 0), (10, 6, 0)))
        self.assertLess(p.trace.index(0x01A150), p.trace.index(0x04CF60))

    def test_pending_removal_with_and_without_an_earlier_weapon_gate(self):
        for gate in (0, 1):
            p = ready(False, (CRAB, CRAB), hp=(12, 1))
            advance(p, 6)
            p.put(SECOND + 14, 0)
            p.put(SECOND + 48, gate)
            cells = advance(p, 7)
            self.assertEqual([(c.weapon, c.mode, c.display) for c in cells], [] if gate else [(SECOND, 10, 0)])
            self.assertEqual((health(p)[0], p.byte(SECOND + 1)), (3, 10) if gate else (0, 6))
            self.assertEqual(advance(p, 8), [])
            self.assertEqual(p.byte(SECOND + 1), 0 if gate else 10)
            self.assertEqual(p.byte(PLAYER + 0x35), 0 if gate else 1)
            self.assertEqual(advance(p, 9), [])
            self.assertEqual(p.word(SECOND), 0)

    def test_normal_recontact_is_a_different_disc(self):
        for actor, expected in ((CRAB, (3, 0)), (GUARD, (22, 13))):
            p = ready(False, (actor,))
            self.assertEqual(encounters(advance(p, 6)), [(BODY, W, 2, 9)])
            self.assertEqual(health(p)[0], expected[0])
            self.assertEqual(encounters(advance(p, 7)), [(BODY, SECOND, 2, 9)])
            self.assertEqual(health(p)[0], expected[1])

    def test_charged_kills_keep_the_disc_attached(self):
        p = ready(True, (CRAB, CRAB))
        self.assertEqual(tuple(p.byte(s + 10) for s in (W, SECOND, CABLE)), (19, 19, 19))
        self.assertEqual(tuple(p.byte(s + 11) for s in (W, SECOND, CABLE)), (0, 1, 2))
        self.assertEqual(tuple(p.byte(s + 48) for s in (W, SECOND, CABLE)), (0, 1, 1))
        self.assertEqual(tuple(p.word(s + 32) for s in (W, SECOND, CABLE)), (0xBA82, 0, 0))
        self.assertEqual(encounters(advance(p, 22)), [(BODY, W, 2, 30), (OTHER, W, 6, 30)])
        self.assertEqual(p.trace.count(0x04CF60), 2)
        self.assertEqual(p.trace.count(0x01B753), 1)
        self.assertLess(p.trace.index(0x07B72D), p.trace.index(0x00D9E7))
        self.assertEqual((health(p), modes(p)), ((0, 0), (2, 2, 2)))
        self.assertEqual((p.byte(W + 48), p.word(W + 5), p.word(W + 8)), (0, 2401, 1435))
        self.assertEqual(advance(p, 23), [])
        self.assertEqual((modes(p), p.byte(0x1F35), p.byte(PLAYER + 0x35)), ((2, 2, 2), 3, 3))

    def test_charged_survivor_ends_the_hold_in_either_order(self):
        for reverse in (False, True):
            for synthetic in (False, True):
                order = (CRAB, GUARD) if reverse else (GUARD, CRAB)
                hp = (12, 31) if reverse else (31, 12)
                p = ready(True, (CRAB, CRAB), hp=hp) if synthetic else ready(True, order)
                self.assertEqual(health(p), hp)
                cells = advance(p, 22)
                expected = [(BODY, W, 2, 30)] + ([(OTHER, W, 6, 30)] if reverse else [])
                self.assertEqual(encounters(cells), expected)
                self.assertTrue(all((c.row, c.column, c.cell) == (2, 19, 0x06E570) for c in cells))
                self.assertEqual(health(p), (0, 1) if reverse else (1, 12))
                self.assertEqual((modes(p), p.byte(W + 48), p.byte(0x1F35)), ((8, 10, 10), 1, 3))
                self.assertEqual(p.trace.count(0x01B53A), 2)
                self.assertEqual(advance(p, 23), [])
                self.assertEqual((modes(p), p.byte(0x1F35), p.byte(PLAYER + 0x35)), ((8, 0, 0), 1, 1))
                self.assertEqual(p.trace.count(0x01B7A9), 2)
                self.assertEqual(health(p), (0, 1) if reverse else (1, 12))

    def test_reflection_and_zero_also_release_the_disc(self):
        for row, value, mode in ((1, 0, 8), (13, 128, 4)):
            p = ready(True)
            p.put(BODY + 40, row)
            self.assertEqual(encounters(advance(p, 22)), [(BODY, W, 2, value)])
            self.assertIn(0x04CF24 if not value else 0x04CFEC, p.trace)
            self.assertEqual((modes(p), health(p)[0]), ((mode, 10, 10), 12))
            self.assertEqual((p.byte(W + 48), p.byte(W + 2)), (1, 8))
            self.assertEqual(advance(p, 23), [])
            self.assertEqual((p.word(W + 5), p.word(W + 8)), (2415, 1419))

    def test_outbound_acceleration_is_applied_on_each_response_tick(self):
        for right in (False, True):
            for zero in (False, True):
                p = ready(True, (GUARD,), right=right)
                self.assertEqual(p.word(W + 30), 0xE000)
                if zero:
                    p.put(W + 31, 0)
                x = (2589 if right else 2401) * 256
                velocity = (-2048 if right else 2048) - (0 if zero else 224)
                for i in range(4):
                    cells = advance(p, 22 + i)
                    self.assertEqual(len(cells), int(i == 0))
                    points = (0x01B75C, 0x01B765, 0x01B76B, 0x01B689, 0x02D715)
                    self.assertEqual(tuple(pc for pc in p.trace if pc in points), points)
                    self.assertEqual((p.word(W + 26), p.word(W + 28)), (velocity & 65535, 2048))
                    self.assertEqual(p.word(W + 5) * 256 + p.byte(W + 4), x + (i + 1) * velocity)
                    self.assertEqual(p.word(W + 8), 1435 - 8 * (i + 1))

    def test_released_disc_retirement_waits_for_the_next_two_walks(self):
        p = ready(True, (GUARD,))
        hits = []
        for t in range(22, 48):
            if advance(p, t):
                hits.append(t)
            if t in (45, 46, 47):
                self.assertEqual((p.byte(W + 1), p.byte(W + 14), p.byte(0x1F35)),
                                 {45: (8, 0, 1), 46: (10, 0, 1), 47: (0, 0, 0)}[t])
                self.assertEqual(p.byte(PLAYER + 0x35), int(t < 47))
        self.assertEqual(hits, [22])
        self.assertIn(0x01B7A9, p.trace)
        self.assertEqual(p.word(W), 0)


if __name__ == "__main__":
    unittest.main()
