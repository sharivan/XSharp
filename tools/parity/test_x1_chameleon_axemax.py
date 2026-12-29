"""Stage 02, A06. Camera admission, pile formation, two launches and a return.

Use the normal checkpoint, READY and player action windows for the first
encounter. The next two start from separate ground alignments. Within each
approach only raw input and consumption of the prior queues are supplied.
External cartridge checks, device services, task overlap and display are
outside these bounded CPU calls.
"""
from copy import copy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import native_placements as placements
import test_x1_stage_admission as entry
from test_x1_bank81_effects import PLAYER as P, foreground


FIRST, LATER = 0x0EE8, 0x0E68
BASE, LOWER, UPPER = PILE = (0x1428, 0x1468, 0x14A8)
LEFT, RIGHT, JUMP = 0x0200, 0x0100, 0x8000
BOUNDS = (*entry.STOP, 0x81816B, 0x849D07)


def _check(condition, message):
    if not condition:
        raise ValueError(message)


def fork(p, *, share=False):
    q = copy(p)
    if not share:
        q._ram, q._ports = p._ram.copy(), p._ports.copy()
    q.trace, q.writes, q.executed, q.branch_results, q.ram_code = [], [], {}, {}, {}
    return q


def begin(image, stage=2, point=0):
    p = foreground(image, stage)
    for addr, value in ((0x1F81, point), (0x1F9A, 16), (0x1F11, 6), (0x1F12, 6),
                        (0xC0, 0x17), (0xB3, 15), (0xD2, 6)):
        p.put(addr, value)
    for i, mask in enumerate(read(image, 0x86EE20, 6)):
        p.put(0x7EFFC0 + i, mask)
    for t in range(175):
        entry._ready_step(p, t)
    _check((p.word(0xD3), p.byte(0x1CE8)) == (4, 0), "READY did not release")
    # As in test_x1_spawn_delay, retain WRAM from phase zero only. No device
    # result is supplied. The next call is an independent phase-two probe.
    q = fork(p, share=True)
    q.d = P
    q.run(0x818136, stop=BOUNDS, limit=3000)
    _check(q.pc == 0x818246 and p.word(P + 2) == 0x22, "Unexpected checkpoint setup")
    return p


def _player(p):
    # Pair the action and the facing/weapon suffix on the same WRAM while
    # keeping each call off the scheduler's return stack. The cartridge
    # interval between the two reviewed entries is outside the observation.
    q = fork(p, share=True)
    q.d = P
    q.run(0x818136, stop=BOUNDS, limit=32000)
    _check((q.pc, q.s) == (0x81816B, p.s), f"Player action stopped at {q.pc:06X}")
    q.run(0x81817F, stop=(*BOUNDS, 0x818197), limit=9000)
    _check((q.pc, q.s) == (0x818197, p.s), f"Player suffix stopped at {q.pc:06X}")


def step(p, held):
    clock = p.byte(0xB9C)
    entry._clear_lists(p)
    p.put(0xA7, held, 2)
    p.run(0x809976, stop=BOUNDS, hooks={0x81812E: _player}, limit=75000)
    _check((p.pc, p.s, p.d, p.db) == (0x809B04, 0x1FF, 0, 0x86), f"Scheduler stopped at {p.pc:06X}")
    _check((p.byte(0xB9C), p.word(P + 54)) == ((clock + 1) & 255, held), "Bad input or logic clock")


def align(p, x, y, top=512):
    """One supplied alignment for a separate approach on the same map."""
    entry.layers._camera(p, x - 128, top, x)
    for addr, value in ((P + 8, y), (P + 34, x), (P + 36, y)):
        p.put(addr, value, 2)


