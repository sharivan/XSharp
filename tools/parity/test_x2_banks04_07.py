"""X2 USA banks 04 through 07 with focused service probes."""
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game
from native_probe import C, N, V, Z, Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


def ports(cpu, first, last):
    return [(a & 65535, v) for a, v in cpu.writes if first <= a & 65535 <= last and a >> 16 < 0x40]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Banks0407(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_ceiling_hook_marker_wait_and_full_main_pool_take_different_exits(self):
        d = 0xD18
        for marker in (0x80, 0x40):
            p = self.probe(d, y=0xFA)
            p.put(d + 0x0F, marker)
            p.put(d + 2, 0x020A, 2)
            p.put(d + 0x39, 5)
            p.put(0x7FCD90, 7)
            for slot in range(0x1318, 0x1518, 64):
                p.put(slot + 1, 1)  # a zero low byte is insufficient
            calls = []
            p.run(0x04A2B1, hooks={0x08C673: lambda c: calls.append(c.d)})
            failed = bool(marker & 0x40)
            self.assertEqual(calls, [] if failed else [d])
            self.assertEqual(p.word(d + 2), 0 if failed else 0x020A)
            self.assertEqual((p.byte(d + 0x39), p.byte(0x7FCD90)), (5, 7))
            self.assertEqual((p.d, p.db, p.m, p.ix, p.y), (d, 6, 8, 8, 0xFA))
            self.assertEqual(p.trace.count(0x00DB21), 8 if failed else 0)
            if failed:
                self.assertIn(0x04A371, p.trace)
                self.assertEqual((p.x, p.a & 255, p.p & (C | Z)), (0x18, 1, C))

    def test_ceiling_hook_accepts_short_link_runs_and_caps_at_eleven(self):
        d, main = 0xD18, 0x14D8
        for free in (0, 1, 10, 11, 12):
            for face, sign in ((0, 1), (0x40, -1)):
                p = self.probe(d)
                p.put(d + 0x0F, 0x40)
                p.put(d + 0x11, face | 0x0C)
                p.put(d + 0x18, 0x55)
                p.put(d + 0x33, 0x80)
                p.put(d + 2, 0x0A)
                p.put(d + 5, 1, 2)
                p.put(d + 8, 39, 2)
                p.put(0x7FCD90, 0xFA)
                for slot in range(0x1318, main, 64):
                    p.put(slot + 1, 1)
                for slot in range(0x1818 + 32 * free, 0x1D18, 32):
                    p.put(slot, 1)
                calls = []
                p.run(0x04A2B1, limit=3000, hooks={
                    0x08C690: lambda c: calls.append((c.a & 255, c.word(d + 0x20), c.ix)),
                    0x08C673: lambda c: calls.append((c.byte(d + 0x39), c.byte(d + 0x33))),
                })
                emitted = min(11, free)
                self.assertEqual(calls, [(12, 0xC99D, 8), (3, 0)])
                self.assertEqual((p.word(d + 2), p.byte(0x7FCD90)), (0x040A, emitted))
                self.assertEqual((p.word(main + 0x38), p.word(main + 8)), (d, 0xFFFD))
                self.assertEqual(p.word(main + 5), (1 + sign * 6) & 65535)
                self.assertEqual(p.word(main + 10), 0x0410)
                for idx in range(emitted):
                    link = 0x1818 + 32 * idx
                    self.assertEqual((p.word(link + 2), p.word(link + 8)), (d, 1))
                    self.assertEqual(p.word(link + 5), (1 + sign * 7) & 65535)
                    self.assertEqual((p.word(link + 10), p.byte(link + 12)), (0x041F, idx))
                for slot in [main] + [0x1818 + 32 * i for i in range(emitted)]:
                    self.assertEqual((p.word(slot), p.byte(slot + 17), p.byte(slot + 24)),
                                     (1, face | 0x0C, 0x55))
                if free > 11:
                    self.assertEqual(p.word(0x1818 + 32 * 11), 0)

    def test_magna_orientation_only_masks_the_input_side(self):
        d = 0xD18
        for before in (0, 0x40, 0x80, 0xFF):
            for flags in (0, 0x40, 0x80, 0xC0, 0x09):
                p = self.probe(d, p=C | V)
                p.put(d + 0x11, before)
                p.put(d + 0x33, flags)
                p.run(0x04AD59, stop={0x04AD5E})
                expected = (before & 0x3F) | flags
                self.assertEqual((p.byte(d + 0x11), p.a & 255), (expected, expected))
                self.assertEqual(p.p & (C | Z | N | V), C | V | (N if expected >= 128 else Z if not expected else 0))
                self.assertEqual((p.db, p.d, p.m, p.ix), (6, d, 8, 8))

    def test_magna_pull_copies_two_integer_words_only(self):
        d = 0xD18
        p = self.probe(d, p=C | V)
        p.put(d + 4, 0x7FFFAA, 3)
        p.put(d + 7, 0x8001BB, 3)
        p.put(0x9DC, 0x22)
        p.put(0x9DF, 0x33)
        p.put(0x9E2, 0x44)
        p.run(0x04B251, stop={0x04B254})
        self.assertEqual(span(p, 0x9DC, 7), bytes([0x22, 0xFF, 0x7F, 0x33, 1, 0x80, 0x44]))
        self.assertEqual((p.a, p.p & (N | V | C | Z)), (0x8001, C | V | N))
        self.assertEqual((p.db, p.d, p.m, p.ix), (6, d, 8, 8))

    def test_magna_throw_exits_before_motion_or_advances_then_publishes(self):
        d, parent = 0xD58, 0xD18
        for contact, ticks in ((1, 2), (2, 2), (4, 1), (8, 2), (0, 1), (0, 0)):
            p = self.probe(d)
            p.put(0xA03, contact)
            p.put(parent + 0x36, 0x83)
            p.put(d + 0x0C, parent, 2)
            p.put(d + 0x33, ticks)
            p.put(d + 4, 0x100E0, 3)
            p.put(d + 7, 0x200FA, 3)
            p.put(d + 0x1A, 0x0120, 2)
            p.put(d + 0x1E, 0x40)
            p.put(0x9DC, 0x44)
            p.put(0x9DF, 0x33)
            p.run(0x04B2BB, stop={0x08DC3C})
            self.assertEqual(p.byte(d + 0x33), ticks if contact & 7 else (ticks - 1) & 255)
            if contact & 7 or ticks == 1:
                self.assertEqual((p.pc, p.byte(d + 1), p.byte(parent + 0x36)), (0x08DC3C, 4, 0x82))
                self.assertNotIn(0x04B538, p.trace)
                self.assertEqual((p.word(0x9DD), p.word(0x9E0)), (0, 0))
            else:
                self.assertEqual((p.pc, p.byte(parent + 0x36)), (0x04B2E3, 0x83))
                self.assertLess(p.trace.index(0x00D919), p.trace.index(0x04B538))
                self.assertEqual((p.word(0x9DD), p.word(0x9E0)), (0x102, 0x201))
                self.assertEqual((p.byte(d + 4), p.byte(d + 7)), (0, 0x3A))
            self.assertEqual((p.byte(0x9DC), p.byte(0x9DF)), (0x44, 0x33))

    def test_magna_drain_zero_skips_and_later_levels_fall_through(self):
        d = 0xD18
        resets = (0xA30, 0xA2F, 0xA66, 0xA67)
        for level in range(5):
            p = self.probe(d)
            p.put(d + 0x39, level)
            p.put(d + 0x36, 2)
            p.put(d + 0x11, 0xC7)
            p.put(d + 0x33, 0x40)
            p.put(0xA04, 0xABCD, 2)
            p.put(0x9F2, 0x0300, 2)
            p.put(0x9F4, 0x0500, 2)
            for addr in resets:
                p.put(addr, 0x5A)
            requests = []
            p.run(0x04AD56, hooks={0x008549: lambda c: requests.append(
                (c.d, c.a & 255, c.byte(0xA5A), tuple(c.byte(addr) for addr in resets)))})
            self.assertEqual((p.byte(d + 0x11), p.d, p.db, p.m, p.ix), (0x47, d, 6, 8, 8))
            self.assertEqual((p.byte(0xA1), p.trace.count(0x018011)), (int(level > 0),) * 2)
            self.assertEqual(requests, [(d, 3, 2, (0x5A,) * 4)] if level else [])
            self.assertEqual(tuple(p.byte(addr) for addr in resets), ((0 if level else 0x5A),) * 4)
            self.assertEqual(p.word(0xA32), 0x0101 if level else 0)
            self.assertEqual(p.byte(0xA3F), int(level >= 2))
            self.assertEqual(p.word(0xA04), 3 if level >= 3 else 0xABCD)
            self.assertEqual(p.word(0x9F4), 896 if level == 4 else 1280)
            tiers = (0x04B6EB, 0x04B6E6, 0x04B6D1, 0x04B6BD)
            self.assertEqual([a for a in p.trace if a in tiers], list(reversed(tiers[:level])))

    def test_magna_drain_signed_speed_cutoffs_and_word_overwrite(self):
        d = 0xD18
        for vx in (-32768, -769, -768, -767, 0, 767, 768, 32767):
            for vy in (-32768, -1, 1279, 1280, 1281, 32767):
                p = self.probe(d)
                p.put(d + 0x39, 4)
                p.put(0x9F2, vx & 65535, 2)
                p.put(0x9F4, vy & 65535, 2)
                p.put(0xA04, 0xCAFE, 2)
                p.run(0x04B6A2, stop={0x04B6E4})
                reject = vx < -768 or vx >= 768
                self.assertEqual((p.m, p.ix, p.x, bool(p.p & C)), (16, 8, 8, reject))
                self.assertEqual(p.word(0xA04), 3 if reject else 0xCAFE)
                self.assertEqual(p.word(0x9F2), vx & 65535)
                self.assertEqual(p.word(0x9F4), 896 if vy >= 1280 else vy & 65535)

    def test_agile_pair_allocation_is_descending_and_does_not_roll_back(self):
        d = 0xD18
        for free in (0, 1, 2, 3):
            p = self.probe(d)
            p.put(d + 5, 0xBEEF, 2)
            p.put(d + 8, 0xABCD, 2)
            p.put(d + 0x34, 0x40)
            for slot in range(0xD18, 0x10D8, 64):
                p.put(slot + 1, int(slot < 0x10D8 - free * 64))
                if slot != d:
                    p.put(slot + 8, 0xCAFE, 2)
            p.run(0x04BC3C)
            self.assertEqual((p.d, p.db, p.m, p.ix), (d, 6, 8, 8))
            self.assertEqual((p.y, bool(p.p & Z)), (max(2 - free, 0), free >= 2))
            self.assertEqual(p.trace.count(0x00DAE5), min(free + 1, 2))
            for idx in range(free):
                slot = 0x10D8 - free * 64 + idx * 64
                if idx == 2:
                    self.assertEqual(p.word(slot), 0)
                    continue
                self.assertEqual((p.word(slot), p.word(slot + 10)), (1, 0x36 | (2 - idx) << 8))
                self.assertEqual((p.word(slot + 12), p.byte(slot + 0x34)), (d, 0x40))
                self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (0xBEEF, 0xCAFE))

    def test_agile_ring_fill_runs_on_both_paths_even_after_allocation_failure(self):
        d = 0xD18
        for start, stop in ((0x04B850, 0x04B858), (0x04BB2C, 0x04BB34)):
            p = self.probe(d)
            for slot in range(0xD18, 0x10D8, 64):
                p.put(slot, 1)
            p.put(d + 8, 0xCAFE, 2)
            p.put(d + 0x10, 0x7E)
            p.put(0x7FCFFF, 0xBB)
            p.put(0x7FD100, 0xCC)
            p.run(start, stop={stop}, limit=2000)
            self.assertEqual([a for a, _ in p.writes if 0x7FD000 <= a <= 0x7FD0FF],
                             [0x7FD000 + i + j for i in range(254, -1, -2) for j in (0, 1)])
            self.assertEqual((p.byte(0x7FCFFF), p.byte(0x7FD100)), (0xBB, 0xCC))
            self.assertEqual(span(p, 0x7FD000, 256), bytes([0xFE, 0xCA]) * 128)
            self.assertEqual((p.byte(d + 0x10), p.d, p.db, p.m, p.ix), (0, d, 6, 8, 8))
            self.assertEqual(p.trace.count(0x00DAE5), 1)
        p = Probe(self.image, db=5, d=d)
        p.put(d + 0x10, 0x3E)
        p.run(0x04BC6B)
        self.assertEqual((p.db, p.x, p.byte(d + 0x10)), (6, 0xFE, 0x3E))

    def test_agile_active_history_writes_preserve_adjacent_attribute_and_wrap(self):
        d = 0xD18
        p = self.probe(d)
        p.put(d + 0x10, 0xA4FE, 2)
        p.put(d + 8, 0x1234, 2)
        p.run(0x04B881, stop={0x00D859})
        self.assertEqual((p.word(0x7FD0FE), p.word(d + 0x10)), (0x1234, 0xA400))
        p.put(d + 0x0E, 1)
        p.put(d + 0x1C, 0x0800, 2)
        p.run(0x04BB40)
        self.assertEqual((p.word(0x7FD000), p.word(d + 0x10)), (0x122C, 0xA402))
        self.assertLess(p.trace.index(0x00DA02), p.trace.index(0x04BC81))

    def test_agile_role_lags_and_sentinel_release_one_visit_after_last_post(self):
        d = 0xD18
        for start, step, action in ((0x04B881, 0x04B8A4, 8), (0x04BB40, 0x04BB60, 10)):
            p = self.probe(d)
            p.put(d, 1)
            p.put(d + 5, 120, 2)
            p.put(d + 8, 112, 2)
            p.put(d + 0x34, 0x40)
            p.put(0x7F8349, 0x0C)
            p.run(0x04B850, stop={0x04B858})
            p.put(d + 0x10, 0xFA)
            p.put(d + 0x2B, 4)
            p.run(start, stop={0x00D859})
            self.assertEqual((p.word(0x7FD0FA), p.byte(d + 0x10)), (65535, 0xFA))
            self.assertEqual((p.byte(d + 2), p.byte(d + 0x33)), (action, 32))
            for t in range(18):
                if t:
                    p.d = d
                    p.run(step, stop={0x00D859})
                    self.assertEqual((p.byte(d + 0x10), p.byte(d + 0x33)), ((0xFA + 2 * t) & 255, 32 - t))
                for child, lag in ((0xD58, 16), (0xD98, 8)):
                    if t > lag + 1:
                        continue
                    p.d = child
                    if t == lag:
                        p.put(child + 8, 99, 2)
                    p.put(0xEB, 0)
                    p.run(0x04B793)
                    if not t:
                        self.assertIn(0x08C690, p.trace)
                        self.assertEqual((p.byte(child + 0x11), p.byte(child + 0x12)), (0x4C, 4))
                    if t <= lag:
                        self.assertEqual(p.byte(child + 1), 4 if t == lag else 2)
                        self.assertEqual(p.word(child + 8), 99 if t == lag else 112)
                        self.assertEqual((p.byte(0xEB), p.word(0x7C0)), (1, child))
                    else:
                        self.assertIn(0x00DB5C, p.trace)
                        self.assertEqual((p.word(child), p.word(child + 14), p.byte(0xEB)), (0, 0, 0))

    def test_agile_reader_returns_equality_only_on_sentinel(self):
        d, child = 0xD18, 0xD58
        for role in (1, 2):
            for value in (0, 1, 0xFFFE, 0xFFFF):
                p = self.probe(child)
                p.put(child + 12, d, 2)
                p.put(child + 11, role)
                p.put(child + 8, 0x3456, 2)
                p.put(d + 0x10, 0x3C04, 2)
                p.put(0x7FD000 + ((4 - role * 16) & 255), value, 2)
                p.run(0x04BC92)
                self.assertEqual((p.a, bool(p.p & Z), bool(p.p & C)), (value, value == 65535, value == 65535))
                self.assertEqual(p.word(child + 8), 0x3456 if value == 65535 else value)
                self.assertEqual((p.x, p.y, p.m, p.ix), ((4 - role * 16) & 255, 2 * (role - 1), 8, 8))

    def test_hunter_flash_y_selects_source_and_expiry_value_for_all_three_callers(self):
        d = 0xD18
        for y, (start, source, value) in enumerate(((0x04B915, 0x49, 7), (0x299BF8, 0x7E, 9),
                                                    (0x29A3C2, 0x4E, 14))):
            for remaining in (0, 1, 2, 255):
                for frame in range(4):
                    for stage in (8, 9, 10):
                        p = self.probe(d)
                        p.put(d + 0x35, remaining)
                        p.put(d + 0x11, 0x20)
                        p.put(d + 0x28, 0x84)
                        p.put(0x9CC, frame)
                        p.put(0x1FAD, stage)
                        p.put(0x7F8300 + source, 0xDF)
                        p.run(start, stop={start + 6})
                        self.assertEqual((p.d, p.db, p.m, p.ix, p.y), (d, 6, 8, 8, y))
                        self.assertEqual(p.byte(d + 0x35), max(0, remaining - 1))
                        self.assertEqual(p.byte(d + 0x28), (31 if stage == 9 else value) if remaining == 1 else 0x84)
                        writes = [v for a, v in p.writes if a == d + 0x11]
                        expected = []
                        if remaining:
                            self.assertEqual(p.x, source)
                            expected.append(0xDF)
                            if frame & 2:
                                expected.append(0xD1)
                            if remaining == 1:
                                expected.append(0xDF)
                        self.assertEqual(writes, expected)
                        self.assertEqual(p.byte(d + 0x11), expected[-1] if expected else 0x20)

    def test_opening_scroll_split_boundary_retains_unindexed_payload_and_zero_count(self):
        d = 0x1818
        cases = {
            0: [(0, 0x48D), (96, 0xA500), (127, 0x1236)],
            95: [(95, 0x48D), (1, 0xA500), (127, 0x1236)],
            96: [(96, 0x48D), (0, 0xA500), (127, 0x1236)],
            97: [(97, 0x48D), (127, 0x1236)],
            127: [(127, 0x48D), (97, 0x1236)],
            128: [(0, 0x48D), (127, 0x48D), (96, 0x1236)],
            129: [(1, 0x48D), (127, 0x48D), (95, 0x1236)],
            152: [(24, 0x48D), (127, 0x48D), (72, 0x1236)],
            224: [(96, 0x48D), (127, 0x48D), (0, 0x1236)],
        }
        for height, rows in cases.items():
            p = self.probe(d, y=0xAA)
            for j in range(13):
                p.put(0x972 + j, 0xA5)
            p.put(d + 0x13, 0x698, 2)
            p.put(0x1E60, 0x698 - height, 2)
            p.put(0x1E5D, 0x091B, 2)
            p.run(0x04D7C4)
            self.assertEqual((p.d, p.db, p.m, p.ix, p.x, p.y), (d, 6, 8, 8, len(rows) * 3, 0xAA))
            self.assertEqual([(p.byte(0x972 + i), p.word(0x973 + i)) for i in range(0, p.x, 3)], rows)
            self.assertEqual((p.word(0x972 + p.x), p.byte(0x974 + p.x)), (0, 0xA5))
            self.assertEqual(sum(a == 0x60973 for a, _ in p.writes), 3 if height <= 96 else 2)

    def test_opening_scroll_channel_five_stages_same_rows_before_interrupt(self):
        d = 0x1818
        for checkpoint, origin in ((2, 0x298), (3, 0x698), (4, 0x298)):
            p = self.probe()
            p.run(0x801A, stop={0x8047}, limit=4000)
            p.d = d
            p.put(d, 1)
            p.put(0x1FB4, checkpoint)
            p.put(0x1E60, origin - 152, 2)
            p.put(0x1E5D, 0x9001, 2)
            p.run(0x04D70D, stop={0x04D748})
            self.assertEqual((p.word(d + 0x13), p.byte(d + 0x11)), (origin, 3 if checkpoint == 3 else 0))
            self.assertEqual((p.trace.count(0x04D73F), p.db), (7, 6))
            self.assertEqual(span(p, 0x8DF, 7), bytes((1, 2, 15, 34, 9, 0, 0)))
            p.run(0x04D70D, stop={0x04D748})
            self.assertNotIn(0x04D73F, p.trace)
            self.assertIn(0x04D7C4, p.trace)
            p.d = 0
            p.run(0x7E2303, stop={0x7E2334})
            self.assertEqual(ports(p, 0x420C, 0x420C), [(0x420C, 0), (0x420C, 0x20)])
            self.assertEqual(ports(p, 0x4350, 0x435F), [(0x4350, 2), (0x4351, 15), (0x4352, 34),
                                                       (0x4353, 9), (0x4354, 0), (0x4357, 0)])
            self.assertEqual(span(p, 0x922, 11), span(p, 0x972, 11))
            self.assertEqual((p.word(0x923), p.word(0x926), p.word(0x929)), (0x4800, 0x4800, 0x2002))

    def test_opening_scroll_marks_thresholds_once_and_point_three_bypasses_exit(self):
        d = 0x1818
        for checkpoint in (0, 3):
            p = self.probe(d)
            p.put(d, 1)
            p.put(0x1FB4, checkpoint)
            p.put(0x9DD, 0x10BF, 2)
            p.put(0x1E60, 0x600 if checkpoint else 0x200, 2)
            for x, signal in ((0xE7F, 0), (0xE80, 16), (0xEFF, 0), (0xF00, 32), (0xF01, 0)):
                p.put(0xA3, 0x04)
                p.put(0x1E5D, x, 2)
                p.run(0x04D70D)
                self.assertEqual(p.byte(0xA3), 4 | (0 if checkpoint == 3 else signal))
            self.assertEqual((p.byte(d + 0x11), p.byte(0x8DF)), (3, 1))
            p.put(0x9DD, 0x10C0, 2)
            p.put(0xC1, 0x83)
            p.run(0x04D70D)
            if checkpoint == 3:
                self.assertEqual((p.byte(0x8DF), p.byte(d + 2), p.byte(0xC1)), (1, 0, 0x83))
                continue
            self.assertEqual((p.byte(0x8DF), p.byte(0xC1), p.word(0x1E6E), p.byte(0x1E99)), (0, 0x81, 0x1040, 2))
            self.assertEqual((p.byte(d + 2), p.byte(d + 0x12)), (1, 60))
            for remaining in range(59, -1, -1):
                p.run(0x04D70D)
                self.assertIn(0x04D7C4, p.trace)
                self.assertEqual((p.byte(d + 0x12), p.byte(d)), (remaining, int(remaining > 0)))
            self.assertEqual((p.word(d), p.word(d + 2), p.byte(0xC1)), (0, 0, 0x83))
            self.assertLess(p.trace.index(0x00DB5C), p.trace.index(0x04D78A))

    def test_magna_zero_drain_still_merges_before_admission(self):
        d = 0xD18
        p = self.probe(d)
        p.put(d + 0x11, 0xC9)
        p.put(d + 0x33, 0x80)
        p.run(0x04AD56, stop={0x00D859})
        self.assertEqual((p.pc, p.byte(d + 0x11)), (0x00D859, 0x89))
        self.assertEqual(p.trace.count(0x04B6A1), 1)

    def test_sea_canthller_row_five_draw_order_and_cursor_cutoff(self):
        d, first = 0xD18, 0x1518
        for cursor in (0x3C, 0x3D, 0x3E, 0x100):
            for full in (False, True):
                p = self.probe(d)
                p.put(d + 4, 0x8001A5, 3)
                p.put(d + 7, 0x000B33, 3)
                p.put(d + 0x35, cursor, 2)
                if full:
                    for slot in range(first, 0x1818, 48):
                        p.put(slot + 1, 1)
                # Match the host's EarlyExitRollsHealthDrops fixture so placement agrees or differs explicitly.
                draws = iter((0, 0, 219, 63, 31, 220, 2, 16, 243, 32, 0, 244))
                widths = []

                def draw(c):
                    widths.append(c.m)
                    c.a = next(draws)

                p.run(0x07DAA2, hooks={0x08CB42: draw}, limit=2000)
                self.assertEqual(widths, [16, 16, 8] * 4)
                self.assertEqual((p.trace.count(0x08DFF5), p.trace.count(0x00DA7D)), (4, 4))
                self.assertEqual((p.byte(0x1F5A), p.byte(d + 2)), (255, 4 if cursor <= 0x3D else 6))
                self.assertEqual(p.word(d + 0x33), 0x0D3C if cursor <= 0x3D else 0)
                self.assertEqual((p.word(0x1F53), p.word(0x1F55)), (0x8001, 11))
                self.assertEqual((p.word(d + 5), p.word(d + 8), p.byte(d + 4), p.byte(d + 7)),
                                 (0x8001, 11, 0xA5, 0x33))
                for i, (x, y, arg) in enumerate(((-32, -16, 1), (31, 15, 1), (-30, 0, 0), (0, -16, 0))):
                    slot = first + i * 48
                    if full:
                        self.assertEqual((p.word(slot), p.word(slot + 10)), (0x100, 0))
                        continue
                    self.assertEqual((p.word(slot), p.word(slot + 10)), (1, 1 | arg << 8))
                    self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (0x8001 + x, (11 + y) & 65535))

    def test_sea_canthller_all_256_drop_inputs_pass_through_real_selector(self):
        d, slot = 0xD18, 0x1518
        counts = [0, 0, 0]
        # Inject four independent triplets per dispatch, checking all four result positions.
        for lo in range(0, 256, 4):
            p = self.probe(d)
            draws = iter(n for val in range(lo, lo + 4) for n in (32, 16, val))
            p.run(0x07DC0B, hooks={0x08CB42: lambda c: setattr(c, "a", next(draws))})
            emitted = 0
            for value in range(lo, lo + 4):
                if value < 178:
                    counts[0] += 1
                    continue
                addr = slot + 48 * emitted
                subtype = 1 if value < 226 else 0
                self.assertEqual((p.word(addr), p.word(addr + 10)), (1, 1 | subtype << 8))
                counts[2 - subtype] += 1
                emitted += 1
            self.assertEqual((p.word(slot + emitted * 48), p.trace.count(0x00DA7D)), (0, emitted))
        self.assertEqual(counts, [178, 48, 30])

    def test_sea_canthller_real_draws_and_both_weapon_refill_sizes(self):
        d = 0xD18
        p = self.probe(d)
        p.put(0x9D6, 0x1234, 2)
        p.put(d + 5, 462, 2)
        p.put(d + 8, 320, 2)
        seed = 0x1234

        def draw():
            nonlocal seed
            high = (3 * seed & 65535) >> 8
            seed = high << 8 | ((high + seed) & 255)
            return seed & 255

        results = []
        for _ in range(4):
            x = 462 + (draw() & 63) - 32
            y = 320 + (draw() & 31) - 16
            selector = draw()
            if selector >= 178:
                results.append((x, y, int(selector < 226)))
        p.run(0x07DC0B)
        self.assertEqual((p.trace.count(0x08CB42), p.word(0x9D6)), (12, seed))
        self.assertEqual([(p.word(a + 5), p.word(a + 8), p.byte(a + 11))
                          for a in range(0x1518, 0x1818, 48) if p.byte(a)], results)
        for selector, amount in ((177, 0), (178, 2), (225, 2), (226, 8), (255, 8)):
            p = self.probe(d)
            draws = iter((32, 16, selector, 32, 16, 0, 32, 16, 0, 32, 16, 0))
            p.run(0x07DC0B, hooks={0x08CB42: lambda c: setattr(c, "a", next(draws))})
            p.d = 0x1518
            if amount:
                self.assertEqual(p.byte(p.d + 10), 1)
                p.run(0x01D2B7, stop={0x01D2C3})
            self.assertEqual(p.byte(p.d + 0x27), amount)

    def test_sea_canthller_cursor_and_wrapped_horizontal_magnitude_boundaries(self):
        d = 0xD18
        edges = ((-32768, 768), (-257, 768), (-256, 384), (-33, 384), (-32, 256), (-1, 256),
                 (0, 256), (31, 256), (32, 128), (255, 128), (256, 32), (511, 32), (512, 768), (32767, 768))
        for cursor in (0xB7, 0xB8, 0x100):
            for delta, magnitude in edges:
                p = self.probe(d, p=C | V | N, x=0xEA, y=0xFE)
                p.put(d + 0x35, cursor, 2)
                p.put(0x9DD, 0xFFF0, 2)
                p.put(d + 5, (0xFFF0 + delta) & 65535, 2)
                p.put(d + 0x37, 0xABCD, 2)
                p.put(d + 0x1A, 0x0100, 2)
                flags = p.p
                p.run(0x07D81C, stop={0x00D9AF})
                expected = magnitude if cursor < 0xB8 else 256
                self.assertEqual((p.word(d + 0x37), p.a), (expected, expected))
                # LDA +$03 is zero before the helper saves the flags.
                self.assertEqual((p.p, p.x, p.y), ((flags & ~N) | Z, 0xEA, 0xFE))
                self.assertEqual(0x07DB94 in p.trace, cursor < 0xB8)
                self.assertEqual(p.word(d + 0x1A), 0x0100)
        p = self.probe(d)
        p.put(d + 3, 0x80)
        p.put(d + 0x37, 0xABCD, 2)
        p.run(0x07D81C, stop={0x07D833})
        self.assertEqual(p.word(d + 0x37), 0xABCD)
        self.assertNotIn(0x07DB87, p.trace)

    def test_garakuta_two_decremented_debris_indices_and_independent_search_failures(self):
        d = 0xD18
        for layer in (1, 2, 3):
            for free in (0, 1, 2):
                p = self.probe(d)
                p.put(d + 0x36, layer)
                p.put(d + 0x11, 0xFF)
                p.put(d + 5, 0x1234, 2)
                p.put(d + 8, 0x5678, 2)
                for addr in range(0x1818, 0x1D18, 32):
                    p.put(addr + 1, int(addr < 0x1D18 - 32 * free))
                    p.put(addr + 12, 0xCAFE, 2)
                p.run(0x07A47E, stop={0x07A488}, limit=1600)
                if layer == 3:
                    self.assertEqual(p.pc, 0x07A488)
                    self.assertNotIn(0x07A60E, p.trace)
                    continue
                self.assertEqual((p.pc, p.m, p.ix, p.d, p.db), (0x07A487, 8, 8, d, 6))
                self.assertEqual((p.byte(d + 0x3B), p.trace.count(0x00DA97)), (255, 2))
                for idx in range(free):
                    addr = 0x1D18 - 32 * (free - idx)
                    self.assertEqual((p.word(addr), p.byte(addr + 10), p.byte(addr + 11)),
                                     (1, 0x2B, 0x80 | (2 * layer + 0x26 - idx)))
                    self.assertEqual((p.byte(addr + 17), p.word(addr + 12)), (0xF1, 0))
                    self.assertEqual((p.word(addr + 5), p.word(addr + 8)), (0x1234, 0x5678))

    def test_garakuta_debris_restores_entry_widths_and_condition_flags(self):
        d = 0xD18
        for size in (8, 16):
            p = self.probe(d, p=N | C | V, m=size, ix=size)
            p.put(d + 0x36, 1)
            flags = p.p
            p.run(0x07A60E)
            self.assertEqual((p.p, p.x), (flags, 0x1838 if size == 16 else 0x38))

    def test_sea_canthller_natural_capture_has_no_hit_for_either_cutoff(self):
        path = ROOT / "XSharp.Tests/Fixtures/Enemies/sea-canthller-exit.csv"
        with path.open(encoding="utf-8-sig", newline="") as handle:
            rows = [r for r in csv.DictReader(handle) if int(r["dropAttempts"])]
        self.assertEqual([(r["frame"], r["dropAttempts"], r["drops"]) for r in rows], [("5447", "4", "")])
        row, d = rows[0], 0xD18
        p = self.probe(d)
        p.put(0x9D6, int(row["rng"]), 2)
        p.put(d + 0x35, int(row["cursor"]), 2)
        p.put(d + 4, int(row["x"]), 3)
        p.put(d + 7, int(row["y"]), 3)
        p.run(0x07DAA2)
        draws = [v for a, v in p.writes if a & 65535 == 0x9D6]
        self.assertEqual((len(draws), draws[2::3]), (12, [10, 4, 107, 91]))
        self.assertEqual((p.trace.count(0x08E00A), p.trace.count(0x00DA7D), p.byte(d + 2)), (4, 0, 6))

    def test_opening_group_four_thresholds_advance_once_and_drive_both_callers(self):
        d = 0x1518
        for start in (0x07F47F, 0x07F498):
            for index, threshold in enumerate((0x16BC, 0x17CE, 0x1824, 0x1884)):
                for x in (threshold - 1, threshold, threshold + 1, 65535):
                    p = self.probe(d)
                    p.put(d + 5, x, 2)
                    p.put(d + 0x27, 2 * index)
                    p.put(d + 0x2D, 6)
                    p.put(d + 0x1A, 0x0100, 2)
                    p.put(d + 0x1F, 40)
                    p.run(start)
                    if x >= threshold:
                        self.assertEqual((p.byte(d + 0x27), p.byte(d + 0x26)), (2 * index + 2, 6))
                        self.assertEqual((p.byte(d + 2), p.word(d + 5)), (2, x))
                        self.assertNotIn(0x00D9B0, p.trace)
                    else:
                        self.assertEqual((p.word(d + 5), p.byte(d + 0x27)), (threshold, 2 * index))
                        self.assertEqual(p.word(d + 0x1A), 0x128 if start == 0x07F47F else 0x100)
        for velocity, action in ((0x3D7, 6), (0x3D8, 8)):
            p = self.probe(d)
            p.put(d + 2, 6)
            p.put(d + 0x1A, velocity, 2)
            p.put(d + 0x1F, 40)
            p.put(d + 0x26, 1)
            p.run(0x07F477)
            self.assertEqual((p.byte(d + 0x26), p.byte(d + 2)), (0, 6))
            self.assertNotIn(0x07F4F9, p.trace)
            p.run(0x07F477)
            self.assertEqual((p.word(d + 0x1A), p.byte(d + 2)), (velocity + 40, action))

    def test_opening_group_fourth_threshold_and_group_signals_select_fall(self):
        d = 0x1518
        for offset, bits, falls in ((4, 15, False), (6, 8, True), (6, 2, True), (6, 6, False),
                                    (6, 0, False), (8, 0, True), (8, 15, True)):
            p = self.probe(d)
            p.put(d + 0x27, offset)
            p.put(d + 0x2C, 2)
            p.put(d + 0x2D, 6)
            p.put(d + 0x1A, 0x0370, 2)
            p.put(d + 0x1C, 0x0201, 2)
            p.put(0x7FCD72, bits)
            p.run(0x07F423)
            self.assertEqual((p.byte(d + 2), p.byte(d + 0x26)), (10 if falls else 6, 6))
            self.assertEqual(p.byte(0x7FCD72), bits & ~4 if offset == 4 else bits)
            self.assertEqual((p.byte(d + 0x2A), p.word(d + 0x1E)), (64, 64) if falls else (0, 0x2800))
            self.assertEqual((p.word(d + 0x1A), p.word(d + 0x1C)), (0, 0) if falls else (0x370, 0x201))

    def test_opening_group_member_two_contact_gates_and_no_collision_shapes(self):
        d = 0x1518
        for member, lock, busy, active, item, player in (
                (1, 0, 0, 1, 1, 1), (2, 1, 0, 1, 1, 1), (2, 0, 0x80, 1, 1, 1),
                (2, 0, 0, 0, 1, 1), (2, 0, 0, 1, 0, 1), (2, 0, 0, 1, 1, 0)):
            p = self.probe(d, ix=16)
            p.put(d + 11, member)
            p.put(0x9CC, 1)
            p.put(d + 5, 512, 2)
            p.put(0x1F1D, lock)
            p.put(0xA08, busy)
            p.put(0x9FF, active)
            p.put(d + 0x20, 0xE647 * item, 2)
            p.put(0x9F8, 0xE647 * player, 2)
            p.run(0x07F283, stop={0x07F299})
            self.assertEqual(0x07F50F in p.trace, member == 2)
            self.assertEqual(0x08D865 in p.trace, bool(member == 2 and active and not lock and not busy))
            self.assertEqual((p.word(0x9DD), p.byte(0x7FCD70), p.m, p.ix), (0, 0, 8, 16))

    def test_opening_group_contact_includes_exact_touching_edges_preserves_fraction(self):
        d = 0x1518
        for ix in (8, 16):
            for dx, dy in ((0, 0), (-16, -16), (16, 16), (17, 0), (0, -17)):
                p = self.probe(d, ix=ix, p=V | C)
                p.put(0x9FF, 1)
                p.put(d + 5, 5552, 2)
                p.put(d + 8, 972, 2)
                p.put(d + 0x2C, 1)
                p.put(0x7FCD71, 0x06)
                p.put(0x9DC, 0xA5)
                p.put(0x9DD, 5552 + dx, 2)
                p.put(0x9E0, 972 + dy, 2)
                # Use the same eight-pixel half extents in both records to isolate the comparison.
                p.put(d + 0x20, 0xE647, 2)
                p.put(0x9F8, 0xE647, 2)
                flags = p.p
                p.run(0x07F296, stop={0x07F299})
                hit = abs(dx) <= 16 and abs(dy) <= 16
                self.assertEqual((p.d, p.db, p.p), (d, 6, flags))
                self.assertEqual((p.byte(0x9DC), p.word(0x9DD), p.word(0x9E0)),
                                 (0xA5, 5552 if hit else 5552 + dx, 972 + dy))
                self.assertEqual((p.byte(0x7FCD71), p.byte(0x7FCD70)), (0x86 if hit else 6, 0))

    def test_opening_group_contact_clock_runs_after_periodic_request(self):
        d = 0x1518
        for frame in (0, 1, 7, 8, 15, 248):
            p = self.probe(d, ix=16)
            p.put(d + 11, 2)
            p.put(0x9CC, frame)
            requests = []
            p.run(0x07F283, stop={0x07F299}, hooks={0x00851E: lambda c: requests.append(c.a & 255)})
            self.assertEqual(requests, [] if frame & 7 else [0x72])
            self.assertIn(0x07F50F, p.trace)


if __name__ == "__main__":
    unittest.main()
