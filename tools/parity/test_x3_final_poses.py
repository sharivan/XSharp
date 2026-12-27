"""X3 USA checkpoint four. First and repeat visits of fixed modes $14 and $16.

Reuse the post-reset setup and the exact second camera threshold. Exercise
the real fixed-slot dispatches directly and through their scene service pairs.
Only control counters are retained.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_final_checkpoint import setup
from test_x3_gauntlet_history import Staging


FIXED = 0x0CC8


def admit(image, mode):
    if mode == 20:
        p = setup(image)
        call = 0x00AC44
    else:
        p = Staging(image)
        p.put(0x1E70, 264, 2)
        p.put(0x1FB2, 1)
        p.run(0x00ADE2, stop=(0x00B47A,), limit=4000)
        call = 0x00AE09
    if call not in p.trace or 0x04DC97 not in p.trace:
        raise ValueError("Expected real fixed-mode admission")
    if (p.word(FIXED), p.word(FIXED + 2), p.word(FIXED + 5), p.byte(FIXED + 10)) != (
            255 | mode << 8, 0, 208, 1):
        raise ValueError("Unexpected fixed record")
    return p


def run_owner(p):
    p.d = 0
    p.run(0x00DA3B, limit=8000)
    if (p.d, p.db, p.m, p.ix, p.pc) != (FIXED, 6, 8, 8, 0x00DA4D):
        raise ValueError("Unexpected fixed return context")


def counters(p):
    return (p.byte(0x1F38), p.byte(0xA4), p.byte(FIXED + 19), p.byte(FIXED + 23),
            p.byte(FIXED + 15), p.byte(FIXED + 14))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class FinalPoses(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_suppression_keeps_the_header_and_delays_the_first_nonzero_latch(self):
        for mode in (20, 22):
            p = admit(self.image, mode)
            p.drain()
            p.put(0x1FB2, 65)
            run_owner(p)
            self.assertIn(0x03BA3A if mode == 20 else 0x03BA65, p.trace)
            self.assertNotIn(0x02D636, p.trace)
            self.assertNotIn(0x03BB37, p.trace)
            self.assertEqual((p.word(FIXED), p.byte(FIXED + 2)), (255 | mode << 8, 0))
            p.put(0x1FB2, 1)
            run_owner(p)
            self.assertEqual((p.byte(FIXED + 2), p.byte(FIXED + 22), p.word(FIXED + 49), p.word(FIXED + 32)),
                             (3, 74, 0xD6A8, 0xB40E))
            self.assertEqual(p.byte(FIXED + 17), 44 if mode == 20 else 38)
            self.assertEqual(p.trace.count(0x01804A), 1 if mode == 20 else 2)
            self.assertIn(0x03BAA9, p.trace)
            self.assertNotIn(0x03BA9D, p.trace)
            after = counters(p)
            p.put(0x1FB2, 65)
            run_owner(p)
            self.assertEqual(counters(p), after)
            self.assertNotIn(0x02D636, p.trace)
            p.put(0x1FB2, 1)
            p.drain()
            run_owner(p)
            self.assertNotIn(0x04B967, p.trace)
            self.assertIn(0x02D636, p.trace)

    def test_the_first_hold_checks_work_queued_during_setup(self):
        p = admit(self.image, 20)
        self.assertEqual((p.byte(0x1F38), p.byte(0xA4)), (9, 16))
        drained = deepcopy(p)
        drained.drain()
        for q, expected in ((p, (9, 16, 80, 128, 0, 129)), (drained, (25, 16, 79, 0, 0, 129))):
            run_owner(q)
            self.assertIn(0x03BA4D, q.trace)
            self.assertEqual(0x04B94A in q.trace, q is drained)
            self.assertEqual(0x04BCA2 in q.trace, q is drained)
            self.assertEqual(counters(q), expected)
            run_owner(q)
            self.assertNotIn(0x04B94A, q.trace)
            self.assertNotIn(0x04BCA2, q.trace)
            self.assertIn(0x02D636, q.trace)
            self.assertEqual(counters(q), expected)
            q.drain()
            self.assertEqual((q.byte(0x1F38), q.byte(0xA4)), (0, 0))
            run_owner(q)
            self.assertEqual(counters(q), (0, 0, 78, 0, 0, 129) if q is drained else (25, 16, 79, 0, 0, 129))

    def test_second_initialization_skips_the_load_and_preserves_wide_indexes(self):
        for busy in (0, 9):
            p = admit(self.image, 22)
            # The nonzero case is an isolated gate input. No earlier request
            # at the second checkpoint is assumed to have this size.
            p.put(0x1F38, busy)
            run_owner(p)
            self.assertNotIn(0x03BA8C, p.trace)
            self.assertEqual(counters(p), (busy + 22, 16, 1, 3, 0, 129))
            for pc in (0x03BA7E, 0x04B967, 0x03BA91, 0x04B94A, 0x04BCA2, 0x03BA99, 0x02D636):
                self.assertIn((pc, 0x20), p.executed)
            run_owner(p)
            self.assertIn((0x03BA8C, 0x30), p.executed)
            self.assertNotIn(0x03BA91, p.trace)
            self.assertIn((0x03BA99, 0x30), p.executed)
            self.assertEqual(counters(p), (busy + 22, 16, 1, 3, 0, 129))
            p.drain()
            run_owner(p)
            self.assertIn((0x03BA91, 0x30), p.executed)
            self.assertEqual(counters(p), (25, 16, 2, 4, 1, 129))

    def test_actor_and_hud_pair_separate_shared_queue_pressure_from_fixed_pose_duration(self):
        # Direct service pair with no grant between calls one and two.
        for mode, stage, rows in (
                (20, 0x00AC55, [(42, 40, 80, 128), (42, 40, 80, 128), (25, 16, 79, 0)]),
                (22, 0x00AED8, [(31, 32, 1, 3), (65, 56, 1, 3), (25, 16, 2, 4)])):
            p = admit(self.image, mode)
            for tick, expected in enumerate(rows):
                if tick == 2:
                    p.drain()
                p.d = 0
                p.run(stage, limit=21000)
                self.assertLess(p.trace.index(0x00D957), p.trace.index(0x00DA3B))
                self.assertLess(p.trace.index(0x00DA3B), p.trace.index(0x00DD59))
                self.assertEqual(counters(p)[:4], expected)
                self.assertEqual((p.d, p.db, p.m, p.ix), (0, 6, 8, 8))

    def test_repeat_gate_is_any_nonzero_work_even_after_the_queue_is_drained(self):
        for mode in (20, 22):
            p = admit(self.image, mode)
            p.drain()
            run_owner(p)
            p.drain()
            for work in (0, 1, 63, 64, 128, 255):
                # Isolate the accounting byte without fabricating a matching list.
                q = deepcopy(p)
                q.put(0x1F38, work)
                run_owner(q)
                self.assertIn(0x02D636, q.trace)
                self.assertEqual(0x04B94A in q.trace, work == 0)
                self.assertEqual(0x04BCA2 in q.trace, work == 0)
                if work:
                    self.assertEqual((q.byte(0x1F38), q.byte(0xA4), q.byte(FIXED + 19)),
                                     (work, 0, p.byte(FIXED + 19)))


if __name__ == "__main__":
    unittest.main()
