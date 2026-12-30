"""B167. X3 charged Parasitic Bomb lock ownership and order of the actual HP reads."""

from functools import cache
import os
import unittest

import annotated_routines as asm
from test_x3_bank01_successors import PLAYER, W, SECOND, _idle, _input
from test_x3_b167_acid import fork, insert, position, state
from test_x3_b167_blade import advance, encounters
from test_x3_b167_fang import BODY, OTHER, health

BEE, LATER = W + 4 * 64, W + 5 * 64
POINT = 2412, 1435
ENERGY = 0x1FBD


@cache
def route():
    """Supply the charge fields once. The player and all weapon records then run in slot order."""
    p = _idle(asm.load_game("X3"), 4)
    for offset, value in ((0x58, 8), (0x5B, 1), (0x8E, 1), (0x8F, 1)):
        p.put(PLAYER + offset, value)
    _input(p, 1, 0x40)
    if p.trace.count(0x04B78D) != 4:
        raise ValueError("Expected four native cursor requests")
    snapshots = {1: fork(p)}
    insert(p, BODY, POINT, 12)
    insert(p, OTHER, POINT, 12)
    for t in range(2, 53):
        if advance(p, t):
            raise ValueError(f"Early bee contact at visit {t}")
        if t in (2, 3, 7, 17, 23, 33, 34, 39, 40, 44, 50, 51, 52):
            snapshots[t] = fork(p)
    return snapshots


def link(p, slot):
    return p.byte(slot + 2), p.word(slot + 12), p.byte(slot + 48)


