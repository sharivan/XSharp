"""X1 $68 and $6A. Run the original handlers on synthetic slots, never on a movie."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import M, X, Probe


SOURCE = 0xE68
CHILD = SOURCE + 64
PRESENT = 0x8280B4


def point(cpu, slot):
    return tuple(cpu.word(slot + n + 1) * 256 + cpu.byte(slot + n) for n in (4, 7))


def source_visit(cpu):
    cpu.d = SOURCE
    cpu.p = M | X
    cpu.run(0x88D8A2, stop=(PRESENT, 0x828387))


def patrol_visit(cpu, contact=0):
    cpu.d = CHILD
    cpu.p = M | X
    cpu.run(0x88D93B, stop=(0x88D940,), hooks={0x8491BE: lambda p: p.put(CHILD + 0x2B, contact)})


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for the X1 USA cases")
class FortressSource(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def source(self, parameter=0, attributes=0x28, fraction=23):
        cpu = Probe(self.rom, d=SOURCE, db=0x86)
        for offset, value in ((0, 1), (4, 233), (5, 112), (7, 28), (8, 104), (10, 0x68), (11, parameter)):
            cpu.put(SOURCE + offset, value)
        cpu.put(0x7F832A, attributes)
        cpu.put(CHILD + 4, 112)
        cpu.put(CHILD + 7, fraction)
        cpu.put(CHILD + 0x1F, 2)
        source_visit(cpu)
        return cpu

    def test_period_both_facings_and_unused_slot_bytes(self):
        for parameter, attributes in ((0, 0x28), (0x40, 0x28), (0, 0x68)):
            with self.subTest(parameter=parameter, attributes=attributes):
                cpu = self.source(parameter, attributes)
                self.assertEqual(cpu.word(SOURCE), 0x0201)
                self.assertEqual((cpu.byte(SOURCE + 0x11), cpu.byte(SOURCE + 0x16)),
                                 (parameter | attributes, 0x2C))
                self.assertEqual((cpu.byte(SOURCE + 0x27), cpu.byte(SOURCE + 0x30)), (1, 1))
                for left in range(100, 0, -1):
                    self.assertEqual(cpu.byte(SOURCE + 0x33), left)
                    self.assertEqual(cpu.word(CHILD), 0)
                    source_visit(cpu)
                    self.assertEqual((cpu.byte(SOURCE + 0x13), cpu.byte(SOURCE + 0x17) & 127), (16, 16))
                self.assertEqual(cpu.byte(SOURCE + 0x33), 100)
                self.assertEqual((cpu.word(CHILD), cpu.byte(CHILD + 10)), (1, 0x6A))
                self.assertEqual(point(cpu, CHILD), (112 * 256 + 112, 104 * 256 + 23))
                for offset in (0x11, 0x16, 0x18):
                    self.assertEqual(cpu.byte(CHILD + offset), cpu.byte(SOURCE + offset))
                self.assertEqual(cpu.byte(CHILD + 0x1F), 2)
                source_visit(cpu)
                self.assertEqual(cpu.byte(SOURCE + 0x33), 99)
                self.assertEqual(cpu.word(CHILD + 64), 0)

    def test_population_scans_last_and_pending_slots_and_reloads_after_failure(self):
        for count, full in ((2, False), (3, False), (0, True)):
            with self.subTest(count=count, full=full):
                cpu = self.source()
                for i in range(1, 15):
                    slot = SOURCE + 64 * i
                    cpu.put(slot, int(full or i >= 15 - count))
                    cpu.put(slot + 10, 0x2A if full else 0x6A)
                cpu.put(SOURCE + 0x33, 1)
                source_visit(cpu)
                self.assertEqual(cpu.byte(SOURCE + 0x33), 100)
                self.assertEqual(0x88D911 in cpu.trace, count < 3 and not full)
                self.assertEqual(cpu.byte(CHILD + 10), 0x2A if full else 0x6A)
                self.assertEqual(cpu.word(CHILD), int(count < 3))
                cpu.put(CHILD, 0, 2)
                cpu.put(SOURCE + 14 * 64, 0, 2)
                source_visit(cpu)
                self.assertEqual(cpu.word(CHILD), 0)
                self.assertEqual(cpu.byte(SOURCE + 0x33), 99)

    def test_retirement_occurs_after_a_due_spawn(self):
        for x, y, retained in ((319, 0, True), (320, 0, False), (0, 287, True), (0, 288, False),
                               (-64, -64, True), (-65, 0, False), (0, -65, False)):
            with self.subTest(x=x, y=y):
                cpu = self.source()
                cpu.put(SOURCE + 5, x & 65535, 2)
                cpu.put(SOURCE + 8, y & 65535, 2)
                cpu.put(SOURCE + 0x33, 1)
                source_visit(cpu)
                self.assertEqual(cpu.word(CHILD), 1)
                self.assertEqual(cpu.pc, PRESENT if retained else 0x828387)

    def child(self, parameter=0, fraction=23):
        cpu = self.source(parameter, fraction=fraction)
        cpu.put(SOURCE + 0x33, 1)
        source_visit(cpu)
        patrol_visit(cpu)
        self.assertEqual([cpu.byte(CHILD + n) for n in (1, 0x26, 0x27, 0x28, 0x30)], [2, 2, 2, 3, 0])
        return cpu

    def test_marker_retained_fraction_descent_floor_and_wall_priority(self):
        for parameter in (0, 0x40):
            for fraction in (0, 127, 128, 255):
                with self.subTest(parameter=parameter, fraction=fraction):
                    cpu = self.child(parameter, fraction)
                    start = point(cpu, CHILD)
                    sign = 1 if parameter else -1
                    for i in range(32):
                        self.assertEqual(cpu.byte(CHILD + 1), 2)
                        self.assertEqual(point(cpu, CHILD), start)
                        self.assertEqual(cpu.byte(CHILD + 0x17) & 127, 9 if i < 16 else 17)
                        patrol_visit(cpu, 4)
                    x = start[0] + sign * 4 * 256
                    self.assertEqual(point(cpu, CHILD), (x, start[1]))
                    self.assertEqual(cpu.byte(CHILD + 0x17) & 127, 13)
                    for i in range(170 if fraction >= 128 else 171):
                        self.assertEqual(cpu.byte(CHILD + 1), 4)
                        self.assertEqual(point(cpu, CHILD), (x, start[1] + i * 192))
                        patrol_visit(cpu, 4)
                        self.assertNotIn(0x88DA5E, cpu.trace)
                    self.assertEqual(cpu.byte(CHILD + 1), 6)
                    self.assertEqual(cpu.byte(CHILD + 0x17) & 127, 8)
                    y = point(cpu, CHILD)[1]
                    for i in range(1, 21):
                        self.assertEqual(cpu.byte(CHILD + 1), 6)
                        patrol_visit(cpu, 4 if i < 20 else 0)
                        x += sign * 256 - 2 * i
                        y += 192 + 64 * i
                        self.assertEqual(point(cpu, CHILD), (x, y))
                    self.assertEqual(cpu.byte(CHILD + 1), 6)
                    patrol_visit(cpu, 4)
                    self.assertEqual(cpu.byte(CHILD + 1), 8)
                    self.assertEqual(cpu.byte(CHILD + 0x17) & 127, 11)
                    x, y = point(cpu, CHILD)
                    for wall, next_sign in ((3, 1), (1, -1), (0, -1), (2, 1)):
                        patrol_visit(cpu, wall)
                        x += sign * 192
                        self.assertEqual(point(cpu, CHILD), (x, y))
                        self.assertEqual(cpu.word(CHILD + 0x1A), next_sign * 192 & 65535)
                        self.assertEqual(bool(cpu.byte(CHILD + 0x11) & 64), next_sign > 0)
                        sign = next_sign

    def test_destruction_uses_center_then_offsets_the_drop_without_an_owner(self):
        for parameter in (0, 0x40):
            for secondary in (0, 1, 2):
                with self.subTest(parameter=parameter, secondary=secondary):
                    cpu = self.child(parameter)
                    cpu.put(CHILD + 2, secondary)
                    start = point(cpu, CHILD)
                    calls = []
                    cpu.run(0x88D94C, stop=(0x828398,), hooks={
                        0x84A4AB: lambda p: calls.append(("burst", point(p, CHILD))),
                        0x84A37F: lambda p: calls.append((p.a & 255, point(p, CHILD)))})
                    dx = (10 if secondary < 2 else 6) * (1 if parameter else -1)
                    self.assertEqual(calls, [("burst", start), (5, (start[0] + dx * 256, start[1]))])


if __name__ == "__main__":
    unittest.main()
