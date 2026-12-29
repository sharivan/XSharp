"""Run the X1 original boss request and item controller on synthetic WRAM."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import M, X, Probe


BOSS = 0xE68
ITEM = 0x1628


def visit(cpu):
    cpu.d = ITEM
    cpu.p = M | X
    cpu.run(0x87EF92, stop=(0x8280B4, 0x828398),
            hooks={0x808A7B: lambda _: None, 0x8088CD: lambda _: None}, limit=50000)


def item_position(cpu):
    return tuple(cpu.word(ITEM + n + 1) * 256 + cpu.byte(ITEM + n) for n in (4, 7))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for the X1 USA cases")
class PenguinLever(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def start(self, occupied=0):
        cpu = Probe(self.rom, d=BOSS, db=0x86)
        cpu.put(BOSS + 0x27, 24)
        cpu.put(0x1E4D, 3811, 2)
        cpu.put(0x1E50, 391, 2)
        cpu.put(0xBAD, 3810, 2)
        cpu.put(0x7F8361, 0x29)
        for i in range(occupied):
            cpu.put(ITEM + i * 48, 1)
        cpu.put(ITEM + 4, 167)
        cpu.put(ITEM + 7, 23)
        cpu.put(ITEM + 11, 0x92)
        cpu.put(ITEM + 0x12, 4)
        cpu.run(0x81B5CC)
        return cpu

    def test_reservation_uses_the_item_bank_without_initializing_the_pose(self):
        for occupied in (0, 1, 15, 16):
            with self.subTest(occupied=occupied):
                cpu = self.start(occupied)
                slot = ITEM + 48 * occupied
                if occupied == 16:
                    self.assertEqual(cpu.word(BOSS + 12), 0)
                    self.assertEqual(cpu.word(slot), 0)
                    continue
                self.assertEqual(cpu.word(BOSS + 12), slot)
                self.assertEqual((cpu.word(slot), cpu.byte(slot + 10), cpu.word(slot + 12)), (1, 0x12, BOSS))
                self.assertEqual(cpu.byte(slot + 0x16), 0)
                self.assertEqual(item_position(cpu), (167, 23))
                self.assertEqual(cpu.byte(ITEM + 11), 0x92)

    def test_owner_health_is_read_after_the_item_countdown(self):
        for previous in (0, 1, 2, 119):
            with self.subTest(previous=previous):
                cpu = self.start()
                for _ in range(17):
                    visit(cpu)
                if previous:
                    cpu.put(ITEM + 1, 6)
                    cpu.put(0x1F3F, previous)
                cpu.put(BOSS + 0x27, 129)
                visit(cpu)
                self.assertEqual(cpu.byte(ITEM + 1), 6 if previous > 1 else 4)
                cpu.put(BOSS + 0x27, 128)
                self.assertNotEqual(cpu.byte(ITEM + 1), 8)
                visit(cpu)
                self.assertEqual((cpu.byte(ITEM + 1), cpu.byte(ITEM + 0x1A)), (8, 32))
                for _ in range(31):
                    visit(cpu)
                self.assertEqual((cpu.byte(ITEM + 0x1A), cpu.byte(0x1F3F)),
                                 (1, max(0, previous - 2)))
                visit(cpu)
                self.assertEqual((cpu.pc, cpu.byte(0x1F3F)), (0x828398, 0))

    def test_setup_pull_countdown_both_directions_and_withdrawal(self):
        for flag, sign in ((0, -1), (64, 1)):
            with self.subTest(flag=flag):
                cpu = self.start()
                x, y = (3811 + 128) * 256 + 167, (391 + 12) * 256 + 23
                for i in range(17):
                    visit(cpu)
                    self.assertEqual(item_position(cpu), (x, y + i * 256))
                    self.assertEqual(cpu.byte(ITEM + 0x1A), 16 - i)
                    self.assertEqual(cpu.byte(ITEM + 1), 2 if i < 16 else 4)
                    self.assertEqual((cpu.byte(ITEM + 0x11), cpu.byte(ITEM + 0x12)), (0x29, 4))
                    self.assertEqual((cpu.byte(ITEM + 0x13), cpu.word(ITEM + 0x14),
                                      cpu.byte(ITEM + 0x16), cpu.byte(ITEM + 0x17)), (4, 0xD0A1, 0x67, 0x97))
                cpu.put(ITEM + 0x1B, 1)
                cpu.put(BOSS + 0x11, flag)
                for i in range(121):
                    visit(cpu)
                    self.assertEqual(cpu.byte(ITEM + 0x1B), 0)
                    self.assertEqual(cpu.byte(ITEM + 1), 6 if i < 120 else 4)
                    self.assertEqual(cpu.byte(0x1F3F), 120 - i)
                    self.assertEqual(cpu.byte(0x1F40), flag)
                    self.assertEqual(cpu.byte(ITEM + 0x11), 0x29 | flag)
                    self.assertEqual(cpu.word(0xBAD), 3810 + sign * 2 * min(i, 119))
                    self.assertEqual(item_position(cpu), (x, y + 16 * 256))
                cpu.put(BOSS + 0x27, 128)
                for i in range(33):
                    visit(cpu)
                    self.assertEqual(cpu.byte(ITEM + 1), 8)
                    self.assertEqual(cpu.byte(ITEM + 0x1A), 32 - i)
                    self.assertEqual(item_position(cpu), (x, y + (16 - i) * 256))
                    self.assertEqual(cpu.pc, 0x8280B4 if i < 32 else 0x828398)


if __name__ == "__main__":
    unittest.main()
