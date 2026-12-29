"""X2 USA. Action $3A brings X to the position at which the Hunter can be called."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


PLAYER = 0x09D8


def start(image, offset, fraction=0):
    p = Probe(image, db=6, d=PLAYER)
    p.put(PLAYER + 2, 0x3A)
    p.put(PLAYER + 4, fraction)
    p.put(PLAYER + 5, 3072 + offset, 2)
    p.put(PLAYER + 8, 655, 2)
    p.put(0x1E5D, 3072, 2)
    return p


def step(p, grounded):
    p.put(PLAYER + 0x5E, 4 if grounded else 0)
    p.run(0x08B634)
    return p.byte(PLAYER + 3)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2HunterWalk(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_initial_fall_and_previous_support(self):
        p = start(self.image, 104, 108)
        p.put(PLAYER + 26, 944, 2)
        p.put(PLAYER + 28, 784, 2)
        self.assertEqual(2, step(p, False))
        self.assertEqual((0, 0, 64), (p.word(PLAYER + 26), p.word(PLAYER + 28), p.byte(PLAYER + 30)))
        for t in range(1, 9):
            self.assertEqual(2, step(p, False))
            self.assertEqual((655 * 256 + t * (t + 1) * 32, -64 * t & 65535),
                             (p.word(PLAYER + 8) * 256 + p.byte(PLAYER + 7), p.word(PLAYER + 28)))
        self.assertEqual(4, step(p, True))
        self.assertEqual(655 * 256 + 8 * 9 * 32, p.word(PLAYER + 8) * 256 + p.byte(PLAYER + 7))
        self.assertEqual(6, step(p, True))
        self.assertEqual((65536 - 376, 0), (p.word(PLAYER + 26), p.byte(PLAYER + 0x69)))

    def test_first_supported_visit_and_threshold_both_directions(self):
        for initial in (0, 28, 46, 47, 48, 49, 50, 91, 144, 204):
            for fraction in (0, 127, 255):
                with self.subTest(initial=initial, fraction=fraction):
                    p = start(self.image, initial, fraction)
                    self.assertEqual(4, step(p, True))
                    self.assertEqual(6, step(p, True))
                    speed = 376 if initial < 48 else -376
                    self.assertEqual((speed & 65535, 64 if speed > 0 else 0),
                                     (p.word(PLAYER + 26), p.byte(PLAYER + 0x69)))
                    x = initial * 256 + fraction
                    for _ in range(110):
                        done = abs((x >> 8) - 48) < 2
                        self.assertEqual(8 if done else 6, step(p, True))
                        if not done:
                            x += speed
                        self.assertEqual(x, (p.word(PLAYER + 5) - 3072) * 256 + p.byte(PLAYER + 4))
                        if done:
                            self.assertEqual(64, p.byte(PLAYER + 0x69))
                            break
                    else:
                        self.fail("The assigned player never stopped at the Hunter room threshold.")


if __name__ == "__main__":
    unittest.main()
