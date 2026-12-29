"""Stage 06, X1 USA. Select the supplied standing and lightning descriptors."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe

BOLT, PLAYER = 0x1568, 0x0BA8


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class SlimerBoltEdges(unittest.TestCase):
    def test_previous_visibility_and_both_axes_at_the_third_bolt_descriptor(self):
        image = load_game("X1")
        for visible in (0, 1):
            for dx in (-11, -10, -9, 0, 9, 10, 11):
                for dy in (-14, -13, -12, 76, 77, 78):
                    cpu = Probe(image, d=BOLT, db=0x86)
                    for slot, x, y, box in ((BOLT, 3116, 867, 0xC2E1),
                                            (PLAYER, 3116 + dx, 867 + dy, 0xA552)):
                        cpu.put(slot + 5, x, 2)
                        cpu.put(slot + 8, y, 2)
                        cpu.put(slot + 32, box, 2)
                        cpu.put(slot + 39, 16)
                    cpu.put(BOLT + 14, visible)
                    cpu.put(BOLT + 38, 4)
                    cpu.run(0x849B03, stop=(0x849D07,), limit=2000)
                    self.assertEqual(cpu.pc == 0x849D07, bool(visible and abs(dx) <= 10 and -13 <= dy <= 77),
                                     (visible, dx, dy))


if __name__ == "__main__":
    unittest.main()
