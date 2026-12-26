"""X2 USA opening and demo probes."""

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
class X2Bank00Playback(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_8bb0_start_intercepts_the_first_phase_after_scroll_setup(self):
        for start in (0, 0x10):
            p = self.probe()
            p.put(0x4210, 0)
            p.put(0xC3, 0xB1)
            calls = []

            def poll(cpu):
                self.assertEqual(cpu.a & 255, 1)
                cpu.put(0xAD, start)

            hooks = {0x816B: poll, 0x8465: lambda c: calls.append(("select", c.a & 255)),
                     0xAFB6: lambda c: calls.append(("list", c.y)), 0x018011: lambda c: calls.append(("palette", c.y)),
                     0x9248: lambda c: calls.append("transfer")}
            p.run(0x8B4D, stop={0x883D}, hooks=hooks, limit=12000)
            self.assertEqual((p.pc, p.byte(0x3A), p.byte(0xD6)), (0x883D if start else 0x8BCB, 2, 255))
            self.assertEqual(calls, [("select", 0x1C), ("list", 0x46), ("palette", 0xCC)] + ([] if start else ["transfer"]))
            self.assertEqual((p.word(0xC1), p.word(0xC9), p.byte(0x9DE), p.byte(0x9E6)), (0x1213, 0x6302, 1, 1))
            self.assertEqual([v for a, v in p.writes if a in (0x062107, 0x062108)], [0x52, 0x5A])
            if start:
                self.assertNotIn(0x0782C3, p.trace)
            else:
                self.assertEqual([v for a, v in p.writes if a == 0x064200], [1, 0xB1])
                self.assertEqual((p.byte(0xB4), p.a & 255), (15, 15))
                self.assertEqual([pc for pc in p.trace if pc in (0x0782C3, 0x078305, 0x08E47B, 0x08E475)],
                                 [0x0782C3, 0x078305, 0x08E47B, 0x08E475])
                self.assertIn((0x06420B, 2), p.writes)

    def test_82c3_inner_y_is_initialized_only_once_before_the_zero_tail(self):
        p = self.probe(p=V)
        p.run(0x0782C3, limit=12000)
        writes = [(a & 65535, v) for a, v in p.writes if 0x062115 <= a <= 0x062119]
        self.assertEqual(writes[:3], [(0x2115, 0x80), (0x2116, 0), (0x2117, 0x78)])
        words = [0 if j in (0, 1, 30, 31) else 0x2000 + i * 32 + j for i in range(20) for j in range(32)]
        words += [0] * (32 + 11 * 256)
        self.assertEqual(writes[3:], [pair for w in words for pair in ((0x2118, w & 255), (0x2119, w >> 8))])
        self.assertEqual((p.trace.count(0x0782F7), p.trace.count(0x0782F9), p.trace.count(0x078300)), (1, 2848, 12))
        self.assertEqual((p.a, p.x, p.y, p.m, p.ix, p.p & (C | N | Z | V)), (0x2282, 0, 0, 8, 8, Z))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3 for the matching X3 loop")
    def test_82c3_x3_has_the_same_inner_loop_after_its_own_wrapper(self):
        x3 = load_game("X3")
        self.assertEqual(read(self.image, 0x0782C7, 62), read(x3, 0x078325, 62))
        p = Probe(x3, db=6)
        p.run(0x078321, limit=12000)
        self.assertEqual((p.trace.count(0x078355), p.trace.count(0x078357), p.trace.count(0x07835E)), (1, 2848, 12))
        self.assertEqual(sum(a == 0x062119 for a, _ in p.writes), 3488)

    def test_9248_stage_order_and_the_rewound_transfer_cursor(self):
        p = self.probe()
        p.put(0xC3, 0xB1)
        p.put(0xA4, 8)
        calls = []
        hooks = {0x018011: lambda c: calls.append(("palette", c.y)),
                 0x815F: lambda c: calls.append(("wait", c.byte(0xA4))),
                 0xAFB6: lambda c: calls.append(("list", c.y, c.byte(0xA4)))}
        p.run(0x9248, stop={0x815F}, hooks=hooks, limit=28000)
        self.assertEqual(calls, [("palette", 0x12), ("wait", 8), ("list", 0x26, 8), ("wait", 8),
                                 ("palette", 0x2E), ("wait", 16), ("list", 0x28, 16), ("list", 0x78, 8)])
        self.assertEqual((p.byte(0x508), p.byte(0xA4), p.pc, p.s), (128, 8, 0x815F, 0x1FF))
        self.assertEqual([v for a, v in p.writes if a == 0x064200], [1, 0xB1])
        self.assertEqual([v for a, v in p.writes if a == 0x062117], [0x50, 0x58, 0x38])
        self.assertEqual(p.trace.count(0x92A6), 1024)
        self.assertEqual((p.m, p.ix, p.x), (8, 8, 0))

    def test_9251_far_adapter_and_independent_cursor_underflow(self):
        p = self.probe()
        calls = []
        p.run(0x9251, hooks={0x018011: lambda c: calls.append(("palette", c.y)),
                             0x815F: lambda c: calls.append(("wait", c.byte(0xA4)))})
        self.assertEqual(calls, [("palette", 0x2E), ("wait", 8)])
        self.assertEqual((p.pc, p.s), (0x9254, 0x1FF))
        for cursor in (0, 7, 8, 255):
            p.put(0xA4, cursor)
            p.run(0x9275, stop={0x9283}, hooks={0xAFB6: lambda c: None})
            self.assertEqual((p.byte(0xA4), p.p & C), ((cursor - 8) & 255, C if cursor >= 8 else 0))

    def test_92bb_changes_only_the_three_palette_bits_for_the_reviewed_callers(self):
        for palette, base in ((8, 0x5000), (12, 0x5800)):
            p = self.probe(a=palette, y=base, ix=16)
            for i in range(1024):
                p.put(0x7F0000 + 2 * i, ((i & 255) << 8) | (255 - (i & 255)), 2)
            p.run(0x92BB, limit=12000)
            self.assertEqual(p.writes[:3], [(0, palette), (0x062115, 128), (0x062116, 0)])
            self.assertEqual(p.writes[3], (0x062117, base >> 8))
            self.assertEqual([v for a, v in p.writes if a == 0x062118], list(reversed(range(256))) * 4)
            self.assertEqual([v for a, v in p.writes if a == 0x062119], [(i & 0xE3) | palette for i in range(256)] * 4)
            self.assertEqual((p.m, p.ix, p.x, p.y, p.p & (N | Z)), (8, 16, 2048, 0, Z))

    def ready_device(self):
        p = self.probe()
        p.run(0xCE41, limit=1400)
        p.put(0x7F5E, 0)
        p.put(0x6620, 0)
        p.put(0x4210, 0)
        return p

    def test_8e68_command_before_load_and_seed_between_lists(self):
        p = self.ready_device()
        p.put(0xC3, 0xB1)
        p.put(0x7F8400, 3)
        p.put(0x7F8406, 0x634B, 2)
        p.put(0x9D6, 0xFA00, 2)
        calls = []

        def stage_list(cpu):
            calls.append((cpu.y, cpu.byte(0x3C), cpu.byte(0x7F8400), cpu.word(0x9D6)))

        p.run(0x8E57, stop={0x8EA5}, hooks={0xAFB6: stage_list, 0x86CD: lambda c: calls.append("refresh"),
                                           0x815F: lambda c: calls.append("yield")}, limit=6000)
        self.assertEqual(calls, [(0x20, 1, 3, 0xFA00), "refresh", "yield", (0x2A, 1, 0, 0x634B), "yield"])
        self.assertEqual([(a, v) for a, v in p.writes if 0x7F40 <= a <= 0x7F5F or a == 0x067F4C],
                         [(0x7F4D, 2), (0x7F4E, 0), (0x7F48, 0), (0x067F4C, 1)])
        self.assertEqual((p.m, p.ix, p.d, p.db, p.pc), (8, 8, 0, 6, 0x8EA5))

    def test_8ee8_ninth_sample_restores_target_and_loads_player_at_checkpoint(self):
        for stage, point, target, x, y, variant in ((0, 0, 0, 128, 384, 14), (1, 0, 0x1C0, 128, 480, 18),
                                                  (1, 1, 0xFFF0, 0xA80, 256, 18), (6, 0, 0x8000, 128, 512, 8)):
            p = self.probe()
            p.put(0x1FAD, stage)
            p.put(0x1FB4, point)
            p.put(0x1FB5, 1)
            p.put(0x1E60, target, 2)
            p.put(0x3C, 1)
            p.run(0x8EA5, hooks={0x9D67: lambda c: None})
            self.assertEqual((p.word(0xD6), p.word(0x1E60), p.word(0x1E7C)),
                             (target, (target - 256) & 65535, (target - 288) & 65535))
            for i in range(8):
                p.run(0x8E57, stop={0xDC50})
                self.assertEqual((p.pc, p.word(0x1E60), p.byte(0x3B)), (0xDC50, (target - 224 + 32 * i) & 65535, 0))
                self.assertNotIn(0xE65B, p.trace)
            p.run(0x8E57)
            self.assertEqual((p.pc, p.word(0x1E60), p.word(0x1E7C), p.word(0x3B)), (0x8EF8, target, target, 2))
            self.assertEqual((p.word(0x9DD), p.word(0x9E0), p.byte(0xA3C), p.byte(0xA41)), (x, y, variant, 64))
            self.assertEqual((p.d, p.s, p.m, p.ix), (0, 0x1FF, 8, 8))

    def test_8ef9_stage_resource_and_spawn_suppression(self):
        for stage, resource, suppress in ((0, 0, 1), (0, 1, 1), (0, 1, 0), (1, 0, 1), (1, 0, 0)):
            p = self.probe()
            p.put(0x3B, 2)
            p.put(0x1FAD, stage)
            p.put(0x1F18, resource)
            p.put(0x1FB2, suppress)
            p.put(0x1F39, 255)
            p.put(0x1E64, 0xA7)
            p.put(0x1E62, 0xB8)
            p.put(0x1E6F, 0xC9)
            calls = []
            hooks = {0xD25A: lambda c: calls.append((c.byte(0x1F23), c.byte(0x1CF8))),
                     0xDDDC: lambda c: calls.append("first camera")}
            p.run(0x8E57, hooks=hooks)
            first = stage == resource == 0
            self.assertEqual(calls, [(4, 0), "first camera"] if first else [(4, 0)])
            self.assertEqual((p.byte(0x1E64), p.byte(0x1E62), p.byte(0x1E6F)), (4, 4, 5) if first else (0xA7, 0xB8, 0xC9))
            self.assertEqual([p.word(0x1E80 + i * 2) for i in range(4)], [96, 128, 128, 128])
            active = int(first or not suppress)
            self.assertEqual((p.byte(0x1CF8), p.byte(0x1D02), p.word(0x3B)), (active, 10, 0x0102))
            self.assertEqual((p.word(0x70), p.word(0x72), p.pc, p.d), (0x0101, 0x864D, 0x81AB, 0))
            if not active:
                p.run(0x8E57, hooks={**hooks, 0xDEDC: lambda c: calls.append("second camera")})
                self.assertEqual((p.word(0x3B), p.byte(0x1F39)), (4, 0))
                self.assertEqual(calls[-3:], ["first camera", "second camera", (4, 0)])

    def test_8ef9_direct_slot_does_not_reinitialize_the_parameter(self):
        for parameter in (0, 1, 255):
            p = self.probe()
            p.put(0x3B, 2)
            p.put(0x1FAD, 1)
            p.put(0x1D03, parameter)
            hooks = {0xD25A: lambda c: None, 0xDDDC: lambda c: None, 0xDEDC: lambda c: None}
            p.run(0x8E57, hooks=hooks)
            p.run(0x8E57, hooks=hooks)
            self.assertEqual((p.byte(0x1D03), p.byte(0x1D10), p.byte(0x1D04)), (parameter, 0x60 if parameter else 0, 32))
            self.assertEqual((p.word(0x1D0C), p.byte(0x1D0E), p.byte(0x1D0B)), (0xC7D1, 0x19, 2))

    def test_8ef9_ready_zero_parameter_last_slot_and_164_dispatches(self):
        p = self.ready_device()
        p.put(0x1D03, 0xCC)
        p.put(0x1FAD, 1)
        p.put(0x1FB5, 1)
        p.run(0x8E21, stop={0x86CD}, limit=20000)
        self.assertEqual((p.byte(0x3A), p.byte(0x1D03)), (2, 0))
        # Leave the scene empty. Simulate list loading, scheduler waits, level setup and the eight scanner tails.
        p.run(0x8E21, hooks={pc: lambda c: None for pc in (0xAFB6, 0x815F, 0x86CD, 0x9D67)}, limit=6000)
        for _ in range(8):
            p.run(0x8E21, stop={0xDC50})
        p.run(0x8E21)
        self.assertEqual(p.word(0x3B), 2)
        p.run(0x8E21, limit=3000)
        self.assertEqual((p.word(0x1D02), p.byte(0x1CF8)), (10, 1))
        for visit in range(1, 165):
            p.run(0x8E21, limit=3000)
            self.assertEqual(p.trace.count(0x01EABF), 1)
            self.assertEqual(p.trace.count(0xD859), int(34 <= visit <= 163))
            self.assertEqual(p.trace.count(0x7E2680), 1)
            self.assertEqual((p.byte(0x1D04), p.byte(0x1D10)), (max(33 - visit, 0), 0))
            self.assertEqual((p.word(0x3B), p.byte(0x1F39), p.d), (0x0102, 0, 0) if visit < 164 else (4, 1, 0))
            if visit == 163:
                self.assertEqual((p.word(0x1D0C), p.byte(0x1D0B), p.byte(0x1D07)), (0xC81C, 8, 0x80))
        self.assertIn(0xDB5C, p.trace)
        self.assertEqual((p.word(0x1CF8), p.byte(0x1D0B)), (0, 8))

    def test_8fee_positive_pause_routes_without_restoring_the_snapshot(self):
        for state in (1, 2, 0x40, 127):
            p = self.probe(p=N | V)
            p.put(0x3B, 4)
            p.put(0x1F24, 1)
            p.put(0x1F37, state)
            p.put(0x1F71, 0x55)
            p.put(0x9D1, 0x44)
            p.run(0x8E57, stop={0xC0B0})
            self.assertEqual((p.pc, p.a & 255, p.p & N), (0xC0B0, state, 0))
            self.assertEqual((p.byte(0x1F37), p.byte(0x1F71), p.byte(0x9D1)), (state, 0x55, 0x44))
            self.assertNotIn(0x9FBC, p.trace)

    def test_9003_negative_pause_restores_snapshot_then_clears_and_ramps(self):
        for state, brightness, levels in ((0x80, 0, [2, 4, 6, 8, 10, 12, 14, 15]), (0xBF, 14, [15]),
                                          (0xC0, 0x80, [3, 5, 7, 9, 11, 13, 15]), (0xFF, 15, [])):
            p = self.probe(p=V)
            p.put(0x3B, 4)
            p.put(0x1F24, 1)
            p.put(0x1F37, state)
            p.put(0x7FB400, 0x8070, 2)
            p.put(0x7FB58A, 0x95E4, 2)
            p.put(0xD6, 0xAC37, 2)
            p.put(0x9D1, 0x56AA, 2)
            p.put(0xB4, brightness)
            calls = []
            hooks = {0xA195: lambda c: calls.append(("clean", c.word(0xE2))),
                     0xD25A: lambda c: calls.append(("pack", c.word(0x87E), c.byte(0x1F37), c.byte(0x1F71), c.byte(0x9D1))),
                     0x816B: lambda c: calls.append(("wait", c.a & 255, c.byte(0xB4), c.byte(0x1F37), c.byte(0x9D1)))}
            p.run(0x8E57, hooks=hooks)
            self.assertEqual(calls, ([("clean", 0x8070)] if state & 64 else []) + [("pack", 0x95E4, state, 1, 0xAA)] +
                             [("wait", 1, level, 0, 0x37) for level in levels])
            self.assertEqual((p.byte(0x1F37), p.word(0x9D1), p.byte(0xB4)), (0, 0x5637, 15))
            self.assertEqual((p.pc, p.m, p.ix, p.db, p.d, p.x, p.y, p.s), (0x8618, 8, 8, 6, 0, 1, 2, 0x1FF))
            p.run(0x8E57, stop={0x8F9F})
            self.assertEqual((p.pc, p.p & (N | Z)), (0x8F9F, Z))


if __name__ == "__main__":
    unittest.main()
