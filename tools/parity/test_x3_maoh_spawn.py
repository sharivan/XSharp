"""X3 Intro checkpoint two, the last downward step touches the floor before the next beam dispatch."""
import os
import unittest

import native_x3_maoh_room as room


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class OpeningReturn(unittest.TestCase):
    def test_final_teleport_step_lands_before_the_exit_cells(self):
        p = room.begin(room.asm.load_game("X3"))
        states = []
        for t in range(27):
            room.visit(p, t)
            states.append((p.word(0x09DD), p.word(0x09E0), p.byte(0x0A3C),
                           p.word(0x09DA), p.byte(0x09EF) & 127))
            if t == 13:
                self.assertIn(0x04921A, p.trace)
                self.assertNotIn(0x049222, p.trace)
            if t == 14:
                self.assertIn(0x049222, p.trace)
        self.assertEqual(states[11:15], [(6528, 680, 2, 0x0222, 60), (6528, 688, 1, 0x0222, 60),
                                         (6528, 687, 0, 0x0222, 60), (6528, 687, 0, 0x0422, 61)])
        self.assertEqual([s[4] for s in states[14:22]], [61, 61, 66, 65, 64, 63, 62, 0])
        self.assertEqual([s[0] for s in states[22:]], [6528, 6528, 6528, 6529, 6530])


if __name__ == "__main__":
    unittest.main()
