"""X2 USA. Mask and operand lifetimes across the rocket's background transfer."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import test_x2_bank01_rocket as rocket
from test_x2_bank01_rocket import D, span, update


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2OstrichLight(unittest.TestCase):
    def test_enable_precedes_the_first_sum_and_outlives_the_scroll_owner(self):
        encounter = rocket.X2Bank01Rocket()
        encounter.image = load_game("X2")
        p = encounter.prepare()
        encounter.board(p, 7784, 4995)
        for tick in range(1, 121 + 511):
            update(p, tick & 255)
        self.assertEqual((8, 0), (p.byte(D + 2), p.byte(D + 3)))
        self.assertNotIn(0x01CC42, p.trace)
        for i in range(1, 65):
            update(p, i)
            self.assertEqual(i == 1, 0x01CC42 in p.trace)
            self.assertEqual(i == 64, 0x01CC79 in p.trace)
            level = max(0, (i - 2) // 2)
            self.assertEqual(bytes([0, 63, level, level, level]), span(p, 0xC9, 5))
        for y in (767, 768):
            p.put(0x9E0, y, 2)
            update(p, 0)
            self.assertEqual(bytes([0, 63, 31, 31, 31]), span(p, 0xC9, 5))
        for level in range(30, -1, -1):
            update(p, 0)
            self.assertEqual(bytes([0, 63 if level else 0, level, level, level]), span(p, 0xC9, 5))


if __name__ == "__main__":
    unittest.main()
