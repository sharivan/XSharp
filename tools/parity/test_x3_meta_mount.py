"""X3 Meta Capsule, stage 08. The mount is an independent low-priority OBJ."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class MetaMountTests(unittest.TestCase):
    def test_floor_and_ceiling_mount_keep_orientation_but_clear_obj_priority(self):
        image = asm.load_game("X3")
        for variant, flags, y in [(0, 0x2C, 704), (1, 0xAC, 640)]:
            with self.subTest(variant=variant):
                p = Probe(image, db=6, d=0x0D18)
                p.put(p.d + 5, 4288, 2)
                p.put(p.d + 8, 672, 2)
                p.put(p.d + 11, variant)
                p.put(p.d + 0x10, flags)
                p.put(p.d + 0x16, 0x2B)
                p.run(0x07C2A7, limit=2200)
                p.d = 0x1818
                self.assertEqual((p.word(p.d + 5), p.word(p.d + 8), p.word(p.d + 30)), (4288, y, 0x0D18))
                self.assertEqual(p.byte(p.d + 17), flags)
                p.run(0x02F702, limit=2200)
                self.assertEqual((p.byte(p.d + 17), p.byte(p.d + 18), p.byte(p.d + 23) & 127),
                                 (flags & 0xCF, 0, 23))


if __name__ == "__main__":
    unittest.main()
