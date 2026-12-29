"""A17. Follow the player while boarding shifts both camera edges.

Start at controlled contact as in test_x1_boarding_overlap. Use the two
approaches' measured integer and fractional player coordinates and initial
room bounds. Only the actor and foreground camera execute after setup.
No slot or player-position changes between visits.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import M
from test_x1_boarding_overlap import D, P, initial, load_game, visit


def prepare(image, x, y, fx, fy):
    p = initial(image, dx=x-6208, dy=y-352, hp=9)
    p.put(P+4, fx)
    p.put(P+7, fy)
    for address, value in (
        (0x1E4D, x-128), (0x1E50, 226), (0x1E56, 5584), (0x1E58, 6400), (0x1E5C, 287),
    ):
        p.put(address, value, 2)
    p.d = 0
    p.run(0x80DDF1)
    p.p &= ~M
    p.run(0x818208, stop=(0x818220,))
    p.p |= M
    return p


def next_pair(p):
    p.d = D
    visit(p)
    actor = p.trace.copy()
    held = p.word(P+5)
    p.d = 0
    p.run(0x80DDF1)
    return actor, held


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class BoardingCamera(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X1")

    def test_both_entrances(self):
        for x, y, fx, fy in ((6212, 356, 0x70, 9), (6249, 354, 0x8C, 16)):
            p = prepare(self.image, x, y, fx, fy)
            for t in range(229):
                actor, held = next_pair(p)
                with self.subTest(x=x, visit=t):
                    self.assertEqual(0x87C0E3 in actor, t == 0)
                    self.assertEqual((p.word(P+2), p.byte(P+39)), (0x0046, 9))
                    self.assertEqual((p.byte(P+4), p.byte(P+7)), (fx, fy))
                    left = max(5984, x-128-2*max(0, t-16))
                    pair = (5584, 6400) if t < 16 else (5984, max(left-2, 5984))
                    self.assertEqual((p.word(0x1E4D), p.word(0xB4)), (left, left))
                    self.assertEqual((p.word(0x1E56), p.word(0x1E58)), pair)
                    self.assertEqual((p.word(0x1E5E), p.word(0x1E60)),
                                     (5584, 6400) if t < 16 else (5984, 5984))
                    shift = 2*min(80, max(0, t-79))
                    trim = 0 if x == 6212 else min(6, 2*max(0, t-76))
                    self.assertEqual(p.word(P+5), x-shift-trim)
                    self.assertEqual(held - p.word(P+5), 2 if x == 6249 and 77 <= t <= 79 else 0)
                    if held != p.word(P+5):
                        self.assertIn(0x80E115, p.trace)
                        self.assertEqual(p.word(P+5), left+248)
                    if t >= 16:
                        gap = 13 if t == 16 else 14
                        self.assertEqual(p.word(P+8), p.word(D+8)-gap)
                        self.assertEqual(p.word(0x1E50), p.word(P+8)-96)
                    if t == 227:
                        self.assertEqual((p.word(P+5), p.word(P+8)), (6052 if x == 6212 else 6083, 207))

    def test_first_clipped_pixel_and_maximum_change(self):
        for x in (6232, 6233, 6237, 6238, 6262):
            p = prepare(self.image, x, 354, 0xFF, 0xFE)
            clip = []
            for t in range(82):
                _, before = next_pair(p)
                if before != p.word(P+5):
                    self.assertIn(0x80E115, p.trace)
                    clip.append((t, before-p.word(P+5)))
            self.assertEqual(clip, {
                6232: [], 6233: [(77, 1)], 6237: [(77, 2), (78, 2), (79, 1)],
                6238: [(77, 2), (78, 2), (79, 2)], 6262: [(77, 2), (78, 2), (79, 2)],
            }[x], x)
            self.assertEqual((p.byte(P+4), p.byte(P+7)), (0xFF, 0xFE))


if __name__ == "__main__":
    unittest.main()
