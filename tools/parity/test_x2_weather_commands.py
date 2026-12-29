"""B90. X2 USA weapon requests, queue edits, mode timing and player motion.

Use real marker crossings and the weapon and actor scans through contact.
Then isolate the weather owner's small-pool visits. Run the linked projectile
pass separately at the position, retirement and action boundaries.
"""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x2_croaker_weather import SCENE
from test_x2_weather_orbs import (
    BODY, HEAD, REFRESH, RING, SMALL, TAIL, admit, advance, clear, cross, fork, launch, markers, ring, table,
)


BUSY, PUBLIC, HELPER = 0x7FCDA2, 0x7FCDA3, 0x1318


def small(p, t):
    clear(p, t)
    p.run(0x00D008, limit=18000)
    return p.trace[:]


def wind(p, t):
    clear(p, t)
    p.run(0x00D15A, limit=5000)
    return p.trace[:]


def stamp(p):
    return tuple(p.byte(addr) for addr in (HEAD, BUSY, PUBLIC, SCENE, SMALL + 2, SMALL + 3))


def mark_changes(p, first, end):
    changes = {}
    previous = stamp(p)
    for t in range(first, end + 1):
        small(p, t)
        state = stamp(p)
        if state != previous:
            changes[t] = previous = state
    return changes


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2WeatherCommands(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.base = table(cls.image)
        cls.rows = markers(cls.image)

    def hit(self, index, source):
        p = admit(self.base, self.rows, index)
        advance(p, 0)
        advance(p, 1)
        ident = launch(p, self.image, source)
        tr, _ = advance(p, 2)
        self.assertEqual((p.byte(0x1F2F), p.byte(BODY + 57), p.word(REFRESH)), (ident, 60, 599))
        self.assertLess(tr.index(0x04993D), tr.index(0x00D008))
        return p

    def test_bubble_splash_and_the_first_projectile_pass_that_can_move_the_player(self):
        p = self.hit(0, 4)
        self.assertEqual(ring(p), (0, 2, 4, 8))
        self.assertEqual(stamp(p), (0, 0, 0, 1, 0, 4))
        self.assertEqual(mark_changes(p, 3, 137), {
            20: (1, 0, 0, 1, 0, 0), 21: (1, 2, 2, 0, 2, 2), 69: (1, 0, 2, 0, 2, 4),
            89: (2, 1, 2, 0, 2, 6), 137: (2, 0, 2, 0, 0, 0)})
        transition = fork(p)
        self.assertEqual(mark_changes(p, 138, 221), {
            138: (2, 2, 4, 1, 4, 2), 161: (2, 0, 4, 1, 4, 4), 221: (3, 0, 4, 1, 4, 0)})
        self.assertEqual(p.word(REFRESH), 380)
        # Move the player to an automatic-region boundary while the next
        # head is 4. Keep its queued successor, then append the new return.
        for x in (576, 577):
            q = fork(transition)
            q.put(0x09DD, x, 2)
            tr = small(q, 138)
            self.assertEqual(0x07F7B5 in tr, x == 576)
            self.assertEqual((ring(q), q.word(REFRESH)),
                             ((0, 2, 4, 8, 6, 0), 600) if x == 576 else ((0, 2, 4, 8), 463))
        p.put(0x09F2, 1, 2)
        self.assertNotIn(0x08FD90, wind(p, 222))
        small(p, 222)
        self.assertEqual((stamp(p), p.word(REFRESH)), ((3, 1, 8, 3, 8, 2), 379))
        for phase, speed_x, speed_y, hp, delta in (
                (0, 1, 0, 16, -128), (0, 0, -1, 16, -128), (0, 0, 0, 16, 0),
                (0, 1, 0, 128, 0), (16, 1, 0, 16, 0), (18, 1, 0, 16, 0),
                (74, 1, 0, 16, 0), (76, 1, 0, 16, 0)):
            for fraction in (127, 128):
                q = fork(p)
                q.put(0x09DD, 577, 2)
                q.put(0x09DC, fraction)
                q.put(0x09DA, phase)
                q.put(0x09FF, hp)
                q.put(0x09F2, speed_x, 2)
                q.put(0x09F4, speed_y, 2)
                early = wind(q, 223)
                self.assertEqual(0x08FD90 in early, delta != 0)
                self.assertEqual(q.word(0x09DD) * 256 + q.byte(0x09DC), 577 * 256 + fraction + delta)
                self.assertEqual((q.word(0x09F2), q.word(0x09F4)), (speed_x, speed_y & 65535))
                late = small(q, 223)
                crossed = fraction + delta < 0
                self.assertEqual(0x07F7A2 in late, crossed)
                self.assertEqual((q.byte(SMALL + 16), ring(q), q.word(REFRESH)),
                                 (3, (0, 2, 4, 8, 6, 0), 600) if crossed else (6, (0, 2, 4, 8), 378))
        self.assertEqual(mark_changes(p, 223, 252), {252: (3, 0, 8, 3, 8, 4)})

    def test_strike_chain_clear_code_survives_automatic_candidates_until_refresh(self):
        p = self.hit(0, 12)
        self.assertEqual(ring(p), (0, 2, 0))
        self.assertEqual(mark_changes(p, 3, 600), {
            20: (1, 0, 0, 1, 0, 0), 21: (1, 2, 2, 0, 2, 2), 69: (1, 0, 2, 0, 2, 4),
            89: (2, 1, 2, 0, 2, 6), 137: (2, 0, 2, 0, 0, 0), 138: (2, 0, 0, 1, 0, 4)})
        self.assertEqual((ring(p), p.word(REFRESH)), ((0, 2, 0), 1))
        tr = small(p, 601)
        self.assertLess(tr.index(0x07F79A), tr.index(0x07FD9B))
        self.assertEqual((ring(p), p.word(REFRESH), stamp(p)), ((0, 2, 0, 2), 600, (3, 0, 0, 1, 0, 0)))
        small(p, 602)
        self.assertEqual((p.word(REFRESH), stamp(p)), (599, (3, 2, 2, 0, 2, 2)))

    def test_high_tail_branches_through_six_only_on_the_return_to_a_low_code(self):
        shared = {20: (1, 0, 0, 1, 0, 0), 21: (1, 2, 4, 1, 4, 2), 45: (1, 0, 4, 1, 4, 4),
                  105: (2, 0, 4, 1, 4, 0), 106: (2, 1, 8, 3, 8, 2), 136: (2, 0, 8, 3, 8, 4),
                  156: (3, 1, 8, 3, 8, 6), 187: (3, 0, 8, 3, 0, 0)}
        for source in (2, 16):
            p = self.hit(1, source)
            self.assertEqual(ring(p), (0, 4, 8, 10) if source == 2 else (0, 4, 8, 6, 2))
            self.assertEqual(mark_changes(p, 3, 187), shared)
            if source == 2:
                self.assertEqual(mark_changes(p, 188, 218), {188: (3, 1, 10, 2, 10, 2), 218: (3, 0, 10, 2, 10, 4)})
                self.assertEqual(p.word(REFRESH), 383)
            else:
                small(p, 188)
                self.assertEqual(stamp(p), (3, 0, 6, 1, 6, 4))
                mark_changes(p, 189, 267)
                self.assertEqual((p.byte(HEAD), p.byte(SMALL + 2), p.byte(SCENE)), (4, 6, 1))
                self.assertEqual(mark_changes(p, 268, 270)[270], (4, 2, 2, 0, 2, 2))

    def test_mode_eight_actor_shortage_removes_the_hold_and_changes_the_lightning_gate(self):
        ready = self.hit(1, 2)
        mark_changes(ready, 3, 105)
        child = BODY + 64
        for full in (False, True):
            p = fork(ready)
            if full:
                for d in range(child, 0x10D8, 64):
                    p.put(d + 1, 1)
            tr = small(p, 106)
            self.assertEqual(stamp(p), (2, 1, 8, 3, 8, 2))
            self.assertEqual((p.byte(0x1F55), p.byte(SMALL + 30), p.byte(SMALL + 31)),
                             (1, 0, 0) if full else (1, 1, 20))
            writes = [v for a, v in p.writes if a & 65535 == child + 11]
            self.assertEqual(writes, [] if full else [3, 2])
            if full:
                p.put(child + 1, 0)
            else:
                self.assertIn(0x07FB05, tr)
                self.assertEqual((p.word(SMALL + 12), p.word(child), p.word(child + 10)), (child, 1, 0x0202))
            leave = 137 if full else 156
            for t in range(107, leave):
                tr = small(p, t)
                self.assertNotIn(0x07FAD2, tr)
                self.assertEqual(p.byte(HEAD), 2)
            self.assertEqual((p.byte(SMALL + 31), p.byte(0x1F55)), (0, 0))
            small(p, leave)
            self.assertEqual((p.byte(HEAD), p.byte(0x1F55)), (3, 1))
            mark_changes(p, leave + 1, leave + 30)
            tr = small(p, leave + 31)
            self.assertEqual((0x07FBCF in tr, 0x07FBDA in tr, p.word(child)), (not full, not full, 0))
            small(p, leave + 32)
            self.assertEqual((p.byte(SMALL + 2), p.byte(SCENE), p.byte(0x1F55)), (10, 2, int(full)))

    def test_weather_activation_survives_exhaustion_of_the_separate_projectile_pool(self):
        p = admit(self.base, self.rows)
        for slot in range(HELPER, 0x1518, 64):
            p.put(slot + 1, 1)
        tr = small(p, 0)
        self.assertIn(0x07F745, tr)
        self.assertNotIn(0x07F74B, tr)
        self.assertEqual((p.word(SMALL), p.byte(SCENE), ring(p)), (0x0201, 1, (0, 2)))
        p.put(HELPER + 1, 0)
        for t in range(1, 22):
            self.assertNotIn(0x07F745, small(p, t))
            self.assertEqual(p.word(HELPER), 0)
        self.assertEqual((p.byte(SMALL + 2), p.byte(SCENE)), (2, 0))

    def test_region_change_can_cancel_a_queued_orb_request_before_the_transition(self):
        ready = self.hit(0, 4)
        for x, region, expected in ((576, 3, (0,)), (577, 6, (0, 2, 4, 8)), (1313, 9, (0, 4, 8))):
            p = fork(ready)
            p.put(0x09DD, x, 2)
            tr = small(p, 3)
            self.assertEqual((p.byte(SMALL + 16), ring(p), p.word(REFRESH)),
                             (region, expected, 598 if region == 6 else 600))
            self.assertEqual(0x07F7A2 in tr, region != 6)
            self.assertNotIn(0x07F7B5, tr)
            self.assertEqual(p.byte(BODY + 57), 60)
        p = fork(ready)
        p.put(0x09DA, 0x58)
        before = p.word(0x09D6)
        tr = small(p, 3)
        self.assertNotIn(0x07FF03, tr)
        self.assertEqual((p.word(REFRESH), p.word(0x09D6), ring(p)), (599, before, (0, 2, 4, 8)))

    def test_second_owner_and_helper_loss_on_the_first_outdoor_exit(self):
        p = self.hit(0, 4)
        cross(p, self.rows[1][1])
        self.assertEqual((p.word(SMALL + 32), p.word(SMALL + 42), p.word(SMALL + 44)), (1, 25, 0xFB33))
        tr = small(p, 3)
        self.assertIn(0x07F705, tr)
        self.assertEqual((p.word(SMALL), p.word(SMALL + 32), p.byte(0x7EFB33)), (513, 0, 1))
        self.assertEqual(ring(p), (0, 2, 4, 8))
        for x in (6015, 6016):
            q = fork(p)
            q.put(0x09DD, x, 2)
            tr = small(q, 4)
            self.assertLess(tr.index(0x07FF03), tr.index(0x07F6D3))
            self.assertEqual((q.word(SMALL), q.word(HELPER), q.byte(0x7EFA11)), (513 if x < 6016 else 0, 1, 1))
            self.assertEqual(0x08FDA0 in wind(q, 5), x == 6016)
            self.assertEqual(q.word(HELPER), int(x < 6016))

    def test_queue_writer_wrap_capacity_and_intermediate_writes(self):
        for tail in range(16):
            first, second = (tail + 1) % 16, (tail + 2) % 16
            for free in range(3):
                for current in (0, 2, 4, 6, 8, 10):
                    for goal in (0, 2, 8, 10):
                        p = Probe(self.image, db=6, d=BODY)
                        p.put(HEAD, (first + free) % 16)
                        p.put(TAIL, tail)
                        p.put(RING + tail, current)
                        p.put(0, goal)
                        p.run(0x07FD27)
                        changes = []
                        if current != goal and current not in (4, 6):
                            if current < 4 and goal < 4 and free:
                                changes = [(first, goal)]
                            elif free == 2:
                                if current < 4:
                                    changes = [(first, 4), (second, goal)]
                                else:
                                    changes = [(first, 6), (first if goal >= 8 else second, goal)]
                        writes = [(addr - RING, value) for addr, value in p.writes if RING <= addr < HEAD]
                        self.assertEqual(writes, changes, (tail, free, current, goal))
                        self.assertEqual(p.byte(TAIL), changes[-1][0] if changes else tail)
                        self.assertEqual((p.word(REFRESH), p.m, p.ix), (600, 8, 8))

    def test_last_head_compares_the_index_byte_before_wrapping(self):
        for head in (14, 15):
            p = Probe(self.image, db=6, d=SMALL)
            p.put(HEAD, head)
            p.put(TAIL, (head + 1) % 16)
            p.put(SMALL + 3, 4)
            p.run(0x07F7C3, stop={0x07F806})
            self.assertEqual((p.byte(HEAD), p.byte(SMALL + 3)), ((head + 1) % 16, 4 if head == 14 else 6))
            self.assertEqual(p.y, 0 if head == 14 else 15)
            self.assertEqual(0x07F7F1 in p.trace, head == 15)

    def test_every_threshold_and_only_the_reachable_weight_groups(self):
        limits = (0, 576, 1312, 1984, 2848, 3840, 4160, 4992, 8192)
        groups = (0, 0, 4, 8, 0, 24, 8, 20, 0)
        codes = {0: (0,) * 4, 4: (2,) * 4, 8: (8,) * 4, 20: (2, 2, 8, 8), 24: (0, 2, 8, 8)}
        indices = set()
        for x in sorted({k + delta for k in limits for delta in (0, 1)}):
            for seed in range(4):
                p = Probe(self.image, db=6, d=SMALL)
                p.put(0x09D6, seed, 2)
                p.put(0x09DD, x, 2)
                p.put(0x09E0, 1023, 2)
                p.put(0, 0xA5)
                p.run(0x07FF03)
                index = next((j for j, lim in enumerate(limits) if x <= lim), len(limits))
                self.assertEqual((p.x, p.trace.count(0x07FF12)), (3 * index, index + 1))
                if index == len(limits):
                    self.assertEqual(p.byte(0), 0xA5)
                    self.assertNotIn(0x08CB42, p.trace)
                else:
                    self.assertEqual((p.y, p.byte(0)), (groups[index] + seed, codes[groups[index]][seed]))
                    self.assertEqual(p.trace.count(0x08CB42), 1)
                    indices.add(p.y)
        self.assertEqual(indices, set(range(12)) | set(range(20, 28)))
        p = Probe(self.image, db=6, d=SMALL, x=0x5A)
        p.put(0x09E0, 1024, 2)
        p.put(0, 0xA5)
        p.run(0x07FF03)
        self.assertEqual((p.byte(0), p.x), (0, 0x5A))
        self.assertNotIn(0x08CB42, p.trace)


if __name__ == "__main__":
    unittest.main()
