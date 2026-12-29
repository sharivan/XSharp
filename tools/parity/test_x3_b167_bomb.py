"""B167. X3 Parasitic Bomb contact during the link and wrap, before carrier motion."""

from functools import cache
import os
import unittest

import annotated_routines as asm
from test_x3_bank01_successors import W, _idle, _input
from test_x3_b167_acid import fork, insert, position, state
from test_x3_b167_blade import advance, encounters
from test_x3_b167_fang import BODY, OTHER, health

ROTOR = 0x1318


@cache
def launch(right=False):
    p = _idle(asm.load_game("X3"), 4)
    _input(p, 1, 0x40 | right, 0x40 | right)
    if (position(p, W), p.byte(W + 10), p.word(W + 32), p.word(0x1FBD)) != (
        (2509 if right else 2481, 1435), 8, 0xB925, 0xDB00,
    ):
        raise ValueError("Unexpected Parasitic Bomb launch")
    return p


def crabs(*hp):
    p = fork(launch())
    for slot, value in zip((BODY, OTHER), hp):
        insert(p, slot, position(p, W), value)
    return p


def earth(*points):
    """Let the normal enemy pass initialize each $06 and allocate its own $03."""
    p = fork(launch())
    for slot, (x, y) in zip((BODY, OTHER), points):
        p.put(slot, 1)
        p.put(slot + 10, 6)
        p.put(slot + 5, x, 2)
        p.put(slot + 8, y, 2)
    return p


