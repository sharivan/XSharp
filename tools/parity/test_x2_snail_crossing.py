"""B76. X2 Crystal Snail shot crossings, wall and floor timing, capture and expiry."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_snail_capture import BODY, PLAYER, FIRST, TRAPS, Watch, after, drain, fork, pack, point, start, visit

SIX = tuple(range(FIRST, FIRST+6*64, 64))


def scan(p):
    """Only the eight projectile slots. Preserve the camera and native room material map."""
    p.d = 0
    p.p |= M | X
    drain(p)
    for a in (0xE8, 0xEB, 0xEC, 0xED):
        p.put(a, 0)
    p.run(0x00D15A, limit=10000)


def launch(p, x, y, right, seed=1):
    """Call the volley request with a controlled body position and facing."""
    p.put(BODY+5, x+(-37 if right else 37), 2)
    p.put(BODY+8, y, 2)
    p.put(BODY+57, 64 if right else 0)
    p.put(0x09D6, seed, 2)
    p.d = BODY
    p.p |= M | X
    p.run(0x07BEC7)


def isolated(p, slot, group):
    q = fork(p)
    for s in group:
        if s != slot:
            q.put(s, 0, 2)
    return q


def state(p, s):
    return bytes(p.byte(s+i) for i in range(64))


def location(p, s):
    return *point(p, s), p.byte(s+4), p.byte(s+7)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SnailCrossingTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.idle = after(start(load_game("X2")), 0, 0)
        cls.reserved = after(cls.idle, 1, 7)
        cls.initial = after(cls.reserved, 8, 8)

    def test_the_four_patterns_keep_all_three_centers_at_initialization(self):
        for seed in range(4):
            for right in (False, True):
                p = fork(self.idle)
                launch(p, 5500, 640, right, seed)
                directions = [(seed+2-i) & 3 for i in range(3)]
                self.assertEqual((p.trace.count(0x00DB1C), p.trace.count(0x07BF0C)), (3, 3))
                self.assertEqual([p.byte(s+11) for s in TRAPS], directions)
                scan(p)
                self.assertEqual((p.trace.count(0x02D9BC), p.trace.count(0x02DA2E)), (3, 0))
                for s, direction in zip(TRAPS, directions):
                    self.assertEqual((p.word(s), p.word(s+2), location(p, s)), (0x201, 0, (5500, 640, 0, 0)))
                    speed = (256, 512, 768, 1280)[direction]
                    self.assertEqual((p.word(s+26), p.word(s+28), p.word(s+30)),
                                     (speed if right else 65536-speed, (4-direction)*256, 16))
                    self.assertEqual((p.word(s+32), p.byte(s+39), p.byte(s+57)), (0xDEDE, 2, 240))

    def test_solid_spawn_clears_the_requested_slots_before_contact_or_flight(self):
        for x, expected in ((5391, 0), (5392, 0x201), (5615, 0x201), (5616, 0)):
            p = fork(self.idle)
            launch(p, x, 640, False)
            scan(p)
            self.assertEqual([p.word(s) for s in TRAPS], [expected]*3)
            self.assertEqual(p.trace.count(0x02D9C4), 0 if expected else 3)
            self.assertNotIn(0x02DA7A, p.trace)
            self.assertNotIn(0x02DA2E, p.trace)

    def test_six_crossing_trajectories_match_their_solo_slots_until_cleared(self):
        p = fork(self.idle)
        p.put(0x1F1D, 1)
        launch(p, 5480, 640, True)
        launch(p, 5540, 640, False)
        solos = {s: isolated(p, s, SIX) for s in SIX}
        crossings = []
        for t in range(99):
            scan(p)
            for s, q in solos.items():
                scan(q)
                self.assertEqual(state(p, s), state(q, s), (t, hex(s)))
            for left, right in zip(SIX[:3], SIX[3:]):
                if p.byte(left) and p.byte(right) and location(p, left) == location(p, right):
                    crossings.append((t, p.byte(left+11), location(p, left)))
                    self.assertEqual((p.word(left+2), p.word(right+2), p.byte(left+57), p.byte(right+57)),
                                     (0, 0, 240-t, 240-t))
                    self.assertEqual(p.word(left+26)+p.word(right+26), 65536)
            self.assertEqual(any(p.word(s) for s in SIX), t < 98)
        self.assertEqual(crossings, [(6, 3, (5510, 635, 0, 80)), (10, 2, (5510, 623, 0, 112)),
                                     (15, 1, (5510, 602, 0, 128))])

    def test_unopposed_volley_has_three_independent_wall_and_clear_dates(self):
        p = fork(self.reserved)
        p.put(0x1F1D, 1)
        for t in range(8, 97):
            scan(p)
            for s, wall, y, remaining in zip(TRAPS, (32, 48, 68), (675, 652, 615), (216, 200, 180)):
                age = t-wall
                if age < 0:
                    self.assertEqual((p.word(s), p.word(s+2), p.byte(s+43), p.byte(s+57)), (0x201, 0, 0, 248-t))
                elif age < 28:
                    self.assertEqual((p.word(s), p.word(s+2), p.byte(s+43), p.byte(s+57)),
                                     (0x201 if age < 27 else 0x401, (0, 6, 0x106)[min(age, 2)], 2, remaining))
                    self.assertEqual(point(p, s), (5402 if age < 2 else 5394, y))
                    self.assertEqual((p.byte(s+39), p.byte(s+55), p.byte(s+17) & 64), (2, 0, 0) if not age else (0, 1, 0))
                    if age >= 2:
                        self.assertEqual(bool(p.byte(s+15) & 128), age >= 26)
                else:
                    self.assertEqual((p.word(s), p.word(s+2)), (0, 0))

    def test_right_wall_preserves_right_facing_and_adds_eight_to_x(self):
        p = fork(self.idle)
        launch(p, 5480, 640, True)
        p = isolated(p, FIRST, TRAPS)
        for step in range(55):
            scan(p)
            if step == 26:
                self.assertEqual((location(p, FIRST), p.byte(FIRST+43), p.word(FIRST+2)), ((5605, 635, 0, 240), 1, 0))
            if step == 27:
                self.assertIn(0x02DA6E, p.trace)
                self.assertEqual((p.word(FIRST+2), p.byte(FIRST+39), p.byte(FIRST+55)), (4, 0, 1))
            if 28 <= step <= 53:
                self.assertEqual((p.word(FIRST+2), p.byte(FIRST+17) & 64, location(p, FIRST), p.byte(FIRST+57)),
                                 (0x104, 64, (5613, 635, 0, 240), 214))
                self.assertEqual(p.word(FIRST), 0x201 if step < 53 else 0x401)
            if step >= 52:
                self.assertEqual(pack(p)[1].get(FIRST),
                                 (5613, 635, 42, 72, 64, 48, 19) if step <= 53 else None)
        self.assertEqual(p.word(FIRST), 0)

    def test_ceiling_keeps_flight_then_floor_starts_script_two(self):
        p = fork(self.idle)
        p.put(0x1F1D, 1)
        launch(p, 5540, 640, False, 2)
        p = isolated(p, FIRST, TRAPS)
        ceiling = []
        for step in range(163):
            scan(p)
            if p.byte(FIRST+43) & 8:
                ceiling.append(step)
                self.assertEqual((p.word(FIRST+8), p.word(FIRST+2), p.byte(FIRST+57)), (538, 0, 240-step))
            if step == 134:
                self.assertEqual((location(p, FIRST), p.byte(FIRST+43), p.word(FIRST+2)), ((5406, 693, 0, 80), 4, 0))
            if step == 135:
                self.assertIn(0x02DA65, p.trace)
                self.assertEqual((p.word(FIRST+2), p.byte(FIRST+39), p.byte(FIRST+55)), (2, 0, 1))
            if 136 <= step <= 161:
                self.assertEqual((p.word(FIRST+2), location(p, FIRST), p.byte(FIRST+57)), (0x102, (5406, 701, 0, 80), 106))
                self.assertEqual(p.word(FIRST), 0x201 if step < 161 else 0x401)
            if step >= 160:
                self.assertEqual(pack(p)[1].get(FIRST),
                                 (5406, 701, 42, 72, 0, 48, 16) if step <= 161 else None)
        self.assertEqual(p.word(FIRST), 0)
        self.assertEqual(ceiling, [*range(36, 52), 53, 54, 56, 58])

    def test_stored_floor_precedes_both_wall_sides_and_suppresses_contact(self):
        for mask, action in ((1, 4), (2, 6), (3, 4), (4, 2), (5, 2), (6, 2), (7, 2)):
            p = isolated(self.initial, FIRST, TRAPS)
            p.put(FIRST+43, mask)
            p.put(PLAYER+5, 5521, 2)
            scan(p)
            self.assertLess(p.trace.index(0x02DC1F), p.trace.index(0x08D756))
            self.assertNotIn(0x08D865, p.trace)
            self.assertNotIn(0x02DA49, p.trace)
            self.assertEqual((p.word(FIRST+2), p.byte(FIRST+57), p.byte(0x1F55)), (action, 240, 0))

    def test_expiring_flight_still_packs_the_last_moved_shot(self):
        p = isolated(self.initial, FIRST, TRAPS)
        p.put(FIRST+57, 2)
        for status, center in ((0x201, (5516, 680)), (0x401, (5511, 679))):
            scan(p)
            self.assertEqual(status, p.word(FIRST))
            self.assertEqual((*center, 42, 72, 0, 48, 0), pack(p)[1][FIRST])
        scan(p)
        self.assertNotIn(FIRST, pack(p)[0])

    def test_first_overlap_claims_the_latch_and_the_others_still_fly(self):
        for winner in range(3):
            p = fork(self.initial)
            for s in TRAPS[:winner]:
                p.put(s, 0, 2)
            p.put(PLAYER+5, 5518, 2)
            scan(p)
            self.assertEqual((p.byte(0x1F55), p.byte(0x0A7B), p.trace.count(0x02DA2E)), (8, 0x96, 1))
            for i, s in enumerate(TRAPS[winner:], winner):
                self.assertEqual((p.word(s+2), p.byte(s+39), p.byte(s+57)), (8, 0, 239) if i == winner else (0, 2, 239))
                self.assertEqual(point(p, s), ((5516, 680), (5518, 679), (5519, 678))[i])

    def test_last_flight_contact_checks_the_pre_correction_coordinate(self):
        q = fork(self.initial)
        q.put(0x1F1D, 1)
        for _ in range(9, 32):
            scan(q)
        for x in (5414, 5415, 5416, 5417):
            p = fork(q)
            p.put(PLAYER+5, x, 2)
            p.put(0x1F1D, 0)
            checkpoints = []

            def observe(pc):
                if p.d == FIRST and pc in (0x02DA2E, 0x02DA45, 0x02DA4D):
                    checkpoints.append((p.word(FIRST+5), p.byte(0x1F55), p.byte(FIRST+43)))

            p.trace = Watch(observe)
            scan(p)
            p.trace = list(p.trace)
            latch = 8 if x <= 5415 else 0
            self.assertEqual(checkpoints, [(5401, 0, 0), (5401, latch, 0), (5402, latch, 2)])
            self.assertEqual((p.word(FIRST+2), p.byte(0x0A7B)), (8, 0x96) if latch else (0, 0))
            scan(p)
            self.assertEqual((p.word(FIRST+2), p.byte(0x1F55)), (0x208, 8) if latch else (6, 0))

    def test_capture_and_escape_keep_the_siblings_on_their_own_clocks(self):
        p = fork(self.initial)
        for t in range(9, 97):
            raw = (0x8000 if t % 2 == 0 else 0x4000) if 42 <= t <= 91 else 0
            visit(p, t, raw)
            self.assertEqual(p.byte(0x1F55), 8 if 30 <= t <= 90 else 0)
            for s, clear in zip(TRAPS, (93, 76, 96)):
                self.assertEqual(p.word(s), 0x201 if t < clear-1 else 0x401 if t == clear-1 else 0)
            for s, wall, y, remaining in zip(TRAPS[1:], (48, 68), (652, 615), (200, 180)):
                if wall <= t < wall+28:
                    self.assertEqual(point(p, s), (5402 if t < wall+2 else 5394, y))
                    self.assertEqual(p.byte(s+57), remaining)
            if t == 92:
                self.assertEqual(p.trace.count(0x02DBE4), 9)
                self.assertEqual(p.word(TRAPS[-1]+2), 0x106)

    def test_without_terrain_the_counter_survives_leaving_the_display(self):
        p = fork(self.initial)
        p.put(0x1F1D, 1)
        for s in TRAPS:
            p.put(s+55, 1)
        for step in range(1, 241):
            scan(p)
            self.assertNotIn(0x02DA49, p.trace)
            for s in TRAPS:
                self.assertEqual((p.word(s), p.byte(s+57)), (0x201 if step < 240 else 0x401, 240-step))
            if step == 50:
                self.assertEqual([p.byte(s+14) for s in TRAPS], [0, 0x81, 0x81])
        self.assertEqual([point(p, s) for s in TRAPS], [(4321, 2248), (4801, 2008), (5041, 1768)])
        scan(p)
        self.assertEqual([p.word(s) for s in TRAPS], [0, 0, 0])

    def test_counter_one_still_runs_a_contact_check_before_removal(self):
        p = fork(self.initial)
        p.put(PLAYER+5, 5518, 2)
        p.put(FIRST+57, 1)
        scan(p)
        self.assertLess(p.trace.index(0x02DA88), p.trace.index(0x02DA3A))
        self.assertEqual((p.word(FIRST), p.word(FIRST+2), p.byte(0x1F55), p.byte(0x0A7B)), (0x401, 8, 8, 0x96))
        scan(p)
        self.assertEqual((p.word(FIRST), p.word(FIRST+2), p.byte(0x1F55)), (0, 0, 8))
        self.assertEqual([p.byte(s+57) for s in TRAPS[1:]], [238, 238])


if __name__ == "__main__":
    unittest.main()
