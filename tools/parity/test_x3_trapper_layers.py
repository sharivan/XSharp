"""Verify the native Trapper Light controller, beam and floor flash separately."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class TrapperLayersTests(unittest.TestCase):
    def test_endpoint_alone_moves_behind_solid_terrain(self):
        image = asm.load_game("X3")
        for role, flags, duration, frame, offset, point in (
            (0, 0x2F, 60, 0x94, 0, (608, 2648)),
            (2, 0x2F, 2, 0x86, 32, (568, 2736)),
            (4, 0x0F, 60, 0x8B, 48, (568, 2744)),
        ):
            with self.subTest(role=role):
                base = 0x1818
                p = Probe(image, db=6, d=base)
                for i, v in ((0, 1), (3, role), (10, 0x2D), (11, 1), (0x16, 0x9B),
                             (0x11, 0x2F), (0x1B, 18), (0x1C, 5)):
                    p.put(base + i, v)
                p.put(base + 5, 608, 2)
                p.put(base + 8, 2648, 2)
                p.run(0x01FB67, limit=3500)
                self.assertEqual([p.byte(base + i) for i in (1, 2, 17, 18, 19, 22, 23, 26)],
                                 [2, role, flags, 2 if role == 4 else 4, duration, 0x9B, frame, offset])
                self.assertEqual((p.word(base + 5), p.word(base + 8)), point)


if __name__ == "__main__":
    unittest.main()