def dispatch(p):
    return [pc for pc in p.trace if pc in (
        0x019761, 0x01976D, 0x0197BC, 0x04EBB0, 0x0799DE, 0x04CF0E, 0x04D00E, 0x02DE6E,
    )]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class BombContacts(unittest.TestCase):
    def test_ordinary_pair_and_one_visit_later(self):
        for hp, result, modes in (
            ((12, 12), (10, 12), (2,)), ((2, 12), (0, 10), (2, 6)),
            ((12, 2), (10, 2), (2,)), ((2, 2), (0, 0), (2, 6)),
        ):
            p = crabs(*hp)
            cells = advance(p, 2)
            self.assertEqual(encounters(cells), [(s, W, m, 2) for s, m in zip((BODY, OTHER), modes)])
            self.assertTrue(all((c.cell, c.column, c.gate) == (0x06E565, 8, 0) for c in cells))
            self.assertEqual(health(p), result)
            self.assertEqual(state(p, W), (1, 6, 0, 0) if hp == (2, 2) else (1, 8, 0, 1))
        p = crabs(1)
        self.assertEqual(encounters(advance(p, 2)), [(BODY, W, 2, 2)])
        self.assertEqual(state(p, W), (1, 6, 0, 0))
        insert(p, OTHER, position(p, W), 12)
        self.assertEqual(encounters(advance(p, 3)), [(OTHER, W, 10, 2)])
        self.assertEqual((health(p), state(p, W)), ((0, 10), (1, 8, 0, 1)))

    def test_zero_reflect_and_skipped_first(self):
        for row, held, receiver, amount, mode, marked in (
            (13, 0, BODY, 0, 8, 140), (7, 0, BODY, 128, 4, 12), (2, 1, OTHER, 2, 8, 12),
        ):
            p = crabs(12, 12)
            p.put(BODY + 40, row)
            p.put(BODY + 48, held)
            self.assertEqual(encounters(advance(p, 2)), [(receiver, W, 2, amount)])
            self.assertEqual((p.byte(BODY + 39), state(p, W)), (marked, (1, mode, 0, 1)))
            self.assertFalse(advance(p, 3))
            self.assertEqual(health(p), (12, 10 if held else 12))

    def test_mode_four_decodes_with_byte_accumulator_in_both_directions(self):
        for right, dx in ((False, -3), (True, 3)):
            start = launch(right)
            self.assertIn(0x0196FB, start.trace)
            p = fork(start)
            x, y = position(p, W)
            insert(p, BODY, (x, y), 12)
            p.put(BODY + 40, 7)
            self.assertEqual(encounters(advance(p, 2)), [(BODY, W, 2, 128)])
            self.assertIn(0x04CFEC, p.trace)
            self.assertEqual((position(p, W), state(p, W)), ((x + dx, y), (1, 4, 0, 1)))
            self.assertFalse(advance(p, 3))
            path = [k for k in p.executed if 0x01974E <= k[0] < 0x019761]
            self.assertEqual(path, [(a, 0x30) for a in (
                0x01974E, 0x019750, 0x019752, 0x019754, 0x019756, 0x01975A, 0x01975C, 0x01975F,
            )])
            self.assertEqual([p.executed[k].mnemonic for k in path],
                             ["LDA", "STA", "LDA", "EOR", "SBC", "LDA", "SBC", "BRA"])
            self.assertEqual((position(p, W), state(p, W)), ((x + dx, y), (1, 2, 0, 1)))
            self.assertEqual((p.word(W + 26), p.word(W + 28)), (dx * 256 & 65535, 0))
            self.assertFalse(advance(p, 4))
            self.assertIn(0x019744, p.trace)
            self.assertEqual((position(p, W), state(p, W)), ((x + 2 * dx, y), (1, 2, 0, 1)))

    def test_live_rotor_and_body_reverse_roles_with_horizontal_spacing(self):
        for left, hit, first, second, last_y in (
            (2481, 4, BODY, ROTOR, 1433), (2440, 7, ROTOR, BODY, 1430),
        ):
            p = earth((left, 1435))
            for t in range(2, hit):
                self.assertFalse(advance(p, t))
                if t == 3:
                    self.assertEqual((p.word(BODY + 60), p.byte(BODY + 14), p.byte(ROTOR + 14)), (ROTOR, 129, 0))
            cells = advance(p, hit)
            self.assertEqual(encounters(cells), [(first, W, 2, 130)])
            self.assertEqual((cells[0].cell, cells[0].column), (0x06E58B, 8))
            anchor = [0x04CF0E, 0x04D00E]
            self.assertEqual(dispatch(p), [0x04EBB0, 0x0799DE] + anchor if first == BODY else
                             [0x04EBB0, *anchor, 0x0799DE])
            self.assertEqual((state(p, W), p.byte(W + 3), p.word(W + 56)), ((1, 6, 255, 0), 2, first))
            self.assertEqual((p.byte(first + 1), p.word(first + 51)), (10, W))
            self.assertEqual((p.byte(BODY + 39), p.byte(ROTOR + 39)), (5, 12))
            cells = advance(p, hit + 1)
            self.assertEqual(encounters(cells), [(second, W, 0, 15)])
            self.assertEqual((cells[0].cell, cells[0].column, cells[0].gate), (0x06E5A1, 30, 0))
            self.assertEqual(dispatch(p), [0x019761, 0x01976D] + (
                [0x04EBB0, 0x04CF0E, 0x02DE6E] if first == BODY else [0x02DE6E, 0x0799DE, 0x04CF0E]))
            self.assertEqual((state(p, W), p.word(W + 32), position(p, W)), ((65, 6, 0, 0), 0xB925, (left, last_y)))
            self.assertEqual((p.byte(second + 1), p.byte(second + 39)), (4, 128))
            for t in range(hit + 2, 12):
                self.assertFalse(advance(p, t))
                if t == hit + 2:
                    self.assertEqual(state(p, W), (65, 10, 0, 1))
                if t == hit + 4:
                    self.assertEqual(p.word(W), 0)
                if t == 8 and first == BODY:
                    self.assertEqual((p.word(BODY), p.byte(BODY + 39)), (0x0401, 5))
                if t == 10:
                    self.assertEqual((p.word(BODY), p.word(ROTOR)), (0, 0))

    def test_one_bomb_two_captures_and_two_rotors(self):
        for points in (((2481, 1435), (2482, 1434)), ((2482, 1434), (2481, 1435))):
            p = earth(*points)
            for t in (2, 3):
                self.assertFalse(advance(p, t))
            self.assertEqual(encounters(advance(p, 4)), [(BODY, W, 2, 130), (OTHER, W, 6, 130)])
            self.assertEqual((p.word(BODY + 51), p.word(OTHER + 51), p.word(W + 56)), (W, W, OTHER))
            self.assertEqual(dispatch(p).count(0x04D00E), 2)
            last = position(p, OTHER)
            self.assertNotEqual(position(p, BODY), last)
            self.assertEqual(encounters(advance(p, 5)), [(ROTOR, W, 0, 15), (ROTOR + 64, W, 6, 15)])
            self.assertEqual([position(p, s) for s in (BODY, OTHER, W)], [last] * 3)
            self.assertEqual(dispatch(p).count(0x02DE6E), 2)
            self.assertEqual([p.byte(s + 39) for s in (BODY, OTHER, ROTOR, ROTOR + 64)], [5, 5, 128, 128])

    def test_gate_is_open_through_the_wrap_before_geometry_changes(self):
        p = earth((2481, 1435))
        for t in range(2, 5):
            advance(p, t)
        for t in range(5, 33):
            if t in (5, 6, 31, 32):
                q = fork(p)
                cells = advance(q, t)
                self.assertEqual(encounters(cells), [(ROTOR, W, 0 if t == 5 else 2, 15)])
                self.assertEqual(q.word(W + 32), 0xB92F if t == 32 else 0xB925)
            # Only this continuation supplies a receiver hold. Never edit the weapon.
            p.put(ROTOR + 48, 1)
            self.assertFalse(advance(p, t))
            self.assertEqual((p.byte(W + 10), p.byte(W + 48), p.byte(ROTOR + 39)), (30, 0, 12))
            self.assertEqual(state(p, W), (65, 0 if t == 5 else 2, 2 if t == 32 else 0, 0))
            p.put(ROTOR + 48, 0)
        self.assertIn(0x0197FF, p.trace)
        self.assertEqual(encounters(advance(p, 33)), [(ROTOR, W, 2, 15)])


if __name__ == "__main__":
    unittest.main()
