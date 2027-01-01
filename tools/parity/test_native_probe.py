"""Synthetic, independent examples for the bounded subroutine test helper."""
import unittest

from native_probe import Probe, C, Z, I, D, X, M, V, N


def sample(program, **kwargs):
    return Probe(bytes.fromhex(program), db=6, **kwargs)


class ProbeTests(unittest.TestCase):
    def test_same_address_decodes_with_both_widths_and_invalidates_on_new_image(self):
        for op, field, mask in [("A9", "a", M), ("A2", "x", X)]:
            cpu = sample(op + " 34 EA 60")
            cpu.run(0x8000)
            self.assertEqual(getattr(cpu, field), 0x34)
            self.assertEqual(cpu.trace, [0x8000, 0x8002, 0x8003])
            cpu.p &= ~mask
            cpu.run(0x8000)
            self.assertEqual(getattr(cpu, field), 0xEA34)
            self.assertEqual(cpu.trace, [0x8000, 0x8003])
            self.assertEqual(len(cpu.executed), 2)
            cpu.image = bytes.fromhex(op + " 78 56 60")
            cpu.run(0x8000)
            self.assertEqual(getattr(cpu, field), 0x5678)
            cpu.image = bytearray(cpu.image)
            cpu.run(0x8000)
            cpu.image[1] = 0xFF
            cpu.run(0x8000)
            self.assertEqual(getattr(cpu, field), 0x56FF)

    def test_wram_never_uses_cached_decodes_and_hooks_cannot_swap_out_rom(self):
        cpu = sample("20 05 80 60 EA 60")
        cpu.put(0x7E2400, 0x6001A9, 3)
        cpu.run(0x7E2400)
        cpu.put(0x7E2401, 2)
        cpu.run(0x7E2400)
        self.assertEqual(cpu.a, 2)
        with self.assertRaisesRegex(ValueError, "change probe image"):
            cpu.run(0x8000, hooks={0x8005: lambda p: setattr(p, "image", b"")})

    def test_conditional_result_counts_both_arms_and_resets_every_run(self):
        cpu = sample("A2 02 CA D0 FD D0 00 60")
        cpu.run(0x8000)
        self.assertEqual(cpu.branch_results, {0x8003: 3, 0x8005: 1})
        cpu.p &= ~Z
        cpu.run(0x8005)
        self.assertEqual(cpu.branch_results, {0x8005: 2})
        self.assertEqual(cpu.trace, [0x8005, 0x8007])
        cpu.run(0x8007)
        self.assertEqual(cpu.branch_results, {})

    def test_width_changes_keep_hidden_b_and_zero_both_index_high_bytes(self):
        # Save word mode, narrow, exchange A and B, then widen through PLP.
        cpu = sample("08 E2 30 A9 89 EB A9 C9 28 85 02 60",
                     m=16, ix=16, a=0x3456, x=0xABCD, y=0xBCDE, p=Z | C)
        cpu.run(0x808000)
        self.assertEqual((cpu.m, cpu.ix, cpu.p, cpu.a, cpu.x, cpu.y), (16, 16, Z | C, 0x89C9, 0xCD, 0xDE))
        self.assertEqual((cpu.s, cpu.word(0x060002)), (0x1FF, 0x89C9))
        self.assertEqual(cpu.writes, [(0x1FF, 3), (2, 0xC9), (3, 0x89)])

    def test_hidden_accumulator_transfers_and_index_wrap(self):
        cpu = sample("AA A8 E8 88 8A 60", a=0xABFF, ix=16).run(0x8000)
        self.assertEqual((cpu.a, cpu.x, cpu.y), (0xAB00, 0xAC00, 0xABFE))
        self.assertEqual(cpu.p, M | Z)
        cpu = sample("E8 88 60", x=255, y=0).run(0x8000)
        self.assertEqual((cpu.x, cpu.y, cpu.p), (0, 255, X | M | N))

    def test_cached_operands_still_read_each_live_register_and_memory_value(self):
        # The same indexed instructions run twice per pass. The two branches
        # have different outcomes. Neither an address nor data can be reused.
        cpu = sample("A2 02 BD 00 10 9D 10 10 CA D0 F7 60")
        for i, bank in enumerate((6, 0x7E, 6)):
            cpu.db = bank
            base = bank << 16 | 0x1000
            cpu.put(base + 1, 0xA1 + i)
            cpu.put(base + 2, 0x51 + i)
            cpu.run(0x808000)
            self.assertEqual(cpu.trace, [0x808000] + [0x808002, 0x808005, 0x808008, 0x808009] * 2 + [0x80800B])
            self.assertEqual(cpu.branch_results, {0x808009: 3})
            self.assertEqual(cpu.writes, [(base + 18, 0x51 + i), (base + 17, 0xA1 + i)])
            self.assertEqual(cpu.a, 0xA1 + i)

    def test_negative_long_displacements_retain_the_program_bank(self):
        # BRL skips to PER, which pushes its own address. Repeat the same
        # call using the mirror bank to check both the target and the push.
        cpu = sample("82 01 00 EA 62 FD FF 68 60", m=16)
        for pc in (0x8000, 0x808000, 0x8000, 0x808000):
            cpu.run(pc)
            self.assertEqual(cpu.trace, [pc, pc + 4, pc + 7, pc + 8])
            self.assertEqual((cpu.a, cpu.s), (0x8004, 0x1FF))

    def test_status_masks_and_signed_branch_loop(self):
        cpu = sample("A2 03 CA D0 FD E2 23 C2 21 60", m=16, p=V | I)
        cpu.run(0x8000)
        self.assertEqual(cpu.trace.count(0x8002), 3)
        self.assertEqual((cpu.x, cpu.p), (0, V | I | X | Z))

    def test_binary_math_at_carry_and_signed_overflow_boundaries(self):
        for op, left, operand, carry, result, flags in [
            ("69", 127, 0, C, 128, N | V), ("69", 255, 1, 0, 0, C | Z),
            ("69", 128, 128, 0, 0, C | Z | V), ("E9", 0, 1, C, 255, N),
            ("E9", 128, 1, C, 127, V | C), ("E9", 1, 0, 0, 0, Z | C),
            ("E9", 127, 255, C, 128, V | N),
        ]:
            with self.subTest(op=op, a=left, arg=operand, c=carry):
                cpu = sample(f"{op} {operand:02X} 60", a=0xBD00 | left, p=carry)
                cpu.run(0x8000)
                self.assertEqual((cpu.a, cpu.p), (0xBD00 | result, M | X | flags))
        cpu = sample("69 00 80 60", m=16, a=0xFFFF, p=C).run(0x8000)
        self.assertEqual((cpu.a, cpu.p), (0x8000, X | N | C))

    def test_compare_bit_memory_and_immediate_test_different_flags(self):
        cpu = sample("24 10 89 00 70 02 A9 FF C9 80 60", a=1, d=0xA80)
        cpu.put(0x7E0A90, 0xC1)
        cpu.run(0x8000, stop=[0x8004])
        self.assertEqual(cpu.p, N | V | X | M | Z)
        cpu.run(cpu.pc)
        self.assertEqual((cpu.a, cpu.p), (1, N | V | X | M))
        cpu = sample("24 20 60", m=16, a=0x2000, p=C)
        cpu.put(0x20, 0x8080, 2)
        self.assertEqual(cpu.run(0x8000).p, X | C | N | Z)

    def test_read_modify_write_and_carry_chain(self):
        cpu = sample("14 40 04 41 46 41 66 40 26 40 06 40 60", a=0x10, d=0x1000, p=C)
        cpu.put(0x1040, 0x8112, 2)
        cpu.run(0x8000)
        self.assertEqual(cpu.writes, [(0x1040, 2), (0x1041, 0x91), (0x1041, 0x48),
                                      (0x1040, 0x81), (0x1040, 2), (0x1040, 4)])
        self.assertEqual(cpu.p, X | M)

    def test_data_bank_direct_page_pointer_and_long_indexing(self):
        cpu = sample("B1 03 8D 40 00 B7 06 85 01 60", d=0x700, y=2)
        cpu.put(0x703, 0x980, 2)
        cpu.put(0x706, 0x7EFFFF, 3)
        cpu.put(0x860982, 0x32)
        cpu.put(0x7F0001, 0xB4)
        cpu.run(0x808000)
        self.assertEqual(cpu.writes, [(0x060040, 0x32), (0x701, 0xB4)])
        self.assertEqual((cpu.byte(0x7E0040), cpu.byte(0x010701)), (0x32, 0xB4))
        self.assertEqual(cpu.byte(0x7F0701), 0)

    def test_device_outputs_do_not_create_an_input_or_modify_the_image(self):
        cpu = sample("8D 00 42 AD 00 42 60", a=0x81)
        with self.assertRaisesRegex(ValueError, "device read"):
            cpu.run(0x8000)
        self.assertEqual(cpu.writes, [(0x064200, 0x81)])
        cpu.put(0x804200, 0x42)
        self.assertEqual(cpu.run(0x8003).a, 0x42)
        self.assertFalse(cpu.writes)
        cpu = sample("8F 00 80 00 60")
        with self.assertRaisesRegex(ValueError, "Write to ROM"):
            cpu.run(0x8000)
        with self.assertRaisesRegex(ValueError, "Write to ROM"):
            cpu.put(0x808002, 7)
        self.assertEqual(cpu.byte(0x8000), 0x8F)

    def test_status_stack_direct_page_and_bank_restore(self):
        cpu = sample("8B 0B F4 34 12 2B 7B 85 01 2B 4B AB 8B 68 AB 60", d=0x456, p=C)
        cpu.run(0x808000)
        self.assertEqual((cpu.d, cpu.db, cpu.s, cpu.a, cpu.p), (0x456, 6, 0x1FF, 0x1280, M | X | C))
        self.assertEqual(cpu.byte(0x1235), 0x34)

    def test_nested_calls_use_program_bank_and_resume_after_the_operand(self):
        # Local indirect call via second table word, long call to the low mirror.
        cpu = sample("FC 06 80 8A 60 EA 05 80 0A 80 22 10 80 00 E8 60 A2 11 6B", x=2)
        cpu.run(0x808000)
        self.assertEqual(cpu.trace, [0x808000, 0x80800A, 0x8010, 0x8012, 0x80800E, 0x80800F, 0x808003, 0x808004])
        self.assertEqual((cpu.a, cpu.s, cpu.pc), (18, 0x1FF, 0x808004))
        self.assertEqual(cpu.writes[2], (0x1FD, 0x80))
        cpu.x = 2
        cpu.run(0x808000, hooks={0x8010: lambda p: setattr(p, "x", 0x50)})
        self.assertEqual((cpu.a, cpu.s, cpu.pc), (0x51, 0x1FF, 0x808004))
        self.assertNotIn(0x8010, cpu.trace)

    def test_indirect_jump_has_no_extra_return_frame(self):
        cpu = sample("7C 03 80 05 80 A9 39 60")
        cpu.run(0x808000)
        self.assertEqual((cpu.a, cpu.pc, cpu.writes), (0x39, 0x808007, []))

    def test_block_move_uses_word_count_and_bank_order(self):
        for op, index, step in [("54", 0x500, 1), ("44", 0x502, -1)]:
            cpu = sample(op + " 7F 00 60", a=2, ix=16, x=index, y=index + 0x100)
            cpu.put(0x500, 0xDEADAB, 3)
            cpu.run(0x8000)
            self.assertEqual(cpu.trace.count(0x8000), 3)
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.db), (65535, index + step * 3, index + step * 3 + 256, 127))
            self.assertEqual((cpu.word(0x7F0600), cpu.byte(0x7F0602)), (0xADAB, 0xDE))
            self.assertEqual(cpu.p, M)

    def test_unreviewed_execution_and_bad_boundaries_fail_closed(self):
        for program, reason in [("80 FE", "limit"), ("08 60", "Unbalanced"),
                                ("20 03 80 6B", "Unmatched"), ("00 00", "Unsupported"),
                                ("F8 69 01 60", "Decimal"), ("FB", "Unsupported")]:
            with self.subTest(program=program), self.assertRaisesRegex(ValueError, reason):
                sample(program).run(0x8000, limit=8)
        with self.assertRaises(ValueError):
            sample("60", ix=0)
        with self.assertRaises(ValueError):
            sample("60").run(0x7E2000)


if __name__ == "__main__":
    unittest.main()
