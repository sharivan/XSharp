"""Check the X2 satellite resumption and the older Reploid's jump on the next visit."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_neons_impact as impact
import native_x2_neons_reploid as survivor


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class SatelliteResume(unittest.TestCase):
    def test_lethal_routine_rejoins_flight_before_testing_visibility(self):
        image = impact.asm.load_game("X2")
        slot = impact.B
        for visible in (0, 0x81):
            with self.subTest(visible=visible):
                clocks = []
                for routine in (2, 6):
                    cpu = impact.attack(image, visible=visible)
                    self.assertEqual(cpu.byte(slot + 1), 6)
                    # Compare the posted handler with ordinary flight at the
                    # same point in the weapon scan. Stop before the draw gate.
                    cpu.put(slot + 1, routine)
                    cpu.d = 0
                    cpu.s = 0x136
                    cpu._status(0x36)
                    cpu.run(0xCEA8, stop=(0x2AC39F,), limit=5000)
                    # Dispatch clears bit 7 and retains the previous low visibility bit.
                    self.assertEqual([cpu.byte(slot + k) for k in (1, 2, 14, 0x30, 0x38, 0x3D)],
                                     [2, 1, visible & 1, 0, 24, 88])
                    clocks.append(cpu.trace.elapsed)
                self.assertEqual(clocks, [2308, 2384])


    def test_jump_command_uses_current_distance_and_retains_both_coordinates(self):
        cpu = survivor.marker(impact.asm.load_game("X2"))
        for _ in range(16):
            survivor.project(cpu, 630, 682, 762, 788)
        self.assertEqual(survivor.snap(cpu)[1:8], [8, 64, 384, 512, 0xADD1, 6, 128])
        for player_x, clocks in ((390, 3932), (391, 3914), (644, 3914), (645, 3932), (898, 3932), (899, 3972)):
            with self.subTest(player_x=player_x):
                copy = survivor.fork(cpu)
                self.assertEqual(survivor.project(copy, 686, 682, player_x, 788), clocks)
                self.assertEqual(survivor.snap(copy)[1:8], [10, 64, 384, 512, 0xADD1, 5, 128])
                self.assertEqual(survivor.body(copy)[4:10], survivor.body(cpu)[4:10])
                self.assertIn(0x851E, copy.trace)

if __name__ == "__main__":
    unittest.main()
