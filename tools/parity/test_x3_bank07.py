"""X3 USA bank $07 call-site and dependency checks.

These probes execute the pinned CPU instructions on synthetic slot and display
state. Audio requests are intercepted at the CPU boundary. No media is rendered.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3Bank07Tests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    @staticmethod
    def fill(p, start, end, stride):
        for slot in range(start, end, stride):
            p.put(slot + 1, 1)

    def test_opening_vram_counter_underflow_then_dma_to_wram(self):
        p = self.probe(p=C | V)
        p.run(0x008997, stop=(0x00899F,), limit=12000)
        self.assertEqual(p.trace.count(0x07833F), 20 * 28)
        self.assertEqual(p.trace.count(0x078357), 32 + 11 * 256)
        ports = [(a & 0xFFFF, v) for a, v in p.writes if a >= 0x062000]
        self.assertEqual(ports[:3], [(0x2115, 128), (0x2116, 0), (0x2117, 120)])
        data = ports[3:3 + 3488 * 2]
        self.assertTrue(all(a == 0x2118 + (i & 1) for i, (a, _) in enumerate(data)))
        words = [lo | hi << 8 for (_, lo), (_, hi) in zip(data[::2], data[1::2])]
        for row in range(20):
            first = 0x2002 + 32 * row
            self.assertEqual(words[32 * row:32 * row + 32], [0, 0, *range(first, first + 28), 0, 0])
        self.assertTrue(all(value == 0 for value in words[640:]))
        self.assertEqual(ports[3 + 3488 * 2:], [
            (0x2181, 0), (0x2182, 0xB0), (0x2183, 0),
            (0x4310, 8), (0x4311, 0x80), (0x4312, 0x9D), (0x4313, 0x83),
            (0x4314, 7), (0x4315, 0), (0x4316, 0x28), (0x420B, 2)])
        self.assertEqual((p.byte(0x07839D), p.a, p.x, p.y, p.m, p.ix), (0, 0x2202, 0, 0, 8, 8))

    def test_opening_and_scene_workers_return_distinct_registers_and_flags(self):
        for entry, a, x, y, flags in [
                (0x078325, 0x2282, 0, 0, Z), (0x078367, 0x4202, 6, 5, C | V),
                (0x07829B, 0x4280, 6, 5, C | V | N), (0x0782DA, 54, 0, 216, Z),
                (0x07FDD6, 0xFFFF, 0x79, 0xAB, C | V)]:
            p = self.probe(a=0x4299, x=6, y=5, p=C | V | N | Z)
            p.put(0x0A5B, 128)
            p.run(entry, limit=15000)
            self.assertEqual((p.a, p.x, p.y, p.p & (C | N | Z | V)), (a, x, y, flags))
            self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, 0, 6))

    def test_opening_cx4_emits_sparse_vertices_reverse_endpoint_words_and_three_byte_fields(self):
        p = self.probe()
        p.run(0x00D8BF, limit=1400)
        p.put(0x7F5E, 0)
        p.run(0x078000, stop=(0x0780CC,), hooks={0x008879: lambda q: None})
        p.run(0x0780CC, stop=(0x0780E4,), limit=1500)
        self.assertIn(0x7E26B2, p.trace)
        self.assertEqual((p.m, p.ix, p.d, p.db, p.word(0)), (8, 8, 0, 6, 0))
        vertices = [(a - 0x066000, v) for a, v in p.writes if 0x066000 <= a < 0x066240]
        self.assertEqual(len(vertices), 36 * 12)
        for index in range(36):
            at = 16 * index
            row = dict(vertices[12 * index:12 * index + 12])
            self.assertEqual(set(row), {at + 4 * axis + i for axis in range(3) for i in range(3)})
            for axis in range(3):
                self.assertEqual(row[at + axis * 4], 0)
                lo = at + axis * 4 + 1
                self.assertEqual(row[lo] | row[lo + 1] << 8, p.word(0x06B122 + index * 6 + axis * 2))
        links = [(a - 0x066B00, v) for a, v in p.writes if 0x066B00 <= a < 0x066B6E]
        self.assertEqual([a for a, _ in links], [j for i in range(108, -1, -2) for j in (i, i + 1)])
        self.assertTrue(all(p.byte(0x06B1FA + a) == v for a, v in links))
        self.assertEqual((p.word(0x06B1FA), max(v for a, v in links if a >= 2)), (54, 35))
        self.assertEqual([v for a, v in p.writes if 0x067F80 <= a <= 0x067F8E],
                         [36, 0, 0, 32, 0, 0, 0, 0, 0, 0, 0x90, 0, 0, 0, 0])
        self.assertEqual(p.writes[-3:], [(0x7F4D, 5), (0x7F4E, 0), (0x7F4F, 0)])
        self.assertLess(p.writes.index((0x06420B, 2)), p.writes.index((0x066000, 0)))
        for i, value in enumerate((0x82, 0x73, 0x64, 0x55)):
            p.put(0x0A58 + i, value)
        p.run(0x07829B)
        self.assertEqual([v for _, v in p.writes],
                         [36, 0, 0, 0x82, 0, 0, 0x73, 0, 0, 0x64, 0x90, 0, 0x55, 0, 0])

    def opening_lines(self, x, y, first_length=1, dx=0, dy=0):
        p = self.probe()
        p.run(0x07809D, stop=(0x0780A9,))
        # Synthetic CX4 return records. No transformation or DMA is emulated.
        for vertex in range(36):
            p.put(0x6001 + vertex * 16, x, 2)
            p.put(0x6005 + vertex * 16, y, 2)
        for line in range(54):
            p.put(0x6600 + line * 8, 0xB700 | (first_length if line == 0 else 1), 2)
            p.put(0x6602 + line * 8, dx, 2)
            p.put(0x6605 + line * 8, dy, 2)
        return p

    def test_opening_step_is_byte_count_and_two_overlapping_fixed_point_words(self):
        p = self.opening_lines(0xA508, 0x5108, 2, 0x0180, 0xFF80)
        p.run(0x07839E, limit=6000)
        self.assertEqual((p.trace.count(0x0783B5), p.trace.count(0x078404)), (54, 55))
        self.assertEqual((p.byte(0x7EB202), p.byte(0x7EB1C2)), (0x80, 0x40))
        self.assertEqual((p.word(0x11), p.word(0x15)), (0x0980, 0x0780))
        self.assertEqual((p.byte(0x13), p.byte(0x17)), (0xA5, 0x51))
        self.assertEqual((p.d, p.db, p.m, p.ix, p.x, p.y, p.word(0x0C)), (0, 6, 8, 8, 2, 176, 0))
        p = self.opening_lines(8, 8, 0, 256)
        p.run(0x07839E, limit=16000)
        self.assertEqual(p.trace.count(0x078404), 256 + 53)
        self.assertEqual(p.trace.count(0x07846C), 33)

    def test_opening_cache_zero_key_and_last_plane_write_outside_dma_span(self):
        for x, y, last in [(0, 0, 0x7EB000), (255, 159, 0x7ED7FE), (255, 160, 0x7ED83E),
                           (255, 255, 0x7EEFFE)]:
            p = self.opening_lines(x, y)
            p.put(last, 0x20)
            p.put(0x20, 0x04)
            p.run(0x07839E, limit=5000)
            self.assertEqual(p.trace.count(0x07846C), int(bool(x or y)))
            self.assertEqual(p.byte(last), 0x21 if x else 0x84)
            self.assertEqual(p.byte(last + 1), 0)
        p = self.opening_lines(0, 0, 2, 0x0800)
        p.run(0x07839E, limit=5000)
        self.assertEqual(p.trace.count(0x07846C), 2)
        self.assertEqual([a for a, _ in p.writes if a >= 0x7EB000],
                         [base + j * 64 for base in (0x7EB002, 0x7EB000) for j in range(8)])

    def defeat_body(self, actor, free=6):
        p = self.probe(d=0x0D18, p=C | V)
        p.put(p.d, 1)
        p.put(p.d + 10, actor)
        p.put(p.d + 5, 128, 2)
        p.put(p.d + 8, 128, 2)
        p.put(p.d + 0x11, 0x24)
        p.put(p.d + 0x12, 6)
        p.put(p.d + 0x16, 0x24 if actor == 14 else 0x14)
        p.put(0x09D6, 0x1273, 2)
        self.fill(p, 0x1818 + 32 * free, 0x1D18, 32)
        return p

    def test_carry_arm_retirement_orders_one_center_and_five_fixed_fragments(self):
        for free in range(7):
            p = self.defeat_body(10, free)
            calls = []
            p.run(0x07A288, limit=4400, hooks={0x018000: lambda q: calls.append((q.trace[-1], q.a & 255))})
            self.assertEqual(calls, [(0x04D6E3, 35), (0x07A283, 35)])
            self.assertEqual((p.byte(p.d + 2), p.m, p.ix, p.word(0x09D6)), (1, 8, 8, 0x37AA))
            self.assertEqual((p.trace.count(0x02D859), p.trace.count(0x02D9C0)), (6, 5))
            self.assertEqual([p.word(0x1822 + i * 32) for i in range(free)],
                             [0x502, 0x32B, 0x32B, 0x42B, 0x42B, 0x42B][:free])
            for i in range(1, free):
                self.assertEqual(p.word(0x1829 + i * 32), 0x0624)
            p.run(0x07A288)
            self.assertEqual(p.byte(p.d + 2), 2)
            p.run(0x07A288)
            self.assertEqual(p.word(p.d), 0)
            p.run(0x00DB07, limit=1800)
            self.assertEqual(p.trace.count(0x04BE35), 2 * max(0, free - 1))
            self.assertEqual([p.byte(0x182F + 32 * i) & 127 for i in range(1, free)], [17, 17, 18, 18, 18][:max(0, free - 1)])
        for role, parameter in ((0, 2), (1, 0)):
            p = self.defeat_body(10)
            p.put(p.d + 2, role)
            p.put(p.d + 11, parameter)
            p.run(0x07A288)
            self.assertEqual(p.byte(p.d + 2), role + 1)
            self.assertNotIn(0x07A275, p.trace)
            self.assertNotIn(0x07A22D, p.trace)

    def test_carry_arm_attachment_two_offset_bursts_precede_the_fragment_requests(self):
        for free in range(7):
            p = self.defeat_body(10, free)
            p.put(p.d + 11, 2)
            p.put(p.d + 26, 0x0D58, 2)
            p.put(0x0D58 + 53, 0x30)
            calls = []
            p.run(0x07A17E, limit=4600, hooks={0x018000: lambda q: calls.append((q.trace[-1], q.a & 255))})
            self.assertEqual(calls, [(0x02DF10, 35)] * 2)
            self.assertEqual((p.byte(0x0D58 + 53), p.byte(p.d + 3)), (0x70, 6))
            self.assertEqual((p.m, p.ix, p.word(0x09D6)), (8, 16, 0x1273))
            self.assertEqual(p.trace.count(0x02D9C0), 4)
            expected = [(0x502, 112, 143), (0x502, 144, 144)] + [(0x62B, 128, 128)] * 4
            for i, values in enumerate(expected[:free]):
                slot = 0x1818 + 32 * i
                self.assertEqual(tuple(p.word(slot + k) for k in (10, 5, 8)), values)
            p.run(0x00DB07, limit=1800)
            self.assertEqual(p.trace.count(0x04BE35), 2 * max(0, free - 2))
            self.assertTrue(all(p.byte(0x182F + 32 * i) == 0x94 for i in range(2, free)))

    def test_fragment_helpers_restore_carry_despite_incomplete_bursts(self):
        for entry, width in [(0x07A22D, 8), (0x07A254, 16), (0x07AFBA, 8)]:
            for status in (0, N | Z | C | V):
                for full in (False, True):
                    p = self.probe(d=0x0D18, ix=width, p=status)
                    p.put(p.d + 10, 14 if entry == 0x07AFBA else 10)
                    if full:
                        self.fill(p, 0x1818, 0x1D18, 32)
                    saved = p.p
                    p.run(entry, limit=4300)
                    self.assertEqual((p.p, p.d, p.db, p.ix), (saved, 0x0D18, 6, width))
                    self.assertEqual(p.byte(0x1818), int(not full))

    def test_carry_arm_and_wall_cancer_pickup_boundaries_and_rejected_item(self):
        for actor, entry in ((10, 0x07A275), (14, 0x07AFE1)):
            for roll in (189, 190, 222, 223, 231, 232, 255):
                for full in (False, True):
                    p = self.defeat_body(actor, 1)
                    # These seeds have high byte zero. The high byte of their
                    # triple is two, making the first draw equal to roll.
                    p.put(0x09D6, roll - 2, 2)
                    if full:
                        self.fill(p, 0x1518, 0x1818, 48)
                    hooks = {0x018000: lambda q: None, 0x01802B: lambda q: None}
                    p.run(entry, hooks=hooks)
                    expected = 0
                    if not full and roll >= 190:
                        if actor == 10:
                            expected = 0x0202 if roll < 232 else 0x0002
                        else:
                            expected = 0x0202 if roll < 223 else 0x0101
                    self.assertEqual((p.word(0x1522), p.byte(0x1518)), (expected, int(bool(expected))))
                    self.assertEqual((p.word(0x1822), p.byte(0x09D6)), (0x0502, roll))
                    self.assertIn(0x04D6E0, p.trace)

    def test_wall_cancer_draws_four_orientations_even_if_center_fills_pool(self):
        for free in range(6):
            p = self.defeat_body(14, free)
            p.put(p.d + 12, 0x8220, 2)
            p.put(0x7E8220, 0xEAA5, 2)
            commands = []
            hooks = {a: lambda q: commands.append((q.trace[-1], q.a & 255)) for a in (0x018000, 0x01802B)}
            p.run(0x07AD6F, hooks=hooks, limit=4100)
            self.assertEqual(commands, [(0x04D6E3, 35), (0x07AFF1, 35)])
            self.assertEqual((p.byte(p.d + 2), p.trace.count(0x04BE35), p.word(0x09D6)), (2, 5, 0x829A))
            self.assertEqual([p.word(0x1822 + i * 32) for i in range(free)],
                             [0x502, 0x92B, 0xD2B, 0x102B, 0xC2B][:free])
            for i in range(1, free):
                self.assertEqual(p.byte(0x1829 + 32 * i), [0, 0x64, 0x64, 0x24, 0xA4][i])
            p.run(0x07AD6F)
            self.assertEqual((p.word(p.d), p.word(0x7E8220)), (0, 0xEA00))
            self.assertNotIn(0x04BE35, p.trace)
            p.run(0x00DB07, limit=1800)
            self.assertEqual(p.trace.count(0x04BE35), 2 * max(0, free - 1))
            self.assertEqual([p.byte(0x182F + 32 * i) & 127 for i in range(1, free)],
                             [18, 22, 25, 21][:max(0, free - 1)])

    def test_wild_tank_emergence_uses_ordered_offset_prefix_and_new_integer_y(self):
        for clock in (0, 1, 7, 8, 15, 16, 24):
            offsets = {0: [0, 8, -8], 8: [12, 5, -5, -12]}.get(clock & 15, [])
            for free in (0, 2, 4):
                p = self.probe(d=0x0D18)
                self.fill(p, 0x1818 + free * 32, 0x1D18, 32)
                p.put(0x09CC, clock)
                p.put(p.d + 5, 3, 2)
                p.put(p.d + 8, 128, 2)
                p.put(p.d + 17, 64)
                p.put(p.d + 28, 256, 2)
                p.put(p.d + 52, 2)
                p.run(0x07D164, limit=2900)
                self.assertEqual((p.word(p.d + 8), p.byte(p.d + 52)), (127, 1))
                self.assertEqual(p.trace.count(0x07D312), len(offsets))
                for i, dx in enumerate(offsets[:free]):
                    slot = 0x1818 + 32 * i
                    self.assertEqual([p.word(slot + k) for k in (0, 2, 5, 8, 20, 26, 28)],
                                     [0x0101, 16, (3 + dx) & 65535, 139, 0xA98E, 0, 80])
                self.assertEqual((p.d, p.db, p.m, p.ix), (0x0D18, 6, 8, 8))

    def test_wild_tank_dust_precedes_motion_threshold_and_is_skipped_on_turn(self):
        for direction in (-1, 1):
            for floor in (0, 1, 2, 3, 0x83):
                p = self.probe(d=0x0D18)
                p.put(p.d + 5, 128, 2)
                p.put(p.d + 8, 128, 2)
                p.put(p.d + 17, 64 if direction > 0 else 0)
                p.put(p.d + 26, direction * 512 & 65535, 2)
                p.put(p.d + 0x34, 70)
                p.put(0x09C2, 0x7ED000, 3)
                p.put(0x7E2920 + (128 + direction * 20) // 16 * 2, 1, 2)
                p.put(0x7ED001, floor)
                for i in range(69):
                    p.put(0x09CC, (i - 69) & 255)
                    p.run(0x07D28B)
                    self.assertEqual(0x07D312 in p.trace, (i - 69) % 16 == 0)
                    self.assertEqual(p.word(p.d + 5), 128)
                    self.assertNotIn(0x04BE4F, p.trace)
                self.assertEqual([p.word(0x181D + 32 * i) for i in range(4)], [128 - direction * 16] * 4)
                p.put(0x09CC, 0)
                p.run(0x07D28B)
                moving = (floor & 127) == 3
                self.assertEqual(p.trace.count(0x04BE4F), 2)
                self.assertEqual(0x07D312 in p.trace, moving)
                self.assertEqual(p.byte(p.d + 0x34), 1 if moving else 60)
                self.assertEqual(p.word(0x189D), 128 - direction * 14 if moving else 0)

    def test_wild_tank_reused_fractions_and_rise_end_after_24_regular_dispatches(self):
        p = self.probe(d=0x0D18)
        p.put(p.d + 5, 128, 2)
        p.put(p.d + 8, 128, 2)
        p.put(0x181C, 0x80)
        p.put(0x181F, 0x20)
        p.run(0x07D312)
        for visit in range(1, 26):
            p.run(0x00DB07)
            self.assertEqual(p.word(0x1818), 0x0101 if visit < 25 else 0)
            self.assertEqual(p.word(0x181C), 144 * 256 + 128)
            self.assertEqual(p.word(0x181F), 140 * 256 + 32 - min(24, visit) * 80)
            self.assertEqual(0x02D636 in p.trace, visit < 25)

    def test_terrain_all_receiver_lists_latch_delay_and_full_pool_requests(self):
        # Drive each row through initialization, then enter the destruction
        # phase directly. Row 16 has no placed entrance or persistent mask.
        parameters = [138, 138, 128, 138, 156, 156, 186, 186] + [128] * 9 + [0, 0, 186, 186, 128, 128, 128]
        counts = {0: 4, 128: 4, 138: 8, 156: 14, 186: 6}
        actors = [19] * 8 + [18] * 9 + [26, 26, 19, 26, 19, 26, 26]
        # Effective reads in the CPU runner only. The oracle also inspects
        # memory outside the runner and must not contribute to this set.
        reads = {0x07B9FC: (0, 16), 0x07BA01: (2, 16), 0x07BA06: (4, 16),
                 0x07BAD4: (6, 16), 0x07BADD: (8, 16), 0x07BAED: (10, 8),
                 0x07BA16: (11, 8), 0x07BA7D: (12, 16), 0x07BA0B: (14, 16)}
        for row, (parameter, actor) in enumerate(zip(parameters, actors)):
            p = self.probe(d=0x0D18)
            p.put(p.d, 1)
            p.put(p.d + 10, actor)
            p.put(p.d + 11, row)
            addr = 0x06BE51 + row * 16
            data, fields = p._data, set()

            def inspect(name, mode, arg, pc):
                if pc in reads:
                    offset, width = reads[pc]
                    operation = "ADC" if offset in (6, 8) else "LDA"
                    self.assertEqual((name, mode, p.m, p.ix, p.db), (operation, "wx", width, 16, 6))
                    self.assertEqual((p.x, p._effective(mode, arg)), (addr & 65535, addr + offset))
                    fields.update(range(offset, offset + width // 8))
                return data(name, mode, arg, pc)

            p._data = inspect
            p.run(0x07B9C5)
            self.assertEqual((p.byte(p.d + 1), p.byte(p.d + 56)), (2, parameter))
            origin = (p.word(p.d + 5), p.word(p.d + 8))
            mask = p.word(addr + 12)
            commands, patches = [], []
            hooks = {0x018000: lambda q: commands.append((q.trace[-1], q.a & 255, q.word(0), q.word(2))),
                     0x02C411: lambda q: patches.append((q.a & 255, q.word(44), q.word(46)))}
            self.fill(p, 0x1858, 0x1D18, 32)
            p.put(p.d + 1, 4)
            p.put(p.d + 128, 1)
            p.put(0x1FE0, 0x8000, 2)
            p.run(0x07B9C5, hooks=hooks, limit=15000)
            self.assertEqual((p.word(0x1FE0), p.byte(p.d + 54), p.byte(0x1E8A)), (mask | 0x8000, 4, 30))
            self.assertEqual(len(commands), counts[parameter])
            self.assertEqual(p.trace.count(0x07BAB4), counts[parameter] + 1)
            for i, (site, command, x, y) in enumerate(commands):
                offset = 0x06BE09 + (parameter & 127) + 2 * i
                dx, dy = (v - 256 if v >= 128 else v for v in (p.byte(offset), p.byte(offset + 1)))
                self.assertEqual((site, command, x, y),
                                 (0x02DF10, 35, (origin[0] + dx) & 65535, (origin[1] + dy) & 65535))
                if i < 2:
                    slot = 0x1818 + i * 32
                    self.assertEqual((p.word(slot + 10), p.byte(slot + 22), p.word(slot + 5), p.word(slot + 8)),
                                     (0x502, 8, x, y))
            for remaining in (3, 2, 1, 0):
                self.assertEqual(patches, [])
                p.run(0x07B9C5, hooks=hooks)
                self.assertEqual(p.byte(p.d + 54), remaining)
                self.assertEqual(0x07BAF7 in p.trace, remaining == 0)
            expected = (p.byte(addr + 10), (origin[0] + p.word(addr + 6)) & 65535,
                        (origin[1] + p.word(addr + 8)) & 65535)
            self.assertEqual(patches, [expected] if row != 16 else [])
            skipped = set(range(6, 11)) if row == 16 else set()
            self.assertEqual(fields, set(range(16)) - skipped)
            self.assertEqual((p.word(p.d), p.m, p.ix, p.db), (0, 8, 16, 6))
            self.assertNotIn(0x04BE35, p.trace)
            self.assertEqual(len(commands), counts[parameter])

    def test_terrain_fragment_gate_reads_d_plus_128_even_in_weapon_records(self):
        # Deliberately vary headers outside the ordinary zero/one pattern.
        for d, header in ((0x0D18, 0x0D98), (0x1058, 0x10D8), (0x1098, 0x1118)):
            for actor, parameter in ((18, 128), (19, 138), (19, 156), (26, 186), (26, 0)):
                for other in (0, 1, 2, 4, 128):
                    p = self.probe(d=d, ix=16, p=C)
                    p.put(d + 10, actor)
                    p.put(d + 18, 12)
                    p.put(d + 56, parameter)
                    p.put(header, other)
                    p.put(0x09D6, 0x1273, 2)
                    self.fill(p, 0x1858, 0x1D18, 32)
                    p.run(0x07BAF7, limit=4200)
                    enabled = bool(parameter & other)
                    self.assertEqual((p.trace.count(0x04BE35), p.byte(d + 18), p.ix), (4 * enabled, 12, 16))
                    if enabled:
                        self.assertEqual([v for a, v in p.writes if a == d + 18], [6, 12])
                        self.assertEqual(p.trace.count(0x02D859), 0 if actor == 26 else 4)
                    else:
                        self.assertEqual((p.p & (C | Z | N | V), p.word(0x09D6)),
                                         (C | Z | (other & (N | V)), 0x1273))
                    for i in range(2):
                        slot = 0x1818 + i * 32
                        expected = (43, actor - 18 + i, 6) if enabled and actor != 26 else (0, 0, 0)
                        self.assertEqual((p.byte(slot + 10), p.byte(slot + 11), p.byte(slot + 18)), expected)

    def test_latched_terrain_reapplies_patch_after_retained_count_without_burst(self):
        for retained in (0, 1, 3):
            p = self.probe(d=0x0D18)
            p.put(p.d, 1)
            p.put(p.d + 10, 19)
            p.put(p.d + 54, retained)
            p.put(0x1FE0, 1)
            patches = []
            hooks = {0x02C411: lambda q: patches.append((q.a & 255, q.word(44), q.word(46)))}
            p.run(0x07B9C5, hooks=hooks)
            self.assertEqual((p.word(p.d), p.byte(p.d + 2), p.byte(p.d + 54)), (0x0401, 1, retained))
            self.assertEqual(patches, [(0, 3648, 1200)])
            for i in range(retained or 256):
                self.assertEqual(p.word(p.d), 0x0401)
                p.run(0x07B9C5, hooks=hooks)
                self.assertNotIn(0x07BAAA, p.trace)
                self.assertEqual(p.byte(p.d + 54), (retained - i - 1) & 255)
            self.assertEqual((p.word(p.d), patches), (0, [(0, 3648, 1200)] * 2))

    def display_probe(self):
        p = Probe(self.image, db=0)
        p.run(0x008016, stop=(0x008047,), limit=6000)
        p.db = 6
        return p

    def check_channels(self, p, channels):
        p.d = p.db = 0
        p.run(0x7E2156)
        expected = [(0x4300 + 16 * channel + k, v) for channel, settings in channels
                    for k, v in zip((0, 1, 2, 3, 4, 7), settings)]
        self.assertEqual([w for w in p.writes if 0x4300 <= w[0] < 0x4380], expected)
        mask = sum(1 << channel for channel, _ in channels)
        self.assertEqual(p.byte(0xC4), mask)
        p.run(0x7E2314, stop=(0x7E232B,))
        self.assertEqual(p.writes, [(0x420C, mask)] + [(0x0902 + i, p.byte(0x0952 + i)) for i in range(80)])

    def test_carry_arm_scroll_threshold_stages_two_distinct_hdma_channels(self):
        for left in (0x13FF, 0x1400, 0xFFFF):
            p = self.display_probe()
            p.d = 0x0D18
            p.put(p.d + 2, 2)
            p.put(p.d + 52, 0x0560, 2)
            p.put(0x1E5D, left, 2)
            p.put(0x1E60, 0x0500, 2)
            p.put(0x0902, 0x55)
            p.run(0x07B0CC)
            self.assertEqual((p.byte(0x0902), p.word(0x0973), p.word(0x0976)), (0x55, 0x560, 0x500))
            self.assertEqual([p.byte(0x0952 + i) for i in range(7)], [110, 0, 255, 1, 255, 0, 0])
            self.assertEqual((p.d, p.db, p.m, p.ix), (0x0D18, 6, 8, 8))
            if left < 0x1400:
                self.assertNotIn(0x07B2EE, p.trace)
                self.assertEqual((p.byte(p.d + 2), p.byte(p.d + 54), p.byte(0x08D1), p.byte(0x08D8)), (2, 0, 0, 0))
                continue
            self.assertIn((0x06212E, 1), p.writes)
            self.assertEqual((p.byte(0x1FA9), p.byte(0xC5), p.byte(p.d + 2), p.byte(p.d + 54)), (1, 2, 4, 120))
            self.assertEqual([p.trace.count(a) for a in (0x07B307, 0x07B313, 0x07B31F)], [7, 7, 7])
            p.d = 0
            p.run(0x7E20FA, stop=(0x7E2156,))
            self.assertIn((0x062123, 2), p.writes)
            self.check_channels(p, [(7, [1, 0x26, 2, 9, 0, 0]), (6, [2, 0x0E, 34, 9, 0, 0])])
            self.assertEqual([p.byte(0x0922 + i) for i in range(7)], [104, 96, 5, 1, 0, 5, 0])

    def test_carry_arm_refreshes_window_each_lowering_update_without_reinstalling_channels(self):
        p = self.probe(d=0x0D18)
        p.put(p.d + 2, 8)
        p.put(p.d + 52, 0x0560, 2)
        p.put(p.d + 58, 0x0D58, 2)
        p.put(0x1E60, 0x0500, 2)
        for i in range(1, 97):
            p.run(0x07B127)
            self.assertNotIn(0x07B2EE, p.trace)
            self.assertEqual((p.word(0x0973), p.word(0x0976), p.word(6)), (0x560 - i, 0x0500, i))
            self.assertEqual([p.byte(0x0952 + j) for j in range(10)],
                             [i, 255, 0, 110 - i, 0, 255, 1, 255, 0, 0])
            self.assertEqual(p.byte(p.d + 2), 8 if i < 96 else 10)
        self.assertEqual((p.byte(p.d + 18), p.byte(0x0D58 + 18)), (8, 6))
        p.put(p.d + 52, 0x0561, 2)
        p.run(0x07B325)
        self.assertEqual((p.word(6), p.word(0x0973), p.p & C), (0, 0x0561, 0))

    def test_scene_color_descriptor_is_conditional_and_publishes_only_64_of_73_bytes(self):
        for right in (252, 253):
            p = self.display_probe()
            p.put(0xD4, 10)
            p.put(0xD8, right, 2)
            p.put(0xDC, 159, 2)
            p.put(0x09CB, 1)
            p.put(0xC9, 0xAAAA, 2)
            p.put(0x09AB, 0xAB)
            p.run(0x00AD02, hooks={0x008162: lambda q: None})
            self.assertEqual((p.trace.count(0x03B97C), p.d, p.db, p.ix), (2, 0, 6, 8))
            if right == 252:
                self.assertNotIn(0x07FDD6, p.trace)
                self.assertEqual((p.a, p.m, p.byte(0xD4), p.word(0xC9)), (2, 16, 10, 0xAAAA))
                continue
            self.assertEqual((p.a, p.m, p.byte(0xD4), p.word(0xC9)), (1, 8, 12, 0x8400))
            self.assertEqual((p.trace.count(0x07FDEA), p.trace.count(0x07FDF6)), (7, 73))
            table = asm.read(self.image, 0x06D030, 73)
            self.assertEqual(bytes(p.byte(0x0962 + i) for i in range(73)), table)
            self.assertEqual((table[-9:], p.byte(0x09AB)), (bytes.fromhex("01 FA 01 FC 01 FE 01 FF 00"), 0xAB))
            p.run(0x7E20FA, stop=(0x7E2156,))
            self.assertIn((0x062130, 0), p.writes)
            self.assertIn((0x062131, 0x84), p.writes)
            self.check_channels(p, [(6, [0, 0x32, 18, 9, 0, 6])])
            self.assertEqual(bytes(p.byte(0x0912 + i) for i in range(64)), table[:64])
            self.assertEqual(sum(table[:64:2]), 213)
            self.assertEqual([p.byte(0x0952 + i) for i in range(9)], [127, 0, 255, 32, 0, 255, 1, 255, 0])

    def test_scene_two_window_phases_advance_on_the_thirty_second_vertical_step(self):
        p = self.probe(m=16, ix=16)
        p.run(0x00AC03, stop=(0x00AC20,))
        self.assertEqual([p.word(0xD6 + 2 * i) for i in range(4)], [56, 200, 32, 127])
        p = self.probe(m=16)
        p.put(0xD4, 8)
        for i, v in enumerate((56, 200, 32, 127)):
            p.put(0xD6 + 2 * i, v, 2)
        for i in range(56):
            p.run(0x00ACE1)
        self.assertEqual((p.byte(0xD4), p.word(0xD6), p.word(0xD8)), (10, 0, 144))
        # Count one synthetic clock increment per visit. The scheduler can
        # suspend at $8162 before this state touches the bounds.
        for i in range(1, 129):
            p.put(0x09CB, i)
            p.run(0x00AD02, hooks={0x008162: lambda q: None})
            self.assertEqual((p.word(0xD8), p.word(0xDA), p.word(0xDC)),
                             (min(255, 144 + 2 * i), 32 - i // 4, 127 + i // 4))
            self.assertEqual(0x07FDD6 in p.trace, i == 128)
        self.assertEqual(p.byte(0xD4), 12)

    def test_scripted_diagonal_selector_weights_and_positions_include_wrapping(self):
        for seed, selection in enumerate((0, 1, 2, 3, 4, 1, 2, 3, 4, 0, 2, 3, 4, 1, 2, 0)):
            # Small seeds repeat as the low byte of the first two draws.
            p = self.probe(d=0x09D8, ix=16, m=16)
            p.put(0x09D6, seed, 2)
            p.put(0x1E5D, 16, 2)
            p.put(0x1E60, 8, 2)
            p.put(0x181B, 0xA5)
            p.put(0x181C, 0x51)
            p.put(0x181F, 0xB5)
            p.put(0x182A, 0xAA)
            p.run(0x07FD20)
            self.assertEqual((p.m, p.ix, p.d, p.db, p.trace.count(0x04BE35)), (8, 8, 0x09D8, 6, 2))
            self.assertEqual([p.byte(0x1818 + k) for k in (0, 1, 2, 3, 4, 7, 10, 11, 17, 18)],
                             [1, 0, 28, 0xA5, 0x51, 0xB5, 16, 38 + selection, 32, 0xAA])
            x = (16 + seed + (-128 if selection < 2 else 128)) & 65535
            y = (8 + (-16 if selection < 2 else 224)) & 65535
            v = (8, 6, -18, -8, -6)[selection] * 256
            self.assertEqual((p.word(0x181D), p.word(0x1820), p.word(0x1832), p.word(0x1834)),
                             (x, y, v & 65535, -v & 65535))
            p.run(0x00DB07)
            self.assertEqual([p.byte(0x1818 + k) for k in (1, 2, 11, 18, 22)],
                             [1, 28, 0, (4, 8, 0, 4, 8)[selection], 0xA8])
            self.assertEqual((p.word(0x181D), p.word(0x1820)), (x, y))

    def test_scripted_diagonal_lifetime_includes_first_setup_and_final_pre_move_cull(self):
        for seed, speed, passes in ((0, 8, 2), (64, 8, 40), (65, 6, 53), (66, -18, 17), (67, -8, 35), (68, -6, 46)):
            p = self.probe()
            p.put(0x09D6, seed, 2)
            p.put(0x1E5D, 832, 2)
            p.put(0x1E60, 768, 2)
            p.run(0x07FD20)
            x, y = p.word(0x181D), p.word(0x1820)
            p.run(0x00DB07)
            for index in range(2, passes + 1):
                p.run(0x00DB07)
                self.assertIn(0x02F414, p.trace)
                outside = not (-64 <= x - 832 < 320 and -64 <= y - 768 < 288)
                self.assertEqual(index == passes, outside)
                self.assertEqual(0x02D78E in p.trace, not outside)
                if not outside:
                    x += speed
                    y += speed
                self.assertEqual((p.word(0x181D), p.word(0x1820)), (x, y))
                self.assertEqual(p.word(0x1818), 0 if outside else 0x0101)

    def test_scripted_player_continuation_always_uses_byte_indexes(self):
        for ix in (8, 16):
            for clock, full in ((1, False), (0, False), (0, True)):
                p = self.probe(d=0x09D8, ix=ix, x=0x1234, y=0x5678)
                p.put(0x09CB, clock)
                if full:
                    self.fill(p, 0x1818, 0x1D18, 32)
                p.run(0x0497C6, stop=(0x0497CA,))
                self.assertIn(0x07FD20, p.trace)
                self.assertEqual((p.pc, p.m, p.ix, p.d, p.db), (0x0497CA, 8, 8, 0x09D8, 6))
                self.assertEqual((p.x >> 8, p.y >> 8), (0, 0))
                self.assertEqual(p.trace.count(0x04BE35), 0 if clock else (1 if full else 2))

        for entry, pc in ((0x049633, 0x04964D), (0x04964E, 0x049671)):
            for full in (False, True):
                p = self.probe(d=0x09D8)
                p.put(0x09CB, 1)
                p.put(0x09D6, 0x56, 2)
                p.put(0x1F57, 0x0D18, 2)
                p.put(0x0D1D, 0x083F if full else 0x0840, 2)
                if full:
                    self.fill(p, 0x0D18, 0x10D8, 64)
                p.run(entry)
                self.assertIn(0x0497CA, p.trace)
                self.assertEqual((p.pc, p.m, p.ix, p.d, p.db), (pc, 8, 8, 0x09D8, 6))

    def test_scripted_exhaustion_changes_later_command_and_distinct_enemy_variant(self):
        for clock in (0, 1, 7, 8, 63, 64):
            for full in (False, True):
                gated = clock % 8 == 0
                expected = (2 - full) if gated else 0
                for entry, stop in ((0x0497C6, ()), (0x0094F1, (0x0094F9,)), (0x00951A, (0x009522,))):
                    player = entry == 0x0497C6
                    p = self.probe(d=0x09D8 if player else 0, ix=16 if player else 8)
                    p.put(0x09D6, 0x56, 2)
                    p.put(0x09CB, clock)
                    if full:
                        self.fill(p, 0x1818, 0x1D18, 32)
                    calls = []
                    p.run(entry, stop=stop, hooks={0x018000: lambda q: calls.append((q.trace[-1], q.a & 255))})
                    self.assertEqual((p.m, p.ix, p.db), (8, 8, 6))
                    self.assertEqual(p.trace.count(0x07FD61), int(gated))
                    self.assertEqual(p.word(0x1822), 0x2910 if gated and not full else 0)
                    enemy = not player and clock % 64 == 0
                    draws = expected + int(player or enemy)
                    self.assertEqual(p.trace.count(0x04BE35), draws)
                    self.assertEqual(p.word(0x09D6), (0x0056, 0x0157, 0x045B, 0x0D68)[draws])
                    self.assertEqual(calls, [(0x0497D4, 35)] if player and draws == 3 else [])
                    self.assertEqual(p.word(0x0D22), (0x714 if full else 0x414) if enemy else 0)


if __name__ == "__main__":
    unittest.main()
