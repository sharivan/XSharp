"""X2 USA bank 07 opening, Crystal Snail and Bubble Crab service probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, I, N, V, Z, Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


def ports(cpu, first, last):
    return [(a & 65535, v) for a, v in cpu.writes if first <= a & 65535 <= last and a >> 16 < 0x40]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank07SceneBosses(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_snail_push_compares_unsigned_before_motion_and_preserves_fractions(self):
        d = 0xD18
        for x, player, delta in ((0, 0, -1), (100, 99, 1), (100, 100, -1), (100, 101, -1),
                                 (0xFFFF, 0x8000, 1), (0x8000, 0x7FFF, 1), (0, 65535, -1)):
            for ticks in (0, 1, 5):
                p = self.probe(d, x=0x78)
                p.put(d + 4, (x << 8) | 0xA5, 3)
                p.put(0x9DD, player, 2)
                p.put(d + 0x2C, ticks)
                p.run(0x07B68D, stop={0x07B690})
                self.assertEqual((p.d, p.db, p.m, p.ix), (d, 6, 8, 8))
                self.assertEqual((p.byte(d + 4), p.byte(d + 0x2C)), (0xA5, max(0, ticks - 1)))
                self.assertEqual(p.word(d + 5), (x + (delta if ticks else 0)) & 65535)
                self.assertEqual(p.x, player & 255 if ticks else 0x78)

    def test_snail_sheltered_push_and_flash_before_slow_time_tick(self):
        d = 0xD18
        p = self.probe(d, p=V)
        p.put(d + 0x3A, 0x40)
        p.put(d + 0x38, 2)
        p.put(d + 0x37, 0xCF)
        p.put(d + 5, 0x100, 2)
        p.put(0x9CC, 2)
        p.put(0x9DD, 0x100, 2)
        p.run(0x07B606, stop={0x07B693})
        self.assertEqual(p.word(d + 5), 0xFF)
        self.assertEqual((p.byte(d + 0x2C), p.byte(d + 0x38), p.byte(d + 0x11)), (4, 1, 0xC1))
        self.assertLess(p.trace.index(0x07BD97), p.trace.index(0x07BD72))
        p.run(0x07B68D, stop={0x07B693})
        self.assertEqual((p.byte(d + 0x2C), p.byte(d + 0x38), p.byte(d + 0x11)), (3, 0, 0xCF))

    def test_snail_flash_uses_saved_attribute_and_restores_on_same_call(self):
        d = 0xD18
        for phase in range(4):
            for ticks in (0, 1, 2, 255):
                p = self.probe(d, x=0xD3, y=0xE2)
                p.put(0x9CC, phase)
                p.put(d + 0x11, 3)
                p.put(d + 0x37, 0xEF)
                p.put(d + 0x38, ticks)
                p.run(0x07B690, stop={0x07B693})
                expected = []
                if ticks:
                    expected.append(0xEF)
                    if phase & 2:
                        expected.append(0xE1)
                    if ticks == 1:
                        expected.append(0xEF)
                self.assertEqual([v for a, v in p.writes if a == d + 0x11], expected)
                self.assertEqual(p.byte(d + 0x38), max(0, ticks - 1))
                self.assertEqual((p.x, p.y, p.m, p.ix), (0xD3, 0xE2, 8, 8))

    def test_snail_damage_reloads_before_first_flash_and_separation_blocks_ejection(self):
        d = 0xD18
        for detached in (False, True):
            for hit in (0x0C, 0x0D, 0x16, 0x17):
                p = self.probe(d)
                p.put(0x1F2F, hit)
                p.put(d + 0x3A, 0x80 if detached else 0)
                p.put(d + 3, 6)
                calls = []
                p.run(0x07B666, stop={0x07B693}, hooks={0x00851E: lambda c: calls.append(c.a & 255)})
                eject = not detached and hit in (0x0D, 0x16)
                self.assertEqual((p.word(d + 2), p.byte(d + 0x38)), (18, 119) if eject else (4, 59))
                self.assertEqual(calls, [0x21])

    def test_snail_exposure_restores_body_before_conditional_animation_replacement(self):
        d = 0xD18
        for site, contact, last in ((0x07B555, 0, 8), (0x07B775, 0, 8), (0x07BA03, 0, 9),
                                    (0x07BA03, 4, 8), (0x07BB02, 4, 9)):
            p = self.probe(d)
            p.put(d + 0x36, 0xD1)
            p.put(d + 0x2B, contact)
            p.put(d + 0x3A, 0xC1)
            p.run(site)
            self.assertEqual((p.byte(d + 0x16), p.byte(d + 0x18), p.word(d + 0x20)), (0x2E, 0xD1, 0xC61E))
            self.assertEqual((p.byte(d + 0x3A), p.m, p.ix, p.db), (0xC1 if site == 0x07B555 else 0x81, 8, 8, 6))
            self.assertEqual(p.trace.count(0x08C690), 1 if last == 8 else 2)
            self.assertEqual((p.byte(d + 0x13), p.word(d + 0x14)), (5, 0xCA77) if last == 8 else (7, 0xCA91))
            self.assertEqual([v for a, v in p.writes if a == 0x6000E], [8] if last == 8 else [8, 9])

    def test_snail_ground_branch_resets_phase_from_three_callers(self):
        d = 0xD18
        for site in (0x07B7CD, 0x07BA22, 0x07BB45):
            for contact in (0, 3, 4, 0xFC):
                p = self.probe(d, p=C)
                p.put(d + 0x0F, 0x80)
                p.put(d + 2, 0x0A10, 2)
                p.put(d + 0x2B, contact)
                p.run(site)
                action = 0 if contact & 4 else 12
                self.assertEqual((p.word(d + 2), p.x, p.m, p.ix), (action, action, 8, 8))
                self.assertEqual(p.a & 255, contact)
                if site == 0x07BA22:
                    self.assertEqual(p.byte(d + 0x39), 0x40)

    def test_snail_trail_even_frames_and_request_before_exhaustion(self):
        d = 0xD18
        for start in (0x07B87B, 0x07B9D4):
            for frame in (0, 1, 2, 30, 31, 32, 33, 254, 255):
                p = self.probe(d)
                p.put(0x9CC, frame)
                for slot in range(0x1818, 0x1D18, 32):
                    p.put(slot + 1, 1)
                calls = []
                p.run(start, hooks={0x00851E: lambda c: calls.append((c.a & 255, c.ix))})
                self.assertEqual(calls, [(11, 8)] if not frame & 31 else [])
                self.assertEqual(p.trace.count(0x00DA9C), 0 if frame & 1 else 40)
                self.assertEqual((p.m, p.ix), (8, 8))
                if calls:
                    self.assertLess(p.trace.index(0x07C02E), p.trace.index(0x00DA97))

    def test_snail_trail_all_directions_match_host_components(self):
        d, slot = 0xD18, 0x1818
        quarter = (0, 99, 195, 284, 361, 425, 472, 501, 512)

        def component(i):
            pos = i & 15
            return (quarter[min(pos, 16 - pos)] * (-1 if i & 16 else 1)) & 65535

        for facing in (0, 0x40):
            for target in range(32):
                for low in (0, 15):
                    p = self.probe(d)
                    p.put(0x9CC, 2)
                    p.put(d + 0x39, facing)
                    p.put(d + 0x11, 0xD7)
                    p.put(d + 5, 0xFEDC, 2)
                    p.put(d + 8, 0xABCD, 2)
                    p.put(d + 0x3B, (16 * target + low - 24) & 511, 2)
                    p.put(d + 0x3E, 24, 2)
                    p.run(0x07C021)
                    index = ((target if facing else -target) + 16) & 31
                    self.assertEqual((p.word(slot), p.word(slot + 10), p.byte(slot + 2)), (1, 0x1010, 16))
                    self.assertEqual((p.word(slot + 5), p.word(slot + 8), p.byte(slot + 0x11)), (0xFEDC, 0xABCD, 0xD3))
                    self.assertEqual((p.x, p.y, p.m, p.ix), (0x18, index * 4, 8, 8))
                    self.assertEqual((p.word(slot + 0x1A), p.word(slot + 0x1C)),
                                     (component(index), component(index + 8)))

    def test_crab_phase_uses_two_buffers_and_discards_the_seventeenth_delta(self):
        d = 0xD58
        values = read(self.image, 0x06C6F7, 258)
        signed = [value if value < 128 else value - 256 for value in values]
        for phase in range(16):
            for offset in (0, 224):
                p = self.probe(d)
                p.put(d + 0x39, 0x4000 if offset else 0x0040, 2)
                p.put(d + 0x3D, phase)
                p.put(0x1E9D, 0xFFFE, 2)
                p.run(0x07CE77, limit=1400)
                address = 0x7FD200 + offset
                writes = [a for a, _ in p.writes if 0x7FD200 <= a < 0x7FD400]
                self.assertEqual(writes, [address + 224, address + 225] + list(range(address, address + 224)))
                self.assertEqual((p.word(address + 224), p.word(d + 0x38), p.trace.count(0x07CE9E)),
                                 (0xFFFE, 65535, 17))
                end = 16 * (phase + 1)
                discarded = signed[end]
                self.assertEqual((p.word(2), p.word(0), p.a), (end, discarded & 65535, (65534 + discarded) & 65535))
                self.assertEqual((p.m, p.ix, p.x, p.y, p.p & N), (16, 16, offset + 224, end, N))
                for band in range(16):
                    delta = signed[16 * phase + band]
                    self.assertEqual([p.word(address + 14 * band + i) for i in range(0, 14, 2)],
                                     [(65534 + delta) & 65535] * 7)
                    if phase >= 8:
                        self.assertEqual(delta, -signed[16 * (phase - 8) + band])

    def test_crab_padding_uses_127_plus_remainder_even_when_zero(self):
        for n, values in ((0, [0]), (1, [1]), (126, [126]), (127, [127, 0]), (128, [127, 1]),
                          (223, [127, 96]), (224, [127, 97]), (225, [127, 97]), (65535, [127, 97])):
            p = self.probe(0xD58, m=16, ix=16, a=n, x=48)
            p.put(0, 224, 2)
            p.run(0x07CFBD)
            self.assertEqual((p.x, p.m, p.ix), (48 + 3 * len(values), 16, 16))
            self.assertEqual([(p.byte(0x982 + 3 * i), p.word(0x983 + 3 * i)) for i in range(len(values))],
                             [(v, 0xD3C0) for v in values])

    def test_crab_scroll_indirect_records_and_exact_top_zero_cases(self):
        d, parent = 0xD58, 0xD18
        cases = {
            -56: [0, 0xF0, 127, 97], 40: [0, 0xF0, 127, 1], 41: [0, 0xF0, 127, 0],
            42: [0, 0xF0, 126], 56: [0, 0xF0, 112], 57: [1, 0xF0, 111],
            112: [56, 0xF0, 56], 167: [111, 0xF0, 1], 168: [112, 0xF0, 0],
            169: [113, 0xF0], 182: [126, 0xF0], 183: [127, 0, 0xF0],
            184: [127, 1, 0xF0], 280: [127, 97, 0xF0], 281: [127, 97, 0xF0],
        }
        for y, lengths in cases.items():
            for offset in (0, 224):
                p = self.probe(d, m=16, ix=16)
                p.put(d + 0x33, parent, 2)
                p.put(d + 0x3A, 0x40 if offset else 0)
                p.put(d + 8, 0xDBDB, 2)
                p.put(parent + 8, 512 + y, 2)
                p.put(0x1E60, 512, 2)
                for i in range(16):
                    p.put(0x982 + i, 0xDD)
                p.run(0x07CF2C)
                self.assertEqual((p.d, p.db, p.m, p.ix, p.x), (d, 6, 8, 8, 48 + 3 * len(lengths)))
                for i, count in enumerate(lengths):
                    start = 0x982 + 3 * i
                    base = 0xD200 if count == 0xF0 else 0xD2E0
                    self.assertEqual((p.byte(start), p.word(start + 1)), (count, base + offset))
                end = 0x982 + 3 * len(lengths)
                self.assertEqual((p.word(end), p.byte(end + 2)), (0, 0xDD))

    def test_crab_headers_gate_and_publish_horizontal_scroll_on_interrupt(self):
        d, parent = 0xD58, 0xD18
        p = self.probe()
        p.run(0x801A, stop={0x8047}, limit=4000)
        p.d = d
        p.put(d + 0x33, parent, 2)
        p.put(parent + 5, 256, 2)
        p.put(parent + 8, 624, 2)
        p.put(0x1E60, 512, 2)
        p.put(0x1E9D, 0x120, 2)
        p.put(0x7FCD92, 2)
        p.put(0x7FCD93, 1)
        p.put(d + 0x3D, 15)
        p.put(d + 0x27, 35)
        calls = {0x08D752: lambda c: None, 0x08D79A: lambda c: setattr(c, "p", c.p | Z)}
        p.run(0x07CB2A, stop={0x07CBC4}, hooks=calls, limit=1800)
        self.assertEqual(p.trace.count(0x07CB68), 7)
        self.assertEqual((p.byte(d + 0x3D), p.byte(d + 0x3A), p.m, p.ix), (0, 64, 8, 8))
        self.assertEqual(span(p, 0x8E6, 7), bytes((1, 0x42, 15, 0x32, 9, 0, 0x7F)))
        self.assertEqual((p.word(0x983), p.word(0x986), p.word(0x989)), (0xD3C0, 0xD2E0, 0xD3C0))
        self.assertEqual((p.word(0x7FD2E0), p.word(0x7FD3C0)), (0x120, 0x120))
        p.run(0x07CB6E, stop={0x07CBC4}, hooks=calls, limit=1800)
        self.assertEqual((p.byte(d + 0x3D), p.byte(d + 0x3A), p.m, p.ix), (1, 0, 8, 8))
        self.assertEqual((p.word(0x983), p.word(0x986), p.word(0x989)), (0xD2E0, 0xD200, 0xD2E0))
        self.assertEqual(p.word(0x7FD200), 0x11E)
        p.d = 0
        p.run(0x7E2303, stop={0x7E2334})
        self.assertEqual(ports(p, 0x420C, 0x420C), [(0x420C, 0), (0x420C, 0x10)])
        self.assertEqual(ports(p, 0x4340, 0x434F), [(0x4340, 0x42), (0x4341, 15), (0x4342, 0x32),
                                                   (0x4343, 9), (0x4344, 0), (0x4347, 0x7F)])
        self.assertEqual(span(p, 0x932, 11), span(p, 0x982, 11))

    def test_crab_wave_off_clears_channel_but_inactive_status_exits_earlier(self):
        d = 0xD58
        for active in (0, 1, 2):
            p = self.probe(d)
            p.put(d + 0x33, 0xD18, 2)
            p.put(d + 0x3D, 12)
            p.put(0x8E6, 1)
            p.put(0x7FCD92, active)
            p.run(0x07CB82, stop={0x07CBC4}, hooks={
                0x08D752: lambda c: None, 0x08D79A: lambda c: setattr(c, "p", c.p | Z)})
            self.assertEqual(p.byte(d + 0x3A), 0x40)
            self.assertEqual((p.byte(0x8E6), p.byte(d + 0x3D)), (0, 0) if active else (1, 12))
            self.assertNotIn(0x07CE77, p.trace)

    def opening(self):
        p = self.probe()
        p.run(0x801A, stop={0x8047}, limit=4000)
        p.run(0xCE41, limit=1400)
        p.put(0x7F5E, 0)
        return p

    def test_opening_resets_direct_page_and_primes_a_single_interrupt_request(self):
        p = self.opening()
        p.d, p.a = 0xD18, 0xABCD
        p.put(0x1FDA, 0x7F)
        p.put(0x1FDC, 0xFF)
        p.put(0x7FF103, 0xA5)
        p.put(0x1FF6, 0x7E)
        p.run(0x078000, stop={0x0780BC})
        self.assertEqual((p.d, p.db, p.m, p.ix, p.p & I), (0, 6, 8, 8, 0))
        self.assertEqual(span(p, 0x1FDA, 3), bytes((0, 1, 0)))
        self.assertEqual(span(p, 0xA58, 5), bytes((104, 56, 180, 0, 0)))
        self.assertEqual(span(p, 0x7FF100, 4), bytes((0x11, 6, 0, 0xA5)))
        self.assertEqual(p.word(0x1FF4), 0x2468)
        self.assertEqual(ports(p, 0x4200, 0x420A), [(0x4200, 1), (0x4207, 255), (0x4208, 0),
                                                   (0x4209, 32), (0x420A, 0), (0x4200, 49), (0x4200, 49)])
        self.assertEqual(ports(p, 0x7F40, 0x7F5F), [(0x7F4C, 0), (0x7F4D, 5), (0x7F4E, 0), (0x7F48, 0)])
        self.assertIn(0x7E268F, p.trace)
        self.assertEqual(span(p, 0x7EAF00, 16), read(self.image, 0x06AE45, 16))
        p.run(0x7E255B)
        self.assertEqual(p.byte(0x1FDB), 0)
        self.assertEqual(ports(p, 0x4302, 0x4306)[-6:],
                         [(0x4302, 0), (0x4303, 0xB0), (0x4304, 0x7E), (0x4305, 0), (0x4305, 0), (0x4306, 40)])
        self.assertEqual(ports(p, 0x420B, 0x420B), [(0x420B, 1)])
        p.run(0x7E255B)
        self.assertFalse(p.writes)

    def test_opening_transform_dma_setup_and_device_record_boundaries(self):
        p = self.opening()
        p.run(0x078000, stop={0x0780BC})
        p.run(0x0780C0, stop={0x0780E5}, limit=2000)
        self.assertEqual((p.m, p.ix, p.db, p.d, p.p & I), (8, 8, 6, 0, 0))
        self.assertEqual(ports(p, 0x2181, 0x2183), [(0x2181, 0), (0x2182, 0xB0), (0x2183, 0)])
        self.assertEqual(ports(p, 0x4310, 0x4316), list(zip(range(0x4310, 0x4317), (8, 128, 63, 131, 7, 0, 40))))
        self.assertEqual(ports(p, 0x420B, 0x420B), [(0x420B, 2)])
        self.assertEqual(p.byte(0x07833F), 0)
        self.assertEqual([a for a, _ in ports(p, 0x6000, 0x623F)],
                         [0x6000 + i * 16 + off for i in range(36)
                          for off in (0, 1, 4, 5, 8, 9, 1, 2, 5, 6, 9, 10)])
        self.assertEqual([a for a, _ in ports(p, 0x6B00, 0x6B6D)],
                         [0x6B00 + i + shift for i in range(108, -1, -2) for shift in (0, 1)])
        self.assertEqual(ports(p, 0x7F80, 0x7F8E), list(zip(range(0x7F80, 0x7F8F),
            (36, 0, 0, 104, 0, 0, 56, 0, 0, 180, 144, 0, 0, 0, 0))))
        self.assertEqual(ports(p, 0x7F4D, 0x7F4F), [(0x7F4D, 5), (0x7F4E, 0), (0x7F4F, 0)])
        self.assertEqual((p.trace.count(0x7E2692), p.trace.count(0x078288), p.trace.count(0x0782B6)), (1, 36, 55))

    def test_opening_cpu_handoff_runs_all_accepted_transforms_and_real_actor_ticks(self):
        p = self.opening()
        waits, samples, posts = [], [], []

        def wait(c):
            # Supply a successful asynchronous upload or task completion at each polling boundary.
            waits.append(c.trace[-1])
            c.put(0x1FDB, 0)
            if c.trace[-1] == 0x078100:
                c.put(0x40, 0)

        def transformed(c):
            samples.append((c.byte(0xA5C), c.byte(0xA5D), c.byte(0xA5E), c.p & I))

        p.run(0x00882D, limit=170000, hooks={
            0x008832: wait,
            0x078340: transformed,  # actual Cx4 output is outside this CPU-only run
            0x08E39B: lambda c: None,  # omit transfer of returned device memory
            0x00D256: lambda c: posts.append(c.byte(0xD54)),
        })
        self.assertEqual((p.pc, p.d, p.db, p.m, p.ix), (0x008831, 0, 6, 8, 8))
        self.assertEqual(waits, [0x0780BC] + [0x0780F2] * 84 + [0x078100] + [0x07813C] * 55 + [0x078152] * 126)
        self.assertEqual([state for state, _, _, _ in samples], [0] * 49 + [1] * 27 + [2] * 8)
        self.assertEqual([ticks for _, ticks, _, _ in samples[-8:]], list(range(8, 0, -1)))
        self.assertTrue(all(gate and not irq for _, _, gate, irq in samples))
        self.assertEqual((p.trace.count(0x7E268F), p.trace.count(0x7E2692), p.trace.count(0x07818F)), (1, 84, 84))
        self.assertEqual((p.trace.count(0x00D250), p.trace.count(0x00885B)), (55, 2))
        self.assertEqual(posts, [0] * 55 + [1])
        self.assertEqual(span(p, 0x38, 5), bytes((0, 4, 4, 0, 0)))
        self.assertEqual((p.word(0x1FF4), p.byte(0xD22), p.byte(0xD23), p.byte(0xA5F)), (0x23C0, 0x6C, 0, 0))

    def test_opening_synthetic_device_results_flush_changed_blocks_only(self):
        for x, y, dx, dy, expected in ((7, 17, 256, 0, (0x400, 0x402)),
                                        (17, 7, 0, 256, (4, 0x204))):
            p = self.probe()
            p.run(0x07809E, stop={0x0780AA})
            # Supply the same synthetic three-point line for every edge.
            for i in range(36):
                p.put(0x6001 + i * 16, x, 2)
                p.put(0x6005 + i * 16, y, 2)
            for i in range(54):
                p.put(0x6600 + i * 8, 3, 2)
                p.put(0x6602 + i * 8, dx, 2)
                p.put(0x6605 + i * 8, dy, 2)
            p.run(0x078340, limit=18000)
            self.assertEqual((p.trace.count(0x078354), p.trace.count(0x078389)), (54, 162))
            self.assertEqual((p.trace.count(0x07840E), p.trace.count(0x078420)), (108, 107))
            self.assertEqual((p.m, p.ix, p.db, p.d, p.word(0x2C)), (8, 8, 6, 0, expected[1]))
            writes = [addr for addr, _ in p.writes if 0x7EB000 <= addr < 0x7ED800]
            self.assertEqual(writes, [0x7EB000 + addr + row * 64 for addr in expected * 54 for row in range(8)])

    def test_crab_contact_return_arms_burst_before_wave_gate(self):
        d = 0xD58
        for health in (0, 0x80, 1, 0x81):
            p = self.probe(d)
            p.put(d + 2, 0x0204, 2)
            p.put(d + 0x27, health)
            p.put(0x7FCD92, 2)
            p.run(0x07CB82, stop={0x07CBC4}, hooks={
                0x08D752: lambda c: None, 0x08D79A: lambda c: setattr(c, "p", c.p & ~Z)})
            self.assertEqual(p.word(d + 2), 0x0204 if health & 0x7F else 12)
            self.assertLess(p.trace.index(0x07CB96), p.trace.index(0x07CBA4))

    def test_snail_push_gate_uses_overflow_and_ends_after_five_calls(self):
        d = 0xD18
        for flags in (0, V):
            p = self.probe(d, p=flags)
            p.put(d + 5, 800, 2)
            p.put(d + 0x3A, 0x40)
            p.put(0x9DD, 799, 2)
            for i in range(6):
                p.run(0x07B606 if i == 0 else 0x07B68D, stop={0x07B693})
                steps = min(i + 1, 5) if flags else 0
                self.assertEqual(p.word(d + 5), 800 + steps)
                self.assertEqual(p.byte(d + 0x2C), 5 - steps if flags else 0)

    def test_opening_synthetic_zero_count_wraps_and_final_zero_offset_still_flushes(self):
        p = self.probe()
        p.run(0x07809E, stop={0x0780AA})
        for i in range(36):
            p.put(0x6001 + i * 16, 1, 2)
            p.put(0x6005 + i * 16, 1, 2)
        for i in range(54):
            p.put(0x6600 + i * 8, 0x100 if not i else 1, 2)
            p.put(0x6602 + i * 8, 0, 2)
            p.put(0x6605 + i * 8, 0, 2)
        p.run(0x078340, limit=20000)
        self.assertEqual((p.trace.count(0x078389), p.trace.count(0x07840E)), (256 + 53, 0))
        self.assertEqual([a for a, _ in p.writes if 0x7EB000 <= a < 0x7ED800],
                         [0x7EB000 + 64 * i for i in range(8)])


if __name__ == "__main__":
    unittest.main()
