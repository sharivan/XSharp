"""X2 USA bank 08. A live Giga Crush still ticks the equipped arm charge."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank08_charge_switch import PLAYER, arm, empty_queues


def giga_visit(image, phase, held, *, switch_lock=1, input_lock=0, shot_gate=0):
    p = arm(image, 0)
    p.put(0x1FD0, 7)  # Helmet, arms and body.
    p.put(0x1FCA, 0x4000, 2)  # Spent Giga Crush.
    for off, value in ((2, 0x58), (3, phase), (0x33, 18), (0x35, switch_lock),
                       (0x36, 32), (0x37, 64 if held else 0), (0x3A, 32),
                       (0x57, 19), (0x58, 2), (0x82, 4), (0x6E, input_lock), (0x7D, shot_gate)):
        p.put(PLAYER+off, value)
    empty_queues(p)
    p.run(0x089428, limit=25000)
    return p


def charge(p):
    return tuple(p.byte(PLAYER+off) for off in (0x57, 0x58, 0x5B, 0x5A, 0x82, 0x8E, 0x8F))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08GigaCharge(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_charge_dispatch_precedes_all_giga_phases_with_the_shoulder_lock_set(self):
        path = (0x08BECC, 0x089602, 0x08BBD1, 0x089E21)
        for phase in range(0, 28, 2):
            for held in (True, False):
                with self.subTest(phase=phase, held=held):
                    p = giga_visit(self.image, phase, held)
                    self.assertEqual(list(path), [pc for pc in p.trace if pc in path])
                    self.assertEqual(18, p.byte(PLAYER+0x33))
                    self.assertEqual((20, 4, 4, 4, 0, 0, 0) if held else (19, 0, 0, 0, 4, 0, 0), charge(p))

    def test_charge_and_switch_locks_are_distinct(self):
        for gates in (dict(input_lock=1), dict(shot_gate=1)):
            with self.subTest(gates=gates):
                p = giga_visit(self.image, 24, True, **gates)
                self.assertEqual((19, 2, 0, 0, 4, 0, 0), charge(p))
                self.assertEqual(18, p.byte(PLAYER+0x33))
        p = giga_visit(self.image, 24, True, switch_lock=0)
        self.assertEqual(4, p.byte(PLAYER+0x33))
        self.assertIn(0x08BF56, p.trace)
        self.assertEqual((20, 4, 4, 4, 0, 0, 0), charge(p))


if __name__ == "__main__":
    unittest.main()
