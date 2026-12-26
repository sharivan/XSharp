"""Bounded execution of X3 USA calls from the first review queue.

These fixtures check local instructions, flags, WRAM and requested writes. They
do not execute a scene, emulate the CX4 or PPU, or certify XSharp parity.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe


def values(cpu, start, count):
    return [cpu.byte(start + i) for i in range(count)]


def occupy(cpu, free=()):
    """Fill the forty small-effect records except the specified indices."""
    for i in range(40):
        if i not in free:
            cpu.put(0x1818 + 0x20 * i, 1)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3SharedQueueTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    def test_fixed_color_keeps_high_bits_and_does_not_decrement_the_route(self):
        for value, flags in ((0, Z), (31, 0), (0xE1, N)):
            with self.subTest(value=value):
                p = self.probe(d=0xD18, a=0x72A5, x=7, y=9, p=C | V)
                p.put(0xD4D, value)
                p.put(0x35, 0x55)
                p.run(0x01819A)
                self.assertEqual(p.writes, [(0x0600CB + i, value) for i in range(3)])
                self.assertEqual((p.a, p.x, p.y, p.d, p.db), (0x7200 | value, 7, 9, 0xD18, 6))
                self.assertEqual(p.p & (C | V | N | Z), C | V | flags)

    def test_fixed_color_writes_zero_before_negative_exit(self):
        p = self.probe(d=0xD18)
        p.put(0xD4D, 31)
        p.put(0xD3, 8)
        for intensity in range(31, -1, -1):
            p.run(0x80C052)
            self.assertEqual(values(p, 0xCB, 3), [intensity] * 3)
            self.assertEqual(p.byte(0xD4D), (intensity - 1) & 255)
            self.assertEqual(p.byte(0xD3), 8)
        p.run(0x80C052)
        self.assertNotIn(0x01819A, p.trace)
        self.assertEqual((p.byte(0xD3), p.byte(0xD4D)), (10, 255))

    def test_palette_snapshot_skips_the_middle_and_restores_status(self):
        for ix in (8, 16):
            p = self.probe(d=0xD58, p=C | V | N, ix=ix)
            for addr in range(0x31F, 0x4C1):
                p.put(addr, addr * 3)
            before = p.p
            p.run(0x02DFF7)
            expected = [(0x7FC840 + addr, (addr * 3) & 255) for addr in range(0x320, 0x4C0)
                        if addr < 0x400 or addr >= 0x480]
            self.assertEqual([(addr, v) for addr, v in p.writes if addr >= 0x7F0000], expected)
            self.assertEqual((p.db, p.d, p.p, p.a), (6, 0xD58, before, 0xFFFF))
            self.assertEqual((p.x, p.y), (0xC0, 0) if ix == 8 else (0x4C0, 0xCD00))

    def test_refill_uses_live_second_row_and_distinct_first_word_bounds(self):
        for start, stop, first in ((0x05AF8C, 0x05AFBD, 0x456), (0x13DAE7, 0x13DB18, 0x7FFF)):
            with self.subTest(start=hex(start)):
                p = self.probe(d=0xD18)
                p.put(0x7FCB60, 0x123, 2)
                p.put(0x7FCCC0, 0x765, 2)
                p.put(0x480, 0x456, 2)
                p.run(start, stop=(stop,))
                self.assertEqual((p.pc, p.word(0x7FC960), p.word(0x7FCAC0)), (stop, 0x123, 0x456))
                self.assertEqual(p.word(0x480), first)
                self.assertEqual([p.word(a) for a in range(0x482, 0x4C0, 2)], [0x7FFF] * 31)
                self.assertEqual(p.byte(0xA1), 1)

    def test_dismount_immediate_bit_only_sets_z(self):
        for held in (0, 8, 0x80, 0x88):
            for edge in (0, 0x40, 0x80, 0xC0):
                p = self.probe(d=0xCC8, p=C | V, a=0x5A00)
                p.put(0xCFF, held)
                p.put(0xD03, edge)
                p.run(0x03A25C)
                last = edge if held & 8 else held
                match = bool(held & 8 and edge & 0x80)
                self.assertEqual((p.a, p.writes), (0x5A00 | last, []))
                self.assertEqual(p.p & (C | V | N | Z), C | V | (last & N) | (0 if match else Z))
                self.assertEqual(0x03A262 in p.trace, bool(held & 8))

    def test_all_dismount_call_sites_queue_or_skip_the_same_action(self):
        for site in (0x0396AD, 0x039711, 0x039782, 0x03987B, 0x03996C, 0x039A1B,
                     0x039A94, 0x039B76, 0x039BEB, 0x039DB9, 0x039E7C, 0x039F13):
            for jump in (0, 0x80):
                with self.subTest(site=hex(site), jump=jump):
                    p = self.probe(d=0xCC8)
                    p.put(0xCCA, 0x0224, 2)
                    p.put(0xCFF, 8)
                    p.put(0xD03, jump)
                    p.run(site, stop=(site + 10,))
                    self.assertIn(0x03A25C, p.trace)
                    self.assertEqual(p.pc, 0x03A276 if jump else site + 10)
                    self.assertEqual(p.word(0xCCA), 0x16 if jump else 0x0224)

    def test_swimming_shot_can_allocate_before_dismount(self):
        for active, expected in ((0, 2), (5, 2), (6, 0)):
            p = self.probe(d=0xCC8)
            p.put(0xCCA, 0x0224, 2)
            p.put(0xCFF, 0xC8)  # Held Up, Shot and Jump.
            p.put(0xD03, 0xC0)  # Newly pressed Shot and Jump.
            p.put(0xD13, 3)  # Frog.
            p.put(0xD14, 1)
            p.put(0xD15, active)
            p.run(0x039860)
            self.assertEqual(p.word(0xCCA), 0x16)
            self.assertEqual(p.byte(0xD15), active + expected)
            self.assertEqual([p.byte(addr) for addr in (0x10E2, 0x1122)],
                             [0x24, 0x24] if expected else [0, 0])
            self.assertEqual(0x03A301 in p.trace, expected > 0)
            if expected:
                self.assertLess(p.trace.index(0x03A301), p.trace.index(0x03A25C))
                self.assertEqual([p.byte(a) for a in (0x10E3, 0x1123)], [1, 0])

    def test_dialogue_request_uses_byte_arguments_and_tests_both_vacancy_bytes(self):
        p = self.probe(d=0xD18, a=0xAB50)
        p.put(0x1819, 2)  # First activity byte is zero, mode is not.
        p.put(0xC1, 0x17)
        for a in range(1, 10, 2):
            p.put(a, 0x77)
        p.run(0x03AFBA)
        self.assertEqual([p.byte(a) for a in range(1, 10, 2)], [0x77] * 5)
        self.assertEqual((p.word(0x1818), p.word(0x1838), p.byte(0x1842)), (0x200, 1, 0x2A))
        self.assertEqual(values(p, 0x183C, 5), [0x80, 0x30, 0x50, 0x60, 0x20])
        self.assertEqual((p.byte(0x7FCD4B), p.byte(0xC1)), (0x17, 0x13))
        self.assertEqual((p.byte(0x1F4F), p.byte(0x1F3F)), (1, 0x80))
        self.assertEqual((p.a & 255, p.x, p.p & Z), (1, 0x38, Z))

    def test_dialogue_exhaustion_clears_only_status_bit_zero(self):
        for initial in (0, 1, 0x81):
            p = self.probe(d=0xD18, a=0x18)
            occupy(p)
            p.put(0x1F3F, initial)
            p.put(0xC1, 0x17)
            p.put(0x7FCD4B, 0xD5)
            p.run(0x03AFBA)
            self.assertEqual((p.byte(0x1F4F), p.byte(0x1F3F)), (0, initial & 0xFE))
            self.assertEqual((p.byte(0x7FCD4B), p.byte(0xC1)), (0xD5, 0x17))
            self.assertEqual((p.x, p.a & 255, p.p & Z), (0x18, 1, 0 if initial & 1 else Z))

    def test_dialogue_geometry_open_equality_and_first_single_extent_close(self):
        p = self.probe(d=0x1818, a=0x18)
        p.run(0x03AFBA)
        # Start the opening controller with zero extents and no other actors.
        p.put(0x1819, 1)
        for visit in range(1, 98):
            p.run(0x02FAF0)
            self.assertEqual(values(p, 0x1832, 2), [min(96, visit), min(32, visit)])
            self.assertEqual(0x00E97B in p.trace, visit == 97)
            self.assertEqual(p.byte(0x181A), 2 if visit == 97 else 0)
        # Text playback is outside the probe. Enter closing with resources free.
        p.put(0x181A, 4)
        for visit in range(1, 34):
            p.run(0x02FB26)
            self.assertEqual(values(p, 0x1832, 2), [96 - visit, max(0, 32 - visit)])
            self.assertEqual(p.byte(0x181A), 6 if visit == 33 else 4)
        self.assertEqual(p.byte(0x1F3F) & 0x80, 0)

    def test_display_snapshot_partial_save_and_immediate_ports(self):
        locations = [0xC8, 0xC5, 0x1FA9, 0xC9, 0xCA, 0xCB, 0xCC, 0xCD, 0x1FAC, 0xC2, 0xC6, 0xC1]
        p = self.probe(d=0xD58, p=C | V, a=0xCE00)
        for i, addr in enumerate(locations):
            p.put(addr, 0x10 + i)
        p.run(0x048C7F)
        self.assertEqual(values(p, 0x7FCD40, 12), list(range(0x10, 0x1C)))
        for i, addr in enumerate(locations):
            p.put(addr, 0x80 + i)
        p.run(0x048C86)
        expected = list(range(0x80, 0x8B)) + [0x1B]
        self.assertEqual(values(p, 0x7FCD40, 12), expected)
        for addr in locations:
            p.put(addr, 0)
        p.put(0xC7, 0x33)
        p.run(0x048CD4)
        self.assertEqual([p.byte(addr) for addr in locations], expected)
        self.assertEqual(p.byte(0xC7), 0x33)
        self.assertEqual([(a, b) for a, b in p.writes if a & 0xFFFF >= 0x2100],
                         [(0x06212E, 0x82), (0x06212B, 0x88)])
        self.assertEqual((p.a, p.d, p.p & (C | V | N | Z)), (0xCE88, 0xD58, C | V | N))

    def test_dialogue_cleanup_can_skip_restore_or_clear_a_restored_bit(self):
        for continuation in (False, True):
            p = self.probe(d=0x1818)
            p.put(0x1818, 1)
            p.put(0x1F5F, 4 if continuation else 0)
            p.put(0x7FCD4B, 0x17)
            p.put(0xC1, 0x07)
            p.run(0x02FB9D)
            self.assertEqual(0x048CD4 in p.trace, not continuation)
            self.assertEqual(p.byte(0xC1), 0x07 if continuation else 0x13)
            self.assertEqual(p.byte(0x1F5F), 12 if continuation else 0)
            self.assertEqual(p.word(0x1818), 0)

    def test_drill_waying_both_axes_use_the_longer_bound_even_across_wrap(self):
        for axis in (5, 8):
            for delta in (-65, -64, 319, 320):
                for b in (0x0100, 0xA900):
                    with self.subTest(axis=axis, delta=delta, b=b):
                        d = 0x1218
                        p = self.probe(d=d, a=b | 0x40, x=0x52, y=0x53, p=C)
                        for part, camera in ((5, 0x1E5D), (8, 0x1E60)):
                            p.put(camera, 0xFFF0, 2)
                            p.put(d + part, 0xFFF0 + (delta if axis == part else 0), 2)
                        p.put(d + 0x12, 6)
                        p.put(d + 0xE, 0x5AFF, 2)
                        p.run(0x02D5DA)
                        inside = -64 <= delta < 320
                        self.assertEqual([p.word(i) for i in (0, 2, 4)], [64, 352, 384])
                        self.assertEqual(p.word(d + 14), 0x5A81 if inside else 0x5A00)
                        self.assertEqual((p.word(0x800), p.byte(0xEC)), (d, 1) if inside else (0, 0))
                        self.assertEqual((p.x, p.y, p.p & C), (0 if inside else 0x52, 0x53, 0 if inside else C))
                        self.assertEqual(0x02D603 in p.trace, inside or axis == 8)

    def test_drill_waying_queue_full_keeps_the_contact_marker(self):
        for priority, count, base in ((6, 0xEC, 0x800), (8, 0xED, 0x840), (0x80, 0xE8, 0x700)):
            for initial in (31, 32):
                p = self.probe(d=0x1218, a=0x140)
                p.put(0x122A, priority)
                p.put(0x1220, 319, 2)
                p.put(count, initial)
                p.put(base + 64, 0x3456, 2)
                p.run(0x02D5DA)
                self.assertEqual((p.byte(0x1226), p.byte(count), p.word(base + 64)), (0x81, 32, 0x3456))
                self.assertEqual((p.word(base + 62), p.p & (C | Z)), (0x1218, 0) if initial == 31 else (0, C | Z))
        p = self.probe(d=0x1218, a=0x140)
        p.put(0x122A, 12)
        p.run(0x02D5DA)
        self.assertEqual((p.pc, p.byte(0x1226), values(p, 0xE8, 6)), (0x02D68E, 0x81, [0] * 6))

    def test_rolling_rock_stationary_smoke_uses_sixteen_signed_pairs(self):
        offsets = [(24, 0), (-24, 0), (0, 24), (0, -24), (13, 6), (20, 20), (-20, -20), (20, -20),
                   (-20, 20), (11, 4), (-9, -4), (5, -6), (0, 24), (-9, 8), (3, 1), (19, 1)]
        for index, (dx, dy) in enumerate(offsets):
            p = self.probe(d=0xD18, y=index)
            p.put(0xD1D, 5, 2)
            p.put(0xD20, 0xFFFC, 2)
            for i in range(2, 32):
                p.put(0x1818 + i, 0x55)
            p.put(0x182A, 12)
            p.run(0x02E572)
            self.assertEqual(values(p, 0x1818, 5), [1, 1, 16, 0, 0x55])
            self.assertEqual((p.word(0x181D), p.byte(0x181F), p.word(0x1820)),
                             ((5 + dx) & 0xFFFF, 0x55, (0xFFFC + dy) & 0xFFFF))
            self.assertEqual(values(p, 0x1829, 8), [0x24, 12, 6, 0x8E, 0xA9, 0x17, 0x83, 0])
            self.assertEqual(values(p, 0x1832, 6), [0] * 6)
            self.assertEqual((p.a & 255, p.x, p.y, p.d, p.db), (0x80, 0x45, 2, 0xD18, 6))
            self.assertEqual(p.p & C, C if (dy & 0xFFFF) >= 4 else 0)

    def test_rolling_rock_inherited_priority_can_suppress_every_queue_append(self):
        p = self.probe(d=0xD18)
        p.put(0x182A, 12)
        p.run(0x02E572)
        p.d = 0x1818
        for visit in range(1, 25):
            p.run(0x02F35B)
            self.assertEqual((p.pc, p.byte(0x1826), p.byte(0x1827)),
                             (0x02D68E, 0x81, 0x80 if visit == 24 else 0))
            self.assertEqual(values(p, 0xE8, 6), [0] * 6)
        p.run(0x02F35B)
        self.assertEqual((p.pc, p.word(0x1818), p.byte(0x182A)), (0x02D932, 0, 12))

    def test_rolling_rock_wall_and_exhausted_warning_use_different_index_sources(self):
        for before, after, dx in ((0x0000, 0xFFFF, 24), (0xFFFF, 0x0000, -24),
                                  (0x7FFF, 0x8000, 24), (0x8000, 0x7FFF, -24)):
            p = self.probe(d=0xD18)
            p.put(0xD32, before, 2)
            p.run(0x02E3EB, stop=(0x02E3FE,))
            self.assertEqual((p.word(0xD32), p.word(0x181D)), (after, dx & 0xFFFF))
        for remaining in (24, 23, 4, 3):
            p = self.probe(d=0xD18)
            occupy(p)
            p.put(0x9D6, 0x1234, 2)
            p.put(0xD4E, remaining)
            p.run(0x02E4E2)
            admitted = remaining % 4 == 0
            self.assertEqual(p.byte(0xD4E), remaining - 1)
            self.assertEqual(p.trace.count(0x04BE35), 2 if admitted else 0)
            self.assertEqual(p.trace.count(0x02D859), 2 if admitted else 0)
            self.assertEqual(p.word(0x9D6), 0xA30D if admitted else 0x1234)
            self.assertFalse(any(0x1818 <= (a & 0xFFFF) < 0x1D18 for a, _ in p.writes))

    def test_ram_trail_uses_global_phase_and_still_runs_with_movement_veto(self):
        for site, stop in ((0x05AD92, 0x05AD98), (0x05ADA4, 0x05ADAA)):
            for facing, dx in ((0, 32), (64, -32)):
                p = self.probe(d=0xD18)
                p.put(0x9CB, 0xFC)
                p.put(0xD54, 1)
                p.put(0xD29, facing)
                p.put(0xD1D, 200, 2)
                p.put(0xD20, 110, 2)
                p.put(0x182A, 12)
                p.put(0x1836, 0x1234, 2)
                p.run(site, stop=(stop,))
                self.assertEqual((p.pc, p.word(0xD1D), p.word(0xD32)), (stop, 200, 0))
                self.assertNotIn(0x05B08D, p.trace)
                self.assertEqual((p.word(0x181D), p.word(0x1820)), (200 + dx, 150))
                self.assertEqual((p.byte(0x182A), p.word(0x1832), p.word(0x1834), p.word(0x1836)),
                                 (2, 0, 192, 0x1234))
                p.d = 0x1818
                p.run(0x02F35B)
                self.assertEqual((p.byte(0x181F), p.word(0x1820)), (64, 149))

    def test_ram_trail_does_not_retry_on_unaligned_passes(self):
        p = self.probe(d=0xD18)
        occupy(p)
        p.put(0x9CB, 0xFC)
        p.run(0x05B02B)
        self.assertEqual((p.a & 255, p.x, p.p & C), (1, 0x18, C))
        self.assertEqual([p.word(i) for i in (0, 2, 4, 6)], [32, 40, 0, 192])
        p.put(0x1818, 0)
        for phase in (0xFD, 0xFE, 0xFF):
            p.put(0x9CB, phase)
            p.p |= C | V
            p.run(0x05B02B)
            self.assertEqual((p.writes, p.a & 255, p.p & (C | V | N | Z)), ([], phase & 3, C | V))
        p.put(0x9CB, 0)
        p.run(0x05B02B)
        self.assertEqual((p.word(0x1818), p.word(0x181A)), (0x101, 16))

    def mine(self, seed=0x1234):
        p = self.probe(d=0xD18, p=C | V, y=0x41)
        p.put(0xD18, 0x201, 2)
        p.put(0xD1D, 64, 2)
        p.put(0xD20, 96, 2)
        p.put(0xD22, 0x1B)
        p.put(0xD29, 0x5A)
        p.put(0xD2A, 6)
        p.put(0xD2E, 0x32)
        p.put(0xD30, 0x78)
        p.put(0x9D6, seed, 2)
        return p

    def test_mine_flight_threshold_and_initial_vertical_rebound(self):
        for speed, expected in ((-127, 0), (-128, 63), (-1024, 511)):
            p = self.mine()
            p.put(0xD34, speed, 2)
            p.run(0x07C8FD)
            self.assertEqual((p.word(0xD34), p.byte(0xD1A)), (expected, 0 if expected else 2))
            self.assertEqual(p.trace.count(0x02D859), 3 if expected else 0)
        p = self.mine()
        p.put(0xD34, -1024, 2)
        p.run(0x07C9B1)
        self.assertEqual((p.word(0xD34), p.byte(0xD36)), (511, 64))
        self.assertEqual(p.trace.count(0x02D859), 3)
        p.run(0x07C9B1, stop=(0x07C9CF,))
        self.assertEqual((p.pc, p.trace.count(0x02D859)), (0x07C9CF, 0))

    def test_mine_landing_claims_a_prefix_without_orientation_draws(self):
        for free in ([], [1], [1, 9], [1, 9, 39]):
            p = self.mine()
            occupy(p, free)
            p.put(0xC, 0x355A, 2)
            p.run(0x07CAAC, limit=2000)
            self.assertEqual((p.trace.count(0x02D859), p.word(0x9D6), p.y), (3, 0x1234, 0x41))
            self.assertNotIn(0x04BE35, p.trace)
            self.assertEqual(p.word(0xC), 0 if free else 0x355A)
            complete = len(free) == 3
            self.assertEqual((p.a & 255, p.x, p.word(2)), (6, 0xF8, 0x1CF8) if complete else (1, 0x18, 0x2B06))
            self.assertEqual(p.p & (C | V | N | Z), V if complete else V | C)
            for i, index in enumerate(free):
                slot = 0x1818 + 32 * index
                self.assertEqual((p.word(slot), p.word(slot + 5), p.word(slot + 8)), (1, 64, 96))
                self.assertEqual(values(p, slot + 10, 2), [0x2B, i + 4])
                self.assertEqual(values(p, slot + 17, 2), [0x5A, 6])
                self.assertEqual((p.byte(slot + 22), p.byte(slot + 24)), (0x32, 0x78))
                p.d = slot
                p.run(0x02FD2B)
                self.assertEqual((p.byte(slot + 23), p.byte(slot + 11)), (0x88 + i, 32))
                self.assertEqual(p.trace.count(0x04BE35), 2)

    def test_mine_landing_clears_absolute_scratch_but_preserves_child_y_limit(self):
        for limit in (0, 95, 96, 97):
            p = self.mine()
            p.put(0x1824, limit, 2)
            p.put(0xC, 0xAAAA, 2)
            p.run(0x07CAAC)
            p.d = 0x1818
            self.assertEqual((p.word(0xC), p.word(0x1824)), (0, limit))
            p.run(0x02FD2B)
            self.assertEqual((p.word(0x1824), p.word(0x1834)), (limit, 0x500))
            p.run(0x02FD95, stop=(0x02FDC2,))
            self.assertEqual((p.word(0x1824), p.word(0x1820), p.word(0x1834)),
                             (0, 95, 0x7D80) if limit == 95 else (limit, 96, 0x500))

    def test_mine_shatter_carry_describes_fourth_fragment_even_if_center_failed(self):
        for capacity in range(6):
            p = self.mine()
            occupy(p, range(capacity))
            p.put(0xD2A, 4)  # Distinguish the owner's priority from both immediate constants.
            p.run(0x07CB3F, limit=3000)
            self.assertEqual((p.trace.count(0x02D859), p.trace.count(0x04BE35)), (5, 4))
            self.assertEqual((p.word(0x9D6), p.y, p.byte(0x9A2), p.byte(0x9D3)), (0xBDB3, 0x41, 0x23, 2))
            self.assertEqual(p.p & (C | V | N | Z), V if capacity >= 4 else V | C)
            self.assertEqual([p.word(i) for i in (0, 2, 4)], [64, 96, 0x508])
            for i in range(min(capacity, 4)):
                slot = 0x1818 + 32 * i
                self.assertEqual(values(p, slot + 10, 2), [0x2B, (7, 8, 9, 9)[i]])
                self.assertEqual(values(p, slot + 17, 2), [(0x1A, 0x5A, 0x9A, 0xDA)[i], 4])
            self.assertEqual(values(p, 0x18A2, 2), [2, 5] if capacity == 5 else [0, 0])
            self.assertEqual(p.byte(0x18AE), 8 if capacity == 5 else 0)
            for i in range(min(capacity, 4)):
                p.d = 0x1818 + i * 32
                p.run(0x02FD2B)
                self.assertEqual(p.byte(p.d + 23), (0x8B, 0x8C, 0x8D, 0x8D)[i])

    def test_mine_replacement_skips_pickup_and_live_area_exit_skips_shatter(self):
        for start, draws in ((0x07C885, 4), (0x07C889, 0)):
            p = self.mine()
            p.put(0xD23, 2)
            p.run(start)
            self.assertEqual((p.byte(0xD1A), p.byte(0xD4E)), (12, 120))
            self.assertEqual(p.trace.count(0x04BE35), draws)
            self.assertNotIn(0x04D5E5, p.trace)

    def test_mine_removal_roll_matches_engine_threshold_even_on_full_small_pool(self):
        for full in (False, True):
            for seed, result in ((303, 159), (304, 160)):
                p = self.mine(seed)
                if full:
                    occupy(p)
                p.run(0x07C8B8, limit=3000)
                self.assertEqual((p.trace.count(0x04BE35), p.byte(0x9D6), p.word(0xD18)), (5, result, 0))
                self.assertEqual((p.byte(0x1518), p.byte(0x1522)), (1, 4) if result == 160 else (0, 0))

    def test_actor_60_publishes_two_fixed_records_on_full_event_pool_retry(self):
        p = self.probe(d=0xD18)
        for slot in range(0x1D18, 0x1E18, 16):
            p.put(slot, 1)
        p.put(0xD1B, 4)
        for index, (channel, count, delta) in enumerate(((1, 1, 255), (4, 0, 1), (7, 2, 3))):
            p.put(0xD55 + index, channel)
            p.put(0x888 + index, count)
            p.put(0x88B + index, delta)
        p.put(0x880, 0xAB34, 2)
        p.put(0x883, 0x44)
        p.put(0x897, 0x55)
        p.put(0x1E38, 0xA5)
        p.put(0x1F73, 0x1234, 2)
        p.run(0x05A072)
        self.assertIn(0x05A2CD, p.trace)
        self.assertEqual((p.word(0xD1A), p.byte(0xD52)), (0x400, 0))
        self.assertEqual(values(p, 0x888, 3), [0, 0, 1])
        self.assertEqual(values(p, 0x1E28, 16),
                         [0, 0, 4, 10, 0x34, 0, 16, 0x44, 4, 0, 4, 10, 0x34, 0, 16, 0x55])
        self.assertEqual((p.word(0x1F73), p.byte(0x1F69), p.byte(0xC1)), (0, 16, 0x13))
        commands = []

        def capture(cpu):
            commands.append((cpu.a & 255, cpu.x, cpu.y))

        # Stop at the interface to the relocated services. Only CPU writes are modeled.
        p.d = 0
        p.run(0x04DA7E, hooks={0x7E26A0: capture, 0x7E26A6: capture})
        self.assertEqual(commands, [(8, 1, 1), (8, 1, 0), (2, 0, 16)])
        self.assertEqual([v for a, v in p.writes if 0x067F80 <= a <= 0x067F83],
                         [0x63, 0xE1, 8, 0, 0x2C, 0xE0, 8, 0])
        self.assertEqual([v for a, v in p.writes if 0x066295 <= a <= 0x066296], [0x44, 4, 0x55, 0xA5])
        self.assertEqual((p.byte(0x1F69), p.byte(0x1F67)), (0, 1))

    def test_actor_60_count_arithmetic_and_zero_consumer(self):
        for initial, result, flags in ((0, 16, 0), (0x70, 0x80, N | V), (0xF0, 0, Z | C), (0xFF, 15, C)):
            p = self.probe(d=0xD18, p=C, x=2, y=3, a=0xA500)
            p.put(0x1F69, initial)
            p.put(0xD55, 0x55)
            p.put(0x1E38, 0xA5)
            p.run(0x05A216)
            self.assertEqual((p.a, p.byte(0x1F69), p.p & (C | N | Z | V)), (0xA500 | result, result, flags))
            self.assertEqual((p.x, p.y, p.d, p.byte(0x1E29), p.byte(0x1E31), p.byte(0x1E38)),
                             (2, 3, 0xD18, 0x55, 0, 0xA5))
            if result == 0:
                p.run(0x04DA7E)
                self.assertEqual((p.pc, p.writes), (0x04DA7D, []))

    def scroll(self, x, y, timer):
        p = self.probe(y=0x39, p=C)
        p.put(0xB9, x, 2)
        p.put(0xBB, y, 2)
        p.put(0xD8, timer)
        p.put(0xD9, 0x80)
        p.put(0x9C8, 0x7E4000, 3)
        p.put(0xA6, 0x20, 2)
        return p

    def test_checkpoint_five_stages_old_x_and_interleaves_columns_across_page_wrap(self):
        p = self.scroll(0x01FF, 0x1FF0, 1)
        # Artificial page IDs and descriptor words distinguish the two lookups.
        p.put(0x7EEFE3, 1)
        p.put(0x7EEC03, 2)
        p.put(0x7EA9E0, 1, 2)
        p.put(0x7EAA00, 2, 2)
        for i in range(12):
            p.put(0x7E4000 + i * 2, 0xA000 + i, 2)
        p.run(0x009619, limit=1500)
        self.assertEqual((p.word(0), p.word(2), p.word(0xB9), p.word(0xBB)), (0x307, 0x2000, 0, 0x1FF0))
        self.assertEqual((p.byte(0xD8), p.byte(0xD9), p.word(0xA6)), (4, 128, 0xA8))
        self.assertEqual((p.d, p.db, p.m, p.ix, p.a, p.y, p.p & (C | Z | N)), (0, 6, 8, 8, 0x200, 0x39, C | Z))
        for col in (0, 1):
            base = 0x7EF020 + 0x44 * col
            self.assertEqual(values(p, base, 4), [0x81, col, 0x5C, 64])
            self.assertEqual([p.word(base + i) for i in (4, 6, 64, 66)],
                             [0xA008 + col, 0xA00A + col, 0xA004 + col, 0xA006 + col])
        self.assertEqual(sum(0x7EF020 <= a < 0x7EF0A8 for a, _ in p.writes), 136)

    def test_checkpoint_five_divider_equality_and_underflow(self):
        for x, timer, next_x, next_timer, flags in (
                (0x01FE, 1, 0x01FF, 4, N), (0x0200, 1, 0x0201, 4, C),
                (0xFFFF, 1, 0, 4, N), (0x7FFF, 0, 0x7FFF, 255, N | V), (0xFFFF, 4, 0xFFFF, 3, C)):
            p = self.scroll(x, 0, timer)
            p.run(0x009619, limit=1500)
            self.assertEqual((p.word(0xB9), p.byte(0xD8), p.word(0xA6)), (next_x, next_timer, 0xA8))
            self.assertEqual(p.p & (N | C | V | Z), flags)
            self.assertNotIn(0x009631, p.trace)

    def test_checkpoint_five_divider_continues_across_script_transition(self):
        p = self.scroll(0, 0, 4)
        p.put(0x3B, 4)
        for visit, gate in enumerate((1, 0, 0, 0), 1):
            p.put(0x60, gate)
            # Verify the two callers while isolating their following service.
            p.run(0x009163, hooks={0x08D53F: lambda _: None}, limit=1500)
            self.assertEqual((p.byte(0x3B), p.byte(0xD9)), (4 if gate else 6, 128 - max(0, visit - 2)))
            self.assertEqual((p.word(0xB9), p.byte(0xD8), p.word(0xA6)),
                             (visit // 4, 4 - visit % 4, 0x20 + 0x88 * visit))
            self.assertEqual(p.trace.count(0x009619), 1)

    def test_opening_render_first_and_later_setup_selectors_differ(self):
        p = self.probe(p=C | V)
        p.put(0x1F22, 0x404, 2)
        commands = []

        def capture(cpu):
            commands.append((cpu.a & 255, cpu.x, cpu.y))

        p.run(0x078140, stop=(0x07814F,), hooks={0x7E26A0: capture})
        self.assertIn(0x00DD55, p.trace)
        self.assertNotIn(0x00DD59, p.trace)
        self.assertEqual((p.word(0x1F22), p.word(0xE2), p.byte(0xE6)), (0x408, 16, 0))
        self.assertEqual([a & 0xFFFF for a, v in p.writes if 0x066000 <= a < 0x066040 and v == 0xE0],
                         list(range(0x601D, 0x5FFF, -4)) + list(range(0x603D, 0x601F, -4)))
        p.run(0x078157, stop=(0x07815B,), hooks={0x7E26A0: capture})
        self.assertEqual([a & 0xFFFF for a, v in p.writes if 0x066000 <= a < 0x066040 and v == 0xE0],
                         list(range(0x603D, 0x601F, -4)))
        self.assertEqual((p.word(0xE2), commands), (0, [(0, 1, 0)] * 2))

    def test_opening_render_traverses_queues_and_fixed_slots_in_order(self):
        p = self.probe(p=C | V | N)
        saved = p.p
        p.put(0x1F22, 0x408, 2)
        p.put(0xE4, 0x132, 2)
        p.put(0xE6, 0x27)
        p.put(0xE7, 0x33)
        # $6620 is a device read. Hold it at zero and inspect successive writes
        # to one address to check traversal order without simulating the CX4.
        p.put(0x6620, 0)
        for i in range(6):
            slot = 0xD18 + 64 * i
            p.put(0x700 + 64 * i, slot, 2)
            p.put(0xE8 + i, 1)
            p.put(slot + 5, i)
            p.put(slot + 0x16, 3)
            p.put(slot + 0x17, 0x80)
        for slot, marker, active, visible in ((0xB08, 10, 1, 1), (0xB28, 11, 0, 1),
                                              (0xAE8, 12, 1, 0), (0x9D8, 13, 0, 1)):
            p.put(slot, active)
            p.put(slot + 14, visible)
            p.put(slot + 5, marker)
            p.put(slot + 0x16, 3)
        p.run(0x00DD55, hooks={0x7E26A0: lambda _: None}, limit=2000)
        self.assertEqual([v for a, v in p.writes if a == 0x066220], [0, 1, 2, 10, 13, 3, 4, 5])
        self.assertEqual([v for a, v in p.writes if 0x066227 <= a <= 0x066229],
                         [0xD8, 0xCA, 0xCA, 0x0D] * 8)
        self.assertEqual((p.word(0xE2), p.word(0xE4), p.byte(0xE6), values(p, 0xE7, 7)),
                         (0x132, 0, 0x27, [0] * 7))
        self.assertEqual((p.pc, p.a, p.d, p.db, p.p), (0x038E4F, 0x132, 0, 6, saved))

    def test_opening_render_optional_copy_then_command_and_followup(self):
        p = self.probe(p=C | V | N)
        p.put(0x1F22, 0x408, 2)
        p.put(0x1F6A, 1)
        p.put(0x1F6C, 1)
        p.put(0x1F6D, 0x3421, 2)
        for i in range(544):
            p.put(0x6000 + i, i + 29)
        commands = []

        def capture(cpu):
            commands.append((cpu.a & 255, cpu.x, cpu.y, cpu.ix))

        p.run(0x00DD55, hooks={0x7E26A0: capture}, limit=1800)
        self.assertEqual(commands, [(0, 1, 0, 8), (12, 1, 0, 8)])
        self.assertEqual([v for a, v in p.writes if 0x067F80 <= a <= 0x067F85], [0x21, 0, 0, 0x34, 0, 0])
        self.assertEqual([(a, v) for a, v in p.writes if a >= 0x7F0000],
                         [(0x7FC040 + i, (i + 29) & 255) for i in range(544)])
        self.assertEqual((p.db, p.byte(0x1F6A), p.byte(0x1F6C)), (6, 1, 0))
        self.assertLess(p.trace.index(0x038E06), p.trace.index(0x00872F))

    def test_stage_select_preview_movement_gate_interrupts_a_three_slice_batch(self):
        p = self.probe(d=0x1E58)
        for i in range(1536):
            p.put(0x6000 + i, i // 512 + 1)
        p.put(0xDCC, 9)
        calls = []

        def capture(cpu):
            calls.append((cpu.a & 255, cpu.db, cpu.d))

        hooks = {0x7E26A0: capture, 0x7E26A9: capture}
        for gate, phase in ((0, 1), (1, 1), (0, 2), (0, 0)):
            p.put(0x1EC1, gate)
            p.run(0x03822D, hooks=hooks, limit=1500)
            self.assertEqual((p.pc, p.d, p.db, p.p & (N | Z)), (0x038248, 0x1E58, 6, 0))
            self.assertEqual((p.byte(0xD99), p.byte(0xDD7)), (2, phase))
            self.assertEqual(p.trace.count(0x04D9A0), 0 if gate else 512)
            if gate:
                self.assertNotIn(0x038241, p.trace)
                self.assertEqual(len(calls), 2)
            else:
                self.assertEqual([v for a, v in p.writes if a == 0x067F95], [((phase - 1) % 3) * 16])
            self.assertEqual((p.byte(0xA4), p.byte(0x1F38)), (0, 0) if phase else (48, 48))
        self.assertEqual(calls, [(0, 5, 0xD98), (3, 6, 0xD98)] * 3)
        self.assertEqual(values(p, 0x7FC040, 1536), [1] * 512 + [2] * 512 + [3] * 512)
        for i in range(6):
            self.assertEqual(values(p, 0x500 + 8 * i, 8), [0x80, 0, 0x70 + i, 0, 1, 0x40, 0xC0 + i, 0x7F])

    def test_stage_select_preview_wait_and_all_ten_cursor_rows(self):
        rows = [(16, 112, 1), (192, 136, 2), (128, 120, 0x80), (80, 120, 3), (176, 96, 4),
                (224, 120, 5), (40, 136, 6), (128, 120, 0xFF), (240, 88, 7), (48, 88, 8)]
        for index, (x, y, tag) in enumerate(rows):
            p = self.probe(d=0xD98)
            p.put(0xD99, 2)
            p.put(0xDAE, 0x57)
            p.put(0xDCC, 9 * index)
            p.put(0xDCD, 9 * index)
            p.put(0xDD6, 15)
            p.run(0x03827C)
            self.assertEqual((p.byte(0xDD6), p.byte(0xD99)), (16, 2))
            self.assertNotIn(0x038291, p.trace)
            # Synthetic outputs for the two CX4 requests.
            p.put(0x7F80, 0x1234, 2)
            p.put(0x7F89, 0x0345, 2)
            p.put(0x7F8C, 0xFEDC, 2)
            requests = []
            p.run(0x03827C, hooks={0x7E26A3: lambda cpu: requests.append((cpu.a & 255, cpu.y))})
            if tag & 0x80:
                self.assertEqual((p.byte(0xDD6), p.byte(0xD99), requests), (0, 2, []))
                self.assertNotIn(0x04B967, p.trace)
                continue
            self.assertEqual(requests, [(2, 0x15), (2, 0x0D)])
            self.assertEqual([v for a, v in p.writes if 0x067F86 <= a <= 0x067F87], [0x38, 0x6D])
            self.assertEqual((p.byte(0xD99), p.byte(0xDD6), p.byte(0xDAF)), (4, 6, 0x80 | (tag - 1)))
            self.assertEqual([p.word(a) for a in (0xD9D, 0xDA0, 0xDB2, 0xDB4)], [x, y, 0x0345, 0xFEDC])
            self.assertEqual([p.word(a) for a in (0xDCE, 0xDD0, 0xDD2, 0xDD4)],
                             [208 if x < 128 else 48, 112, 0x7FFF, 0x740])
            self.assertEqual(sum(0x0604A0 <= a < 0x0604C0 for a, _ in p.writes), 32)

    def test_stage_select_preview_arrival_is_strict_and_can_precede_integration(self):
        for dx, dy in ((-4, 0), (-3, 0), (3, 0), (4, 0), (0, -1), (0, 1)):
            p = self.probe(d=0xD98)
            p.put(0xD99, 4)
            p.put(0xD9D, 48 + dx, 2)
            p.put(0xDA0, 112 + dy, 2)
            p.put(0xDAB, 16)
            p.put(0xDCE, 48, 2)
            p.put(0xDD0, 112, 2)
            p.put(0xDD2, 0x1003, 2)
            p.put(0xDD4, 0x0740, 2)
            p.put(0xDD6, 1)
            p.run(0x03837E)
            arrived = abs(dx) < 4 and dy == 0
            self.assertNotIn(0x02D78E, p.trace)
            self.assertEqual((p.byte(0xD99), p.byte(0xDD6)), (6, 6) if arrived else (4, 0))
            self.assertEqual(p.word(0xDD2), 0x1002)
            self.assertEqual(p.word(0xD9D), 48 if arrived else 48 + dx)
            p.put(0xDCC, 9)
            p.put(0xDD7, 2)
            p.run(0x0383EB if arrived else 0x03837E)
            self.assertEqual(0x02D78E in p.trace, not arrived)
            self.assertIn(0x02D636, p.trace)
            self.assertEqual((p.byte(0xD99), p.byte(0xDD7)), (2, 0))


if __name__ == "__main__":
    unittest.main()
