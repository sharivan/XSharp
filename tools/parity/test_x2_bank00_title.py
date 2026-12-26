"""X2 USA title sequence probes."""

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
class X2Bank00Title(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_9080_real_player_passes_and_overlapping_input_resets(self):
        p = self.probe()
        p.run(0xCE41, limit=1400)
        p.put(0x7F5E, 0)
        p.put(0x4210, 0)
        for i in range(0x6000, 0x6C00):
            p.put(i, 0)
        calls = []
        hooks = {0x018000: lambda c: calls.append(("partial", c.x, c.y)),
                 0x018011: lambda c: calls.append(("palette", c.y)),
                 0xAFB6: lambda c: calls.append(("list", c.y)), 0x815F: lambda c: calls.append("wait"),
                 0x9248: lambda c: calls.append("paired"), 0x9255: lambda c: calls.append("prefix"),
                 0x8669: lambda c: calls.append(("text", c.a & 255))}
        p.run(0x9080, stop={0x90B9}, hooks=hooks, limit=76000)
        self.assertEqual(calls, [("partial", 16, 0), ("palette", 0x12), ("partial", 48, 64),
                                 ("list", 32), "wait"])
        self.assertEqual((p.byte(0x9D9), p.word(0x9DA), p.word(0x9EC)), (2, 0x005A, 0xA49E))
        self.assertEqual((p.byte(0xA56), p.word(0x9DD), p.word(0x9E0)), (16, 128, 384))
        p.run(0x90B9, stop={0x90CD}, hooks=hooks, limit=5000)
        self.assertEqual((p.byte(0x9D9), p.word(0x9DA), p.word(0x9EC)), (2, 0x0200, 0xA4D1))
        self.assertEqual((p.byte(0xA03), p.byte(0x9FF), p.word(0xA09)), (4, 30, 0x9609))
        self.assertEqual((p.byte(0x9E8), p.byte(0x9EE), p.byte(0x9F0)), (255, 0, 0))
        p.put(0xA0E, 0xFFFFFF, 3)
        p.put(0xA11, 0xAB)
        p.run(0x90CD, stop={0x9122}, hooks=hooks, limit=5000)
        self.assertEqual((p.byte(0xA41), p.byte(0x9E9), p.word(0x9DD), p.word(0x9E0)), (64, 0x72, 32, 166))
        self.assertEqual(span(p, 0xA0E, 4), bytes([0, 0, 0, 0xAB]))
        self.assertEqual((p.word(0x1F22), p.word(0x1E5D), p.word(0x1E60)), (0x0408, 0, 0))
        self.assertEqual(calls[-4:], [("text", 4), ("text", 16), "paired", "prefix"])
        p.run(0x9122, hooks=hooks, limit=10000)
        self.assertEqual((p.word(0xD18), p.word(0xD22), p.byte(0x3B)), (0x401, 0x016C, 255))
        self.assertEqual((p.trace.count(0xD1C1), p.word(0x72), p.pc), (4, 0x864D, 0x9153))
        self.assertEqual((p.m, p.ix, p.d, p.db, p.s), (8, 8, 0, 6, 0x1FF))

    def test_92f2_two_clear_ranges_force_bank_six(self):
        for pc, base, size in ((0x92F2, 0x7E2800, 0x7E00), (0x9306, 0x7EE800, 0x400)):
            p = Probe(self.image, db=0x7F, d=0x9D8, a=0xBEEF, y=0x34, p=C | V)
            for pos in (base - 1, base, base + size - 1, base + size):
                p.put(pos, 0xA5)
            p.run(pc, limit=66000)
            self.assertEqual([a for a, v in p.writes if a >= 0x7E0000 and v == 0],
                             [base + i + b for i in range(size - 2, -1, -2) for b in (0, 1)])
            self.assertEqual((p.byte(base - 1), p.byte(base), p.byte(base + size - 1), p.byte(base + size)), (165, 0, 0, 165))
            self.assertEqual((p.a, p.x, p.y, p.d, p.db, p.m, p.ix), (0xBEEF, 254, 52, 0x9D8, 6, 8, 8))
            self.assertEqual((p.p & (C | N | Z | V), p.s), (C | V, 0x1FF))

    def test_add3_separate_long_clear_preserves_the_callers_bank_and_widths(self):
        for m, ix in ((8, 8), (8, 16), (16, 8), (16, 16)):
            p = Probe(self.image, db=0x7F, d=0x9D8, a=0xBEEF, m=m, ix=ix, p=C | N | V)
            p.put(0x7F7FFF, 0x77)
            p.put(0x7F8400, 0x88)
            p.run(0xADD3, limit=2200)
            self.assertEqual([a for a, v in p.writes if v == 0 and a >= 0x7F0000],
                             [0x7F8000 + i + b for i in range(0x3FE, -1, -2) for b in (0, 1)])
            self.assertEqual((p.byte(0x7F7FFF), p.byte(0x7F8400)), (0x77, 0x88))
            self.assertEqual((p.a, p.x, p.db, p.m, p.ix), (0, 254 if ix == 8 else 65534, 0x7F, m, ix))
            self.assertEqual((p.p & (C | N | Z | V), p.s), (C | N | V, 0x1FF))

    def test_931a_registered_color_ramp_runs_31_steps_in_each_direction(self):
        p = self.probe()
        p.put(0xA5D, 1)
        p.put(0xC3, 0x81)
        p.run(0x07820C)
        self.assertEqual((p.word(0x40), p.word(0x42), p.byte(0xA5E)), (0x0101, 0x931A, 0))
        calls = []

        def wait(cpu):
            calls.append((cpu.pc, cpu.byte(0xCA), tuple(span(cpu, 0xCB, 3))))

        hooks = {0x00851E: lambda c: calls.append(("request", c.a & 255)),
                 0x815F: wait, 0x816B: lambda c: calls.append(("hold", c.a & 255, c.byte(0xC1))),
                 0x008665: lambda c: calls.append(("text", c.a & 255)),
                 0x018011: lambda c: calls.append(("palette", c.y))}
        p.run(p.word(0x42), stop={0x8157}, hooks=hooks, limit=1300)
        self.assertEqual(calls[:2], [("request", 0x1D), (0x9323, 0, (0, 0, 0))])
        self.assertEqual(calls[2:33], [(0x9342, 63, (i, i, i)) for i in range(1, 32)])
        self.assertEqual(calls[33:37], [("text", 1), ("palette", 0x2E), (0x9274, 63, (31, 31, 31)), ("hold", 31, 0x13)])
        self.assertEqual(calls[37:], [(0x9369, 63, (i, i, i)) for i in range(30, -1, -1)])
        self.assertEqual((p.byte(0xA4), p.byte(0xC9), p.m, p.ix, p.pc, p.s), (8, 0, 8, 8, 0x8157, 0x1FF))


if __name__ == "__main__":
    unittest.main()
