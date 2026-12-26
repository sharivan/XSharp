"""X3 USA carrier selectors and bank-zero transition services.

All inputs are synthetic CPU state, WRAM or device samples. These probes
exercise the configured cartridge and make no claim about displayed frames.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, I, N, V, Z, Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3Bank00ServicesTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    def test_carrier_selector_placement_bytes_and_script_status(self):
        pointers = (0xA338, 0xA33D, 0xA342, 0xA353, 0xA361, 0xA366, 0xA377, 0xA388)
        timers = (255, 255, 6, 6, 255, 4, 4, 4)
        for variant in range(256):
            selectors = (5 + min(variant, 2), 2 if variant in (0, 4) else 3, (0, 1, 4)[min(variant, 2)])
            for entry, index in zip((0x3CB0F6, 0x3CB136, 0x3CB149), selectors):
                for carry in (0, C):
                    p = self.probe(d=0xD18, a=0xA5B6, p=N | V | Z | carry)
                    p.put(0xD23, variant)
                    p.put(0xD2E, 0x91)
                    p.run(entry)
                    last_cmp = 4 if entry == 0x3CB136 else 1
                    expected_c = carry if not variant else int(variant >= last_cmp)
                    self.assertEqual((p.a, p.x, p.y, p.d, p.db), (0xA380, 0xB3, 2, 0xD18, 6))
                    self.assertEqual(p.p & (C | N | V | Z), expected_c | V | (0 if index else Z))
                    self.assertEqual((p.word(0xE), p.word(0xD2C), p.byte(0xD2B)),
                                     (0xA500 | index, pointers[index], timers[index]))
                    self.assertEqual(0x3CB108 in p.trace, entry == 0x3CB0F6 or index == 0)

    def test_carrier_shot_timing_and_retained_variant_after_cargo_failure(self):
        for variant, start, recoil, rest in ((0, 0, 0xA366, 0xA338), (1, 1, 0xA377, 0xA33D), (3, 4, 0xA388, 0xA361)):
            for full in ("none", "cargo", "projectiles", "both"):
                p = self.probe(d=0xD18)
                for offset, value in ((0, 1), (5, 200), (8, 160), (10, 0x35), (11, variant)):
                    p.put(p.d + offset, value)
                p.put(0x9DD, 100, 2)
                p.put(0x9E0, 160, 2)
                p.put(0x9C2, 0x7EC400, 3)
                if full in ("cargo", "both"):
                    for slot in range(0xD58, 0x10D8, 64):
                        p.put(slot, 1)
                if full in ("projectiles", "both"):
                    for slot in range(0x1318, 0x1518, 64):
                        p.put(slot, 1)
                p.run(0x3CAB55, limit=2000)
                action = 2 if variant == 3 or full in ("cargo", "both") else 0
                self.assertEqual((p.byte(0xD1A), p.byte(0xD2F) & 127), (action, 4 if action else start))
                for shot in range(2):
                    p.run(0x3CAC82, stop=(0x3CAC87,))
                    self.assertIn(0x3CAD99 if action else 0x3CAD6A, p.trace)
                    self.assertEqual(0x3CAFDF in p.trace, full in ("none", "cargo"))
                    self.assertEqual((p.byte(0xD1A), p.byte(0xD1B), p.word(0xD2C)), (12, action, recoil))
                    for tick in range(1, 17):
                        p.run(0x3CAC82, stop=(0x3CAC87,))
                        self.assertEqual(p.byte(0xD1A), action if tick == 16 and not shot else 12)
                        self.assertEqual(0x3CB149 in p.trace, shot == 1 and tick == 16)
                    self.assertEqual(p.byte(0xD2F) & 127, start)
                    self.assertEqual(p.byte(0xD4F), shot)
                    if shot:
                        p.run(0x3CAC82, stop=(0x3CAC87,))
                    self.assertEqual((p.byte(0xD1A), p.byte(0xD4F)), (action, 0))
                    self.assertEqual((p.word(0xD2C), p.byte(0xD2B)), (rest, 254) if shot else (recoil + 12, 4))

    def test_carrier_release_first_signal_and_extra_visit_after_terminal(self):
        for variant, ticks in ((0, 24), (1, 18), (4, 24)):
            p = self.probe(d=0xD18)
            p.put(0xD23, variant)
            p.put(0xD2E, 0x91)
            p.put(0xD51, 0xD58, 2)
            p.put(0xD54, 0x1318, 2)
            p.put(0xD34, 0xFD00, 2)
            dive = variant == 4
            if dive:
                p.put(0xD1A, 14)
                p.put(0xD1B, 2)
            p.run(0x3CAEC0 if dive else 0x3CAD43)
            self.assertLess(p.writes.index((0x60D93, 1)), p.writes.index((0x6134D, 1)))
            self.assertIn(0x3CB136, p.trace)
            self.assertEqual(p.word(0xD34), 0x2FF if dive else 0xFD00)
            for tick in range(1, ticks + 1):
                p.run(0x3CAC82, stop=(0x3CAC87,))
                self.assertEqual(p.byte(0xD1B if dive else 0xD1A), 4 if dive else 6)
                self.assertEqual(bool(p.byte(0xD27) & 128), tick == ticks)
            p.run(0x3CAC82, stop=(0x3CAC87,))
            self.assertEqual((p.byte(0xD1B if dive else 0xD1A), p.byte(0xD2B)), (6 if dive else 8, 254))
            if not dive:
                self.assertEqual((p.byte(0xD4C), p.word(0xD56)), (48, 1))

    @staticmethod
    def span(p, base, count):
        return [p.byte(base + i) for i in range(count)]

    def test_scene_display_shadow_writes_and_channel_seven_isolation(self):
        p = self.probe(d=0x1B, ix=16, p=C | V | N | Z)
        for i in range(0xBD, 0xD0):
            p.put(i, 0xFB)
        for i in range(0x8D0, 0x9A2):
            p.put(i, 0xA7)
        p.run(0x009571)
        self.assertEqual((p.m, p.ix, p.db, p.d, p.a, p.x, p.y), (8, 8, 6, 0x1B, 0xFFFF, 0x5E, 0xD8))
        self.assertEqual(p.p & (N | Z | V | C), C | V)
        self.assertEqual([(a, v) for a, v in p.writes if a & 0xFFFF >= 0x2000],
                         [(0x62109, 10), (0x6212E, 23)])
        self.assertEqual(self.span(p, 0xBD, 19), [0, 0, 0, 0, 23, 23, 251, 251, 51, 2, 251,
                                                 51, 0, 1, 0, 0, 0, 251, 243])
        self.assertEqual(p.byte(0x8D0), 0xA7)
        self.assertEqual(self.span(p, 0x8D1, 7), [1, 1, 0x26, 2, 9, 0, 0])
        self.assertEqual(self.span(p, 0x8D8, 202), [0xA7] * 202)
        p.run(0x0095BD)
        self.assertEqual((p.db, p.d, p.a, p.x, p.y), (6, 0x1B, 0xFFFF, 0x56, 0x66))
        self.assertEqual(p.p & (N | Z | V | C), C | V)
        self.assertEqual(self.span(p, 0x8D8, 7), [1, 0, 0x2C, 15, 9, 0, 0])
        self.assertEqual(self.span(p, 0x8DF, 0x952 - 0x8DF), [0xA7] * (0x952 - 0x8DF))
        self.assertEqual(self.span(p, 0x966, 60), [0xA7] * 60)

    def test_scene_pair_distinguishes_staging_descriptor_and_interrupt_publication(self):
        p = Probe(self.image, db=0)
        p.run(0x008016, stop=(0x008047,), limit=6000)
        p.put(0xCE, 0xC3)
        p.put(0xCF, 0xFB)
        for i in range(80):
            p.put(0x902 + i, 0xAA)
            p.put(0x952 + i, i)
        p.run(0x00915C)
        self.assertLess(p.trace.index(0x009571), p.trace.index(0x0095BD))
        expected = [15, 255, 0, 127, 0, 255, 18, 0, 255, 1, 255, 0, 0,
                    127, 19, 32, 19, 1, 23, 0] + list(range(20, 80))
        self.assertEqual(self.span(p, 0x952, 80), expected)
        p.run(0x7E20FA, stop=(0x7E2156,))
        self.assertIn((0x62109, 0xC3), p.writes)
        self.assertIn((0x62105, 0xF3), p.writes)
        p.run(0x7E2156)
        self.assertEqual(p.byte(0xC4), 0xC0)
        for channel, settings in ((7, [1, 0x26, 2, 9, 0, 0]), (6, [0, 0x2C, 15, 9, 0, 0])):
            for index, value in zip((0, 1, 2, 3, 4, 7), settings):
                self.assertIn((0x64300 + 16 * channel + index, value), p.writes)
        self.assertEqual(self.span(p, 0x902, 80), [0xAA] * 80)
        p.run(0x7E2314, stop=(0x7E232B,))
        self.assertEqual(p.writes[0], (0x6420C, 0xC0))
        self.assertEqual(self.span(p, 0x902, 80), expected)

    def test_window_wrappers_restore_status_and_direct_page_for_all_edge_completions(self):
        for mask in range(16):
            for entry in (0x0095DC, 0x03B97C):
                for m, ix in ((16, 8), (8, 8), (16, 16), (8, 16)):
                    p = self.probe(d=0x491, m=m, ix=ix, x=0x1234, y=0x5678, p=C | N | Z | V)
                    status = p.p
                    base = 0xDA if entry == 0x0095DC else p.d
                    for i, (closed, opened) in enumerate(((0xFFFF, 3), (0x100, 220), (0, 5), (255, 190))):
                        p.put(base + 2 * i, closed if mask & (1 << i) else opened, 2)
                    p.run(entry)
                    count = 4 - mask.bit_count()
                    self.assertEqual((p.a, p.x, p.y), (count, count, 9 if mask & 12 else 12))
                    self.assertEqual((p.p, p.db, p.d, p.s), (status, 6, 0x491, 0x1FF))
                    self.assertEqual([p.word(base + 2 * i) for i in range(4)],
                                     [0 if mask & 1 else 3, 255 if mask & 2 else 220,
                                      0 if mask & 4 else 5, 255 if mask & 8 else 190])

    def test_window_raw_count_flags_suffix_and_wrapped_upper_comparison(self):
        for upper in (0, 254, 255, 0x100, 0x8000, 0x80FE, 0x80FF, 0xFFFF):
            p = self.probe(d=0xD05)
            for i, value in enumerate((0x8000, upper, 0, upper)):
                p.put(p.d + 2 * i, value, 2)
            p.put(0x95C, 0xA9)
            p.run(0x03B984)
            clamped = 255 <= upper <= 0x80FE
            expected = 255 if clamped else upper
            count = 0 if clamped else 2
            self.assertEqual((p.a, p.x, p.m, p.ix), (expected & 0xFF00 | count, count, 8, 8))
            self.assertEqual((p.word(0xD07), p.word(0xD0B)), (expected, expected))
            self.assertEqual(p.p & (N | Z | C), (Z if clamped else 0) | (C if expected & 255 == 255 else 0))
            self.assertEqual((p.byte(0x952 + p.y), p.byte(0x95C)), (0, 0xA9))
            if expected & 255 == 255:
                self.assertEqual((p.p & V, p.byte(0), p.y), (V, 1, 9))

    def test_window_prefix_split_at_127_zero_and_inverted_active_spans(self):
        for top, bottom, counts in ((126, 255, [126, 127, 2]), (127, 255, [127, 0, 127, 1]),
                                    (128, 255, [127, 1, 127]), (0, 127, [127, 1]),
                                    (8, 8, [8, 0, 1]), (127, 126, [127, 0, 127, 127, 1, 1])):
            p = self.probe(d=2)
            for i, value in enumerate((5, 233, top, bottom)):
                p.put(2 + 2 * i, value, 2)
            p.put(0x952 + 3 * len(counts), 0xFEAB, 2)
            p.run(0x03B984)
            self.assertEqual(p.y, 3 * len(counts))
            self.assertEqual(self.span(p, 0x952, p.y)[::3], counts)
            self.assertEqual(p.word(0x952 + p.y), 0xFE00)
            if top >= 127:
                self.assertLess(p.writes.index((0x60955, top - 127)), p.writes.index((0x60952, 127)))

    def test_window_bank_zero_rebuild_before_expansion_then_after_contraction(self):
        p = self.probe()
        p.put(0x3B, 4)
        p.run(0x009455, stop=(0x009477,))
        self.assertEqual(self.span(p, 0x952, 10), [112, 255, 0, 1, 0, 255, 1, 255, 0, 0])
        for tick in range(45):
            p.run(0x009400)
            self.assertEqual(p.byte(0x952), 112 - 2 * tick)
            self.assertEqual(p.word(0xDE), max(24, 110 - 2 * tick))
        self.assertEqual((p.byte(0x3B), p.word(0xE0), p.byte(0x1F55)), (6, 201, 1))
        for bottom in range(200, 158, -1):
            p.run(0x0094F9, stop=(0x0094E6,))
            self.assertEqual((p.word(0xE0), p.byte(0x958)), (bottom, bottom - 24 - 127))
        p.run(0x0094F9, stop=(0x00950F,))
        self.assertNotIn(0x0095DC, p.trace)

    def test_window_dedicated_slot_reaches_full_region_before_240_countdown(self):
        p = self.probe(d=0xCC8)
        p.put(0xCD4, 0x9D8, 2)
        p.put(0x9DD, 0x1280, 2)
        p.put(0x9E0, 0x370, 2)
        for visit in range(69):
            p.run(0x03B867, limit=1300)
            self.assertIn(0x03B984, p.trace)
            self.assertEqual(p.byte(0xCCB), 2 if visit < 32 else 4 if visit < 68 else 6)
            self.assertEqual(p.byte(0xD04), 0 if visit < 68 else 240)
            if visit == 32:
                self.assertEqual([p.word(0xD05 + i * 2) for i in range(4)], [0, 255, 111, 112])
        self.assertEqual(self.span(p, 0x952, 10), [127, 0, 255, 127, 0, 255, 1, 0, 255, 0])

    def test_window_carry_arm_keeps_camera_and_screen_words_separate(self):
        for low in (0, 1, 95, 96, 97, 255):
            p = self.probe(d=0xD18)
            p.put(0xD4C, 0x500 + low, 2)
            p.put(0x1E60, 0x40C, 2)
            p.run(0x07B325)
            top = max(0, 96 - low)
            self.assertEqual((p.d, p.word(0x973), p.word(0x976)), (0xD18, 0x500 + low, 0x40C))
            self.assertEqual([p.word(i) for i in (2, 4, 6, 8)], [0, 255, top, 110])
            self.assertEqual(self.span(p, 0x955 if top else 0x952, 7), [110 - top, 0, 255, 1, 255, 0, 0])

    def test_irq_restore_bridge_retains_bank_and_wide_indexes(self):
        p = self.probe(d=0x913, ix=16, m=16, x=0x1234, y=0x5678, p=C | Z | V)
        p.put(0x1FF8, 0xB724AE, 3)
        p.run(0x0088A2)
        self.assertEqual((p.a, p.x, p.y, p.m, p.ix, p.d, p.db), (0x2381, 0x1234, 0x5678, 8, 16, 0x913, 6))
        self.assertEqual(p.p & (N | Z | C | V | I), N | I | C | V)
        self.assertEqual(self.span(p, 0x1FF8, 3), [0xC0, 0x23, 0xB7])
        self.assertEqual([(a, v) for a, v in p.writes if a >= 0x60000],
                         [(0x61FF8, 0xC0), (0x61FF9, 0x23), (0x600C3, 0x81), (0x64200, 0x81)])
        self.assertLess(p.trace.index(0x04DA70), p.trace.index(0x0088B9))

    def test_irq_opening_48_admitted_phase_visits_and_double_commit(self):
        p = Probe(self.image, db=0)
        p.run(0x008016, stop=(0x008047,), limit=6000)
        self.assertEqual(self.span(p, 0x1FF8, 3), [0xC0, 0x23, 0x7E])
        p.run(0x078000, stop=(0x0780A9,))
        p.run(0x0780BF, stop=(0x0780CC,))
        milestones = {8: (1, 0xFFF0, 32, 0x40), 29: (2, 0xFFB1, 32, 0xE8),
                      40: (3, 0xFFB1, 4, 0), 48: (3, 0xFFB1, 4, 0)}
        for visit in range(1, 49):
            p.put(0x1FDD, 1)
            p.run(0x078186)
            done = visit == 48
            if visit in milestones:
                self.assertEqual((p.byte(0xA5C), p.word(0x9ED), p.byte(0xA58), p.byte(0xA5A)), milestones[visit])
            if visit >= 40:
                self.assertEqual((p.byte(0xA5B), p.byte(0xA5D)), (0x90, 48 - visit))
            self.assertEqual((p.byte(0x1FDD), p.byte(0xA5E)), (0, 0) if done else (1, 1))
            self.assertEqual(p.word(0x1FF8), 0x23C0 if done else 0x24AE)
            self.assertEqual([v for a, v in p.writes if a == 0x64200], [0x81, 0x81] if done else [])
        self.assertIn(0x07821A, p.trace)
        self.assertEqual((p.word(0x42), p.word(0x40)), (0x9668, 0x101))
        self.assertLess(p.writes.index((0x42, 0x68)), p.writes.index((0x40, 1)))
        self.assertLess(p.writes.index((0x40, 1)), p.writes.index((0x60A5E, 0)))

    def test_irq_direct_secondary_body_wrap_and_later_actor_wait(self):
        for entry in (0x078212, 0x07826A):
            p = self.probe()
            p.run(entry)
            self.assertEqual(p.byte(0xA5D), 255)
            self.assertNotIn(0x0088A2, p.trace)
            p.put(0xA5D, 1)
            p.run(entry)
            self.assertEqual(p.trace.count(0x04DA70), 2)
            self.assertEqual((p.word(0x1FF8), p.word(0x42), p.word(0x40)), (0x23C0, 0x9668, 0x101))
        p = self.probe()
        p.put(0xD55, 1)
        p.put(0x42, 0xA35D, 2)
        remaining = []
        p.run(0x07815B, hooks={0x00816E: lambda cpu: remaining.append(cpu.byte(0xA5F))}, limit=2000)
        self.assertEqual(remaining, list(range(126, 0, -1)))
        self.assertEqual((p.trace.count(0x04DA70), p.word(0x42), p.byte(0xA5F)), (1, 0xA35D, 0))
        self.assertEqual(self.span(p, 0x38, 5), [0, 4, 4, 0, 0])

    def test_opening_short_and_complete_resets_preserve_distinct_boundaries_and_flags(self):
        for entry, length in ((0x008B7C, 24), (0x0090DE, 272)):
            p = self.probe(d=0x15A, m=16, ix=16, p=C | Z | V, a=0x91AB, x=0x5678, y=0x1234)
            for address in range(0x9D7, 0xAE9):
                p.put(address, 0xEC)
            p.run(entry)
            self.assertEqual((p.a, p.d, p.db, p.m), (0x91AB, 0x15A, 6, 8))
            self.assertEqual((p.byte(0x9D7), p.byte(0x9D8 + length)), (0xEC, 0xEC))
            offsets = range(0, 24, 2) if length == 24 else range(270, -1, -2)
            self.assertEqual(p.writes, [(0x609D8 + i + j, 0) for i in offsets for j in (0, 1)])
            if length == 24:
                self.assertEqual((p.ix, p.x, p.y, p.p & (C | Z | V | N)), (16, 0x5678, 0x1234, C | Z | V))
            else:
                self.assertEqual((p.ix, p.x, p.y, p.p & (C | Z | V | N)), (8, 0xFE, 0x34, C | N | V))

    def test_opening_short_reset_near_and_far_seeds(self):
        for start, stop in ((0x008969, 0x008987), (0x078074, 0x078089)):
            p = self.probe()
            for address in range(0x9D8, 0xA00):
                p.put(address, 0x99)
            p.run(start, stop=(stop,))
            expected = [0] * 24
            if start == 0x008969:
                expected[6] = expected[14] = 1
                self.assertEqual((p.word(0xB7), p.word(0xBB)), (256, 256))
            else:
                expected[17] = 16
                self.assertIn(0x008B78, p.trace)
            self.assertEqual(self.span(p, 0x9D8, 24), expected)
            self.assertEqual(p.byte(0x9FF), 0x99)

    def test_menu_task_gate_then_full_clear_before_three_choices(self):
        for choice, target in enumerate((0x008FF2, 0x008FFE, 0x009031)):
            p = self.probe()
            p.put(0x3C, choice)
            p.put(0x9FF, 0x8A)
            p.put(0xAE7, 0x31A5, 2)
            p.put(0x70, 1)
            p.run(0x008FCD, stop=(0x00867B,))
            self.assertEqual((p.pc, p.byte(0x3A)), (0x00867B, 1))
            p.run(0x008FCD)
            self.assertEqual((p.byte(0x9FF), p.word(0xAE7)), (0x8A, 0x31A5))
            p.put(0x70, 0)
            p.run(0x008FCD, stop=(target,))
            self.assertEqual((p.pc, p.byte(0x9FF), p.word(0xAE7)), (target, 0, 0x3100))
            self.assertEqual((p.word(0x9A2), p.byte(0x9D3)), (0x02F6, 2))
            self.assertLess(p.writes.index((0x609D9, 0)), p.writes.index((0x609A2, 0xF6)))

    def test_pause_high_command_wrap_alias_and_status(self):
        for cursor in range(0, 32, 2):
            p = self.probe(y=0x4180, a=0xCA00, m=16, ix=16, p=C | N | V)
            p.put(0x9D3, cursor)
            p.run(0x008555)
            next_cursor = (cursor + 2) & 30
            self.assertEqual(p.writes, [(0x609A2 + cursor, 255), (0x609A3 + cursor, 128), (0x609D3, next_cursor)])
            self.assertEqual((p.a, p.x, p.y, p.m, p.ix), (0xCA00 | next_cursor, cursor + 2, 128, 8, 8))
            self.assertEqual(p.p & (C | V | N | Z), C | V | (Z if not next_cursor else 0))
        # The last append catches the reader at zero. No device sample is required.
        p.run(0x088409)
        self.assertEqual(p.writes, [])

    def test_pause_admission_health_flags_and_mapped_start(self):
        for trigger, action, pressed, admitted, saves_brightness in (
                (0, 0, 0, False, False), (0, 0, 16, True, True),
                (32, 0, 0, True, False), (32, 0x76, 0, False, False), (32, 0x76, 16, True, True)):
            for inhibit in (None, 0x1F4F, 0xA56, 0x9FF):
                p = self.probe()
                p.put(0x9FF, 0x8C)
                p.put(0x1F5D, trigger | 2)
                p.put(0x9DA, action)
                p.put(0xA13, pressed)
                p.put(0x1FAE, 2)
                p.put(0xB4, 0xAD)
                if inhibit:
                    p.put(inhibit, 128 if inhibit == 0x9FF else 1)
                p.run(0x00A2FA, stop=(0x00A348,))
                accept = admitted and not inhibit
                self.assertEqual(0x00A370 in p.trace, accept)
                self.assertEqual(p.byte(0x1F5B), 13 if accept and saves_brightness else 0)
                self.assertEqual(p.byte(0x1F5D), 66 if accept and not saves_brightness else trigger | 2)
                self.assertEqual(p.byte(0x9D3), 2 if accept else 0)

    def test_pause_final_pair_follows_task_gate_and_delayed_acknowledgment(self):
        p = Probe(self.image, db=0)
        p.run(0x008016, stop=(0x008047,), limit=6000)
        p.put(0x7F5E, 0)
        p.put(0x9FF, 0x8C)
        p.put(0xA13, 16)
        p.put(0x9D3, 0x1C1C, 2)
        p.put(0x9D1, 0xCA)
        p.put(0x40, 1)
        p.put(0xE4, 0x1234, 2)
        visits = []

        def suspend(cpu):
            visits.append((cpu.trace[-1], cpu.byte(0x9D3), cpu.byte(0x9D1)))
            if len(visits) == 3:
                cpu.put(0x40, 0)

        p.run(0x00A2FA, hooks={0x008647: suspend, 0x008162: suspend}, limit=2000)
        self.assertEqual(visits, [(0xA354, 0, 0xCA), (0xA357, 0, 0xCA), (0xA357, 0, 0xCA)])
        self.assertLess(p.trace.index(0xA370), p.trace.index(0x038E42))
        self.assertLess(p.trace.index(0x038E42), p.trace.index(0x008555))
        self.assertEqual((p.word(0x7FB402), p.word(0xE4)), (0x1234, 0))
        self.assertEqual((p.byte(0xD6), p.byte(0x9D1), p.byte(0x9D3)), (0xCA, 0, 2))
        p.put(0x2142, 1)
        p.run(0x7E2409)
        self.assertEqual(p.writes, [])
        for ack, command, value, control, reader in ((0, 241, 0, 0, 30), (1, 241, 0, 0, 0), (2, 255, 128, 2, 2)):
            p.put(0x2142, ack)
            p.run(0x7E2409)
            self.assertEqual(p.writes, [(0x7EFFFE, ack + 1), (0x62141, value), (0x62142, 0),
                                        (0x62143, control), (0x62140, command), (0x609D4, reader)])

    def test_pause_snapshot_all_bytes_preserved_and_inverse_copy_order(self):
        live = list(range(0xE2, 0xEE)) + list(range(0x700, 0x880))
        original = [(i * 19 + 37) & 255 for i in range(len(live))]
        guards = (0xE1, 0xEE, 0x6FF, 0x880, 0x7FB3FF, 0x7FB58C)
        for bank, flags in ((0, Z), (6, 0), (0x86, N)):
            p = Probe(self.image, db=bank, d=0xD18, m=16, ix=16, p=C | V)
            for address, value in zip(live, original):
                p.put(address, value)
            for address in guards:
                p.put(address, 0xC1)
            p.run(0x00A370)
            self.assertEqual(p.writes[1:], list(enumerate(original, 0x7FB400)))
            self.assertEqual((p.a, p.x, p.y, p.m, p.ix), (0xFFFF, 0x80, 0x8C, 8, 8))
            self.assertEqual((p.db, p.d, p.p & (N | Z | V | C)), (bank, 0xD18, flags | V | C))
            for address in live:
                p.put(address, 0)
            p.run(0x00A38F)
            self.assertEqual(p.writes[1:], list(zip(live, original)))
            self.assertEqual((p.a, p.x, p.y, p.m, p.ix), (0xFFFF, 0x8C, 0x80, 8, 8))
            self.assertEqual((p.db, p.d, p.p & (N | Z | V | C)), (bank, 0xD18, flags | V | C))
            self.assertEqual([p.byte(address) for address in guards], [0xC1] * len(guards))

    def test_pause_restore_gates_zero_counts_and_unaligned_stale_pointers(self):
        pointers = (0xB48, 0xB89, 0xC07, 0x10D8, 0x12F8, 0xB60)
        for entry in (0x008DB7, 0x009C9A):
            for control in (0, 0x40, 0x80, 0x81, 0xC0, 0xC1):
                p = Probe(self.image, db=0)
                p.run(0x008016, stop=(0x008047,), limit=6000)
                p.put(0x7F5E, 0)
                p.put(0x1F37, control)
                p.put(0xA66, 1)
                p.put(0x1E5D, 0xFE90, 2)
                p.put(0xD6, 0x7A)
                p.put(0x1FAE, 2)
                for i, pointer in enumerate(pointers):
                    p.put(0x700 + 64 * i + 62, pointer, 2)
                p.run(0x00A370)
                for i, pointer in enumerate(pointers):
                    p.put(0x700 + 64 * i + 62, 0, 2)
                    p.put(pointer + 4, 0x7359AB, 3)
                p.run(entry, stop=(0x008625, 0x00A5A6, 0x00C5CE), limit=3500)
                skip = entry == 0x009C9A and control & 1
                restored = bool(control & 128) and not skip
                moved = restored and control & 64
                self.assertEqual(0x00A38F in p.trace, restored)
                self.assertEqual(0x00A3EE in p.trace, bool(moved))
                self.assertEqual([p.word(ptr + 5) for ptr in pointers],
                                 [0x10 if moved and 1 <= i <= 4 else 0x7359 for i in range(6)])
                self.assertEqual([p.byte(ptr + 4) for ptr in pointers], [0xAB] * 6)
                self.assertEqual(p.byte(0x1F71), int(restored))
                if skip:
                    self.assertEqual((p.byte(0xD2), p.byte(0x1FD5), p.byte(0x1F37)), (10, 10, control))
                elif restored:
                    self.assertEqual((p.byte(0x9D1), p.byte(0x1F37)), (0x7A, 0))
                    self.assertEqual(p.pc, 0x008625 if entry == 0x008DB7 else 0x00A5A6)


if __name__ == "__main__":
    unittest.main()
