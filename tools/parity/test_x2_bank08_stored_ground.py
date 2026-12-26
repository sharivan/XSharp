"""X2 USA. First/second ground stock, turn window and interrupted emission.

Use stage 12 CP0 with its normal movement and weapon passes. Inject the arm
upgrade at rest. Counts below start at release, separate from the hold.
The direct action controls skip input polling and weapon updates.
"""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X, Probe
from test_x2_bank01_buster import SHOT
from test_x2_crab_rematch import play, select, start


D = 0x09D8
CASES = ((141, 2, 16), (201, 2, 15), (201, 2, 16), (201, 2, 17),
         (201, 16, 16), (201, 17, 16))


def sample(p, t, raw):
    play(p, raw)
    emit = int(0x08B05F in p.trace) + 2 * int(0x08B078 in p.trace)
    slots = tuple((p.byte(d + 10), p.byte(d + 60), p.word(d + 5), p.word(d + 8))
                  for d in range(SHOT, SHOT + 9 * 64, 64) if p.byte(d))
    if emit and p.trace.index((0x08B05F, 0x08B078)[emit - 1]) >= p.trace.index(0x00D0A0):
        raise ValueError("Expected reservation before weapon processing")
    return dict(t=t, raw=raw, state=p.byte(D + 2), step=p.byte(D + 3),
                x=p.word(D + 5), y=p.word(D + 8), flags=p.byte(D + 15), image=p.byte(D + 23),
                first=p.byte(D + 142), second=p.byte(D + 143), buffered=p.byte(D + 135) & 2,
                active=p.byte(D + 126) & 1, facing=p.byte(D + 105) & 64,
                displayed=p.byte(D + 17) & 64, readFacing=0x08A820 in p.trace, emit=emit, slots=slots)


def arm_ground_samples(image, cases=CASES):
    """Map (held Y visits, one Y edge, one Left input) to the release trace r0..44."""
    p = select(image)
    start(p)
    for _ in range(40):
        play(p)
    p.put(0x1FD0, 2)
    results = {}
    for held in range(1, max(case[0] for case in cases) + 1):
        play(p, 0x4000)
        for case in cases:
            count, edge, turn = case
            if held != count:
                continue
            q = deepcopy(p)
            results[case] = [sample(q, t, (0x4000 if t == edge else 0) | (0x0200 if t == turn else 0))
                             for t in range(45)]
    return results


