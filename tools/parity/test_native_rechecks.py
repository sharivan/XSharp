"""Run the nine December handoff overlaps with isolated CPU state, without replay."""
import os
import unittest

import annotated_routines as asm
from native_probe import Probe, C, Z, N, V, M, X


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Local X1 USA v1.0 image required')
class X1Rechecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game('X1')

    def test_pause_fixed_request_cursor_is_published_last(self):
        for cursor in range(0, 32, 2):
            cpu = Probe(self.rom, db=0x86, a=0x3700, p=C | V, d=0x400)
            cpu.put(0xBA3, cursor)
            cpu.run(0x809EBA, stop=(0x809EBF,))  # LDY #$80, JSR
            next_cursor = (cursor + 2) & 0x1E
            self.assertIn(0x808867, cpu.trace)
            self.assertEqual(cpu.writes[-3:], [(0x860B72 + cursor, 255), (0x860B73 + cursor, 128),
                                               (0x860BA3, next_cursor)])
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.d), (0x3700 | next_cursor, cursor + 2, 0x80, 0x400))
            self.assertEqual(cpu.p, C | V | M | X | (Z if not next_cursor else 0))

    def test_ready_zero_and_suppression_both_install_the_same_callback(self):
        for suppress in (0, 1):
            cpu = Probe(self.rom, db=0x86, p=C | V, y=0xAB)
            cpu.put(0x1F7F, suppress)
            cpu.put(0x70, 0xF00D, 2)
            cpu.put(0xB4, 0x80)
            cpu.run(0x809A3E)
            self.assertEqual((cpu.byte(0x1CE8), cpu.byte(0x1CF2)), (1 - suppress, 10))
            self.assertIn(0x8089BD, cpu.trace)
            self.assertEqual((cpu.word(0x70), cpu.word(0x72), cpu.byte(0xB4)), (0x101, 0x89C9, 0x80))
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.pc), (0x101, 0x40, 0xAB, 0x808146))
            self.assertEqual(cpu.p, N | C | V | M | X)
        # D is inherited. The scheduler writes relative to D, even outside the ordinary caller.
        cpu = Probe(self.rom, db=0x86, d=0x400).run(0x8089BD)
        self.assertEqual((cpu.word(0x72), cpu.word(0x472)), (0, 0x89C9))

    def test_contact_pair_on_inclusive_edges_and_each_deep_axis(self):
        # Scanner and pellet use actual DB=$86 shape pointers. Exercise both
        # signs and include depth equal to the shot radius and one above it.
        def axis(center, delta):
            depth = 8 + 4 + 1 - abs(delta)
            if depth > 4:
                return center + delta
            inset = depth // 2
            return center + (8 - inset) * (1 if delta > 0 else -1)

        for dx in range(-12, 13):
            for dy in (-12, -10, -9, -8, 0, 8, 9, 10, 12):
                cpu = Probe(self.rom, db=0x86, d=0xE58, x=0x1228, ix=16, p=V | (C if dx > 0 else 0))
                prior = cpu.p
                for slot, ptr, x, y in [(cpu.d, 0xCAA6, 1472, 608), (cpu.x, 0xBE1D, 1472 + dx, 608 + dy)]:
                    cpu.put(slot + 0x20, ptr, 2)
                    cpu.put(slot + 5, x, 2)
                    cpu.put(slot + 8, y, 2)
                cpu.run(0x84A544)
                self.assertIn(0x849C0E, cpu.trace)
                self.assertEqual((cpu.word(0), cpu.word(2)), (axis(1472, dx), axis(608, dy)))
                self.assertEqual((cpu.p, cpu.a, cpu.x, cpu.d), (prior, axis(608, dy), 0xCAA6, 0xE58))
                self.assertEqual(cpu.y, 0xBE1D if abs(dy) >= 9 else 0x1228)
                self.assertEqual(cpu.word(0x10), 0x1228)
                self.assertEqual(cpu.pc, 0x84A64E)


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X2'), 'Local X2 USA image required')
class X2Rechecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game('X2')

    def test_weather_lists_reuse_one_pointer_per_run_and_toggle_only_on_return(self):
        for start in (0x07F933, 0x07FCCF):
            for phase in (0, 1):
                cpu = Probe(self.rom, db=6, d=0x1818, m=16, ix=16)
                cpu.put(0x1827, 0xBE10 | phase, 2)
                for dest in (0x966, 0x986):
                    for offset in range(24):
                        cpu.put(dest + offset, 0xFF)
                cpu.run(start)
                self.assertIn(0x07FDDC, cpu.trace)
                self.assertEqual((cpu.word(0x1827), cpu.word(0)), (0xBE11 - phase, phase * 0x44))
                self.assertEqual((cpu.m, cpu.ix, cpu.x, cpu.y), (8, 8, 0x29, 0x40))
                for dest, pointer in [(0x966, 0xD044), (0x986, 0xD0CC)]:
                    for row in range(7):
                        self.assertEqual(cpu.byte(dest + 3 * row), 0xA0)
                        self.assertEqual(cpu.word(dest + 3 * row + 1), pointer + phase * 0x44)
                    self.assertEqual((cpu.word(dest + 21), cpu.byte(dest + 23)), (0, 0xFF))
                cpu = Probe(self.rom, db=6, d=0x1818, m=16, ix=16, p=V | C)
                cpu.put(0x1827, phase)
                cpu.run(0x07FDDC)
                self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.p), (0xD0CC + phase * 0x44, 0x29, 0x40, 0))

    def test_weather_initialization_preserves_adjacent_request_and_gate(self):
        for site in (0x07FAB7, 0x07FC4D):
            cpu = Probe(self.rom, db=6, d=0x1818, a=0xABCD, x=22, y=31, p=C | V | N)
            for i in range(15):
                cpu.put(0x7FCDA2 + i, 0x5B)
            cpu.run(site, stop=(site + 3,))
            self.assertIn(0x07FF45, cpu.trace)
            self.assertEqual(cpu.writes[-12:], [(0x7FCDA4 + i, 0) for i in range(12)])
            self.assertEqual((cpu.word(0x7FCDA2), cpu.byte(0x7FCDB0)), (0x5B5B, 0x5B))
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.p), (0xAB00, 22, 31, M | X | V | C | Z))

    def test_giga_restore_then_clear_only_channel_headers_and_bit_four(self):
        # Nonsequential save offsets. $CD4B was populated outside the backup service.
        destinations = (0xC8, 0xC5, 0x1FA8, 0xC9, 0xCA, 0xCB, 0xCC, 0xCD, 0x1FAB, 0xC2, 0xC6, 0xC1)
        for active in (0, 0x10):
            cpu = Probe(self.rom, db=6, d=0x9D8, a=0xA512, x=6, y=7, p=C | V | N)
            for index in range(len(destinations)):
                cpu.put(0x7FCD40 + index, 0x80 + index)
            for i in range(15):
                cpu.put(0x8D1 + i, 0xFE)
            cpu.put(0xA5F, 0xA3 | active)
            cpu.run(0x08A164)
            self.assertIn(0x08A4D0, cpu.trace)
            self.assertEqual([cpu.byte(a) for a in destinations], list(range(0x80, 0x8C)))
            self.assertEqual([cpu.byte(0x8D1 + i) for i in range(15)],
                             [0 if i in (0, 7) else 0xFE for i in range(15)])
            self.assertEqual(cpu.writes[-6:], [(0x06212E, 0x82), (0x061FAB, 0x88), (0x06212B, 0x88),
                                               (0x0608D1, 0), (0x0608D8, 0), (0x0A5F, 0xA3)])
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.d, cpu.db), (0xA510, 6, 7, 0x9D8, 6))
            self.assertEqual(cpu.p, M | X | V | C | (0 if active else Z))
            # Same inputs, death action $0C conditionally enters the service.
            cpu.put(0xA5F, 0xA3 | active)
            cpu.run(0x08A63F, stop=(0x08A64C,))
            self.assertEqual(0x08A4D0 in cpu.trace, bool(active))
            self.assertEqual((cpu.byte(0x9DB), cpu.byte(0xA5F)), (2, 0xA3))

    def test_interrupt_enable_publishes_current_shadow_without_writing_it(self):
        for value in range(256):
            cpu = Probe(self.rom, db=6, d=0x100, a=0xBA44, x=71, y=25, p=C | V | Z)
            cpu.put(0xC3, value)
            cpu.run(0x08E47B)
            self.assertEqual(cpu.writes, [(0x064200, value | 0x80)])
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.byte(0xC3)), (0xBA80 | value, 71, 25, value))
            self.assertEqual(cpu.p, M | X | N | C | V)


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X3'), 'Local X3 USA image required')
class X3Rechecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game('X3')

    def test_brightness_carry_from_compare_and_exact_exit(self):
        for initial in range(256):
            cpu = Probe(self.rom, db=6, p=C if initial % 2 else 0)
            cpu.put(0xB4, initial)
            waits = []
            cpu.run(0x00861F, hooks={0x00816E: lambda p: waits.append((p.a & 255, p.byte(0xB4)))})
            # Resume with X/Y and the shadow intact. No display or elapsed-time model.
            levels = []
            if initial != 15:
                first = min(15, (initial + 1 + int(initial > 15)) & 0x7F)
                levels = list(range(first, 16))
            self.assertEqual(waits, [(2, value) for value in levels])
            self.assertEqual(cpu.writes, [(0xB4, value) for value in levels])
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.pc), (15, 2, 1, 0x8640))
            self.assertEqual(cpu.p & (C | Z | N), C | Z)

    def test_exit_highlight_publishes_label_then_both_icon_records(self):
        # Include a final offset wrap and a signed overflow in the last byte addition.
        for q in (0, 0x64, 0xE3, 0xE4):
            for site in (0xC7D3, 0xC873):
                cpu = Probe(self.rom, db=6, d=0x1ED8)
                cpu.put(0xA5, q)
                cpu.put(0x1EE2, 0x1E)
                cpu.run(site, stop=(site + 3,))
                self.assertIn(0xC987, cpu.trace)
                self.assertEqual([v for addr, v in cpu.writes if addr == 0x600A5], [q + 12, (q + 28) & 255])
                base = 0x600 + q
                self.assertEqual([cpu.byte(base + n) for n in (3, 15, 23)], [8, 4, 4])
                self.assertEqual([cpu.byte(base + i) for i in (5, 7, 9, 11)], [0x30] * 4)
                self.assertEqual(cpu.word(base + 1), cpu.word(0x069FEE))
                self.assertEqual(cpu.word(base + 13), cpu.word(0x069FD6))
                self.assertEqual(cpu.word(base + 21), cpu.word(base + 13) + 32)
                self.assertEqual([cpu.word(base + i) for i in (16, 18, 24, 26)],
                                 [(cpu.word(0x06A006) | 0x2800) + n for n in (0, 1, 16, 17)])
                self.assertEqual((cpu.a & 255, cpu.x, cpu.y, cpu.d, cpu.byte(0x1EE2)), (0x28, 0x16, q + 12, 0x1ED8, 0x1E))
                self.assertEqual(cpu.p, M | X | (C if q == 0xE4 else 0) | (V if q == 0x64 else 0))


if __name__ == '__main__':
    unittest.main()
