"""X3 P02. Checks for the shared effect clock and allocator lifetime."""
from collections import Counter
import os
from pathlib import Path
import unittest
from unittest.mock import patch

import native_x3_frost_explosions as study


class Calendar(unittest.TestCase):
    def test_current_report(self):
        study.fp.asm.verify({study.DEST.name+".md": study.render()}, study.DEST.parent)

    def test_age_limits(self):
        self.assertEqual(study.descriptor(0), (0x8598, 1, 5, 0))
        self.assertEqual(study.descriptor(1), (0x859B, 2, 6, 0))
        self.assertEqual(study.descriptor(21), (0x85B0, 1, 13, 0))
        self.assertEqual(study.descriptor(22), (0x85B3, 2, 13, 128))
        for i in (-1, 23):
            with self.assertRaises(ValueError):
                study.descriptor(i)

    def test_held_and_restricted(self):
        self.assertEqual(study.owner_history(4013, 4044), list(range(4035, 4044)))
        self.assertEqual(study.owner_history(721, 744), [734])
        self.assertEqual(Counter(b-a for a, *_, b in study.CASES), {22: 15, 23: 2, 25: 1, 29: 1, 31: 1})
        with patch.object(study, "RESTRICTED", tuple(range(4035, 4043))):
            with self.assertRaisesRegex(ValueError, "4044"):
                study.verify()

    def test_owner_order(self):
        self.assertEqual(Counter((row[2], row[3]) for row in study.CASES),
                         {(17, 4): 13, (6, 4): 4, (6, 0): 1, (3, 2): 2})
        self.assertEqual(sum(row[-1]-row[0]+1 for row in study.CASES), 481)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Private X3 USA revision")
class Original(unittest.TestCase):
    def test_row_descriptors_and_six_branches(self):
        study.verify_rom(study.fp.asm.load_game("X3"))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_CAPTURES"), "Private P02 recording")
    def test_twenty_scheduler_windows(self):
        study.replay(study.fp.asm.load_game("X3"), Path(os.environ["XSHARP_TEST_X3_CAPTURES"]))


if __name__ == "__main__":
    unittest.main()