def dispatch(p, edge=0, support=4):
    p.d, p.db = D, 6
    p.p |= M | X
    p.put(D + 59, edge)
    p.put(D + 94, support)
    p.run(0x08962F)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08StoredGround(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_two_charge_levels_and_turn_on_the_handoff_visit_only(self):
        for case, r in arm_ground_samples(self.image).items():
            held, edge, turn = case
            level, weapon = (1, 1) if held == 141 else (2, 3)
            buffered = edge <= 16
            second = 24 if buffered else 26
            left = buffered and turn == 16
            with self.subTest(held=held, edge=edge, turn=turn):
                self.assertEqual([(n["t"], n["emit"]) for n in r if n["emit"]], [(7, 1), (second, 2)])
                self.assertEqual([(n["state"], n["step"]) for n in r[:16]], [(0x4A, 2)] * 16)
                self.assertEqual([r[i]["flags"] for i in (6, 15, second - 1, second + 17)],
                                 [0x42, 0x95, 0x42 if buffered else 0x43, 0x85 if buffered else 0x86])
                self.assertEqual([(n["first"], n["second"]) for n in r],
                                 [(level, level)] * 7 + [(0, level)] * (second - 7) + [(0, 0)] * (45 - second))
                self.assertEqual([(n["x"], n["y"]) for n in r[:second + 1]], [(128, 943)] * (second + 1))
                self.assertEqual([n["t"] for n in r if n["readFacing"]], [16] if buffered else [])
                self.assertEqual([n["t"] for n in r if n["buffered"]], list(range(edge, 17)))
                self.assertEqual((r[16]["state"], r[16]["step"], r[16]["active"]),
                                 (0x4C, 0, 1) if buffered else (0, 0, 0))
                self.assertEqual((r[17]["state"], r[17]["step"], r[17]["image"]),
                                 (0x4C, 2, 87 if buffered else 86))
                self.assertEqual((r[second + 18]["state"], r[second + 18]["active"]), (0, 0))
                self.assertEqual(r[7]["slots"], ((weapon, 0x52, 152, 940),))
                self.assertEqual([n["facing"] for n in r[:second + 1]],
                                 [64] * 16 + [0 if left else 64] * (second - 15))
                self.assertEqual([n["displayed"] for n in r], [n["facing"] for n in r])
                x = 104 if left else 152
                self.assertEqual(r[second]["slots"][1:], ((0x1D, 0x5E, x, 940),
                                                          (0x1D, 0, x - 8, 961), (0x1D, 0, x + 8, 919)))

    def ready(self, state):
        p = Probe(self.image, db=6, d=D)
        p.put(D + 2, state)
        p.put(D + 0x8E, 0x0202 if state == 0x4A else 0x0200, 2)
        p.put(D + 0x87, 0x80 if state == 0x4A else 0x82)
        p.put(D + 0x7E, 0x80)
        for _ in range(7):
            dispatch(p)
        self.assertEqual((p.byte(D + 3), p.byte(D + 15), p.byte(D + 0x13)), (2, 0x42, 1))
        self.assertEqual((p.byte(D + 0x87), p.byte(D + 0x7E)), (0x80, 0x81))
        return p

    def test_jump_edge_precedes_missing_floor_and_emission_at_either_marker(self):
        for state in (0x4A, 0x4C):
            base = self.ready(state)
            for edge, floor in ((0x80, 4), (0x80, 0), (0, 0)):
                with self.subTest(state=state, edge=edge, floor=floor):
                    p = deepcopy(base)
                    p.put(D + 0x5C, 0x375, 2)
                    dispatch(p, edge, floor)
                    self.assertIn(0x08AD75, p.trace)
                    self.assertNotIn(0x00DB02, p.trace)
                    self.assertEqual((p.word(D + 2), p.byte(D + 0x90), p.byte(D + 15)), (state + 4, 2, 0x42))
                    self.assertEqual((p.byte(D + 0x2F), p.byte(D + 0x1E)), (8, 0x40))
                    self.assertEqual((p.word(D + 0x5C), p.word(D + 0x1C)), (0x178, 0x553 if edge else 0))
                    self.assertEqual((p.word(D + 0x8E), p.word(SHOT)), (base.word(D + 0x8E), 0))
                    self.assertEqual((p.m, p.ix), (8, 8))

    def test_full_pool_skips_the_only_opportunity_even_if_free_next_visit(self):
        for state, final, total in ((0x4A, 0x95, 9), (0x4C, 0x85, 18)):
            p = self.ready(state)
            before = p.word(D + 0x8E)
            for slot in range(SHOT, 0x1318, 64):
                p.put(slot + 1, 1)
            dispatch(p)
            self.assertEqual(p.trace.count(0x00DB07), 9)
            self.assertEqual((p.m, p.ix, p.byte(D + 15), p.word(D + 0x8E)), (8, 16, 3, before))
            p.put(SHOT + 1, 0)
            for t in range(total):
                dispatch(p)
                self.assertNotIn(0x00DB02, p.trace)
                self.assertEqual(p.byte(D + 2), state if t < total - 1 else 0)
            self.assertEqual((p.byte(D + 0x7E), p.byte(D + 15), p.word(D + 0x8E)), (0x80, final, before))
            self.assertEqual((p.word(SHOT), p.byte(D + 0x35)), (0, 0))

    def test_restored_phase_and_table_return_controls(self):
        for state, off, weapon, pc in ((0x4A, 2, 3, 0x08A833), (0x4C, 3, 0x1D, 0x08A89C)):
            p = Probe(self.image, db=6, d=D)
            p.put(D + 2, state)
            p.put(D + 0x8E, 0x0202, 2)
            p.put(D + 0x90, off)
            dispatch(p)
            self.assertEqual((p.byte(D + 0x90), p.byte(D + 15)), (0, off + 1))
            self.assertEqual((p.word(SHOT), p.byte(SHOT + 10)), (1, weapon))
            # Both substate-four words point at bare returns. No producer is assumed.
            p.put(D + 3, 4)
            dispatch(p)
            self.assertEqual(p.pc, pc)
            self.assertFalse(p.writes)
