"""Stage 01 parameter-zero room. Link $14, $23, $12 and $20 across the ordinary sweeps."""
from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import test_x1_anglerge as ag
from test_x1_anglerge import ACTOR, EVENT, SMALL, Reads, effect, motion, pieces, sweep


def _tick(p, t):
    # The current camera and player are fixed. On the head's first visit
    # apply its requested bounds, as in test_x1_bank82_successors.
    ag.entry.layers._camera(p, 6272, 496, 6400)
    p.put(0xBB0, 608, 2)
    sweep(p, t)
    if t == 3:
        for src, dst in ((0x1E5E, 0x1E56), (0x1E60, 0x1E58), (0x1E68, 0x1E5A), (0x1E6E, 0x1E5C)):
            p.put(dst, p.word(src), 2)


@lru_cache(maxsize=3)
def _before(image, n):
    p = ag.admit(image, 52)
    for t in range(1, n):
        _tick(p, t)
    return p


def _events(p, clock, *, restricted=False):
    ag.select(p, 0)
    p.put(0xB9C, clock & 255)
    p.run(0x80D3D2 if restricted else 0x80D3B1, stop=ag.STOP, limit=3500)
    ag._require((p.s, p.db, p.d, p.m, p.ix) == (511, 0x86, 0x1DF8, 8, 8), "Unexpected event return")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class Stage01Emitter(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = ag.asm.load_game("X1")
        cls.addClassCleanup(ag.water.cache_clear)
        cls.addClassCleanup(_before.cache_clear)

    def test_two_emitters_have_different_counts_when_the_clock_starts_at_the_marker(self):
        p = ag.admit(self.image, 52)
        opened, cleared, issued, initialized, retired = [], [], [], [], []
        visible = {752: [], 695: []}
        slots = {752: [], 695: []}
        for t in range(1, 514):
            _tick(p, t)
            if t == 1:
                self.assertEqual((p.word(EVENT), p.byte(EVENT+10)), (0x0101, 0x14))
            if t == 2:
                self.assertEqual((p.word(EVENT), p.word(ACTOR+10)), (0, 0x23))
            if t == 3:
                self.assertEqual((p.word(ACTOR+2), p.word(ACTOR+8)), (6, 736))
            if 0x82C35C in p.trace:
                self.assertLess(p.trace.index(0x82C35C), p.trace.index(0x82FDCA))
                self.assertEqual((p.word(EVENT), p.byte(EVENT+10), p.byte(EVENT+14)), (0x0101, 18, 120))
                opened.append((t, p.word(EVENT+5), p.word(EVENT+8)))
            if t == 280:
                self.assertLess(p.trace.index(0x82BF85), p.trace.index(0x82BF9F))
                self.assertIn(0x8490A0, p.trace)
            if 0x82FDD5 in p.trace:
                self.assertNotIn(0x82FDE0, p.trace)
                self.assertEqual(p.word(EVENT), 0)
                cleared.append(t)
            if 0x82FDE6 in p.trace:
                issued.append(t)
                self.assertNotIn(0x82F4EB, p.trace)
                s, = [a for a in pieces(p, 32) if p.byte(a+1) == 0]
                source_y = p.word(EVENT+8)
                slots[source_y].append(s)
                # The second wave reuses the released slots. Only the
                # integer words are published at $82:FDF2 and $82:FDFF.
                carry = 112 if source_y == 695 else 0
                self.assertEqual(motion(p, s)[:2], (6400*256, source_y*256+carry))
            if 0x82F4EB in p.trace:
                initialized.append(t)
                s, = [a for a in pieces(p, 32) if p.byte(a+16) == 119]
                source_y = 752 if t <= 121 else 695
                carry = 112 if source_y == 695 else 0
                self.assertEqual(motion(p, s), (6400*256+96, source_y*256+carry-124, 96, 124))
                visible[source_y].append(p.byte(s+14))
            if 0x82F549 in p.trace:
                retired.append(t)
                s = slots[752 if t <= 241 else 695][(t-(129 if t <= 241 else 409))//8]
                self.assertEqual((p.word(s), p.byte(s+7)), (0, 112 if t <= 241 else 224))
        self.assertEqual(opened, [(4, 6400, 752), (280, 6400, 695)])
        self.assertEqual(cleared, [124, 400])
        self.assertEqual(issued, list(range(8, 121, 8)) + list(range(288, 393, 8)))
        self.assertEqual(initialized, [t+1 for t in issued])
        self.assertEqual(retired, [t+121 for t in issued])
        self.assertEqual(visible, {752: [0]*15, 695: [0x81]*14})
        self.assertEqual(slots[695], slots[752][:14])
        self.assertEqual(pieces(p, 32), [])

    def test_only_nonterminal_clocks_in_the_119_call_window_can_emit(self):
        initial = _before(self.image, 5)
        for first in (2, 4, 278, 280):
            # Reuse the same initialized event at four clock alignments.
            # No effect dispatch here. At most fifteen slots are required.
            p = deepcopy(initial)
            issued = []
            for t in range(first+1, first+121):
                _events(p, t)
                if 0x82FDE6 in p.trace:
                    issued.append(t)
                self.assertEqual(p.byte(EVENT+14), 120-(t-first))
            self.assertEqual(issued, [t for t in range(first+1, first+120) if t % 8 == 0])
            self.assertEqual(p.word(EVENT), 0)
            self.assertEqual(len(issued), 14 if first == 280 else 15)

    def test_failed_events_and_effects_do_not_defer_the_same_request(self):
        p = deepcopy(_before(self.image, 4))
        for s in range(EVENT, 0x1E08, 16):
            p.put(s, 1)
        ag.select(p, ACTOR)
        ag._run(p, 4, 0x80D546, 0x80FA7A)
        self.assertIn(0x82C35C, p.trace)
        self.assertNotIn(0x82C362, p.trace)
        self.assertEqual(p.word(ACTOR+2), 0x0206)
        p.put(EVENT, 0)
        ag.select(p, ACTOR)
        ag._run(p, 5, 0x80D546, 0x80FA7A)
        self.assertNotIn(0x82C35C, p.trace)
        self.assertEqual(p.byte(EVENT), 0)
        p = deepcopy(_before(self.image, 8))
        p.put(0xBA6, 0x1234, 2)
        for s in range(SMALL, EVENT, 32):
            p.put(s, 1)
        _events(p, 8)
        self.assertIn(0x82FDE0, p.trace)
        self.assertNotIn(0x82FDE6, p.trace)
        self.assertEqual((p.byte(EVENT+14), p.word(0xBA6)), (116, 0x1234))
        p.put(EVENT-32, 0)
        for t in range(9, 16):
            _events(p, t)
            self.assertEqual(p.byte(EVENT-32), 0)
        _events(p, 16)
        self.assertEqual((pieces(p, 32), p.trace.count(0x849086)), ([EVENT-32], 1))

    def test_restricted_event_sweep_tests_the_sign_before_decrement(self):
        p = deepcopy(_before(self.image, 8))
        _events(p, 8, restricted=True)
        self.assertNotIn(0x82FDC6, p.trace)
        self.assertEqual(p.byte(EVENT+14), 117)
        p.put(EVENT, 0x81)
        _events(p, 8, restricted=True)
        self.assertIn(0x80D3E2, p.trace)
        self.assertEqual((p.byte(EVENT+14), pieces(p, 32)), (116, [SMALL]))

    def test_independent_draws_and_gravity_precede_the_first_step(self):
        seen = set()
        for seed in (0, 2, 4, 6, 31, 0x1234):
            p = deepcopy(_before(self.image, 8))
            first, second, third = ag._rolls(seed, 3)
            p.put(0xBA6, seed, 2)
            _events(p, 8)
            x = (6400 + (first & 31))*256
            self.assertEqual((motion(p, SMALL)[:2], p.word(0xBA6)), ((x, 752*256), first))
            with Reads(p, 0x86DE8B, 0x86DE9B) as log:
                effect(p, SMALL, 9)
            a, b = second & 6, third & 6
            if seed == 0x1234:
                self.assertEqual((a, b), (4, 6))
            self.assertEqual(log, [(op, base+j) for op, base in
                                   ((0x82F507, 0x86DE8B+a), (0x82F514, 0x86DE93+b)) for j in (0, 1)])
            seen.update(addr for _, addr in log)
            vx = (96, -64, 128, -128)[a//2]
            up = (128, 80, 160, 192)[b//2]
            self.assertEqual((p.word(0xBA6), p.byte(SMALL+16)), (third, 119))
            for n in range(1, 121):
                if n > 1:
                    effect(p, SMALL, 8+n)
                self.assertEqual(motion(p, SMALL), (x+vx*n, 752*256-up*n+2*n*(n+1), vx, up-4*n))
                self.assertEqual((p.byte(SMALL+1), p.byte(SMALL+16)), (4 if n == 120 else 2, 120-n))
                self.assertEqual(0x8280B4 in p.trace, bool(n & 1))
            effect(p, SMALL, 129)
            self.assertEqual(p.word(SMALL), 0)
        self.assertEqual(seen, set(range(0x86DE8B, 0x86DE9B)))
