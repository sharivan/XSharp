"""X2 USA bank-zero probes with explicit device boundaries."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, I, N, V, Z, Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


def ports(cpu, first, last):
    return [(a & 65535, v) for a, v in cpu.writes if first <= a & 65535 <= last and a >> 16 < 0x40]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank00Services(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def interrupt_copy(self):
        p = self.probe()
        p.run(0x801A, stop={0x8047}, limit=4000)
        self.assertEqual((p.db, p.m, p.ix), (6, 8, 8))
        return p

    def test_8df8_six_middle_words_ignoring_high_and_fractional_bytes(self):
        for entry, end in ((0x8DF4, 0x8DF7), (0x8DF8, 0x8E20)):
            for last, flags in ((0x8000, N), (0, Z), (1, 0)):
                p = self.probe(0x0D18, m=16, ix=16, x=0xDA05, y=0xB0AA, p=C | V)
                values = (0x1234, 0xFEED, 0x0001, 0x8000, 0xFFFF, last)
                for i, value in enumerate(values):
                    p.put(0x9D8 + 4 * i, 0xDF)
                    p.put(0x9D9 + 4 * i, value, 2)
                    p.put(0x9DB + 4 * i, 0xA5)
                p.run(entry)
                self.assertEqual((p.pc, p.m, p.ix, p.d, p.db, p.a, p.x, p.y),
                                 (end, 8, 16, 0x0D18, 6, last, 0xDA05, 0xB0AA))
                self.assertEqual(p.p & (C | V | N | Z), C | V | flags)
                packed = b"".join(v.to_bytes(2, "little") for v in values)
                self.assertEqual(span(p, 0xB5, 12), packed)
                self.assertEqual([(a, v) for a, v in p.writes if a >= 0x060000],
                                 list(enumerate(packed, 0x0600B5)))

    def test_8df8_normal_and_alternate_interrupt_read_identical_scroll_pairs(self):
        p = self.interrupt_copy()
        for i in range(24):
            p.put(0x9D8 + i, 0x80 + i)
        p.run(0x07_80EE, stop={0x07_80F2})
        self.assertIn(0x8DF4, p.trace)
        expected = [(0x210D + channel, 0x81 + 4 * channel + high) for channel in range(6) for high in range(2)]
        p.run(0x7E2043, stop={0x7E20FA})
        self.assertEqual(ports(p, 0x210D, 0x2112), expected)
        p.run(0x7E251E)
        self.assertEqual(ports(p, 0x210D, 0x2112), expected)
        p.run(0x8BE5, stop={0x8BE8})
        self.assertIn(0x8DF8, p.trace)
        self.assertNotIn(0x8DF4, p.trace)

    def test_8fdb_sign_gate_precedes_demo_input_and_clock(self):
        for mask in (0, 1, 3, 128):
            for phase in (0, 1, 127, 128, 129, 130, 254, 255):
                p = self.probe(p=C | V)
                p.put(0x3B, 4)
                p.put(0x1F32, phase)
                p.put(0x1F33, mask)
                p.put(0x1F71, 0xA5)
                p.put(0x7F8400, 4)
                p.run(0x8E57, stop={0x8F92})
                updated = ((phase + 1) & 255) | 128 if phase >= 128 else phase
                skipped = phase >= 128 and bool(updated & mask)
                self.assertEqual(p.pc, 0x8FDB if skipped else 0x8F92)
                self.assertEqual((p.byte(0x1E18), p.byte(0x1F32), p.byte(0x1F71), p.byte(0x3B)),
                                 (1, updated, 0xA5, 4))
                if skipped:
                    self.assertEqual((p.a & 255, p.p & (N | C | Z | V)), (updated & mask, C | V | (updated & mask & N)))
                    self.assertNotIn(0xE28B, p.trace)
        p = self.probe()
        p.put(0x1F32, 0x0180, 2)
        admitted = []
        for _ in range(482):
            p.run(0x8F75, stop={0x8F92})
            admitted.append(p.pc == 0x8F92)
        self.assertEqual(admitted, [False, True] * 241)

    def test_8fdb_normal_visit_priority_and_distinct_low_byte_clears(self):
        for state, marker, hp, target, phase, retained in (
                (2, 0, 0x80, 0x8FDB, 4, 0), (2, 1, 0, 0x8FDB, 6, 0),
                (2, 128, 0, 0x902E, 4, 0x55), (4, 128, 0x80, 0x8FDB, 6, 0x55)):
            p = self.probe()
            p.put(0x3B, 4)
            p.put(0x1F24, 1)  # Isolate the phase checks from the input reader.
            p.put(0x1F36, marker)
            p.put(0x7F8400, state)
            p.put(0x9FF, hp)
            p.put(0x1F71, 0x55)
            for i in range(6):
                p.put(0xA0E + i, 0x91 + i)
            calls = []
            p.run(0x8E57, stop={0x902E}, hooks={entry: lambda cpu: calls.append(cpu.trace[-1])
                  for entry in (0x08CB42, 0xCE73, 0xDC50, 0x9F3E, 0xD25A)})
            self.assertEqual(calls, [0x8F9F, 0x8FA3, 0x8FA6, 0x8FA9, 0x8FB3])
            self.assertEqual((p.pc, p.byte(0x3B), p.byte(0x1F71)), (target, phase, retained))
            self.assertEqual(span(p, 0xA0E, 6), bytes([0, 0x92, 0, 0x94, 0, 0x96]) if phase == 6
                             else bytes(range(0x91, 0x97)))

    def test_8fdb_demo_counter_decodes_mask_before_emitting_new_edges(self):
        p = self.probe()
        p.put(0x7F8400, 2)
        p.put(0x7F8401, 0)
        p.put(0x7F840D, 8, 2)
        p.put(0xA0E, 0x1020, 2)
        p.put(0x7F8440, 0xC2F7, 2)
        p.put(0x1F37, 1)
        p.run(0x8F75, stop={0x8FEE})
        self.assertEqual((p.byte(0x7F8401), p.word(0x7F8408)), (255, 0))
        self.assertEqual((p.word(0xA0E), p.word(0xA10), p.word(0xA12)), (0xD7B0, 0x1020, 0xC790))
        self.assertEqual((p.d, p.db, p.m, p.ix), (0, 6, 8, 8))
        p.put(0x7F8401, 1)
        p.put(0x7F8442, 0x0301, 2)
        p.run(0x8F75, stop={0x8FEE})
        self.assertEqual((p.byte(0x7F8401), p.word(0x7F8408)), (3, 2))
        self.assertEqual((p.word(0xA0E), p.word(0xA10), p.word(0xA12)), (0x0100, 0xD7B0, 0))

    def test_8fdb_input_end_restores_saved_seed_and_clears_three_words(self):
        for index, length in ((0, 2), (4, 2), (0x1BFC, 0xFFFF)):
            p = self.probe()
            p.put(0x7F8400, 2)
            p.put(0x7F8401, 1)
            p.put(0x7F8402, 0xBEEF, 2)
            p.put(0x7F8408, index, 2)
            p.put(0x7F840D, length, 2)
            p.put(0x7F8441 + index + 2, 0x73)
            for i in range(6):
                p.put(0xA0E + i, 255)
            p.run(0x8F75, stop={0x8F9A})
            self.assertEqual((p.word(0x9D6), p.byte(0x7F8400), p.byte(0x7F8401), p.word(0x7F8408)),
                             (0xBEEF, 4, 0x33, index + 2))
            self.assertEqual(span(p, 0xA0E, 6), bytes(6))
            self.assertLess(p.trace.index(0xE413), p.trace.index(0xE416))
            p.put(0xA0F, 0xFF)
            p.run(0x8F75, stop={0x8F9A})
            self.assertEqual(span(p, 0xA0E, 6), bytes(6))
            self.assertNotIn(0xE425, p.trace)

    def test_8fdb_phase_six_checks_completion_after_the_work_calls(self):
        for end, signal, continues in ((2, 0, True), (2, 1, False), (4, 0, False)):
            p = self.probe()
            p.put(0x39, 0x060204, 3)
            p.put(0x3C, 1)
            p.put(0x9CC, 255)
            p.put(0x7F8400, end)
            p.put(0x1F1C, signal)
            p.put(0x60, 0xFF03, 2)
            p.put(0x70, 0xFF03, 2)
            p.run(0x8E57, stop={0x8619}, hooks={a: lambda cpu: None for a in (0xCE73, 0xDC50, 0xD25A)})
            self.assertEqual((p.byte(0x9CC), p.pc), (0, 0x8FDB if continues else 0x8619))
            self.assertEqual(span(p, 0x39, 4), bytes([4, 2, 6, 1]) if continues else bytes(4))
            self.assertEqual((p.word(0x60), p.word(0x70)), (0xFF03, 0xFF03) if continues else (0, 0))

    def test_a151_pattern_uses_word_stride_and_leaves_both_guards(self):
        for entry, end in ((0xA151, 0xA154), (0xA155, 0xA194)):
            p = self.probe(0xD18, p=C | V)
            p.put(0x7FCFFF, 0x56)
            p.put(0x7FE000, 0x78)
            p.run(entry, limit=11000)
            self.assertEqual((p.pc, p.trace.count(0xA15D), p.trace.count(0xA177)), (end, 2048, 144))
            writes = [a for a, _ in p.writes if a >> 16 == 0x7F]
            self.assertEqual(writes[:4], [0x7FDFFE, 0x7FDFFF, 0x7FDFFC, 0x7FDFFD])
            self.assertEqual(writes[4094:4100], [0x7FD000, 0x7FD001, 0x7FD000, 0x7FD001, 0x7FD002, 0x7FD003])
            for row in range(64):
                for col in range(32):
                    expected = 0x2000 + 12 * row + col if row < 12 and col < 12 else 0x200
                    self.assertEqual(p.word(0x7FD000 + 64 * row + 2 * col), expected)
            self.assertEqual((p.byte(0x7FCFFF), p.byte(0x7FE000), p.word(0), p.word(2)), (0x56, 0x78, 768, 0))
            self.assertEqual((p.a, p.x, p.y, p.d, p.db, p.m, p.ix), (0x2090, 0xD8, 0, 0xD18, 6, 8, 8))
            self.assertEqual(p.p & (N | Z | V | C), Z)

    def test_a151_stage_five_near_call_and_stage_zero_opening_far_call(self):
        for stage in (0, 3, 5, 7):
            p = self.probe()
            p.put(0x1FAD, stage)
            p.put(0xC1, 0xA7)
            p.run(0x9E12, stop={0x9E20}, limit=11000)
            self.assertEqual((0xA155 in p.trace, 0xA151 in p.trace), (stage == 5, False))
            self.assertEqual((p.byte(0xC1), p.word(0x7FD2D6)), (0x13, 0x208F) if stage == 5 else (0xA7, 0))
        p = self.probe()
        p.run(0x8A33, stop={0x8A37}, limit=11000)
        self.assertIn(0xA151, p.trace)
        self.assertEqual((p.byte(0xC1), p.word(0x7FD2D6)), (0, 0x208F))

    def test_a151_request_selectors_distinguish_queued_sources_from_staging(self):
        p = self.probe()
        p.run(0xA151, limit=11000)
        p.run(0x8A42, stop={0x8A47})
        self.assertEqual((p.byte(0xA4), span(p, 0x500, 8)), (8, bytes.fromhex("80 00 00 00 09 A0 C1 2B")))
        p.run(0x02D4E5, stop={0x02D4EB})
        self.assertEqual((p.byte(0xA4), span(p, 0x508, 8)), (16, bytes.fromhex("80 00 30 00 08 00 D0 7F")))
        self.assertEqual((p.word(0x7FD000), p.word(0x7FD2D6), p.word(0x7FD2D8)), (0x2000, 0x208F, 0x0200))

    def test_8fdb_empty_scene_clock_and_rng_reach_c4_only_when_admitted(self):
        for phase, gate, tick, seed, visits in (
                (4, 0x0180, 255, 0x634B, []),
                (4, 0, 0, 0x2974, [0xE28B, 0x08CB42, 0xCE73, 0xCE8C, 0xDC50, 0x9F3E, 0xD25A, 0x7E2680]),
                (6, 0, 1, 0x634B, [0x9015, 0xCE73, 0xCE8C, 0xDC50, 0xD25A, 0x7E2680])):
            p = self.probe()
            p.run(0xCE41, limit=1400)
            p.put(0x7F5E, 0)  # C4 ready at every poll.
            p.put(0x6620, 0)  # Device reads always see an empty submission count.
            p.put(0x3B, phase)
            p.put(0x9FF, 0x80)
            p.put(0x7F8400, 2)
            p.put(0x9D6, 0x634B, 2)
            p.put(0x1F32, gate, 2)
            p.put(0x9CC, 255)
            p.run(0x8E57, limit=4000)
            checked = {0xE28B, 0x08CB42, 0xCE73, 0xCE8C, 0xDC50, 0x9F3E, 0xD25A, 0x7E2680, 0x9015}
            self.assertEqual([pc for pc in p.trace if pc in checked], visits)
            self.assertEqual((p.pc, p.byte(0x9CC), p.word(0x9D6)), (0x8FDB, tick, seed))
            self.assertEqual((p.d, p.db, p.m, p.ix), (0, 6, 8, 8))

    def test_a6ed_descending_pairs_fill_every_row_independent_of_d(self):
        p = self.probe(0x0D18, a=0xAA00, ix=16, y=0x1357, p=C | V)
        p.run(0xA6ED, limit=1100)
        expected = [(base + i, 255) for i in reversed(range(256)) for base in (0x7FE000, 0x7FE100)]
        self.assertEqual(p.writes, expected)
        self.assertEqual((p.a, p.x, p.y, p.m, p.ix, p.d, p.p & (C | V | N | Z)),
                         (0xAAFF, 255, 0x57, 8, 8, 0x0D18, C | V | N))

    def test_a6ed_stage_two_descriptors_then_relocate_their_pointer_lists(self):
        p = self.interrupt_copy()
        p.put(0xD4, 1)
        p.put(0x1E5D, 0x1234, 2)
        p.put(0x1E60, 0x5678, 2)
        p.put(0x902, 0xA5)
        p.run(0xA250, limit=1800)
        self.assertEqual((p.pc, p.m, p.ix, p.db, p.d), (0xA2A6, 8, 8, 6, 0))
        self.assertEqual((p.word(0xD3), p.byte(0xB4), p.byte(0xC5), p.byte(0xC8)), (2, 15, 0x33, 3))
        self.assertEqual((p.word(0xD18), p.word(0xD22), p.word(0xD1D), p.word(0xD20)),
                         (1, 0x006B, 0x1234, 0x5678))
        self.assertEqual(ports(p, 0x2100, 0x21FF), [(0x212E, 0x13)])
        self.assertEqual(span(p, 0x8D1, 14), read(self.image, 0x06DD0F, 14))
        self.assertEqual(span(p, 0x952, 20), read(self.image, 0x06DD32, 20))
        self.assertEqual((p.byte(0x902), span(p, 0x7FE000, 512)), (0xA5, bytes([255]) * 512))
        p.run(0x7E2156)
        self.assertEqual(p.byte(0xC4), 0xC0)
        expected = []
        for channel, port, table in ((7, 0x26, 0x02), (6, 0x27, 0x0C)):
            for offset, value in zip((0, 1, 2, 3, 4, 7), (0x40, port, table, 9, 0, 0x7F)):
                expected.append((0x4300 + 16 * channel + offset, value))
        self.assertEqual(ports(p, 0x4300, 0x437F), expected)
        p.run(0x7E2314, stop={0x7E232B})
        self.assertEqual(ports(p, 0x420C, 0x420C), [(0x420C, 0xC0)])
        for i in range(2):
            table = 0x902 + 10 * i
            base = 0xE000 + 256 * i
            self.assertEqual([p.byte(table + j) for j in (0, 3, 6, 9)], [0xF8, 0xF8, 0x90, 0])
            self.assertEqual([p.word(table + j) for j in (1, 4, 7)], [base, base + 120, base + 240])

    def test_a6ed_failed_first_allocation_does_not_cancel_the_setup(self):
        p = self.probe()
        p.put(0xD4, 1)
        for base in range(0xD18, 0x10D8, 64):
            p.put(base, 0x0100, 2)  # Zero low byte alone does not make a slot available.
        p.run(0xA250, limit=1800)
        self.assertEqual((p.word(0xD3), p.byte(0x1F54), p.word(0x7FE000)), (2, 0, 65535))
        self.assertNotIn(0xA6CF, p.trace)
        self.assertIn(0xA6ED, p.trace)
        self.assertIn(0x15F92C, p.trace)
        for _ in range(2):
            p.run(0xA250, stop={0xA2AC})
            self.assertEqual((p.word(0xD3), p.byte(0x1F54)), (2, 0))
            self.assertNotIn(0xA6C6, p.trace)

    def test_a6ed_first_actor_publishes_on_visit_38_before_next_gate_read(self):
        p = self.probe()
        p.put(0xD4, 1)
        p.put(0x1F24, 1)  # Suppress the player step. Other actors start inactive.
        p.run(0xA250, limit=1800)
        for turn in range(1, 40):
            p.run(0xA250, stop={0xD25A}, limit=2500)
            self.assertEqual(p.trace.count(0x2FF887), 1)
            self.assertTrue(p.trace.index(0xA2BE) < p.trace.index(0x2FF887))
            self.assertEqual((p.byte(0x1F54), p.byte(0xD4)), (int(turn >= 38), 2 if turn == 39 else 0))
            if turn in (13, 25, 37):
                self.assertEqual(p.byte(0xD1A), (turn - 1) // 6)
            if turn == 38:
                self.assertEqual((p.byte(0xD4B), p.byte(0xD1B)), (120, 1))
        self.assertEqual((p.byte(0xE0), p.byte(0xD4B)), (2, 119))

    def test_a702_overlap_and_tail_on_every_in_range_height(self):
        for height in range(2, 0x53, 4):
            p = self.probe(0x0D18, a=0xAF00 + height)
            for i in range(512):
                p.put(0x7FE000 + i, 0xA5)
            p.run(0xA702, limit=2000)
            edge = 112 - height // 2
            start = edge + 1
            self.assertEqual(span(p, 0, 5), bytes([height, height // 2, 255, 0, edge]))
            self.assertEqual((p.a, p.x, p.y, p.d, p.m, p.ix, p.p & (N | Z | V | C)),
                             (0xAF00, 226, 255, 0xD18, 8, 8, N | (V if start + height >= 128 else 0)))
            self.assertEqual(p.trace.count(0xA74A), 3)
            for base, exterior in ((0x7FE000, 255), (0x7FE100, 0)):
                interior = 255 - exterior
                expected = bytes([exterior]) * start + bytes([interior]) * height + bytes([exterior]) * start
                self.assertEqual(span(p, base, 256), expected + bytes([0xA5]) * 30)
                writes = [(a, v) for a, v in p.writes if base <= a < base + 256]
                self.assertEqual(len(writes), 227)
                self.assertEqual([v for a, v in writes if a == base + start + height], [interior, exterior])

    def test_a702_phase_widths_durations_and_last_handoff(self):
        p = self.probe()
        p.put(0xD3, 2)
        p.put(0x1F54, 1)
        p.put(0xB4, 15)
        # Run just the real state dispatch and short handler. Skip both following scene services.
        def visit():
            p.run(0xA250, stop={0xA2AC}, limit=2500)
            self.assertEqual((p.pc, p.m, p.ix), (0xA2AC, 8, 8))

        visit()
        self.assertEqual((p.byte(0xD4), p.word(0xE0)), (2, 2))
        for height in range(2, 0x52, 4):
            self.assertEqual((p.byte(0xD4), p.byte(0xE0)), (2, height))
            visit()
            self.assertEqual(p.trace.count(0xA702), 1)
        self.assertEqual((p.byte(0xD4), p.word(0xE0)), (4, 50))
        self.assertEqual([p.word(base + 10) for base in (0xD18, 0xD58, 0xD98)], [0x026B, 0x066B, 0x0C6B])
        for state, length, signal in ((4, 50, 0), (6, 360, 1), (8, 28, 255)):
            for remaining in range(length, 0, -1):
                self.assertEqual((p.byte(0xD4), p.word(0xE0), p.byte(0x1F53)), (state, remaining, signal))
                visit()
                self.assertNotIn(0xA702, p.trace)
        for height in range(0x52, 2, -4):
            self.assertEqual((p.byte(0xD4), p.byte(0xE0)), (10, height))
            visit()
            self.assertEqual(p.trace.count(0xA702), 1)
        self.assertEqual((p.byte(0xB4), p.byte(0x1F54), p.word(0xD3), p.word(0xE0)), (0, 255, 4, 2))
        p.run(0xA250)
        self.assertEqual(span(p, 0xD2, 3), bytes([2, 0, 0]))

    def test_a702_invalid_zero_timers_wrap_at_the_current_operand_width(self):
        for state, value in ((4, 255), (6, 65535), (8, 255)):
            p = self.probe()
            p.put(0xD3, 2)
            p.put(0xD4, state)
            p.run(0xA250, stop={0xA2AC})
            self.assertEqual((p.byte(0xD4), p.word(0xE0), p.byte(0x1F53)), (state, value, 0))

    @staticmethod
    def post_at_scheduler_poll(p):
        # Only the external producer is synthetic. The scan, save, stack switch and return run in ROM.
        original = p.byte

        def read_byte(addr):
            if addr == 0x0609CE and p.trace[-1] == 0x8100:
                p.put(0x9CE, 0xFF)
            return original(addr)

        p.byte = read_byte

    def test_abcc_one_scheduler_visit_restores_d_and_both_index_widths(self):
        for d in (0, 0x0D18, 0x8012):
            for m, ix in ((8, 8), (16, 8), (8, 16), (16, 16)):
                p = self.probe(d, m=m, ix=ix, a=0xBCDA, x=0x0240, y=0x0330, s=0x13F, p=C | V)
                self.post_at_scheduler_poll(p)
                p.put(0x30, 3)
                p.put(0xA0, 0)
                p.run(0xABCC)
                saved = 0x138 if ix == 8 else 0x136
                self.assertEqual([a for a in p.trace if a in {0x815F, 0x8175, 0x8100, 0x8148, 0xABCC, 0xABD4}],
                                 [0xABCC, 0x815F, 0x8175, 0x8100, 0x8148, 0xABD4])
                self.assertEqual([(a, v) for a, v in p.writes if 0x30 <= a <= 0x35],
                                 [(0x30, 2), (0x31, 1), (0x34, saved & 255), (0x35, 1), (0x31, 0), (0x30, 3)])
                self.assertEqual((p.d, p.db, p.s, p.pc, p.m, p.ix, p.a), (d, 6, 0x13F, 0xABD5, m, ix, saved))
                self.assertEqual((p.x, p.y), (0x40, 0x30) if ix == 8 else (0x240, 0x330))
                self.assertEqual(p.p & (C | V | N | Z), C | V | (Z if not d else N if d & 0x8000 else 0))

    def test_abcc_intermediate_actor_completion_bypasses_packing_and_suspension(self):
        for done in (0, 1):
            p = self.probe(0x0D18, s=0x13F)
            p.run(0xCE41, limit=1400)
            p.put(0x7F5E, 0)
            p.put(0x6620, 0)
            p.put(0x0D4B, done)
            p.put(0x0D4E, 3)
            p.put(0x0D19, 0x040C, 2)
            p.run(0xAC63, limit=1500)
            p.put(0x09E0, 0xA0, 2)
            p.put(0x30, 3)
            self.post_at_scheduler_poll(p)
            p.run(0xA7AC, stop={0xA7EC}, limit=3500)
            checked = {0xACFF, 0xA7CB, 0xA7CF, 0xA7EE, 0xD25A, 0x7E2680, 0xA7E9, 0xABCC, 0x815F, 0x8148}
            tail = [0xA7EE] if done else [0xD25A, 0x7E2680, 0xA7E9, 0xABCC, 0x815F, 0x8148]
            self.assertEqual([pc for pc in p.trace if pc in checked], [0xACFF, 0xA7CB, 0xA7CF, *tail])
            self.assertEqual((p.d, p.db, p.m, p.ix, p.s), (0, 6, 8, 8, 0x13F))
            self.assertEqual((p.pc, p.word(0x34)), (0xA7F2, 0) if done else (0xA7EC, 0x136))
            if not done:
                p.run(0xA7EC, stop={0xA7AC})
                self.assertEqual(p.pc, 0xA7AC)

    def test_acff_stage_and_checkpoint_are_overwritten_even_with_other_caller_values(self):
        for d in (0, 0x0D18):
            p = self.probe(d, p=C | V)
            p.put(0x1FAD, 7)
            p.put(0x1FB4, 9)
            p.put(0x9E9, 0xA5)
            calls = []

            def player(cpu):
                calls.append((cpu.d, cpu.m, cpu.ix, cpu.byte(0x1FAD), cpu.byte(0x1FB4), cpu.byte(0x9E9)))
                cpu.d = 0x09D8
                cpu.put(0x9E9, 0x19)

            p.run(0xACFF, hooks={0x089428: player})
            self.assertEqual(calls, [(d, 8, 8, 1, 0, 0xA5)])
            self.assertEqual((p.d, p.a & 255, p.pc, p.byte(0x1FAD), p.byte(0x1FB4), p.byte(0x9E9)),
                             (d, 14, 0xAD17, 14, 0, 0x72))
            self.assertEqual(p.p & (C | V | N | Z), C | V | (0 if d else Z))

    def test_acff_setup_maps_eight_stages_to_the_same_slots_as_the_pause_gate(self):
        for stage, slot, parameter in zip(range(1, 9), (3, 6, 2, 8, 7, 1, 5, 4), (1, 2, 7, 1, 1, 1, 2, 1)):
            p = self.probe()
            p.put(0x1FAD, stage)
            p.run(0xA854, stop={0xA85F})
            self.assertEqual((p.byte(0xD4E), p.byte(0x1FAD)), (stage, 14))
            p.d = 0x0D18
            p.run(0xAC63, limit=1500)
            self.assertEqual((p.byte(0xD57), p.byte(0xA0B), p.byte(0xA3F)), (stage, 2 * slot, parameter))
            self.assertEqual((p.d, p.db, p.ix, p.m, p.byte(0x1FAD), p.byte(0x1FB4)), (0xD18, 6, 8, 8, 14, 0))
            self.assertEqual((p.word(0x9DD), p.word(0x9E0), p.byte(0x9FF), p.byte(0x1FB9 + 2 * slot)),
                             (64, 0, 16, 255))
            self.assertEqual(span(p, 0xA0E, 6), bytes(6))
            visited = {0x089428, 0x008707, 0x018000, 0x018011}
            self.assertEqual([a for a in p.trace if a in visited], [0x089428, 0x008707, 0x018000, 0x018011])
            self.assertEqual(p.byte(0x069976 + stage), p.byte(0x069BA2 + stage))
            p.d = 0
            p.put(0x1FAD, stage)
            p.put(0x1FAE, 0)
            p.run(0xC622)
            self.assertEqual((p.pc, p.a & 255, p.x), (0xC641, 0x40, 2 * slot - 2))

    def test_acff_stage_zero_and_slot_zero_are_separate_synthetic_table_boundaries(self):
        p = self.probe(0xD18)
        p.run(0xAC63, stop={0xACA5}, limit=1500)
        self.assertEqual((p.byte(0xD57), p.byte(0xA0B), p.x), (0, 7, 7))
        p.put(0xA0B, 0)
        p.d = 0x9D8
        p.run(0xACB3, stop={0xACBC})
        self.assertEqual((p.x, p.byte(0xA3F)), (0, 3))

    def test_acff_preparatory_ramp_uses_all_values_then_starts_the_player(self):
        p = self.probe(0xD18)
        p.put(0xD4E, 3)
        p.put(0xD19, 0x040A, 2)
        p.put(0xD4C, 1)
        p.run(0xAA51)
        self.assertEqual(p.word(0xD19), 0x000C)
        p.run(0xAA8C)
        self.assertEqual((p.word(0xD19), p.byte(0xD4C), p.byte(0xCA), p.byte(0xC1)), (0x020C, 31, 0x81, 0x15))
        for value in reversed(range(32)):
            p.run(0xAA8C)
            self.assertEqual(span(p, 0xCB, 3), bytes([value]) * 3)
            self.assertEqual((p.byte(0xD4C), p.byte(0xD1A)), ((value - 1) & 255, 2))
        p.run(0xAA8C, limit=1500)
        self.assertEqual((p.byte(0xD1A), p.byte(0xCA), p.byte(0x9E9), p.word(0x60)), (4, 0, 0x72, 0x0101))
        self.assertIn(0xAC63, p.trace)
        self.assertIn(0xEA07, p.trace)

    def test_acff_unsigned_y_threshold_and_width_normalization_at_admission(self):
        for y in (0, 159, 160, 161, 65535):
            p = self.probe(0x0D18)
            p.put(0x0D19, 0x040C, 2)
            p.put(0x9E0, y, 2)
            p.put(0x9DD, 0x1234, 2)
            p.run(0xA7C6, stop={0xA7CB}, hooks={0x089428: lambda cpu: None})
            self.assertEqual((p.m, p.ix), (16 if y <= 160 else 8, 8))
            self.assertEqual((p.word(0x9E0), p.word(0x9FA), p.byte(0xA03), p.word(0xD4C), p.byte(0xD1A)),
                             (y, 0, 0, 0, 4) if y <= 160 else (160, 0x1234, 4, 0x023C, 6))
            p.run(0xA7CB, stop={0xA7CF})
            self.assertEqual((p.m, p.ix, p.d), (8, 8, 0x0D18))

    def test_acff_real_player_crosses_y_after_equality_visit(self):
        p = self.probe(0x0D18)
        p.put(0x0D19, 0x040C, 2)
        p.put(0x0D4E, 3)
        p.run(0xAC63, limit=1500)
        for turn in range(1, 23):
            p.run(0xA7AC, stop={0xA7CF}, limit=1200)
            self.assertEqual((p.word(0x9E0), p.byte(0xD1A)), (min(160, 8 * (turn - 1)), 4 if turn <= 21 else 6))
            self.assertEqual(0xAAF0 in p.trace, turn == 22)
            self.assertEqual((p.m, p.ix, p.d), (8, 8, 0x0D18))

    def test_acff_two_attempts_input_mask_timeout_and_final_countdown(self):
        def step(p):
            calls = []
            p.run(0xAA8C, hooks={0x089428: lambda cpu: calls.append(cpu.trace[-1])})
            self.assertEqual(calls, [0xAD08])
            self.assertEqual((p.pc, p.d, p.byte(0x1FAD)), (0xAD17, 0xD18, 14))

        for weapon in (2, 4, 6, 12):
            p = self.probe(0x0D18)
            p.put(0xD19, 0x060C, 2)
            p.put(0xD4C, 0x0202, 2)
            p.put(0xD4E, 3)
            p.put(0xA0B, weapon)
            p.put(0xA0D, 1)
            p.put(0xA0F, 1)
            p.put(0xA11, 2)
            step(p)
            self.assertEqual((p.byte(0xD4C), p.byte(0xD1A)), (1, 6))
            step(p)
            self.assertEqual((p.byte(0xD4C), p.byte(0xD1A), p.byte(0xA13)), (150, 8, 0x40))
            pair = (9, 10) if weapon == 2 else (1, 2)
            self.assertEqual((p.byte(0xA0F), p.byte(0xA11)), pair)
            for remaining in range(149, 0, -1):
                step(p)
                self.assertEqual((p.byte(0xA0F), p.byte(0xA11)), (0x40, 0x40) if weapon in (4, 12) else pair)
                self.assertEqual((p.byte(0xD4C), p.byte(0xA13)), (remaining, 0))
            step(p)
            self.assertEqual((p.byte(0xD4C), p.byte(0xD4D), p.byte(0xD1A)), (120 if weapon == 4 else 60, 1, 6))
            self.assertIn(0xEA07, p.trace)
            self.assertEqual((p.byte(0xA0F), p.byte(0xA11)), (0, 0))
            p.put(0xD4C, 1)
            step(p)
            p.put(0xA0D, 0)
            step(p)
            self.assertEqual((p.byte(0xD4C), p.byte(0xD4D), p.byte(0xD1A)), (120, 0, 10))
            self.assertNotIn(0xEA07, p.trace)
            for _ in range(119):
                step(p)
                self.assertEqual(p.byte(0xD1A), 10)
            step(p)
            self.assertEqual(p.word(0xD19), 0x000E)

    @staticmethod
    def seed_layout(p):
        # Artificial page IDs and 64 four-word definitions in the bank-four low RAM mirror.
        for address in (0x9C5, 0x9C8):
            p.put(address, 0x041200, 3)
        for i in range(1024):
            page = (i & 1) + 2 * ((i >> 5) & 1)
            p.put(0x7EE800 + i, page)
            p.put(0x7EEC00 + i, 3 - page)
        for table in (0x7E2800, 0x7EA600):
            for page in range(4):
                for i in range(256):
                    cell = (page * 17 + (i // 16) * 9 + i % 16) % 64
                    p.put(table + page * 512 + i * 2, cell, 2)
        for i in range(256):
            p.put(0x1200 + 2 * i, 0x5A00 + i, 2)

    @staticmethod
    def cell(x, y, background):
        page = ((x // 256) % 2) + 2 * ((y // 256) % 2)
        if background:
            page = 3 - page
        cell = (17 * page + 9 * ((y // 16) % 16) + (x // 16) % 16) % 64
        return [0x5A00 + cell * 4 + quadrant for quadrant in range(4)]

    @staticmethod
    def inline(p, start=0):
        records = []
        end = p.word(0xA6)
        while start < end:
            addr = 0x7EF000 + start
            count = p.byte(addr + 3)
            payload = [p.word(addr + 4 + i) for i in range(0, count, 2)]
            records.append((p.byte(addr), p.word(addr + 1), payload))
            start += 4 + count
        if start != end:
            raise AssertionError("Invalid final queue cursor")
        return records

    @classmethod
    def row_records(cls, x, y, background):
        records = []
        remaining = 18
        while remaining:
            column = (x // 16) % 16
            count = min(remaining, 16 - column)
            vram = (0x5800 if background else 0x5000) + (x // 256 % 2) * 1024 + (y // 16 % 16) * 64 + column * 2
            cells = [cls.cell(x + 16 * offset, y, background) for offset in range(count)]
            for half in range(2):
                words = [v for cell in cells for v in cell[2 * half:2 * half + 2]]
                records.append((0x80, vram + 32 * half, words))
            x += count * 16
            remaining -= count
        return records

    @classmethod
    def column_records(cls, x, y, background):
        vram = (0x5800 if background else 0x5000) + (x // 256 % 2) * 1024 + (x // 16 % 16) * 2
        columns = [[0] * 32 for _ in range(2)]
        for offset in range(16):
            row = (y // 16 + offset) % 16
            cell = cls.cell(x, y + 16 * offset, background)
            for col in range(2):
                columns[col][row * 2:row * 2 + 2] = cell[col::2]
        return [(0x81, vram + col, columns[col]) for col in range(2)]

    def test_b441_row_crosses_one_or_two_pages_and_rotates_the_vram_page(self):
        for start in (0, 0x08C8):
            p = self.probe(p=N | C | V)
            self.seed_layout(p)
            for x in (0, 7, 16, 0xEF, 0xF7, 0x1FF, 0x1FF7, 0xFFF0):
                p.db = 6
                p.put(0xA6, start, 2)
                p.put(0, x, 2)
                p.put(2, 0x01FD, 2)
                p.put(0x1FDE, 0x5000, 2)
                p.put(0x1FED, 0xE800, 2)
                p.put(0x1FE8, 0x2800, 2)
                p.put(0x1FEA, 0x041200, 3)
                p.run(0xB441, limit=2200)
                expected = self.row_records(x, 0x01FD, False)
                self.assertEqual(self.inline(p, start & 0x7FF), expected)
                length = 168 if x & 0xF0 == 0xF0 else 160
                self.assertEqual(p.word(0xA6), (start & 0x7FF) + length)
                self.assertEqual((p.db, p.d, p.m, p.ix, p.p & (N | Z | C | V)), (4, 0, 8, 8, N | C | V))
                self.assertEqual(p.trace.count(0xB60C), 18)
                self.assertEqual(p.trace.count(0xB5C6), len(expected) // 2)
                self.assertEqual((p.word(0x14), p.word(0)),
                                 (0xE820 + ((x // 256 + len(expected) // 2 - 1) % 32),
                                  (x // 256 + len(expected) // 2 - 1) * 256 % 65536))

    def test_b439_column_rotates_two_32_word_payloads_at_the_layout_edge(self):
        p = self.probe(m=16, ix=16, p=Z | V)
        self.seed_layout(p)
        for y in (0, 8, 16, 0xF0, 0x1FEF, 0xFFF7):
            p.db = 6
            p.put(0, 0x1FF, 2)
            p.put(2, y, 2)
            p.put(0xA6, 0x8C8, 2)
            p.run(0xB7CC)
            before = p.p
            p.run(0xB439, limit=1800)
            self.assertEqual(self.inline(p, 0x8C8), self.column_records(0x1FF, y, False))
            self.assertEqual((p.word(0xA6), p.m, p.ix, p.db, p.p), (0x950, 16, 16, 4, before))
            self.assertEqual(p.trace.count(0xB4EE), 16)
            self.assertEqual(p.trace.count(0xB4A8), 2 if y & 0xF0 else 1)
            self.assertEqual(p.word(0x14), 0xE801 + 32 * ((y // 256 + bool(y & 0xF0)) % 32))

    def test_b3a9_b3b7_admission_by_eight_pixel_boundaries_and_wrapped_direction(self):
        for bg in (False, True):
            p = self.probe(0x1E98 if bg else 0x1E58, m=16, ix=8, p=V | C | N)
            self.seed_layout(p)
            for current, prior, delta in (
                    (7, 0, None), (8, 7, True), (15, 8, None), (0, 8, False),
                    (0x00F8, 0x00F0, True), (0x10F2, 0x10F8, False),
                    (0, 0xFFFF, True), (0xFFFF, 0, False), (0x8000, 0, True), (0, 0x8000, True)):
                for horizontal, vertical in ((True, False), (False, True), (True, True)):
                    x = current if horizontal else 0x0220
                    y = current if vertical else 0x0350
                    p.put(0xA6, 0, 2)
                    p.put(p.d + 5, x, 2)
                    p.put(p.d + 8, y, 2)
                    p.put(p.d + 0x22, prior if horizontal else x, 2)
                    p.put(p.d + 0x24, prior if vertical else y, 2)
                    entry = 0xB3B7 if bg else 0xB3A9
                    before = (p.db, p.d, p.p)
                    p.run(entry, limit=3500)
                    self.assertEqual((p.db, p.d, p.p), before)
                    expected = []
                    if delta is not None and horizontal:
                        expected.extend(self.column_records((x + 256 * delta) % 65536, y, bg))
                    if delta is not None and vertical:
                        expected.extend(self.row_records(x, (y + 232 * delta) % 65536, bg))
                    self.assertEqual(self.inline(p), expected, (bg, current, prior, horizontal, vertical))
                    self.assertEqual(p.word(0x1FDE), 0x5800 if bg else 0x5000)
                    self.assertEqual(p.word(0x1FED), 0xEC00 if bg else 0xE800)
                    self.assertEqual(p.word(0x1FE8), 0xA600 if bg else 0x2800)
                    self.assertEqual(span(p, 0x1FEA, 3), bytes([0, 0x12, 4]))

    def test_b3a9_b3b7_gate_only_controls_queue_not_scroll_publication(self):
        for bg, start, end, base, scroll in ((False, 0xDE00, 0xDE11, 0x1E58, 0xB5),
                                              (True, 0xDEF5, 0xDF06, 0x1E98, 0xB9)):
            p = self.probe(base, m=16, ix=8)
            self.seed_layout(p)
            for enabled in (0, 1):
                p.put(base, 0xFF00 | enabled, 2)
                p.put(base + 5, 0x1FF4, 2)
                p.put(base + 8, 0x001F, 2)
                p.put(base + 0x22, 0x1FE8, 2)
                p.put(base + 0x24, 0x0030, 2)
                p.run(start, stop={end}, limit=3500)
                self.assertEqual((p.d, p.db, p.m, p.ix), (base, 6, 16, 8))
                self.assertEqual((p.word(scroll), p.word(scroll + 2)), (0x1FF4, 0x001F))
                self.assertEqual(p.word(0xA6), 304 if enabled else 0)
                self.assertEqual(0xB3C3 in p.trace, bool(enabled))

    def test_b3a9_ecca_neighbor_is_an_immediate_operand(self):
        p = self.probe()
        p.run(0xECA9, stop={0xECB0})
        self.assertEqual(p.trace, [0xECA9, 0xECAB, 0xECAE])
        self.assertEqual((p.word(0x10), p.m), (0x09B3, 16))

    def test_b383_background_row_from_absolute_scratch_and_column_companion(self):
        for column in (False, True):
            p = self.probe(0x1E98, m=16, ix=8, p=V)
            self.seed_layout(p)
            if column:
                p.put(0, 0x1FF9, 2)
                p.put(2, 0x021F, 2)
                p.run(0xB396, limit=1800)
            else:
                p.put(p.d + 0x0E, 0x1FF9, 2)
                p.put(p.d + 0x10, 0x0200, 2)
                p.put(p.d + 0x1C, 0x001F, 2)
                p.run(0xE04F, stop={0xE05F}, limit=1800)
                self.assertIn(0xB383, p.trace)
            expected = self.column_records if column else self.row_records
            self.assertEqual(self.inline(p), expected(0x1FF9, 0x021F, True))
            self.assertEqual((p.d, p.db, p.m, p.ix), (0x1E98, 6, 16, 8))

    def test_b347_two_rows_per_yield_and_no_yield_after_the_last_pair(self):
        for start, stop, bg in ((0x9E85, {0x9E88}, False), (0xC487, {0xC48A}, False), (0xB350, set(), True)):
            p = self.probe(p=C | V | N)
            self.seed_layout(p)
            camera = 0x1E98 if bg else 0x1E58
            p.put(camera + 5, 0x1FF4, 2)
            p.put(camera + 8, 0xFF71, 2)
            pairs = []

            def yield_pair(cpu):
                self.assertEqual((cpu.m, cpu.ix, cpu.d, cpu.db, cpu.word(0xA6)), (16, 16, 0, 4, 336))
                pairs.append(self.inline(cpu))
                cpu.put(0xA6, 0, 2)  # Model completed consumption between visits.
                cpu.a = 0x0138

            p.run(start, stop=stop, hooks={0x815F: yield_pair}, limit=30000)
            self.assertEqual((len(pairs), p.trace.count(0xB36E), p.trace.count(0xB441)), (7, 16, 16))
            self.assertEqual((p.a, p.d, p.db, p.m, p.ix, p.p & (N | Z | V | C)), (0xFFF0, 0, 6, 8, 8, V | C))
            self.assertEqual((p.word(0xA6), p.word(0x1FE0), p.word(0x1FE2)), (336, 0x1FF4, 0xFF71))
            pairs.append(self.inline(p))
            for i, pair in enumerate(pairs):
                line = (0xFF71 + 240 - i * 32) % 65536
                self.assertEqual(pair, self.row_records(0x1FF4, line, bg) + self.row_records(0x1FF4, line - 16, bg))

    def test_b347_first_background_pair_appends_to_last_foreground_pair(self):
        p = self.probe()
        self.seed_layout(p)
        sizes = []

        def drain(cpu):
            sizes.append(cpu.word(0xA6))
            cpu.put(0xA6, 0, 2)

        p.run(0x9E85, stop={0x9E8E}, hooks={0x815F: drain}, limit=56000)
        self.assertEqual(sizes, [320] * 7 + [640] + [320] * 7)
        self.assertEqual(p.word(0xA6), 0)

    def test_b441_nmi_receives_exact_counts_destinations_and_source_offsets(self):
        p = self.interrupt_copy()
        self.seed_layout(p)
        p.put(0x1E5D, 0x01F0, 2)
        p.put(0x1E60, 0x0100, 2)
        p.run(0xB3A9, limit=3500)
        records = self.inline(p)
        self.assertEqual([len(words) * 2 for _, _, words in records], [64, 64, 4, 4, 64, 64, 4, 4])
        p.run(0x7E2408)
        expected = [(0x4300, 1), (0x4301, 0x18)]
        cursor = 0
        for mode, vram, words in records:
            count = 2 * len(words)
            source = 0xF000 + cursor + 4
            expected.extend([(0x2115, mode), (0x2116, vram & 255), (0x2117, vram >> 8),
                             (0x4305, count), (0x4306, 0), (0x4302, source & 255),
                             (0x4303, source >> 8), (0x4304, 0x7E), (0x420B, 1)])
            cursor += 4 + count
        self.assertEqual((cursor, p.word(0xA6)), (304, 0))
        self.assertEqual(ports(p, 0x2100, 0x437F), expected)

    def test_b441_unchecked_end_reaches_the_consumer_guard_on_equality(self):
        p = self.interrupt_copy()
        self.seed_layout(p)
        # Seven 256-byte records and one 96-byte record end exactly 160 bytes before the guard.
        for i in range(8):
            p.put(0x7EF003 + 256 * i, 252 if i < 7 else 92)
        p.put(0xA6, 0x760, 2)
        p.run(0xB383, limit=1800)
        self.assertEqual(p.word(0xA6), 0x800)
        self.assertEqual(self.inline(p, 0x760), self.row_records(0, 0, True))
        with self.assertRaisesRegex(ValueError, "Instruction limit reached at 7E:245D"):
            p.run(0x7E2408, limit=600)
        self.assertEqual((p.word(0xA6), p.trace.count(0x7E2451)), (0x800, 12))
        self.assertEqual(p.trace[-4:], [0x7E245D] * 4)


if __name__ == "__main__":
    unittest.main()
