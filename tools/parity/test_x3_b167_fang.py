"""B167. Two X3 ordinary receivers, early and late Tornado Fang passes."""

from copy import deepcopy
from functools import cache
import os
from typing import NamedTuple
import unittest

import annotated_routines as asm
import test_x3_crablaster_charged as arm
from test_x3_crablaster_drill import BODY, PLAYER, W, frame, initial

OTHER = BODY + 0x40
BASE = 0x06E4A5


class Lookup(NamedTuple):
    receiver: int
    weapon: int
    row: int
    column: int
    cell: int
    response: int
    display: int
    mode: int
    gate: int


@cache
def prepared(charged):
    if charged:
        p = deepcopy(arm.ChargedReceiver.prepared())
        arm.visit(p, 1, 2012)
    else:
        p = initial(asm.load_game("X3"))
        for t in range(-42, 0):
            frame(p, t)
        for offset, value in ((0, 1), (10, 14), (4, 168)):
            p.put(W + offset, value)
        p.put(PLAYER + 0x35, 1)
    return p


def pair(charged, hp=12, second=0):
    """Duplicate an initialized body only in the two-receiver experiments."""
    p = deepcopy(prepared(charged))
    if second:
        for k in range(64):
            p.put(OTHER + k, p.byte(BODY + k))
        p.put(OTHER + 39, second)
    elif p.byte(OTHER):
        raise ValueError("Unexpected second receiver")
    p.put(BODY + 39, hp)
    return p


def read_cells(p, operation):
    """Observe only response reads in the US X3 scanner."""
    read = p.byte
    entries = []

    def observe(address):
        value = read(address)
        if p.trace and p.trace[-1] == 0x04CF0E:
            if (p.db, p.m, p.ix, address) != (6, 8, 16, BASE + p.y):
                raise ValueError("Unexpected lookup bank, width or offset")
            entries.append(Lookup(p.d, p.x, read(p.d + 40), read(p.x + 10),
                                  address, value, read(p.x + 14), read(p.x + 1), read(p.x + 48)))
        return value

    p.byte = observe
    try:
        operation()
    finally:
        del p.byte
    return entries


def post_player(p, t, *, weapon_display=None):
    """Supply the clocks and run both ordering tests around the live enemy walk."""
    for a in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0x09D3):
        p.put(a, 0)
    p.put(0x09CB, t)
    p.put(0x09CC, t)
    p.d = 0
    p.trace = []

    def execute():
        pc = 0x00D992
        prefix = []
        if weapon_display is not None:
            p.run(pc, stop=(0x00D9CB,), limit=22000)
            if p.pc != 0x00D9CB:
                raise ValueError("Did not reach the enemy gate")
            prefix = p.trace.copy()
            p.put(W + 14, weapon_display)
            pc = p.pc
        p.run(pc, stop=(0x00D9F7,), limit=22000)
        p.trace[:0] = prefix
        if p.pc != 0x00D9F7:
            raise ValueError("Incomplete actor walk")

    return read_cells(p, execute)


