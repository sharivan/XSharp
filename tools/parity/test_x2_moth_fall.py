"""B96. One-pixel camera and residual subpixel controls for the first released Pararoid limb."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_pararoid_receivers import JUNK, LIMB_A
from test_x2_pararoid_tube import begin, fork, START, visit


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply X2 USA")
class Fall(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        p = begin(load_game("X2"), 62)
        visit(p, START)
        cls.actors = p

    def test_release_camera_and_fraction_pairs(self):
        for fraction, camera, end in ((0, 256, 33), (64, 256, 33), (64, 258, 33), (64, 259, 34),
                                      (224, 259, 33), (64, 286, 37), (0, 286, 37)):
            with self.subTest(fraction=fraction, camera=camera):
                self.fall(fraction, camera, end)

    def fall(self, fraction, camera, end):
        p = fork(self.actors)
        d = p.d = LIMB_A
        self.assertEqual((p.word(d+10), p.word(d+51), p.byte(d+18)), (0x615, JUNK, 4))
        # Supply the first release directly. The same active slot and initial velocity controls
        # are used throughout. The route begins here at (2912, 406 + 64/256), camera Y=256.
        p.put(d, 0x401, 2)
        p.put(d+2, 0)
        p.put(d+5, 2912, 2)
        p.put(d+7, fraction)
        p.put(d+8, 406, 2)
        p.put(d+26, 123, 2)
        p.put(d+28, 456, 2)
        p.put(d+30, 0, 2)
        p.put(d+55, 0)
        p.put(JUNK+57, 1)
        p.put(0x1E60, camera, 2)
        for age in range(1, end+1):
            p.put(0x09CC, 210+age)
            p.put(0xEB, 0)
            p.put(0x7C0, 0xBEEF, 2)
            p.x = p.byte(d+1)
            p.run(0x048DF4)
            self.assertEqual((p.d, p.db, p.m, p.ix), (d, 6, 8, 8))
            self.assertEqual((p.trace.count(0x048F7B), p.trace.count(0x048F8D)), (int(age == 1), 1))
            self.assertEqual((p.word(d+26), p.word(d+28), p.byte(d+55)), (0, 65536-64*age, 1))
            y, frac = divmod(406*256 + fraction + 32*age*(age+1), 256)
            self.assertEqual((p.word(d+5), p.word(d+8), p.byte(d+7)), (2912, y, frac))
            self.assertEqual((0x00D813 in p.trace, 0x08D752 in p.trace), (True, False))
            self.assertEqual(y-camera >= 288, age == end)
            self.assertEqual((0x00DB5C in p.trace, p.word(d)), (age == end, 0 if age == end else 0x401))
            queued = y-camera < 240 and not age % 2
            self.assertEqual((0x00D859 in p.trace, 0x00D8E6 in p.trace), (not age % 2, queued))
            self.assertEqual((p.byte(0xEB), p.word(0x7C0)), (int(queued), d if queued else 0xBEEF))


if __name__ == "__main__":
    unittest.main()
