"""Additional Anglerge branch controls with explicit camera and slot state."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import test_x1_anglerge as ag
from test_x1_anglerge import ACTOR, SMALL, actor
from test_x1_anglerge_window import _pellet, _prepare


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class AnglergeBoundaries(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = ag.asm.load_game("X1")
        cls.addClassCleanup(ag.water.cache_clear)
        cls.addClassCleanup(ag._idle.cache_clear)

    def test_retreat_is_inclusive_at_288_reentry_is_strict_at_256(self):
        for i, (x, _) in ag.MARKERS.items():
            p = ag.admit(self.image, i)
            ag.position(p, i, 1, -88)
            actor(p, 1)
            for t, (offset, expected, flag) in enumerate(((288, 6, 0), (288, 6, 0), (287, 2, 2),
                                                          (256, 2, 2), (255, 4, 2)), 2):
                ag.entry.layers._camera(p, x-offset, 512, x-88)
                actor(p, t)
                self.assertEqual((p.byte(ACTOR+2), p.byte(0xBA1)), (expected, flag))
                self.assertEqual(0x82AF3C in p.trace, t in (3, 4))

    def test_rejected_window_starts_still_publish_the_previous_edges(self):
        # Only change camera top after selection. The generated starting
        # row is 633 - 32 + 10 - top. Seed one pair at the source.
        base = _prepare(self.image)
        for row in (-1, 0, 231, 232):
            p = deepcopy(base)
            p.put(0x1E50, 611-row, 2)
            p.put(0x7FD000, 0xAC)
            p.put(0x7FD0FF, 0xBE)
            actor(p, 103)
            self.assertEqual(p.word(ACTOR+54), row & 65535)
            rejected = row < 0 or row >= 232
            self.assertEqual(0x82B417 in p.trace, rejected)
            self.assertIn(0x82B181, p.trace)
            pair = (0xAC, 0xBE) if rejected else (162, 162) if not row else (255, 0)
            self.assertEqual((p.byte(0x7FD000), p.byte(0x7FD0FF)), pair)
            self.assertEqual((p.byte(0x7FD3FC), p.byte(0x7FD4FB)), pair)

    def test_projectile_hold_and_palette_restore_run_in_separate_branches(self):
        p = ag.choose(self.image, 19, -88, 1)
        actor(p, 102)
        actor(p, 103)
        self.assertEqual((p.word(ACTOR+2), p.byte(ACTOR+22)), (0x0208, 255))
        for t in range(104, 359):
            actor(p, t)
            self.assertIn(0x82AFF2, p.trace)
            self.assertNotIn(0x828358, p.trace)
            self.assertEqual((p.word(ACTOR+2), p.byte(ACTOR+22)), (0x0208 if t < 358 else 0, 358-t))
        p = _prepare(self.image)
        actor(p, 103)
        _pellet(p, hp=64)
        actor(p, 104)
        self.assertEqual((p.byte(ACTOR+42), p.byte(ACTOR+61)), (1, 9))
        actor(p, 105)
        self.assertLess(p.trace.index(0x82B7C1), p.trace.index(0x849B43))
        self.assertEqual((p.byte(ACTOR+42), p.byte(ACTOR+61)), (0, 8))
        self.assertEqual([p.byte(0x320+j) for j in range(32)], [p.byte(0x7FD5FA+j) for j in range(32)])

    def test_first_direction_switch_keeps_old_acceleration_sign(self):
        source = ag.columns.active_dispatch(self.image)
        s, = ag.pieces(source, 0x1B)
        base = ag.level(self.image, 1)
        for addr in (*range(SMALL, SMALL + 128), *range(0x1E4D, 0x1E54)):
            base.put(addr, source.byte(addr))
        # Hold the parent in each branch with its byte below the reset
        # threshold. These are isolated controls, not later column updates.
        for phase, timer, reset, target in ((0, 57, -448, 0x82F329), (4, 15, -1149, 0x82F2F7)):
            p = deepcopy(base)
            p.put(SMALL+2, phase)
            p.put(SMALL+11, 0xED)
            for t in range(1, 17):
                ag.effect(p, s, t)
                if t == 14:
                    self.assertEqual((p.byte(s+3), p.byte(s+16), ag.motion(p, s)[2]), (0, 1, 29))
                if t == 15:
                    self.assertEqual((p.byte(s+3), p.byte(s+16), ag.motion(p, s)[2]), (1, timer, reset-80))
            self.assertIn(target, p.trace)
            self.assertEqual((p.byte(s+3), p.byte(s+16), ag.motion(p, s)[2]), (1, timer-1, reset))
            if phase:
                for t in range(17, 31):
                    ag.effect(p, s, t)
                self.assertEqual((p.byte(s+3), p.byte(s+16), ag.motion(p, s)[2]), (0, 15, 1229))
