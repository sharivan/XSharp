"""X2 USA banks 15 and 29 service probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, N, V, Z, Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Banks15And29(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_f95a_copy_ranges_db_and_index_truncation(self):
        # MVN advances both indexes by the inclusive count. PLB restores the incoming bank.
        for entry, header, start, source, dest, count, window in (
            (0x15F95A, 0x06DD1D, 0x08D1, 0x06DD46, 0x0952, 9, 0xBEEF),
            (0x15F979, 0x06DD24, 0x08D8, 0x06DD4F, 0x0962, 73, 0x8400),
            (0x15F9A0, 0x06DD2B, 0x08D8, 0x06DD98, 0x0962, 46, 0x0300),
        ):
            p = self.probe(0xD18, p=C | V | N | Z)
            p.put(0xC9, 0xBEEF, 2)
            for addr in (start - 1, start + 7, dest - 1, dest + count):
                p.put(addr, 0xAA)
            p.run(entry)
            self.assertEqual((p.word(0xC9), p.a, p.x, p.y),
                             (window, 65535, (source + count) & 255, (dest + count) & 255))
            self.assertEqual((p.d, p.db, p.m, p.ix, p.p & (C | N | Z | V)), (0xD18, 6, 8, 8, C | V))
            for src, at, n in ((header, start, 7), (source, dest, count)):
                self.assertEqual(span(p, at - 1, n + 2), b"\xaa" + read(self.image, src, n) + b"\xaa")
                self.assertEqual([a for a, _ in p.writes if at <= a < at + n], list(range(at, at + n)))

    def test_f9c7_descending_color_fill_leaves_first_and_last_neighbors_intact(self):
        p = self.probe(0xD18, y=0xA2, a=0x1357, p=C | V | Z)
        p.put(0x7FE1FF, 1)
        p.put(0x7FE20F, 2)
        p.run(0x15F9C7)
        self.assertEqual(p.writes, [(0x7FE200 + i, 0xE0) for i in reversed(range(15))])
        self.assertEqual((p.a, p.x, p.y, p.d, p.db, p.p & (C | N | Z | V)),
                         (0x13E0, 255, 0xA2, 0xD18, 6, C | N | V))
        self.assertEqual((p.byte(0x7FE1FF), p.byte(0x7FE20F)), (1, 2))

    def prepare_03_5(self):
        p = self.probe()
        p.run(0x801A, stop={0x8047}, limit=4000)
        p.put(0xD4, 1)
        p.put(0x902, 0xAB)
        p.run(0xA361, stop={0x85F7})
        self.assertEqual([pc for pc in p.trace if pc in
                          (0x15F95A, 0x15F9C7, 0x15F9A0)], [0x15F95A, 0x15F9C7, 0x15F9A0])
        self.assertEqual((p.word(0xD3), p.byte(0xD5), p.word(0xD22), p.byte(0x902)),
                         (2, 0, 0x046B, 0xAB))
        return p

    def publish_lists(self, p, indirect):
        p.run(0x7E2156)
        self.assertEqual(p.byte(0xC4), 0xC0)
        expected = []
        for base, data in ((0x4370, (0, 0x2C, 2, 9, 0, 6)),
                           (0x4360, (0x40 if indirect else 0, 0x32, 0x12, 9, 0x12 if indirect else 0, 0x7F if indirect else 6))):
            expected.extend((base + i, v) for i, v in zip((0, 1, 2, 3, 4, 7), data))
        self.assertEqual([(a & 65535, v) for a, v in p.writes if 0x4300 <= (a & 65535) < 0x4380], expected)
        p.run(0x7E2314, stop={0x7E232B})
        self.assertEqual(span(p, 0x902, 80), span(p, 0x952, 80))
        self.assertEqual([v for a, v in p.writes if a & 65535 == 0x420C], [0xC0])

    def test_f9a0_two_channels_indirect_fixed_color_addresses_and_line_counts(self):
        p = self.prepare_03_5()
        self.publish_lists(p, True)
        self.assertEqual(span(p, 0x902, 9), bytes([56, 0, 104, 0x13, 56, 4, 1, 0, 0]))
        self.assertEqual([p.byte(0x912 + 3 * i) for i in range(16)], [56] + [8] * 13 + [1, 0])
        self.assertEqual([p.word(0x913 + 3 * i) for i in range(15)], list(range(0xE200, 0xE20F)))
        self.assertEqual(span(p, 0x7FE200, 15), bytes([0xE0]) * 15)

    def test_f979_staged_tail_hits_command_ring_but_live_list_crosses_into_first_table(self):
        p = self.prepare_03_5()
        for i in range(32):
            p.put(0x9A2 + i, 0xAA)
        p.put(0x9D3, 0x040A, 2)
        p.put(0xD5, 2)
        p.put(0xA03, 0xFB)
        p.run(0xA4EE)
        self.assertEqual((p.word(0xC9), p.byte(0xD5), span(p, 0x9A2, 32)), (0x0300, 2, bytes([0xAA]) * 32))
        p.put(0xA03, 0x04)
        p.run(0xA4EE)
        self.assertEqual((p.word(0xC9), p.byte(0xD5), p.byte(0xE0)), (0x8400, 4, 60))
        self.assertEqual(span(p, 0x9A2, 32), read(self.image, 0x06DD8F, 9) + bytes([0xAA]) * 23)
        self.assertEqual(p.word(0x9D3), 0x040A)
        self.publish_lists(p, False)
        self.assertEqual(span(p, 0x912, 64), read(self.image, 0x06DD4F, 64))
        self.assertEqual(span(p, 0x952, 9), read(self.image, 0x06DD46, 9))
        # The first 32 direct descriptors account for 213 lines, ending with $F8.
        self.assertEqual((sum(span(p, 0x912, 64)[::2]), p.byte(0x951)), (213, 0xF8))
        self.assertEqual((p.byte(0x952), p.byte(0x953)), (56, 0))
        self.assertEqual((p.byte(0x9A2), p.byte(0x9A3)), (1, 0xFA))

        # Inject a ready control port and deliberately nonempty cursors. The ring reader
        # sees the overwritten pair at offset four. This says nothing about audible output.
        p.put(0x2142, 0x3C)
        p.put(0x7EFFFE, 0x3C)
        p.run(0x7E23C3)
        self.assertEqual([(a & 65535, v) for a, v in p.writes if 0x2140 <= (a & 65535) <= 0x2143],
                         [(0x2141, 0xFE), (0x2140, 1)])
        self.assertEqual(p.word(0x9D3), 0x060A)

    def scene_visit(self, p, tick=0, hooks=None):
        p.put(0x9CC, tick)
        p.run(0xA3BD, stop={0xA3C2}, hooks=hooks)
        self.assertEqual((p.pc, p.d, p.db, p.m, p.ix), (0xA3C2, 0, 6, 8, 8))

    def test_a409_scene_colors_wait_on_even_ticks_and_use_7_23_31_odd_steps(self):
        p = self.prepare_03_5()
        self.scene_visit(p)
        self.assertEqual((p.word(0xD4), p.byte(0x1E59)), (0x0100, 4))
        self.scene_visit(p)
        self.assertEqual((p.word(0xD4), p.byte(0xE0), p.byte(0xA7B)), (2, 60, 0x98))
        for left in reversed(range(60)):
            self.scene_visit(p)
            self.assertEqual((p.byte(0xE0), p.byte(0xD5)), (left, 0 if left else 2))
        for edge in range(12, -1, -2):
            before = span(p, 0x7FE200, 15)
            self.scene_visit(p, 2)
            self.assertEqual((p.byte(0xDE), span(p, 0x7FE200, 15)), (edge, before))
            self.scene_visit(p, 3)
            expected = [0xE0] * edge + [0xE6 if edge else 0xE0] + [0xE8] * (13 - edge) + [0xE0]
            self.assertEqual(span(p, 0x7FE200, 15), bytes(expected))
            self.assertEqual((p.byte(0xDE), p.byte(0xD5)), ((edge - 2) & 255, 2 if edge else 4))
        self.assertEqual((p.word(0x9A2), p.byte(0x9D3)), (0x0029, 2))
        for i in range(1, 24):
            for tick in (0, 1):
                self.scene_visit(p, tick)
                color = 0xE8 + i - 1 + tick
                self.assertEqual(span(p, 0x7FE200, 15), bytes([0xE0] + [color] * 13 + [0xE0]))
                self.assertEqual(p.byte(0xD5), 4 if color < 255 else 6)
        for left in reversed(range(60)):
            self.scene_visit(p)
            self.assertEqual((p.byte(0xE0), p.byte(0xD5)), (left, 6 if left else 8))
        for i in range(1, 32):
            for tick in (0, 1):
                self.scene_visit(p, tick)
                color = 256 - i - tick
                self.assertEqual(span(p, 0x7FE200, 15), bytes([0xE0] + [color] * 13 + [0xE0]))
                self.assertEqual(p.byte(0xD5), 8 if color > 0xE0 else 10)
        self.assertEqual([p.word(a) for a in (0xD22, 0xD62, 0xDA2)], [0x046B, 0x086B, 0x0A6B])
        requests = []
        for left in reversed(range(30)):
            self.scene_visit(p, hooks={0x8457: lambda cpu: requests.append(cpu.a & 255)})
            self.assertEqual((p.byte(0xE0), p.word(0xD4)), (left, 0x0A02) if left else (30, 4))
        self.assertEqual(requests, [0x2F])

    def test_a409_asymmetric_color_steps_and_failed_actor_requests(self):
        p = self.probe()
        p.put(0xD4, 0x0402, 2)
        for i in range(15):
            p.put(0x7FE200 + i, 0xFF if i == 4 else 0xE0 + i)
        self.scene_visit(p, 1)
        self.assertEqual([p.byte(0x7FE200 + i) for i in (0, 1, 4, 13, 14)], [0xE0, 0xE2, 255, 0xEE, 0xEE])
        self.assertFalse(any(a == 0x7FE204 for a, _ in p.writes))
        p.put(0xD5, 8)
        for actor in range(0xD18, 0x10D8, 64):
            p.put(actor, 0x0100, 2)
        p.put(0x7FE20D, 0xE1)
        self.scene_visit(p, 1)
        self.assertEqual(span(p, 0x7FE200, 15), bytes([0xE0] * 14 + [0xEE]))
        self.assertEqual((p.trace.count(0xA6C6), p.trace.count(0xA6CF)), (2, 0))
        self.assertEqual((p.word(0xD4), p.byte(0xE0)), (0x0A02, 30))

    @staticmethod
    def draw_words(seed, count):
        words = []
        for _ in range(count):
            triple = (seed * 3) & 65535
            lower = (seed + (triple >> 8)) & 255
            seed = (triple & 0xFF00) | lower
            words.append((triple & 255) << 8 | lower)
        return seed, words

    def test_f9d3_spatial_request_consumes_one_draw_before_tail(self):
        choices = set()
        for seed in (0, 1, 0xA527, 0x0D37, 0xFFFF):
            for delta, expected in ((-500, -127), (-3, -2), (0, 0), (3, 1), (500, 127)):
                p = self.probe(0xD18, y=0xFE, p=C | V)
                p.put(0x9D6, seed, 2)
                p.put(0x9DD, 500, 2)
                p.put(0xD1D, 500 + delta, 2)
                p.put(0x9D3, 30)
                p.run(0x15F9D3)
                next_seed, words = self.draw_words(seed, 1)
                selected = 0x23 if words[0] & 1 else 0x26
                choices.add(selected)
                self.assertEqual((p.word(0x9D6), p.byte(0x9C0), p.byte(0x9C1), p.byte(0x9D3)),
                                 (next_seed, selected, expected & 255, 0))
                self.assertEqual((p.x, p.y, p.m, p.ix, p.d, p.db, p.pc),
                                 (selected, 0xFE, 8, 8, 0xD18, 6, 0x8567))
                self.assertEqual(p.p & (C | N | Z | V), V | (C if words[0] & 1 else 0))
        self.assertEqual(choices, {0x23, 0x26})

    def test_f9e3_word_masks_use_returned_accumulator_and_independent_carry(self):
        p = self.probe(0xD18, p=C)
        seed = 0xA527
        p.put(0x9D6, seed, 2)
        p.put(0xD1D, 0xFFFF, 2)
        p.put(0xD20, 5, 2)
        for addr, value in enumerate((3, -7, 0xFFFF, 0xFF80)):
            p.put(2 * addr, value, 2)
        for off, value in ((4, 0xA1), (7, 0xB2), (0x18, 0xC3)):
            p.put(0x1818 + off, value)
        p.run(0x15F9E3)
        committed, (dx, dy) = self.draw_words(seed, 2)
        x = (dx + 2) & 65535
        y = ((dy & 0xFF80) - 2) & 65535
        self.assertNotEqual(dy & 0xFF00, committed & 0xFF00)
        self.assertEqual((p.word(0), p.word(2), p.word(4), p.word(6)), (x, y, 0x0508, dy & 0xFF80))
        self.assertEqual((p.word(0x9D6), p.m, p.ix, p.db, p.d), (committed, 8, 8, 6, 0xD18))
        self.assertEqual((p.word(0x1818), p.word(0x1822), p.byte(0x182E), p.byte(0x1830)), (1, 0x0502, 8, 0))
        self.assertEqual((p.byte(0x181C), p.word(0x181D), p.byte(0x181F), p.word(0x1820)), (0xA1, x, 0xB2, y))

    def test_f9e3_status_intervals_mask_holes_and_full_pool_draw_count(self):
        for status, (period, bias, mask) in enumerate(((10, -7, 15), (9, -15, 31), (8, -23, 47),
                                                        (7, -31, 63), (7, -31, 63))):
            for full in (False, True):
                p = self.probe(0x10D8)
                p.put(0x1F72, 1)
                p.put(0x58, status)
                p.put(0x110D, 1)
                p.put(0x10DD, 5, 2)
                p.put(0x10E0, 0xFFFC, 2)
                p.put(0x9CC, 1)  # Suppress the earlier type-nine branch for statuses below three.
                p.put(0x9D6, 0xA527, 2)
                if full:
                    for actor in range(0x1818, 0x1D18, 32):
                        p.put(actor, 0x0100, 2)
                p.run(0x2AC02C)
                committed, (_, dx, dy) = self.draw_words(0xA527, 3)
                self.assertEqual([pc for pc in p.trace if pc in {0x08CB42, 0x851E, 0xDA97}],
                                 [0x08CB42, 0x851E, 0x08CB42, 0x08CB42, 0xDA97])
                self.assertEqual((p.word(0x9D6), p.byte(0x110D), p.word(4), p.word(6)),
                                 (committed, period, 0x0508, dy & mask))
                self.assertEqual((p.word(0), p.word(2)), ((5 + bias + (dx & mask)) & 65535,
                                                          (0xFFFC + bias + (dy & mask)) & 65535))
                if full:
                    self.assertEqual(span(p, 0x1818, 1280), (b"\x00\x01" + bytes(30)) * 40)
                else:
                    self.assertEqual((p.word(0x181D), p.word(0x1820), p.word(0x1822)),
                                     (p.word(0), p.word(2), 0x0502))
                for left in reversed(range(1, period)):
                    p.run(0x2AC02C)
                    self.assertEqual((p.byte(0x110D), p.word(0x9D6)), (left, committed))
                p.run(0x2AC02C)
                self.assertEqual((p.byte(0x110D), p.trace.count(0x08CB42)), (period, 3))

    def test_f9e3_status_five_bypasses_countdown_zero_wraps_otherwise(self):
        for status in (0, 5):
            p = self.probe(0x10D8)
            p.put(0x1F72, 1)
            p.put(0x58, status)
            p.put(0x9CC, 1)
            p.run(0x2AC02C)
            self.assertEqual((p.byte(0x110D), p.byte(0x10DB), p.trace.count(0x08CB42)),
                             (0, 4, 0) if status == 5 else (255, 0, 0))

    def role_two(self):
        p = self.probe()
        p.put(0x1E5D, 0xFFF0, 2)
        p.put(0x1E60, 0xFFD0, 2)
        p.run(0xA2DC, stop={0xA2E1})
        self.assertEqual(p.word(0xD22), 0x026B)
        p.d = 0xD18
        p.run(0x2FF887)
        self.assertEqual((p.word(0xD19), p.byte(0xD4B), p.byte(0xD4D), p.byte(0xD4F), p.word(0xD20)),
                         (2, 35, 0, 1, 0x50))
        return p

    def test_f991_role_two_thirteen_rows_triple_request_then_spatial_draw(self):
        p = self.role_two()
        for level in range(13):
            p.put(0xD4D, level)
            p.put(0xD4F, 1)
            p.put(0xD4B, 2)
            p.put(0x9D6, 0x0D37, 2)
            p.put(0x9D3, 0)
            for slot in (0x1818, 0x1838, 0x1858):
                p.put(slot, 0)
            p.run(0x2FF887)
            selected = {0x08CB42, 0x851E, 0xDA97}
            self.assertEqual([pc for pc in p.trace if pc in selected],
                             [0x08CB42, 0x08CB42, 0xDA97] * 3 + [0x08CB42, 0x851E])
            seed, draws = self.draw_words(0x0D37, 7)
            origin = (0xFFF0 + 231 - 8 * level) & 65535
            self.assertEqual((p.word(0xD1D), p.word(0x9D6), p.byte(0xD4F), p.byte(0x9A2)),
                             (origin, seed, max(7, 10 - level // 3), 0x23 if draws[6] & 1 else 0x26))
            for j, slot in enumerate((0x1818, 0x1838, 0x1858)):
                x = origin + (draws[2 * j] & (23 + 8 * level))
                y = 0x50 - 23 + (draws[2 * j + 1] & 47)
                self.assertEqual((p.word(slot + 5), p.word(slot + 8), p.word(slot + 10)), (x, y, 0x0502))
            self.assertEqual((p.db, p.d, p.m, p.ix), (6, 0xD18, 8, 8))

    def test_f991_role_two_stage_clock_and_exit_independent_of_pool(self):
        p = self.role_two()
        for slot in range(0x1818, 0x1D18, 32):
            p.put(slot, 0x0100, 2)
        p.put(0x9D6, 0xA527, 2)
        due = 1
        seed = 0xA527
        for visit in range(1, 317):
            p.run(0x2FF887, limit=2400)
            level = min(12, 1 + (visit - 35) // 25) if visit >= 35 else 0
            self.assertEqual((p.byte(0xD4D), p.byte(0xD1A)), (level, 2 if level == 12 else 0))
            if visit == due:
                due += max(7, 10 - level // 3)
                seed, _ = self.draw_words(seed, 7)
                self.assertEqual(p.trace.count(0xDA97), 3)
            self.assertEqual((p.byte(0xD4F), p.word(0x9D6)), (due - visit, seed))
        self.assertEqual(p.byte(0xD4B), 25)
        p.put(0x1F54, 0x80)
        p.put(0xD4F, 1)
        p.run(0x2FF887)
        self.assertEqual((p.byte(0xD19), p.byte(0xD4F), p.word(0x9D6)), (4, 1, seed))
        p.run(0x2FF887)
        self.assertEqual((p.word(0xD18), p.word(0xD1A), p.word(0xD26)), (0, 0, 0))

    def test_b571_portrait_initialization_depends_on_relative_slot_order(self):
        # Run complete ordinary type-three passes, including submission and the shared animation selector.
        for source, child, delayed in ((0xD18, 0xD58, 0), (0xD58, 0xD18, 1)):
            p = self.probe()
            p.put(0x1E5D, 0x1200, 2)
            p.put(0x1E60, 0x0340, 2)
            p.put(0x1F50, 0x0101, 2)
            p.put(0x1F3F, 0x80)
            p.put(0x1FAD, 6)
            p.put(source, 0x0201, 2)
            p.put(source + 2, 2)
            p.put(source + 10, 0x5C)
            p.put(source + 16, 0x89)
            p.put(source + 22, 0x89)
            p.put(source + 49, 0xA387, 2)
            p.put(source + 52, 3)
            p.put(child + 4, 0xAB)
            p.put(child + 7, 0xCD)
            for visit in range(2 + delayed):
                p.run(0xD1C1, limit=5000)
                self.assertEqual((p.pc, p.m, p.ix), (0xD1E2, 8, 8))
                self.assertEqual(0x29B571 in p.trace, visit == 0)
                self.assertEqual(0x29B3CF in p.trace, visit == delayed)
                self.assertEqual(0x29B52E in p.trace, visit == delayed + 1)
                self.assertEqual((p.word(child), p.word(child + 2), p.byte(child + 14)),
                                 (1, 0, 0) if visit < delayed else
                                 (0x0201, 6, 0) if visit == delayed else (0x0201, 0x0106, 0x81))
                self.assertEqual((p.word(child + 10), p.byte(child + 4), p.byte(child + 7)), (0x015C, 0xAB, 0xCD))
                self.assertEqual((p.word(child + 5), p.word(child + 8)), (0x12C0, 0x0378))
            self.assertEqual((p.byte(child + 0x36), p.word(child + 0x14), p.byte(child + 0x13)), (1, 0xD7DD, 3))
            # The portrait clock ignores $0060. A changed camera does not rewrite its world position.
            p.put(0x1E5D, 0x1208, 2)
            for mouth in (1, 0, 1):
                p.put(0x1F51, mouth)
                p.run(0xD1C1, limit=5000)
                self.assertEqual((p.word(child + 5), p.byte(child + 0x36), p.byte(0x60)), (0x12C0, mouth, 0))
                self.assertIn(0x29B563, p.trace)
            p.put(0x1F50, 0)
            p.run(0xD1C1, limit=5000)
            self.assertEqual((p.byte(child + 1), p.byte(child + 14)), (4, 0x81))
            self.assertIn(0x29B43B, p.trace)
            p.run(0xD1C1, limit=5000)
            self.assertEqual((p.word(child), p.word(child + 2), p.word(child + 14)), (0, 0, 0))

    def test_b571_world_role_uses_blink_and_inverts_only_two_stage_directions(self):
        for stage in (1, 6, 7, 11):
            p = self.probe(0xD18)
            p.put(0x1FAD, stage)
            p.put(0xD22, 0x5C)
            p.put(0x7F8389, 0x53)
            p.run(0x29B3C4, stop={0x29B406})
            attr = 0x13 if stage in (6, 11) else 0x53
            self.assertEqual((p.byte(0xD29), p.byte(0xA41), p.word(0xD4C)), (attr, (attr & 64) ^ 64, 3))

    def test_b571_final_free_slot_and_camera_additions_wrap_independently(self):
        p = self.probe(0xD18, p=C)
        for actor in range(0xD18, 0x1098, 64):
            p.put(actor, 0x0100, 2)
        p.put(0xD29, 0xF5)
        p.put(0x1E5D, 0xFFFF, 2)
        p.put(0x1E60, 0xFFE0, 2)
        p.run(0x29B571)
        self.assertEqual((p.word(0x1098), p.word(0x10A2), p.byte(0x10A9)), (1, 0x015C, 0x35))
        self.assertEqual((p.word(0x109D), p.word(0x10A0), p.m, p.ix, p.x), (191, 24, 8, 8, 0x98))
        self.assertEqual(p.p & C, C)

    def test_b571_visibility_latches_speaking_even_on_exhaustion(self):
        p = self.probe(0xD18)
        for actor in range(0xD18, 0x10D8, 64):
            p.put(actor, 0x0100, 2)
        p.put(0xD2E, 0x89)
        p.run(0x29B48A)
        self.assertEqual((p.pc, p.byte(0xD1B), p.byte(0x9D3)), (0x29B4A9, 0, 0))
        p.put(0x1F50, 0x0301, 2)
        p.run(0x29B48A)
        self.assertEqual((p.byte(0xD1B), p.byte(0xD4E), p.word(0x9A2), p.m, p.ix), (1, 3, 0x005B, 8, 8))
        self.assertIn(0x29B571, p.trace)
        self.assertNotIn(0x29B577, p.trace)
        p.put(0xD58, 0, 2)
        p.put(0x1F3F, 0x80)
        p.run(0x29B48A)
        self.assertNotIn(0x29B571, p.trace)
        self.assertEqual(p.word(0xD58), 0)

    def test_c740_post_action_comparison_and_alternating_offsets(self):
        for action, selected in ((0x10, False), (0x12, True), (0x14, True)):
            for tick in range(16):
                p = self.probe(0xD18, p=C)
                p.put(0xD1A, action)
                p.put(0xD1D, 3, 2)
                p.put(0xD20, 0xFFFC, 2)
                p.put(0x9CC, tick)
                p.put(0x181C, 0x9A)
                p.put(0x181F, 0xBC)
                p.put(0x1827, 0x80)
                p.put(0x1832, 0xCAFE, 2)
                p.run(0x29C3F1, stop={0x29C3FA})
                self.assertEqual(0x29C740 in p.trace, selected)
                self.assertEqual(0xDA97 in p.trace, selected and tick % 8 == 0)
                if selected and tick % 8 == 0:
                    self.assertEqual((p.word(0x1818), p.byte(0x181A), p.byte(0x1827), p.byte(0x1829)),
                                     (1, 0x10, 0, 0x30))
                    self.assertEqual((p.word(0x1822), p.word(0x181D), p.word(0x1820)),
                                     (0x3910, 6, 4) if tick == 8 else (0x3810, 0xFFFD, 0xFFFC))
                    self.assertEqual((p.word(0x1832), p.word(0x1834)), (0, 0xC0))
                    self.assertEqual((p.byte(0x181C), p.byte(0x181F)), (0x9A, 0xBC))
                else:
                    self.assertEqual((p.word(0x1818), p.byte(0x1827), p.word(0x1832)), (0, 0x80, 0xCAFE))

    def test_c740_mode_eight_action_transition_admits_effect_on_same_visit(self):
        p = self.probe(0xD18)
        p.put(0xD1A, 0x10)
        p.put(0xD2E, 0x3A)
        p.put(0xD4B, 1)
        p.put(0xD2B, 2)
        p.run(0x29C3E7, stop={0x29C3FA})
        self.assertLess(p.trace.index(0x29C535), p.trace.index(0x29C740))
        self.assertEqual(p.byte(0xD1A), 0x12)
        self.assertEqual([p.word(a) for a in (0x1822, 0x1842, 0x1862)], [0x002A, 0x0A3F, 0x3810])

    def test_c740_and_ae23_pool_exhaustion_and_last_slot_different_flags(self):
        for entry in (0x29C740, 0x29AE23):
            for available in (True, False):
                p = self.probe(0xD18, p=C | N | V, x=0xFA)
                initial = p.p
                for slot in range(0x1818, 0x1CF8 if available else 0x1D18, 32):
                    p.put(slot, 0x0100, 2)
                p.run(entry)
                self.assertEqual((p.d, p.db, p.m, p.ix, p.x), (0xD18, 6, 8, 8, 0xF8 if available else 0x18))
                self.assertEqual(p.word(0x1CF8), 1 if available else 0x0100)
                self.assertEqual((p.p == initial), entry == 0x29C740)
                if not available:
                    self.assertEqual(span(p, 0x1818, 1280), (b"\x00\x01" + bytes(30)) * 40)

    def test_ae23_only_nonterminal_countdown_and_every_fourth_tick_seed_stationary_effect(self):
        for left in (1, 2):
            for tick in range(8):
                p = self.probe(0xD18)
                p.put(0x9CC, tick)
                p.put(0xD1D, 0xABCD, 2)
                p.put(0xD20, 0xEFAB, 2)
                p.put(0xD29, 0x75)
                p.put(0xD4B, left)
                p.put(0x181C, 0x23)
                p.put(0x181F, 0x45)
                p.put(0x181A, 0x04)
                p.run(0x29A54D, stop={0x29AC40, 0x29AC54})
                self.assertEqual((p.byte(0xD4B), 0x29AE23 in p.trace), (left - 1, left != 1))
                active = left != 1 and tick % 4 == 0
                self.assertEqual((p.word(0x1818), 0xDA97 in p.trace), (int(active), active))
                self.assertEqual((p.byte(0x181C), p.byte(0x181F), p.byte(0x181A)), (0x23, 0x45, 4))
                if active:
                    self.assertEqual((p.word(0x1822), p.byte(0x1829), p.word(0x181D), p.word(0x1820)),
                                     (0x2610, 0x75, 0xABCD, 0xEFAB))

    def test_c740_and_ae23_type_ten_real_dispatcher_lifetimes(self):
        for entry, tick, frames, x, y, layer in (
            (0x29C740, 0, 26, 122, 128, 6),
            (0x29C740, 8, 26, 131, 136, 0),
            (0x29AE23, 0, 6, 128, 128, 0),
        ):
            p = self.probe(0xD18)
            p.put(0xD1D, 128, 2)
            p.put(0xD20, 128, 2)
            p.put(0x9CC, tick)
            p.put(0x181C, 0xBE)
            p.put(0x181F, 0xAF)
            p.run(entry)
            p.run(0xD02D)
            self.assertNotIn(0x03EAC3, p.trace)  # Positive status with no previous submission.
            for visit in range(1, frames + 1):
                p.run(0xD008)
                moving = entry == 0x29C740
                draw = 1 < visit < frames
                steps = min(visit - 1, frames - 2) if moving else 0
                self.assertEqual((0xD859 in p.trace, 0xD9AF in p.trace), (draw, moving and draw))
                self.assertEqual((p.word(0x181D), p.byte(0x181C), p.byte(0x182A)), (x, 0xBE, layer))
                self.assertEqual(p.word(0x1820) * 256 + p.byte(0x181F), y * 256 + 0xAF - 192 * steps)
                self.assertEqual(p.word(0x1818), 0 if visit == frames else 0x0101)
                if visit == 1:
                    self.assertEqual((p.word(0x182C), p.byte(0x182B)), (0xC69B, 6) if moving else (0xDBE9, 2))
                if visit == frames - 1:
                    self.assertTrue(p.byte(0x1827) & 0x80)
            self.assertIn(0xDB5C, p.trace)

    def test_ae4b_link_uses_parent_attributes_and_sets_initial_timer(self):
        for action, stop in ((2, 0x29A923), (10, 0x29A9DD)):
            for attr in (0, 0xF1, 255, 0x06):
                p = self.probe(0xD58)
                p.put(0xD5A, action)
                p.put(0xD64, 0xD18, 2)
                p.put(0xD29, attr)
                p.run(0x29A8D5, stop={stop})
                self.assertEqual((p.x, p.m, p.ix, p.byte(0xD69), p.byte(0xD8B)),
                                 (0x18, 8, 8, (attr & 0xF1) | 10, 30))

    def test_ae6d_restore_depends_on_stage_and_floor_bit_selects_action(self):
        for stage in range(14):
            row = 31 if stage == 9 else 14
            p = self.probe(0xD18)
            p.put(0x1FAD, stage)
            p.run(0x29A2D8, stop={0x29A2DF})
            self.assertEqual((p.a & 255, p.x, p.byte(0xD40), p.byte(0xD54)), (row, stage, row, 255))
            self.assertEqual(p.p & C, C if stage >= 9 else 0)
            self.assertEqual(p.p & (N | Z), N if stage < 9 else 0)
            for floor in (0, 4):
                p.put(0xD43, floor)
                p.put(0xD40, 0)
                p.put(0xD4B, 1)
                p.put(0xD54, 6)
                requests = []
                p.run(0x29A6FE, hooks={0x2AA800: lambda cpu: requests.append(cpu.a & 255)})
                self.assertEqual((p.word(0xD1A), p.byte(0xD40), requests), (0 if floor else 4, row, [8]))

    def test_ae5f_violen_two_countdowns_and_recipe_rotation(self):
        for base in (0, 3, 6):
            for floor in (0, 4):
                p = self.probe(0xD18)
                p.put(0x1FAD, 9)
                p.put(0xD1A, 0x0410, 2)
                p.put(0xD43, floor)
                p.put(0xD4B, 30)
                p.put(0xD54, base)
                requests = []
                hooks = {0x2AA800: lambda cpu: requests.append(cpu.a & 255)}
                for left in reversed(range(30)):
                    p.run(0x29A679, stop={0x29AC40}, hooks=hooks)
                    self.assertEqual((p.byte(0xD4B), requests[-1]), (left or 30, base + (left & 1 if left else 1)))
                new = (base + 3) % 9
                self.assertEqual((p.byte(0xD54), p.byte(0xD1B), p.byte(0x9D3)),
                                 (new, 6 if floor else 8, 2 if floor else 0))
                if not floor:
                    p.run(0x29A679, hooks=hooks)
                    self.assertIn(0xD919, p.trace)
                    self.assertEqual(p.pc, 0x29A73C)
                    p.put(0xD43, 4)
                    p.run(0x29A679, stop={0x29AC40}, hooks=hooks)
                    self.assertEqual((p.byte(0xD1B), p.byte(0xD4B), p.byte(0x9D3)), (6, 30, 2))
                for left in reversed(range(30)):
                    p.run(0x29A679, hooks=hooks)
                    self.assertEqual((p.byte(0xD4B), requests[-1]), (left, new + (left & 1 if left else 2)))
                self.assertEqual((p.word(0xD1A), p.byte(0xD40)), (0, 31))

    def test_ae5f_all_nine_stage_nine_selections_enter_the_recipe_reader(self):
        # Observe CPU control flow only. Anchors and registers start clear.
        for selection in range(9):
            p = self.probe(0xD18)
            p.put(0x1FAD, 9)
            base, part = divmod(selection, 3)
            p.put(0xD54, 3 * base)
            p.put(0xD4B, (3, 2, 1)[part])
            p.run(0x29A6FE)
            self.assertEqual(p.trace.count(0x2AA800), 1)
            self.assertEqual((p.word(0x20), p.d, p.db, p.m, p.ix),
                             ((0xE90C, 0xE91C, 0xE92C, 0xE944, 0xE954, 0xE964, 0xE978, 0xE98F, 0xE9A6)[selection],
                              0xD18, 6, 8, 8))

    def test_ae5f_violen_initial_negative_selector_skips_first_countdown(self):
        for base in (0xFF, 0):
            p = self.probe(0xD18)
            p.put(0xD1A, 0x0010, 2)
            p.put(0xD40, 31)
            p.put(0xD54, base)
            p.run(0x29A3B9, stop={0x29AC40})
            self.assertEqual((p.byte(0xD1B), p.byte(0xD40)), (2, 0))
            p.run(0x29A679, stop={0x29AC54})
            self.assertEqual(p.byte(0xD1B), 2)
            p.put(0xD27, 0x80)
            p.run(0x29A679, stop={0x29AC54})
            self.assertEqual((p.byte(0xD1B), p.byte(0xD4B), p.byte(0xD54), p.byte(0x9A2)),
                             (6 if base else 4, 30, 0, 0x70))


if __name__ == "__main__":
    unittest.main()
