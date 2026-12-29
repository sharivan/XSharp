"""X2 pad effect pose selection, camera limits and first/last scene slots."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_rematch_pad import interactive, MARKER


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Select a local X2 USA image")
class X2RematchEffect(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_hidden_initialization_and_camera_culling_keep_the_same_animation(self):
        images = (1, 1, 0, 2, 3, 3, 4, 0, 1, 1, 0, 2, 3, 3, 4, 5, 4)
        edges = ((-33, 0), (-32, 0), (287, 0), (288, 0),
                 (0, -17), (0, -16), (0, 239), (0, 240))
        for occupied in (0, 39):
            with self.subTest(occupied=occupied):
                p = interactive(self.image, 3)
                for n in range(occupied):
                    p.put(MARKER + 32 * n, 1)
                slot = MARKER + 32 * occupied
                p.put(slot + 4, 0x40)
                p.put(slot + 7, 0xC0)
                p.put(slot + 5, 197, 2)
                p.put(slot + 8, 155, 2)
                p.put(0x7F828F, 0x50)
                p.put(0x7F838F, 0x0E)
                p.put(0x0A03, 4)
                for _ in range(2):
                    p.run(0x2AF02D)
                for visit in range(1, 25):
                    p.put(0x09CC, visit)
                    p.run(0x2AF02D)
                self.assertEqual((1, 0x1A, 0x10, 0x2C), tuple(p.byte(slot + i) for i in (0, 2, 10, 11)))
                p.d = slot
                p.run(0x03EAC3)
                self.assertNotIn(0xD859, p.trace)
                self.assertEqual((197, 155, 0x82, 0x50),
                                 (p.word(slot + 5), p.word(slot + 8), p.byte(slot + 22), p.byte(slot + 24)))
                p.put(0x1E5D, 768, 2)
                p.put(0x1E60, 512, 2)
                for i, image in enumerate(images):
                    x, y = edges[i % len(edges)]
                    p.put(0x09DD, 768 + x, 2)
                    p.put(0x09E0, 512 + y, 2)
                    p.run(0x03EAC3)
                    self.assertIn(0xD859, p.trace)
                    self.assertEqual((768 + x, 512 + y), (p.word(slot + 5), p.word(slot + 8)))
                    self.assertEqual((0x40, 0xC0), (p.byte(slot + 4), p.byte(slot + 7)))
                    self.assertEqual(image, p.byte(slot + 23) & 127)
                    self.assertEqual(-32 <= x < 288 and -16 <= y < 240, p.byte(slot + 14) == 0x81)
                    self.assertEqual(i == len(images) - 1, bool(p.byte(slot + 15) & 128))
                p.put(0x09DD, 1024, 2)
                p.run(0x03EAC3)
                self.assertNotIn(0xD859, p.trace)
                self.assertEqual((0, 735), (p.word(slot), p.word(slot + 5)))


if __name__ == "__main__":
    unittest.main()
