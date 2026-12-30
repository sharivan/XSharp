"""Original X3 Frost Shield recoil, admission at the camera border and the next reversal."""
import os
import unittest

from native_probe import Probe
from test_x3_task_resume import asm


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3FrostRecoil(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_recoil_wraps_before_the_visibility_check(self):
        for x, camera, right, submitted in (
            (0, 30, True, True), (0, 31, True, False), (1, 31, True, True),
            (0, 0, True, True), (-30, 0, True, True), (-31, 0, True, False),
            (285, 0, False, True), (286, 0, False, False),
        ):
            for variant in (0, 1):
                with self.subTest(x=x, camera=camera, right=right, variant=variant):
                    d = 0x1118
                    p = Probe(self.image, d=d, db=6)
                    p.put(d, 1)
                    p.put(d + 1, 2)
                    p.put(d + 5, x & 65535, 2)
                    p.put(d + 8, 64, 2)
                    p.put(d + 0x11, 0x46 if right else 6)
                    p.put(d + 0x16, 0x10)
                    p.put(d + 0x31, 0xE485, 2)
                    p.put(d + 0x38, 255)
                    p.put(d + 0x39, variant)
                    p.put(0x1E5D, camera, 2)
                    p.a = 0x33
                    p.run(0x01A732, limit=300)
                    self.assertEqual((2, 12, 120, 0x81), (p.byte(d+1), p.byte(d+2), p.byte(d+0x3A), p.byte(d+14)))
                    p.run(0x01A702, limit=300)
                    self.assertEqual((x + (-2 if right else 2)) & 65535, p.word(d+5))
                    self.assertEqual((2, 119, 0x81, 2) if submitted else (10, 119, 0, 1),
                                     (p.byte(d+1), p.byte(d+0x3A), p.byte(d+14), p.byte(0xE9)))
                    if submitted:
                        p.run(0x01A702, limit=300)
                        self.assertEqual((x & 65535, 2, 118, 0x81),
                                         (p.word(d+5), p.byte(d+1), p.byte(d+0x3A), p.byte(d+14)))


if __name__ == "__main__":
    unittest.main()
