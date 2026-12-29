"""X3 USA: execute orthogonal bounds during the shaft room panel hold."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3BeetleDoor(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_clamp_uses_the_old_bottom_then_approaches_the_shaft_stop(self):
        # Normal approach and a short dash jump before the lift arrives.
        for start, effective in ((1280, 1280), (1310, 1308)):
            with self.subTest(start=start):
                p = Probe(self.image, db=6, d=0x1E58, m=16)
                p.put(0x1F2A, 1)
                p.put(0x09DD, 4582, 2)
                p.put(0x09E0, 1455, 2)
                for offset, value in ((5, 4352), (8, start), (10, 2), (14, 4352), (16, 4352),
                                      (18, 1280), (20, effective), (22, 4352), (24, 4352),
                                      (32, 1280), (38, 1280)):
                    p.put(p.d+offset, value, 2)
                for tick in range(1, 17):
                    p.run(0x00E2A2)
                    self.assertEqual((4352, max(1280, start-2*tick)),
                                     (p.word(0x1E5D), p.word(0x1E60)))
                    p.run(0x00E379)
                    self.assertEqual(max(1280, effective-2*tick), p.word(0x1E6C))
                    self.assertEqual((4582, 1455), (p.word(0x09DD), p.word(0x09E0)))


if __name__ == "__main__":
    unittest.main()
