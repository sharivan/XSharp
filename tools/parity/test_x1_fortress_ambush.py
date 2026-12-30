"""Run X1 $66 through the stage-nine actor bridge with explicit external window signals."""

import os
import unittest
from copy import deepcopy

import annotated_routines as asm
from test_x1_bank83_riders import ACTOR as B, actor, motion, visit
from test_x1_capsule_release import _actors, admit


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class FortressAmbush(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.room = admit(cls.image, (), 0)

    def prepare(self, progress, parameter=6):
        p = deepcopy(self.room)
        p.put(0x1F7D, progress)
        actor(p, B, 0x66, 2432 * 256 + 125 if parameter == 6 else 0,
              1424 * 256 + 231 if parameter == 6 else 0)
        p.put(B + 11, parameter)
        return p

    def test_marker_trigger_and_the_two_clocks(self):
        for progress in (0, 1, 3):
            p = self.prepare(progress)
            p.put(0x1E4D, 2176, 2)
            p.put(0x0BAD, 2303, 2)
            _actors(p, 0)
            self.assertEqual((2, 6, 2176 * 256 + 125, 1280 * 256 + 231),
                             (p.byte(B + 1), p.byte(B + 2), *motion(p, B)[:2]))
            _actors(p, 1)
            self.assertEqual(0x88D379 in p.trace, progress == 0)
            self.assertEqual(asm.read(self.image, 0x88D375, 4), bytes.fromhex("A0 02 A9 F6"))
            if progress:
                self.assertEqual(4, p.byte(B + 1))
                _actors(p, 2)
                self.assertEqual(0, p.word(B))
                continue
            # $88:D371 writes 2688, then $84:91BE checks the right
            # edge against the wall using the mirrored +2 centre.
            self.assertEqual((2683 * 256 + 125, 1), (motion(p, B)[0], p.byte(B + 43)))
            for tick, x in enumerate((2303, 2302, 2303, 2304), 2):
                p.put(0x0BAD, x, 2)
                _actors(p, tick)
                self.assertEqual((4 if x == 2304 else 2, 180, 1),
                                 (p.byte(B + 3), p.byte(B + 54), p.byte(B + 52)))
            p.put(0x0BAD, 2303, 2)
            commands = []
            for age in range(1, 292):
                _actors(p, age + 5)
                self.assertEqual(age == 180, 0x88D3A3 in p.trace)
                self.assertEqual(max(0, 180 - age), p.byte(B + 54))
                self.assertEqual(2 if age < 290 else 4 if age == 290 else 0, p.byte(B + 1))
                if 0x88D3B9 in p.trace:
                    index = p.byte(B + 53) - 2
                    commands.append((age, asm.read(self.image, 0x86D7C7 + index, 1)[0]))
            self.assertEqual([(1, 3), (81, 2), (111, 19), (141, 59), (171, 60),
                              (179, 9), (209, 57), (229, 58), (249, 57), (289, 42)], commands)

    def test_equipment_changes_before_the_final_read(self):
        for first, last in ((0, 0), (2, 2), (0, 2), (2, 0)):
            p = self.prepare(2)
            p.put(0x1F99, first)
            p.put(0x0BAD, 2999, 2)
            p.put(0x1E56, 2871, 2)
            for tick in range(158):
                if tick == 3:
                    p.put(0x0BAD, 3000, 2)
                if tick == 5:
                    p.put(0x0BD3, 4)
                if tick == 7:
                    p.put(0x1E56, 2872, 2)
                if tick == 8:
                    p.put(0x1F3C, 1)
                if tick in (9, 12):
                    p.put(0x1F3D, int(tick == 9))
                if tick == 14:
                    p.put(0x1F3C, 2)
                if tick in (16, 96, 97):
                    p.put(0x1F2C, int(tick == 96))
                if tick == 156:
                    p.put(0x1F99, last)
                _actors(p, tick)
                self.assertEqual(2 if tick < 156 else 4 if tick == 156 else 0, p.byte(B + 1))
                self.assertEqual(tick == 3, 0x88D6B6 in p.trace)
                self.assertEqual(tick == 5, 0x88D70F in p.trace)
                self.assertEqual(tick == 7, 0x88D74A in p.trace)
                self.assertEqual(tick == 7 and first == 0, 0x88D746 in p.trace)
                self.assertEqual(tick == 156 and last == 0, 0x88D7E2 in p.trace)
                if tick == 0:
                    self.assertEqual(14, p.byte(B + 2))
                else:
                    self.assertEqual((3044 * 256 + 125, 1447 * 256 + 231), motion(p, B)[:2])
                if 96 <= tick <= 156:
                    self.assertEqual(156 - tick, p.byte(B + 52))
            self.assertEqual((3, 2, 2, 0 if last else 64),
                             (p.byte(0x1F7D), p.byte(0x1F81), p.byte(0x1F99), p.byte(0x0BAA)))

    def test_jump_ground_contact_wait_gate_and_both_fade_alignments(self):
        for parity in (0, 1):
            p = self.prepare(1, 8)
            p.put(0x1F40, 1)
            # Hold all 31 small slots. This observes effect requests without
            # admitting side effects outside the one selected actor.
            for slot in range(0x1928, 0x1D08, 32):
                p.put(slot, 1)
            fade = 31
            for tick in range(732 - parity):
                clock = (tick + parity) & 255
                if tick == 88:
                    p.put(0x1F3C, 1)
                    p.put(0x1F2C, 128)
                if tick in (89, 92):
                    p.put(0x1F3D, int(tick == 89))
                if tick == 94:
                    p.put(0x1F3C, 2)
                if tick == 96:
                    p.put(0x1F2C, 0)
                if tick in (666, 668):
                    p.put(0x40, 3 if tick == 666 else 0)
                if tick == 668 and parity:
                    for slot in range(B + 64, 0x1228, 64):
                        p.put(slot, 1)
                visit(p, clock)
                self.assertEqual(0x80FBC9, p.pc)
                self.assertEqual(tick == 84, 0x88D4B8 in p.trace)
                if tick in (36, 37, 62, 84):
                    expected = {
                        36: (745472, 362496, -128, 1652),
                        37: (745344, 360908, -128, 1588),
                        62: (742144, 342008, -128, -12),
                        84: (739328, 357952, -128, -1420),
                    }
                    self.assertEqual(expected[tick], motion(p, B))
                if tick < 217:
                    continue
                self.assertEqual(218 <= tick <= 472 and clock % 32 == 0, 0x84A333 in p.trace)
                self.assertEqual(218 <= tick <= 472, 0x84A4C6 in p.trace)
                self.assertEqual(tick == 490, 0x88D5E4 in p.trace)
                self.assertEqual(tick == 665, 0x88D613 in p.trace)
                self.assertEqual(tick == 668, 0x88D808 in p.trace)
                if tick <= 472:
                    self.assertEqual(472 - tick, p.byte(B + 52))
                if 473 <= tick <= 665:
                    self.assertEqual(665 - tick, p.byte(B + 52))
                if tick > 668 and clock % 2 == 0 and fade:
                    fade -= 1
                if tick >= 665:
                    self.assertEqual((fade, fade, fade), tuple(p.byte(a) for a in (0xCB, 0xCC, 0xCD)))
                    self.assertEqual(int(tick >= 668), p.byte(0x1F42))
                if tick == 668:
                    children = [s for s in range(B + 64, 0x1228, 64) if p.byte(s + 10) == 0x69]
                    self.assertEqual(1 - parity, len(children))
                    for child in children:
                        self.assertEqual((1, 2864, 1435), (p.word(child), p.word(child + 5), p.word(child + 8)))
                moves = min(175, max(0, tick - 489))
                x = min(739328 + moves * 512, 808704)
                y = 357952 - moves * 512 + 8 * moves * (moves + 1)
                self.assertEqual((x, y if moves < 76 else 366336 + (y & 255)), motion(p, B)[:2])
                self.assertEqual(0 if tick < 565 else 5 if 625 <= tick <= 664 else 4, p.byte(B + 43))
            self.assertEqual((14, 0), (p.byte(B + 2), p.byte(B + 3)))


if __name__ == "__main__":
    unittest.main()
