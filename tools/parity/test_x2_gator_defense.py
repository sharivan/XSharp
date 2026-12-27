"""Bounded X2 USA Wheel Gator decisions and mouth collisions, without sound."""

import hashlib
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x2_bank01_buster import SHOT, buster, visit
from test_x2_gator_wave import BODY


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class GatorDefense(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_forced_guard_uses_the_reaction_byte_and_can_still_be_rejected(self):
        for count, motion, last, expected, draws in (
                (0, 0, 0, 10, 1), (1, 8, 0, 10, 1), (1, 0, 0, 14, 0), (1, 0, 14, 10, 1)):
            with self.subTest(count=count, motion=motion, last=last):
                p = Probe(self.image, db=6, d=BODY)
                p.put(BODY + 0x27, 32)
                p.put(BODY + 0x3E, last)
                p.put(0x09D6, 4, 2)
                p.put(0x0A0D, count)
                p.put(0x0A07, motion)
                p.run(0x03B88A)
                self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 0x3E)), (expected, expected))
                self.assertEqual(p.trace.count(0x08CB42), draws)

    def mouth(self, column, *, hp=32, second=None, side=-1):
        # The weapon dispatcher initializes a real pellet. Change only its
        # column and placement to isolate the two receiver calls. Neither
        # the inventory nor a path into this configuration is implied.
        p = buster(self.image, 0)
        visit(p)
        p.d = BODY
        p.put(0x7F8362, 0x29)
        for off, value in ((0, 1), (1, 2), (2, 14), (3, 4), (10, 0x3C), (14, 1),
                           (0x11, 0x29), (0x16, 0x61), (0x26, 3), (0x27, hp), (0x34, 60), (0x36, 8)):
            p.put(BODY + off, value)
        p.put(BODY + 5, 128, 2)
        p.put(BODY + 8, 124, 2)
        p.put(BODY + 0x20, 0xD390, 2)
        p.put(0x09DD, 128 + side * 96, 2)
        p.put(0x09E0, 20, 2)
        p.put(0x09FF, 16)
        p.put(SHOT + 5, 128 + side * 38, 2)
        p.put(SHOT + 8, 124, 2)
        p.put(SHOT + 10, column)
        if second is not None:
            for i in range(64):
                p.put(SHOT + 64 + i, p.byte(SHOT + i))
            p.put(SHOT + 64 + 10, second)
        return p

    @staticmethod
    def body_step(p):
        # Stop on entry to presentation. Discard that call's return
        # address before starting a new independent actor dispatch.
        stack = p.s
        p.run(0x03B7DD, stop={0x00D859}, limit=6000, hooks={0x00851E: lambda _: None})
        p.s = stack

    def intercept(self, column, **kwargs):
        p = self.mouth(column, **kwargs)
        self.body_step(p)
        self.assertEqual(p.trace.count(0x08D79A), 2)
        self.assertEqual(p.byte(0x1F56), column)
        return p

    def test_guard_rows_until_return_to_decision(self):
        for column, first, flash, turns, expected in (
                (None, 1, 0, 150, "672b599c7fa06a53c406c16556592f584dbe2fd54bcddb0ed3008e0d3f471826"),
                (2, 0, 0, 169, "e72e3b7bd7b7226da61d06836d862c3ae113cbe1cff55a9b29f934231224b551"),
                (0, 1, 0, 417, "62e669b9e3767d6f1af4172ba03c60142d1ee3156276c49223616334466059f4"),
                (None, 251, 59, 150, "7d7eb430f8843b1681f57deb475d96d3dbb9f0efaaa39dbb7d01e6b98c8e9233")):
            with self.subTest(column=column, first=first, flash=flash):
                p = self.mouth(column or 0)
                p.put(BODY + 3, 0)
                p.put(BODY + 0x34, 0)
                p.put(BODY + 0x35, flash)
                p.put(BODY + 0x3E, 14)
                rows = bytearray()
                for t in range(turns):
                    self.assertEqual(p.byte(BODY + 2), 14, t)
                    p.put(0x09CC, (first + t) & 255)
                    p.put(SHOT, int(column is not None and t == 54))
                    self.body_step(p)
                    rows.append((p.byte(BODY + 0x11) >> 1) & 7)
                self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 0x36)), (0, 8))
                self.assertEqual(hashlib.sha256(rows).hexdigest(), expected)

    def test_mouth_writes_the_weapon_routine_before_the_second_scan(self):
        for side in (-1, 1):
            for column, hp, routine in ((0, 32, 8), (4, 24, 8), (7, 32, 4), (29, 31, 8)):
                with self.subTest(side=side, column=column):
                    p = self.intercept(column, side=side)
                    self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 3)), (14, 6))
                    self.assertEqual((p.byte(BODY + 0x27), p.byte(BODY + 0x35)), (hp, 0))
                    self.assertEqual((p.byte(SHOT + 1), p.byte(SHOT + 0x30)), (routine, 1))

    def test_chain_interrupts_guard_and_restores_the_room_line(self):
        for hp, hit_at, expected in ((32, 0, [5, 0, 0, 4, 4, 0]), (5, 2, [4, 5, 4])):
            with self.subTest(hp=hp):
                p = self.mouth(12, hp=hp)
                p.put(BODY + 3, 0)
                p.put(SHOT + 5, 124, 2)
                for t, row in enumerate(expected):
                    p.put(0x09CC, 1 + t)
                    p.put(SHOT, int(t == hit_at))
                    self.body_step(p)
                    self.assertEqual((p.byte(BODY + 0x11) >> 1) & 7, row, t)
                self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 0x36)), (2 if hp > 5 else 4, 8))

    def test_second_slot_chain_can_interrupt_the_swallow(self):
        for column, hp in ((0, 27), (4, 19), (7, 27), (29, 26)):
            with self.subTest(column=column):
                p = self.intercept(column, second=12)
                self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 3)), (2, 0))
                self.assertEqual((p.byte(BODY + 0x27) & 127, p.byte(BODY + 0x35)), (hp, 59))
                self.assertEqual((p.byte(0x1F2F), p.byte(SHOT + 65)), (12, 8))

    def test_giga_crush_column_skips_the_inhibit_increment(self):
        p = self.intercept(15, second=12)
        self.assertEqual((p.byte(0x1F2F), p.byte(SHOT + 1), p.byte(SHOT + 0x30)), (15, 4, 0))
        self.assertEqual((p.byte(BODY + 0x27), p.byte(SHOT + 65)), (32, 2))

    def test_forced_exhaustion_on_the_first_pass_does_not_signal_defeat_here(self):
        for column, hp in ((4, 8), (29, 1)):
            p = self.intercept(column, hp=hp, second=12)
            self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 2), p.byte(BODY + 3)), (2, 14, 6))
            self.assertEqual((p.byte(BODY + 0x27), p.byte(SHOT + 1), p.byte(SHOT + 65)), (0, 6, 2))
            self.assertNotIn(0x03B83E, p.trace)


if __name__ == "__main__":
    unittest.main()
