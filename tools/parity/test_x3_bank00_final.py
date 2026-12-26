"""X3 USA menu, camera and scene CPU probes.

All live state and device responses are fixtures. No media or device memory is
copied out. Hardware-facing assertions concern the order and shape of CPU writes.
"""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3Bank00FinalTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    def test_lives_direct_entry_inherits_carry_only_for_first_add(self):
        for lives in (*range(10), 0x99, 0xA9, 0xAA, 0xFF):
            for carry in (0, C):
                p = self.probe(a=0x8756, x=7, y=9, p=carry | N | V | Z)
                p.put(0x1FB4, lives)
                p.run(0x00D451)
                top = (lives + 0x56 + carry) & 255
                self.assertEqual([(a, v) for a, v in p.writes if a >= 0x62000], [
                    (0x62115, 0x80), (0x62116, 0xB5), (0x62117, 0x58), (0x62118, top), (0x62119, 0x30),
                    (0x62116, 0xD5), (0x62117, 0x58), (0x62118, (top + 16) & 255), (0x62119, 0x30)])
                self.assertEqual((p.a, p.x, p.y, p.d, p.db), (0x5830, 7, 9, 0, 6))
                flags = (C if top >= 240 else 0) | (V if 112 <= top < 128 else 0)
                self.assertEqual(p.p & (C | N | V | Z), flags)

    def test_real_label_caller_clears_carry_before_lives_for_every_last_weapon(self):
        for last in range(-1, 10):
            p = self.probe(p=C | V)
            p.put(0x1FB4, 7)
            if last >= 0:
                p.put(0x1FBC + 2 * last, 0x40)
                p.put(0xA0B, 2 * (last + 1))
            p.run(0x00CC5E, stop=(0x00CC64,))
            self.assertLess(p.trace.index(0x00D1EB), p.trace.index(0x00D451))
            self.assertEqual([v for a, v in p.writes if a == 0x62118][-2:], [0x5D, 0x6D])

    def test_pause_capture_and_restore_dma_directions_and_read_gate(self):
        for shadow in (0, 1, 0x32, 0x81, 0xFF):
            p = self.probe(p=C | V, x=31, y=62)
            p.put(0xC3, shadow)
            for capture, entry in ((True, 0x00D5B9), (False, 0x00D5F7)):
                if capture:
                    with self.assertRaisesRegex(ValueError, "213A"):
                        self.probe().run(entry)
                    p.put(0x213A, 0x2B)
                p.run(entry)
                actual = [(a, v) for a, v in p.writes if a >= 0x62000]
                self.assertEqual(actual, [
                    (0x64200, shadow & 1), (0x6420C, 0), (0x62115, 0x80),
                    (0x64301, 0x39 if capture else 0x18), (0x64304, 0x7F),
                    (0x64300, 0x81 if capture else 1), (0x64302, 0), (0x64303, 0xA4),
                    (0x64305, 0), (0x64306, 16), (0x62116, 0), (0x62117, 0x58),
                    (0x6420B, 1), (0x64200, shadow | 128)])
                self.assertEqual((p.x, p.y, p.a, p.m, p.ix, p.d, p.db), (31, 62, 0x5880 | shadow, 8, 8, 0, 6))
                self.assertEqual(p.p & (C | N | V | Z), C | N | V)

    def test_pause_carrier_scan_uses_activity_word_and_clears_menu_byte(self):
        for old in (0, 2, 4, 6, 18):
            p = self.probe(d=0x1ED8, x=45, y=65, p=V)
            p.put(0x1F0D, old)
            p.put(0x1EE6, 0xC0)
            p.put(0x1E5D, 0xFF00, 2)
            for index in range(10):
                slot, host = 0x10D8 + 64 * index, 0xD18 + 64 * index
                p.put(slot, 0 if index == 0 else 0x100 if index == 1 else 1, 2)
                p.put(slot + 10, 0x201D if index == 2 else 0x201E, 2)
                p.put(slot + 56, host, 2)
                p.put(host + 5, 0x1234, 2)
                p.put(host + 14, 0xBB)
            p.run(0x00D6D6)
            for i in range(10):
                expected = 0x80 if old == 4 and i in (1, 3, 4, 5, 6, 7, 8) else 0x1234
                self.assertEqual((p.word(0xD1D + 64 * i), p.byte(0xD26 + 64 * i)), (expected, 0xBB))
            self.assertEqual((p.byte(0x1EE6), p.d, p.db, p.m, p.ix), (0 if old == 4 else 0xC0, 0x1ED8, 6, 8, 8))
            if old == 4:
                self.assertEqual((p.a, p.x, p.y, p.p & (C | V | N | Z)), (0x1318, 0x18, 0x18, C | Z))
            else:
                self.assertEqual((p.x, p.y, p.p & V), (45, 65, V))

    def test_pause_saber_scan_requires_low_activity_and_releases_linked_actor(self):
        for old in (0, 2, 4, 18, 20):
            p = self.probe(d=0x1ED8)
            p.put(0x1F0D, old)
            p.put(0xA9C, 0x34)
            for i in range(10):
                slot, actor = 0x10D8 + i * 64, 0xD18 + i * 64
                p.put(slot, 0x100 if i == 0 else 1, 2)
                p.put(slot + 10, 4 if i == 2 else 5)
                p.put(slot + 56, actor, 2)
                p.put(actor + 1, 10)
                p.put(actor + 10, 3)
                p.put(actor + 17, 0x40)
                p.put(actor + 48, 7)
            p.put(0x7F8300 + p.byte(0x06E299), 0x4E)
            p.run(0x00D712)
            self.assertEqual(p.trace.count(0x02DEA3), 7 if old in (0, 18) else 0)
            self.assertEqual((p.d, p.db, p.m, p.ix, p.byte(0xA9C)), (0x1ED8, 6, 8, 8, 0x34))
            for i in range(10):
                actor = 0xD18 + i * 64
                expected = (2, 0x4E, 0) if old in (0, 18) and i not in (0, 2, 9) else (10, 0x40, 7)
                self.assertEqual((p.byte(actor + 1), p.byte(actor + 17), p.byte(actor + 48)), expected)

    def test_pause_close_commits_first_then_releases_links_before_pool_reset(self):
        for old, current, moved in ((4, 2, True), (4, 0, True), (4, 4, False), (4, 22, False), (2, 4, False)):
            p = self.probe(d=0x1ED8)
            p.put(0xA0B, old)
            p.put(0x1F0D, old)
            p.put(0x1EE2, current)
            p.put(0x10D8, 1)
            p.put(0x10E2, 30)
            p.put(0x1110, 0xD18, 2)
            p.put(0x1E5D, 0xFF00, 2)
            p.put(0xD1D, 0x19AB, 2)
            p.run(0x00D632, limit=2500)
            changed = old != current and current < 22
            self.assertEqual((p.byte(0xA0B), p.word(0x10D8)), (current if changed else old, 0 if changed else 1))
            self.assertEqual(p.word(0xD1D), 0x80 if moved else 0x19AB)
            self.assertEqual(0x00D6D6 in p.trace, changed)
            if changed:
                sequence = [0x00D65D, 0x00D6D6, 0x00D712, 0x04D4C9, 0x04B6D0]
                times = [p.trace.index(pc) for pc in sequence]
                self.assertEqual(times, sorted(times))
            self.assertEqual((p.d, p.db, p.m, p.ix), (0x1ED8, 6, 8, 8))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
    def test_pending_anchor_entry_and_consumer_identical_to_x2(self):
        x2 = asm.load_game("X2")
        for this, other, size in ((0x00E480, 0x00E26D, 30), (0x00DD27, 0x00D228, 40)):
            self.assertTrue(asm.read(self.image, this, size) == asm.read(x2, other, size))

    def test_anchor_producer_replaces_one_pending_slot_and_block_preserves_old(self):
        p = self.probe(d=0xD18, p=V | C | Z, ix=16, m=16, x=0x1234, y=0x9ABC)
        status = p.p
        p.put(0x1E9D, 0x1234, 2)
        p.put(0x1EA0, 0x5678, 2)
        p.run(0x00E480)
        self.assertEqual((p.word(0x1EBA), p.word(0x1EBC), p.word(0x1F42)), (0x1234, 0x5678, 0xD18))
        self.assertEqual((p.a, p.x, p.y, p.p, p.d, p.db), (0xD18, 0x34, 0xBC, status, 0xD18, 6))
        p.d = 0xD58
        p.put(0x1E9D, 0x1A2B, 2)
        p.put(0x1F3A, 1)
        p.run(0x00E480)
        self.assertEqual((p.word(0x1EBA), p.word(0x1F42), p.p), (0x1234, 0xD18, status))
        p.put(0x1F3A, 0)
        p.run(0x00E480)
        self.assertEqual((p.word(0x1EBA), p.word(0x1F42), p.p), (0x1A2B, 0xD58, status))

    def test_anchor_consumption_after_primary_and_before_secondary_hold(self):
        p = self.probe(d=0xD18)
        p.put(0x1F72, 1)
        p.put(0x1EAA, 12)
        p.put(0x1E99, 12)
        p.put(0x1E59, 4)  # Both primary and secondary take their no-move modes.
        p.put(0x1E9D, 66, 2)
        p.put(0x1EA0, 77, 2)
        p.run(0x3FE393)
        self.assertNotIn(0x00E480, p.trace)
        p.put(0x1F72, 0)
        p.run(0x3FE393)
        self.assertEqual((p.word(0x1F42), p.word(0x1EBA), p.word(0x1EBC)), (0xD18, 66, 77))
        p.put(0x1F2B, 1)
        p.d = 0
        p.run(0x00DA08, stop=(0x00DA16,))
        self.assertEqual(p.word(0x1F42), 0xD18)
        p.put(0x1F2B, 0)
        p.put(0x1F3A, 1)  # Submission is blocked, but consumption still proceeds.
        for i, v in ((0xD2A, 16), (0xD2C, 8), (0xD1D, 32), (0xD20, 1), (0x1E5D, 8), (0x1E60, 65535)):
            p.put(i, v, 2)
        p.run(0x00DA08, stop=(0x00DA16,))
        self.assertLess(p.trace.index(0x00DFC6), p.trace.index(0x00DD27))
        self.assertLess(p.trace.index(0x00DD27), p.trace.index(0x00E0C6))
        self.assertEqual((p.word(0x1F42), p.word(0xB9), p.word(0xBB)), (0, 65528, 6))
        self.assertEqual((p.word(0x1EBA), p.word(0x1EBC)), (66, 77))
        p.run(0x00DD27)
        self.assertEqual((p.x, p.p & (C | Z | N)), (0, Z))
        self.assertEqual(p.writes, [])

    def test_pause_weapon_switch_state_and_limit_table_after_pool_cleanup(self):
        for i in range(10):
            for state, flags in ((0x6C, 0), (0x6E, 0), (0x70, 4), (0x72, 2), (0x74, 4)):
                p = self.probe(d=0x1ED8)
                old = 0 if i else 2
                p.put(0x1F0D, old)
                p.put(0xA0B, old)
                p.put(0x1EE2, 2 * i)
                p.put(0x9DA, state)
                p.put(0x9DB, 0xAB)
                p.put(0xA36, flags)
                p.put(0x1F37, 0x81)
                p.run(0x00D632, limit=3000)
                changed = state in (0x6E, 0x70, 0x72)
                expected = (0 if flags & 4 else 8, 0) if changed else (state, 0xAB)
                self.assertEqual((p.byte(0x9DA), p.byte(0x9DB)), expected)
                self.assertEqual((p.byte(0x1F37), p.byte(0xA3F)), (0xC1, p.byte(0x06B380 + i)))

    def boot(self):
        p = Probe(self.image, db=0)
        p.run(0x008016, stop=(0x008047,), limit=6000)
        self.assertEqual((p.m, p.ix, p.db, p.d), (8, 8, 6, 0))
        return p

    def test_window_color_setup_partial_save_then_relocated_port_sequence(self):
        p = self.boot()
        p.d = 0xCC8
        p.p |= C | V
        fields = (0xC8, 0xC5, 0x1FA9, 0xC9, 0xCA, 0xCB, 0xCC, 0xCD, 0x1FAC, 0xC2, 0xC6, 0xC1)
        for index, address in enumerate(fields):
            p.put(address, 0x30 + index)
        p.put(0x7FCD4B, 0xA5)
        p.put(0xC7, 0x43)
        p.run(0x03B867, stop=(0x03B8BF,))
        self.assertEqual((p.d, p.db, p.m, p.ix, p.a, p.x, p.y), (0xCC8, 6, 8, 16, 0xFF0F, 0xB55E, 0x8D8))
        self.assertEqual(p.p & (C | N | V | Z), C | V)
        self.assertEqual(p.byte(0xCCB), 2)
        self.assertTrue(all(p.byte(0x8D1 + k) == p.byte(0x06B557 + k) for k in range(7)))
        self.assertEqual([p.byte(0x7FCD40 + k) for k in range(12)], [*range(0x30, 0x3B), 0xA5])
        self.assertEqual([p.byte(a) for a in fields], [0x20, 0, 0x32, 16, 19, 15, 15, 15, 0x38, 0, 0, 19])
        self.assertEqual([(a, v) for a, v in p.writes if 0x62000 <= a <= 0x67FFF], [(0x6212E, 0), (0x6212F, 0)])
        p.d = 0
        p.run(0x7E20FF, stop=(0x7E2137,))
        self.assertEqual(p.writes, [
            (0x62130, 16), (0x62131, 19), (0x62123, 0), (0x62124, 0), (0x62125, 0x20),
            (0x62132, 0x2F), (0x62132, 0x4F), (0x62132, 0x8F), (0x62109, 0), (0x6210C, 0x43)])

    def test_opening_setup_acknowledgement_yield_and_request_wrap(self):
        for vram, palette in ((0, 0), (254, 255), (255, 254)):
            p = self.boot()
            p.put(0x7F5E, 0)
            p.put(0x1FDD, vram)
            p.put(0xA1, palette)
            p.put(0xC1, 0xBBAA, 2)
            p.put(0xCA, 0xB1)
            p.put(0x1FDC, 0x79)
            p.put(0x7EAEFF, 33)
            p.put(0x7EAF10, 44)
            yields = []
            p.run(0x078000, stop=(0x0780CC,), hooks={0x008879: lambda cpu: yields.append(cpu.word(0xC1))})
            self.assertIn(0x7E26AF, p.trace)
            self.assertEqual(yields, [0xBBAA])
            self.assertEqual((p.word(0x1FF8), p.byte(0x1FFA), p.byte(0x1FDC)), (0x24AE, 0x7E, 0))
            self.assertEqual((p.byte(0x1FDD), p.byte(0xA1)), ((vram + 1) & 255, (palette + 1) & 255))
            self.assertEqual((p.byte(0xCA), p.byte(0xC7), p.byte(0xCE), p.byte(0xCF)), (0, 6, 0x78, 9))
            self.assertEqual((p.word(0xC1), p.byte(0xA5E)), (0x505, 1))
            self.assertEqual([p.byte(0x7FF100 + i) for i in range(3)], [17, 6, 0])
            self.assertEqual([p.word(0x9D9 + 4 * i) for i in range(6)], [0] * 4 + [p.word(0x06B11D), p.word(0x06B11F)])
            self.assertEqual(p.word(0x300), 0)
            self.assertTrue(p.word(0x302) == p.word(0x304) == p.word(0x306) != 0)
            self.assertEqual([a for a, v in p.writes if 0x7EAF00 <= a < 0x7EAF10], list(range(0x7EAF0F, 0x7EAEFF, -1)))
            self.assertTrue(all(p.byte(0x7EAF00 + i) == p.byte(0x06B102 + i) for i in range(16)))
            self.assertEqual((p.byte(0x7EAEFF), p.byte(0x7EAF10)), (33, 44))
            self.assertEqual([(a, v) for a, v in p.writes if 0x62000 <= a <= 0x65FFF], [
                (0x64200, 1), (0x64207, 255), (0x64208, 0), (0x64209, 32), (0x6420A, 0),
                (0x64200, 49), (0x62105, 1), (0x62131, 0), (0x64200, 49)])

    def test_opening_scroll_near_long_word_flags_and_destination_guards(self):
        for entry in (0x008BB4, 0x008BB8):
            for last, flags in ((0, Z), (0x0080, 0), (0x8000, N), (0xFFFF, N)):
                p = self.probe(d=0xCC8, m=16, ix=16, p=C | V | N | Z, x=0x41C3, y=0xE244)
                values = (0x1234, 0x5678, 0x9ABC, 0xDEF0, 0x102, last)
                for k, word in enumerate(values):
                    p.put(0x9D8 + 4 * k, 0xA5)
                    p.put(0x9D9 + 4 * k, word, 2)
                    p.put(0x9DB + 4 * k, 0x5A)
                p.put(0xB4, 0x8C)
                p.put(0xC1, 0x14)
                p.run(entry)
                self.assertEqual(tuple(p.word(0xB5 + 2 * k) for k in range(6)), values)
                self.assertEqual((p.byte(0xB4), p.byte(0xC1), p.m, p.ix, p.d, p.db), (0x8C, 0x14, 8, 16, 0xCC8, 6))
                self.assertEqual((p.a, p.x, p.y, p.p & (C | N | Z | V)), (last, 0x41C3, 0xE244, C | V | flags))

    def test_opening_irq_even_odd_compare_consumption_and_port_order(self):
        vram = [(0x61FDD, 0), (0x62115, 0x84), (0x62116, 0), (0x62117, 0x60), (0x64300, 1),
                (0x64301, 0x18), (0x64302, 0), (0x64303, 0xB0), (0x64304, 0x7E), (0x64305, 0),
                (0x64305, 0), (0x64306, 0x28), (0x6420B, 1)]
        palette = [(0x62121, 0), (0x64300, 0), (0x64301, 0x22), (0x64302, 0), (0x64303, 3),
                   (0x64304, 0), (0x64305, 0), (0x64306, 2), (0x6420B, 1), (0xA1, 0)]
        for count, graphics, colors in ((0, 3, 5), (254, 1, 0), (1, 0, 0), (1, 0, 8), (3, 3, 0), (255, 2, 1)):
            p = self.boot()
            for address, value in ((0x1FDC, count), (0x1FDD, graphics), (0xA1, colors), (0xA2, 99), (0x9CE, 5),
                                   (0x4211, 0x80), (0x4212, 0x40), (0xB4, 15), (0xC1, 5), (0xC2, 13),
                                   (0xCF, 9), (0xCB, 0x42), (0xCE, 0x78), (0xC7, 6)):
                p.put(address, value)
            p.put(0x4218, 0x1230, 2)
            p.put(0x421A, 0x5670, 2)
            for i in range(6):
                p.put(0x9D9 + 4 * i, 0x8180 + i * 0x0202, 2)
            p.run(0x008BB4)
            p.d, p.db, p.a, p.x, p.y = 0xCC8, 7, 0xBA98, 0x76, 0x54
            p.run(0x7E24AE, stop=(0x7E2539,))
            self.assertEqual((p.d, p.db, p.a, p.x, p.y, p.m, p.ix), (0xCC8, 7, 0xBA98, 0x76, 0x54, 16, 16))
            odd = count & 1
            self.assertEqual((p.byte(0x9CE), p.byte(0x1FDC), p.byte(0xA2)), (6 - odd, (count + 1) & 255, 99))
            self.assertEqual((p.byte(0x1FDD), p.byte(0xA1)), (0, 0) if odd else (graphics, colors))
            self.assertEqual((p.word(0xA8), p.word(0xAE)), (0x1230, 0x5670) if odd else (0, 0))
            expected = [(0x62100, 15)]
            if odd:
                expected = [(0x62100, 128), (0x6212C, 5), (0x6212D, 13), (0x62105, 9),
                            (0x62132, 0x42), (0x62109, 0x78), (0x6210C, 6)]
                expected += vram if graphics else []
                expected += palette if colors else []
                expected += [(0x6210D + i // 2, 0x80 + i) for i in range(12)]
            expected += [(0x64207, 128), (0x64208, 0), (0x64209, 14 if odd else 190), (0x6420A, 0)]
            observed = [(a, v) for a, v in p.writes if a in (0x61FDD, 0xA1) or 0x62000 <= a <= 0x65FFF]
            self.assertEqual(observed, expected)

    def test_opening_irq_helpers_use_real_boot_addresses_and_preserve_carry(self):
        for entry in (0x7E25A1, 0x7E253A, 0x7E2564):
            source = entry - 0x7E2000 + 0x088000
            self.assertEqual(asm.storage("X3", entry), source)
            self.assertEqual(asm.runtime("X3", source), entry)
            for active in (0, 255):
                p = self.boot()
                p.a, p.x, p.y = 0xCDEF, 3, 0xBC
                p.p |= C | V
                for address in (0x1FDD, 0xA1, 0xC0):
                    p.put(address, active)
                p.run(entry)
                if not active:
                    result, flags = 0xCD00, Z
                elif entry == 0x7E2564:
                    result, flags = 0xCDFF, N
                else:
                    result, flags = (0x2801 if entry == 0x7E25A1 else 0xCD01), 0
                self.assertEqual((p.a, p.x, p.y), (result, 3, 0 if active and entry == 0x7E253A else 0xBC))
                self.assertEqual((p.d, p.db, p.m, p.ix, p.p & (C | V | N | Z)), (0, 6, 8, 8, C | V | flags))

    def test_text_reader_forces_bank_six_and_wraps_y_without_rebase(self):
        for value in (0, 1, 0x80, 0xFF):
            p = Probe(self.image, db=3, d=0xCC8, p=N | Z | C | V, x=0x3F, y=255, a=0xAA55)
            p.put(0xD30, 0x1400, 2)
            p.put(0x14FF, value)
            p.run(0x00E921)
            self.assertEqual((p.a, p.x, p.y, p.d, p.db, p.m, p.ix), (0xAA00 | value, 0x3F, 0, 0xCC8, 6, 8, 8))
            self.assertEqual(p.p & (N | Z | C | V), C | V)
            self.assertEqual(p.word(0xD30), 0x1400)
            self.assertEqual(p.writes, [(0x1FF, 6), (0x1FE, 0x39)])

    def test_text_admission_font_flag_and_word_gate_includes_last_uncleared_byte(self):
        for gate in (0, 1, 256, 257):
            for skip in (False, True):
                p = self.probe(a=0x8B if skip else 0x0B)
                p.run(0x00E97B)
                self.assertEqual((p.word(0x60), p.word(0x62)), (0x101, 0xE624))
                p.put(0x1F75, gate, 2)
                p.put(0x1F38, 0x40)
                p.put(0x1F50, 0x0809, 2)
                p.put(0x6A, 0x2B3A, 2)
                for address, value in ((0xBD, 12), (0xBF, 36), (0x1F4C, 40)):
                    p.put(address, value, 2)
                waits = []

                def grant(cpu):
                    waits.append((cpu.trace[-1], cpu.word(0x1F50)))
                    cpu.put(0x1F38, 0x3F)

                p.run(0x00E624, stop=(0x00E66F,), hooks={0x008162: grant})
                self.assertEqual(waits, [(0xE96C, 0x0809), (0xE633, 0x0809)])
                self.assertEqual((0x00873B in p.trace, p.byte(0xA4)), (not skip, 0 if skip else 8))
                self.assertEqual((p.word(0xBD), p.word(0xBF), p.word(0x1F4C)), (12, 36, 40) if gate else (0, 0, 0))
                self.assertEqual((p.word(0x68), p.word(0x6A), p.word(0x6C), p.word(0x6E)), (0xCBF4, 0x2B3A, 0, 256))
                self.assertEqual((p.byte(0x1F4A), p.word(0x1F50), p.y, p.d, p.db), (1, 0, 0, 0, 6))

    def test_text_thirteen_capsule_pointer_and_terminal_positions_from_real_directory(self):
        receipt = json.loads((asm.ROOT / "docs/parity/x3-capsule-dialogue-source.json").read_text(encoding="utf-8"))
        self.assertEqual([m["message"] for m in receipt["messages"]], [*range(11, 15), 20, *range(64, 72)])

        def drain(cpu):
            cpu.put(0xA5, 0)

        for message in receipt["messages"]:
            selector = message["message"]
            p = self.probe(a=selector)
            p.run(0x00E97B)
            pointer = p.word(0x39C1BC + 2 * selector)
            self.assertEqual(0x390000 | pointer, int(message["address"], 16))
            p.put(0xA0, 0x30)
            p.put(0xA0E, 0x80)
            p.put(0x1FB3, 1)
            p.run(0x00E624, stop=(0x00811B,), hooks={0x008162: drain, 0x00816E: drain}, limit=40000)
            self.assertEqual(p.trace.count(0x00E921), message["length"])
            self.assertEqual(p.word(0x68) + p.y, pointer + message["length"])
            self.assertEqual(p.trace.count(0x00E7B4), 1)
            self.assertEqual((p.byte(0x60), p.word(0x1F50), p.byte(0x1F5E), p.d, p.db), (0, 256, 0, 0, 6))

    def text_stream(self, *commands):
        """The $39 low-WRAM mirror supplies synthetic operands to the real byte reader."""
        p = self.probe()
        p.put(0x68, 0x1400, 2)
        for index, value in enumerate((*commands, 0x82)):
            p.put(0x1400 + index, value)
        for address, value in ((0x60, 1), (0xA0, 0x30), (0x6F, 1), (0x1F47, 1), (0x1F48, 2), (0x1F4A, 1)):
            p.put(address, value)
        return p

    def test_text_upper_marks_escaped_literal_aliases_and_wrap_at_page_end(self):
        for alias in (0, 0x10, 0x20, 0x30):
            p = self.text_stream(0x89, 0xE0, 0x0F, 0xCB, 0x83 | alias, 31, 0x84 | alias, 0xE4, 0x85 | alias, 0xC3,
                                 0x8C | alias, 0x82)
            p.put(0x1F5E, 0x40)
            waits = []
            p.run(0x00E66F, stop=(0x00811B,), hooks={0x00816E: lambda cpu: waits.append(cpu.y)})
            self.assertEqual(waits, [12])
            self.assertEqual((p.word(0x6C), p.byte(0xA5)), (34, 30))
            self.assertEqual([(p.byte(a), p.word(a + 1), p.byte(a + 3), p.word(a + 4)) for a in range(0x600, 0x61E, 6)], [
                (129, 0xFFF, 2, 0x2C49), (129, 0x81F, 2, 0x2CE4), (129, 0x800, 2, 0x2C47),
                (129, 0x820, 2, 0x2CC3), (128, 0x821, 2, 0x2C82)])

    def test_text_newline_carry_into_rebase_and_visibility_update_order(self):
        for base, carry in ((0x0FE0, 0), (0xFFDF, 0), (0xFFE0, 1), (0xFFFF, 1)):
            p = self.text_stream(0x80, *([0x82] if carry else []), 0x8A, 0x8B, 0xAB)
            p.put(0x6A, base, 2)
            p.put(0x1F50, 255)
            signals = []
            p.run(0x00E66F, stop=(0x00811B,), hooks={0x008162: lambda cpu: signals.append(cpu.byte(0x1F50))})
            self.assertEqual(signals, [0, 0xAB])
            self.assertEqual((p.word(0x68), p.word(0x6A), p.y), (0x1401 + carry, 0x800 | ((base + 32) & 0x7FF), 4))

    def test_text_trailing_mark_and_random_command_are_separate_from_spacing(self):
        for glyph, cursor, extra in ((0x41, 0, True), (32, 0, False), (32, 250, True)):
            p = self.text_stream(0x88, 3, glyph)
            p.put(0x1F49, 1)
            p.put(0x9D6, 0xA561, 2)
            p.put(0xA5, cursor)
            p.put(0x5FE, 1)  # $05FE,X reads this byte when the first six-byte addition wraps.
            waits = []
            p.run(0x00E66F, stop=(0x00811B,), hooks={0x00816E: lambda cpu: waits.append(cpu.a & 255)})
            self.assertEqual((p.word(0x6C), p.byte(0xA5)), (1, (cursor + (12 if extra else 6)) & 255))
            self.assertEqual(waits, [3])
            self.assertEqual((p.word(0x9A2), p.word(0x9D6), p.byte(0x9D3)), (2, 0xF051, 2))
            if extra:
                second = 0x600 + ((cursor + 6) & 255)
                self.assertEqual((p.word(second + 1), p.word(second + 4)), (0x821, 0x2B))

    def test_text_batch_old_sign_advance_input_and_start_resampled_after_wait(self):
        for old, first_count in ((0, 2), (1, 1), (2, 2), (128, 1), (255, 1)):
            for advance in (0x80, 0x08):
                p = self.text_stream(0x88, 4, *range(10))
                p.put(0xA0E, advance)
                p.put(0x1F4A, old)
                waits = []

                def resume(cpu):
                    waits.append((cpu.word(0x6C), cpu.a & 255))
                    cpu.put(0xA0F, 0x10)

                p.run(0x00E66F, stop=(0x00811B,), hooks={0x00816E: resume}, limit=2000)
                self.assertEqual(waits, [(first_count, 1 if advance == 0x80 else 4), (first_count + 8, 1)])
                self.assertEqual((p.word(0x9A2), p.word(0x9A4)), (30, 30))

    def test_text_page_wait_then_optional_delay_inputs_and_default_batch_reload(self):
        for held in (False, True):
            p = self.text_stream(0x81, 0x87, 0, 0x88, 0, 1)
            p.put(0xA0F, 0x10)
            waits = []

            def resume(cpu):
                waits.append((cpu.trace[-1], cpu.byte(0x1F51), cpu.y))
                if len(waits) < 4:
                    cpu.put(0xA0F, 0x10 if len(waits) == 3 else 0)
                    cpu.put(0x9CC, 16 if len(waits) == 1 else 0)
                else:
                    cpu.put(0xA0F, 0x10 if held else 0)

            counted = []
            p.run(0x00E66F, stop=(0x00811B,), hooks={0x008162: resume, 0x00816E: lambda cpu: counted.append(cpu.a & 255)})
            self.assertEqual(waits, [(0xE78F, 1, 1), (0xE7A6, 1, 1), (0xE7A6, 1, 1), (0xE8C0, 1, 2)])
            self.assertEqual(counted, [] if held else [0])
            self.assertEqual([p.word(a) for a in (0x604, 0x60A, 0x610, 0x616)], [0x2025, 0x2000, 0x2000, 1])
            self.assertEqual([v for a, v in p.writes if a == 0x61F4A][-3:], [1, 0, 8 if held else 1])

    def test_text_scroll_phase_wait_widths_and_zero_row_count(self):
        for count, slow, suppress in ((1, False, False), (1, True, False), (2, False, True), (0, False, True)):
            p = self.text_stream(0x86, count)
            step = 2 if count else 8
            p.put(0x1F48, step)
            p.put(0x1F4B, int(slow))
            p.put(0x1FB3, int(suppress))
            p.put(0x9CC, 1)
            waits, rows = [], []

            def resume(cpu):
                waits.append((cpu.trace[-1], cpu.m))
                cpu.put(0x9CC, len(waits) + 1)
                if cpu.byte(0xA5):
                    self.assertEqual((cpu.byte(0xA5), cpu.byte(0x600), cpu.byte(0x603)), (68, 128, 64))
                    self.assertTrue(all(cpu.byte(a) == 0 for a in range(0x604, 0x644)))
                    rows.append(cpu.word(0x601))
                    cpu.put(0xA5, 0)
                for a in range(0x604, 0x644):
                    cpu.put(a, 0xFF)

            p.run(0x00E66F, stop=(0x00811B,), hooks={0x008162: resume}, limit=100000)
            total = count or 256
            self.assertEqual(rows, [0x800 | (((8 * i + 224) * 4) & 0x7FF) for i in range(1, total + 1)])
            self.assertEqual((p.word(0xBF), p.word(0x1F4C), p.byte(0x1F4E)), (8 * total, 8 * total, 0))
            polls = (8 // step) * (8 if slow else 1) - 1
            expected = ([(0xE861, 16)] * polls + [(0xE8A7, 8)]) * total
            self.assertEqual(waits, expected if suppress else expected + [(0xE8B7, 8)])

    def test_two_record_opening_full_duration_independent_motion_and_shared_backup(self):
        p = self.probe()
        p.put(0x9E9, 0xAA55, 2)
        p.put(0x9ED, 0x22EE, 2)
        for offset in range(0, 32, 2):
            p.put(0x340 + offset, 0x7FFF - offset, 2)
            p.put(0x360 + offset, 0x1234 + offset, 2)
        timeline = [[], []]

        def admit(cpu):
            for i, record in enumerate((0xA18, 0xA38)):
                x = cpu.byte(record + 2) | (cpu.word(record + 3) << 8)
                y = cpu.byte(record + 5) | (cpu.word(record + 6) << 8)
                self.assertEqual((cpu.word(0xB5 + 4 * i), cpu.word(0xB7 + 4 * i)), (x >> 8, y >> 8))
                timeline[i].append((cpu.byte(record), cpu.byte(record + 8), x, y, cpu.word(0x340 + i * 32)))
            self.assertEqual((cpu.word(0xBD), cpu.word(0xBF)), (0xAA55, 0x22EE))

        p.run(0x0089A8, hooks={0x008879: admit}, limit=220000)
        self.assertEqual((p.trace.count(0x008A40), p.trace.count(0x008BB8)), (150, 150))
        self.assertEqual((p.trace.count(0x04D9A7), p.trace.count(0x04D9CE), p.byte(0xA1)), (1, 244, 244))
        self.assertEqual((p.byte(0x38), p.d, p.db, p.m, p.ix), (4, 0, 6, 8, 8))
        for i, visits in enumerate(timeline):
            delay = 16 + 8 * i
            self.assertEqual(next(j for j, row in enumerate(visits, 1) if not row[0]), 142 + 8 * i)
            self.assertEqual([row[1] for row in visits[:delay + 2]], [1] * delay + [2, 3])
            for cycle in range(4):
                first = delay + 2 + 34 * cycle
                for k in range(1, 22):
                    _, state, x, y, palette = visits[first + k - 1]
                    vx = (0xFFB100 + k * 975) & 0xFFFFFF
                    vy = (0x4700 - k * 1661 + k * (k - 1) // 2 * 80) & 0xFFFFFF
                    self.assertEqual((state, x, y, palette), (3, vx, vy, 0x421 * min(31, 2 * (k - 1))))
                if cycle < 3:
                    self.assertEqual([row[4] for row in visits[first + 22:first + 33]],
                                     [0x421 * (31 - 3 * k) for k in range(11)])
            self.assertEqual(visits[-1], (0, 3, 0xFB, 0x5F, 0x7FFF))
            self.assertEqual([p.word(0x340 + 32 * i + j) for j in range(0, 32, 2)], [0x7FFF - j for j in range(0, 32, 2)])

    def test_opening_inactive_records_and_alternate_delay_seed_return(self):
        p = self.probe(d=0xD18)
        p.put(0x9E1, 0x1234, 2)
        p.put(0xA18, 1)
        p.put(0xA20, 5)
        p.put(0xA27, 0)
        p.run(0x008A40)
        self.assertEqual((p.byte(0xA20), p.byte(0xA27)), (5, 255))
        self.assertEqual((p.d, p.a, p.p & (N | Z | C | V)), (0xD18, 0xA58, C))
        p.put(0xA27, 1)
        for state in (6, 7, 3):
            p.run(0x008A40)
            self.assertEqual((p.byte(0xA20), p.word(0x9E1)), (state, 0x1234))
        self.assertEqual((p.word(0x9D9), p.word(0x9DD), p.byte(0xA29)), (0xFFB1, 71, 31))
        self.assertNotIn(0x04D9CE, p.trace)

    def test_opening_palette_block_recomputed_from_immutable_source_all_legal_amounts(self):
        p = self.probe(a=0xF802, y=32, d=0xA18)
        colors = [((i * 3 & 31) | ((31 - i) << 5) | ((i * 7 & 31) << 10) | 0x8000) for i in range(16)]
        for i, value in enumerate(colors):
            p.put(0x340 + i * 2, value, 2)
        p.run(0x04D9A7)
        self.assertEqual((p.word(0x8C0), p.x, p.y, p.d, p.db, p.m, p.ix), (64, 96, 32, 0xA18, 6, 8, 8))
        p.put(0x8C0, 96)
        p.put(0xA1, 255)
        for amount in reversed(range(32)):
            p.a = 0xC300 | amount
            p.run(0x04D9CE)
            self.assertEqual(p.byte(0xA1), 31 - amount)
            self.assertEqual([p.word(0x880 + 2 * k) for k in range(16)], colors)
            for index, value in enumerate(colors):
                result = sum(max(0, ((value >> shift) & 31) - amount) << shift for shift in (0, 5, 10))
                self.assertEqual(p.word(0x360 + 2 * index), result)

    def test_options_display_mask_priority_all_inputs_and_transfer_cursor_wrap(self):
        for mask in range(256):
            p = self.probe(a=0xAA00 | mask, p=N | Z | C | V)
            p.put(0xA5, mask)
            p.put(0x10, 0x0EC1, 2)
            p.run(0x00EC41)
            label = 8 - mask.bit_length()
            end = (mask + 16) & 255
            self.assertEqual((p.x, p.y, p.byte(0), p.byte(0xA5), p.a), (mask, 6 * label, label, end, 0xAA00 | end))
            flags = (C if mask >= 240 else 0) | (V if 112 <= mask < 128 else 0) | (N if end >= 128 else Z if not end else 0)
            self.assertEqual(p.p & (C | V | N | Z), flags)
            base = 0x600 + mask
            self.assertEqual((p.byte(base), p.word(base + 1), p.byte(base + 3)), (0x90, 0xEC1, 12))
            for k in range(6):
                self.assertTrue(p.byte(base + 4 + 2 * k) == p.byte(0x06B66A + label * 6 + k))
                self.assertEqual(p.byte(base + 5 + 2 * k), 0x34)

    def test_options_stable_binding_rows_refresh_and_swap_before_gameplay_mapping(self):
        defaults = [0x40, 0x80, 0x20, 8, 4, 1]
        buttons = (0x4000, 0x8000, 0x80, 0x20, 0x10, 0x1000)
        for row in range(6):
            p = self.probe()
            for index, value in enumerate(defaults):
                p.put(0x7EFFC0 + index, value)
            other = (row + 1) % 6
            p.put(0x7EFF80, row)
            p.put(0xAC, buttons[other], 2)
            p.put(0x7EFF86, 2)
            p.run(0x00EA2F, stop=(0x00EB71,))
            expected = defaults.copy()
            expected[row], expected[other] = defaults[other], defaults[row]
            self.assertEqual([p.byte(0x7EFFC0 + k) for k in range(6)], expected)
            self.assertEqual([p.word(0x601 + 16 * k) for k in range(6)], [0x933 + 32 * k for k in range(6)])
            self.assertEqual((p.a, p.x, p.y, p.byte(0xA5), p.byte(0x7EFF86)), (0x960, 80, (8 - expected[-1].bit_length()) * 6, 96, 1))
            self.assertEqual(p.p & (N | Z | C | V), 0)
            p.put(0xA8, buttons[other], 2)
            p.run(0x00E49E)
            self.assertEqual((p.word(0xA0E), p.word(0xA12)), (buttons[row], buttons[row]))
            p.run(0x00E49E)
            self.assertEqual((p.word(0xA10), p.word(0xA12)), (buttons[row], 0))
            p.put(0xA5, 0)
            p.put(0xAC, 0, 2)
            p.run(0x00EA2F, stop=(0x00EB71,))
            self.assertEqual((p.byte(0xA5), p.byte(0x7EFF86)), (96, 0))
            self.assertNotIn(0xEB6A, p.trace)

    def test_options_repeat_arms_then_forty_polls_and_four_more(self):
        p = self.probe()
        p.put(0x7EFF80, 4)
        p.put(0xA9, 12)
        p.run(0x00ECAA)
        self.assertEqual((p.byte(0x7EFF84), p.byte(0x7EFF85), p.byte(0x7EFF80)), (2, 40, 4))
        p.put(0xAB, 12)
        for poll in range(1, 45):
            p.run(0x00ECAA)
            row = 4 if poll < 40 else 3 if poll < 44 else 2
            self.assertEqual((p.byte(0x7EFF80), p.byte(0x7EFF85)), (row, 40 - poll if poll < 40 else 4 - poll % 4))
        p.put(0xA9, 4)
        p.put(0xAB, 8)
        p.run(0x00ECAA)
        self.assertEqual((p.byte(0x7EFF84), p.byte(0x7EFF85)), (0, 4))
        p.run(0x00ECAA)
        p.put(0xAB, 4)
        p.put(0x7EFF85, 1)
        p.run(0x00ECAA)
        self.assertEqual((p.byte(0x7EFF80), p.byte(0x7EFF85)), (3, 4))

    def test_options_movement_label_schedule_and_fresh_direction_priority(self):
        for mode in (0xF7, 0xF8):
            for old in range(8):
                for edge, step in ((0x0C, 1), (0x08, -1)):
                    p = self.probe()
                    p.put(0x7EFF80, old)
                    p.put(0x7EFFCA, mode)
                    p.put(0x7EFF84, 0x0302, 2)
                    p.put(0xAD, edge | 0x51)
                    requests, yields = [], []
                    p.run(0x00EA2F, stop=(0x00EAC8,), hooks={
                        0x008691: lambda cpu: requests.append(cpu.a & 255),
                        0x008162: lambda cpu: yields.append(len(requests))})
                    row = (old + step) % 8
                    self.assertEqual((p.byte(0x7EFF80), p.byte(0x7EFF81), p.word(0x7EFF84)), (row, old, 0x0302))
                    self.assertEqual((p.byte(0x7EFFCA), p.byte(0x9D3)), (mode, 0))
                    groups = {0: (26, 29), 5: (26, 29), 6: (23, 32), 7: (23, 29)}.get(row, ())
                    base = [35, 37, 39, 41, 43, 45, 49 if mode == 0xF7 else 51, 47]
                    self.assertEqual(requests, [r + k for r in groups for k in range(3)] + [base[old], base[row] + 1])
                    self.assertEqual(yields, [1, 2, 3, 4, 5, 6, 8] if groups else [2])

    def test_options_mode_select_requires_horizontal_and_two_separate_waits(self):
        for mode in (0, 0xF7, 0xF8):
            for horizontal in range(4):
                p = self.probe()
                p.put(0x7EFF80, 6)
                p.put(0x7EFFCA, mode)
                p.put(0xAD, horizontal | 0x50)
                waits = []
                p.run(0x00EA2F, stop=(0x00EB80, 0x00EBA2, 0x00EBBC), hooks={
                    0x008162: lambda cpu: waits.append((cpu.byte(0x7EFFCA), cpu.byte(0x9D3)))})
                if not horizontal:
                    self.assertEqual(waits, [(mode, 0)])
                else:
                    next_mode = 0xF8 if mode == 0xF7 else 0xF7
                    self.assertEqual(waits, [(mode, 2), (next_mode, 4)])
                    self.assertEqual((p.word(0x9A2), p.word(0x9A4), p.byte(0xA5)), (0xCF0, next_mode, 20))

    def test_options_enter_through_prologue_move_up_then_confirm_and_restore(self):
        for confirm in (0x1000, 0x4000, 0x80):
            p = self.probe(d=0xCC8, p=C | V | Z | N)
            status = p.p
            p.put(0x7EFF80, 4)
            p.put(0x7EFF84, 0x012202, 3)
            p.put(0xAD, 8)
            waits = []

            def drain(cpu):
                waits.append((cpu.trace[-1], cpu.byte(0xA5)))
                cpu.put(0xA5, 0)
                if cpu.trace[-1] == 0xEAC5:
                    cpu.put(0xAC, confirm, 2)

            # $86F5 tail-jumps into the scheduler. The resource groups and palette are external to this probe.
            ignore = lambda cpu: None
            p.run(0x00E9AA, stop=(0x008641,), hooks={0x0086F5: ignore, 0x008162: drain, 0x00816E: ignore,
                                                    0x00B47A: ignore, 0x01805B: ignore}, limit=7000)
            self.assertEqual(waits[:2], [(0xE9E9, 112), (0xE9EF, 96)])
            self.assertEqual(waits[-1], (0xEAC5, 24))
            self.assertEqual((p.byte(0x7EFF80), p.word(0x7EFF84), p.byte(0x7EFF86)), (7, 0, 0))
            self.assertEqual((p.word(0x9A2), p.word(0x9A4)), (0x4F6, 0xF1))
            self.assertEqual((p.d, p.db, p.p, p.s), (0xCC8, 6, status, 0x1FF))

    def test_stage_end_screen_work_clear_then_live_inventory_to_two_bounded_lists(self):
        for flags in (0, 1):
            p = self.probe(d=0x1E58)
            for address in range(0x1E58, 0x1E9A):
                p.put(address, 0xFE)
            p.put(0x7EFFCA, 0xA3)
            p.put(0x7EFFDB, 0xA4)
            for address, value in ((0x1FB2, 0xC0), (0x1FBC, 64), (0x1FC2, 64), (0x1FD1, 1), (0x1FD3, 1),
                                   (0x1FD4, 5), (0x1FD7, 0x13), (0x1FD8, 0x22)):
                p.put(address, value * flags)
            inventory = [p.byte(k) for k in range(0x1FAE, 0x1FD9)]
            p.run(0x00EF27, stop=(0x00EF41,), limit=17000)
            self.assertEqual((p.d, p.db, p.m, p.ix, p.x), (0x1E58, 6, 8, 8, 255))
            self.assertEqual((p.p & (N | Z | C | V), p.word(0x1E58)), (N, 0x201))
            self.assertEqual(inventory, [p.byte(k) for k in range(0x1FAE, 0x1FD9)])
            self.assertEqual(p.trace.count(0x04BE35), 1)
            for site in (0xEFD7, 0xF01C, 0xF031, 0xF047, 0xF05E, 0xF076):
                self.assertEqual(p.trace.count(site), 8)
            for address in (0x1E64, 0x7EFFCB):
                writes = [a for a, v in p.writes if address <= a < address + 16]
                self.assertEqual(writes[-16:], list(range(address + 15, address - 1, -1)))
                self.assertTrue(all(p.byte(address + k) < 8 for k in range(16)))
            self.assertEqual((p.byte(0x7EFFCA), p.byte(0x7EFFDB)), (0xA3, 0xA4))
            # The displayed selector is recomputed from the local choice. Keep all presentation data private.
            p.run(0x00F322, hooks={0x04B967: lambda cpu: self.assertTrue(
                cpu.a & 255 == cpu.byte(0x7EFFCB + cpu.byte(cpu.d + 11)))}, limit=3000)
            self.assertEqual(p.trace.count(0x00F3A5), 16)

    def test_grid_records_keep_saved_positions_and_full_bucket_does_not_stop_callbacks(self):
        p = self.probe(d=0x1E58, p=C | N | Z | V, m=16, ix=16, x=0x1234, y=0xEDCB)
        status = p.p
        p.put(0x1A18, 0x1357, 2)
        p.put(0xE9, 31)
        p.put(0x780, 0x7564, 2)
        p.run(0x00F322, limit=3000)
        self.assertEqual((p.d, p.db, p.p, p.a, p.m, p.ix), (0x1E58, 6, status, 0x1A18, 16, 16))
        self.assertEqual((p.byte(0xE9), p.word(0x77E), p.word(0x780), p.word(0x1A18)), (32, 0x1818, 0x7564, 0x1357))
        self.assertEqual([p.trace.count(k) for k in (0x00F33E, 0x04B967, 0x02D636, 0x02D69B)], [16, 16, 16, 1])
        for index in range(16):
            d = 0x1818 + 32 * index
            self.assertEqual([p.byte(d + j) for j in (0, 1, 7, 11, 14, 22)], [0, 1, index // 4, index, 0x81, 0x55])
            self.assertEqual((p.word(d + 5), p.word(d + 8)), (56 + 48 * (index % 4), 35 + 40 * (index // 4)))
        p.put(0x181D, 0x300, 2)
        p.put(0xE9, 0)
        p.run(0x00F322, limit=2500)
        self.assertEqual((p.word(0x181D), p.byte(0x1826), p.byte(0xE9)), (0x300, 0, 15))
        self.assertEqual([p.word(0x740 + i * 2) for i in range(15)], list(range(0x1838, 0x1A18, 32)))
        self.assertNotIn(0x00F342, p.trace)
        self.assertEqual(p.trace.count(0x04B967), 16)

    def test_grid_local_choices_override_and_separate_prompt(self):
        p = self.probe(d=0x1E58, p=C | V)
        status = p.p
        for choice in range(8):
            visits = []

            def assign(cpu):
                i = (cpu.d - 0x1818) // 32
                selection = cpu.byte(0x06B719 + i * 8 + choice)
                self.assertTrue(cpu.a & 255 == selection < 8)
                self.assertEqual(cpu.byte(cpu.d + 17), 0x30 | cpu.byte(0x06B711 + selection))
                visits.append(cpu.d)

            for index in range(16):
                p.put(0x1E64 + index, choice)
            p.run(0x00F322, hooks={0x04B967: assign, 0x02D636: lambda cpu: visits.append(-cpu.d)}, limit=2000)
            self.assertEqual(visits, [s for d in range(0x1818, 0x1A18, 32) for s in (d, -d)])
        for selector, gate in ((5, 0), (8, 1), (5, 0x80)):
            p.put(0x1E98, selector)
            p.put(0x1E99, gate)
            if gate:
                overrides = []
                p.run(0x00F322, hooks={0x04B967: lambda cpu: overrides.append((cpu.a & 255, cpu.byte(cpu.d + 17))),
                                      0x02D636: lambda cpu: None})
                self.assertEqual(overrides, [(selector, 0x38)] * 16)
                self.assertNotIn(0x00F399, p.trace)
            p.put(0x1A1C, 99)
            calls = []
            p.run(0x00F3FF, hooks={0x04B967: lambda cpu: calls.append(cpu.a & 255),
                                   0x02D636: lambda cpu: calls.append(cpu.byte(cpu.d + 17))})
            alternate = gate and selector != 8
            self.assertEqual(calls, [12 if alternate else 10, 0x3E])
            self.assertEqual((p.byte(0x1A1C), p.word(0x1A1D), p.word(0x1A20)), (0, 128 if alternate else 78, 195))
            self.assertEqual((p.d, p.db, p.p), (0x1E58, 6, status))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
    def test_x2_x3_shared_grid_geometry_and_palette_initialization_have_different_admission(self):
        x2 = asm.load_game("X2")
        for x3start, x2start, size in ((0x00F33E, 0x00F434, 43), (0x00F3AE, 0x00F4A4, 54)):
            self.assertTrue(asm.read(self.image, x3start, size) == asm.read(x2, x2start, size))
        positions = []
        for game, grid, init, advance, waits in ((x2, 0xF418, 0xF4A4, 0xF4DA, 6),
                                                  (self.image, 0xF322, 0xF3AE, 0xF3E4, 10)):
            p = Probe(game, db=6)
            p.run(grid, limit=3000)
            positions.append([(p.word(d + 5), p.word(d + 8), p.byte(d + 11)) for d in range(0x1818, 0x1A18, 32)])
            p.run(init)
            p.run(advance, limit=2000)
            p.run(advance, limit=2000)
            self.assertEqual(p.byte(0x1A39), 4 if game is x2 else 2)
            if game is not x2:
                p.put(0x9DD, 0x100, 2)
                p.put(0x9E0, 0x100, 2)
                p.run(advance)
            self.assertEqual((p.byte(0x1A4B), p.byte(0x1A6B)), (waits, waits))
        self.assertEqual(*positions)

    def test_palette_pair_health_seed_increment_wrap_and_duplicate_index_width(self):
        p = self.probe(d=0x1E58, ix=16, m=16, x=0xABCD, y=0xBBBB, p=C | V)
        p.put(0x9FF, 99)
        for record, old in ((0x1A38, 255), (0x1A58, 2)):
            p.put(record, old)
            p.put(record + 1, 0xFFFF, 2)
            p.put(record + 12, 0x1234, 2)
        p.run(0x00F3AE)
        self.assertEqual((p.d, p.db, p.a, p.m, p.ix, p.x, p.y), (0x1E58, 6, 0x1A4A, 8, 16, 0xABCD, 0xBBBB))
        self.assertEqual((p.p & (C | V | Z | N), p.byte(0x9FF)), (C | V, 1))
        for record, active, key in ((0x1A38, 0, 0x4933), (0x1A58, 3, 0x4A33)):
            self.assertEqual((p.byte(record), p.word(record + 1), p.word(record + 10), p.word(record + 12)),
                             (active, 0, key, 0x1234))
        for duplicate in (0x49, 0x4A):
            p = self.probe()
            p.put(0x1818, 0x100, 2)  # High byte alone is enough for the admission scan.
            p.put(0x1822, (duplicate << 8) | 0x33, 2)
            p.run(0x00F3AE)
            p.run(0x00F3E4)
            self.assertEqual((p.trace.count(0x02FE6C), p.trace.count(0x02D917)), (2, 1))
            self.assertEqual((p.word(0x1A38), p.word(0x1A58)), (0, 0x281) if duplicate == 0x49 else (0x281, 0))
            self.assertEqual((p.d, p.db, p.m, p.ix), (0, 6, 8, 8 if duplicate == 0x49 else 16))

    def test_palette_pair_half_open_bounds_initialization_and_running_clock(self):
        for axis, limit in ((0x9DD, 0x16FF), (0x9E0, 0x8FF)):
            p = self.probe(d=0x1E58)
            p.run(0x00F3AE)
            p.run(0x00F3E4)
            self.assertEqual((p.word(0x1A38), p.word(0x1A58)), (0x281, 0x281))
            p.put(0x9DD, 256, 2)
            p.put(0x9E0, 256, 2)
            for coordinate, health, gate in ((255, 1, 0), (limit, 1, 0), (256, 128, 0), (256, 1, 128)):
                p.put(axis, coordinate, 2)
                p.put(0x9FF, health)
                p.put(0x1F5F, gate)
                p.run(0x00F3E4)
                self.assertEqual((p.byte(0x1A39), p.byte(0x1A59), p.byte(0xA1)), (2, 2, 0))
            p.put(axis, limit - 1, 2)
            p.put(0x1F5F, 0)
            p.put(0x1F2C, 1)
            p.run(0x00F3E4)
            self.assertEqual((p.byte(0x1A39), p.byte(0x1A59), p.byte(0xA1)), (4, 4, 2))
            self.assertEqual([a & 65535 for a, _ in p.writes if 0x300 <= a & 65535 < 0x400],
                             [*range(0x3B8, 0x3BE), *range(0x3C2, 0x3CA)])
            p.run(0x00F3E4)
            self.assertEqual((p.byte(0x1A4B), p.byte(0x1A6B), p.byte(0xA1)), (10, 10, 2))
            p.put(0x1F2C, 0)
            for tick in range(1, 41):
                p.run(0x00F3E4)
                elapsed = tick // 10
                displacement = 3 * (elapsed % 4)
                self.assertEqual((p.word(0x1A4C), p.word(0x1A6C)), (0x862E + displacement, 0x863F + displacement))
                self.assertEqual((p.byte(0x1A4B), p.byte(0x1A6B), p.byte(0xA1)), (10 - tick % 10, 10 - tick % 10, 2 + 2 * elapsed))
            p.put(0x1A4B, 1)
            p.run(0x00F3E4)
            self.assertEqual((p.byte(0x1A4B), p.byte(0x1A6B), p.byte(0xA1)), (10, 9, 11))


if __name__ == "__main__":
    unittest.main()