def health(p):
    return tuple(p.byte(a + 39) & 127 for a in (BODY, OTHER))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class FangWalk(unittest.TestCase):
    def test_two_receivers_reverse_the_lethal_and_surviving_slots(self):
        for charged, power, column in ((False, 2, 0x0E), (True, 6, 0x17)):
            for first, second in ((12, 12), (2, 12), (12, 2), (6, 12), (12, 6), (2, 2)):
                with self.subTest(charged=charged, hp=(first, second)):
                    p = pair(charged, first, second)
                    self.assertEqual(p.word(BASE + 4), 0xB8)
                    cells = post_player(p, 2 * charged)
                    self.assertEqual((p.word(W + 5), p.word(W + 8)), (1978, 1169) if charged else (1947, 1163))
                    self.assertEqual(p.trace.count(0x07B68F), 2)
                    self.assertEqual(p.trace.count(0x07B72D), 2)
                    self.assertEqual((0x00D9A1 in p.trace, 0x00D9E7 in p.trace), (not charged, charged))
                    weapon_pc = 0x01BE58 if charged else 0x01A9F6
                    self.assertEqual(p.trace.count(weapon_pc), 1)
                    self.assertEqual(p.trace.index(weapon_pc) > p.trace.index(0x07B68F), charged)
                    lethal = first <= power
                    survivor = BODY if not lethal else OTHER if second > power else 0
                    self.assertEqual(health(p), (max(0, first - power), max(0, second - power) if lethal else second))
                    targets = [BODY, OTHER] if lethal else [BODY]
                    self.assertEqual([c.receiver for c in cells], targets)
                    for c in cells:
                        self.assertEqual((c.weapon, c.row, c.column, c.cell, c.response, c.gate),
                                         (W, 2, column, 0x06E55D + column, power, 0))
                        if c.receiver == OTHER:
                            self.assertEqual(c.mode, 6)
                    self.assertEqual(p.trace.count(0x04CF60), len(cells) - bool(survivor))
                    self.assertEqual(p.trace.count(0x04CF57), int(bool(survivor)))
                    self.assertEqual(p.trace.count(0x04CF91), int(bool(survivor)))
                    self.assertEqual(p.word(W + 56), survivor)
                    self.assertEqual(tuple(p.byte(a + 48) for a in (BODY, OTHER)),
                                     tuple(16 if a == survivor else 0 for a in (BODY, OTHER)))
                    self.assertEqual((p.byte(W + 1), p.byte(W + 48)),
                                     (2, 0) if charged else (8, 1) if survivor else (6, 0))
                    self.assertTrue(p.byte(W))
                    post_player(p, 2 * charged + 1)
                    if charged:
                        self.assertEqual(health(p), (max(0, first - power), max(0, second - power)))
                    else:
                        self.assertEqual(p.trace.count(0x01AC1D), 1)
                        self.assertEqual((p.byte(W + 39), p.byte(W + 48)), (6, 15))

    def test_two_healthy_slots_advance_on_distinct_clocks(self):
        for charged, last in ((False, 30), (True, 18)):
            p = pair(charged, 12, 12)
            hits = {}
            for t in range(last + 1):
                cells = post_player(p, t + 2 * charged)
                if cells:
                    hits[t] = ([c.receiver for c in cells], health(p))
                if charged and t in (15, 16):
                    self.assertEqual((p.byte(BODY + 48), p.byte(OTHER + 48)), (16 - t, 17 - t))
                if not charged and t in (16, 29):
                    self.assertEqual((p.byte(BODY + 48), p.byte(W + 48)), (0, 7 if t == 16 else 1))
            if charged:
                self.assertEqual(hits, {0: ([BODY], (6, 12)), 1: ([OTHER], (6, 6)),
                                        17: ([BODY], (0, 6)), 18: ([OTHER], (0, 0))})
            else:
                self.assertEqual(hits, {0: ([BODY], (10, 12)), 30: ([BODY], (8, 12))})

    def test_first_shell_break_shortens_the_target_lock(self):
        for hp, expected in ((10, 2), (11, 17)):
            p = pair(True, hp)
            hits = {}
            for t in range(expected + 1):
                cells = post_player(p, t + 2)
                if cells:
                    hits[t] = [(c.row, c.response) for c in cells]
                if t == 1:
                    self.assertEqual(0x07B709 in p.trace, hp == 10)
                    self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 48)), (2, 0) if hp == 10 else (10, 15))
            self.assertEqual(hits, {0: [(2, 6)], expected: [(2, 6)]})
            self.assertEqual((health(p)[0], p.byte(BODY + 58)), (0, int(hp == 10)))

    def test_zero_display_is_read_by_the_weapon_after_the_accepted_hit(self):
        p = pair(False)
        self.assertEqual([c.display for c in post_player(p, 0, weapon_display=0)], [0])
        self.assertEqual((health(p)[0], p.byte(W + 1)), (10, 8))
        self.assertFalse(post_player(p, 1))
        self.assertIn(0x01AB49, p.trace)
        self.assertEqual((p.byte(W + 1), p.byte(W + 48)), (10, 15))
        self.assertFalse(post_player(p, 2))
        self.assertIn(0x01AC79, p.trace)
        self.assertIn(0x02D933, p.trace)
        self.assertEqual(p.word(W), 0)
        p = pair(True)
        hits = {}
        for t in range(18):
            for c in post_player(p, t + 2, weapon_display=0):
                hits[t] = (c.display, health(p)[0])
            self.assertEqual(p.byte(W + 14), 0x81)
        self.assertEqual(hits, {0: (0, 6), 17: (0, 0)})

    def test_hidden_weapon_and_reentry_across_the_first_live_visit(self):
        for charged, live, late in ((False, 30, 33), (True, 17, 20)):
            for display, reenter in ((1, 0), (None, 7), (None, late)):
                with self.subTest(charged=charged, display=display, reenter=reenter):
                    p = pair(charged)
                    hits = []
                    for t in range(max(live, reenter) + 1):
                        p.put(BODY + 5, 1910 if 0 < t < reenter else 1952, 2)
                        cells = post_player(p, t + 2 * charged, weapon_display=display)
                        if cells:
                            hits.append(t)
                            self.assertEqual(len(cells), 1)
                            if display is not None:
                                self.assertEqual(cells[0].display, display)
                        if t == live and reenter > live:
                            self.assertEqual((p.byte(BODY + 48), p.byte(W + 48)), (0, 0))
                        if t == 16:
                            self.assertEqual(p.word(W + 5), 1978 if charged else 1948)
                    self.assertEqual(hits, [0, max(live, reenter)])


if __name__ == "__main__":
    unittest.main()
