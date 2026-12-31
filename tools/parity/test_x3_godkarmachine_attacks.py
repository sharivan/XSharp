"""X3 USA Godkarmachine entrance, hand recovery and wall-split slot order.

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

    def test_entry_waits_for_the_object_program_then_dispatches_each_survivor_before_dialogue(self):
        # Stop before the player request, loader, draw and message itself.
        # Keep both parent and later officer slots on the original dispatcher.
        body = 0x0D18
        for flags, roles, message in ((0, (2, 4), 0x4C), (2, (4,), 0x4B), (12, (2,), 0x4A)):
            with self.subTest(flags=flags):
                p = Probe(self.image, db=7, d=body)
                p.put(body, 1)
                p.put(body + 10, 0x45)
                p.put(0x1FD8, flags)
                p.put(0x1E5D, 5632, 2)
                p.put(0x1E60, 1792, 2)
                cues = []
                p.run(0x078AA3, stop=(0x04D1CA,), hooks={0x00856D: lambda q: cues.append((q.a & 255, q.y))})
                self.assertEqual([(0xF6, 1)], cues)
                self.assertEqual((0x04D1CA, 1), (p.pc, p.byte(body + 2)))
                p.run(0x078AA3, stop=(0x00B1DC,))
                self.assertEqual((0x00B1DC, 2, 13), (p.pc, p.byte(body + 2), p.byte(0x1F18)))
                for busy in (2, 2, 1):
                    p.put(0x40, busy)
                    p.run(0x078AA3)
                    self.assertEqual((0, 0), (p.byte(body + 1), p.byte(body + 64)))
                    self.assertNotIn(0x078AF1, p.trace)
                p.put(0x40, 0)
                p.run(0x078AA3, limit=3000)
                slots = [body + (i + 1) * 64 for i in range(len(roles))]
                self.assertEqual(roles, tuple(p.byte(s + 11) for s in slots))
                self.assertEqual(0, p.byte(slots[-1] + 64))
                for t in range(33):
                    if t:
                        p.d = body
                        p.run(0x078AA3, stop=(0x02FCB1,))
                        self.assertNotEqual(0x02FCB1, p.pc)
                    for s, role in zip(slots, roles):
                        p.d = s
                        p.run(0x078AA3, stop=(0x02D636,))
                        self.assertEqual(5792 if role == 2 else 5840, p.word(s + 5))
                        self.assertEqual(5 if role == 2 else 7, p.byte(s + 23) & 127)
                        if t in (0, 1, 2, 31, 32):
                            self.assertEqual({0: 0, 1: 2160, 2: 1744}.get(t, 1952), p.word(s + 8))
                        self.assertEqual(2 if t >= 32 else 0, p.byte(s + 2))
                    self.assertEqual(int(t >= 32), p.byte(0x7FCD90))
                p.d = body
                p.run(0x078AA3, stop=(0x02FCB1,))
                self.assertEqual((0x02FCB1, message), (p.pc, p.byte(8)))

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
