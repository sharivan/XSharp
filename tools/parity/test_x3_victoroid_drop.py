"""X3 USA. Two ordinary Victoroids, a delayed reward and the shared weapon column.

Use the two stage 04 positions and terrain, with supplied camera, occupants,
player pose and weapon boxes. No route, firing schedule or weapon travel is
implied. Time zero is a lethal hit. Time 65 is the first zero-count visit.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import N, Z
from test_x3_bank01_pickups import foreground
from test_x3_boss_defeat import BODY, advance


SLOTS = (BODY, BODY + 64)
# Victim slot index, lethal column, second column (-1 means none), enemy pass.
INPUTS = (
    (0, 0, -1, 0), (0, 13, -1, 0), (0, 7, -1, 0),
    (0, 0, 13, 1), (0, 0, 13, 64), (0, 0, 13, 65), (1, 0, 13, 65),
    (0, 0, 7, 32), (0, 7, 13, 64), (0, 13, 7, 64), (1, 13, 0, 65),
    (0, 13, 13, 64),
)
ITEM = {0: 0, 0x0202: 1, 0x0002: 2, 0x0101: 3, 0x0001: 4}
RNG, HIT, PICK, ROLL, RELEASE = 0x04BE35, 0x04CF03, 0x07D553, 0x04D5E5, 0x02D917


def _pair(image):
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[4][2]
    markers = [(e.x, e.y, e.parameter) for e in events if e.kind == 3 and e.selector == 0x1E]
    if markers != [(704, 1968, 0), (928, 1952, 0)]:
        raise ValueError("Unexpected stage 04 Victoroid pair")
    p = foreground(image, 4, 4)
    for a, v in ((0x1E5D, 688), (0x1E60, 1808), (0x09D8, 0x0201),
                 (0x09DD, 816), (0x09E0, 1919), (0x09F8, 0xB404)):
        p.put(a, v, 2)
    p.put(0x09FF, 16)
    p.put(0xD2, 4)
    for b, (x, y, subtype) in zip(SLOTS, markers):
        p.put(b, 1)
        p.put(b + 5, x, 2)
        p.put(b + 8, y, 2)
        p.put(b + 10, 0x1E)
        p.put(b + 11, subtype)
    advance(p, 1)
    advance(p, 1)
    for b in SLOTS:
        if (p.word(b), p.byte(b + 14), p.word(b + 32), p.byte(b + 39), p.byte(b + 40)) != (
                0x0201, 0x81, 0xC129, 30, 2):
            raise ValueError("Both active targets must use receiver 02")
    return p


def _weapon(p, b, column):
    # Same pellet geometry for every supplied column. Clear prior shot-local state.
    for i in range(64):
        p.put(0x10D8 + i, 0)
    for a, v in ((0x10D8, 0x0201), (0x10DD, p.word(b + 5)), (0x10E0, p.word(b + 8)),
                 (0x10F2, 0x0600), (0x10F8, 0xB7FB)):
        p.put(a, v, 2)
    p.put(0x10E2, column)
    p.put(0x10E9, 0x44)
    p.put(0x0A7B, 0)
    p.put(0x1F38, 0)


def _fatal(p, victim, column):
    p.put(victim + 39, 1)
    _weapon(p, victim, column)
    advance(p, 1)
    p.put(0x10D8, 0)
    if [pc for pc in p.trace if pc in (HIT, 0x04CF5C, 0x07D4F1, PICK)] != [HIT, 0x04CF5C, 0x07D4F1]:
        raise ValueError("Missing lethal collision on t0")
    if (p.word(victim + 1), p.byte(victim + 39), p.byte(victim + 54), p.byte(0x1F2F)) != (
            4, 0x80, 64, column):
        raise ValueError("Unexpected initial defeat state")


def _delay(p, victim, other, column, when, phase=None):
    posted, bursts = [], []
    for t in range(1, 65):
        if t == when:
            _weapon(p, other, column)
        advance(p, 1 if phase is None else phase + t)
        p.put(0x10D8, 0)
        if p.trace.count(HIT) != int(t == when):
            raise ValueError(f"Unexpected collision count at t{t}")
        if (p.byte(victim), p.byte(victim + 54), p.byte(0x1518), p.trace.count(PICK)) != (1, 64 - t, 0, 0):
            raise ValueError(f"Countdown or premature reward at t{t}")
        if 0x07D547 in p.trace:
            posted.append(t)
        draws = p.trace.count(RNG)
        if draws:
            bursts.append((t, draws))
    return posted, bursts


def pair_traces(image):
    """Return ordered integer observations for the CPU/.NET comparison.

    First five columns are the inputs and seed. Then remaining HP of the
    second target, queue attempts, zero-visit draws, final RNG word, item,
    and the two slot-free samples (t65 and t66). Hold $09CC at 1.
    """
    base = _pair(image)
    lines = []
    for owner, fatal, second, tick in INPUTS:
        body, peer = SLOTS[owner], SLOTS[1 - owner]
        p = deepcopy(base)
        _fatal(p, body, fatal)
        shown, bursts = _delay(p, body, peer, second, tick)
        if bursts:
            raise ValueError("Unexpected burst at clock 1")
        for seed in (126, 127):
            q = deepcopy(p)
            q.put(0x09D6, seed, 2)
            if tick == 65:
                _weapon(q, peer, second)
            advance(q, 1)
            order = [pc for pc in q.trace if pc in (HIT, PICK, ROLL, RNG, RELEASE)]
            expected = [PICK, ROLL, RNG, RELEASE]
            if tick == 65:
                expected.insert(0 if owner else len(expected), HIT)
            if order != expected:
                raise ValueError(f"Unexpected zero-visit order {order}")
            column = fatal if second < 0 else second
            if q.byte(0x1F2F) != column:
                raise ValueError("The second hit must update the shared column")
            hp = q.byte(peer + 39) & 127
            result = q.word(0x09D6)
            item = ITEM[q.word(0x1522)] if q.byte(0x1518) else 0
            retired = int(q.word(body) == 0)
            q.put(0x10D8, 0)
            advance(q, 1)
            if ROLL in q.trace:
                raise ValueError("Unexpected second roll")
            lines.append([owner, fatal, second, tick, seed, hp, len(shown), order.count(RNG),
                          result, item, retired, int(q.word(body) == 0)])
    return lines


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class VictoroidDropTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_first_zero_uses_most_recent_accepted_column_in_slot_order(self):
        lines = pair_traces(self.image)
        self.assertEqual(len(lines), 24)
        for owner, fatal, second, tick, seed, *values in lines:
            with self.subTest(case=(owner, fatal, second, tick, seed)):
                chosen = second if second >= 0 and (tick < 65 or owner) else fatal
                reward = {0: 0, 13: 1, 7: 3}[chosen] + seed - 126
                hp = {-1: 30, 0: 27, 7: 21, 13: 15}[second]
                self.assertEqual(values, [hp, 22, 1, seed + 257, reward, 1, 1])

    def test_countdown_posts_and_last_burst_precede_roll(self):
        p = _pair(self.image)
        _fatal(p, BODY, 0)
        posts, bursts = _delay(p, *SLOTS, -1, 0, phase=15)
        self.assertEqual(posts, [*range(1, 34, 2), 37, 41, 45, 49, 57])
        self.assertEqual(bursts, [(1, 3), (17, 3), (33, 3), (49, 3)])
        p.put(0x09D6, 126, 2)
        advance(p, 80)
        order = [RNG, 0x018000, RNG, RNG, 0x04D6AE, PICK, ROLL, RNG, RELEASE]
        self.assertEqual([pc for pc in p.trace if pc in order], order)
        self.assertEqual((p.word(0x09D6), p.word(0x1522), p.word(BODY)), (0x28B8, 0x0202, 0))

    def test_filtered_weapons_leave_fatal_column_intact(self):
        p = _pair(self.image)
        _fatal(p, SLOTS[1], 7)
        _delay(p, SLOTS[1], BODY, -1, 0)
        for col, branch in ((12, 0x04CBA4), (21, 0x04CBA8)):
            q = deepcopy(p)
            _weapon(q, BODY, col)
            q.put(0x09D6, 126, 2)
            advance(q, 1)
            self.assertLess(q.trace.index(branch), q.trace.index(PICK))
            self.assertNotIn(HIT, q.trace)
            self.assertEqual((q.byte(0x1F2F), q.byte(BODY + 39), q.word(0x1522)), (7, 30, 0x0101))

    def test_direct_dispatch_exits_change_index_width_only_on_release(self):
        p = _pair(self.image)
        _fatal(p, BODY, 0)
        for counter in (64, 32, 31, 16, 15, 8, 1, 0):
            q = deepcopy(p)
            q.d = BODY
            q.put(BODY + 54, counter)
            q.put(0x09D6, 126, 2)
            q.run(0x07D41D)
            self.assertEqual((q.d, q.db, q.m, q.ix), (BODY, 6, 8, 8 if counter else 16))
            self.assertEqual(q.byte(BODY + 54), max(counter - 1, 0))
            self.assertEqual(q.p & (N | Z), Z if counter <= 1 else 0)
            self.assertEqual(q.word(BODY), 0x0401 if counter else 0)
            self.assertEqual(PICK in q.trace, counter == 0)

    def test_nonzero_retirement_skips_effects_and_roll(self):
        p = _pair(self.image)
        p.put(BODY + 1, 0x0404, 2)
        p.put(BODY + 12, 0x4ABC, 2)
        p.put(0x7E4ABC, 0x81)
        p.d = BODY
        p.run(0x07D41D)
        self.assertIn(RELEASE, p.trace)
        self.assertFalse(set(p.trace).intersection((0x07D508, 0x04D6FB, PICK, ROLL, RNG)))
        self.assertEqual((p.m, p.ix, p.d, p.db), (8, 16, BODY, 6))
        self.assertEqual((p.word(BODY), p.word(BODY + 2), p.word(BODY + 14), p.byte(0x7E4ABC)), (0, 0, 0, 0))


if __name__ == "__main__":
    unittest.main()
