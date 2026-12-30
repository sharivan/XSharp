"""B198/B203. X2 opening camera and two BG2 scroll writers, without a video interrupt."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x2_intro_arrival import entry, ready, load_game, play, world


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the local X2 USA revision")
class IntroRoad(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        p = entry(load_game("X2"))
        ready(p, first=True)
        for _ in range(693):
            play(p)
        cls.start = p

    def test_first_left_limit_survives_the_release(self):
        p = deepcopy(self.start)
        self.assertEqual(world(p), (4016, 655, 3936, 512))
        for _ in range(100):
            play(p, 0x200)
            self.assertEqual((p.word(0x1E66), p.word(0x1E6E)), (3936, 3936))
            self.assertEqual(world(p)[2], 3936)
        self.assertEqual(world(p), (3944, 655, 3936, 512))

    def test_checkpoint_keeps_the_two_bands_until_the_road_releases_bg2(self):
        p = deepcopy(self.start)
        saw_marker = False
        for _ in range(360):
            p.put(0x0A43, 60)
            play(p, 0x100)
            x, y, left, top = world(p)
            self.assertEqual(p.byte(0x1FB4), int(x >= 4192))
            self.assertEqual((p.word(0x1E9D), p.word(0x1EA0)), (0, 1280))
            self.assertIn(0x4D745, p.trace)
            if x >= 4288:
                break
            if x >= 4192:
                saw_marker = True
            self.assertEqual(p.byte(0x1E99), 12)
            self.assertEqual(p.word(0x1E6E), 3936)
            self.assertEqual((p.word(0x973), p.word(0x976), p.word(0x979)),
                             (left >> 1, left >> 1, left << 1))

        self.assertTrue(saw_marker)
        self.assertIn(0x4D76F, p.trace)
        self.assertIn(0x4D776, p.trace)
        self.assertEqual((p.word(0x1E66), p.word(0x1E6E)), (3936, 4160))
        self.assertEqual(p.byte(0x1E99), 2)
        for tick in range(90):
            play(p, 0x100)
            self.assertEqual(p.word(0x1E66), 4160)
            self.assertEqual(p.word(0x1EA0), max(512 - 16 * tick, 256))
            target = (world(p)[2] >> 1) - 2432
            initial = target + 256 if tick == 0 else initial - 16
            self.assertEqual(p.word(0x1E9D), max(initial, target) & 0xFFFF)
        for _ in range(240):
            play(p, 0x200)
        self.assertEqual(world(p), (4168, 655, 4160, 512))


if __name__ == "__main__":
    unittest.main()
