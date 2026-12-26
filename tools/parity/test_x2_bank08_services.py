"""X2 USA bank 08 Giga Crush phase and window probes."""

import csv
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game, read
from native_probe import C, N, V, Z, Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


def ports(cpu, first, last):
    return [(a & 65535, v) for a, v in cpu.writes if first <= a & 65535 <= last and a >> 16 < 0x40]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08Services(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)


    def test_giga_capture_inputs_drive_native_phases_and_window_bytes(self):
        # Feed only position and scene inputs after loading each group's first
        # snapshot. The ROM advances the phase, timers and player flags. Stop
        # before pose selection, damage walks and the unrelated attack reset.
        buffers = {
            "table": 0x0952, "channels": 0x08D1,
            "outer_a": 0x7FB800, "outer_b": 0x7FC640,
            "inner_a": 0x7FC840, "inner_b": 0x7FCA40,
            "scratch_outer": 0x7FBA00, "scratch_inner": 0x7FCC40,
        }
        state = {"phase": 3, "radius": 0x4E, "inner": 0x99, "timer": 0x8B, "player_flags": 0x87}
        stops = (0x08A1C7, 0x08C61F, 0x08C65F, 0x08A1B6, 0x08A0AE, 0x08A180, 0x08BA25)
        hooks = {0x008549: lambda _: None, 0x08C65A: lambda _: None}
        for fixture, counts in (("raster", [229]), ("window-boundaries", [229, 229, 229, 137])):
            groups = {}
            path = ROOT / "XSharp.Tests/Fixtures/Armor" / f"x2-giga-{fixture}.csv"
            with path.open(newline="", encoding="utf-8-sig") as f:
                for row in csv.DictReader(f):
                    groups.setdefault(row["step"].rpartition(":")[0], []).append(row)
            self.assertEqual([len(rows) for rows in groups.values()], counts)
            for rows in groups.values():
                p = self.probe(0x09D8)
                initial = rows[0]
                for key, addr in {**buffers, "registers": 0xC1}.items():
                    for i, value in enumerate(bytes.fromhex(initial[key])):
                        p.put(addr + i, value)
                for key, offset in state.items():
                    p.put(p.d + offset, int(initial[key]))
                p.put(0x1FA8, int(initial["tmw"]))
                p.put(0x1FAB, int(initial["wobjlog"]))
                for row in rows:
                    context = (row["step"], row["frame"], row["phase"])
                    for key, offset in state.items():
                        self.assertEqual(p.byte(p.d + offset), int(row[key]), (context, key))
                    for key, addr in buffers.items():
                        expected = bytes.fromhex(row[key])
                        self.assertEqual(span(p, addr, len(expected)), expected, (context, key))
                    regs = bytes.fromhex(row["registers"])
                    for i in (0, 1, 4, 5, 7, 8, 9, 10, 11, 12):
                        self.assertEqual(p.byte(0xC1 + i), regs[i], (context, i))
                    self.assertEqual(p.byte(0x1FA8), int(row["tmw"]), context)
                    self.assertEqual(p.byte(0x1FAB), int(row["wobjlog"]), context)
                    p.put(p.d + 4, int(row["x"]), 3)
                    p.put(p.d + 7, int(row["y"]), 3)
                    p.put(0x1E5D, int(row["camera_x"]), 2)
                    p.put(0x1E60, int(row["camera_y"]), 2)
                    p.put(0x1FAD, int(row["stage"]))
                    p.put(0x1EAA, int(row["scene_mode"]))
                    p.run(0x089E21, hooks=hooks, stop=stops, limit=25000)
                    self.assertEqual((p.d, p.db, p.m, p.ix), (0x09D8, 6, 8, 8), context)
                    # No captured attack consumes all 128 scratch slots in one plot.
                    self.assertLessEqual(p.trace.count(0x08A3E8), 128, context)
                    self.assertLessEqual(p.trace.count(0x08A488), 128, context)


    def test_giga_extent_clear_descends_127_words_and_leaves_two_bytes(self):
        for pc, at in ((0x08A20E, 0x7FBA00), (0x08A222, 0x7FCC40)):
            p = Probe(self.image, db=0, d=0x09D8, a=0xFAB5, y=3, p=C | N | Z | V)
            for i in range(-1, 257):
                p.put(at + i, 0x37)
            p.run(pc)
            expected = [at + i + j for i in range(252, -1, -2) for j in (0, 1)]
            self.assertEqual([a for a, _ in p.writes if a >> 16 == 0x7F], expected)
            self.assertEqual(span(p, at - 1, 258), b"\x37" + bytes(254) + b"\x37" * 3)
            self.assertEqual((p.db, p.m, p.ix, p.a, p.x, p.y), (6, 8, 8, 0xFAB5, 0xFE, 3))
            self.assertEqual(p.p & (N | V | Z | C), V | C)

    def test_giga_wide_initialization_writes_complementary_intervals(self):
        for pc, bases, word in ((0x08A236, (0x7FB800, 0x7FC640), 0xFF00),
                                (0x08A256, (0x7FC840, 0x7FCA40), 0x00FF)):
            p = Probe(self.image, db=0, m=16, ix=16, y=0x1234)
            p.run(pc, limit=2200)
            writes = [(a, b) for a, b in p.writes if a >> 16 == 0x7F]
            self.assertEqual(len(writes), 1024)
            for index, addr in enumerate(bases):
                self.assertEqual(span(p, addr, 512), word.to_bytes(2, "little") * 256)
                self.assertEqual(writes[index * 512][0], addr + 510)
                self.assertEqual(writes[index * 512 + 511][0], addr + 1)
            self.assertEqual((p.db, p.m, p.ix, p.a, p.x, p.y), (6, 16, 16, word, 0xFFFE, 0x1234))
            self.assertEqual(p.p & (N | Z), 0)

    def test_giga_midpoint_keeps_carry_into_second_adc(self):
        # Compare the entire store history: near the diagonal repeated stores
        # can be invisible in the final image. Check byte and word boundaries.
        for pc, radius_at, base in ((0x08A276, 0x4E, 0x7FBA00), (0x08A302, 0x99, 0x7FCC40)):
            for radius in (1, 2, 3, 15, 32, 49, 120, 126, 127):
                p = self.probe(0x09D8, a=0xAB00, y=0x4B, p=C)
                p.put(p.d + radius_at, radius)
                p.put(0x11, 0xCC)
                p.put(0x15, 0xDD)
                p.run(pc, limit=4000)
                x, y, error = 0, radius, (3 - 2 * radius) & 65535
                writes = []
                carry_count = 0
                while x <= y:
                    writes.extend([(base + 128 - y, x), (base + 128 - x, y)])
                    outside = not (error & 0x8000)
                    total = error + (4 * (x - (y if outside else 0)) & 65535)
                    carry_count += total > 65535
                    error = (total + (10 if outside else 6) + (total > 65535)) & 65535
                    x += 1
                    y -= outside
                self.assertEqual([(a, b) for a, b in p.writes if a >> 16 == 0x7F], writes)
                self.assertEqual((p.word(0), p.word(2), p.word(4)), (x, y, error))
                self.assertEqual((p.word(0x10), p.word(0x14)), (0xCC7F - y, 0xDD7F - x))
                self.assertEqual((p.p & C, p.y, p.m, p.ix), (0, 0x4B, 8, 8))
                if radius >= 15:
                    self.assertGreater(carry_count, 0)

    def test_giga_zero_radius_reaches_plot_twice(self):
        for caller, end, plot, move in ((0x089F5A, 0x089F63, 0x08A38E, 0x08A3D6),
                                        (0x08A074, 0x08A086, 0x08A430, 0x08A476)):
            p = self.probe(0x09D8)
            p.run(caller, stop={end}, limit=35000)
            self.assertEqual(p.trace.count(plot), 2)
            self.assertEqual(p.trace.count(move), 20)
            self.assertEqual((p.word(p.d + 0x93), p.word(p.d + 0x95)), (0, 512))
            self.assertEqual((p.db, p.m, p.ix), (6, 8, 8))


    def test_giga_plot_switches_table_and_overwrites_adjacent_row_256(self):
        for pc, side, scratch, dest, source, table in (
            (0x08A38E, 0, 0x7FBA00, 0x7FB800, 0x06B00F, 0x0952),
            (0x08A38E, 4, 0x7FBA00, 0x7FC640, 0x06B019, 0x0952),
            (0x08A430, 0, 0x7FCC40, 0x7FC840, 0x06B023, 0x095C),
            (0x08A430, 4, 0x7FCC40, 0x7FCA40, 0x06B02D, 0x095C),
        ):
            p = self.probe(0x09D8)
            p.put(p.d + 0x87, 0xF1 | side, 2)
            p.put(p.d + 5, 0x12AB, 2)
            p.put(0x1E5D, 0x10DC, 2)
            p.put(p.d + 8, 0x456, 2)
            p.put(0x1E60, 0x3D6, 2)
            p.put(scratch + 127, 0xE0)
            p.put(scratch + 126, 1)
            p.put(dest + 512, 0xBEEF, 2)
            p.run(pc, limit=7000)
            self.assertEqual((p.word(p.d + 0x91), p.word(p.d + 0x97)), (0x01CF, dest & 65535))
            self.assertEqual(span(p, table, 10), read(self.image, source, 10))
            self.assertEqual(p.word(dest + 256), 0xFF00)
            self.assertEqual((p.word(dest + 254), p.word(dest + 258)), (0xD0CE, 0xD0CE))
            self.assertEqual(p.word(dest + 512), 0x00FF)
            self.assertEqual((p.p & (N | Z), p.db, p.m, p.ix), (0, 6, 8, 8))

    def test_giga_all_nonzero_extents_enter_mirrored_rom(self):
        # Synthetic all-nonzero input forces X from 0000 to FFFF. Keep the
        # selected output away from the extent bank during the descent.
        data = json.loads((ROOT / "docs/parity/x2-giga-crush-source.json").read_text())
        for pc, use, side, scratch, key, count in (
            (0x08A38E, 0x08A3E8, 4, 0x7FBA00, "windowOverflowOuter", 22),
            (0x08A430, 0x08A488, 0, 0x7FCC40, "windowOverflowInner", 1),
        ):
            p = self.probe(0x09D8)
            p.put(p.d + 0x87, side)
            p.put(p.d + 8, 128, 2)
            for i in range(128):
                p.put(scratch + i, 1)
            tail = span(p, scratch + 65536 - count, count)[::-1]
            self.assertEqual(tail, bytes(data[key]))
            self.assertEqual(tail.index(0), count - 1)
            p.run(pc, limit=8000)
            self.assertEqual(p.trace.count(use), 128 + count)
            self.assertEqual(p.x, (-count) & 255)

    def test_giga_row_step_uses_prior_bottom_and_updated_top(self):
        for top, bottom, after, z in (
            (2, 510, (0, 512), False),
            (0, 512, (0, 512), True),
            (4, 512, (2, 512), False),
            (2, 512, (0, 512), True),
        ):
            p = self.probe(0x09D8, m=16, ix=16)
            p.put(p.d + 0x93, top, 2)
            p.put(p.d + 0x95, bottom, 2)
            p.run(0x08A588)
            self.assertEqual((p.word(p.d + 0x93), p.word(p.d + 0x95)), after)
            self.assertEqual(bool(p.p & Z), z)
            self.assertEqual(bool(p.p & C), bottom == 512)

    def test_giga_suspend_uses_seven_bits_and_increment_restore(self):
        for mask in range(0, 256, 2):
            p = self.probe(0x09D8, p=N | V)
            p.put(0x08D1, 0x71)
            for bit in range(1, 8):
                p.put(0x08D1 + 7 * bit, 0x80 if mask & (1 << bit) else 0)
            p.run(0x08A59F)
            self.assertEqual((p.byte(0), p.byte(0x7FCD4C), p.byte(0x08D1)), (mask, mask, 0x71))
            self.assertEqual([p.byte(0x08D1 + 7 * i) for i in range(1, 8)], [0] * 7)
            self.assertEqual((p.a & 255, p.x, p.p & (N | V | Z | C)),
                             (mask, 0, (mask & N) | (0 if mask else Z)))
            p.put(0x08D8, 0xFF)
            p.put(0x0902, 0x7F)
            p.run(0x08A5C3)
            for bit in range(1, 8):
                value = {1: 0xFF, 7: 0x7F}.get(bit, 0)
                self.assertEqual(p.byte(0x08D1 + 7 * bit), (value + (mask >> bit & 1)) & 255)
            self.assertEqual((p.a & 255, p.x, p.byte(0), p.byte(0x08D1)), (0, 0, 0, 0x71))
            self.assertEqual(p.p & (N | V | Z | C), Z | C)


    def test_giga_phase_16_latches_camera_and_restores_only_after_both_clamps(self):
        # Use the two coordinates from the 320-pixel host formulas for
        # player X=160, camera left=0. Only the latch at phase 14 changes.
        for left, count in ((32, 14), (0, 16)):
            p = self.probe(0x09D8)
            p.put(p.d + 3, 14)
            p.put(p.d + 5, 160, 2)
            p.put(0x1E5D, left, 2)
            p.put(0x7FCD4C, 0x06)
            p.put(0x7FCD42, 0x1A)
            p.put(0x7FCD48, 0x03)
            p.run(0x089E21, hooks={0x008549: lambda _: None})
            # A moving camera after phase 14 does not affect the ROM gate.
            p.put(0x1E5D, 113, 2)
            for step in range(count):
                self.assertEqual(p.byte(p.d + 3), 16)
                self.assertEqual(p.word(p.d + 0x91), 160 - left)
                p.run(0x089E21, stop={0x08A180})
                if step + 1 < count:
                    self.assertEqual((p.pc, p.byte(0x08D1)), (0x08A180, 1))
            self.assertEqual((p.byte(p.d + 3), p.byte(p.d + 0x4E)), (18, 60))
            self.assertEqual([b for a, b in p.writes if a & 65535 == 0x08D8], [1, 0])
            self.assertEqual((p.byte(0x08D1), p.byte(0x08D8), p.byte(0x08DF)), (0, 0, 1))
            self.assertEqual(ports(p, 0x212B, 0x212E), [(0x212B, 0), (0x212E, 0x1A), (0x212B, 3)])

    def test_giga_setup_stage_exceptions_and_line_without_upper_clamp(self):
        for stage, mode, selector in ((2, 1, 0x03), (7, 1, 0x33), (8, 1, 0x33), (4, 0, 0x33)):
            p = self.probe(0x09D8)
            p.put(0x1FAD, stage)
            p.put(0x1EAA, mode)
            p.run(0x089E7D, stop={0x08A1B6}, hooks={0x008549: lambda _: None}, limit=2500)
            self.assertEqual(span(p, 0xC5, 2), bytes([selector]) * 2)
            p.put(p.d + 0x4E, 0)
            p.put(p.d + 8, 320, 2)
            p.put(p.d + 5, 65, 2)
            p.run(0x089F5A, stop={0x08C65F}, limit=15000)
            self.assertEqual((p.byte(p.d + 3), p.word(p.d + 0x93)), (6, 640))
            p.put(p.d + 0x4E, 240)
            p.run(0x089FD2, stop={0x08C65F}, limit=2500)
            self.assertEqual((p.word(0x7FBA80), p.byte(p.d + 3)), (0xFF00, 10))
            self.assertEqual(span(p, 0xC5, 2), bytes([0xBB if selector == 0x33 else 0x0B]) * 2)
            p.run(0x08A0B4, hooks={0x008549: lambda _: None})
            self.assertEqual(span(p, 0xC5, 2), bytes([selector]) * 2)

    def test_giga_high_center_can_skip_the_first_row_on_empty_fill(self):
        for center, expected in ((128, 0x00FF), (129, 0xA55A), (224, 0xA55A), (320, 0xA55A)):
            p = self.probe(0x09D8)
            p.put(p.d + 8, center, 2)
            p.put(0x7FB800, 0xA55A, 2)
            p.run(0x08A38E, limit=6000)
            self.assertEqual(p.word(0x7FB800), expected)
            self.assertEqual(p.word(0x7FB802), 0x00FF)
            self.assertEqual(p.word(0x7FBA00), 0x00FF)


    def test_giga_coarse_color_saturates_before_radius_switch(self):
        # Synthetic saturated pre-state. The standard coarse phase starts
        # at eight, so the clamp cannot trigger in its five captured draws.
        for radius, next_phase in ((64, 2), (63, 4)):
            p = self.probe(0x09D8)
            p.put(p.d + 3, 2)
            p.put(p.d + 0x4E, radius)
            p.put(p.d + 0x8B, 30)
            p.run(0x089E21, stop={0x08C65F}, limit=12000)
            self.assertIn(0x089F3B, p.trace)
            self.assertEqual(span(p, 0x00CB, 3), b"\x1F" * 3)
            self.assertEqual(p.byte(p.d + 3), next_phase)
            self.assertEqual(p.byte(p.d + 0x4E), radius - 16)


if __name__ == "__main__":
    unittest.main()
