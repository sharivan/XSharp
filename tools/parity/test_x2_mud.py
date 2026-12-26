"""X2 floor handler $11, including its counterpart in the X3 terrain review."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x1_mud import FLOORS, census, check_table


class MudFloor(unittest.TestCase):
    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 for X2 USA")
    def test_x2_selects_the_same_fractional_step_with_no_matching_base_cells(self):
        image = asm.load_game("X2")
        check_table(self, "X2", image)
        self.assertEqual(census("X2", image), ({}, {9: 2}))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3 for X3 USA")
    def test_x3_table_and_untouched_base_cells(self):
        image = asm.load_game("X3")
        check_table(self, "X3", image)
        self.assertEqual(census("X3", image), ({}, {}))

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in FLOORS),
                         "Set all three XSHARP_TEST_ROM variables")
    def test_all_three_share_the_exact_32_byte_handler(self):
        self.assertEqual(len({asm.read(asm.load_game(g), row[3], 32) for g, row in FLOORS.items()}), 1)


if __name__ == "__main__":
    unittest.main()
