"""X2 USA scene, CPU request and transform probes with explicit device boundaries."""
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
class X2SceneServices(unittest.TestCase):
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

    def test_84e3_84e9_84f5_keep_y_low_and_publish_cursor_last(self):
        for entry, command in ((0x84E3, 0xFF), (0x84E9, 0xFE), (0x84F5, 0xF0)):
            for w in range(0, 32, 2):
                with self.subTest(entry=entry, write=w):
                    p = self.probe(0x1ED8, m=16, ix=16, a=0xA511, x=0x4321, y=0xAB56, p=N | C | V)
                    p.put(0x9D3, w)
                    p.run(entry)
                    cursor = (w + 2) & 0x1E
                    self.assertEqual(p.writes, [(0x0609A2 + w, command), (0x0609A3 + w, 0x56), (0x0609D3, cursor)])
                    self.assertEqual((p.m, p.ix, p.a, p.x, p.y, p.d, p.db),
                                     (8, 8, 0xA500 + cursor, w + 2, 0x56, 0x1ED8, 6))
                    self.assertEqual(p.p & (N | Z | C | V), C | V | (Z if cursor == 0 else 0))

    def test_84e3_pause_waits_and_close_uses_the_preserving_entry(self):
        p = self.probe()
        p.put(0x40, 1)
        p.put(0x9D1, 0xA7)
        p.put(0x1ED9, 0xFFFFFF, 3)
        pending = []

        def resume(cpu):
            pending.append((cpu.byte(0x9D1), cpu.byte(0x9D3)))
            if len(pending) == 3:
                cpu.put(0x40, 0)

        p.run(0x9F84, hooks={0x815F: resume})
        self.assertEqual(pending, [(0xA7, 0)] * 3)
        self.assertEqual((p.byte(0xD6), p.byte(0x9D1), p.word(0x9A2), p.byte(0x9D3)), (0xA7, 0, 0x80FF, 2))
        self.assertEqual(span(p, 0x1ED9, 3), bytes(3))
        p.d = 0x1ED8
        p.x = 0x80
        p.run(0xC331, stop={0xC339})
        self.assertIn(0x84FB, p.trace)
        self.assertEqual((p.word(0x9A4), p.byte(0x9D3), p.x, p.y, p.p & (N | Z)), (0xFFFE, 4, 0x80, 255, N))
        p.d = 0
        p.run(0x996D, stop={0x9972})
        self.assertEqual(p.byte(0x9D1), 0xA7)
        p.run(0x82C8, stop={0x82CD})
        self.assertIn(0x84E9, p.trace)
        self.assertEqual((p.word(0x9A6), p.x), (0xFFFE, 6))

    def test_84e3_full_ring_aliases_empty_until_overwritten(self):
        p = self.interrupt_copy()
        for i in range(16):
            p.y = i
            p.run(0x84E3)
        self.assertEqual((p.word(0x9D3), p.word(0x9A2), p.word(0x9C0)), (0, 0x00FF, 0x0FFF))
        p.run(0x7E23C3)  # No port read when W == R.
        self.assertEqual(p.writes, [])
        p.y = 0x88
        p.run(0x84E9)
        self.assertEqual((p.word(0x9D3), p.word(0x9A2), p.word(0x9A4)), (2, 0x88FE, 0x01FF))

    def test_84e3_two_gates_ack_and_one_command_per_reader_call(self):
        p = self.interrupt_copy()
        p.put(0x9D3, 0x1E1E, 2)
        p.put(0x7EFFFE, 0xFF)
        for entry, y in ((0x84E3, 0x80), (0x84E9, 0xFF), (0x84F5, 0x0C)):
            p.y = y
            p.run(entry)
        for first, second, ack in ((1, 0, 255), (0, 1, 255), (0, 0, 254)):
            p.put(0x9CE, first)
            p.put(0x9D0, second)
            p.put(0x2142, ack)
            p.run(0x7E2027, stop={0x7E2032})
            self.assertEqual(0x7E23C3 in p.trace, not (first or second))
            self.assertEqual((p.byte(0x9D4), p.byte(0x7EFFFE), ports(p, 0x2140, 0x2143)), (30, 255, []))
        for i, (command, arg, aux) in enumerate(((0xFF, 0x80, 2), (0xFE, 0xFF, 2), (0xF0, 0x0C, 0x0C))):
            p.put(0x2142, i - 1)
            p.run(0x7E2027, stop={0x7E2032})
            self.assertEqual(ports(p, 0x2140, 0x2143),
                             [(0x2141, arg), (0x2142, 0), (0x2143, aux), (0x2140, command)])
            self.assertEqual((p.byte(0x9D3), p.byte(0x9D4), p.byte(0x7EFFFE)), (4, 2 * i, i))

    def test_84f5_after_fade_and_before_another_fade(self):
        for brightness in (0, 1, 15):
            p = self.probe(y=0x89)
            p.put(0xB4, brightness)
            p.run(0x8271, stop={0x815F}, hooks={0x816B: lambda cpu: None})
            self.assertEqual((p.y, p.pc), (1, 0x815F))
            # Continue at the return site with the preserved Y, bypassing the task switch.
            p.run(0x8274, stop={0x8277})
            self.assertEqual((p.word(0x9A2), p.byte(0xB4)), (0x01F0, 0x80))
        for timer, y in ((0, 0xAA), (1, 0x55), (2, 0xFF)):
            p = self.probe(y=y)
            p.put(0x3A, 4)
            p.put(0xD6, timer)
            p.run(0x8B4D, stop={0x8619}, hooks={0x815F: lambda cpu: None})
            self.assertEqual(p.trace[-1], 0x8C25)
            self.assertEqual(p.trace.count(0x8C15), (timer - 1) & 255)
            self.assertEqual((p.byte(0xD6), p.word(0x39), p.word(0x9A2)), (0, 6, y << 8 | 0xF0))

    def test_84f5_early_input_skip_is_latched_only_once(self):
        for old, keys, new, result, used in ((0, 0x0F0F, 0, 0, 0), (0, 0x1083, 0x90, 1, 2),
                                             (0xA0, 0x30, 0xA0, 0xA0, 0)):
            p = self.probe(y=7)
            p.put(0x1FAD, old)
            p.put(0xA8, keys, 2)
            p.run(0x8363)
            self.assertEqual((p.byte(0x1FAD), p.a & 255, p.byte(0x9D3)), (new, result, used))
            self.assertEqual(p.p & Z, 0 if result else Z)
            if used:
                self.assertEqual(p.word(0x9A2), 0x07F0)
                p.run(0x8363)
                self.assertEqual((p.a & 255, p.byte(0x9D3)), (0x90, 2))

    def test_84f5_argument_tracks_decrement_or_copy_index(self):
        for start, delay, expected, stack in ((0x82DA, 1, 31, 0), (0x82DA, 31, 1, 0), (0x82FB, 1, 32, 1)):
            p = self.probe()
            waits = []

            def resume(cpu):
                waits.append(cpu.y)
                if len(waits) == delay:
                    cpu.put(0xA8, 0x10)

            p.run(start, stop={0x832B}, hooks={0x816B: resume})
            self.assertEqual((waits[-1], p.word(0x9A2), p.s), (expected, expected << 8 | 0xF0, 0x1FF - stack))
            if stack:
                self.assertEqual((p.byte(p.s + 1), p.byte(0xA1)), (5, 32))
            level = p.byte(0xCB) & 31
            p.run(0x832B, stop={0x881D}, hooks={0x815F: lambda cpu: None})
            self.assertEqual(p.trace.count(0x8343), 31 - level)
            self.assertEqual((p.byte(0x1FAD), p.s, p.byte(0xB4)), (0, 0x1FF - stack, 128))

    def test_84f5_all_six_copies_restore_the_saved_index_without_a_skip(self):
        p = self.probe()
        waits = []
        p.run(0x82FB, stop={0x8326}, hooks={0x816B: lambda cpu: waits.append(cpu.a & 255)}, limit=1700)
        self.assertEqual(waits, [v & 15 for v in reversed(read(self.image, 0x068081, 6))])
        self.assertEqual((p.s, p.y, p.byte(0x9D3), p.trace.count(0x8322)), (0x1FF, 255, 0, 6))

    def test_84f5_option_toggle_inherits_text_length_before_second_request(self):
        for old, keys, next_code, text in ((0xF7, 0, 0xF7, None), (0, 1, 0xF7, 0x92E3),
                                           (0xF8, 2, 0xF7, 0x92E3), (0xF7, 3, 0xF8, 0x92FD)):
            with self.subTest(old=old, keys=keys):
                p = self.probe(y=0x89)
                p.put(0x7EFF80, 6)
                p.put(0x7EFFCA, old)
                p.put(0xAD, keys)
                waits = []
                p.run(0xEB54, stop={0xEAB8}, hooks={0x815F: lambda cpu: waits.append(
                    (cpu.byte(0x7EFFCA), cpu.byte(0x9D3), cpu.y))})
                if text is None:
                    self.assertEqual(waits, [(old, 0, 0x89)])
                else:
                    self.assertEqual(waits, [(old, 2, 12), (next_code, 4, 0)])
                    self.assertEqual((p.word(0x10), p.byte(0xA5)), (text, 20))
                    self.assertEqual((p.word(0x9A2), p.word(0x9A4)), (0x0CF0, next_code))

    def test_885b_short_body_and_long_entry_have_different_returns(self):
        for entry, end in ((0x885B, 0x885E), (0x885F, 0x8873)):
            p = self.probe(0x1ED8, m=16, ix=16, a=0xF234, x=0x1234, y=0xABCD, p=C | V)
            p.put(0x1FF3, 0x24685C, 3)
            p.put(0x1FF6, 0x7E)
            p.put(0xC3, 0xA5B1, 2)
            p.run(entry)
            self.assertEqual([(a & 65535, v) for a, v in p.writes if a >= 0x60000],
                             [(0x1FF4, 0xC0), (0x1FF5, 0x23), (0xC3, 0x81), (0x4200, 0x81)])
            self.assertEqual(span(p, 0x1FF3, 4), read(self.image, 0x068079, 4))
            self.assertEqual((p.pc, p.a, p.x, p.y, p.d, p.db, p.m, p.ix, p.word(0xC3)),
                             (end, 0x2381, 0x1234, 0xABCD, 0x1ED8, 6, 8, 16, 0xA581))
            self.assertEqual(p.p & (N | I | Z | V | C), N | I | V | C)
            self.assertLess(p.trace.index(0x08E480), p.trace.index(0x8872))

    def test_885b_rotation_countdown_restores_and_starts_task_one(self):
        p = self.interrupt_copy()
        p.run(0x07800E, stop={0x07803F})
        p.run(0x0780C8, stop={0x0780CD})
        self.assertEqual(p.word(0x1FF4), 0x2468)
        p.put(0x1FDB, 1)
        for visit in range(1, 85):
            p.run(0x07818F)
            self.assertEqual(p.byte(0xA5C), 0 if visit < 49 else 1 if visit < 76 else 2)
            self.assertEqual(p.byte(0xA5D), 84 - visit if visit >= 76 else 0)
            if visit <= 76:
                self.assertEqual(span(p, 0xA58, 3), bytes(((0x68 + visit * 2) & 255,
                                                           (0x38 + visit * 6) & 255,
                                                           (0xB4 + visit) & 255)))
            if visit < 84:
                self.assertEqual((p.byte(0x1FDB), p.byte(0xA5E), p.word(0x40), p.word(0x1FF4)),
                                 (1, 1, 0, 0x2468))
        self.assertEqual((p.byte(0x1FDB), p.byte(0xA5E), p.word(0x40), p.word(0x42), p.word(0x1FF4)),
                         (0, 0, 0x0101, 0x931A, 0x23C0))
        self.assertEqual(ports(p, 0x4200, 0x4200), [(0x4200, 0x81)] * 2)
        self.assertTrue(p.p & I)
        p.run(0x07818F)
        self.assertEqual(p.writes, [])

    def test_885b_upload_wait_repeats_without_advancing_the_dispatcher(self):
        p = self.probe()
        p.put(0xA5C, 2)
        p.put(0xA5D, 2)
        p.put(0xA5E, 1)
        observed = []

        def resume(cpu):
            observed.append((cpu.byte(0x1FDB), cpu.byte(0xA5D)))
            if len(observed) == 3:
                cpu.put(0x1FDB, 0)

        for target in (0x0780CD, 0x078100):
            p.run(0x0780E8, stop={0x0780CD, 0x078100}, hooks={0x8832: resume})
            self.assertEqual((p.pc, p.trace.count(0x07818F), p.trace.count(0x8DF4)), (target, 1, 1))
        self.assertEqual(observed, [(1, 1)] * 3 + [(0, 0)])

    def test_885b_completion_delay_and_early_escape_reset_different_tasks(self):
        p = self.interrupt_copy()
        p.run(0x07814D, hooks={0x008832: lambda cpu: None})
        self.assertEqual(p.trace.count(0x078152), 126)
        self.assertEqual(span(p, 0x38, 5), bytes([0, 4, 4, 0, 0]))
        self.assertEqual(ports(p, 0x4200, 0x4200), [(0x4200, 0x81)])
        for edge in (0, 8, 16, 255):
            p = self.interrupt_copy()
            p.run(0x078035, stop={0x07803F})
            p.put(0xAD, edge)
            p.put(0x38, 4)
            p.put(0x3A, 0xFFFFFF, 3)
            p.run(0x8832, stop={0x881D}, hooks={0x816B: lambda cpu: None})
            if edge & 16:
                self.assertEqual((p.pc, p.s, p.word(0x1FF4), p.word(0x9A2)), (0x881D, 0x013F, 0x23C0, 0x00F1))
                self.assertEqual(span(p, 0x38, 5), bytes([2, 0, 0, 0, 0]))
                self.assertIn(0x885F, p.trace)
                self.assertNotIn(0x885B, p.trace)
            else:
                self.assertEqual((p.pc, p.s, p.word(0x1FF4), p.byte(0x9D3)), (0x885A, 0x01FF, 0x2468, 0))
                self.assertEqual(span(p, 0x38, 5), bytes([4, 0, 255, 255, 255]))

    def test_8a5d_opening_dispatch_sets_checkpoint_before_three_setup_calls(self):
        p = self.probe()
        p.put(0x3A, 0x18)
        p.put(0x1FAD, 5)
        p.put(0x4210, 0)
        p.run(0x88C4, stop={0x8A3D}, limit=12500, hooks={address: lambda cpu: None for address in
              (0x87AF, 0x859D, 0xDA55, 0x86CD, 0x018011, 0xAFB6, 0x815F, 0xA1F0)})
        self.assertEqual([pc for pc in p.trace if pc in {0x8A2A, 0x8A5D, 0xA151, 0x8A8D, 0x8A3A}],
                         [0x8A2A, 0x8A5D, 0xA151, 0x8A8D, 0x8A3A])
        self.assertEqual((p.byte(0x3A), p.byte(0x1FAD), p.byte(0x1FB4)), (0x1A, 0, 5))

    def test_8a5d_clears_32_words_and_defers_hardware_unblank(self):
        for status, control, display in ((0, 0, 0), (0x80, 0xB1, 0x0F), (1, 0x37, 0xE5), (255, 0xFE, 0x80)):
            p = self.probe(0x1ED8, a=0x7711, y=0x67, p=C | V)
            p.put(0x4210, status)
            p.put(0xB4, display)
            p.put(0xC3, control)
            p.put(0xC4, 0xA5)
            p.run(0x8A5D)
            self.assertEqual(0x08E466 in p.trace, bool(status & 128))
            expected = [(0x4200, control & 1), (0x2100, display | 128), (0x420C, 0),
                        (0x2115, 0x80), (0x2116, 0), (0x2117, 0x20)]
            expected.extend([(0x2118, 0), (0x2119, 0)] * 32)
            expected.append((0x4200, control | 128))
            self.assertEqual(ports(p, 0x2100, 0x420C), expected)
            self.assertEqual((p.byte(0xB4), p.byte(0xC3), p.byte(0xC4)), (display & 127, control, 0xA5))
            self.assertEqual((p.a, p.x, p.y, p.d, p.db, p.m, p.ix), (0x7780 | control, 0, 0x67, 0x1ED8, 6, 8, 8))
            self.assertEqual(p.p & (C | V | N | Z), C | V | N)

    def test_8a5d_ordinary_interrupt_publishes_shadow_even_on_skipped_work(self):
        p = self.interrupt_copy()
        p.put(0x4210, 0)
        p.put(0xB4, 0x8B)
        p.put(0xC3, 0x81)
        p.run(0x8A5D)
        self.assertEqual(ports(p, 0x2100, 0x2100), [(0x2100, 0x8B)])
        for gate in (0x9CE, 0x9D0):
            p.put(gate, 1)
            p.run(0x7E2303, stop={0x7E2334})
            self.assertEqual(ports(p, 0x2100, 0x420C), [(0x2100, 11)])
            p.put(gate, 0)

    def test_8a8d_only_initializes_direct_descriptors_headers_and_last_scroll(self):
        p = self.probe(0x1ED8, a=0x8D44, x=0x92, y=0x46, p=C | V | N)
        for i in range(0x8D1, 0x9A2):
            p.put(i, 0xD3)
        p.put(0xC4, 0x81)
        p.run(0x8A8D)
        expected = bytearray([0xD3] * (0x9A2 - 0x8D1))
        changes = {0x8E6: (1, 0, 9, 0x52, 9, 0), 0x8ED: (1, 0, 12, 0x62, 9, 0),
                   0x8F4: (1, 3, 17, 0x72, 9, 0), 0x952: (84, 49, 84, 49, 1, 10, 0),
                   0x962: (84, 1, 84, 1, 1, 0, 0), 0x972: (84,), 0x977: (84,),
                   0x97C: (1, 0, 0, 0, 0, 0)}
        for start, values in changes.items():
            offset = start - 0x8D1
            expected[offset:offset + len(values)] = bytes(values)
        self.assertEqual(span(p, 0x8D1, len(expected)), expected)
        self.assertEqual(p.writes[-3:], [(0x0608E6, 1), (0x0608ED, 1), (0x0608F4, 1)])
        self.assertEqual((p.byte(0xC4), ports(p, 0x2100, 0x437F)), (0x81, []))
        self.assertEqual((p.a, p.x, p.y, p.d, p.db, p.m, p.ix), (0x8D01, 0x92, 0x46, 0x1ED8, 6, 8, 8))
        self.assertEqual(p.p & (C | V | N | Z), C | V)

    def test_8a8d_interrupt_targets_original_rows_and_copies_the_same_80_bytes(self):
        for gate in (0, 1):
            p = self.interrupt_copy()
            p.put(0x4210, 0)
            p.run(0x87FC)
            p.run(0x8A30, stop={0x8A3A}, limit=12500)
            self.assertIn(0x8A5D, p.trace)
            self.assertIn(0xA151, p.trace)
            self.assertIn(0x8A8D, p.trace)
            p.put(0x1F75, gate)
            for i, tail in enumerate((0x8EC, 0x8F3, 0x8FA)):
                p.put(tail, 0xB0 + i)
            for i in range(4):
                p.put(0x973 + i, i + 1)
                p.put(0x978 + i, i + 5)
                p.put(0x992 + i, i + 9)
            p.put(0x9A1, 0x55)
            p.put(0x9A2, 0x66)
            p.run(0x7E2303, stop={0x7E2334})
            self.assertEqual(ports(p, 0x420C, 0x420C), [(0x420C, 0), (0x420C, 0x1C)])
            self.assertEqual((p.byte(0xC4), p.db, p.trace.count(0x7E2326)), (0x1C, 0, 80))
            for channel, mode, dest, address, bank in ((4, 0, 9, 0x52, 0xB0), (3, 0, 12, 0x62, 0xB1),
                                                       (2, 3, 17, 0x72, 0xB2)):
                base = 0x4300 + 16 * channel
                self.assertEqual(ports(p, base, base + 15), list(zip(
                    (base, base + 1, base + 2, base + 3, base + 4, base + 7), (mode, dest, address, 9, 0, bank))))
            self.assertEqual(span(p, 0x973, 4), bytes(range(9, 13) if gate else range(1, 5)))
            self.assertEqual(span(p, 0x978, 4), bytes(range(9, 13) if gate else range(5, 9)))
            self.assertEqual(span(p, 0x902, 80), span(p, 0x952, 80))
            self.assertEqual((p.byte(0x951), p.byte(0x952), p.byte(0x9A2)), (0x55, 84, 0x66))

    def test_8c80_inactive_slots_preserve_indices_and_restore_direct_page(self):
        for direct, flags in ((0, Z), (0x1234, 0), (0x8123, N)):
            p = self.probe(direct, x=0x89, y=0xA5, p=V)
            p.put(0x9D8, 0xCCBBAA, 3)
            p.put(0xA20, 0xFF)
            p.put(0xA40, 0xFF)
            p.run(0x8C80)
            self.assertNotIn(0x8CB9, p.trace)
            self.assertEqual(span(p, 0x9D8, 3), bytes([0xAA, 0xBB, 0xCC]))
            self.assertEqual((p.a, p.x, p.y, p.d, p.db, p.m, p.ix), (0xA58, 0x89, 0xA5, direct, 6, 8, 8))
            self.assertEqual(p.p & (C | V | Z | N), C | flags)

    def test_8c80_expiry_still_projects_the_old_integer_pair(self):
        for lane in (0, 1):
            base = 0xA18 + 32 * lane
            dest = 0x9D8 + 8 * lane
            p = self.probe(0x1ED8)
            p.put(base, 1)
            p.put(base + 1, lane)
            p.put(base + 2, 0xCAFEAB, 3)
            p.put(base + 5, 0x0123CD, 3)
            p.put(base + 8, 3)
            p.put(base + 0x0B, 0)
            p.put(base + 0x10, 0x40 + 32 * lane)
            p.put(base + 0x13, 1)
            for i in range(8):
                p.put(dest + i, 0x55)
            p.run(0x8C80, limit=1600)
            self.assertEqual((p.byte(base), p.byte(base + 8), p.byte(base + 0x13), p.x), (0, 3, 0, 8 * lane))
            self.assertEqual(span(p, dest, 8), bytes([0x55, 0xFE, 0xCA, 0x55, 0x55, 0x23, 0x01, 0x55]))
            p.put(dest + 1, 0xDEAD, 2)
            p.run(0x8C80)
            self.assertEqual(p.word(dest + 1), 0xDEAD)
            self.assertNotIn(0x8CB9, p.trace)

    def test_8c80_uninterrupted_opening_motion_and_palette_boundaries(self):
        p = self.probe()
        for i in range(16):
            p.put(0x340 + 2 * i, 0x7FFF, 2)
        p.put(0x360, 0x2111, 2)
        p.put(0x380, 0x4521, 2)
        p.put(0x8C1, 0xFF)  # The first snapshot must clear the high byte for both lanes.
        samples = []

        def resume(cpu):
            samples.append(tuple((cpu.byte(0xA18 + 32 * lane), cpu.word(0xB5 + 4 * lane),
                                  cpu.word(0xB7 + 4 * lane), cpu.word(0x340 + 32 * lane))
                                 for lane in (0, 1)))

        p.run(0x8BCC, stop={0x8BF4}, hooks={0x8832: resume}, limit=220000)
        self.assertEqual((len(samples), p.trace.count(0x8C80), p.trace.count(0x8DF8)), (150, 150, 150))
        self.assertEqual((p.trace.count(0x08E3B7), p.trace.count(0x08E3DE), p.byte(0xA1)), (1, 244, 244))
        self.assertEqual((p.trace.count(0x8D52), p.trace.count(0x8D8C), p.trace.count(0x8D96)), (168, 8, 66))
        for lane in (0, 1):
            states = [sample[lane] for sample in samples]
            self.assertEqual(next(i for i, state in enumerate(states, 1) if not state[0]), 142 + 8 * lane)
            self.assertEqual(states[:17 + lane * 8], [(1, 0xFFB1, 71, 0)] * (17 + lane * 8))
            self.assertEqual(states[141 + 8 * lane:], [(0, 0, 0, 0x7FFF)] * (9 - 8 * lane))
            for arc in range(4):
                start = 17 + lane * 8 + 34 * arc  # zero-based state-two tick
                self.assertEqual(states[start][1:3], (0xFFB1, 71))
                for t in range(1, 22):
                    x = -79 * 256 + t * 0x3CF
                    y = 71 * 256 - t * 0x67D + t * (t - 1) // 2 * 0x50
                    self.assertEqual(states[start + t][1:], (x >> 8 & 65535, y >> 8 & 65535,
                                                             min(31, 2 * (t - 1)) * 0x421))
                self.assertEqual(states[start + 22][1:], (0, 0, 0x7FFF))
                if arc < 3:
                    for t in range(11):
                        self.assertEqual(states[start + 23 + t][1:], (0, 0, (31 - 3 * t) * 0x421))
            base = 0xA18 + 32 * lane
            self.assertEqual((p.byte(base + 2), p.byte(base + 5), p.byte(base + 9)), (0xFB, 0x5F, 0x13))
            self.assertEqual((p.word(base + 3), p.word(base + 6), p.word(base + 10)), (0, 0, 0))
        self.assertEqual((p.word(0x380), p.word(0x8C0), p.d, p.db), (0x4521, 0x60, 0, 6))

    def test_8c80_palette_clamps_each_component_and_uses_the_same_snapshot(self):
        p = self.probe(0xA18)
        colors = [0, 0x8000, 0x9C1F, 0x3FE0, 0x7FFF, 0x0421, 0x4210, 0x0A45] * 2
        for i, color in enumerate(colors):
            p.put(0x340 + 2 * i, color, 2)
        p.a, p.y = 2, 32
        p.run(0x08E3B7)
        p.put(0xA1, 0xFF)
        for amount in (31, 5, 1, 0):
            p.a, p.y = amount, 32
            p.run(0x08E3DE, limit=1600)
            for i, color in enumerate(colors):
                expected = sum(max(0, ((color >> shift) & 31) - amount) << shift for shift in (0, 5, 10))
                self.assertEqual((p.word(0x340 + 2 * i), p.word(0x880 + 2 * i)), (expected, color))
        self.assertEqual((p.byte(0xA1), p.word(0x8C0), p.x, p.y, p.d), (3, 0x40, 0x60, 0x20, 0xA18))

    def test_8c80_extra_dispatch_words_and_zero_delay_underflow(self):
        for phase, target, after, count in ((1, 0x8D0A, 1, 0xFF), (5, 0x8D0A, 6, 0),
                                            (6, 0x8D11, 7, 1), (7, 0x8DB3, 3, 1)):
            p = self.probe(0xA18)
            p.put(0xA20, phase)
            p.put(0xA27, 0 if phase == 1 else 1)
            p.run(0x8CB9)
            self.assertIn(target, p.trace)
            self.assertEqual((p.byte(0xA20), p.byte(0xA27)), (after, count))

    def test_8c80_projection_reset_is_shared_but_the_two_callers_seed_different_lanes(self):
        for start, end, values in ((0x8B92, 0x8BB0, (0, 256, 0, 256, 0, 0)),
                                   (0x078074, 0x078088, (0, 0, 0, 0, 0, 0xFF80))):
            p = self.probe()
            for i in range(0x9D7, 0x9F1):
                p.put(i, 0xA9)
            p.run(start, stop={end})
            self.assertIn(0x8DBC, p.trace)
            self.assertEqual(0x8DB8 in p.trace, start == 0x078074)
            self.assertEqual(tuple(p.word(0x9D9 + 4 * i) for i in range(6)), values)
            self.assertEqual((p.byte(0x9D7), p.byte(0x9F0)), (0xA9, 0xA9))
            for i in range(6):
                self.assertEqual((p.byte(0x9D8 + i * 4), p.byte(0x9DB + i * 4)), (0, 0))

    def test_b740_two_pose_launches_and_effect_of_a_wrapping_upload_queue(self):
        actor = 0xD18
        for pose, source, cursor, drained in ((0, 0xCC80, 0, 7), (1, 0xD0E0, 0xC8, 0), (1, 0xD0E0, 0xD0, 1)):
            with self.subTest(pose=pose, cursor=cursor):
                p = self.interrupt_copy()
                p.run(0xCE41, limit=1400)
                p.d = actor
                p.put(0xC3, 0xB1)
                p.put(0x7F5E, 0)  # Available at every poll. The device result below is synthetic.
                p.put(actor + 0x31, 0xA4B1, 2)
                p.put(actor + 0x17, pose | 0x80)
                p.put(actor + 0x37, 0x0808, 2)
                p.put(actor + 0x3A, 0x0AD8, 2)
                p.put(0xA4, cursor)
                p.put(0x1F38, 0xFF)
                p.put(0x7FC03F, 0x5A)
                p.put(0x7FC4A0, 0xA5)
                for i in range(0x460):
                    p.put(0x6000 + i, i ^ (i >> 8))
                p.run(0x04B740, limit=2000)
                self.assertEqual([pc for pc in p.trace if 0x7E2680 <= pc <= 0x7E2692], [0x7E2689, 0x7E2680])
                self.assertEqual(ports(p, 0x4200, 0x4200), [(0x4200, 1), (0x4200, 0xB1)] * 2)
                self.assertEqual(ports(p, 0x7F40, 0x7F4F),
                                 [(0x7F42, 0x28), (0x7F43, 0x60), (0x7F44, 4),
                                  (0x7F40, source & 255), (0x7F41, source >> 8), (0x7F45, 0), (0x7F46, 0x66),
                                  (0x7F47, 0), (0x7F4D, 11), (0x7F4E, 0), (0x7F48, 1), (0x7F4F, 0)])
                self.assertEqual(p.byte(actor + 0x17), pose)
                self.assertEqual(p.trace.count(0x08E3B0), 0x460)
                self.assertEqual(span(p, 0x7FC040, 0x460), span(p, 0x6000, 0x460))
                self.assertEqual((p.byte(0x7FC03F), p.byte(0x7FC4A0)), (0x5A, 0xA5))
                after = (cursor + 56) & 255
                self.assertEqual((p.byte(0xA4), p.byte(0x1F38), p.word(0x10)), (after, 34, 0xC4A0))
                self.assertEqual((p.d, p.db, p.m, p.ix, p.x, p.y, p.a), (actor, 6, 8, 8, 32, after, 0xC400 | after))
                self.assertEqual(p.p & (C | N | Z | V), Z | (C if cursor == 0xC8 else 0))
                for i in range(7):
                    addr = 0x500 + ((cursor + 8 * i) & 255)
                    self.assertEqual((p.byte(addr), p.word(addr + 1), p.word(addr + 3),
                                      p.word(addr + 5), p.byte(addr + 7)),
                                     (0x80, 0x7000 + 256 * i, 160, 0xC040 + 160 * i, 127))
                p.d = 0
                p.run(0x7E2239, stop={0x7E227F})
                self.assertEqual(ports(p, 0x420B, 0x420B), [(0x420B, 1)] * drained)
                self.assertEqual((p.byte(0xA4), p.byte(0x1F38)), (0, 0 if drained else 34))
                if drained:
                    self.assertEqual(ports(p, 0x2116, 0x2117)[-2:], [(0x2116, 0), (0x2117, 0x76)])

    def test_b740_transform_register_order_and_call_arguments(self):
        p = self.probe(0xD18)
        p.put(0xD18 + 0x37, 0xFFFF, 2)
        p.put(0xD18 + 0x3A, 0x8081, 2)
        checkpoints = []

        def observe(cpu):
            checkpoints.append((cpu.trace[-1], cpu.a & 255, cpu.x, cpu.y))
            registers = dict(ports(cpu, 0x7F80, 0x7F91))
            self.assertEqual([sum(registers[a + i] << (8 * i) for i in range(3))
                              for a in range(0x7F80, 0x7F92, 3)], [20, 28, 65535, 40, 56, 0x8081])

        p.run(0x04B740, hooks={address: observe for address in (0x08CA5C, 0x7E2680, 0x08E39B, 0x08E303)})
        self.assertEqual([address for address, _ in ports(p, 0x7F80, 0x7F91)],
                         [0x7F80 + v for v in (0, 1, 3, 4, 6, 7, 15, 16, 9, 10, 12, 13, 2, 5, 8, 11, 14, 17)])
        self.assertEqual([entry[0] for entry in checkpoints], [0x04B778, 0x04B782, 0x04B788, 0x04B78E])
        self.assertEqual(checkpoints[1][1:], (11, 1, 0))
        self.assertEqual((checkpoints[2][1], checkpoints[3][2]), (11, 32))

    def test_b740_introduction_dispatch_and_command_gate(self):
        for gate in (0, 1):
            p = self.probe(0xD18)
            p.put(0x1F39, gate)
            calls = []
            p.run(0x04AB95, stop={0x04B740},
                  hooks={address: lambda cpu: calls.append((cpu.trace[-1], cpu.a & 255))
                         for address in (0x00DA22, 0x08DCDD, 0x00849D, 0x008457, 0x00851E)})
            self.assertEqual((0x04ABDD, 0x27) in calls, bool(gate))
            self.assertEqual(calls[-1], (0x04ABE9, 0x70))

    def test_b740_arrival_includes_unit_scale_then_skips_the_next_upload(self):
        actor = 0xD18
        p = self.probe(actor)
        p.run(0x04ABA8, stop={0x04B740},
              hooks={address: lambda cpu: None for address in (0x00DA22, 0x08DCDD, 0x00849D, 0x00851E)})
        self.assertEqual((p.pc, p.byte(actor + 2), p.word(actor + 0x31), p.byte(actor + 0x17)),
                         (0x04B740, 2, 0xA4B1, 0x80))
        self.assertIn(0x04ABED, p.trace)
        for n in range(32):
            self.assertEqual((p.word(actor + 0x37), p.word(actor + 0x3A)), (0x808 - 60 * n, 0xAD8 - 84 * n))
            if n < 31:
                p.run(0x04ABF0, stop={0x04B740, 0x04AC0B})
                self.assertEqual((p.pc, 0x04AC08 in p.trace), (0x04B740, True) if n < 30 else (0x04AC0B, False))
        p.run(0x04AC0B, stop={0x04AC3E})
        self.assertEqual((p.byte(actor + 2), p.byte(actor + 0x16), p.byte(actor + 0x10)), (4, 0x3F, 60))

    def test_b740_teleport_sample_order_contact_priority_and_retry(self):
        actor, tail = 0x0D18, 0x0D58
        for lost, contact, retry in ((0, 12, 0), (1, 8, 1)):
            p = self.probe(actor)
            p.put(actor + 2, 0x12)
            p.put(actor + 0x0C, tail, 2)
            p.put(actor + 0x34, 30)
            p.put(0x1F55, lost)
            p.put(0x1E5D, 256, 2)
            p.put(0x1E60, 512, 2)
            samples, commands = [], []
            draws = [2, 0, retry]

            def sample(cpu):
                samples.append((cpu.word(actor + 0x37), cpu.word(actor + 0x3A)))

            def draw(cpu):
                cpu.a = draws.pop(0)

            hooks = {0x04B740: sample, 0x08CB42: draw, 0x00851E: lambda cpu: commands.append(cpu.a & 255)}
            p.run(0x04B0C8, hooks=hooks)
            self.assertEqual((p.byte(actor + 3), p.byte(actor + 0x17), p.byte(actor + 0x34)), (2, 0x80 | lost, 29))
            self.assertEqual((p.byte(actor + 0x36), p.byte(tail + 0x2C)), (64, 64))
            for _ in range(29):
                p.run(0x04B0C8, hooks=hooks)
            self.assertEqual((samples, commands, p.byte(actor + 3)), ([(256, 256)], [0x71], 4))
            for _ in range(60):
                p.run(0x04B0C8, hooks=hooks)
            self.assertEqual(samples[1:], [(256 + n * 30, 256 + n * 42) for n in range(60)])
            self.assertEqual((p.word(actor + 0x37), p.word(actor + 0x3A), p.byte(actor + 3)), (0x808, 0xAD8, 6))
            self.assertEqual((p.word(actor + 5), p.word(actor + 8)), (384, 624))
            self.assertEqual((p.word(actor + 0x1A), p.word(actor + 0x1C)), (0xFC00, 0x0400))
            p.run(0x04B0C8, hooks=hooks)
            self.assertEqual((p.word(actor + 5), p.word(actor + 8)), (380, 620))
            p.put(actor + 0x2B, contact)
            p.run(0x04B0C8, hooks=hooks)
            self.assertEqual((p.byte(actor + 3), p.byte(actor + 0x33), commands),
                             (8, 0 if contact & 4 else 128, [0x71, 0x70]))
            for n in range(1, 31):
                p.run(0x04B0C8, stop={0x04B740}, hooks=hooks)
                self.assertIn(0x04B1CB, p.trace)
                self.assertEqual((p.word(actor + 0x37), p.word(actor + 0x3A)), (0x808 - 60 * n, 0xAD8 - 84 * n))
            self.assertEqual(draws, [retry])
            p.run(0x04B0C8, hooks=hooks)
            self.assertEqual(draws, [])
            self.assertEqual((p.byte(actor + 2), p.byte(actor + 3), p.byte(actor + 0x34), p.byte(actor + 0x2C)),
                             (0, 0, 0, 1) if retry else (0x12, 0, 1, 0))
            self.assertEqual((p.byte(actor + 0x36), p.byte(tail + 0x2C)), (0, 0) if retry else (64, 64))


if __name__ == "__main__":
    unittest.main()
