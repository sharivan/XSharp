"""X1 CPU-level checks for returns and fallthroughs in bank $80.

Use the verified images as read-only input. No task switching, external audio
processing, interrupt scheduling or hardware rendering is performed.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, M, N, V, X, Z, Probe


def ignore(cpu):
    """Hook a dependency outside the reviewed contract."""


def values(cpu, addr, count):
    return tuple(cpu.byte(addr + i) for i in range(count))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for the X1 USA cases")
class X1Bank80Returns(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def probe(self, **registers):
        return Probe(self.rom, db=0x86, **registers)

    def lift(self, phase, status=0x81):
        cpu = self.probe()
        slot = 0xE68
        cpu.put(slot, status)
        cpu.put(slot + 1, phase)
        cpu.put(slot + 10, 0x48)
        cpu.put(slot + 8, 208, 2)
        cpu.put(slot + 5, 5632, 2)
        cpu.put(slot + 14, 0xA5)
        cpu.put(slot + 34, 0xBEEF, 2)
        return cpu

    def test_fb33_short_and_long_returns_to_ordinary_and_restricted_scans(self):
        for entry, resume, short_low in ((0x80D500, 0x80D50F, 14), (0x80D51D, 0x80D52E, 45)):
            for phase in (0, 2, 4):
                cpu = self.lift(phase)
                cpu.run(entry, stop=(resume,))
                frame = list(zip(range(0x1FF, 0x1FA, -1), (0xD5, short_low, 0x80, 0xFB, 0x32)))
                self.assertEqual([(k, v) for k, v in cpu.writes if 0x1FB <= k <= 0x1FF][:5], frame)
                self.assertEqual(cpu.trace[-2:], [0x8283A2 if phase == 4 else 0x87C0AD, 0x80FB33])
                self.assertEqual((cpu.pc, cpu.s, cpu.db, cpu.d, cpu.ix), (resume, 0x1FF, 0x86, 0xE68, 8))
                self.assertEqual((cpu.word(0xE8A), cpu.word(0xE8C)), (5632, 208) if short_low == 14 else (0xBEEF, 0))
                if phase == 0:
                    self.assertEqual((cpu.m, cpu.a, cpu.p & (N | Z)), (16, 0xD29C, N))
                    self.assertEqual((cpu.word(0xE6D), cpu.word(0xE70)), (6208, 352))
                elif phase == 2:
                    self.assertEqual((cpu.m, cpu.a, cpu.p & (N | Z | C)), (8, 208, N))
                else:
                    self.assertEqual((cpu.m, cpu.word(0xE68)), (8, 0))

    def test_fb33_next_slot_uses_byte_widths_and_positive_restricted_lift_is_skipped(self):
        for start in (0x80D500, 0x80D51D):
            cpu = self.lift(0)
            cpu.put(0xEA8, 0x481, 2)
            cpu.put(0xEB2, 0x48)
            cpu.run(start)
            self.assertEqual(cpu.trace.count(0x80FB33), 2)
            self.assertEqual((cpu.word(0xE68), cpu.word(0xEA8)), (0x281, 0))
            self.assertEqual((cpu.s, cpu.m, cpu.ix, cpu.d), (0x1FF, 8, 8, 0x11E8))
        cpu = self.lift(0, 1)
        cpu.run(0x80D51D)
        self.assertNotIn(0x80FB33, cpu.trace)
        self.assertIn(0x82808F, cpu.trace)
        self.assertEqual((cpu.word(0xE68), cpu.word(0xE6D), cpu.word(0xE8A)), (1, 5632, 0xBEEF))

    @staticmethod
    def gauge_writes(cpu, base=0x740):
        return [(address - base, value) for bus, value in cpu.writes if base <= (address := bus & 65535) < base + 80]

    def test_da31_boss_gauge_all_health_values_then_clean_and_dirty_refresh(self):
        for hp in range(33):
            cpu = self.probe(ix=16, a=0xBEFF, p=C | N | V)
            cpu.put(0x1F0E, 0xE68, 2)
            cpu.put(0xE8F, hp)
            cpu.put(0xE6, 0xBD)
            cpu.run(0x80DA24)
            self.assertEqual(values(cpu, 0xE4, 3), (24, 6, 0xBD))
            self.assertEqual(values(cpu, 0x903, 3), (0xAA,) * 3)
            self.assertEqual((cpu.byte(0x1F10), cpu.byte(0xE8F)), (2, hp))
            self.assertEqual((cpu.m, cpu.ix, cpu.a, cpu.x, cpu.y, cpu.p & (N | Z | V | C)), (8, 16, 132, 24, 0xE68, N | C))
            self.assertEqual(values(cpu, 0x740, 4), (232, 80, 170, 52))
            self.assertEqual(values(cpu, 0x75C, 4), (232, 224, 128, 52))
            full = [(64 - 16 * i, 128) for i in range(hp // 8)]
            if hp % 8:
                full.append((80 - 2 * hp, 128))
            empty = [(64 - 2 * hp - 16 * i, 130) for i in range((32 - hp) // 8)]
            rows = full + empty + [(16, 130), (0, 132)]
            self.assertEqual(len(rows), 6)
            self.assertEqual([values(cpu, pos, 4) for pos in range(0x744, 0x75C, 4)], [(232, y, t, 52) for y, t in rows])
            cpu.run(0x80DA24)
            self.assertEqual((cpu.a, cpu.x, cpu.pc, self.gauge_writes(cpu)), (hp, 2, 0x80DB28, []))
            cpu.put(0xE8F, 128 | hp)
            cpu.run(0x80DA24)
            self.assertEqual(self.gauge_writes(cpu), [(5 + 4 * i + j, v) for i, row in enumerate(rows) for j, v in enumerate(row)])
            self.assertEqual(cpu.byte(0xE8F), hp)

    def test_da31_high_byte_owner_reservation_hide_hold_release_and_unclamped_input(self):
        cpu = self.probe(ix=16)
        cpu.run(0x80DA24)
        self.assertEqual((cpu.pc, cpu.writes), (0x80DA23, []))
        cpu.put(0x1F0E, 0x1100, 2)
        cpu.put(0x1F10, 6)
        hides = [(i, 224) for i in range(25, 0, -4)]
        for next_phase, pointer, writes in ((8, 0x1100, hides), (8, 0x1100, []), (0, 0, hides)):
            if pointer == 0:
                cpu.put(0x1F10, 4)
            cpu.run(0x80DA24)
            self.assertEqual((cpu.byte(0x1F10), cpu.word(0x1F0E), values(cpu, 0xE4, 2)), (next_phase, pointer, (24, 6)))
            self.assertEqual(self.gauge_writes(cpu), writes)
        for hp, end in ((33, 28), (127, 72)):
            cpu.put(0x1F0E, 0xE68, 2)
            cpu.put(0x1F10, 2)
            cpu.put(0xE8F, 128 | hp)
            cpu.run(0x80DA24)
            self.assertEqual(cpu.x, end)
            self.assertEqual(self.gauge_writes(cpu)[-2:], [(end + 1, 0), (end + 2, 132)])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2") and os.environ.get("XSHARP_TEST_ROM_X3"),
                         "Set all three images for the boss gauge comparison")
    def test_da31_only_x1_advances_the_init_selector_before_the_following_visit(self):
        # Compare CPU writes by offset. No MMIO readback on X2/X3.
        cases = (("X1", 0x80DA24, 0x86, 0x1F0E, 0x740), ("X2", 0x00D6E5, 6, 0x1F1F, 0x6040),
                 ("X3", 0x0392BF, 6, 0x1F1F, 0x6040))
        first = None
        for game, entry, db, pointer, base in cases:
            cpu = Probe(asm.load_game(game), db=db, ix=16)
            cpu.put(pointer, 0xE68, 2)
            cpu.put(0xE8F, 27)
            for tick in range(2):
                cpu.run(entry)
                if first is None:
                    first = self.gauge_writes(cpu, base)
                    self.assertEqual(len(first), 46)
                self.assertEqual(cpu.byte(pointer + 2), 2 if game == "X1" else 0)
                self.assertEqual(self.gauge_writes(cpu, base), [] if tick and game == "X1" else first)

    def load_title_demo(self, counter):
        cpu = self.probe()
        cpu.put(0x3A, 22)
        cpu.put(0xD7, 1, 2)
        cpu.put(0x7EFFC7, counter)
        cpu.put(0, 0x6B)
        cpu.put(0x7FA407, 0xB4)
        selectors = []
        cpu.run(0x808CB1, hooks={0x808995: ignore, 0x80B301: lambda p: selectors.append(p.y)}, limit=12000)
        self.assertEqual(selectors, [10])
        self.assertEqual(cpu.trace.count(0x809038), 8193)
        self.assertEqual((cpu.byte(0x7FA406), cpu.byte(0x7FA407)), (0x6B, 0xB4))
        self.assertEqual(cpu.byte(0x7EFFC7), counter ^ 1)
        self.assertEqual((cpu.byte(0x39), cpu.byte(0x3A), cpu.byte(0x1F7A)), (6, 0, 3))
        cpu.run(0x809074, hooks=dict.fromkeys((0x808B90, 0x80891B, 0x80DB55, 0x808BCB), ignore), stop=(0x808A45,))
        self.assertEqual((cpu.byte(0x3A), cpu.byte(0x1F81), cpu.byte(0x7F8400)), (2, 0, 0))
        self.assertEqual((cpu.db, cpu.d, cpu.s, cpu.m, cpu.ix), (0x86, 0, 0x1FF, 8, 8))
        return cpu

    def test_e3df_title_record_pair_count_real_decoding_and_end_rng_restore(self):
        # Fast-forward only the unchanged repeats. Every pair is decoded from
        # the verified image. The first interval also runs at normal cadence.
        cpu = self.load_title_demo(0)
        cpu.put(0xBA6, 0x1234, 2)
        cpu.put(0x1F26, 1)
        cpu.run(0x80E2D2)
        base = 0x7F8400
        self.assertIn(0x80E3DF, cpu.trace)
        self.assertEqual((cpu.word(base + 2), cpu.word(0xBA6)), (0x1234, 0x660D))
        self.assertEqual((cpu.byte(0xB9C), cpu.byte(0x1F7A), cpu.byte(0x1F81), cpu.byte(0x1F26)), (18, 3, 0, 0))
        self.assertEqual((cpu.byte(base), cpu.byte(base + 1), cpu.word(base + 13)), (2, 19, 1818))
        previous = 0
        ticks = 0
        for index in range(909):
            first, second = asm.read(self.rom, 0x8CE03A + index * 2, 2)
            duration = second & 63
            self.assertGreater(duration, 0)
            ticks += duration
            high = (first & 0xCF) | ((second >> 2) & 0x10)
            low = (first & 0x30) | (second & 0x80)
            mask = (high << 8) | low
            if index:
                cpu.put(base + 1, 1)
                cpu.run(0x80E2D2)
                self.assertEqual(cpu.byte(base + 1), duration)
            else:
                for left in range(duration - 1, 0, -1):
                    cpu.run(0x80E2D2)
                    self.assertEqual(cpu.byte(base + 1), left)
            self.assertEqual((cpu.byte(base), cpu.word(base + 8)), (2, 2 * index))
            self.assertEqual((cpu.word(0xBDE), cpu.word(0xBE0), cpu.word(0xBE2)), (mask, previous, mask & ~previous))
            previous = mask
        self.assertEqual(ticks, 8975)
        cpu.put(base + 1, 1)
        cpu.run(0x80E2D2)
        self.assertEqual((cpu.byte(base), cpu.word(base + 8), cpu.word(0xBA6)), (4, 1818, 0x1234))
        self.assertEqual(values(cpu, 0xBDE, 6), (0,) * 6)
        self.assertEqual((cpu.db, cpu.d, cpu.s, cpu.m, cpu.ix), (0x86, 0, 0x1FF, 8, 8))
        self.assertEqual(cpu.p & (N | Z), N)  # Final PLB, not the last button mask.
        cpu.put(0xBA6, 0x4321, 2)
        cpu.put(0xBDE, 255)
        cpu.run(0x80E2D2)
        self.assertEqual((cpu.word(0xBA6), values(cpu, 0xBDE, 6)), (0x4321, (0,) * 6))

    def test_e3df_first_visit_overwrites_decoded_word_and_uses_absolute_bank_for_two_clears(self):
        cpu = self.load_title_demo(1)
        for bank in (0, 0x7F0000):
            cpu.put(bank + 0x1F7B, 0x53)
            cpu.put(bank + 0x1F7E, 0x74)
        cpu.put(0x7F8440, 0xD335, 2)
        cpu.run(0x80E2D2)
        self.assertEqual((cpu.byte(0x1F7B), cpu.byte(0x1F7E)), (0x53, 0x74))
        self.assertEqual((cpu.byte(0x7F1F7B), cpu.byte(0x7F1F7E)), (0, 0))
        self.assertEqual((cpu.word(0xBDE), cpu.word(0xBE0), cpu.word(0xBE2)), (0x3500,) * 3)
        self.assertEqual([v for k, v in cpu.writes if k == 0xBDE], [0xB0, 0])
        cpu.run(0x80E2D2)
        self.assertEqual((cpu.word(0xBDE), cpu.word(0xBE0), cpu.word(0xBE2)), (0x15B0, 0x3500, 0xB0))

    def test_e3df_zero_duration_wraps_and_absolute_limit_precedes_recorded_length(self):
        for duration, offset, bound, expected in ((0, 0, 2, 2), (1, 0, 2, 4), (1, 0, 4, 2),
                                                   (1, 0x1BFA, 0x2000, 2), (1, 0x1BFC, 0x2000, 4)):
            cpu = self.probe()
            base = 0x7F8400
            cpu.put(base, 2)
            cpu.put(base + 1, duration)
            cpu.put(base + 8, offset, 2)
            cpu.put(base + 13, bound, 2)
            cpu.put(base + 67 + offset, 0xEA)
            cpu.run(0x80E2D2)
            self.assertEqual((cpu.byte(base), cpu.byte(base + 1)), (expected, 42 if duration else 255))
            self.assertEqual(cpu.word(base + 8), offset + (2 if duration else 0))
            self.assertEqual(0x80E470 in cpu.trace, bool(duration and offset != 0x1BFC))

    def test_e2f4_candidate_recorder_with_explicit_scratch_bank_and_effective_locations(self):
        # No live caller established. Use ordinary WRAM at DBR:$0000 to
        # separate absolute stores from D=0 scratch and long-address sources.
        cpu = Probe(self.rom, db=0x7F)
        base = 0x7F0000
        for k in range(0x1F83, 0x1F9D):
            cpu.put(k, k & 255)
        cpu.put(0xBDE, 0xB6E1, 2)
        cpu.put(0xBA6, 0x1234, 2)
        cpu.put(0xB9C, 13)
        cpu.put(0x1F7A, 5)
        cpu.put(0x1F81, 2)
        cpu.put(base + 1, 0xFFFF, 2)
        cpu.run(0x80E2E8)
        self.assertIn(0x80E2F4, cpu.trace)
        self.assertEqual((cpu.m, cpu.ix, cpu.db, cpu.d), (16, 8, 127, 0))
        self.assertEqual((cpu.byte(0x7F8400), cpu.byte(0x1F26), cpu.word(base + 1)), (2, 1, 0))
        self.assertEqual((cpu.word(base + 4), cpu.word(base + 6), cpu.word(base + 8)), (0xB6E1, 0x1234, 0))
        self.assertEqual(values(cpu, base + 10, 5), (13, 5, 2, 0, 0))
        self.assertEqual(values(cpu, base + 16, 25), (*range(131, 135), 154, 153, *range(135, 153), 156))
        self.assertEqual((cpu.word(base + 64), cpu.word(0x7F8440)), (0xC0A6, 0))
        # Use the tick handler separately with byte A, as its first INC requires.
        cpu.p |= M
        for count in range(1, 64):
            cpu.run(0x80E34D)
            self.assertEqual((cpu.byte(base + 1), cpu.word(base + 8)), (count, 0) if count < 63 else (0, 2))
        self.assertEqual((cpu.word(base + 64), cpu.word(base + 66)), (0xFFA6, 0xC0A6))
        self.assertEqual((cpu.word(base + 13), cpu.m, cpu.ix), (2, 8, 16))
        cpu.put(0xBDE, 0xB6E0, 2)  # A dropped input bit still splits the run.
        cpu.run(0x80E34D)
        self.assertEqual((cpu.word(base + 66), cpu.word(base + 68), cpu.word(base + 13)), (0xC1A6, 0xC0A6, 4))
        cpu.put(base + 8, 0x1BFE, 2)
        cpu.put(base + 1, 62)
        cpu.run(0x80E34D)
        self.assertEqual((cpu.byte(0x7F8400), cpu.word(base + 13)), (4, 0x1C00))

    def attract(self, hp, gauge=2):
        cpu = self.probe()
        for key, value in ((0x39, 6), (0x3A, 2), (0x3B, 2), (0x1F11, gauge), (0x1F12, 6), (0x1F9A, 16),
                           (0xBCF, hp), (0x7F8400, 2), (0x7F8401, 2), (0x60, 1), (0x70, 1)):
            cpu.put(key, value)
        cpu.put(0x7F8440, 0x82B0, 2)
        cpu.put(0xBDE, 0x1112, 2)
        return cpu

    def attract_visit(self, cpu):
        cpu.run(0x809074, hooks={0x80D203: ignore, 0x80DC4C: ignore}, stop=(0x808100, 0x80C43A), limit=2000)
        self.assertEqual((cpu.d, cpu.db, cpu.m, cpu.ix, cpu.s), (0, 0x86, 8, 8, 0x1FF))

    def test_9126_live_hud_precedes_health_test_and_three_clears_only_touch_low_bytes(self):
        for hp in (0, 1, 0x80, 0x81):
            for gauge in (2, 6):
                cpu = self.attract(hp, gauge)
                self.attract_visit(cpu)
                final = hp if gauge == 6 else hp & 127
                self.assertLess(cpu.trace.index(0x809126), cpu.trace.index(0x809136))
                self.assertEqual((cpu.pc, cpu.byte(0xBCF), cpu.byte(0x3B)), (0x809148, final, 2 if final else 4))
                self.assertEqual(values(cpu, 0xBDE, 6), (176, 128, 18, 17, 160, 128) if final else (0, 128, 0, 17, 0, 128))
                self.assertEqual(cpu.p & (N | Z), final & 128)
                if not final:
                    self.attract_visit(cpu)
                    self.assertEqual(cpu.pc, 0x809148)
                    self.assertEqual(cpu.p & (N | Z), Z)
                    self.assertNotIn(0x80E2D2, cpu.trace)
                    self.assertEqual(values(cpu, 0xBDE, 6), (0, 128, 0, 17, 0, 128))
                    cpu.put(0x1F0B, 1)
                    self.attract_visit(cpu)
                    self.assertEqual((cpu.pc, cpu.word(0x60), cpu.word(0x70)), (0x808100, 0, 0))

    def test_9126_demo_end_takes_priority_and_random_draw_follows_restore_before_stage_exit(self):
        cpu = self.attract(8)
        cpu.put(0x7F8401, 1)
        cpu.put(0x7F8402, 0x1234, 2)
        cpu.put(0x7F840D, 2, 2)
        cpu.put(0x1F23, 0x80)
        cpu.put(0x1F0B, 1)
        self.attract_visit(cpu)
        self.assertLess(cpu.trace.index(0x80E484), cpu.trace.index(0x849086))
        self.assertNotIn(0x809131, cpu.trace)
        self.assertEqual((cpu.word(0xBA6), cpu.byte(0x7F8400), cpu.byte(0x3B), cpu.pc), (0x366A, 4, 4, 0x809148))
        self.assertEqual((cpu.word(0x60), cpu.word(0x70)), (1, 1))
        self.attract_visit(cpu)
        self.assertNotIn(0x849086, cpu.trace)
        self.assertNotIn(0x809190, cpu.trace)
        self.assertEqual((cpu.word(0xBA6), cpu.pc, cpu.byte(0xB3)), (0x366A, 0x808100, 128))
        self.assertEqual(values(cpu, 0x39, 4), (0,) * 4)
        self.assertEqual((cpu.word(0x60), cpu.word(0x70)), (0, 0))

    def test_9148_signed_request_outranks_empty_health_and_pause_still_consumes_input(self):
        for flag in (0, 1, 127, 128, 255):
            cpu = self.attract(0)
            cpu.put(0x1F23, flag)
            self.attract_visit(cpu)
            self.assertEqual((cpu.pc, cpu.byte(0x3B)), (0x808100, 0) if flag & 128 else (0x809148, 4))
        cpu = self.attract(1)
        cpu.put(0x1F24, 1)
        self.attract_visit(cpu)
        self.assertEqual((cpu.pc, cpu.byte(0x7F8401)), (0x80C43A, 1))
        self.assertNotIn(0x849086, cpu.trace)
        self.assertNotIn(0x809126, cpu.trace)

    def startup(self, *, region=0, previous=1, mismatch=None, first_press=None, mask=0x80):
        cpu = self.probe()
        cpu.put(0x213F, region)  # STAT78 fixture. No emulation of the PPU.
        cpu.put(0x7EFFFF, previous)
        for i, v in enumerate(asm.read(self.rom, 0x80FFC0, 32)):
            cpu.put(0x7EFFA0 + i, v ^ int(i == mismatch))
        for i in range(24):
            cpu.put(0x7EFFC0 + i, 0xF5)
        events = []

        def observe(p):
            # Transfer and scheduler bodies are outside this control-flow test.
            site = p.trace[-1]
            events.append((site, p.a & 255))
            if site == first_press:
                p.put(0xA7, mask, 2)

        hooks = dict.fromkeys((0x80B301, 0x808100, 0x828011, 0x808B90, 0x808A45, 0x8089E1, 0x808973,
                               0x80810C, 0x808995, 0x8086C6, 0x8087B0), observe)
        cpu.run(0x80852C, hooks=hooks, stop=(0x808C4E,), limit=5000)
        self.assertEqual((cpu.pc, cpu.db, cpu.d, cpu.m, cpu.ix), (0x808C4E, 0x86, 0, 8, 8))
        self.assertEqual((cpu.byte(0x1F7A), cpu.byte(0xB3), values(cpu, 0xCA, 4)), (0, 128, (0, 224, 224, 224)))
        return cpu, events

    def test_8556_status_and_warm_marker_gate_different_preparation_calls(self):
        for region in (0, 0x10, 0xEF, 255):
            for previous in (0, 1, 255):
                cpu, events = self.startup(region=region, previous=previous)
                self.assertEqual([v for k, v in events if k in (0x808565, 0x80856D)], [21, 22] if region & 16 else [])
                self.assertEqual([v for k, v in events if k == 0x80858F], [] if previous else [6])
                self.assertEqual([v for k, v in events if k in (0x8085A0, 0x8085AB, 0x8085B2)], [] if previous else [0, 1, 2])
                self.assertEqual(cpu.byte(0x7EFFFF), previous or 1)
                self.assertEqual(cpu.trace.count(0x808575) + cpu.trace.count(0x808597), bool(region & 16) + int(not previous))

    def test_85d7_header_comparison_refreshes_all_bytes_and_defaults_add_exactly_one_wait(self):
        for mismatch in (None, 0, 15, 31):
            cpu, events = self.startup(mismatch=mismatch)
            changed = mismatch is not None
            self.assertEqual(values(cpu, 0x7EFFA0, 32), tuple(asm.read(self.rom, 0x80FFC0, 32)))
            self.assertEqual(cpu.trace.count(0x8085E8), 32)
            self.assertEqual(cpu.trace.count(0x8085FB), 23 if changed else 0)
            expected = tuple(asm.read(self.rom, 0x86EE20, 23)) if changed else (0xF5,) * 23
            self.assertEqual(values(cpu, 0x7EFFC0, 24), expected + (0xF5,))
            self.assertEqual([v for k, v in events if k in (0x808604, 0x80861D)], [30, 30] if changed else [30])
            self.assertEqual(values(cpu, 0xB74, 4), (expected[10], 0, 254, 255))
            self.assertEqual([v for k, v in events if k == 0x808668], [5, 2, 4, 2, 5, 1])
            self.assertEqual((cpu.trace.count(0x808638), cpu.trace.count(0x80868D), cpu.s), (31, 31, 0x1FF))

    def test_861b_skip_during_the_palette_steps_retains_the_pushed_byte_on_the_task_stack(self):
        for initial, mask, first, steps, last, residual in ((0x808638, 8, 31, 6, 31, 0), (0x808638, 16, 1, 1, 0, 1),
                                                          (0x808668, 0x1000, 31, 1, 0, 1), (0x80868D, 128, 31, 6, 1, 0)):
            cpu, events = self.startup(first_press=initial, mask=mask)
            self.assertEqual((cpu.trace.count(0x808638), cpu.trace.count(0x808668), cpu.trace.count(0x80868D)),
                             (first, steps, last))
            self.assertEqual(cpu.trace.count(0x80864B) - cpu.trace.count(0x808670), residual)
            self.assertEqual(cpu.s, 0x1FF - residual)
            if residual:
                self.assertEqual(cpu.byte(0x1FF), 5)
            self.assertEqual(cpu.trace.count(0x8086BE), int(bool(mask & 0xF0F0)))

    def text_task(self, *program):
        # The fetcher sets DBR=$84. Its low addresses mirror WRAM, allowing a
        # small synthetic instruction stream without changing or copying ROM.
        cpu = self.probe()
        cpu.put(0x68, 0x1800, 2)
        for index, value in enumerate(program):
            cpu.put(0x1800 + index, value)
        cpu.put(0x1F36, 1)
        return cpu

    def test_e7e4_all_attribute_opcodes_and_priority_bit_precede_the_first_glyph(self):
        for op in range(192, 256):
            for priority in (0, 64):
                cpu = self.text_task(op, 33)
                cpu.put(0x1F32, priority | 0x90)
                cpu.put(0x6A, 0xFFDE, 2)
                cpu.put(0x6C, 3, 2)
                cpu.run(0x80E6FF, stop=(0x80E777,))
                attribute = (op & 7) * 4 | (priority >> 1)
                self.assertIn(0x80E7E4, cpu.trace)
                self.assertEqual((cpu.y, cpu.db, cpu.s, cpu.m, cpu.ix), (2, 0x86, 0x1FF, 8, 8))
                self.assertEqual(values(cpu, 0x600, 6), (128, 1, 8, 2, 33, attribute))
                self.assertEqual((cpu.byte(0xA4), cpu.word(0x6C), cpu.byte(0x6E)), (6, 4, attribute))

    def test_e709_scene_enables_optional_second_cell_except_for_space(self):
        for glyph in (0, 31, 32, 33, 127):
            for scene in (False, True):
                cpu = self.text_task(0xC3, glyph, 48)
                if scene:
                    cpu.d = 0xE68
                    cpu.run(0x80A8B7)
                    self.assertEqual((cpu.word(0x60), cpu.word(0x62), cpu.byte(0x1F32)), (0x101, 0xE6C7, 0x90))
                    self.assertEqual((cpu.byte(0x1F35), cpu.byte(cpu.d + 2)), (1, 20))
                    cpu.d = 0
                cpu.put(0x6A, 0x7DF, 2)
                cpu.run(0x80E6FF, stop=(0x80E777,))
                extra = scene and glyph != 32
                end = 12 if extra else 6
                self.assertEqual(values(cpu, 0x600, 6), (128, 255, 15, 2, glyph, 12))
                self.assertEqual((cpu.word(0x6C), cpu.byte(0xA4)), (1, end))
                if extra:
                    self.assertEqual(values(cpu, 0x606, 6), (128, 0, 8, 2, 43, 12))
                cpu.run(0x80E6FF, stop=(0x80E777,))
                self.assertEqual(values(cpu, 0x600 + end, 6), (128, 0, 8, 2, 48, 12))
                self.assertEqual(cpu.word(0x6C), 2)

    def test_e709_cursor_setup_spacing_line_advance_and_fetch_index_wrap(self):
        cpu = self.text_task(137, 0x11, 0x08, 131, 4, 136, 7, 33, 128, 34)
        cpu.put(0xBE, 0x10, 2)
        cpu.run(0x80E6FF, stop=(0x80E777,))
        self.assertEqual((cpu.word(0x6A), cpu.word(0x6C), cpu.byte(0x6F), cpu.y), (0x851, 5, 7, 8))
        self.assertEqual(cpu.word(0x601), 0x875)
        cpu.run(0x80E6FF, stop=(0x80E777,))
        self.assertEqual((cpu.word(0x68), cpu.word(0x6A), cpu.word(0x6C), cpu.y), (0x1809, 0x871, 1, 1))
        self.assertEqual(cpu.word(0x607), 0x891)
        cpu.y = 255
        cpu.put(cpu.word(0x68) + 255, 37)
        cpu.run(0x80E6FF, stop=(0x80E777,))
        self.assertEqual((cpu.y, cpu.word(0x68)), (0, 0x1809))

    def test_e709_unchecked_wrapped_queue_can_read_a_different_byte_for_the_space_test(self):
        cpu = self.text_task(32)
        cpu.put(0x1F35, 1)
        cpu.put(0xA4, 252)
        cpu.run(0x80E6FF, stop=(0x80E777,))
        self.assertEqual((cpu.byte(0x700), cpu.byte(0x600), cpu.byte(0x606), cpu.byte(0xA4)), (32, 0, 43, 8))


if __name__ == "__main__":
    unittest.main()
