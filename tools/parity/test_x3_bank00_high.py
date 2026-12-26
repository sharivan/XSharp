"""X3 USA HUD, menu and stage-service CPU probes.

All live state and device responses are fixtures. No media or device memory is
copied out. Hardware-facing assertions concern the order and shape of CPU writes.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe
from native_placements import decode_directory


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3Bank00HighTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    def check_meter(self, p, base, capacity, amount):
        # Each full record moves up 16. Both partial records meet at the
        # two-pixels-per-point boundary. The last empty record is mandatory.
        full, remainder = divmod(amount, 8)
        rows = [(64 - i * 16, 0x80) for i in range(full)]
        if remainder:
            rows.append((80 - amount * 2, 0x80))
        empty = (capacity - amount) // 8
        rows += [(64 - amount * 2 - i * 16, 0x82) for i in range(empty)]
        rows += [(80 - capacity * 2, 0x82), (64 - capacity * 2, 0x84)]
        expected = [(base + 4 * i + j, v) for i, row in enumerate(rows, 1) for j, v in enumerate(row, 1)]
        actual = [(a, v) for a, v in p.writes if 0x66000 <= a < 0x66040]
        self.assertEqual(actual[-len(expected):], expected)
        self.assertEqual((p.a, p.x, p.p & (C | V | Z | N)), (0x84, len(rows) * 4, N | C))
        self.assertEqual((p.m, p.ix, p.db, p.d), (8, 16, 6, 0))

    def test_hud_initial_and_dirty_player_capacity_and_all_legal_values(self):
        for capacity in range(16, 33, 2):
            for hp in (*range(capacity + 1), 127):
                p = self.probe(a=0xD0CC, y=0x45A9, ix=16, p=V)
                p.put(0x1FD2, capacity)
                p.put(0x9FF, hp)
                p.run(0x038FED)
                self.assertIn(0x039005, p.trace)
                self.assertEqual((p.y, p.word(0xE4), p.byte(0xE6)), (0x45A9, 16, 4))
                self.assertEqual(p.byte(0x9FF), min(hp, capacity))
                self.check_meter(p, 0x66000, capacity, min(hp, capacity))
                p.put(0x1F22, 2)
                p.run(0x038FED)
                self.assertNotIn(0x03907C, p.trace)
                self.assertFalse(any(a >= 0x66000 for a, _ in p.writes))
                p.put(0x9FF, 128 | hp)
                p.run(0x038FED)
                self.assertEqual(0x039077 in p.trace, hp >= capacity)
                self.check_meter(p, 0x66000, capacity, min(hp, capacity))

    def test_hud_dedicated_slot_clears_the_player_marker_only_on_setup(self):
        for selector in (10, 12):
            for raw in (0, 0x81, 0x9F, 0xA0, 0xFF):
                p = self.probe(ix=16)
                p.put(0x1F22, selector)
                p.put(0x1FD2, 16)
                p.put(0x9FF, 0xA5)
                p.put(0xCEF, raw)
                p.run(0x038FED)
                self.assertEqual((p.byte(0x9FF), p.word(0x10)), (0x25 if selector == 10 else 0xA5, 0xCEF))
                self.assertEqual(p.byte(0xCEF), min(raw & 127, 32))
                if selector == 10 or raw & 128:
                    self.check_meter(p, 0x66000, 32, min(raw & 127, 32))
                else:
                    self.assertNotIn(0x03907A, p.trace)

    def test_hud_weapon_attribute_and_all_six_bit_energies_preserve_fraction(self):
        for selected in (2, 18):
            for energy in range(64):
                p = self.probe(ix=16, a=0xF300, p=V)
                p.put(0xA0B, selected)
                high = 0x1FBA + selected
                p.put(high - 1, (energy << 8) | 0x6A, 2)
                p.run(0x03919F)
                attrs = [v for a, v in p.writes if 0x6601C <= a < 0x66040 and a % 4 == 3]
                self.assertEqual(attrs, [0x34 if selected == 18 else 0x36] * 9)
                self.assertEqual((p.y, p.byte(high - 1), p.byte(high)), (selected, 0x6A, 64 | min(energy, 28)))
                self.assertEqual(0x03920F in p.trace, energy >= 28)
                self.check_meter(p, 0x6601C, 28, min(energy, 28))

    def test_hud_weapon_zero_selection_init_guard_and_direct_refresh_alias(self):
        for phase in (0, 2, 6):
            p = self.probe(ix=16)
            p.put(0x1F23, phase)
            p.put(0x1FBA, 0x85)
            p.run(0x03919F)
            if phase == 2:
                self.assertEqual(p.byte(0x1FBA), 0x45)
                self.check_meter(p, 0x6601C, 28, 5)
                p.run(0x03919F)
                self.assertIn(0x039204, p.trace)
            else:
                self.assertEqual((p.byte(0x1F23), p.byte(0x1FBA)), (6, 0x85))
                self.assertIn(0x0391B7 if not phase else 0x0392AA, p.trace)
            self.assertFalse(any(a >= 0x66000 for a, _ in p.writes))

    def test_resource_reset_complete_descending_bus_writes_preserve_status(self):
        for m, ix in ((8, 8), (8, 16), (16, 8), (16, 16)):
            p = Probe(self.image, db=0x86, d=0xD18, m=m, ix=ix, a=0x1357, x=0x2345, y=0x789A, p=C | Z | V)
            status = p.p
            p.put(0x7F7FFF, 0xC7)
            p.put(0x7F8400, 0x6F)
            p.run(0x00B297, limit=2100)
            self.assertEqual((p.a, p.x, p.y, p.p, p.d, p.db),
                             (0, 0xFE if ix == 8 else 0xFFFE, 0x9A if ix == 8 else 0x789A, status, 0xD18, 0x86))
            self.assertEqual((p.byte(0x7F7FFF), p.byte(0x7F8400)), (0xC7, 0x6F))
            self.assertEqual(p.writes[1:], [(0x7F8000 + i + j, 0) for i in range(1022, -1, -2) for j in (0, 1)])

    def test_resource_reset_actor_caches_survive_until_reinitialized(self):
        p = self.probe(d=0xD18)
        p.put(0xD22, 0x35)
        p.put(0x7F828A, 0xAB)
        p.put(0x7F838A, 0x3E)
        p.run(0x02E15C)
        self.assertEqual((p.x, p.byte(0xD30), p.byte(0xD29)), (0x8A, 0xAB, 0x3E))
        p.d = 0
        p.run(0x00A204, stop=(0x00A217,), limit=2100)
        self.assertEqual((p.y, p.byte(0x7F828A), p.byte(0x7F838A)), (32, 0, 0))
        p.d = 0xD58
        p.put(0xD62, 0x35)
        p.run(0x02E15C)
        self.assertEqual((p.byte(0xD30), p.byte(0xD29), p.byte(0xD70), p.byte(0xD69)), (0xAB, 0x3E, 0, 0))

    def test_resource_setup_clears_foreground_arrays_without_touching_background(self):
        p = self.probe()
        for a in (0x7E27FF, 0x7EA600, 0x7EE7FF, 0x7EEC00):
            p.put(a, 0x9A)
        p.run(0x008E4E, stop=(0x008E5D,), limit=70000)
        self.assertLess(p.trace.index(0x00B297), p.trace.index(0x009101))
        self.assertLess(p.trace.index(0x009101), p.trace.index(0x0090ED))
        self.assertEqual((p.db, p.x, p.m, p.ix), (6, 0xFE, 8, 8))
        self.assertEqual([p.byte(a) for a in (0x7E27FF, 0x7EA600, 0x7EE7FF, 0x7EEC00)], [0x9A] * 4)
        writes = [a for a, _ in p.writes if a >> 16 == 0x7E]
        self.assertEqual(len(writes), 0x8200)
        self.assertEqual(set(writes), set(range(0x7E2800, 0x7EA600)) | set(range(0x7EE800, 0x7EEC00)))

    def test_palette_lists_both_directions_of_all_placed_crossings(self):
        base = 0x06A172
        pairs = set()
        directions = records = 0
        for stage, (_, _, rows) in enumerate(decode_directory(self.image, 0x3CCE4B)):
            for row in rows:
                if row.kind != 2 or row.selector not in (0x17, 0x1A):
                    continue
                for entry, selector in ((0x39C04D, row.parameter >> 4), (0x39C054, row.parameter & 15)):
                    p = self.probe(m=16, d=0x1D18, p=V)
                    p.put(0x1FAE, stage)
                    p.put(0x1F1A, selector)  # A repeated selector must still cause a request.
                    p.put(0x1D23, row.parameter)
                    directory = p.word(base + 2 * stage)
                    cursor = p.word(base + directory + 2 * selector)
                    destinations = []
                    while p.word(base + cursor) != 0xFFFF:
                        self.assertLess(len(destinations), 8)
                        source = 0x0C0000 | p.word(base + cursor)
                        dest = 0x300 + 2 * p.byte(base + cursor + 2)
                        self.assertEqual(dest % 32, 0)
                        self.assertTrue(0x300 <= dest < 0x400)
                        destinations.append((source, dest))
                        cursor += 3
                    p.run(entry, limit=2000)
                    self.assertEqual(p.trace.count(0x00B6F4), len(destinations) * 16)
                    self.assertEqual((p.a, p.x, p.y), (0xFFFF, (destinations[-1][1] + 32) & 255, cursor & 255))
                    self.assertEqual((p.db, p.d, p.m, p.ix, p.word(0xA1)), (6, 0x1D18, 8, 8, 1))
                    self.assertEqual(p.byte(0x1F1A), selector)
                    self.assertEqual([a for a, _ in p.writes if 0xC0300 <= a < 0xC0500],
                                     [0xC0000 + d + i for _, d in destinations for i in range(32)])
                    for source, dest in destinations:
                        self.assertTrue(all(p.byte(source + i) == p.byte(dest + i) for i in range(32)))
                    directions += 1
                    records += len(destinations)
                    pairs.add((stage, selector))
        self.assertEqual((directions, len(pairs), records), (98, 58, 292))

    def test_palette_skipped_stage_tests_and_repeated_requests(self):
        for stage, address in ((4, 0x1FC9), (6, 0x1FC3)):
            p = self.probe(p=C | N | V)
            p.put(0x1FAE, stage)
            p.put(0x1F1A, 1)
            status = p.p
            for i in range(2):
                p.put(address, i * 0x4000, 2)
                p.run(0x00B684, limit=1600)
                self.assertEqual((p.p, p.word(0), p.word(0xA1)), (status, 2, i + 1))
                self.assertNotIn(0x00B68B, p.trace)
                self.assertEqual(p.trace.count(0x00B6F4), 96)

    def test_palette_word_increment_carries_into_partial_upload_flag(self):
        for seed, color_index, size in ((0, 0, 512), (255, 144, 96), (65535, None, None)):
            p = Probe(self.image, db=0)
            p.run(0x008016, stop=(0x008047,), limit=6000)
            p.put(0x1FAE, 4)
            p.put(0x1F1A, 1)
            p.put(0xA1, seed, 2)
            p.run(0x00B67A, limit=1600)
            self.assertEqual(p.word(0xA1), (seed + 1) & 65535)
            p.run(0x7E2043, stop=(0x7E20BB,))
            self.assertEqual([v for a, v in p.writes if a == 0x62121], [] if size is None else [color_index])
            lengths = [v for a, v in p.writes if a in (0x64305, 0x64306)]
            self.assertEqual(lengths, [32, 2] + ([] if size is None else [size & 255, size >> 8]))
            self.assertEqual(p.word(0xA1), 0)

    def queue_headers(self, p):
        records = []
        address = 0x7EF000
        end = address + p.word(0xA6)
        self.assertLess(end, address + 0x800)
        while address < end:
            length = p.byte(address + 3)
            self.assertGreater(length, 0)
            records.append((p.byte(address), p.word(address + 1), length))
            address += length + 4
        self.assertEqual(address, end)
        return records

    def test_rows_every_split_across_grid_column_31_and_four_word_order(self):
        for start in range(16):
            p = self.probe(m=16, ix=16, x=0xAC45, p=V | Z | C)
            p.put(0x9C5, 0x7E8000, 3)
            p.run(0x00BC9E)
            p.put(0x00, 0x1F0F + start * 16, 2)
            p.put(0x02, 0x1FFE, 2)
            # The sequence crosses from grid column 31 to zero and possibly one.
            # Bit thirteen of each synthetic ID falls off the near-pointer sum.
            for i in range(18):
                page, cell = divmod(start + i, 16)
                p.put(0x7EEBE0 + ((31 + page) & 31), page + 1)
                p.put(0x7E29E0 + 512 * (page + 1) + 2 * cell, 0x2001 + i, 2)
                for j in range(4):
                    p.put(0x7E8008 + 8 * i + 2 * j, 0xA000 + 4 * i + j, 2)
            saved = p.p
            p.run(0x00B913, limit=1300)
            self.assertEqual((p.p, p.m, p.ix, p.x, p.db), (saved, 16, 16, 0x45, 0x7E))
            self.assertEqual((p.word(4), p.word(6), p.word(2)), (0, 0, 0x1FFE))
            address = 0x7EF000
            fragments = [16 - start, min(16, start + 2)] + ([1] if start == 15 else [])
            first = 0
            for page, count in enumerate(fragments):
                dest = (0x57C0 if page % 2 == 0 else 0x53C0) + (2 * start if page == 0 else 0)
                for half in (0, 1):
                    self.assertEqual((p.byte(address), p.word(address + 1), p.byte(address + 3)),
                                     (0x80, dest + 32 * half, count * 4))
                    self.assertEqual([p.word(address + 4 + i * 2) for i in range(count * 2)],
                                     [0xA000 + 4 * i + 2 * half + j
                                      for i in range(first, first + count) for j in range(2)])
                    address += 4 + 4 * count
                first += count
            size = 0xA8 if start == 15 else 0xA0
            self.assertEqual((p.a, p.y, p.word(0xA6), address), (size, 4 * (fragments[-1] + 1), size, 0x7EF000 + size))

    def test_row_cursor_masks_start_only_and_real_reader_receives_each_header(self):
        p = Probe(self.image, db=0)
        p.run(0x008016, stop=(0x008047,), limit=6000)
        p.put(0x9C8, 0x188000, 3)
        p.put(0xA6, 0x0800, 2)
        p.put(0, 0xF0, 2)
        p.run(0x00B855, limit=1300)
        self.assertEqual(p.word(0xA6), 0xA8)
        groups = self.queue_headers(p)
        p.run(0x7E244E)
        self.assertEqual(p.word(0xA6), 0)
        writes = [(a, v) for a, v in p.writes if a in (0x62115, 0x62116, 0x62117, 0x64305, 0x64306, 0x6420B)]
        self.assertEqual(writes, [(a, v) for mode, dest, count in groups for a, v in
                                  ((0x62115, mode), (0x62116, dest & 255), (0x62117, dest >> 8),
                                   (0x64305, count), (0x64306, 0), (0x6420B, 1))])
        # An invalid near-full fixture crosses the reader's $0800 limit.
        # Deliberately leave that queue unconsumed.
        p.put(0xA6, 0x7FE, 2)
        p.put(0, 0xF0, 2)
        p.run(0x00B855, limit=1300)
        self.assertEqual((p.byte(0x7EF7FE), p.word(0xA6)), (0x80, 0x8A6))

    def test_camera_fill_pending_foreground_pair_survives_background_start(self):
        p = self.probe(p=V | C | N | Z, x=7)
        p.put(0x9C5, 0x188000, 3)
        p.put(0x9C8, 0x19EB20, 3)
        for address, value in ((0x1E5D, 0x1FFA), (0x1E60, 0x1F11), (0x1E9D, 0x1EDF), (0x1EA0, 0x1FED)):
            p.put(address, value, 2)
        batches, first_words = [], []

        def drain(cpu):
            batches.append((cpu.word(0xA6), cpu.db, cpu.ix))
            records = self.queue_headers(cpu)
            while records:
                _, start, _ = records[0]
                first_words.append(start)
                records = records[6 if start < 0x5800 else 4:]
            cpu.put(0xA6, 0, 2)

        p.run(0x00A285, stop=(0x00A28E,), hooks={0x008162: drain}, limit=36000)
        self.assertEqual((p.trace.count(0x00B840), p.trace.count(0x00B837)), (32, 14))
        self.assertEqual(batches, [(0x150, 0x18, 16)] * 7 + [(0x290, 0x19, 16)] +
                         [(0x140, 0x19, 16)] * 6 + [(0x140, 6, 8)])
        self.assertEqual(first_words, [base + 4 * ((y + offset) & 0xF0)
                                       for base, y in ((0x541E, 0x11), (0x581A, 0xED))
                                       for offset in range(240, -1, -16)])
        self.assertEqual((p.a, p.x, p.y, p.p & (C | V | N | Z), p.db), (0xFFF0, 7, 64, C | V, 6))

    def test_camera_fill_yield_saves_wide_indexes_and_caller_stack(self):
        p = self.probe(x=7, s=0x1FF)
        p.put(0x9C5, 0x188000, 3)
        p.put(0x1E5D, 0x1FFA, 2)
        p.run(0x00B819, stop=(0x008103,), limit=4000)
        self.assertEqual((p.word(0x30), p.word(0x34), p.word(0xA6), p.s), (0x102, 0x1F4, 0x150, 0x2FF))
        self.assertEqual((p.byte(0x1F5), p.word(0x1F6), p.word(0x1F8), p.word(0x1FA), p.word(0x1FC)),
                         (1, 8, 7, 0xB839, 0xD0))

    def test_camera_strips_eight_pixel_gates_and_sign_of_wrapped_difference(self):
        cases = ((7, 0, 0), (8, 7, 1), (16, 15, 1), (7, 8, -1), (0, 0xFFFF, 1),
                 (0xFFFF, 0, -1), (0, 0x8000, 1), (0x8000, 0, 1), (0x200, 0, 1))
        for camera, entry, origin in ((0x1E58, 0x00B87B, 0x5000), (0x1E98, 0x00B889, 0x5800)):
            for x, old_x, dx in cases:
                for y, old_y, dy in cases[:4]:
                    p = self.probe(m=16, d=camera, p=V | C | N | Z)
                    status = p.p
                    p.put(0x9C5 if camera == 0x1E58 else 0x9C8, 0x188000, 3)
                    for i, value in ((5, x), (8, y), (34, old_x), (36, old_y)):
                        p.put(camera + i, value, 2)
                    p.run(entry, limit=2500)
                    self.assertEqual((p.p, p.d, p.db), (status, camera, 6))
                    groups = self.queue_headers(p)
                    if dx:
                        column_x = x + (256 if dx > 0 else 0)
                        dest = origin + 4 * (column_x & 256) + ((column_x & 240) >> 3)
                        self.assertEqual(groups[:2], [(0x81, dest, 64), (0x81, dest + 1, 64)])
                        groups = groups[2:]
                    if dy:
                        dest = origin + 4 * (x & 256) + ((x & 240) >> 3) + 4 * ((y + (232 if dy > 0 else 0)) & 240)
                        self.assertEqual((groups[0][:2], groups[1][:2]), ((0x80, dest), (0x80, dest + 32)))
                        self.assertEqual(sum(length for _, _, length in groups), 144)
                        self.assertEqual(len(groups), 6 if (x & 0xF0) == 0xF0 else 4)
                    else:
                        self.assertEqual(groups, [])

    def test_secondary_mode_eight_forced_rows_and_adjacent_word_clear(self):
        p = self.probe(d=0xD18, p=Z | C)
        status = p.p
        p.put(0x9C8, 0x188000, 3)
        p.put(0x1E99, 8)
        p.put(0x1E9B, 12)
        p.put(0x1E9D, 0x1FFA, 2)
        p.put(0x1EA0, 0x1F11, 2)
        p.run(0x00E0C6)
        self.assertEqual((p.word(0x1E9A), p.word(0x1EB4), p.word(0xA6)), (0xC02, 0, 0))
        p.put(0x1E9D, 0x101, 2)
        p.put(0x1EA0, 0x104, 2)
        for k in range(1, 17):
            p.run(0x00E0C6, limit=1400)
            self.assertIn(0x00B855, p.trace)
            self.assertNotIn(0x00B889, p.trace)
            self.assertEqual((p.p, p.d, p.db, p.word(0x1EB4)), (status, 0xD18, 6, k * 16))
            self.assertEqual((p.word(0xB9), p.word(0xBB)), (0x101, 0x104))
            self.assertEqual(self.queue_headers(p)[0], (0x80, 0x5C1E + (k % 16) * 64, 4))
            self.assertEqual((p.byte(0x1E99), p.word(0x1E9A)), (8, 0xC02) if k < 16 else (12, 0))
            p.put(0xA6, 0, 2)

    def test_alternate_primary_bridge_uses_both_axes_even_when_control_zero(self):
        for bits, before, after in ((0, 4, 4), (5, 4, 6), (10, 4, 2), (0x85, 4, 12), (0x8F, 4, 0), (0x85, 65535, 7)):
            p = self.probe(d=0x1E18)
            p.put(0x9C5, 0x188000, 3)
            p.put(0x1E99, 12)
            p.put(0x1E1C, before, 2)
            p.put(0x1E1F, before, 2)
            p.put(0x1E5D, 0x100, 2)
            p.put(0x1E60, 0x100, 2)
            p.put(0xA9, bits)
            p.run(0x038874, stop=(0x03889B,), limit=2500)
            self.assertLess(p.trace.index(0x00D768), p.trace.index(0x00D76C))
            self.assertEqual((p.word(0x1E7A), p.word(0x1E7C), p.word(0x1E5D), p.word(0x1E60)),
                             (0x100, 0x100, after, after))
            self.assertEqual((p.d, p.db, p.m, p.ix, p.word(0xA6)), (0x1E18, 6, 8, 8, 0x128))

    def menu_queue(self, p):
        records = []
        address = 0x600
        end = address + p.byte(0xA5)
        while address < end:
            self.assertEqual(p.byte(address), 0x80)
            length = p.byte(address + 3)
            self.assertEqual(length & 1, 0)
            records.append((p.word(address + 1), [p.word(address + 4 + j) for j in range(0, length, 2)]))
            address += 4 + length
        self.assertEqual(address, end)
        return records

    def menu_direct(self, p):
        # Preserve explicit VMADD reloads, including one followed by no payload.
        writes = [(a, v) for a, v in p.writes if 0x62116 <= a <= 0x62119]
        self.assertEqual(len(writes) & 1, 0)
        segments = []
        for (a, low), (b, high) in zip(writes[::2], writes[1::2]):
            self.assertEqual(b, a + 1)
            if a == 0x62116:
                segments.append((low | high << 8, []))
            else:
                self.assertEqual(a, 0x62118)
                segments[-1][1].append(low | high << 8)
        return segments

    def test_pause_both_cursor_tables_and_all_sixteen_even_offsets(self):
        for cursor in range(16):
            for selected, entry in ((True, 0x00CA81), (False, 0x00CAA9)):
                p = self.probe(d=0x1ED8, p=C | V)
                p.put(0x1EE2, 2 * cursor)
                p.put(0x1F0E, 0xFF)  # Old cursor +$36 must be bypassed.
                p.put(0x1FBA + 2 * cursor, 0x1D)
                for j in range(4):
                    p.put(0x1FB7 + j, 15)
                p.run(entry)
                rows = self.menu_queue(p)
                label, icon = (0x30, 0x28) if selected else (0x3C, 0x34)
                if cursor <= 10:
                    # Offsets $12 and $14 alias the same display row here.
                    row = 10 if cursor == 0 else min(cursor - 1, 8)
                    self.assertEqual(rows[0][0], p.word(0x069FAA + 2 * row))
                    self.assertEqual([len(v) for _, v in rows], [9, (7, 6, 8, 7, 6, 6, 8, 6, 7, 0, 8)[row], 2, 2])
                    self.assertEqual([v[0] >> 8 for _, v in rows], [label, label, icon, icon])
                    self.assertEqual(p.pc, 0x00D414)
                elif cursor < 15:
                    self.assertEqual([v[0] >> 8 for _, v in rows], [0x2C if selected else 0x38] * 2)
                    self.assertEqual([v[0] & 255 for _, v in rows], [0x2F, 0x26])
                    self.assertEqual((rows[0][0], rows[1][0]), (p.word(0x069FA2 + 2 * (cursor - 11)), rows[0][0] + 32))
                    self.assertEqual(p.pc, 0x00D520)
                else:
                    self.assertEqual([len(v) for _, v in rows], [4, 2, 2])
                    self.assertEqual([v[0] >> 8 for _, v in rows], [label, icon, icon])
                    self.assertEqual(p.pc, 0x00C995 if selected else 0x00C986)
                self.assertEqual((p.byte(0x1EE2), p.d, p.db, p.m, p.ix), (cursor * 2, 0x1ED8, 6, 8, 8))
                self.assertEqual(p.p & (C | N | V | Z), 0)

    def test_pause_two_slides_enqueue_only_on_departure_and_arrival(self):
        for page, cursor, span in ((0, 0, 58), (0, 2, 56), (2, 22, 16), (4, 30, 28)):
            p = self.probe(d=0x1ED8)
            p.put(0x1EDA, page)
            p.put(0x1EE2, cursor)
            for returning in (False, True):
                for visit in range(1, 40):
                    p.put(0xA12, (0x20 if returning else 0x10) if visit == 1 else 0)
                    p.run(0x00C6D9)
                    transition = 14 if returning else 6
                    expected = (page if returning else 8) if visit == 39 else transition + 256
                    self.assertEqual((p.word(0x1EDA), p.byte(0x1F0C)), (expected, int(visit != 39)))
                    offset = min(0, -115 + 3 * visit) if returning else max(-115, -3 * visit)
                    self.assertEqual(p.word(0xB5), offset & 65535)
                    self.assertEqual(0x00CAA9 in p.trace, not returning and visit == 1)
                    self.assertEqual(0x00CA81 in p.trace, returning and visit == 39)
                    self.assertEqual(p.byte(0xA5), span * (1 + int(returning and visit == 39)))

    def test_pause_open_bar_clamp_all_low_five_bits_and_high_flags(self):
        for energy in range(32):
            for flags in (0, 0x80, 0x40, 0xE0):
                p = self.probe(p=V | C)
                p.put(0xA0B, 2)
                p.put(0x1FBC, energy | flags)
                p.run(0x00D113)
                rows = self.menu_direct(p)
                self.assertEqual((rows[0][0], len(rows[0][1])), (p.word(0x069FBE), 9))
                self.assertTrue(all(w >> 8 == 0x3C for w in rows[0][1]))
                self.assertEqual(len(rows), 1 + bool(flags & 64))
                if flags & 64:
                    expected = [0x3010] + [0x3011 + min(4, max(0, energy - 4 * j)) for j in range(7)] + [0x3016]
                    self.assertEqual(rows[1], (p.word(0x069FAA), expected))
                    self.assertEqual(p.a & 255, 0x30)
                self.assertEqual((p.x, p.byte(6), p.p & (N | Z | V)), (0xFE, 0, N | V))
                self.assertEqual(bool(p.p & C), bool(flags & 64) and energy < 24)
                self.assertEqual(p.byte(0x1FBC), energy | flags)

    def test_pause_open_rows_match_later_highlight_records(self):
        for cursor in range(10):
            p = self.probe()
            p.put(0xA0B, 2 * cursor)
            for i in range(9):
                p.put(0x1FBC + 2 * i, 0x40 | (3 * i))
            p.run(0x00D113, limit=3200)
            bars = self.menu_direct(p)
            p.run(0x00D1EB, limit=1200)
            descriptions = self.menu_direct(p)
            self.assertEqual((p.x, len(bars), len(descriptions)), (0xFE, 10, 30))
            p.d = 0x1ED8
            for at, slot in enumerate((0, *range(9, 0, -1))):
                p.put(0x1EE2, 2 * slot)
                p.put(0xA5, 0)
                p.run(0x00CA81 if cursor == slot else 0x00CAA9)
                self.assertEqual(self.menu_queue(p), [bars[at]] + descriptions[3 * at:3 * at + 3])
            p.d = 0
            p.run(0x00D23C)
            exit_rows = self.menu_direct(p)
            self.assertEqual((p.x, p.y), (0x16, 4))
            p.d = 0x1ED8
            p.put(0x1EE2, 30)
            p.put(0xA5, 0)
            p.run(0x00CAA9)
            self.assertEqual(self.menu_queue(p), exit_rows)

    def test_pause_synthetic_tenth_open_row_has_empty_label_and_distinct_target(self):
        p = self.probe()
        p.put(0xA0B, 20)
        p.put(0x1FCE, 0x40)
        p.run(0x00D1EB)
        records = self.menu_direct(p)
        self.assertEqual(len(records), 6)
        self.assertEqual(records[3], (p.word(0x069FEA), []))
        self.assertEqual([len(v) for _, v in records[4:]], [2, 2])
        p.d = 0x1ED8
        p.put(0x1EE2, 20)
        p.run(0x00CA81)
        alias = self.menu_queue(p)
        self.assertNotEqual(records[3][0], alias[1][0])
        self.assertEqual(len(alias[1][1]), 7)

    def test_pause_ride_armor_mask_positions_order_and_lower_row(self):
        for mask in range(16):
            p = self.probe(y=85, p=V | C)
            p.put(0x1FD7, mask | 0xF0)
            p.run(0x00D160)
            expected = []
            for slot in range(4):
                if mask & 1 << slot:
                    at = p.word(0x069F9A + slot * 2)
                    first = p.word(0x06A008 + slot * 2)
                    expected.extend([(at, [first, first + 1]), (at + 32, [0x2C95, 0x2C96])])
            self.assertEqual(self.menu_direct(p), expected)
            self.assertEqual((p.x, p.y, p.d, p.db, p.m, p.ix), (6, 85, 0, 6, 8, 8))
            expected_flags = 0 if mask & 8 else N | Z | (0 if mask else V | C)
            self.assertEqual(p.p & (N | V | C | Z), expected_flags)

    def test_pause_restore_selection_order_stage_zero_exception_and_sentinel(self):
        for stage in range(15):
            for checkpoint in (0, 2):
                for first, second in ((0, 0), (0x3C, 0x68), (0xFF, 0x68)):
                    p = self.probe()
                    p.put(0x1FAE, stage)
                    p.put(0x1FB5, checkpoint)
                    p.put(0x1F60, first)
                    p.put(0x1F61, second)
                    actions = []

                    def record(cpu):
                        actions.append((cpu.trace[-1], cpu.y))

                    p.run(0x00CCDF, stop=(0x00CD1E,),
                          hooks={0x00B47A: record, 0x00873B: record, 0x008162: record})
                    expected = []
                    if first == 255:
                        expected += [(0x00CCF2, 0xA2), (0x00CCF7, 0xA4)]
                    else:
                        if first:
                            expected += [(0x00CCE8, first), (0x00CCEB, first)]
                        value = {0: 0x66, 2: 0x32, 3: 0x66, 4: 0x74, 10: 0x74, 11: 0x74}.get(stage, 0)
                        if value and (stage, checkpoint) != (0, 2):
                            expected += [(0x00CD0D, value), (0x00CD10, value)]
                    if second:
                        expected += [(0x00CD18, second), (0x00CD1B, second)]
                    self.assertEqual(actions, expected)

    def test_pause_restore_all_background_mode_bytes(self):
        for mode in range(256):
            p = self.probe()
            p.put(0x1F62, mode)
            p.run(0x00CD1E, stop=(0x00CD3D,))
            expected = []
            if mode & 4:
                expected.append((0x62107, 0x50 | (mode & 3)))
            if mode & 32:
                expected.append((0x62108, 0x58 | ((mode >> 3) & 3)))
            self.assertEqual(p.writes, expected)

    def test_pause_close_real_foreground_list_palette_and_simulated_worker_completion(self):
        p = self.probe(d=0x1ED8, p=C | V)
        p.put(0x1FAE, 2)
        p.put(0x1F60, 0x3C)
        p.put(0x1F61, 0x68)
        p.put(0x1F62, 0x3F)
        p.put(0x1F12, 4)
        p.put(0x1F14, 7)
        p.put(0x1F16, 14)
        p.put(0x1EFF, 1)
        p.put(0x9C5, 0x188000, 3)
        p.put(0xC3, 0xB1)
        p.put(0xF5, 1)
        for i in range(512):
            p.put(0x7FBC00 + i, i * 5 + 7)
        waits, delays, pending = [], [], []

        def suspend(cpu):
            site = cpu.trace[-1]
            waits.append(site)
            if site in (0x00CCA4, 0x00CCC2, 0x00CCCD) and waits.count(site) == 2:
                busy = {0x00CCA4: 0xF5, 0x00CCC2: 0x40, 0x00CCCD: 0x50}[site]
                self.assertEqual(cpu.byte(busy), 1)
                cpu.put(busy, 0)
            if site == 0x00B49B:
                # Leave the worker unexecuted. Model its completion only.
                self.assertEqual((cpu.word(0x92), cpu.byte(0xF5)), (0xB730, 1))
                cpu.put(0xF5, 0)
            if cpu.word(0xA6):
                pending.append(cpu.word(0xA6))
            cpu.put(0xA6, 0, 2)
            cpu.put(0xA4, 0)

        def delay(cpu):
            delays.append((cpu.trace[-1], cpu.a & 255))

        p.run(0x00CB1D, stop=(0x00CB42,), hooks={0x008162: suspend, 0x00816E: delay}, limit=24000)
        self.assertEqual(delays, [(0x00CCDC, 16)])
        self.assertEqual(pending, [320] * 8)
        self.assertEqual(waits, [0x00CC9E] + [0x00B837] * 7 + [0x00CCA4] * 2 + [0x00CCB0] +
                         [0x00CCC2] * 2 + [0x00CCCD] * 2 + [0x00B49B] * 2 +
                         [0x00CCEB, 0x00B49B, 0x00CD10, 0x00B49B, 0x00CD1B])
        self.assertEqual([v for a, v in p.writes if a == 0x98], [10, 81, 53, 85])
        self.assertEqual((p.word(0x42), p.word(0x52), p.byte(0x1F5D)), (0xB1FC, 0xB5CC, 4))
        self.assertEqual([(a, v) for a, v in p.writes if 0x62100 <= a <= 0x64306], [
            (0x62100, 0x80), (0x64200, 1), (0x6420C, 0), (0x62115, 0x80), (0x64301, 0x18),
            (0x64304, 0x7F), (0x64300, 1), (0x64302, 0), (0x64303, 0xA4), (0x64305, 0),
            (0x64306, 16), (0x62116, 0), (0x62117, 0x58), (0x6420B, 1), (0x64200, 0xB1),
            (0x62107, 0x53), (0x62108, 0x5B)])
        self.assertEqual([(a, v) for a, v in p.writes if 0x300 <= a < 0x500],
                         [(0x300 + i, (5 * i + 7) & 255) for i in range(512)])
        self.assertEqual((p.trace.count(0x01804A), p.trace.count(0x01805B), p.byte(0xA1)), (2, 2, 1))
        self.assertEqual((p.d, p.db, p.m, p.ix), (0x1ED8, 6, 8, 8))
        self.assertEqual((p.byte(0xC1), p.byte(0xCE), p.byte(0x1F37), p.byte(0x1F22)), (7, 14, 0x81, 4))


if __name__ == "__main__":
    unittest.main()
