"""B74. The detached shell keeps the old slot fractions and one last display entry."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank07_snail_contact import BODY, SHELL, SHOT, actor_pass, arm_mine, body_turn, ready
from test_x2_bank07_snail_recovery import signed
from test_x2_snail_capture import fork, pack, point
from test_x2_snail_crossing import scan


def turn(p, clock):
    # Clear all six presentation queues, including $EB for projectile $0D.
    for a in (0xE8, 0xEB, 0xEC, 0xED):
        p.put(a, 0)
    actor_pass(p, clock)


def arm(p, right, x):
    p.put(BODY+5, x, 2)
    p.put(BODY+17, 105 if right else 41)
    p.put(BODY+57, 64 if right else 0)
    arm_mine(p)
    p.put(0x09DD, x+(37 if right else -37), 2)
    if right:
        p.put(0x09E9, 0)
        p.put(0x0A0F, 0)


def position(p, s=SHELL):
    return *point(p, s), p.byte(s+4), p.byte(s+7)


def velocity(p):
    return signed(p.word(SHELL+26)), signed(p.word(SHELL+28))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SnailDetachedTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.base = ready(load_game("X2"))

    def test_exposed_mine_hit_detaches_and_rebounds_in_both_directions(self):
        for right in (False, True):
            p = fork(self.base)
            origin = 5424 if right else 5584
            arm(p, right, origin)
            wall = 104+right
            sign = 1 if right else -1
            impact = 5412 if right else 5595
            contacts = []
            for t in range(173):
                turn(p, t+1)
                if t == 0:
                    self.assertEqual((point(p, SHOT), p.byte(BODY+39) & 127), ((origin+12*sign, 681), 29))
                if t < 100:
                    self.assertEqual(p.word(SHELL), 0)
                    continue
                self.assertEqual((p.word(0x1F56), p.byte(SHELL+10), p.byte(SHELL+17) & 64), (SHELL, 13, 64*right))
                if t == 100:
                    self.assertEqual((p.word(SHELL), position(p), p.byte(BODY+7)), (1, (origin, 681, 0, 0), 76))
                    self.assertIn(0x07BFBB, p.trace)
                    self.assertEqual(pack(p)[0], [BODY])
                    continue
                if t == 101:
                    self.assertEqual((point(p, SHELL), velocity(p), p.byte(SHELL+47)), ((origin, 681), (-1024*sign, 0), 2))
                if t == wall:
                    self.assertEqual((point(p, SHELL), p.byte(SHELL+43)), ((impact, 681), 2 if right else 1))
                if t == wall+1:
                    self.assertEqual((point(p, SHELL), velocity(p), p.byte(SHELL+56)), ((impact+sign, 681), (256*sign, 1024), 3))
                if 0x02DCF0 in p.trace:
                    contacts.append((t, p.byte(SHELL+56), p.word(SHELL+8), p.byte(SHELL+7), signed(p.word(SHELL+28))))
                if t in (101, wall, wall+34, wall+35, wall+50, wall+54, wall+55, 172):
                    slots, records = pack(p)
                    self.assertEqual(slots, [BODY, SHELL])
                    self.assertEqual(records[SHELL][:2], point(p, SHELL))
                    self.assertEqual(records[SHELL][4:], (64*right, 46, 44 if t <= wall+34 else 45))
                    self.assertEqual(p.byte(SHELL+47), 2 if t < wall+34 else 0)
                self.assertNotIn(0x07BDC6, p.trace)
            self.assertEqual(contacts, [(wall+35, 2, 684, 64, 512), (wall+51, 1, 685, 128, 192),
                                        (wall+55, 0, 686, 192, 0)])
            self.assertEqual((p.byte(SHELL+2), position(p), p.byte(SHELL+43)), (4, (5466 if right else 5541, 686, 0, 192), 4))

    def test_jump_and_run_keep_the_last_shell_record_on_the_collection_visit(self):
        for right in (False, True):
            base = fork(self.base)
            arm(base, right, 5424 if right else 5584)
            for t in range(173):
                turn(base, t+1)
            for jump in (False, True):
                p = fork(base)
                collect = 264 if jump else 221
                for t in range(173, collect+2):
                    # Select the low clock bit at the recovery decision.
                    turn(p, t+(0 if jump else 1))
                    if t == 173:
                        self.assertEqual(p.byte(BODY+2), 20 if jump else 22)
                    if t < collect:
                        self.assertEqual(p.word(SHELL), 0x201)
                        continue
                    self.assertEqual((p.word(SHELL), p.word(SHELL+2), p.word(0x1F56)), (0, 0, SHELL))
                    slots, records = pack(p)
                    if t == collect:
                        self.assertLess(p.trace.index(0x00D8EB), p.trace.index(0x07BFFE))
                        self.assertEqual((p.byte(0xEB), p.word(0x7C0)), (1, SHELL))
                        self.assertEqual(slots, [BODY, SHELL])
                        self.assertEqual(records[SHELL][:2], (5466 if right else 5541, 686))
                        self.assertEqual(records[SHELL][4:], (64*right, 46, 45))
                        self.assertEqual(p.byte(BODY+58) & 128, 0 if jump else 128)
                        self.assertEqual(p.word(BODY+2), 24)
                        self.assertEqual(records[BODY][6], 17 if jump else 41)
                    else:
                        self.assertEqual((slots, p.byte(0xEB), p.word(BODY+2)), ([BODY], 0, 0x118))
                        self.assertEqual((p.byte(BODY+58) & 129, records[BODY][6]), (1, 17))
                    self.assertEqual(records[BODY][4], 64*(right != jump))
                    expected = ((5457, 681, 208, 180) if right else (5549, 681, 48, 180)) if jump else (
                        5481 if right else 5526, 681, 0, 52)
                    self.assertEqual(position(p, BODY), expected)

    def test_contact_bit_allows_collection_even_with_three_bounces_still_pending(self):
        p = fork(self.base)
        arm(p, False, 5584)
        for t in range(139):
            turn(p, t+1)
        self.assertEqual((p.byte(SHELL+2), p.byte(SHELL+43), p.byte(SHELL+56)), (2, 4, 3))
        # Isolate a runner's decision before the next shell scan.
        for grounded in (False, True):
            q = fork(p)
            q.put(BODY+2, 0x416, 2)
            q.put(BODY+5, 5546, 2)
            q.put(BODY+57, 64)
            q.put(SHELL+43, 4 if grounded else 0)
            body_turn(q, 139)
            self.assertEqual(0x07BFFE in q.trace, grounded)
            self.assertEqual((q.word(SHELL), q.word(BODY+2)), (0, 24) if grounded else (0x201, 22))

    def test_a_prior_trap_supplies_the_fraction_of_the_next_shell(self):
        p = fork(self.base)
        p.put(BODY+5, 5558, 2)
        p.put(BODY+56, 24)
        p.put(0x09D6, 1, 2)
        p.put(0x09DD, 5398, 2)
        for t in range(48):
            p.put(0x1F1D, 1)
            turn(p, t+1)
        self.assertEqual((p.word(BODY+2), p.byte(SHELL+10), position(p)), (0, 11, (5394, 675, 0, 192)))
        p.put(0x1F1D, 0)
        # Start the mine on the first idle visit without altering the body.
        arm_mine(p)
        p.put(0x09DD, 5521, 2)
        for t in range(100):
            turn(p, t+49)
            if t == 12:
                self.assertIn(0x02DC17, p.trace)
                self.assertEqual((p.word(SHELL), p.byte(SHELL+7)), (0, 192))
        self.assertEqual((p.word(SHELL), p.byte(SHELL+7), p.byte(BODY+7)), (0, 192, 76))
        q = fork(p)
        q.put(SHELL+7, 0)
        for t in range(100, 167):
            for branch in (p, q):
                turn(branch, t+49)
            self.assertEqual(velocity(p), velocity(q))
            self.assertEqual((p.byte(SHELL+2), p.byte(SHELL+43)), (q.byte(SHELL+2), q.byte(SHELL+43)))
            if t <= 112:
                self.assertEqual(point(p, SHELL), point(q, SHELL))
                self.assertEqual((p.byte(SHELL+7), q.byte(SHELL+7)), (192, 0))
            if t in (100, 101):
                self.assertEqual((p.byte(SHELL+10), p.word(SHELL+8)), (13, 681))
                self.assertFalse(any(a & 65535 == SHELL+7 for a, v in p.writes))
            if t == 113:
                self.assertEqual(position(p), (5593, 678, 0, 0))
                self.assertEqual(position(q), (5593, 677, 0, 64))
                self.assertEqual((pack(p)[1][SHELL][1], pack(q)[1][SHELL][1]), (678, 677))
            if t in (145, 161, 165):
                self.assertEqual((p.byte(SHELL+43), p.word(SHELL+8), q.word(SHELL+8)), (4, 686, 686))
        self.assertEqual((position(p), position(q)), ((5541, 686, 0, 128), (5541, 686, 0, 192)))

    def test_coincident_side_and_floor_stop_before_reversal_only_on_the_last_contact(self):
        for remaining in (1, 2):
            p = fork(self.base)
            p.d = SHELL
            for off, value in ((2, 2), (22, 46), (30, 64), (43, 5), (56, remaining)):
                p.put(SHELL+off, value)
            for off, value in ((5, 5595), (8, 686), (26, 256), (28, 0xFB00)):
                p.put(SHELL+off, value, 2)
            p.run(0x02DCDE)
            self.assertEqual(p.byte(SHELL+56), remaining-1)
            if remaining == 1:
                self.assertEqual((p.byte(SHELL+2), position(p), velocity(p)), (4, (5595, 686, 0, 0), (256, -1280)))
                self.assertNotIn(0x02DD11, p.trace)
            else:
                self.assertLess(p.trace.index(0x02DCF0), p.trace.index(0x02DD21))
                self.assertEqual((p.byte(SHELL+2), position(p), velocity(p)), (2, (5594, 683, 0, 64), (-256, 704)))

    def test_the_first_integer_difference_is_at_fraction_192_in_either_facing(self):
        for right in (False, True):
            for fraction in (0, 191, 192, 255):
                p = fork(self.base)
                p.put(BODY+5, 5424 if right else 5584, 2)
                p.put(BODY+57, 64 if right else 0)
                p.put(SHELL+4, 193)
                p.put(SHELL+7, fraction)
                p.d = BODY
                p.run(0x07BF9D)
                for _ in range(6+right):
                    scan(p)
                self.assertEqual((p.byte(SHELL+4), p.word(SHELL+8), p.byte(SHELL+7)),
                                 (193, 677+(fraction >= 192), (fraction+64) & 255))
                self.assertEqual(signed(p.word(SHELL+28)), 960)


if __name__ == "__main__":
    unittest.main()
