"""Probe actual X1 OAM writes and the two Cx4 CPU input packers."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_sprite_assemblies as sprites
from native_sprite_assemblies import TABLES, asm, pointer, probe
from native_probe import Probe


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in TABLES),
                     "Requires the three original images")
class AssemblyCpu(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: asm.load_game(g) for g in TABLES}

    def test_exact_frame_mask_and_first_frame_of_adjacent_group(self):
        for g, spec in TABLES.items():
            image = self.images[g]
            start, next_table = (pointer(image, spec.root+i) for i in (0, 3))
            length = sprites.extent(start, next_table, 128)
            target = pointer(image, start)
            normal = probe(g, image, 0, 0, target)
            high = probe(g, image, 0, 0x80, target)
            self.assertEqual(normal.writes, high.writes)
            # Controlled out-of-list ID. The CPU performs no local bounds check.
            following = pointer(image, next_table)
            overflow = probe(g, image, 0, length, following)
            self.assertEqual(overflow.word(0x14), length)
            self.assertEqual(overflow.word(0x1C), start & 0xFFFF)

    def test_x1_each_clipping_boundary_and_tentative_writes(self):
        image = self.images["X1"]
        addr = pointer(image, pointer(image, TABLES["X1"].root)+3*56)
        (dx, dy, _, _, size), = sprites.parts("X1", image, addr)
        for mirror in (False, True):
            for px, py, accepted in [(-17, 10, 0), (-16, 10, 1), (254, 10, 1), (255, 10, 0),
                                     (10, -16, 0), (10, -15, 1), (10, 223, 1), (10, 224, 0)]:
                with self.subTest(mirror=mirror, px=px, py=py):
                    x = px+3-(-dx-size if mirror else dx)
                    cpu = probe("X1", image, 0, 56, addr, attr=64 if mirror else 0,
                                x=x, y=py+4-dy, dy=0)
                    self.assertEqual(cpu.byte(0xE4), accepted)
                    self.assertEqual(cpu.byte(0x700), px & 255)
                    self.assertEqual(cpu.x, 4*accepted)
                    self.assertEqual(0x80D745 in cpu.trace, bool(accepted))
                    self.assertEqual(0x80D7D9 in cpu.trace, -16 <= px < 255)

    def test_x1_full_group_exits_through_the_double_stack_discard(self):
        image = self.images["X1"]
        cpu = Probe(image, db=0x86, ix=16, x=sprites.ACTOR, s=0x1FB)
        cpu.put(sprites.ACTOR+0x05, 100, 2)
        cpu.put(sprites.ACTOR+0x08, 110, 2)
        cpu.put(sprites.ACTOR+0x17, 56)
        cpu.put(0xE4, 127)
        cpu.put(0xE5, 31)
        cpu.put(0x1FC, 0xAA55, 2)
        cpu.put(0x1FE, 0x1234, 2)
        cpu.run(0x80D6BD, stop=(0x80D5E2,))
        self.assertEqual(cpu.trace[-3:], [0x80D77B, 0x80D77C, 0x80D77D])
        self.assertEqual((cpu.s, cpu.x, cpu.byte(0xE4), cpu.byte(0xE5)), (0x1FF, 0x1234, 128, 32))
        self.assertEqual(cpu.byte(0x91F), cpu.byte(0xE6))
        self.assertEqual(cpu.byte(0x0C), 1)

    def test_bit_seven_of_actor_attributes_only_reaches_the_two_cx4_records(self):
        for g, spec in TABLES.items():
            image = self.images[g]
            target = pointer(image, pointer(image, spec.root))
            plain = probe(g, image, 0, 0, target, attr=0)
            flagged = probe(g, image, 0, 0, target, attr=128)
            if g == "X1":
                self.assertEqual(plain.writes, flagged.writes)
            else:
                changes = [(a, b) for a, b in zip(plain.writes, flagged.writes, strict=True) if a != b]
                self.assertEqual(changes, [((0x066226, 0), (0x066226, 128))])

    def test_cx4_last_record_uses_old_count_and_writes_the_middle_pointer_byte_twice(self):
        for g in ("X2", "X3"):
            image = self.images[g]
            target = pointer(image, pointer(image, TABLES[g].root))
            cpu = probe(g, image, 0, 0, target, count=63, attr=0xDA, x=-1, y=0x8001)
            requests = [(a & 0xFFFF, v) for a, v in cpu.writes if (a & 0xFFFF) >= 0x6000]
            self.assertEqual(requests[:4], [(0x6620, 64), (0x6616, 0xC0), (0x6614, 0x1A), (0x6615, 0xE5)])
            self.assertEqual([a for a, _ in requests[-4:]], [0x6617, 0x6618, 0x6618, 0x6619])


if __name__ == "__main__":
    unittest.main()
