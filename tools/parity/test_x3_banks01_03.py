"""X3 USA stage presentation, weapon, item and actor CPU probes.

All RAM and peripheral inputs are fixtures. Assertions cover CPU contracts
and transfers, without reconstructing graphics or sound.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3Banks0103Tests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    def test_optional_entry_both_outer_runs_and_real_channel_publication(self):
        p = Probe(self.image, db=0)
        p.run(0x008016, stop=(0x008047,), limit=6000)
        p.d = 0x0D18
        p.run(0x80BFBA, stop=(0x80BFC4,))
        p.put(0x095B, 0xA5)
        for visit in range(1, 97):
            p.run(0x80BFF1 if visit == 1 else 0x80C011)
            self.assertEqual((p.byte(0xD3), p.byte(p.d + 0x35)), (6, 97 - visit))
            outer = [111 - visit, 0x17]
            center = [2 * visit, 0x16] if visit < 64 else [127, 0x16, 2 * visit - 127, 0x16]
            table = outer + center + outer + [0]
            self.assertEqual([p.byte(0x952 + i) for i in range(len(table))], table)
            self.assertEqual(sum(table[::2]), 222)
            self.assertEqual(p.byte(0x95B), 0xA5)
            self.assertEqual((p.db, p.m, p.ix, p.x), (6, 8, 8, len(table) - 1))
            self.assertEqual(p.trace.count(0x018114), int(visit >= 64))
        p.run(0x80C011, stop=(0x80C01A,))
        self.assertEqual(p.byte(p.d + 0x35), 0)
        self.assertNotIn(0x0180B8, p.trace)

        p.d = 0
        p.run(0x7E2156)
        self.assertEqual(p.byte(0xC4), 0x80)
        self.assertEqual([(a, v) for a, v in p.writes if a != 0xC4], [
            (0x064370, 0), (0x064371, 0x2C), (0x064372, 2), (0x064373, 9),
            (0x064374, 0), (0x064377, 0)])
        p.run(0x7E2314, stop=(0x7E232B,))
        self.assertEqual(p.writes[0], (0x06420C, 0x80))
        self.assertEqual(p.writes[1:], [(0x902 + i, p.byte(0x952 + i)) for i in range(80)])
        self.assertEqual([p.byte(0x902 + i) for i in range(9)], table)
        self.assertEqual((p.db, p.m, p.ix), (0, 8, 8))

    def test_optional_entry_synthetic_trailing_split_discards_reduced_length(self):
        p = self.probe(d=0x0D18, a=0x7E00)
        p.put(p.d + 0x29, 0x81)
        p.put(p.d + 0x2A, 0x7F)
        p.run(0x0180B8)
        expected = [127, 0x17, 1, 0x17, 127, 0x16, 2, 0x16, 127, 0x17, 128, 0x17, 0]
        self.assertEqual([p.byte(0x952 + i) for i in range(13)], expected)
        self.assertEqual(p.trace.count(0x018114), 3)
        self.assertEqual((p.x, p.y, p.a, p.byte(0)), (12, 0x17, 0x7E17, 0x17))
        self.assertEqual(p.p & (C | Z | N | V), C | V)


    def test_drill_extended_guard_exits_before_equipment_read(self):
        for action in (0, 0x1E, 0x2C, 0x68, 0x69, 0x6A):
            for energy in (0, 0xC000, 0xC001, 0x8001, 0x0100):
                for held in (0x80, 0x40, 0xC0):
                    p = self.probe(d=0x0A58, x=0x77, y=9, a=0x3500, p=V | C)
                    p.put(p.d + 0x3E, 0xFF)
                    p.put(0x09DA, action)
                    p.put(0x0A0B, 0x10)
                    p.put(0x1FC9, energy, 2)
                    p.put(0x0A0F, held)
                    p.run(0x01AF4A)
                    early = action in (0x68, 0x6A)
                    reject = early or action in (0x1E, 0x2C) or not energy & 0x3FFF or not held & 0x40
                    self.assertEqual((p.x, 0x01AF5D in p.trace), (0x77 if early else 0x10, not early))
                    self.assertEqual(p.byte(p.d + 0x3E), 0 if reject else 0xFF)
                    self.assertEqual((p.y, p.a >> 8, p.db, p.d), (9, 0x35, 6, 0x0A58))
                    flags = C | Z if reject else held & N
                    self.assertEqual(p.p & (V | C | N | Z), V | flags)

    def test_drill_age_and_payment_precede_missing_pose_retirement(self):
        for energy, age, remaining, next_age, cancel in [
            (0xC000, 0x3F, 0xC000, 0x3F, True),
            (0xC001, 0x3F, 0xC000, 0x40, False),
            (0xD000, 0x3E, 0xD000, 0x3F, False),
            (0xD000, 0x3F, 0xCD00, 0x40, False),
            (0xD000, 0xFF, 0xCD00, 0, False),
        ]:
            p = self.probe(d=0x0A58)
            p.put(0x0A0B, 0x10)
            p.put(0x1FC9, energy, 2)
            p.put(0x0A0F, 0x40)
            p.put(p.d + 0x37, age)
            p.run(0x01BEB4)
            self.assertEqual((p.word(0x1FC9), p.byte(p.d + 0x37)), (remaining, next_age))
            self.assertEqual((p.byte(p.d + 1), p.byte(p.d + 0x3E)), (10, int(cancel)))
            if remaining != energy:
                self.assertLess(p.trace.index(0x04A556), p.trace.index(0x01BECA))
            self.assertNotIn(0x01BF62, p.trace)

    def test_drill_debris_contact_threshold_pool_exhaustion_and_ring_wrap(self):
        for occupied, count, facing in [(0, 14, 0), (1, 15, 0), (39, 255, 0x40), (40, 15, 0x40)]:
            p = self.probe(d=0x0A58, p=V, y=3)
            slot = 0x1818 + 32 * occupied
            for address in range(0x1818, slot, 32):
                p.put(address + 1, 1)
            for offset, value in [(2, 7), (4, 0x81), (7, 0x44)]:
                p.put(slot + offset, value)
            for offset, value in [(0x11, facing | 0x82), (0x17, 0x8E), (0x18, 5), (0x3B, count)]:
                p.put(p.d + offset, value)
            p.put(0x09D3, 0x1E)
            p.put(0x09C0, 0xFFFF, 2)
            p.run(0x01BFC4, hooks={0x04BE4F: lambda q: setattr(q, "a", 0x33)})
            self.assertEqual((p.byte(p.d + 0x3B), p.byte(p.d + 0x17)), ((count + 1) & 255, 0x8F))
            self.assertEqual(0x01C046 in p.trace, count != 14)
            self.assertEqual((p.y, p.m, p.ix, p.db, p.d), (3, 8, 8, 6, 0x0A58))
            if count == 14 or occupied == 40:
                self.assertEqual((p.byte(0x9D3), p.word(0x9C0)), (0x1E, 0xFFFF))
                self.assertEqual((p.word(slot), p.byte(slot + 2)), (0, 7))
                self.assertNotIn(0x01802B, p.trace)
            else:
                self.assertEqual((p.x, p.word(slot), p.byte(slot + 2)), (slot & 255, 0x88, 0))
                self.assertEqual((p.word(slot + 10), p.byte(slot + 0x18)), (0x0B10, 5))
                self.assertEqual(p.byte(slot + 0x11), (facing ^ 0x40) | 0xB2)
                self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (0xFFFC if facing else 4, 0xFFFC))
                self.assertEqual((p.byte(slot + 4), p.byte(slot + 7)), (0x81, 0x44))
                self.assertLess(p.trace.index(0x01C089), p.trace.index(0x01802B))
                self.assertEqual((p.byte(0x9D3), p.word(0x9C0)), (0, 0x45))
            if count != 14:
                self.assertEqual(p.p & (C | Z | N | V), C | Z | V)


    def test_pickup_selector_width_flags_and_raw_bounds(self):
        for entry, ordinary, box in [
            (0x01DABD, 0xD501, (1, -2, 6, 9)),
            (0x01DCB2, 0xD50B, (0, 0, 6, 8)),
            (0x01EA43, 0xD831, (0, 0, 6, 8)),
        ]:
            for flag, status in [(0, C | V | Z), (1, 0), (0x80, C)]:
                p = self.probe(d=0x17E8, y=0x52, a=0xABCF, p=status)
                p.put(p.d + 0x1F, 0x55)
                p.put(p.d + 0x22, 0xAA)
                p.put(p.d + 0x28, flag)
                p.put(p.d + 0x29, 0xFF)
                p.run(entry)
                pointer = 0xD4DF if flag else ordinary
                self.assertEqual(p.word(p.d + 0x20), pointer)
                self.assertEqual((p.byte(p.d + 0x1F), p.byte(p.d + 0x22)), (0x55, 0xAA))
                self.assertEqual((p.a, p.x, p.y, p.m, p.ix), (0xAB00 | flag, pointer & 255, 0x52, 8, 8))
                self.assertEqual(p.p & (C | N | V | Z), status & (C | V) | N)
                raw = asm.read(self.image, 0x060000 | pointer, 4)
                bounds = tuple(v - 256 if v >= 128 else v for v in raw)
                self.assertEqual(bounds, (0, 0, 16, 6) if flag else box)

    def test_pickup_refresh_post_retirement_and_before_heart_phase(self):
        for start, selector, ordinary in [(0x01D933, 0x01DABD, 0xD501), (0x01DAD2, 0x01DCB2, 0xD50B)]:
            for phase in (0, 4):
                p = self.probe(d=0x1518)
                p.put(p.d, 1)
                p.put(p.d + 1, phase)
                p.put(p.d + 0x28, 0x80)
                p.run(start)
                self.assertLess(p.trace.index(0x02D928 if phase else 0x02D636), p.trace.index(selector))
                self.assertEqual(p.word(p.d + 0x20), 0xD4DF if phase else ordinary)
                self.assertEqual(p.byte(p.d + 0x28), 0x80 if phase else 0)
                self.assertEqual(p.byte(p.d), 0 if phase else 1)
        for index, target in enumerate((0x01E8A7, 0x01E8EE, 0x01E92D, 0x01E95B)):
            p = self.probe(d=0x1518)
            p.put(p.d + 2, 2 * index)
            p.put(p.d + 0x28, 1)
            p.run(0x01E897, stop=(target,))
            self.assertEqual((p.pc, p.x, p.word(p.d + 0x20)), (target, 2 * index, 0xD4DF))
            self.assertLess(p.trace.index(0x01EA43), p.trace.index(0x01E89C))


    def trapper_scanner(self, row):
        p = self.probe(d=0x0D18)
        p.put(p.d, 1)
        p.put(p.d + 10, 0x3D)
        p.put(p.d + 11, row)
        p.run(0x05BDD1)
        self.assertEqual((p.byte(0x1822), p.word(0x1836)), (0x2D, p.d))
        p.d = 0x1818
        p.run(0x01FB67)
        self.assertEqual((p.byte(0xE), p.byte(p.d + 0x1D)), (13 + (row & 127), 0))
        return p

    def test_trapper_scan_turns_freeze_and_closed_odd_submission(self):
        for row in (0, 1, 2, 0x82):
            p = self.trapper_scanner(row)
            r = row & 127
            for action in range(0, 20, 2):
                p.put(0x0D1A, action)
                p.put(0x09CC, int(action == 0x12))
                p.run(0x01FC58)
                self.assertEqual(p.byte(p.d + 0x1D), action)
                self.assertEqual(0x04B967 in p.trace, 0 < action < 18)
                self.assertEqual(0x04B94A in p.trace, action != 14)
                self.assertEqual(0x02D636 in p.trace, action == 18)
                self.assertEqual(p.byte(p.d + 0x12), 12 if action == 18 else 4)
                direction = 0x40 if 8 <= action < 14 else 0
                self.assertEqual(p.byte(p.d + 0x11) & 0xC0, (row & 128) | direction)
                if action in (8, 14):
                    self.assertEqual(p.byte(p.d + 0x10), p.byte(p.d + 0x11))
                if 0 < action < 18:
                    expected = 13 + r if action in (14, 16) else 4 + 3 * r + (action // 2 - 1) % 3
                    self.assertEqual(p.byte(0xE), expected)
                self.assertEqual((p.d, p.db, p.m, p.ix), (0x1818, 6, 8, 8))

    def test_trapper_angle_sample_is_cached_by_action(self):
        for row in range(3):
            p = self.trapper_scanner(row)
            for angle in range(14, 19):
                p.put(0x0D1A, 0)
                p.run(0x01FCB5)
                p.put(0x0D1A, 16)
                p.put(0x0D4D, angle)
                p.run(0x01FCB5)
                expected = (13 + row, 16 + row, 5 + 3 * row)[abs(angle - 16)]
                self.assertEqual((p.byte(0xE), p.byte(0)), (expected, 8 * row))
                self.assertEqual((p.a & 255, p.p & (N | Z)), (4, 0))
                script = p.word(p.d + 0x14)
                p.put(0x0D4D, 16 if angle != 16 else 14)
                p.run(0x01FCB5)
                self.assertEqual((p.a & 255, p.p & (N | C | Z)), (16, C | Z))
                self.assertEqual(p.word(p.d + 0x14), script)
                self.assertNotIn(0x01FCE5, p.trace)
                self.assertNotIn(0x04B967, p.trace)

    def test_trapper_parent_checks_and_synthetic_signed_branches(self):
        for active, phase in ((0, 2), (1, 4)):
            p = self.trapper_scanner(0)
            p.put(0x0D18, active)
            p.put(0x0D19, phase)
            p.run(0x01FC58)
            self.assertNotIn(0x01FCB5, p.trace)
            self.assertEqual((p.word(p.d + 1), p.ix), (0x0404, 8))
        for action, target in [(15, 0x01FCD7), (17, 0x01FCCC), (0x8E, 0x01FCCC), (0x8F, 0x01FCF7)]:
            p = self.trapper_scanner(0)
            p.put(0x0D1A, action)
            p.run(0x01FCB5, stop=(0x01FCD7, 0x01FCCC, 0x01FCF7))
            self.assertEqual((p.pc, p.byte(p.d + 0x1D)), (target, action))


    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1") and os.environ.get("XSHARP_TEST_ROM_X2"),
                         "Requires the X1 and X2 USA images")
    def test_horizontal_splitter_revisions_differ_only_in_count_operands(self):
        ours = asm.read(self.image, 0x02C584, 101)
        for game, start, count in (("X1", 0x048182, 0x1FA3), ("X2", 0x2AA984, 0x1FE0)):
            other = bytearray(asm.read(asm.load_game(game), start, 101))
            for i in (1, 0x1E, 0x36, 0x39):
                self.assertEqual(int.from_bytes(other[i:i + 2], "little"), count)
                other[i:i + 2] = (0x1FE4).to_bytes(2, "little")
            self.assertTrue(ours == other, game)

    def test_horizontal_split_every_column_on_both_pages_and_layers(self):
        for base in (0x5000, 0x5800):
            for page in (0, 0x400):
                for column in range(0, 32, 2):
                    destination = base + page + 0x140 + column
                    capacity = (32 - column) // 2
                    for count in sorted({1, capacity, capacity + 1}):
                        p = Probe(self.image, db=5, m=16, ix=16, x=0xCAFE, y=0xF137)
                        p.put(0x0C, destination, 2)
                        p.put(0x1C, 0x9000, 2)
                        p.put(0x28, 0x7E00 if base == 0x5800 else 0, 2)
                        p.put(0x1FE4, count, 2)
                        p.run(0x02C584)
                        self.assertEqual((p.m, p.ix, p.y, p.d, p.db), (16, 16, 0xF137, 0, 5))
                        if count <= capacity:
                            self.assertEqual(p.p & (C | Z), C | (Z if count == capacity else 0))
                            self.assertEqual((p.a, p.x, p.word(0x0C)), (destination | 31, 0xCAFE, destination))
                            self.assertEqual((p.word(0x1C), p.word(0x1FE4)), (0x9000, count))
                            self.assertEqual(p.word(0x22), destination + 2 * count - 1)
                        else:
                            tail = base + (page ^ 0x400) + 0x140
                            self.assertEqual((p.p & C, p.a, p.x), (0, tail, base + 0x800))
                            self.assertEqual((p.word(0x0C), p.word(0x1C)), (tail, 0x9000 + 2 * capacity))
                            self.assertEqual((p.word(0x12), p.word(0x1E)), (destination, 0x9000))
                            self.assertEqual((p.word(0x26), p.word(0x1FE4)), (capacity, 1))
                            self.assertEqual(p.word(0x22), base + 0x800)

    def test_horizontal_queue_tail_precedes_head_and_packs_rows_in_order(self):
        for start in (0x501C, 0x541C, 0x581C, 0x5C1C):
            background = start >= 0x5800
            for count in (2, 5):
                p = Probe(self.image, db=5, m=16, ix=16, y=0x9988)
                for address, value in [(8, 32), (0x0C, start), (0x1C, 0x1000), (0x1FE4, count),
                                       (0x28, 0x7E00 if background else 0), (0x1FE8, 128), (0x1FEE, 0x3000)]:
                    p.put(address, value, 2)
                p.put(0x09CA if background else 0x09C7, 0x7E)
                for cell in range(count):
                    p.put(0x1000 + 2 * cell, cell, 2)
                    for word in range(4):
                        p.put(0x7E3000 + 8 * cell + 2 * word, 0x8000 + 16 * cell + word, 2)
                p.run(0x02C55A)
                segments = [(start, range(2))]
                if count > 2:
                    segments.insert(0, ((start & ~31) ^ 0x400, range(2, count)))
                position = 0x7EF000
                for destination, cells in segments:
                    for line in range(2):
                        self.assertEqual((p.byte(position), p.word(position + 1), p.byte(position + 3)),
                                         (128, destination + 32 * line, 4 * len(cells)))
                        position += 4
                        for cell in cells:
                            expected = 0x8000 + 16 * cell + 2 * line
                            self.assertEqual((p.word(position), p.word(position + 2)), (expected, expected + 1))
                            position += 4
                self.assertEqual((p.word(0xA6), p.word(0x1FE4)), (position - 0x7EF000, 0))
                self.assertEqual((p.word(0x0C), p.word(0x1C)), (start, 0x1004))
                self.assertEqual((p.y, p.m, p.ix, p.db), (0x9988, 16, 16, 5))
                self.assertEqual(p.trace.count(0x02C6CB), count)
                self.assertEqual(p.trace.count(0x02C643), len(segments))


    def test_maoh_lower_markers_outer_joins_and_upper_only_clears(self):
        protected = (0, 0xF0, 0xF1)
        for center in (*protected, 0x127, 0x19, 0xB0, 0x20, 0x123):
            for edge in (0, 0xF0, 0xF1):
                for inner in (*protected, 0x123):
                    p = self.probe(d=0x0D58, m=16)
                    lower = [edge, inner, center, inner, edge]
                    upper = [0x123, 0x124, 0, 0xF0, 0x125]
                    for i, item in enumerate(lower + upper):
                        p.put(0x7FCDB0 + 2 * i, item, 2)
                    p.run(0x02EE1D)
                    if center not in protected:
                        a = center in (0x127, 0x19, 0xB0)
                        lower[2] = 0xF0 if a else 0xF1
                        if inner not in protected:
                            lower[1], lower[3] = (0x18, 0xAF) if a else (0xB0, 0x19)
                            if edge == lower[2]:
                                lower[1] = lower[3] = 0x4D
                    self.assertEqual([p.word(0x7FCDB0 + 2 * i) for i in range(10)],
                                     lower + [0, 0, 0, 0xF0, 0x125])

    def test_maoh_ten_reads_eleven_actual_map_commits_and_clipped_extra_point(self):
        offsets = [(x, 20) for x in (32, 16, 0, -16, -32)] + [(x, 4) for x in (-32, -16, 0, 16, 32)]
        self.assertEqual(asm.read(self.image, 0x06CE45, 4), bytes((120, 10, 10, 12)))
        old = [0xF0, 1, 0x127, 3, 4, 0x124, 0x123, 7, 8, 9]
        result = [0xF0, 0x4D, 0xF0, 0xAF, 4, 0, 0, 7, 8, 9, 0xD00D]
        for visible in (False, True):
            p = self.probe(d=0x0D58)
            for address, word in [(0x7FCDA2, 0x80), (0x7FCDA4, 0x50), (0x7FCDC4, 0xD00D),
                                  (p.d + 5, 0x1AB0), (p.d + 8, 0x0130), (0x09C5, 0x5000)]:
                p.put(address, word, 2)
            p.put(0x09C7, 0x7E)
            p.put(p.d + 0x3A, 60)
            p.put(p.d + 0x2B, 4)
            if visible:
                p.put(0x1E5D, 0x1A90, 2)
                p.put(0x1E60, 0x0100, 2)
            destinations = []
            for x, y in [(0x1AE0 + dx, 0x0130 + dy) for dx, dy in offsets] + [(0x2558, 0x0D3A)]:
                scene = {0x1A: 5, 0x1B: 4, 0x25: 14}[x >> 8]
                p.put(0x7EE800 + ((x >> 8) & 31) + 32 * ((y >> 8) & 31), scene)
                destinations.append(0x7E2800 + scene * 512 + (y & 240) * 2 + (x & 240) // 8)
            for address, value in zip(destinations, old + [0xBEEF]):
                p.put(address, value, 2)

            p.run(0x02ECD4, limit=5000)
            self.assertEqual(p.trace.count(0x04BEF3), 10)
            self.assertEqual(p.trace.count(0x04BEC0), 11)
            self.assertEqual(p.trace.count(0x00BB6C), 11)
            self.assertEqual(p.trace.count(0x00BBAA), 10 if visible else 0)
            self.assertEqual(p.word(0xA6), 160 if visible else 0)
            self.assertEqual([p.word(0x7FCDD0 + i * 2) for i in range(10)], old)
            self.assertEqual([p.word(0x7FCDB0 + i * 2) for i in range(11)], result)
            self.assertEqual([p.word(address) for address in destinations], result)
            self.assertEqual([a for a, _ in p.writes if 0x7E2800 <= a < 0x7E5000 and not a & 1], destinations)
            self.assertEqual((p.word(0), p.word(2), p.word(8)), (0x2558, 0x0D3A, 0xD00D))
            self.assertEqual((p.byte(p.d + 0x35), p.byte(p.d + 0x36), p.byte(p.d + 0x3A)), (0x16, 0x2C, 59))
            self.assertEqual((p.d, p.db, p.m, p.ix, p.x, p.y), (0x0D58, 6, 8, 8, 0x16, 0x2C))
            p.run(0x02ECD4)
            self.assertNotIn(0x02EDBC, p.trace)

    def test_maoh_first_hold_low_y_and_contact_gate(self):
        for count, y, contact, allowed in [(60, 0x181, 4, True), (60, 0x182, 4, False), (60, 0x281, 5, True),
                                           (59, 0x181, 4, False), (60, 0x181, 2, False)]:
            p = self.probe(d=0x0D58)
            p.put(p.d + 0x3A, count)
            p.put(p.d + 8, y, 2)
            p.put(p.d + 0x2B, contact)
            p.run(0x02ECD4, stop=(0x02EDBC, 0x02ECE9))
            self.assertEqual(p.pc, 0x02EDBC if allowed else 0x02ECE9)


    def test_maoh_burst_partial_capacity_scratch_and_wrapped_y(self):
        for free in range(6):
            p = self.probe(d=0x0D58, y=0xAB)
            first_free = 0x1D18 - 32 * free
            for address in range(0x1818, first_free, 32):
                p.put(address + 1, 1)
            for address in range(first_free, 0x1D18, 32):
                p.put(address + 4, 0x68)
                p.put(address + 7, 0x87)
            for offset, value in [(0x11, 1), (0x38, 4), (0x16, 0xE1), (0x18, 0x12)]:
                p.put(p.d + offset, value)
            p.put(p.d + 5, 0x1234, 2)
            p.put(p.d + 8, 0xFFF9, 2)
            p.put(1, 0x80)
            p.run(0x02F02D, limit=1800)
            self.assertEqual((p.trace.count(0x02D9C0), p.trace.count(0x02F05F)),
                             (min(free + 1, 4), min(free, 4)))
            self.assertEqual((p.p & C, p.word(0), p.y, p.m, p.ix), (C, 0x8002, 0xAB, 8, 8))
            if free < 4:
                self.assertEqual((p.word(2), p.a & 255, p.x), (0x2B06 + free, 1, 0x18))
            else:
                last = first_free + 96
                self.assertEqual((p.word(2), p.a & 255, p.x), (last, 0xB5, last & 255))
            for index in range(free):
                slot = first_free + index * 32
                self.assertEqual(p.word(slot), int(index < 4))
                if index < 4:
                    self.assertEqual((p.word(slot + 10), p.word(slot + 17)), (0x062B + index * 256, 0x02B5))
                    self.assertEqual((p.byte(slot + 0x16), p.byte(slot + 0x18)), (0xE1, 0x12))
                    self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (0x1234, 9))
                    self.assertEqual((p.byte(slot + 4), p.byte(slot + 7)), (0x68, 0x87))

    def test_maoh_impact_order_adjusted_x_and_hold_even_when_full(self):
        for full, x, y, impact in [(False, 0x1AB0, 0x184, True), (True, 0x1AB0, 0x184, True),
                                    (False, 0x1BD0, 0x184, False), (False, 0x1AB0, 0xFF, False)]:
            p = self.probe(d=0x0D58)
            for address, word in [(p.d + 0x3E, 0x0D18), (p.d + 5, x), (p.d + 8, y),
                                  (0x7FCDA2, 0x80), (0x7FCDA4, 0x50)]:
                p.put(address, word, 2)
            if full:
                for address in range(0x1818, 0x1D18, 32):
                    p.put(address, 1)
            p.run(0x02EC70)
            self.assertEqual((p.word(p.d + 5), p.byte(p.d + 3), p.byte(p.d + 0x3A)), (x, 6, 60))
            self.assertEqual(p.byte(0x0D1B), 1)
            self.assertEqual(0x02F02D in p.trace, impact)
            self.assertEqual((p.byte(0x09A2), p.byte(0x1E8A)), (0x49, 30) if impact else (0, 0))
            if impact:
                self.assertLess(p.trace.index(0x01802B), p.trace.index(0x04D5A2))
                self.assertLess(p.trace.index(0x04D5A2), p.trace.index(0x02F02D))
                self.assertEqual((p.byte(0x1E93), p.byte(0x1E8F)), (2, 1))
                self.assertEqual(p.trace.count(0x02F05F), 0 if full else 4)
                if not full:
                    self.assertEqual((p.word(0x181D), p.word(0x1820)), (x + 0x30, y + 16))


    def test_helmet_panel_cursor_publication_and_three_row_timing(self):
        p = self.probe(d=0x1E58, p=C | V)
        p.put(0x1FD1, 0x80)
        p.run(0x0384B1)
        self.assertEqual((p.a, p.p & (C | V | N | Z), p.d), (0x80, C | V | N | Z, 0x1E58))
        self.assertEqual(p.byte(0x0DD9), 0)
        p.put(0x1FD1, 1)
        p.put(0xAD, 1)
        p.run(0x00C446)
        self.assertLess(p.trace.index(0x0384B1), p.trace.index(0x038000))
        self.assertEqual((p.byte(0x1E81), p.byte(0xE0E), p.byte(0xE0F)), (9, 9, 0xFF))
        self.assertEqual((p.byte(0x0DD9), p.byte(0xA1)), (2, 1))
        p.put(0xAD, 0)
        p.run(0x00C446)
        self.assertEqual((p.byte(0xE0F), p.byte(0x0DD9)), (9, 4))
        messages = []
        for visit in range(3, 60):
            p.put(0xA5, 0)
            p.run(0x0384B1)
            self.assertEqual((p.d, p.db, p.m, p.ix, p.p & (N | Z)), (0x1E58, 6, 8, 8, 0))
            if visit <= 6:
                self.assertEqual((p.byte(2), p.byte(0xA5)), (0x4A - visit, 64))
                self.assertEqual(p.byte(0x0DFF), (5 - visit) & 255)
            if 0x00E97B in p.trace:
                messages.append((visit, p.byte(0x1F46), p.byte(0xE10), p.byte(0xE11)))
        self.assertEqual(messages, [(7, 0xA7, 1, 16), (24, 0xAB, 2, 16), (41, 0xE2, 0, 0)])
        self.assertEqual((p.byte(0x0DD9), p.byte(0x1F5E)), (2, 0x40))

    def test_helmet_panel_all_ownership_pairs_and_requested_selectors(self):
        second = [(0x1FD7, 1), (0x1FD1, 16), (0x1FD7, 8), (0x1FD7, 2),
                  (0x1FD1, 32), (0x1FD7, 4), (0x1FD1, 64), (0x1FD1, 128)]
        third = [(0x1FD7, 16), (0x1FD1, 8), (0x1FD7, 32), (0x1FD7, 128),
                 (0x1FD1, 4), (0x1FD7, 64), (0x1FD1, 1), (0x1FD1, 2)]
        for stage, cursor in enumerate((0, 9, 27, 36, 45, 54, 72, 81)):
            self.assertEqual(asm.read(self.image, 0x069C0C + cursor, 1)[0], stage + 1)
            for row, (address, bit) in enumerate([(0x1FD4, 1 << stage), second[stage], third[stage]]):
                entry = (0x0385D2, 0x03862F, 0x03868C)[row]
                base = asm.read(self.image, 0x069C7E + stage * 3 + row, 1)[0]
                for owned in (False, True):
                    p = self.probe(d=0x0DD8, x=cursor, a=base)
                    p.put(address, bit if owned else 255 ^ bit)
                    p.run(entry)
                    expected = base + int(not owned)
                    self.assertEqual((p.a, p.x, p.d), (expected, cursor, 0x0DD8))
                    if (address, bit, owned) == (0x1FD1, 1, False):
                        # Stage 7 row three is unreachable without the wrapper's own helmet bit.
                        continue
                    p.d = 0x1E58
                    p.put(0x1FD1, p.byte(0x1FD1) | 1)
                    p.put(0x0DD9, 6)
                    p.put(0x0E0E, cursor * 0x101, 2)
                    p.put(0x0E10, row)
                    p.run(0x0384B1)
                    self.assertIn(entry, p.trace)
                    self.assertEqual((p.byte(0x1F46), p.byte(0x0DD9)), (expected | 0x80, 2))
                    self.assertEqual((p.byte(0xE10), p.byte(0xE11)), ((row + 1) % 3, 0 if row == 2 else 16))

    def test_helmet_panel_special_entries_gate_and_mid_transfer_cursor_change(self):
        for cursor, gate, phase in [(18, 0, 6), (63, 0, 2), (0, 1, 6)]:
            p = self.probe(d=0x1E58)
            p.put(0x1FD1, 1)
            p.put(0x0DD9, 6)
            p.put(0x0E0E, cursor * 0x101, 2)
            p.put(0x1F5E, 0xC3)
            p.put(0x1EC1, gate)
            p.run(0x0384B1)
            self.assertNotIn(0x00E97B, p.trace)
            self.assertEqual((p.byte(0x0DD9), p.byte(0x1F5E)), (phase, 0x83))
        p = self.probe(d=0x1E58)
        p.put(0x1FD1, 1)
        p.put(0x0DD9, 4)
        p.put(0x0E0E, 9)
        p.put(0x1E83, 0xFF)
        p.run(0x0384B1)
        self.assertEqual((p.byte(0x0DD9), p.byte(0x0E0F), p.byte(2)), (6, 0, 0x44))
        p.run(0x0384B1)
        self.assertNotIn(0x00E97B, p.trace)
        self.assertEqual((p.byte(0x0DD9), p.byte(0x0E0F), p.byte(0x0DFF), p.byte(0x1F5E)), (4, 9, 3, 0))


    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1") and os.environ.get("XSHARP_TEST_ROM_X2"),
                         "Requires the X1 and X2 USA images")
    def test_stage_select_generator_byte_contract_across_titles(self):
        ours = asm.read(self.image, 0x04BE35, 26)
        self.assertTrue(ours == asm.read(asm.load_game("X2"), 0x08CB42, 26))
        first = bytearray(asm.read(asm.load_game("X1"), 0x849086, 26))
        for offset in (4, 9, 15, 19, 22):
            delta = int(offset == 15)
            self.assertEqual(int.from_bytes(first[offset:offset + 2], "little"), 0x0BA6 + delta)
            first[offset:offset + 2] = (0x09D6 + delta).to_bytes(2, "little")
        self.assertTrue(ours == first)

    def test_stage_select_shake_effect_pool_determines_draw_count(self):
        def advance(seed):
            high = 3 * seed >> 8 & 255
            return high * 256 + ((seed + high) & 255)

        for available in (0, 2, 30):
            p = self.probe(d=0x1E58)
            seed = 0x1234
            p.put(0x09D6, seed, 2)
            first = 0x1D18 - 32 * available
            for slot in range(0x1818, first, 32):
                p.put(slot + 1, 1)
            for slot in range(first, 0x1D18, 32):
                p.put(slot + 4, 0xCC)
                p.put(slot + 7, 0x99)
                p.put(slot + 6, 0xFF)
                p.put(slot + 9, 0xFF)
            p.run(0x00C3B6)
            self.assertEqual((p.byte(p.d + 2), p.byte(p.d + 0x26)), (4, 60))
            commands = accepted = 0
            for count in range(60, 0, -1):
                p.run(0x00C3BF)
                self.assertEqual((p.word(0xB7), p.word(0xBB)), (count & 2, count & 2))
                self.assertEqual((p.d, p.db, p.m, p.ix), (0x1E58, 6, 8, 8))
                success = count % 2 == 0 and accepted < available
                self.assertEqual(p.trace.count(0x04BE35), 2 * int(success))
                self.assertEqual(0x04B967 in p.trace, success)
                self.assertEqual(0x0386E9 in p.trace, count % 2 == 0)
                if count % 2 == 0:
                    self.assertLess(p.trace.index(0x01802B), p.trace.index(0x0386E9))
                    self.assertEqual(p.word(0x09A2 + (commands * 2 & 31)), 0x23)
                    commands += 1
                if success:
                    slot = first + 32 * accepted
                    accepted += 1
                    seed = advance(seed)
                    x = 0x68 + (seed & 31)
                    seed = advance(seed)
                    y = 0x60 + (seed & 31)
                    if accepted == 1:
                        self.assertEqual((x, y, seed), (0x72, 0x6D, 0xA30D))
                    self.assertEqual((p.word(slot), p.word(slot + 2)), (0x0201, 0))
                    self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (x, y))
                    self.assertEqual((p.byte(slot + 4), p.byte(slot + 7)), (0xCC, 0x99))
                    self.assertEqual((p.word(slot + 10), p.word(slot + 17)), (0x0D10, 0x0234))
                    self.assertEqual((p.byte(slot + 22), p.byte(slot + 24)), (0x17, 0))
                self.assertEqual(p.word(0x09D6), seed)
            self.assertEqual((commands, accepted, p.byte(p.d + 2), p.byte(p.d + 0x26)), (30, available, 6, 120))


    def test_launcher_busy_latch_sample_sign_and_preserve_other_bits(self):
        for flags in (0x95, 0xD5):
            for source in range(256):
                p = self.probe(d=0x0CC8, a=0xF100, x=3, y=5, p=C | V | N | Z)
                p.put(p.d + 0x0F, source)
                p.put(p.d + 0x4C, flags)
                p.run(0x039B4B)
                clear = bool(source & 128)
                zero = not flags & 0x40 if clear else not source
                self.assertEqual(p.p & (C | V | N | Z), C | V | (Z if zero else 0))
                self.assertEqual(p.byte(p.d + 0x4C), flags & 0xBF if clear else flags)
                self.assertEqual((p.a, p.x, p.y), (0xF100 | (0x40 if clear else source), 3, 5))

    def test_launcher_interlock_precedes_actual_script_tick_and_slot_refusal(self):
        for model in (2, 3):
            for full in (False, True):
                p = self.probe(d=0x0CC8)
                p.put(p.d + 0x4B, model)
                p.put(p.d + 0x16, asm.read(self.image, 0x06B517 + model, 1)[0])
                p.put(p.d + 0x3B, 0x40)
                if full:
                    for slot in range(0x10D8, 0x1318, 64):
                        p.put(slot + 1, 1)
                p.run(0x03A2B6)
                self.assertEqual((p.byte(p.d + 0x4C), p.byte(p.d + 0x4D)), (64, 0 if full else 2))
                p.put(p.d + 0x4C, 0x44)
                timer = p.byte(p.d + 0x13)
                p.run(0x0399FF, stop=(0x039A1B,))
                self.assertNotIn(0x039B4B, p.trace)
                self.assertEqual(p.byte(p.d + 0x13), timer)
                p.put(p.d + 0x4C, 0x40)
                for tick in range(1, 19):
                    p.run(0x0399FF, stop=(0x039A1B,))
                    self.assertLess(p.trace.index(0x039B4B), p.trace.index(0x04B94A))
                    self.assertNotIn(0x03A2B6, p.trace)
                    self.assertEqual(bool(p.byte(p.d + 15) & 128), tick >= 17)
                    self.assertEqual(p.byte(p.d + 0x4C), 64 if tick < 18 else 0)
                p.run(0x0399FF)
                self.assertIn(0x03A2B6, p.trace)
                self.assertEqual((p.byte(p.d + 0x4C), p.byte(p.d + 0x4D)), (64, 0 if full else 4))


    def test_vehicle_dash_classifier_and_held_continuation_truth_table(self):
        for action in range(256):
            p = self.probe(d=0x0CC8, p=Z | V | C, a=0xA500)
            p.put(p.d + 2, action)
            p.run(0x03A401)
            admitted = action in (2, 4, 10, 26)
            self.assertEqual((bool(p.p & Z), bool(p.p & V), p.a), (admitted, action == 26, 0xA500 | action))
        for button in (False, True):
            for right in (False, True):
                for horizontal in range(4):
                    for held in (False, True):
                        p = self.probe(d=0x0CC8, p=V | C)
                        p.put(p.d + 11, 8 if button else 0)
                        p.put(p.d + 0x33, 64 if right else 0)
                        p.put(p.d + 0x36, 128 if held else 0)
                        p.put(p.d + 0x37, horizontal)
                        p.run(0x03A60D)
                        if button:
                            expected = held and not horizontal & (2 if right else 1)
                        else:
                            expected = bool(horizontal & (1 if right else 2))
                        self.assertEqual((not p.p & Z, p.p & C), (expected, C))

    def test_vehicle_directional_window_freezes_and_accepts_last_tick(self):
        p = self.probe(d=0x0CC8)
        p.put(p.d + 2, 2)
        p.put(p.d + 0x3B, 1)
        p.run(0x03A3B2)
        self.assertEqual((p.byte(p.d + 0x10), p.word(p.d + 12)), (1, 0x010C))
        for offset, value in ((0x4C, 4), (0x0B, 2), (0x3E, 2)):
            p.put(p.d + offset, value)
            p.put(p.d + 0x3A, 0x80)
            p.run(0x0394D3, stop=(0x0394D9,))
            self.assertEqual((p.byte(p.d + 2), p.word(p.d + 12)), (2, 0x010C))
            p.put(p.d + offset, 0)
        p.put(p.d + 0x3A, 0)
        p.put(p.d + 0x3B, 2)
        for _ in range(11):
            p.run(0x03A3B2)
        self.assertEqual(p.word(p.d + 12), 0x0101)
        p.put(p.d + 0x3B, 1)
        p.run(0x03A3B2)
        self.assertEqual((p.word(p.d + 2), p.byte(p.d + 12), p.byte(p.d + 16)), (14, 1, 1))
        p.run(0x03A3B2)
        self.assertEqual((p.byte(p.d + 12), p.byte(p.d + 16)), (0, 0))

    def test_vehicle_button_wins_drill_but_matching_tap_wins_ordinary_dash(self):
        for action, step in ((2, 2), (4, 2), (10, 2), (26, 1), (26, 2), (30, 2)):
            for tap in (False, True):
                p = self.probe(d=0x0CC8)
                for offset, value in [(2, action), (3, step), (11, 0x40), (12, 1), (13, 1), (16, 1),
                                      (0x3A, 0x80), (0x3B, int(tap))]:
                    p.put(p.d + offset, value)
                p.run(0x0394D3, stop=(0x0394D9,))
                self.assertIn(0x03A419, p.trace)
                if action in (2, 4, 10):
                    self.assertEqual((p.word(p.d + 2), p.byte(p.d + 11)), (14, 0x40 if tap else 0x48))
                    self.assertEqual(p.byte(p.d + 12), int(tap))
                else:
                    self.assertEqual((p.byte(p.d + 2), p.byte(p.d + 3)), (action, step))
                    self.assertEqual(p.byte(p.d + 11), 0x58 if (action, step) == (26, 2) else 0x40)
                    self.assertEqual((p.byte(p.d + 12), p.byte(p.d + 16)), (0, 0))

    def test_vehicle_drill_integrates_before_testing_dash_release(self):
        for button in (0, 0x80):
            p = self.probe(d=0x0CC8)
            for offset, value in [(2, 0x1A), (3, 2), (11, 0x40), (12, 1), (13, 1), (16, 1), (22, 0x22),
                                  (0x2B, 4), (0x36, button), (0x37, 0x41), (0x3A, button), (0x3B, 1),
                                  (0x49, 4), (0x4B, 1)]:
                p.put(p.d + offset, value)
            p.put(0x09CC, 3)
            p.run(0x0394D3, stop=(0x0394ED,))
            self.assertIn(0x03A389, p.trace)
            self.assertEqual((p.byte(p.d + 3), p.byte(p.d + 0x4F), p.word(p.d + 26)), (8, 64, 0x0400))
            self.assertEqual(p.byte(p.d + 11), 0x48 if button else 0x40)
            p.put(p.d + 0x36, 0)
            p.put(p.d + 0x3A, 0, 2)
            p.run(0x0394D3, stop=(0x0394ED,))
            self.assertLess(p.trace.index(0x02D7F3), p.trace.index(0x03A60D))
            self.assertEqual((p.word(p.d + 5), p.byte(p.d + 3), p.byte(p.d + 0x4F)),
                             (4, 2, 64) if button else (4, 8, 63))


    def test_vehicle_pilot_copy_keeps_fractions_and_replaces_entire_direction(self):
        p = self.probe(d=0x0CC8, x=42, y=34, p=C | V | Z)
        p.put(0x09DC, 25)
        p.put(0x09DF, 76)
        p.put(0x0A41, 0x2D)
        p.put(p.d + 5, 0x4567, 2)
        p.put(p.d + 8, 0x87FE, 2)
        p.put(p.d + 0x33, 0xE0)
        p.run(0x03A39E)
        self.assertEqual((p.word(0x09DD), p.word(0x09E0), p.byte(0x0A41)), (0x4567, 0x87FE, 0xE0))
        self.assertEqual((p.byte(0x09DC), p.byte(0x09DF)), (25, 76))
        self.assertEqual((p.a, p.x, p.y, p.p & (C | V | N | Z)), (0x87E0, 42, 34, C | V | N))

    def test_vehicle_pilot_blink_write_order_and_expiry(self):
        for occupied in (False, True):
            for count in (0, 1, 2, 3, 0x78, 0xFF):
                p = self.probe(d=0x0CC8)
                p.put(0x09E6, 0x82)
                p.put(p.d + 0x30, 7)
                p.put(p.d + 11, 64 if occupied else 0)
                p.put(p.d + 0x26, count)
                p.run(0x03A4A3)
                expected = []
                if occupied and count:
                    expected = [1, 0] if count & 1 else [1]
                    self.assertEqual((p.a, p.x, p.p & C), (count >> 1, 1, count & 1))
                self.assertEqual([v for a, v in p.writes if a == 0x0609E6], expected)
                p.run(0x0394AF, stop=(0x0394C2,))
                self.assertEqual(p.byte(p.d + 0x26), max(0, count - 1))
                self.assertEqual(p.byte(p.d + 0x30), 0 if occupied and count == 1 else 7)
                if occupied and count == 1:
                    self.assertEqual(p.byte(0x09E6), 1)

    def test_vehicle_horizontal_stores_then_vertical_word_retirement(self):
        for x in (0x10F, 0x110, 0x111, 0x2EF, 0x2F0, 0x2F1):
            for y in (0x01FF, 0x0200):
                for occupied in (False, True):
                    p = self.probe(d=0x0CC8)
                    for address, word in [(0x1E66, 0x100), (0x1E68, 0x200), (0x1E6C, 0x100),
                                          (p.d + 1, 0x0E02), (p.d + 5, x), (p.d + 8, y)]:
                        p.put(address, word, 2)
                    p.put(p.d + 3, 8)
                    p.put(p.d + 11, 64 if occupied else 0)
                    p.run(0x03A44E)
                    self.assertEqual(p.word(p.d + 5), max(0x110, min(x, 0x2F0)) if occupied else x)
                    self.assertEqual(0x03A470 in p.trace, occupied and x >= 0x2F0)
                    self.assertEqual(0x03A484 in p.trace, occupied and x < 0x110)
                    self.assertEqual(p.word(p.d + 1), 4 if y == 0x200 else 0x0E02)
                    self.assertEqual((p.byte(p.d + 3), p.m, p.ix, p.word(0)), (8, 8, 8, 0x1E0))
                    self.assertEqual(p.p & (C | N | Z), C if y == 0x200 else N)

    def test_vehicle_late_pass_copies_unclamped_pilot_coordinate(self):
        p = self.probe(d=0x0CC8)
        for address, value in [(p.d + 5, 0x320), (p.d + 8, 0x180), (0x1E66, 0x100),
                               (0x1E68, 0x200), (0x1E6C, 0x100)]:
            p.put(address, value, 2)
        p.put(p.d + 11, 0x44)
        p.put(p.d + 0x33, 0x63)
        p.put(p.d + 0x26, 2)
        p.run(0x0394F4)
        self.assertLess(p.trace.index(0x03A39E), p.trace.index(0x03A4A3))
        self.assertLess(p.trace.index(0x03A4A3), p.trace.index(0x03A44E))
        self.assertEqual((p.word(0x09DD), p.word(p.d + 5)), (0x320, 0x2F0))
        self.assertEqual((p.word(0x09E0), p.byte(0x09E6), p.byte(0x0A41)), (0x180, 1, 0x63))


    def test_vehicle_fatal_contact_warning_intervals_then_retirement_without_hooks(self):
        # Synthetic occupied action $28 step one. Run the actual damage response,
        # terrain checks and fixed vehicle dispatcher without intercepting calls.
        p = self.probe(d=0x0D18, ix=16)
        vehicle = 0x0CC8
        p.put(p.d + 0x26, 1)
        p.put(p.d + 5, 0x60, 2)
        for offset, value in [(0, 1), (1, 2), (2, 0x28), (3, 1), (11, 0x40), (0x27, 1),
                              (0x12, 4), (0x16, 0x1E), (5, 0x70), (8, 0x50)]:
            p.put(vehicle + offset, value)
        p.put(vehicle + 0x20, 0xB50D, 2)
        p.put(0x09D6, 0x1234, 2)
        p.run(0x04CE8F)
        p.d = vehicle
        self.assertEqual((p.byte(p.d + 0x27), p.byte(p.d + 0x4C), p.byte(p.d + 0x3F)), (0, 0x20, 1))
        reloads = []
        for visit in range(1, 526):
            p.put(0x09CC, visit & 255)
            p.run(0x0393ED, limit=4000)
            if visit == 1:
                self.assertEqual((p.byte(p.d + 0x32), p.byte(p.d + 0x47)), (29, 30))
                self.assertIn(0x039496, p.trace)
            if 0x03A4C5 in p.trace:
                reloads.append(visit)
                self.assertEqual((p.byte(p.d + 0x32), p.byte(p.d + 0x47)),
                                 (31 - len(reloads), 30 - len(reloads)))
                self.assertLess(p.trace.index(0x03A4C5), p.trace.index(0x03A4C7))
            self.assertEqual(0x03A4B7 in p.trace, visit <= 494)
            if visit < 494:
                self.assertEqual(p.byte(p.d + 0x3E), 0)
            elif visit == 494:
                self.assertLess(p.trace.index(0x03A4CD), p.trace.index(0x03A4DB))
                self.assertEqual(p.trace.count(0x02D9C0), 7)
                self.assertEqual((p.byte(p.d + 0x3E), p.byte(p.d + 0x4F)), (4, 30))
            elif visit <= 524:
                self.assertEqual(p.byte(p.d + 0x4F), 524 - visit)
                self.assertEqual(0x04D6E0 in p.trace, visit == 524)
            self.assertEqual(p.word(p.d), 0x0201 if visit < 524 else 0x0401 if visit == 524 else 0)
        intervals = [b - a for a, b in zip([0] + reloads, reloads)]
        self.assertEqual(intervals, [30, *range(30, 1, -1)])
        self.assertEqual(reloads[-1], 494)
        self.assertIn(0x02D928, p.trace)

    def test_vehicle_warning_inhibit_and_underflow_are_byte_operations(self):
        for flags, count, interval in [(0, 1, 1), (128, 0, 1), (128, 1, 0), (128, 1, 1)]:
            p = self.probe(d=0x0CC8, p=C | V)
            for offset, value in [(11, flags), (17, 0xFF), (0x32, count), (0x47, interval)]:
                p.put(p.d + offset, value)
            p.run(0x03A4B7)
            expired = bool(flags and count == 1)
            self.assertEqual(p.byte(p.d + 0x32), interval if expired else (count - int(bool(flags))) & 255)
            self.assertEqual(p.byte(p.d + 0x47), (interval - int(expired)) & 255)
            self.assertEqual(p.byte(p.d + 0x3E), 2 if expired and interval == 1 else 0)
            self.assertEqual((p.byte(p.d + 17), p.p & (C | V)), (0xF1 if expired else 0xFF, C | V))

    def test_vehicle_special_release_forwards_word_and_accounts_for_suppression(self):
        for action in (2, 0x26, 0x28):
            for rejected in (False, True):
                p = self.probe(d=0x0CC8)
                for offset, value in [(2, action), (11, 0x40), (0x3E, 2), (0x12, 4)]:
                    p.put(p.d + offset, value)
                p.put(p.d + 0x3C, 0x5728, 2)
                p.put(0x0A7B, 0x54)
                p.put(0x0A7D, 0x10 if rejected else 0)
                p.put(0x1F4F, 9)
                p.run(0x03A4D0, limit=2000)
                self.assertEqual((p.byte(p.d + 11), p.byte(p.d + 16), p.byte(p.d + 0x3E)), (4, 0, 4))
                self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, 0x0CC8, 6))
                if action == 2:
                    self.assertNotIn(0x04D23A, p.trace)
                    self.assertEqual((p.byte(0x0A7B), p.byte(0x1F4F)), (0x86, 9))
                else:
                    self.assertLess(p.trace.index(0x03A1D5), p.trace.index(0x04D23A))
                    self.assertEqual((p.byte(0x0A7B), p.word(0x0A88)), (0x54, 0) if rejected else (0xE6, 0x5728))
                    self.assertEqual((p.byte(0x1F4F), p.byte(0x1F1D)), (8, 0) if rejected else (9, 1))

    def test_vehicle_burst_attempts_all_seven_even_after_refusal(self):
        for free in range(8):
            p = self.probe(d=0x0CC8)
            p.put(p.d + 0x3E, 2)
            p.put(p.d + 0x33, 0x40)
            p.put(p.d + 0x12, 2)
            for j in range(free, 40):
                p.put(0x1819 + 32 * j, 1)
            p.run(0x03A4D0, limit=4000)
            self.assertEqual((p.trace.count(0x02D9C0), p.trace.count(0x02D859)), (7, 7))
            self.assertEqual((p.byte(0x9A2), p.p & C, p.byte(p.d + 16)), (0x29, int(free < 7), 13))
            for j in range(free):
                slot = 0x1818 + j * 32
                self.assertEqual(p.word(slot + 10), 0x132B + 256 * j)
                self.assertEqual(p.word(slot + 17), 0x0229)

    def test_vehicle_destruction_offsets_clock_and_terminal_camera_bypass(self):
        for occupied, orientation, base in [(True, 0, -13), (True, 64, -13), (False, 0, 0), (False, 64, -26)]:
            p = self.probe(d=0x0CC8)
            for offset, value in [(2, 2), (11, 64 if occupied else 0), (0x33, orientation), (0x3E, 2),
                                  (5, 0x70), (8, 0x50)]:
                p.put(p.d + offset, value)
            p.run(0x03A4D0, limit=2000)
            for clock, draws in [(1, 0), (8, 2), (16, 3)]:
                p.put(0x09CC, clock)
                p.put(0x09D6, 0x1234, 2)
                p.run(0x03A4D0)
                self.assertEqual(p.trace.count(0x04BE35), draws)
                if clock == 8:
                    self.assertEqual((p.word(0), p.word(2)), (0x70 + base + 10, 0x50 + 13))
            p.put(p.d + 0x4F, 2)
            p.put(p.d + 5, 0x0140, 2)
            p.run(0x03A4D0)
            self.assertNotIn(0x04D6FB, p.trace)
            self.assertEqual(p.byte(p.d + 0x4F), 1)
            p.run(0x03A4D0)
            self.assertIn(0x04D6E0, p.trace)
            self.assertNotIn(0x02D58A, p.trace)
            self.assertEqual((p.byte(p.d + 1), p.byte(p.d + 0x4F)), (4, 0))


if __name__ == "__main__":
    unittest.main()
