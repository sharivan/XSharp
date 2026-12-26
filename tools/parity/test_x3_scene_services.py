"""ROM-bound X3 scene, inventory and scheduling contracts.

Fixtures supply initial state. Tests cover CPU execution and explicit
register writes, without emulating the video hardware or a game session.
"""
from collections import Counter
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3SceneServicesTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    def test_station_green_preserves_unrelated_bits_registers_and_control_flags(self):
        for original in (0, 7, 24, 31, 0x80, 0xFB):
            for tick in range(16):
                p = self.probe(d=0xD18, a=0xBE15, x=43, y=88, p=C | V)
                p.put(0xCC, original)
                p.put(0x9CC, tick)
                p.run(0x03DB75)
                green = (original & 248) | (tick & 7)
                self.assertEqual(p.writes, [(0x0600CC, original & 248), (0x0600CC, green)])
                self.assertEqual((p.a, p.x, p.y, p.d, p.db), (0xBE00 | green, 43, 88, 0xD18, 6))
                flags = N if green & 128 else Z if not green else 0
                self.assertEqual(p.p & (C | V | N | Z), C | V | flags)

    def test_station_inclusive_rows_obey_bottom_first_and_keep_inverted_edges(self):
        for top, bottom in ((0, 0), (0, 2), (3, 5), (255, 255), (5, 3)):
            p = self.probe(d=0xD18)
            p.put(0xD4E, top)
            p.put(0xD4F, bottom)
            p.put(0xD50, 0x629E, 2)
            p.run(0x03DB86)
            self.assertEqual(p.word(0x7FCD90), 2 * top)
            rows = range(bottom, min(top, bottom) - 1, -1)
            expected = [(0x7FB800 + 2 * row + i, v) for row in rows for i, v in enumerate((158, 98))]
            self.assertEqual([(a, b) for a, b in p.writes if 0x7FB800 <= a < 0x7FBA00], expected)
            self.assertEqual((p.d, p.db, p.m, p.ix, p.a), (0xD18, 6, 8, 8, 0x629E))

    def test_station_counter_changes_until_final_contraction_in_the_actor_scheduler(self):
        p = self.probe()
        # Unrelated player and camera services disabled. Restricted vehicle
        # and actor passes let just the $81 station run as an active actor.
        for address in (0x1F24, 0x1F27, 0x1F2B, 0x1F4F):
            p.put(address, 1)
        p.put(0xCD3, 4)
        p.put(0xD18, 0x0281, 2)
        p.put(0xD1A, 0x10)
        p.put(0xD1D, 128, 2)
        p.put(0xD20, 272, 2)
        p.put(0x1E60, 256, 2)
        p.put(0xD22, 0x2F)
        p.put(0xD4C, 1)
        p.put(0xD53, 5 * 0x2F, 2)
        p.put(0xCC, 9)
        boundaries = []
        calls = Counter()
        for visit in range(1, 251):
            before = p.byte(0xD1A)
            p.run(0x00D957, limit=2500)
            self.assertEqual((p.pc, p.d, p.db, p.byte(0x9CC)), (0x00DA3A, 0, 6, visit))
            self.assertLess(p.trace.index(0x00D970), p.trace.index(0x03D739))
            if p.byte(0xD1A) != before:
                boundaries.append((visit, p.byte(0xD1A), p.byte(0xD4D)))
            self.assertEqual(p.byte(0xCC8), int(visit >= 188))
            if visit == 188:
                self.assertEqual((p.byte(0xD13), p.word(0xCC9), p.word(0xCCD), p.word(0xCD0)), (1, 0x2A00, 128, 233))
            if 7 <= visit <= 249:
                self.assertEqual(p.trace.count(0x03DB75), 1)
                calls[p.trace[p.trace.index(0x03DB75) - 1]] += 1
                self.assertEqual(p.byte(0xCC), 24 | (visit & 7))
            else:
                self.assertNotIn(0x03DB75, p.trace)
                self.assertEqual(p.byte(0xCC), 9 if visit == 250 else 24)
            if 189 <= visit <= 249:
                left = 97 + visit - 188
                right = 159 - (visit - 188)
                self.assertEqual(left > right, visit > 219)
                self.assertEqual([p.word(0x7FB800 + 2 * row) for row in range(9)], [left | right << 8] * 9)
        self.assertEqual(boundaries, [(1, 0x12, 0), (6, 0x14, 29), (36, 0x16, 255), (37, 0x18, 255),
                                      (38, 0x1A, 120), (158, 0x1C, 30), (188, 0x1E, 60), (250, 0x0E, 255)])
        self.assertEqual(calls, {0x03D9FC: 30, 0x03DA09: 1, 0x03DA2A: 1,
                                 0x03DA76: 120, 0x03DA65: 30, 0x03DAA1: 61})

    def test_inventory_reset_order_bounds_and_unchanged_accumulator(self):
        p = self.probe(d=0xD18, a=0xBEEF, y=12, p=V | C | Z)
        for at in range(0x1FBA, 0x1FD2):
            p.put(at, 0x55)
        p.run(0x00A3AE)
        self.assertEqual(p.writes, [(at + b, 0) for at in range(0x061FCF, 0x061FBA, -2) for b in (0, 1)])
        self.assertEqual((p.a, p.x, p.y, p.d, p.db, p.m, p.ix), (0xBEEF, 254, 12, 0xD18, 6, 8, 8))
        self.assertEqual((p.byte(0x1FBA), p.byte(0x1FD1), p.p & (C | N | Z | V)), (85, 85, C | N | V))

    def test_inventory_final_word_changes_twice_before_checkpoint_refill(self):
        for flag in (0, 1, 0x80):
            p = self.probe()
            for at in range(0x1FB7, 0x1FD1):
                p.put(at, 0x55)
            p.run(0x00997F, stop=(0x0099E3,))
            self.assertEqual((p.byte(0xD0), p.word(0xD1), p.word(0x1FCF)), (2, 0, 0x4000))
            self.assertEqual([v for a, v in p.writes if a == 0x061FD0], [0, 64])
            self.assertFalse(any(p.byte(at) for at in range(0x1FB7, 0x1FD0)))
            p.put(0xD1, 2)
            p.put(0x1FB3, flag)
            p.run(0x0099F9)
            self.assertEqual(p.byte(0xD2), 4)
            self.assertNotIn(0x00A3BC, p.trace)
            p.run(0x0099F9, stop=(0x009A85,))
            self.assertEqual((p.byte(0x1FB5), p.word(0x1FCF)), (4 if flag else 0, 0xDC00))
            self.assertLess(p.trace.index(0x009A75), p.trace.index(0x00A3BC))
            self.assertEqual(p.trace.count(0x00A3C0), 11)

    def test_inventory_retry_selects_later_directory_without_refill(self):
        p = self.probe()
        p.put(0x1FB4, 2)
        p.put(0x1FBB, 0x4102, 2)
        p.run(0x009D1C, stop=(0x009D2A,))
        self.assertEqual((p.byte(0x1FB4), p.word(0xD1)), (1, 4))
        p.run(0x0099F9, stop=(0x009AED,))
        self.assertEqual((p.pc, p.word(0x1FBB)), (0x009AED, 0x4102))
        self.assertNotIn(0x00A3BC, p.trace)

    def test_inventory_refill_bit_14_owns_each_word_and_last_compare_controls_carry(self):
        for mask in (0, 1, 2, 0x80, 0x100, 0x200, 0x400, 0x555, 0x2AA, 0x7FF):
            p = self.probe(d=0xD18, a=0xA16E, y=35, p=V | C)
            before = [0x8001 + i + (0x4000 if mask & (1 << i) else 0) for i in range(11)]
            for i, old in enumerate(before):
                p.put(0x1FBB + 2 * i, old, 2)
            p.run(0x00A3BC)
            expected = [0xDC00 if i != 8 and w & 0x4000 else w for i, w in enumerate(before)]
            self.assertEqual([p.word(0x1FBB + 2 * i) for i in range(11)], expected)
            self.assertEqual((p.x, p.y, p.d, p.db, p.m, p.ix), (254, 35, 0xD18, 6, 8, 8))
            expected_a = 0xA16E if mask == 0 else 0xDC00
            if mask & 0x1FF == 0x100:
                expected_a = 0
            self.assertEqual(p.a, expected_a)
            flags = N | (V if mask & 1 else 0) | (0 if mask & 0x1FF else C)
            self.assertEqual(p.p & (C | N | Z | V), flags)

    def test_hyper_refill_five_bit_threshold_flags_and_separate_activation_test(self):
        for high in range(256):
            for fraction, flags in ((0, 0x6D81), (255, 0x6D83)):
                p = self.probe(d=0x9D8)
                old = high * 256 + fraction
                p.put(0x1FCB, old, 2)
                p.put(0xA84, flags, 2)
                p.run(0x04AA68, stop=(0x04AA71, 0x04AA8E))
                self.assertEqual(p.pc == 0x04AA8E, high & 127 == 0x5C)
                p.run(0x00A3BC)
                refill = bool(high & 64) and (high & 31) >= 28
                self.assertEqual(p.word(0x1FCB), 0xDC00 if refill else old)
                if refill:
                    self.assertEqual(p.writes, [(0x060A84, 0x83), (0x060A85, 0x6D),
                                                (0x061FCB, 0), (0x061FCC, 0xDC)])
                else:
                    self.assertEqual((p.writes, p.word(0xA84)), ([], flags))
                p.run(0x04AA68, stop=(0x04AA71, 0x04AA8E))
                self.assertEqual(p.pc == 0x04AA8E, refill)

    @staticmethod
    def pose(p):
        p.put(0x9DD, 0x1234, 2)
        p.put(0x9E0, 0xFEDC, 2)
        for at, value in ((0x9E6, 0x81), (0x9E9, 0xC9), (0x9EF, 0xD3), (0x9F1, 0x6F)):
            p.put(at, value)

    def test_armor_all_ownership_masks_first_and_later_visits(self):
        for mask in range(16):
            p = self.probe(d=0x9D8)
            p.put(0x1FD1, mask)
            p.run(0x04B5BB)
            self.assertEqual(p.byte(0x9EE), 0x18 if mask & 1 else 0)
            self.pose(p)
            slots = (0xAE8, 0xB08, 0xB28)
            for slot in slots:
                for at in (4, 7, 24):
                    p.put(slot + at, 0x66)
            initial_x = p.x
            p.run(0x00DA7F)
            active = (mask >> 1).bit_count()
            self.assertEqual(p.trace.count(0x01836B), active)
            self.assertEqual((p.a, p.x, p.y, p.d, p.db), (0xB48, 0 if active else initial_x, 3, 0xB28, 6))
            self.assertEqual((p.m, p.ix, p.p & (C | V | N | Z)), (8, 8, C | Z))
            for index, slot in enumerate(slots):
                enabled = bool(mask & (2 << index))
                self.assertEqual(p.word(slot), 0x101 if enabled else 0)
                self.assertEqual((p.byte(slot + 4), p.byte(slot + 7)), (0x66, 0x66))
                if enabled:
                    self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (0x1234, 0xFEDC))
                    self.assertEqual([p.byte(slot + i) for i in (14, 17, 22, 23, 24, 25)],
                                     [0x81, 0xC9, 0x5D + index, 0xD3, 0, 0x6F])
                    p.put(slot + 16, 0x60)
                    p.put(slot + 24, 0xF4)
                else:
                    self.assertEqual(p.byte(slot + 24), 0x66)
            p.put(0x9EF, 7)
            p.run(0x00DA7F)
            self.assertNotIn(0x018374, p.trace)
            self.assertEqual(p.x, 1 if active else initial_x)
            for index, slot in enumerate(slots):
                if mask & (2 << index):
                    self.assertEqual([p.byte(slot + i) for i in (22, 23, 24)], [0x5D + index, 7, 0xF4])

    def test_armor_suppression_reactivation_and_opening_order(self):
        slots = (0xAE8, 0xB08, 0xB28)
        p = self.probe(d=0x9D8)
        p.put(0x1FD1, 14)
        p.run(0x04B5BB)
        p.put(0xAE8, 0x80)
        self.pose(p)
        p.run(0x00DA7F)
        self.assertEqual(p.trace.count(0x018374), 3)

        def submitted():
            calls = []
            p.d = 0
            # Capture just the admitted slot pointers before device submission.
            p.run(0x038DA3, stop=(0x038DDD,), hooks={0x038F70: lambda cpu: calls.append(cpu.x)})
            return calls

        self.assertEqual(submitted(), [0xB08, 0xB28, 0xAE8])
        p.d = 0x9D8
        p.put(0xA8E, 1)
        p.run(0x04A63C)
        p.put(0x9DD, 50, 2)
        p.run(0x00DA7F)
        self.assertEqual(p.trace.count(0x01836F), 3)
        self.assertEqual(p.x, 255)
        for at in slots:
            self.assertEqual((p.byte(at + 1), p.byte(at + 14), p.word(at + 5)), (255, 0, 0x1234))
        self.assertEqual(submitted(), [])
        p.d = 0x9D8
        p.put(0xA8E, 0)
        p.run(0x04A63C)
        p.run(0x00DA7F)
        self.assertEqual(p.trace.count(0x018374), 3)
        self.assertEqual([p.word(slot + 5) for slot in slots], [50] * 3)

    def test_armor_follows_both_event_passes_but_alternate_scene_can_skip_it(self):
        for gate in (0, 1):
            p = self.probe(d=0x9D8)
            p.put(0x1FD1, 14)
            p.run(0x04B5BB)
            p.put(0x1F2A, gate)
            p.put(0x1F24, 1)
            p.put(0x1F2B, 1)
            p.put(0x1F5F, 0x43)
            p.run(0x00D957, limit=2200)
            self.assertLess(p.trace.index(0x00DB7E if gate else 0x00DB5D), p.trace.index(0x00DA7F))
            self.assertEqual((p.trace.count(0x01836B), p.d, p.byte(0x1F5F)), (3, 0x9D8, 3))
            p.d = 0xD18
            p.put(0xD4C, gate)
            p.run(0x00A5E4, stop=(0x00A5FD, 0x00A605))
            self.assertEqual((p.trace.count(0x01836B), p.d), (0, 0xD18) if gate else (3, 0))
            if not gate:
                self.assertLess(p.trace.index(0x00DB07), p.trace.index(0x00DA7F))
                self.assertLess(p.trace.index(0x00DA7F), p.trace.index(0x00DC06))

    def test_optional_route_positional_arguments_and_ring_wrap(self):
        for selector in (0, 0x1200, 1, 0x80, 0xFFFF):
            for cursor in range(0, 32, 2):
                p = self.probe(d=0xD18, a=selector, x=0x80 if cursor else 0, y=0xF3, p=C | V)
                p.put(0x9D3, cursor)
                p.put(0xD1D, 0xABCD, 2)
                p.put(0x9DD, 0xABCD, 2)
                p.run(0x0181D3)
                second = bool(selector & 255)
                self.assertEqual((p.word(0xD1D), p.word(0x9DD)), (255 if second else 0, 128))
                self.assertEqual(p.word(0x9A2 + cursor), 0x3F2B if second else 0xC02B)
                self.assertEqual((p.byte(0x9D3), p.a), ((cursor + 2) & 30,) * 2)
                self.assertEqual((p.x, p.y, p.db, p.d, p.m, p.ix), (128 if cursor else 0, 243, 6, 0xD18, 8, 8))
                self.assertEqual(p.p & (N | V | C | Z), (N if cursor else Z) | V | C)

    def test_optional_route_adjacent_rows_increment_pending_and_leave_bounds_intact(self):
        for entry, source, base in ((0x0181A6, 0x0CB180, 0x320), (0x0181BC, 0x0CB1A0, 0x340)):
            for pending in (0, 1, 127, 255):
                p = self.probe(d=0xD18, p=C | V)
                p.put(0xA1, pending)
                p.put(base - 1, 0x43)
                p.put(base + 32, 0x21)
                p.run(entry)
                self.assertEqual(p.trace.count(entry + 12), 32)
                self.assertTrue(bytes(p.byte(base + i) for i in range(32)) == asm.read(self.image, source, 32))
                self.assertEqual((p.byte(base - 1), p.byte(base + 32), p.byte(0xA1)), (0x43, 0x21, (pending + 1) & 255))
                self.assertEqual((p.a, p.x, p.y, p.db, p.d, p.m, p.ix),
                                 (0xFFFF, (source + 32) & 255, (base + 32) & 255, 6, 0xD18, 8, 8))
                nz = Z if pending == 255 else N if pending == 127 else 0
                self.assertEqual(p.p & (N | V | C | Z), nz | C | V)

    def test_optional_route_two_positioned_requests_straddle_a_zero_companion(self):
        p = self.probe(d=0xD18)
        p.put(0xD18, 1)
        p.put(0x9D3, 28)
        # Isolate the command sequence from the group load and yield. Resume
        # where the route restores the direct page after that yield.
        p.run(0x80C01A, stop=(0x80C033,))
        self.assertEqual((p.byte(0xA1), p.byte(0xD4D)), (1, 31))
        p.d = 0
        p.run(0x00C042)
        self.assertEqual((p.d, p.byte(0xD3), p.word(0x9BE), p.byte(0x9D3)), (0xD18, 8, 0xC02B, 30))
        for _ in range(33):
            p.run(0x80C052)
        self.assertEqual((p.byte(0xD3), p.byte(0xD4D)), (10, 255))
        requests = []
        for visit in range(1, 256):
            p.run(0x80C06B)
            if 0x018032 in p.trace:
                requests.append((visit, p.byte(0x9D3)))
            if visit == 231:
                self.assertLess(p.trace.index(0x018129), p.trace.index(0x01802B))
            if visit == 255:
                self.assertLess(p.trace.index(0x0181BC), p.trace.index(0x0181D3))
        self.assertEqual(requests, [(231, 0), (255, 2)])
        self.assertEqual([p.word(at) for at in (0x9BE, 0x9C0, 0x9A2)], [0xC02B, 0x002B, 0x3F2B])
        self.assertEqual((p.byte(0xD3), p.byte(0xD4D), p.byte(0xA1)), (12, 31, 2))

    def test_pause_health_all_225_managed_capacity_and_health_pairs(self):
        checked = 0
        for maximum in range(16, 33, 2):
            for hp in range(maximum + 1):
                p = self.probe(d=0x1ED8, a=0x30, y=0x55, p=C | V)
                p.put(0x1FD2, maximum)
                p.put(0x9FF, hp)
                p.put(0xA5, 0x20)
                p.run(0x00D521)
                # Same valid-domain expression as X3PauseMenuRaster.
                cells = maximum // 4
                body = [0x3011 + min(4, max(0, hp - 4 * i)) for i in range(cells)]
                last = 0x3016 if maximum % 4 == 0 else 0x3017 + max(0, hp - 4 * cells)
                self.assertEqual((p.byte(0x620), p.word(0x621), p.byte(0x623)), (128, 0x5953, 2 * cells + 4))
                self.assertEqual([p.word(0x624 + 2 * i) for i in range(cells + 2)], [0x3010, *body, last])
                end = 0x20 + 8 + 2 * cells
                self.assertEqual(p.writes[-1], (0x0600A5, end))
                self.assertEqual((p.a, p.x, p.y, p.d, p.db, p.m, p.ix), (0x3030, end, 0x55, 0x1ED8, 6, 8, 8))
                carry = maximum % 4 == 0 and hp > 0 and hp % 4 == 0
                self.assertEqual(p.p & (C | V | N | Z), C if carry else 0)
                checked += 1
        self.assertEqual(checked, 225)

    def test_pause_health_opening_and_reserve_spending_have_opposite_order(self):
        p = self.probe()
        p.put(0x1FB7, 0x83)
        p.put(0x9FF, 16)
        p.put(0x1FD2, 18)
        # Observe scheduling boundaries without switching to another task.
        offsets = []
        p.run(0x00CC6E, stop=(0x00CC84,), hooks={0x008162: lambda cpu: offsets.append(cpu.byte(0xA5))})
        self.assertEqual(offsets, [16, 32, 46])
        self.assertEqual([p.word(0x601 + i) for i in (0, 8, 16)], [0x59D2, 0x59F2, 0x5953])
        for budget in (1, 2):
            p = Probe(self.image, db=0)
            p.run(0x008016, stop=(0x008047,), limit=6000)
            p.d = 0x1ED8
            p.put(0x1F03, budget)
            p.put(0x1FB7, 0x83)
            p.put(0x9FF, 16)
            p.put(0x1FD2, 18)
            p.run(0x00C90F)
            self.assertEqual((p.byte(0x9FF), p.byte(0x1FB7), p.word(0x60E)), (17, 0x82, 0x3018))
            self.assertEqual([v for a, v in p.writes if a == 0x0600A5], [16, 32])
            self.assertLess(p.trace.index(0x00D521), p.trace.index(0x00D485))
            self.assertEqual(0x00CEAC in p.trace, budget == 1)
            if budget == 1:
                self.assertLess(p.trace.index(0x00CEAC), p.trace.index(0x00D521))
            p.d = p.db = 0
            p.run(0x7E227F, stop=(0x7E22CC,))
            def values(address):
                return [v for a, v in p.writes if a == address]

            self.assertEqual(values(0x2116), [0x53, 0xD2, 0xF2])
            self.assertEqual(values(0x2117), [0x59] * 3)
            self.assertEqual(values(0x4305), [12, 4, 4])
            self.assertEqual(values(0x4302), [4, 20, 28])
            self.assertEqual(values(0x420B), [1, 1, 1])
            self.assertEqual(p.byte(0xA5), 0)

    def test_pause_health_synthetic_raw_values_and_unchecked_page_wrap(self):
        p = self.probe(a=0x30)
        p.put(0x1FD2, 18)
        p.put(0x9FF, 255)
        p.run(0x00D521)
        self.assertEqual((p.byte(4), p.word(0x60E), p.p & C), (239, 0x3006, C))
        p.put(0x1FD2, 0)
        p.put(0x9FF, 0)
        p.put(0xA5, 0)
        p.run(0x00D521, limit=4500)
        self.assertEqual((p.trace.count(0x00D565), p.byte(0xA5)), (256, 8))
        p.put(0x1FD2, 16)
        p.put(0xA5, 254)
        p.run(0x00D521)
        self.assertEqual((p.byte(0x700), p.word(0x702), p.word(0x604), p.byte(0xA5)), (0x59, 0x3010, 0x3011, 14))

    @staticmethod
    def queued_transfer(p):
        return (p.byte(0x500), p.word(0x501), p.word(0x503), p.word(0x505), p.byte(0x507))

    def test_opening_withdrawn_command_two_cpu_maps_and_shorter_final_transfer(self):
        p = self.probe()
        p.put(0xC3, 0x31)
        # Every high byte occurs four times. The same synthetic page must
        # supply both direct writes. No graphics are decoded or retained.
        for i in range(1024):
            p.put(0x7F0000 + 2 * i, ((i & 255) << 8) | ((i + 37) & 255), 2)
        waits, jobs, records = [], [], []

        def suspend(cpu):
            site = cpu.trace[-1]
            waits.append((site, cpu.m, cpu.ix, cpu.byte(0xA1), cpu.byte(0xA4)))
            if site == 0x00B49B:
                # Run the real worker setup up to its stream decoder. Supply
                # completion only after observing the requested output span.
                self.assertEqual((cpu.word(0x92), cpu.word(0xF5)), (0xB730, 1))
                worker = self.probe()
                worker.put(0x98, cpu.word(0x98), 2)
                worker.put(0xF9, cpu.word(0xF9), 2)
                worker.run(0x00B730, stop=(0x00B75A,))
                selector = cpu.byte(0x98)
                jobs.append((selector, worker.byte(0xF8), worker.y, worker.word(0xFB)))
                slot = 0x7F8000 + selector * 2
                cpu.put(slot, worker.word(slot), 2)
                cpu.put(0xF5, 0, 2)
                return
            # Model a drained queue on the explicit waits outside the worker.
            if cpu.byte(0xA4):
                records.append(self.queued_transfer(cpu))
                cpu.put(0xA4, 0)
            cpu.put(0xA1, 0)

        p.run(0x009043, hooks={0x008162: suspend}, stop=(0x008162,), limit=30000)
        self.assertEqual((p.pc, p.s, p.d, p.db, p.m, p.ix), (0x008162, 0x1FF, 0, 6, 8, 8))
        self.assertEqual((p.a, p.x, p.y, p.p & (C | N | Z | V)), (255, 8, 6, C | Z))
        self.assertEqual(waits, [(0x009056, 8, 8, 1, 0), (0x00B49B, 16, 8, 0, 0),
                                 (0x00905E, 8, 8, 0, 8), (0x00906C, 8, 8, 1, 8),
                                 (0x00B49B, 16, 8, 0, 0), (0x00B49B, 16, 8, 0, 0)])
        self.assertEqual(jobs, [(19, 0x1D, 0x84B3, 0x2600), (20, 0x1D, 0x9FC3, 0x800), (15, 0x1C, 0x9CA4, 0xA00)])
        self.assertEqual(records, [(128, 0x1100, 0x2600, 0, 127), (128, 0x5800, 0x800, 0x8900, 62)])
        self.assertEqual(self.queued_transfer(p), (128, 0x3100, 0x780, 0, 127))
        self.assertEqual([b for a, b in p.writes if a & 0xFFFF == 0xA4], [8, 8, 8, 0, 8])
        self.assertEqual([b for a, b in p.writes if a == 0x060502], [0x11, 0x58, 0x50, 0x31])
        self.assertLess(p.trace.index(0x00907B), p.trace.index(0x04DA74))
        self.assertEqual([v for a, v in p.writes if a == 0x064200], [1, 0xB1])
        self.assertEqual(p.byte(0xC3), 0x31)
        registers = [(a & 65535, v) for a, v in p.writes if 0x062115 <= a <= 0x062117]
        self.assertEqual(registers, [(0x2115, 128), (0x2116, 0), (0x2117, 0x50),
                                     (0x2115, 128), (0x2116, 0), (0x2117, 0x58), (0x2116, 0), (0x2117, 0x38)])
        pairs = [(a & 65535, v) for a, v in p.writes if a in (0x062118, 0x062119)]
        self.assertEqual(len(pairs), 3 * 2048)
        for i in range(1024):
            for page, bits in enumerate((8, 12, None)):
                pos = 2048 * page + 2 * i
                low, high = (32, 0) if bits is None else ((i + 37) & 255, (i & 0xE3) | bits)
                self.assertEqual(pairs[pos:pos + 2], [(0x2118, low), (0x2119, high)])

    def test_opening_site_fallthrough_second_setup_and_long_shortcut(self):
        for start, resume in ((0x00898B, 0x00898E), (0x008F06, 0x008F0C), (0x00969D, 0x0096A1)):
            p = self.probe()
            sites = []

            def suspend(cpu):
                sites.append(cpu.trace[-1])
                if cpu.word(0xF5):
                    cpu.put(0xF5, 0, 2)

            # The full sequence has its own test. Treat that entire first call
            # as already resumed to identify which site repeats the setup.
            p.run(start, stop=(resume,), hooks={0x009043: lambda _: None, 0x008162: suspend}, limit=1500)
            self.assertEqual(p.pc, resume)
            if start == 0x00898B:
                self.assertEqual(sites, [])
            elif start == 0x008F06:
                self.assertEqual(sites, [0x009056, 0x00B49B, 0x00905E, 0x00906C])
                self.assertEqual((p.trace.count(0x01805B), p.trace.count(0x00B47A)), (2, 1))
            else:
                self.assertEqual(sites, [0x00906C])
                self.assertEqual((p.trace.count(0x01805B), p.trace.count(0x00B47A)), (1, 0))
                self.assertEqual(self.queued_transfer(p), (128, 0x5800, 0x800, 0x8900, 62))
            self.assertNotIn(0x009070, p.trace)


if __name__ == "__main__":
    unittest.main()
