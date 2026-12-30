"""X3 USA Godkarmachine hand recovery and wall-split slot order.

Run the actor instructions with explicit owner positions and free slots.
This exercises the actual velocity integrators without a renderer or mixer.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class GodkarmachineAttacks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_both_returns_integrate_x_then_correct_only_low_y(self):
        body, hand = 0x0D18, 0x0D58
        for entry in (0x32F591, 0x32F63A):
            for distance in (7, 8, 104):
                for dy in (-54, -4, -3, 3, 4, 37):
                    with self.subTest(pc=hex(entry), gap=distance, height=dy):
                        p = Probe(self.image, db=6, d=hand)
                        p.put(0x7FCD90, 3)
                        p.put(body + 5, 5632 + 156, 2)
                        p.put(body + 8, 1792 + 138, 2)
                        p.put(hand + 1, 2)
                        p.put(hand + 4, 0x48)
                        p.put(hand + 5, 5632 + 154 - distance, 2)
                        p.put(hand + 7, 0x90)
                        p.put(hand + 8, 1792 + 138 + dy, 2)
                        p.put(hand + 0x1A, 0x0200, 2)
                        p.put(hand + 0x3E, body, 2)
                        p.run(entry)
                        self.assertIn(0x02D7F3, p.trace)
                        self.assertIn(0x08B170, p.trace)
                        self.assertEqual((p.byte(hand + 4), p.word(hand + 5)), (0x48, 5788 - distance))
                        self.assertEqual((p.byte(hand + 7), p.word(hand + 8)),
                                         (0x90, 1930 + dy + (dy <= -4) - (dy >= 4)))
                        self.assertEqual((p.word(hand + 0x1A), p.word(hand + 0x1C)), (512, 0))
                        self.assertEqual((p.byte(hand + 1), p.byte(0x7FCD90)),
                                         (4, 0x83) if distance < 8 else (2, 3))

    def test_wall_split_preserves_the_first_child_if_only_one_slot_is_free(self):
        parent = 0x1318
        for free in (0, 1, 2):
            p = Probe(self.image, db=6, d=parent)
            for i in range(8 - free):
                p.put(parent + i * 64, 1)
            p.put(parent + 1, 2)
            p.put(parent + 5, 5664, 2)
            p.put(parent + 8, 1930, 2)
            p.put(parent + 0x1A, 0xFC00, 2)
            p.run(0x089B46)
            self.assertEqual(p.byte(parent + 1), 2)
            p.put(parent + 0x0F, 0x80)
            p.run(0x089B46, stop=(0x089B74,))
            self.assertEqual(p.trace.count(0x02D8DE), 2)
            self.assertEqual(p.byte(parent + 1), 4)
            for i in range(free):
                child = 0x1518 - (free - i) * 64
                self.assertEqual([p.byte(child + j) for j in (0, 1, 3, 10, 17)],
                                 [1, 2, 4, 0x1D, (0x80, 0)[i]])
                self.assertEqual([p.word(child + j) for j in (5, 8, 26, 28, 62)],
                                 [5664, 1930, 0, (0xFC00, 0x0400)[i], parent])

    def test_split_terrain_and_damage_use_different_widths(self):
        # $04:C14C and $04:C1B6 use the second record, after the first five bytes.
        record = self.image[0x36E27:0x36E31]
        self.assertEqual(record, bytes((0, 0, 18, 8, 0, 0, 0, 16, 8, 0)))


if __name__ == "__main__":
    unittest.main()
