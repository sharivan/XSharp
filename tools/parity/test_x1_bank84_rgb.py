"""X1 palette editor, row submission and CPU-side PPU requests.

Enter the RGB mode directly with DBR $86. No caller or retail input sequence
is assumed. The pulse fixture sets a ready bit and releases the queue at a
poll. A separate test runs the real $80:8332 queue consumer.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe


D = 0x1E08
RGB = 0x84898A


def descriptors(p):
    return [(p.byte(i), p.word(i+1), p.word(i+3), p.word(i+5), p.byte(i+7))
            for i in range(0x500, 0x500 + p.byte(0xA3), 8)]


def ports(p, register):
    return [value for address, value in p.writes if address & 0xFFFF == register]


class Pulsed(Probe):
    """Model external events only at the three waiting PCs."""

    def __init__(self, image, inputs):
        super().__init__(image, db=0x86, d=0x1248, m=16, ix=16, p=0x41)
        self.pending = iter(inputs)
        self.frames = []
        self.polls = []
        self.put(0x2137, 0)
        self.put(0x213D, 92)

    def byte(self, addr):
        if addr & 0xFFFF == 0x0B9D and self.trace and self.trace[-1] in (0x8489D5, 0x8489FA, 0x848A21):
            self.polls.append(self.trace[-1])
            if len(self.polls) % 2:
                return 0
            self.frames.append(descriptors(self))
            self.put(0xA3, 0)
            if self.trace[-1] == 0x8489FA:
                high, low, edge = next(self.pending)
                self.put(0xAD, high)
                self.put(0xB1, low)
                self.put(0xB2, edge)
            return 1
        return super().byte(addr)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set X1 USA v1.0")
class RGBMode(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def probe(self):
        return Probe(self.image, db=0x86, d=D)

    def test_both_row_bodies_append_the_pair_and_leave_two_precise_dma_requests(self):
        for site in (0x8485AC, 0x848645):
            for row in range(12):
                with self.subTest(site=site, row=row):
                    p = self.probe()
                    p.put(D+0x29, row)
                    p.put(D+0x2A, 0x71)
                    p.put(D+0x2B, 0x24)
                    p.run(site)
                    base = 0x842 + 64*row
                    self.assertEqual(descriptors(p), [(128, base, 56, 0xF000, 126),
                                                      (128, base+32, 56, 0xF100, 126)])
                    self.assertEqual(p.byte(D+0x29), row+1)
                    self.assertEqual(p.byte(D+0x2B), 0x28)
                    self.assertEqual(p.byte(D+1), 2 if row == 11 else 0)
                    p.db, p.d = 0x80, 0
                    p.run(0x808332, stop=(0x808378,))
                    self.assertEqual(ports(p, 0x2116), [base & 255, (base+32) & 255])
                    self.assertEqual(ports(p, 0x2117), [base >> 8, (base+32) >> 8])
                    self.assertEqual(ports(p, 0x4305), [0x38]*2)
                    self.assertEqual(ports(p, 0x4302), [0]*2)
                    self.assertEqual(ports(p, 0x4303), [0xF0, 0xF1])
                    self.assertEqual(ports(p, 0x4304), [0x7E]*2)
                    self.assertEqual(ports(p, 0x420B), [1]*2)
                    self.assertEqual(p.byte(0xA3), 0)

    def test_two_new_records_can_hide_the_whole_queue_at_byte_wrap(self):
        p = self.probe()
        p.put(0xA3, 0xF0)
        p.put(0xA4, 8)
        p.run(0x84893D)
        self.assertEqual((p.byte(0xA3), p.byte(0xA4), p.x), (0, 8, 0xF0))
        self.assertEqual((p.word(0x5F5), p.word(0x5FD)), (0xF000, 0xF100))
        p.db, p.d = 0x80, 0
        p.run(0x808332, stop=(0x808378,))
        self.assertEqual(ports(p, 0x420B), [])

    def test_direct_mode_entry_waits_each_cycle_restores_stack_and_saves_only_enabled_bits(self):
        p = Pulsed(self.image, [(0, 0, 0x11), (0x10, 0, 0x12),
                                (0x90, 0x40, 0xC5), (0x80, 0, 0x10)])
        enabled = [1, 0, 1, 0, 0, 1, 0, 1]
        for i, bit in enumerate(enabled):
            p.put(0xAA1+7*i, bit | 0xA0)
        p.put(0x300, 0x19A9, 2)
        p.put(0xC0, 0x8421, 2)
        p.put(D+4, 0xFFFF, 2)
        p.run(RGB, limit=30000)
        self.assertEqual((p.d, p.db, p.s, p.p), (0x1248, 0x86, 0x1FF, 0x41))
        self.assertEqual(p.polls, [0x8489D5]*2 + [0x8489FA]*8 + [0x848A21]*2)
        self.assertEqual([len(f) for f in p.frames], [4, 16, 20, 20, 20, 20])
        self.assertEqual(p.frames[0], [(128, 0x922, 14, 0xF000, 126), (128, 0x8E1, 16, 0xF00E, 126),
                                       (128, 0x8A1, 14, 0xF01E, 126), (128, 0x840, 16, 0xF02C, 126)])
        self.assertEqual([p.byte(0xAA1+7*i) for i in range(8)], enabled)
        self.assertEqual((p.word(0x300), p.word(0xC0)), (0x19A9, 0x8421))
        self.assertEqual((p.byte(D+1), p.byte(D+0x11), p.byte(D+0x10)), (0, 1, 7))
        self.assertEqual((p.byte(D+7), p.byte(D+8), p.word(0x4E2)), (1, 1, 32))
        self.assertEqual((p.word(0xBC), p.word(0xBE)), (0xFFF7, 0))
        self.assertEqual(ports(p, 0x2126), [0, 0, 5, 9])
        self.assertEqual(ports(p, 0x2127), [0, 0, 77, 81])
        self.assertEqual(ports(p, 0x2123), [0x22, 0])
        self.assertEqual(ports(p, 0x2124), [0, 0])
        self.assertEqual(ports(p, 0x2125), [2, 0])
        self.assertEqual(ports(p, 0x212E), [0x17])
        self.assertEqual((p.byte(0x8FD), p.byte(0x8FE), p.byte(0x8FF)), (92, 1, 32))

    def test_field_edit_wraps_each_five_bit_channel_and_only_blue_clears_bit_fifteen(self):
        p = self.probe()
        for half in (0, 1):
            for line in (0, 7):
                for slot in (0, 15):
                    for channel in range(3):
                        for edge, delta in ((0x40, 1), (0x80, -1), (0xC0, 1)):
                            index = 32*(half*8 + line) + 2*slot
                            shift = 5*channel
                            p.put(D+0x11, half)
                            p.put(D+0x10, line)
                            p.put(D+8, slot)
                            p.put(D+7, channel)
                            p.put(0, edge)
                            for value in (0, 1, 15, 30, 31):
                                old = (0xD6B5 & ~(31 << shift)) | (value << shift)
                                new = (old & ~(31 << shift)) | (((value+delta) & 31) << shift)
                                if channel == 2:
                                    new &= 0x7FFF
                                p.put(0x300+index, old, 2)
                                p.put(0xA1, 0)
                                p.run(0x848D57)
                                self.assertEqual((p.word(2), p.word(4)), (index, (value+delta) & 31))
                                self.assertEqual(p.word(0x300+index), new)
                                self.assertEqual((p.byte(0xA1), p.m, p.ix), (1, 8, 8))

    def test_scroll_clamps_the_window_and_the_toggle_writes_only_on_input(self):
        for flag, initial, expected in ((0, -16, -16), (0x10, -176, -176), (0x20, -4, 0),
                                        (0x30, -64, -60), (0x10, 0, -4), (0x20, 0, 0)):
            p = self.probe()
            p.put(0xAD, flag)
            p.put(D+4, initial, 2)
            p.put(D+0x18, 0xC581, 2)
            p.put(0xBE, 16, 2)
            p.run(0x848E77)
            self.assertEqual((p.word(0xBC), p.word(0xBE)), (expected & 65535, 0))
            expected_bounds = (-expected, -expected+72) if flag else (0x81, 0xC5)
            self.assertEqual((p.byte(D+0x18), p.byte(D+0x19)), expected_bounds)
        p = self.probe()
        for inputs, latch, writes in ((0, 0, []), (64, 1, [23]), (0, 1, []), (64, 0, [0])):
            p.put(0xB1, inputs)
            p.run(0x848D28)
            self.assertEqual((p.byte(D+0x17), ports(p, 0x212E)), (latch, writes))

    def test_both_button_priorities_and_three_distinct_selection_scales(self):
        p = self.probe()
        for entry, field, initial, edge, result, next_mode in (
            (0x848A51, 0x11, 0, 0, 0, 0), (0x848A51, 0x11, 0, 3, 1, 0),
            (0x848A51, 0x11, 1, 0x12, 0, 2), (0x848A6D, 0x10, 0, 2, 7, 2),
            (0x848A6D, 0x10, 7, 1, 0, 2), (0x848A6D, 0x10, 4, 3, 4, 2),
            (0x848A6D, 0x10, 3, 0x10, 3, 4), (0x848A93, 7, 0, 2, 2, 4),
            (0x848A93, 7, 2, 1, 0, 4), (0x848A93, 7, 0, 3, 1, 4),
            (0x848A93, 8, 0, 8, 15, 4), (0x848A93, 8, 15, 4, 0, 4),
            (0x848A93, 8, 5, 12, 4, 4), (0x848A93, 8, 3, 16, 3, 0)
        ):
            p.put(D+1, (0x848A51, 0x848A6D, 0x848A93).index(entry)*2)
            p.put(D+field, initial)
            p.put(0xB2, edge)
            p.put(0xA3, 0)
            p.put(D+0x14, 0, 2)
            p.run(entry, limit=5000)
            self.assertEqual((p.byte(D+field), p.byte(D+1)), (result, next_mode))

    def test_label_indices_preview_alias_and_digit_table_in_bank_86(self):
        p = self.probe()
        labels = [(p.byte(0x86A59F+i), p.byte(0x86A5A0+i)) for i in range(0, 8, 2)]
        self.assertEqual(labels, [(0, 8), (8, 7), (15, 8), (23, 7)])
        self.assertEqual(asm.read(self.image, 0x86A5AF, 8), b"RGB MODE")
        for i in range(16):
            p.put(0x300+2*i, i + (i << 5) + (i << 10), 2)
        p.run(0x848BA0, limit=5000)
        self.assertEqual(len(descriptors(p)), 16)
        for i, item in enumerate(descriptors(p)):
            start = 0x7EF000 + 18*i
            self.assertEqual(item, (128, 0x940+32*i, 18, start & 65535, 126))
            expected = ord(format(i, "X"))
            self.assertEqual([p.byte(start+2*j) for j in range(9)], [0, 48, expected]*3)
            self.assertEqual([p.byte(start+1+2*j) for j in range(9)], [32]*9)
        p.put(D+8, 15)
        p.put(0xA3, 0)
        p.put(D+0x14, 0, 2)
        p.run(0x848BA0, limit=5000)
        self.assertEqual(p.word(0x300), p.word(0x31E))
        self.assertEqual([p.byte(0x7EF000+2*j) for j in (2, 5, 8)], [70]*3)

    def test_no_direct_long_transfer_or_identical_sequel_label(self):
        for op in (0x22, 0x5C):
            for bank in (4, 0x84):
                self.assertNotIn(bytes([op, 0x8A, 0x89, bank]), self.image)
        for game in ("X2", "X3"):
            if not os.environ.get("XSHARP_TEST_ROM_"+game):
                continue
            sequel = asm.load_game(game)
            self.assertNotIn(asm.read(self.image, RGB, 10), sequel)
            self.assertNotIn(b"RGB MODE", sequel)


if __name__ == "__main__":
    unittest.main()
