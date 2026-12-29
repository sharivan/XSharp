"""X2 USA held buster. Count $08:9602 JSR through $08:BBD1 and RTS."""

import os
import unittest

from annotated_routines import load_game
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x2_bank08_charge_switch import PLAYER, arm


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2")
class HeldStockClock(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def held(self, upgraded, phase, counter, timer, blink):
        p = arm(self.image, 0)
        p.put(0x1FD0, 0x42 if upgraded else 0x40)
        level = {4: 4, 6: 2, 8: 1, 10: 1}[phase]
        pair = 4 if phase >= 8 else 0
        stock = {4: 0, 6: 0, 8: 1, 10: 2}[phase]
        for offset, value in ((0x57, counter), (0x58, phase), (0x5B, level),
                              (0x5A, timer), (0x82, pair + blink),
                              (0x8E, stock), (0x8F, stock)):
            p.put(PLAYER + offset, value)
        p.trace = PlayerTrace(p)
        p.run(0x08BBD1, limit=4500)
        # JSR absolute with slow accesses. The final RTS is in the trace.
        ticks = 46 + sum(cost(*op, following)
                         for op, following in zip(p.trace.operations, p.trace[1:] + [0]))
        return ticks, tuple(p.byte(PLAYER + offset) for offset in (0x57, 0x58, 0x8E, 0x8F))

    def test_both_palette_pairs_across_the_stock_thresholds(self):
        for phase, counter, expected, state in (
                (4, 79, 1256, (80, 6, 0, 0)),
                (6, 138, 1140, (139, 6, 0, 0)),
                (6, 139, 1442, (140, 8, 1, 1)),
                (8, 198, 1186, (199, 8, 1, 1)),
                (8, 199, 1302, (200, 10, 2, 2)),
                (10, 200, 1074, (200, 10, 2, 2))):
            for timer in (1, 2):
                for blink in (0, 2):
                    with self.subTest(counter=counter, timer=timer, blink=blink):
                        clocks = expected + (5502 - blink if timer == 1 else 0)
                        self.assertEqual((clocks, state), self.held(True, phase, counter, timer, blink))

    def test_unarmored_counter_passes_the_threshold_and_wraps(self):
        for counter, clocks in ((138, 1072), (139, 1136), (140, 1136),
                                (200, 1136), (254, 1136), (255, 1072)):
            with self.subTest(counter=counter):
                self.assertEqual((clocks, ((counter + 1) & 255, 6, 0, 0)),
                                 self.held(False, 6, counter, 2, 0))


if __name__ == "__main__":
    unittest.main()