def location(p, slot):
    return p.word(slot + 5), p.word(slot + 8)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class ChameleonAxeMax(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X1")
        cls.markers = placements.decode_directory(image, placements.DIRECTORIES["X1"])[2][2]
        cls.start = begin(image)
        for _ in range(175, 208):
            step(cls.start, RIGHT)
        cls.addClassCleanup(delattr, cls, "start")

    def test_checkpoint_to_first_pile_and_two_throws(self):
        p = fork(self.start)
        for t in range(208, 317):
            step(p, RIGHT)
            self.assertFalse(p.byte(FIRST), t)
        self.assertEqual([p.byte(s + 10) for s in (LATER, LATER + 64)], [6, 32])
        self._admit(p, 5, FIRST, 289, 671)
        # First frame after admission is 318. A retreat followed by a
        # standing-height jump avoids contact with the incoming first log.
        for age in range(1, 135):
            keys = (LEFT if 91 <= age < 120 else 0) | (JUMP if age >= 113 else 0)
            step(p, keys)
            self._cycle(p, FIRST, 440, 666, age)
            if age == 2:
                self._return(fork(p))
        self.assertEqual((location(p, P), p.byte(P + 2), p.word(0x1E4D)), ((251, 617), 6, 123))

    def test_second_column_with_two_adjacent_claims(self):
        p = fork(self.start)
        align(p, 524, 655)
        for _ in range(15):
            step(p, RIGHT)
        self._admit(p, 6, LATER, 545, 655)
        for age in range(1, 135):
            step(p, 0)
            self._cycle(p, LATER, 696, 585, age)

    def test_third_column_above_the_ledge(self):
        p = fork(self.start)
        align(p, 795, 607)
        for _ in range(5):
            step(p, RIGHT)
        self._admit(p, 9, LATER, 801, 607)
        for age in range(1, 105):
            step(p, 0)
            self._cycle(p, LATER, 944, 663, age)

    def _admit(self, p, index, slot, x, y):
        self.assertEqual((location(p, P), p.word(0x1E4D), p.byte(slot)), ((x - 2, y), x - 130, 0))
        other = fork(p)
        step(other, 0)
        self.assertEqual((location(other, P), other.word(0x1E4D)), ((x - 2, y), x - 130))
        self.assertEqual(entry.preload.claims(other, self.markers), [])
        step(p, RIGHT)
        self.assertEqual((location(p, P), p.word(0x1E4D)), ((x, y), x - 128))
        claims = [(index, slot)] + ([(7, slot + 64)] if index == 6 else [])
        self.assertEqual(entry.preload.claims(p, self.markers), claims)
        marker = self.markers[index]
        self.assertEqual((marker.kind, marker.selector, marker.parameter), (3, 11, 0))
        self.assertEqual((p.word(slot), location(p, slot)), (1, (marker.x, marker.y)))
        self.assertEqual(p.word(slot + 12), 0xFA02 + 5 * index)
        self.assertEqual([p.word(s) for s in PILE], [0] * 3)
        self.assertNotIn(0x81D023, p.trace)

    def _cycle(self, p, slot, x, y, age):
        self.assertEqual(p.byte(P + 39), 16, age)
        self.assertEqual(location(p, slot), (x + 32, y - 14), age)
        self.assertEqual((p.word(slot + 51), p.word(slot + 53)), (x, y))
        self.assertEqual((p.byte(slot + 38), p.byte(slot + 39), p.word(slot + 32)), (3, 8, 0xC82F))
        self.assertEqual(p.trace.count(0x81D023), 1)
        self.assertEqual(p.trace.count(0x81B187), 0 if age == 1 else 3)
        if age <= 2:
            for i, child in enumerate(PILE):
                self.assertEqual(location(p, child), (x, y - 16 * i))
                self.assertEqual((p.byte(child + 10), p.word(child + 12)), (8, 0x403 if i else 0x402))
                self.assertEqual((p.word(child + 55), p.word(child + 58)), (slot, y - 16))
                self.assertEqual(p.word(child), 1 if age == 1 else 0x401)
                if age == 2:
                    self.assertEqual((p.byte(child + 23), p.byte(child + 48)), (140 if i else 139, int(i == 0)))
            if age == 2:
                self.assertLess(p.trace.index(0x81B187), p.trace.index(0x81D023))
        if age < 31:
            state = 2, 0, 31 - age
        elif age == 31:
            state = 4, 0, 0
        elif age < 67:
            state = 4, 2, 67 - age
        elif age < 96:
            state = 4, 4, 0
        elif age == 96:
            state = 4, 6, 0
        elif age < 132:
            state = 4, 8, 132 - age
        else:
            state = 4, 10, 0
        self.assertEqual((p.byte(slot + 1), p.byte(slot + 2), p.byte(slot + 59)), state, age)
        links = (LOWER, UPPER) if age < 67 else (0, UPPER) if age == 67 else (UPPER, 0) if age < 132 else (0, 0)
        self.assertEqual((p.word(slot + 55), p.word(slot + 57)), links, age)
        self.assertEqual(0x81D19C in p.trace, age in (67, 132))
        if age in (67, 68, 132, 133):
            moved = age in (68, 133)
            child = LOWER if age < 132 else UPPER
            self.assertEqual(location(p, child), (x - 3 * moved, y - 16))
            self.assertEqual((p.byte(child + 1), p.byte(child + 2)), (6, int(moved)))
            self.assertEqual((p.byte(slot + 23), p.byte(child + 23)), (136, 141) if moved else (135, 140))
            if moved:
                self.assertEqual(p.word(child + 26), 0xFD00)
        if 68 <= age <= 79:
            distance = (0, 0, 0, 1, 2, 3, 5, 7, 9, 11, 13, 16)[age - 68]
            self.assertEqual(location(p, UPPER), (x, y - 32 + distance))
            self.assertEqual(p.byte(UPPER + 1), 8 if age < 79 else 4)

    def _return(self, p):
        # Beginning at 320, walk far enough left to retire the pile. Reverse
        # at 352. A fresh crossing must rebuild the links and timer.
        for t in range(320, 451):
            previous = p.word(0x1E4D)
            step(p, LEFT if t <= 351 else RIGHT if t <= 383 else 0)
            if t in (348, 349):
                self.assertEqual((previous, p.word(0x1E4D)), (121, 120) if t == 348 else (120, 118))
                self.assertEqual([p.word(s) for s in (*PILE, FIRST)], [0x401] * 4 if t == 348 else [0] * 4)
            if t == 349:
                headers = [addr for addr, value in p.writes if addr in (*PILE, FIRST, 0x7EFA1B) and not value]
                self.assertEqual(headers, [*PILE, 0x7EFA1B, FIRST])
                self.assertIn(0x81D2CA, p.trace)
            if 349 <= t < 382:
                self.assertEqual((p.byte(0x7EFA1B), p.byte(FIRST)), (0, 0))
            if t == 382:
                self.assertEqual(entry.preload.claims(p, self.markers), [(5, FIRST)])
                self.assertEqual((p.word(FIRST), p.byte(FIRST + 59)), (1, 35))
            if t > 382:
                self._cycle(p, FIRST, 440, 666, t - 382)


if __name__ == "__main__":
    unittest.main()
