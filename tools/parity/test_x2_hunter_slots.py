"""X2 USA. The delegating Hunter waits on the selected address rather than an actor ID."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank04_hunters import BODY, COMMANDS, room


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2HunterSlots(unittest.TestCase):
    def test_parent_waits_for_a_reused_address(self):
        image = load_game("X2")
        for child in (BODY + 64, BODY + 14 * 64):
            for active in (0, 1, 2, 128, 255):
                with self.subTest(child=child, active=active):
                    p = room(image, 1, 2)
                    p.d = BODY
                    p.put(BODY + 1, 8)
                    p.put(BODY + 2, 0)
                    p.put(BODY + 56, child, 2)
                    p.put(child, active)
                    p.put(child + 1, 2)
                    p.put(child + 10, 0x27)
                    p.run(0x04B793, hooks=COMMANDS)
                    self.assertEqual(8 if active else 4, p.byte(BODY + 1))
                    if not active:
                        self.assertEqual((10, 1), (p.byte(BODY + 2), p.byte(BODY + 51)))


if __name__ == "__main__":
    unittest.main()
