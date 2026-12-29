"""Anglerge's terminal three item requests on the original X1 cartridge."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import Probe
from test_x1_anglerge import ACTOR, MARKERS, asm

LANE = range(0x1628, 0x1928, 48)


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Requires X1 USA')
class AnglergeDrops(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game('X1')

    def setup_lane(self, x, free):
        p = Probe(self.rom, db=0x86, d=ACTOR)
        p.put(ACTOR, 1)
        p.put(ACTOR + 5, x, 2)
        p.put(ACTOR + 8, 633, 2)
        p.put(ACTOR + 4, 77)
        p.put(ACTOR + 7, 33)
        for index, slot in enumerate(LANE):
            p.put(slot + 4, 11 + index)
            p.put(slot + 7, 21 + index)
            if index < len(LANE) - free:
                p.put(slot, 0x100, 2)
        return p

    def test_overlapping_coordinate_words_mutate_the_body_before_every_draw(self):
        for x, _ in MARKERS.values():
            for free in (16, 2, 1, 0):
                with self.subTest(x=x, free=free):
                    p = self.setup_lane(x, free)
                    p.put(0xBA6, 0x34B0, 2)
                    p.run(0x82B800, limit=6000)
                    self.assertEqual(p.pc, 0x82B82E)
                    self.assertEqual(p.trace.count(0x849086), 3)
                    self.assertEqual(p.trace.count(0x8282B9), 2)
                    self.assertEqual(p.word(0xBA6), 0x8EB6)
                    self.assertEqual((p.word(ACTOR+5), p.byte(ACTOR+4), p.word(ACTOR+8), p.byte(ACTOR+7)),
                                     (x+66, 77, 575, 33))
                    for i, s in enumerate(LANE):
                        j = i - (len(LANE) - free)
                        self.assertEqual(p.word(s), 0x100 if j < 0 else int(j < 2))
                        if 0 <= j < 2:
                            self.assertEqual((p.byte(s+10), p.byte(s+11), p.word(s+5), p.word(s+8)),
                                             (2, 2, x+46+20*j, 575))
                            self.assertEqual((p.byte(s+4), p.byte(s+7)), (11+i, 21+i))

    def test_patrol_row_and_its_life_threshold_use_the_same_lane(self):
        for roll, item, subtype in ((0, 2, 2), (59, 2, 2), (60, 2, 0), (119, 2, 0),
                                    (120, 1, 1), (179, 1, 1), (180, 1, 0), (239, 1, 0),
                                    (240, 4, 0), (255, 4, 0)):
            for free in (0, 1):
                with self.subTest(roll=roll, free=free):
                    p = self.setup_lane(140, free)
                    p.a = 5
                    # The selector consumes the low result byte, so use
                    # the subtract loop independently of the RNG transition.
                    p.run(0x84A37F, stop=(0x84A384,))
                    self.assertEqual(p.x, 39)
                    p.a = roll
                    p.run(0x84A388, stop=(0x84A411,), limit=1000)
                    self.assertEqual(p.trace.count(0x8282B9), 1)
                    slot = LANE[-1]
                    self.assertEqual(p.word(slot), 1 if free else 0x100)
                    if free:
                        self.assertEqual((p.byte(slot+10), p.byte(slot+11)), (item, subtype))
                        self.assertEqual((p.word(slot+5), p.word(slot+8)), (140, 633))


if __name__ == '__main__':
    unittest.main()