def scan(p, t):
    cells = advance(p, t)
    if any((c.column, c.gate, c.mode) not in ((17, 0, 2), (17, 0, 6), (17, 0, 10)) for c in cells):
        raise ValueError(f"Unexpected column, gate or incoming mode on visit {t}")
    return cells


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class BeeContacts(unittest.TestCase):
    def test_reservation_and_spend_are_separate(self):
        r = route()
        self.assertEqual([position(r[1], W + k * 64) for k in range(4)],
                         [(2479, 1419), (2479, 1459), (2511, 1419), (2511, 1459)])
        for t, s, target in ((3, W, BODY), (7, SECOND, OTHER)):
            self.assertEqual(link(r[t], s), (2, target, 1))
        for t, s, target in ((17, W, BODY), (23, SECOND, OTHER)):
            self.assertEqual((link(r[t], s), position(r[t], s)), ((4, target, 1), POINT))
        for t, s, child in ((34, W, BEE), (40, SECOND, LATER)):
            self.assertEqual((r[t - 1].byte(s + 2), r[t - 1].byte(child)), (6, 0))
            self.assertEqual((r[t].byte(s + 2), link(r[t], child)), (8, (12, s, 1)))
            self.assertEqual(position(r[t], child), (2481, 1435))
        self.assertEqual([r[t].word(ENERGY) for t in (1, 33, 34, 39, 40)], [0x5C00, 0x5C00, 0xDB00, 0xDB00, 0xDA00])
        self.assertEqual(link(r[44], BEE), (14, W, 1))
        self.assertEqual(link(r[50], LATER), (14, SECOND, 1))
        self.assertEqual((position(r[51], BEE), position(r[52], BEE)), ((2428, 1435), (2424, 1435)))

    def test_reserved_second_target_is_no_guarantee_of_second_debit(self):
        for hp, first, second in (
            ((12, 12), (7, 12), (2, 12)),
            ((5, 12), (0, 7), (0, 2)),
            ((12, 5), (7, 5), (2, 5)),
            ((6, 12), (1, 12), (0, 7)),
        ):
            p = fork(route()[52])
            p.put(BODY + 39, hp[0])
            p.put(OTHER + 39, hp[1])
            for t in range(53, 61):
                cells = scan(p, t)
                self.assertTrue(all((c.row, c.cell, c.response) == (2, 0x06E56E, 5) for c in cells))
                if t in (53, 59):
                    self.assertLess(p.trace.index(0x01AEDC), p.trace.index(0x04CF0E))
                    child = BEE if t == 53 else LATER
                    expected = first if t == 53 else second
                    pair = [(BODY, child, 2, 5)]
                    if (t, hp[0]) in ((53, 5), (59, 6)):
                        pair.append((OTHER, child, 6, 5))
                    if (t, hp[0]) == (59, 5):
                        pair = [(OTHER, child, 2, 5)]
                    self.assertEqual(encounters(cells), pair)
                    self.assertEqual((health(p), state(p, child)), (expected, (1, 8, 0, 1)))
                    self.assertEqual(position(p, child), (2420, 1435))
                else:
                    self.assertFalse(cells)
                    self.assertEqual(health(p), first if t < 59 else second)

    def test_old_position_opens_the_gate_and_only_lethal_allows_late_entry(self):
        for x in (2427, 2428):
            p = fork(route()[52])
            p.put(BEE + 5, x, 2)
            cells = scan(p, 53)
            self.assertEqual(position(p, BEE), (x - 4, 1435))
            self.assertEqual(encounters(cells), [(BODY, BEE, 2, 5)] if x == 2427 else [])
            self.assertEqual(0x01AEDC in p.trace, x == 2427)
            if x == 2427:
                self.assertLess(p.trace.index(0x01AEDC), p.trace.index(0x01AEF4))
            else:
                self.assertEqual(encounters(scan(p, 54)), [(BODY, BEE, 2, 5)])
        for hp in (1, 12):
            p = fork(route()[52])
            p.put(BODY + 39, hp)
            p.put(OTHER + 5, 2352, 2)
            self.assertEqual(encounters(scan(p, 53)), [(BODY, BEE, 2, 5)])
            self.assertEqual(state(p, BEE), (1, 6, 14, 0) if hp == 1 else (1, 8, 0, 1))
            p.put(OTHER + 5, 2412, 2)
            self.assertEqual(encounters(scan(p, 54)), [(OTHER, BEE, 10, 5)] if hp == 1 else [])
            self.assertEqual(health(p), (0, 7) if hp == 1 else (7, 12))
            self.assertEqual((state(p, BEE), p.byte(BEE + 14)),
                             ((1, 8 if hp == 1 else 10, 0, 1), 1))

    def test_hold_zero_display_refresh_and_deflection(self):
        for slot, offset, value, receiver, amount in (
            (BODY, 48, 1, OTHER, 5), (BODY, 40, 1, BODY, 0),
            (BODY, 14, 0, BODY, 5), (W, 14, 0, BODY, 5), (BODY, 40, 7, BODY, 128),
        ):
            p = fork(route()[52])
            p.put(slot + offset, value)
            self.assertEqual(encounters(scan(p, 53)), [(receiver, BEE, 2, amount)])
            mode = 4 if amount == 128 else 8
            self.assertEqual(state(p, BEE), (1, mode, 0, 1))
            self.assertEqual(health(p), (12, 12) if amount != 5 else (12, 7) if receiver == OTHER else (7, 12))
            if offset == 14:
                self.assertEqual(p.byte(slot + offset), 129)
            if mode == 4:
                for t in range(54, 60):
                    self.assertEqual(encounters(scan(p, t)), [(BODY, LATER, 2, 128)] if t == 59 else [])
                    self.assertIn(0x01AF0D, p.trace)
                self.assertEqual((position(p, BEE), state(p, BEE)), ((2420, 1437), (1, 4, 1, 1)))

    def test_release_just_before_first_gate_does_not_cancel_these_two_children(self):
        from test_x3_b167_fang import read_cells
        from test_x3_frost_scan import tick

        p = fork(route()[52])
        for t in range(53, 60):
            p.put(PLAYER + 0x37, 0)
            p.put(PLAYER + 0x3B, 0)
            cells = read_cells(p, lambda: tick(p, t))
            expected = {53: [(BODY, BEE, 2, 5)], 59: [(BODY, LATER, 2, 5)]}
            self.assertEqual(encounters(cells), expected.get(t, []))
        self.assertEqual((health(p), p.word(W)), ((2, 12), 0))


if __name__ == "__main__":
    unittest.main()
