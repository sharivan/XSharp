"""B167. Charged Bomb attempts, allocation failure, saved child status and the last energy unit."""

from functools import cache
import os
import unittest

import annotated_routines as asm
from test_x3_bank01_successors import PLAYER, W, SECOND, _idle, _input
from test_x3_b167_acid import fork, insert
from test_x3_b167_bees import BEE, ENERGY, LATER, POINT, route
from test_x3_b167_blade import advance
from test_x3_b167_fang import BODY, OTHER, health

THIRD, FOURTH, LAST = W + 2 * 64, W + 3 * 64, W + 8 * 64
COUNTS = 0x0A0D, 0x0A55, 0x0A61


@cache
def ready():
    p = _idle(asm.load_game("X3"), 4)
    for offset, value in ((0x58, 8), (0x5B, 1), (0x8E, 1), (0x8F, 1)):
        p.put(PLAYER + offset, value)
    return p


def hold(p, first, free):
    """The allocator reads a word. Leave the active byte clear so the walker skips the marker."""
    for s in range(first, LAST - free * 64 + 1, 64):
        if p.word(s):
            raise ValueError("Hold would overwrite a live record")
        p.put(s + 1, 2)


def begin(free=9, energy=0x5C00):
    p = fork(ready())
    hold(p, W, free)
    p.put(ENERGY, energy, 2)
    _input(p, 1, 0x40)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class BeeReserve(unittest.TestCase):
    def test_initial_grants_stop_at_first_miss(self):
        for free in (0, 1, 3, 4, 9):
            p = begin(free)
            count = min(4, free)
            self.assertEqual(p.trace.count(0x04B791), min(4, free + 1))
            self.assertEqual(p.trace.count(0x04B7A9), count)
            checked = sum(10 - free + k for k in range(count)) + (9 if free < 4 else 0)
            self.assertEqual((p.trace.count(0x02D8CC), p.trace.count(0x02D8D7)), (checked, checked - count))
            self.assertEqual(tuple(p.byte(a) for a in COUNTS), (count,) * 3)
            allocated = [(s, p.byte(s + 11)) for s in range(W, LAST + 1, 64) if p.byte(s)]
            self.assertEqual(allocated, [(W + 64 * (9 - free + i), 0x40 + i) for i in range(count)])
            self.assertEqual(p.word(ENERGY), 0x5C00)

    def test_whole_unit_for_cursors_but_fraction_clamps_after_lock(self):
        for energy in (0x4000, 0x40FF, 0x4100):
            p = begin(energy=energy)
            self.assertIn(0x04B786, p.trace)
            self.assertEqual(p.trace.count(0x04B78D), 4 if energy == 0x4100 else 0)
            self.assertEqual(p.word(ENERGY), energy)
        for energy in (0xC000, 0xC001, 0xC0FF, 0xC100):
            p = fork(route()[33])
            p.put(ENERGY, energy, 2)
            advance(p, 34)
            self.assertEqual((p.word(ENERGY), p.word(W + 57), p.word(BEE + 12)), (0xC000, BEE, W))
            self.assertEqual(0x04A58D in p.trace, 0xC000 < energy < 0xC100)
            self.assertEqual(0x04A593 in p.trace, energy != 0xC000)

    def test_failed_child_request_still_spends_and_waits(self):
        for free in (0, 1):
            p = fork(route()[33])
            hold(p, BEE, free)
            for t in range(34, 42):
                self.assertFalse(advance(p, t))
                if t in (34, 40):
                    self.assertLess(p.trace.index(0x01B004), p.trace.index(0x01AE35))
                    self.assertEqual(0x01B01D in p.trace, free == 1 and t == 34)
                self.assertEqual(p.word(ENERGY), 0xDB00 if t < 40 else 0xDA00)
                self.assertEqual((p.byte(W + 2), p.word(W + 57)), (8, LAST if free else 0))
                if t >= 40:
                    self.assertEqual((p.byte(SECOND + 2), p.word(SECOND + 57)), (8, 0))
            self.assertEqual(p.word(LAST + 12), W if free else 0)

    def test_previous_link_is_consulted_even_after_a_miss(self):
        stale = 0x13D8
        for status in (0, 2, 4, 8):
            p = fork(route()[33])
            hold(p, BEE, 0)
            p.put(W + 57, stale, 2)
            p.put(stale + 1, status)
            advance(p, 34)
            self.assertEqual((p.byte(stale), p.word(W + 57), p.byte(W + 2)), (0, stale, 8))
            advance(p, 35)
            self.assertIn(0x01AE4E, p.trace)
            self.assertEqual(0x01AE52 in p.trace, status != 0)
            self.assertEqual(0x01AE56 in p.trace, status > 2)
            self.assertEqual((p.byte(W + 2), p.byte(W + 55)), (10, 30) if status > 2 else (8, 0))
            advance(p, 36)
            self.assertEqual(p.byte(W + 55), 29 if status > 2 else 0)

    def test_spawn_gate_uses_the_negative_flag_after_an_eight_bit_compare(self):
        for value, grant in ((0x48, True), (0x49, False), (0xC8, False), (0xC9, True)):
            # The full player visit changes $0A85. Set the byte at the cursor's own dispatch.
            p = fork(route()[33])
            p.d = W
            p.put(0x0A85, value)
            p.run(0x01AC82, limit=7000)
            self.assertIn(0x01AE24, p.trace)
            self.assertEqual((0x01AE30 in p.trace, 0x01AE35 in p.trace), (grant, grant))
            self.assertEqual((p.byte(W + 2), p.word(W + 57), p.word(BEE), p.word(ENERGY)),
                             (8, BEE, 1, 0xDB00) if grant else (4, 0, 0, 0x5C00))

    def test_two_children_from_one_whole_unit(self):
        for units, later in ((1, THIRD), (2, LATER)):
            initial = 0x4000 + units * 256
            p = begin(energy=initial)
            insert(p, BODY, POINT, 12)
            insert(p, OTHER, POINT, 12)
            for t in range(2, 60):
                cells = advance(p, t)
                expected = {53: [(BODY, BEE, 5)], 59: [(BODY, later, 5)]}.get(t, [])
                self.assertEqual([(c.receiver, c.weapon, c.response) for c in cells], expected)
                self.assertEqual(health(p), (12 if t < 53 else 7 if t < 59 else 2, 12))
                energy = initial if t < 34 else (0xC100 if units == 2 and t < 40 else 0xC000)
                self.assertEqual(p.word(ENERGY), energy)
                if t in (34, 35, 40) and units == 1:
                    self.assertEqual((p.byte(W + 62), p.byte(SECOND + 62)), (t - 34, t - 33))
                if t == (34 if units == 1 else 40):
                    self.assertEqual((p.word(THIRD), p.word(FOURTH)), (0x0A01, 0x0A01))
                if t == (35 if units == 1 else 41):
                    self.assertEqual((p.word(THIRD), p.word(FOURTH)), (0, 0))
                if t == 40:
                    self.assertEqual((p.word(SECOND + 57), p.word(later + 12)), (later, SECOND))
                    self.assertEqual(0x04A593 in p.trace, units == 2)


if __name__ == "__main__":
    unittest.main()
