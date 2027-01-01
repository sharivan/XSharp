"""X3 horizontal air dash timing, after setup and before recovery."""
import os
import unittest

import test_x3_player_action_work as action
from x3_task_work import asm


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3")
class HorizontalDashClock(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_timer_zero_keeps_the_last_move_and_bypasses_the_arm_and_spark(self):
        for right in (False, True):
            vx = 885 if right else -885
            for timer, fire, marker, expected in ((2, 31, 0, 1258), (2, 255, 0, 1198),
                                                   (13, 31, 64, 1988), (0, 31, 64, 1150)):
                with self.subTest(right=right, timer=timer, fire=fire, marker=marker):
                    fields = {2: 0x54, 3: 1, 0x0F: marker, 0x11: 0x62 if right else 0x22, 0x13: 2,
                              0x1A: vx & 255, 0x1B: vx >> 8 & 255, 0x1C: 0xC0, 0x1D: 255,
                              0x1E: 64, 0x2E: 0, 0x36: 128, 0x37: 1 if right else 2,
                              0x50: fire, 0x52: timer, 0x57: 0, 0x58: 0, 0x5E: 0,
                              0x69: 64 if right else 0, 0x7D: 1}
                    trace, clocks, _ = action.PlayerActionChecks.visit(self, fields)
                    start, stop = trace.index(0x048241) + 1, trace.index(0x048244)
                    work = sum(clocks[start:stop])
                    for service in (trace.motion, trace.display):
                        for a, b, *_ in service.calls:
                            if start <= a < stop:
                                work -= sum(clocks[a:b])
                    self.assertEqual(expected + (0 if right else 20), work)
                    self.assertIn(0x02D7F3, trace[start:stop])
                    self.assertEqual(timer > 0, 0x04B94A in trace[start:stop])
                    self.assertEqual(bool(timer and marker), 0x04B497 in trace[start:stop])
                    self.assertEqual((timer - 1) & 255, trace.cpu.byte(0x0A2A))
                    self.assertEqual(0x54 if timer else 0x56, trace.cpu.byte(0x09DA))
