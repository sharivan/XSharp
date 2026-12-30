"""X3 Meta Capsule, stage 08. The mount is an independent low-priority OBJ."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_object_programs as programs
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class MetaMountTests(unittest.TestCase):
    def test_level_eight_selects_the_mount_before_the_body_but_below_terrain(self):
        image = asm.load_game("X3")
        task, _ = programs.probe_set("X3", image, programs.catalogue("X3", image), 8, 4)
        for x, y, variant in ((3856, 624, 0), (4064, 590, 1), (4288, 672, 0),
                              (4976, 656, 0), (5696, 830, 1), (5920, 1070, 1)):
            with self.subTest(x=x):
                p = Probe(image, db=6, d=0x0D18)
                for address, value in task.writes:
                    if 0x7F8200 <= address < 0x7F8400:
                        p.put(address, value)
                for offset, value in ((0, 1), (5, x), (8, y), (10, 0x16), (11, variant)):
                    p.put(p.d + offset, value, 2 if offset in (5, 8) else 1)
                p.run(0x07C064, limit=6000)
                flip = variant << 7
                self.assertEqual([p.byte(p.d+i) for i in (0x11, 0x12, 0x17, 0x18)], [0x2D | flip, 6, 0x98, 0xD0])
                p.d = 0x1818
                p.run(0x02F702, limit=2200)
                self.assertEqual([p.byte(p.d+i) for i in (0x11, 0x12, 0x17, 0x18)], [0x0D | flip, 0, 0x97, 0xD0])
                self.assertEqual((x, y + (-32 if variant else 32)), (p.word(p.d+5), p.word(p.d+8)))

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
