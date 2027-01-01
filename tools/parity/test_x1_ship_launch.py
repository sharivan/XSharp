"""Stage 01. Isolate the hull's $49/$81 launch and the vertical margin.

Use the observed integer launch from test_x1_launch_course. Supply only
the actor, player and camera for these independent regular-slot controls.
No device feedback, interrupt or presentation.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x1_bank82_successors import motion, select
from test_x1_bank83_riders import actor, level, visit
from test_x1_stage_admission import _clear_lists
from test_x1_chameleon_axemax import fork


D = 0x1068


def launch(top):
    p = Probe(load_game("X1"), db=0x86)
    actor(p, D, 0x49, 5492*256, 384*256)
    p.put(D+11, 0x81)
    p.put(0x1E4D, 5205, 2)
    p.put(0x1E50, top, 2)
    p.put(0x0BAD, 5333, 2)
    p.put(0x0BB0, 554, 2)
    visit(p, 0, D)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class ShipLaunch(unittest.TestCase):
    def test_wreck_impacts_and_stern_in_both_map_programs(self):
        # Hold the clock off the periodic debris pass. Run the complete
        # regular actor from a supplied defeat with the player to the left.
        cpu = level(load_game("X1"), 1)
        actor(cpu, D, 0x28, 5472 * 256, 98867)
        cpu.put(D + 1, 4)
        cpu.put(0x0BAD, 5220, 2)
        cpu.put(0x0BB0, 687, 2)
        impacts = []
        stern = [531, 531, 531, 532, 533, 534]
        for tick in range(468):
            _clear_lists(cpu)
            cpu.put(0x0B9C, 1)
            select(cpu, D)
            cpu.run(0x80D546, limit=45000)
            self.assertEqual(cpu.pc, 0x80FA93)
            if 0x8491BE in cpu.trace and cpu.byte(D + 43) & 4:
                impacts.append((tick, motion(cpu, D)[1], cpu.byte(D + 51)))
            if tick == 60:
                self.assertEqual(motion(cpu, D)[1], 113507)
                self.assertEqual([cpu.word(0x7EA672 + 2*i) for i in range(6)], stern)
            self.assertEqual(cpu.byte(D + 1), 6 if tick == 467 else 4)
        self.assertEqual(impacts, [
            (134, 171875, 21), (162, 175891, 22), (191, 180139, 23), (219, 184155, 24),
            (390, 294835, 24), (437, 294387, 24), (466, 295155, 24)])
        self.assertEqual(motion(cpu, D)[1], 295155)
        self.assertEqual([cpu.word(0x7E8330 + 2*i) for i in range(6)], stern)
        self.assertEqual([cpu.word(0x7EA672 + 2*i) for i in range(6)], [1]*6)

    def _rise(self, p, t):
        visit(p, t, D)
        self.assertEqual((p.pc, p.word(D)), (0x80FB38, 0x201))
        self.assertIn(0x87C5B0, p.trace)
        self.assertEqual(0x87C5C4 in p.trace, t == 1)
        self.assertEqual(0x87C5CC in p.trace, t == 32)
        self.assertEqual((p.word(D+2), p.byte(D+51)), (0x106 if t < 32 else 0, 32-t))
        self.assertEqual(motion(p, D), (5492*256, 384*256 - t*384, 0, 384))

    def test_previous_camera_top_and_early_release(self):
        p = launch(440)
        self.assertEqual((p.word(D), p.word(D+2), p.byte(D+51)), (0x201, 6, 0))
        self.assertIn(0x87C3C2, p.trace)
        self.assertNotIn(0x87C5B0, p.trace)
        for t in range(1, 6):
            self._rise(p, t)
        # Both paths start Y 376.5. Vary camera top by one pixel.
        q = fork(p)
        q.put(0x1E50, 441, 2)
        visit(q, 6, D)
        self.assertEqual((q.word(D), q.byte(D+51), motion(q, D)[1]), (0, 27, 376*256 + 128))
        self.assertIn(0x87C702, q.trace)
        self.assertNotIn(0x87C5B0, q.trace)
        self._rise(p, 6)
        p.put(0x1E50, 441, 2)
        visit(p, 7, D)
        self.assertEqual((p.word(D), p.byte(D+51), motion(p, D)[1]), (0, 26, 375*256))
        self.assertIn(0x87C702, p.trace)

    def test_last_rise_and_next_patrol_at_fixed_top(self):
        p = launch(384)
        for t in range(1, 33):
            self._rise(p, t)
        self.assertLess(p.trace.index(0x87C5CE), p.trace.index(0x87C5D0))
        visit(p, 33, D)
        self.assertIn(0x87C40C, p.trace)
        self.assertEqual((p.word(D+2), motion(p, D)[:2]), (0x200, (5492*256, 336*256)))
        visit(p, 34, D)
        self.assertEqual(motion(p, D)[:2], (5492*256 - 384, 336*256))


if __name__ == "__main__":
    unittest.main()
