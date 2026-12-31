"""X2 USA. Measure the wall sparks independently of X's own display flag."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from x2_agile_room import enter, tick
from test_x2_boss_exceptions import actor_call, clear_queues


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class AgileFlyerContacts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.first = enter(load_game("X2"))
        for frame in range(68):
            tick(cls.first, frame)

    def follow(self, right, y, display=0, *, at_split=False):
        p = deepcopy(self.first)
        slot, first, wall, x = (0x1358, 72, 230, 234) if right else (0x13D8, 92, 26, 22)
        visits = []

        def position():
            p.put(0x09D8, 0x0201, 2)
            p.put(0x09DD, 3072 + x, 2)
            p.put(0x09E0, 3072 + y, 2)
            p.put(0x09E6, display)
            p.put(0x09F8, 0xA153, 2)
            p.put(0x09FF, 32)

        def sample(cpu, address):
            if slot != address:
                return
            if not visits:
                self.assertEqual(0x022A, cpu.word(slot + 10))
                self.assertIn(0x29CD76, cpu.trace)
            if cpu.byte(slot):
                self.assertEqual(3072 + wall, cpu.word(slot + 5))
            visits.append((frame, cpu.word(slot + 8) - 3072, cpu.byte(slot + 7), cpu.byte(slot + 14),
                           cpu.byte(slot + 1), 0x08D865 in cpu.trace, 0x08D963 in cpu.trace,
                           cpu.byte(0x09FF) & 127, cpu.byte(slot)))
            if 0x08D752 in cpu.trace:
                self.assertLess(cpu.trace.index(0x08D752), cpu.trace.index(0x00D859))

        # Keep the receiver out of the arm when observing the very first
        # split contact. Other controls hold its location throughout.
        if not at_split:
            position()
        for frame in range(68, first + 34):
            if at_split and frame > first:
                # At y=37 the extended arm also hits X. Isolate the
                # actual child dispatcher for this one overlap control.
                clear_queues(p)
                actor_call(p, slot, 0xD1AA)
                sample(p, slot)
            else:
                tick(p, frame, sample)
                if at_split and frame == first:
                    position()
        self.assertEqual((first, 34), (visits[0][0], len(visits)))
        return visits

    def test_submission_disables_contact_long_before_the_wide_cull(self):
        for right in (False, True):
            visits = self.follow(right, -48)
            for move, (frame, y, fraction, latch, action, compare, hit, hp, active) in enumerate(visits):
                with self.subTest(right=right, frame=frame):
                    self.assertEqual(43 * 256 - 896 * min(move, 31), y * 256 + fraction)
                    self.assertEqual(0x81 if 1 <= move <= 16 else 0, latch)
                    self.assertEqual(2 <= move <= 17, compare)
                    self.assertEqual((False, 32), (hit, hp))
                    self.assertEqual((2, 1) if move < 32 else (4, 1) if move == 32 else (0, 0),
                                     (action, active))

    def test_last_inclusive_pixel_is_independent_of_player_submission(self):
        for right in (False, True):
            for y, first in ((-40, None), (-39, 17), (-17, 11), (0, 6)):
                for display in (0, 0x81):
                    with self.subTest(right=right, y=y, display=display):
                        rows = self.follow(right, y, display)
                        self.assertEqual([] if first is None else [first], [i for i, r in enumerate(rows) if r[6]])
                        self.assertEqual(32 if first is None else 30, rows[-1][7])

    def test_the_first_move_arms_the_spark_but_does_not_hurt(self):
        for right in (False, True):
            rows = self.follow(right, 37, at_split=True)
            self.assertEqual((False, False, 32), rows[1][5:8])
            self.assertEqual((True, True, 30), rows[2][5:8])


if __name__ == "__main__":
    unittest.main()
