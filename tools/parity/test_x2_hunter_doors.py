"""The low-nibble room search and the door's sign test are separate."""

from itertools import product
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Select a local X2 USA image")
class X2HunterDoors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def door(self, stage, slots, event=0x11, ordinary=0):
        p = Probe(self.image, db=6, d=0x1518)
        p.put(0x1522, event)
        p.put(0x1FAD, stage)
        p.put(0x1FDD, ordinary)
        for i, value in enumerate(slots):
            p.put(0x1FD6 + i, value)
        p.run(0x01DF77, stop={0x01DFA0})
        return p

    def test_first_matching_low_nibble_controls_the_door(self):
        for stage, first, flags in product(range(1, 9), range(4), (0, 0x20, 0x40, 0x80, 0xE0)):
            with self.subTest(stage=stage, first=first, flags=flags):
                slots = [stage % 8 + 1 if i < first else stage for i in range(3)]
                if first != 3:
                    slots[first] |= flags
                p = self.door(stage, slots)
                self.assertIn(0x04BE69, p.trace)
                self.assertEqual(first != 3, 0x01DF89 in p.trace)
                active = first < 3 and flags < 128
                self.assertEqual(2 if active else 10, p.byte(0x1519))
                if active:
                    self.assertEqual((0x56, 0x4C), (p.x, p.y))
                self.assertEqual(slots, [p.byte(0x1FD6 + i) for i in range(3)])

    def test_ordinary_door_reads_a_different_byte(self):
        for value in (0, 0x7F, 0x80, 0xFF):
            p = self.door(4, [0x84, 4, 4], 7, value)
            self.assertNotIn(0x04BE69, p.trace)
            self.assertEqual(2 if value < 128 else 10, p.byte(0x1519))
            if value < 128:
                self.assertEqual((0x19, 0x1B), (p.x, p.y))


if __name__ == "__main__":
    unittest.main()
