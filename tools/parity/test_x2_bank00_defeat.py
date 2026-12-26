"""X2 USA defeat palette probes."""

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
class X2Bank00Defeat(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_9541_and_959f_every_component_pair_and_the_high_bit(self):
        # Each channel sees all 32 x 32 combinations, with different adjacent components.
        for add, start in ((True, 0x9541), (False, 0x959F)):
            for step in range(32):
                p = self.probe(0x0D18, x=64, y=128, ix=16, p=V | N)
                delta = (step, 31 - step, step ^ 21)
                p.put(0, 0x8000 | delta[0] | delta[1] << 5 | delta[2] << 10, 2)
                p.put(0x33E, 0xCAFE, 2)
                p.put(0x380, 0xBEEF, 2)
                expected = []
                for i in range(32):
                    source = ((i + 4) % 32, i ^ 11, i)
                    p.put(0x340 + 2 * i, 0x8000 | source[0] | source[1] << 5 | source[2] << 10, 2)
                    channels = [min(31, a + b) if add else max(0, a - b) for a, b in zip(source, delta)]
                    expected.append(channels[0] | channels[1] << 5 | channels[2] << 10)
                p.run(start, limit=2300)
                self.assertEqual([p.word(0x340 + 2 * i) for i in range(32)], expected)
                self.assertEqual((p.word(0x33E), p.word(0x380), p.byte(0xA1)), (0xCAFE, 0xBEEF, 1))
                self.assertEqual((p.d, p.db, p.m, p.ix, p.x, p.y, p.s), (0xD18, 6, 8, 16, 128, 128, 0x1FF))
                self.assertEqual((p.word(8), p.a, p.p & (C | N | Z | V)),
                                 (128, (expected[-1] & 0xFF00) | 1, C | (V if add and delta[2] else 0)))

    def test_9545_end_index_is_post_tested(self):
        for start, stop in ((0x9545, 0x956F), (0x95A3, 0x95CD)):
            p = self.probe(x=4, y=4, ix=16)
            p.put(0x304, 0x8000, 2)
            p.run(start, stop={stop})
            self.assertEqual((p.word(0x304), p.x, p.y, p.p & Z), (0, 6, 4, 0))
            self.assertEqual((p.byte(0xA1), p.trace.count(stop)), (0, 0))

    def test_94e1_and_9500_keep_two_disjoint_ranges_and_ignore_the_gap(self):
        p = self.probe(0x09D8, p=C | V)
        for i in range(512):
            p.put(0x300 + i, i * 13 + 7)
        original = span(p, 0x300, 512)
        p.put(0x7FA5FF, 0xAA)
        p.put(0x7FA780, 0xBB)
        p.run(0x94E1)
        self.assertEqual(span(p, 0x7FA600, 384), original[:256] + original[384:])
        self.assertEqual((p.byte(0x7FA5FF), p.byte(0x7FA780), p.byte(0xA1)), (0xAA, 0xBB, 0))
        self.assertEqual((p.a, p.x, p.y, p.db, p.m, p.ix), (0xFFFF, 0, 128, 6, 8, 8))
        for i in range(512):
            p.put(0x300 + i, 0)
        p.run(0x9500)
        self.assertEqual(span(p, 0x300, 512), original[:256] + bytes(128) + original[384:])
        self.assertEqual((p.a, p.x, p.y, p.db, p.d, p.m, p.ix, p.s), (0xFF01, 128, 0, 6, 0x09D8, 8, 8, 0x1FF))
        self.assertEqual((p.byte(0xA1), p.p & (C | V | N | Z)), (1, C | V))

    def test_95fa_three_two_count_flashes_with_full_native_walks(self):
        p = self.probe()
        for i in range(512):
            p.put(0x300 + i, i * 29 + 11)
        original = span(p, 0x300, 512)
        white = b"\xff\x7f" * 128 + original[256:384] + b"\xff\x7f" * 64
        waits = []

        def delay(cpu):
            count = cpu.a & 255
            waits.append((cpu.byte(0x59), count))
            self.assertEqual(span(cpu, 0x300, 512), original if count == 8 else white)

        p.run(0x95FA, hooks={0x816B: delay}, limit=41000)
        self.assertEqual(waits, [(i, n) for i in (3, 2, 1) for n in (8, 2)])
        self.assertEqual(span(p, 0x300, 512), original)
        self.assertEqual((p.byte(0x59), p.byte(0xA1), p.pc, p.s), (0, 1, 0x9630, 0x1FF))
        self.assertEqual((p.trace.count(0x954F), p.trace.count(0x9500)), (576, 3))

    def run_palette_task(self, control, change_at=None):
        """Follow native waits and snapshot copies. Sample the first word of each long walk natively."""
        p = self.probe()
        p.put(0x1F72, control)
        p.put(0xA0, 0x20)
        p.put(0x50, 0x0101, 2)
        p.put(0x58, 0xEE)
        p.put(0x400, 0x1234, 2)
        sample = self.probe(ix=16)
        history, commands, statuses = {}, [], []
        elapsed = 0

        def delay(cpu):
            nonlocal elapsed
            count = 1 if cpu.pc == 0x94AC else cpu.a & 255
            history[elapsed] = (cpu.word(0x300), cpu.word(0x480), cpu.byte(0x58), count, cpu.pc)
            status = cpu.byte(0x58)
            if not statuses or statuses[-1][1] != status:
                statuses.append((elapsed, status))
            elapsed += count
            if change_at == elapsed:
                cpu.put(0x1F72, 1)

        def transform(cpu):
            x, y = cpu.x, cpu.y
            self.assertIn((x, y), ((0, 256), (384, 512)))
            self.assertEqual((cpu.d, cpu.db, cpu.m, cpu.ix), (0, 6, 8, 16))
            entry = 0x95A3 if cpu.pc == 0x9456 else 0x9545
            commands.append((elapsed, entry, x, cpu.word(0)))
            sample.x, sample.y = x, x + 2
            sample.put(0, cpu.word(0), 2)
            sample.put(0x300 + x, cpu.word(0x300 + x), 2)
            sample.run(entry)
            cpu.put(0x300 + x, sample.word(0x300 + x), 2)
            cpu.put(0xA1, sample.byte(0xA1))
            cpu.x, cpu.a, cpu.p = y, sample.a, sample.p

        p.run(0x93A8, stop={0x8118}, hooks={0x816B: delay, 0x815F: delay, 0x9545: transform, 0x95A3: transform}, limit=26000)
        statuses.append((elapsed, p.byte(0x58)))
        history[elapsed] = (p.word(0x300), p.word(0x480), p.byte(0x58), 0, p.pc)
        self.assertEqual((p.word(0x400), p.byte(0x50), p.pc, p.d, p.db, p.s), (0x1234, 0, 0x8118, 0, 6, 0x1FF))
        return p, history, commands, statuses

    def test_93a8_normal_colors_and_task_markers(self):
        p, history, commands, statuses = self.run_palette_task(0)
        self.assertEqual(statuses, [(0, 0), (62, 1), (154, 2), (246, 3), (368, 4), (488, 5), (520, 255)])
        self.assertEqual([t for t, event in history.items() if event[4] == 0x9628], [70, 80, 90, 162, 172, 182])
        for i in range(1, 32):
            self.assertEqual(history[2 * i][:2], (i * 0x400, i * 0x400))
            self.assertEqual(history[92 + 2 * i][:2], (0x7C00 + i * 0x20, 0x7C00))
            self.assertEqual(history[184 + 2 * i][:2], (0x7FE0 + i, (31 - i) * 0x400))
            self.assertEqual(history[306 + 2 * i][:2], (0x7FFF, i * 0x421))
        for t in (70, 80, 90, 162, 172, 182):
            self.assertEqual(history[t][:2], (0x7FFF, 0x7FFF))
            self.assertEqual(history[t + 2][:2], (0x7C00 if t < 100 else 0x7FE0, 0x7C00))
        self.assertEqual([t for t, addr, x, amount in commands if addr == 0x95A3], list(range(186, 247, 2)))
        self.assertEqual([history[t][:2] for t in range(489, 521)], [(i * 0x421, i * 0x421) for i in range(31, -1, -1)])
        self.assertEqual((p.word(0x5A), p.trace.count(0x951D)), (0xFBDF, 32))
        # Extend a sample across its requested wait only. This is not a scanline or pixel trace.
        at = {t + dt: event[:2] for t, event in history.items() for dt in range(event[3] or 1)}
        self.assertEqual(sorted(at), list(range(521)))
        self.assertEqual([at[t] for t in (70, 150, 162, 182, 390, 421, 489, 520)],
                         [(0x7FFF, 0x7FFF), (0x7FA0, 0x7C00)] + [(0x7FFF, 0x7FFF)] * 5 + [(0, 0)])

    def test_93a8_nonzero_skips_only_selected_ranges_and_retires_at_four(self):
        for control in (1, 255):
            p, history, commands, statuses = self.run_palette_task(control)
            self.assertEqual(statuses, [(0, 0), (62, 1), (154, 2), (246, 4)])
            self.assertEqual([v for a, v in p.writes if a == 0x060058], [0, 1, 2, 3, 4])
            self.assertEqual([t for t, addr, x, amount in commands if x == 384], [70, 80, 90, 162, 172, 182])
            self.assertEqual(history[62][:2], (0x7C00, 0))
            self.assertEqual(history[70][:2], (0x7FFF, 0x7FFF))
            self.assertEqual(history[72][:2], (0x7C00, 0))
            self.assertEqual(history[246][:2], (0x7FFF, 0))
            self.assertNotIn(0x951D, p.trace)

    def test_93a8_control_is_sampled_again_after_the_fourth_walk(self):
        p, history, commands, statuses = self.run_palette_task(0, change_at=306)
        self.assertEqual(statuses, [(0, 0), (62, 1), (154, 2), (246, 3), (368, 4)])
        self.assertEqual([t for t, addr, x, amount in commands if 306 < t <= 368 and x == 384], list(range(308, 369, 2)))
        self.assertEqual(history[368][:2], (0x7FFF, 0x7FFF))
        self.assertEqual(p.trace.count(0x951D), 0)

    def test_93a8_two_real_registrations_have_distinct_completion_thresholds(self):
        for caller in (0x2AC016, 0x2AD8B2):
            p = self.probe(0xD18)
            p.put(0x58, 0xFF)
            p.run(caller, stop={0x2AC158})
            self.assertEqual((p.word(0x50), p.word(0x52), p.byte(0x58), p.d), (0x101, 0x93A8, 0xFF, 0xD18))
        for marker in (3, 4, 5, 255):
            p = self.probe(0xD18)
            p.put(0x58, marker)
            p.run(0x2AC02C, stop={0x2AC04B, 0x00851E})
            self.assertEqual((p.pc, p.byte(0xD1B)), (0x00851E, 4) if marker == 5 else (0x2AC04B, 0))
            p.run(0x2AC055)
            self.assertEqual(p.byte(0xD4C), 60 if marker == 255 else 0)
            p.run(0x2AD8C9)
            self.assertEqual(p.byte(0xD51), 63 if marker == 4 else 0)

    def test_2ffb34_phase_table_and_timed_red_additions(self):
        p = self.probe()
        p.run(0xA2E6)
        self.assertEqual((p.byte(0xD18), p.word(0xD22)), (1, 0x0C6B))
        p.d = 0xD18
        p.run(0xFE68)
        self.assertEqual((p.byte(0xD19), p.word(0xD4B), p.byte(0xD4D)), (2, 0, 1))
        first, second, updates = 0, 0, []
        for update in range(1, 702):
            p.run(0xFE68, limit=12000)
            if (update - 1) % 50 == 0:
                step = (update - 1) // 50
                first = min(31, first + step)
                second = min(31, second + step // 2)
                self.assertEqual(p.trace.count(0x9541), 2)
                self.assertEqual((p.word(0xD4B), p.byte(0xD4D)), (step + 1, 50))
                updates.append(update)
            else:
                self.assertNotIn(0x9541, p.trace)
            self.assertEqual([p.word(a) for a in (0x300, 0x3FE, 0x400, 0x41E, 0x420, 0x43E, 0x440)],
                             [first, first, 0, 0, second, second, 0])
            self.assertEqual((p.d, p.m, p.ix, p.s, p.byte(0xD19)), (0xD18, 8, 8, 0x1FF, 4 if update == 701 else 2))
        self.assertEqual(updates, list(range(1, 702, 50)))
        p.run(0xFE68)
        self.assertEqual((p.word(0xD18), p.word(0xD1A), p.word(0xD26)), (0, 0, 0))
        self.assertIn(0xDB5C, p.trace)


if __name__ == "__main__":
    unittest.main()
