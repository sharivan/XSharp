"""X2 USA boot and logo probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import N, V, Z, Probe
from native_cartridge import checksum


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank00Boot(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_81df_second_list_and_palette_precede_both_vram_clears(self):
        p = self.probe()
        p.put(0x4210, 0)
        calls = []
        hooks = {0xAFB6: lambda c: calls.append(("list", c.y)), 0x815F: lambda c: calls.append(("yield", c.pc)),
                 0x018011: lambda c: calls.append(("palette", c.y)), 0x86CD: lambda c: calls.append(("refresh", c.byte(0xC1)))}
        p.run(0x81D7, stop={0x8201}, hooks=hooks, limit=6000)
        self.assertEqual(calls, [("list", 0x20), ("yield", 0x81DF), ("list", 0x2C), ("yield", 0x81E7),
                                 ("palette", 0x5E), ("refresh", 0x17), ("yield", 0x8201)])
        self.assertEqual([v for a, v in p.writes if a == 0x062117], [0x10, 0])
        self.assertEqual((p.byte(0xB4), p.m, p.ix, p.s), (0, 8, 8, 0x1FF))

    def test_81fe_stat78_bit_four_adds_one_screen_and_one_hold(self):
        for status in (0, 0x10, 0xEF, 0xFF):
            p = self.probe(p=N | V | Z)
            p.put(0x213F, status)
            p.put(0x7EFFFF, 1)
            calls = []
            hooks = {0x018011: lambda c: calls.append(("palette", c.y)),
                     0x8669: lambda c: calls.append(("text", c.a & 255)),
                     0x816B: lambda c: calls.append(("hold", c.a & 255)),
                     0x815F: lambda c: calls.append("yield"), 0x8619: lambda c: calls.append("fade"),
                     0x86CD: lambda c: calls.append("refresh"), 0xCE54: lambda c: calls.append("diagnostic")}
            p.run(0x81FE, stop={0x8271}, hooks=hooks)
            conditional = [("palette", 0x12), ("text", 0x15)] + [("hold", 2)] * 15
            conditional += [("hold", 120), "fade", "refresh", "yield"]
            self.assertEqual(calls, ["yield"] + (conditional if status & 16 else []) + [("palette", 0x12), "diagnostic"])
            self.assertEqual(p.trace.count(0x8246), 1)
            self.assertEqual((p.a & 255, p.p & Z), (1, 0))

    def test_8224_cold_initialization_publishes_marker_before_mode_f9(self):
        for old, change in ((0, False), (1, False), (255, False), (0, True)):
            p = self.probe(y=0x72)
            p.put(0x7EFFFF, old)
            p.put(0x7EFFC7, 0x44)
            calls = []

            def delay(cpu):
                if cpu.a & 255 == 120:
                    calls.append("hold")
                    if change:
                        cpu.put(0x7EFFFF, 0xAB)

            def request(cpu):
                calls.append((cpu.a & 255, cpu.y, cpu.byte(0x7EFFFF), cpu.byte(0x7EFFC7)))
                cpu.a = 0xAD
                cpu.y = 0xCD

            hooks = {0x018011: lambda c: None, 0xCE54: lambda c: None, 0x86CD: lambda c: None, 0x815F: lambda c: None,
                     0x8669: lambda c: calls.append(("text", c.a & 255)), 0x816B: delay, 0x837B: request}
            p.run(0x8224, stop={0x8271}, hooks=hooks)
            expected = [] if old else [("text", 6), "hold"]
            if not old and not change:
                expected += [(0, 1, 0, 0x44), (1, 0xF9, 1, 0), (2, 0xF9, 1, 0)]
            self.assertEqual(calls, expected)
            self.assertEqual(p.word(0x7EFFFC), 0 if old or change else 0xFFFF)
            self.assertEqual(p.byte(0x7EFFFF), 0xAB if change else old or 1)
            self.assertEqual((p.d, p.db, p.m, p.ix, p.s), (0, 6, 8, 8, 0x1FF))

    def test_82b4_header_mismatch_adds_thirty_before_command_pair(self):
        for mismatch in (False, True):
            p = self.probe()
            for i, v in enumerate(read(self.image, 0x00FFC0, 32)):
                p.put(0x7EFFA0 + i, v ^ int(mismatch and i == 0))
            p.put(0x7EFFCA, 0x42)
            p.put(0x9D3, 0x1E)
            events = []
            hooks = {0x816B: lambda c: events.append((c.pc, c.a & 255, c.byte(0x9D3))),
                     0x815F: lambda c: events.append(("yield", c.word(0x9C0))),
                     0x8465: lambda c: events.append(("select", c.a & 255))}
            p.run(0x828E, stop={0x82DA}, hooks=hooks)
            mode = read(self.image, 0x06F203, 1)[0] if mismatch else 0x42
            self.assertEqual(events, ([(0x82B9, 30, 0x1E)] if mismatch else []) +
                             [("yield", mode), ("select", 0x11), (0x82D2, 30, 2)])
            self.assertEqual((p.word(0x9A2), p.byte(0xB4), p.byte(0xCA)), (0xFFFE, 15, 0xBF))

    def test_82cd_waits_and_skip_boundaries(self):
        # Simulate one input rising at a specific request. The real skip test runs only after selected waits.
        for trigger, ramp, copies, tail, depth in ((0, 31, 6, True, 0), (1, 1, 0, False, 0), (32, 31, 0, False, 0),
                                                   (33, 31, 1, False, 1), (39, 31, 6, False, 1), (40, 31, 6, True, 0)):
            p = self.probe()
            waits = []

            def delay(cpu):
                waits.append((cpu.pc, cpu.a & 255, cpu.byte(0xCA)))
                if len(waits) == trigger:
                    cpu.put(0xA8, 0x10)

            p.run(0x82CD, stop={0x832B}, hooks={0x816B: delay}, limit=3200)
            expected = [(0x82D2, 30, 0)] + [(0x82ED, 2, 0xBF)] * ramp
            if copies:
                expected += [(0x82FB, 28, 0)] + [(0x831D, v, 0) for v in [5, 2, 4, 2, 5, 1][:copies]]
            if tail:
                expected.append((0x832B, 50, 0))
            self.assertEqual(waits, expected)
            self.assertEqual((p.byte(0x1FAD), p.s, p.byte(0xB4)), (0 if tail else 0x10, 0x1FF - depth, 15))
            if tail:
                self.assertEqual(sum(wait for _, wait, _ in waits), 189)
            self.assertEqual(p.trace.count(0x8363), ramp + copies)

    def cartridge(self):
        p = self.probe()
        p.run(0xCE41, limit=1400)
        p.put(0x7F5E, 0)
        p.put(0xC3, 0xB1)
        return p

    def test_ce5b_boot_register_writes_and_port_two_b_select_the_first_dispatch(self):
        for p1, p2 in ((0, 0), (0x8000, 0x7FF0), (0, 0x8000), (0, 0xFFF0)):
            p = self.probe()
            p.put(0xA8, p1, 2)
            p.put(0xAE, p2, 2)
            for i in range(9):
                p.put(0x1F53 + i, 0xCC)
            text = []
            p.run(0xCE5B, stop={0x13F8B7}, hooks={0x008665: lambda c: text.append(c.a & 255),
                                                  0x008180: lambda c: self.assertEqual(c.a & 255, 1)})
            detail = bool(p2 & 0x8000)
            self.assertEqual((p.byte(0xD0), p.byte(0xDA), text), (2, 1, [0x4B]) if detail else (4, 0, []))
            self.assertEqual((span(p, 0x1F53, 9), p.byte(0xD1), p.byte(0xD6)), (bytes(9), 0, 0))
            self.assertEqual(p.trace.count(0x13F80E), 2)
            setup = {a & 65535: v for a, v in p.writes if 0x067F00 <= a < 0x068000}
            rows = read(self.image, 0x06A2F6, 32)
            self.assertEqual(rows[-2:], b"\xff\xff")
            self.assertEqual(list(setup.items())[:-1], [(int.from_bytes(rows[i:i+2], "little"), rows[i+2])
                                                       for i in range(0, 30, 3)])
            self.assertEqual(list(setup.items())[-1], (0x7F4C, 0))

    def test_f800_index_offsets_and_nested_stack_depth(self):
        for mode, indices in ((2, [0, 1, 2, 3, 4, 5, 6, 7, 0, 8]), (4, [0, 1, 2, 6, 7, 0, 8])):
            targets = (0xF8B7, 0xF8E9, 0xF92F, 0xF96E, 0xF985, 0xF99C, 0xF9EF, 0xFA1F, 0xF89B)
            for i, test in enumerate(indices):
                p = self.probe()
                p.put(0xD0, mode)
                p.put(0xD1, i * 2)
                p.run(0x13F80C, stop={0x130000 + t for t in targets})
                self.assertEqual((p.pc, p.s), (0x130000 + targets[test], 0x1FD if mode == 2 else 0x1FB))

    def test_f89b_failure_or_detailed_status_waits_for_either_rising_word(self):
        for detail, failure, press in ((False, None, 0), (False, 0, 0xAC), (False, 7, 0xAD),
                                       (True, None, 0xB2), (True, 5, 0xB3)):
            p = self.probe()
            p.put(0xD0, 2 if detail else 4)
            p.put(0xD1, 18 if detail else 12)
            p.put(0xDA, int(detail))
            p.put(0x1F5B, 1)  # The ninth cleared byte lies outside the final scan.
            p.put(0xAE, 0x8000, 2)  # A held word alone is insufficient.
            if failure is not None:
                p.put(0x1F53 + failure, 1)
            calls = []

            def wait(cpu):
                calls.append((cpu.pc, cpu.byte(0xD6)))
                if cpu.pc == 0x13F833:
                    cpu.put(press, 0x80)

            p.run(0x13F80C, hooks={0x008665: lambda c: calls.append(c.a & 255), 0x008180: wait})
            self.assertEqual(calls, [(0x13F817, 255), 0x54, (0x13F833, 255)] if press else [(0x13F817, 1)])
            self.assertEqual(p.trace.count(0x13F8AA), 0 if detail else 8)
            self.assertEqual((p.pc, p.s, p.m, p.ix), (0x13F847, 0x1FF, 8, 8))
            self.assertEqual((span(p, 0xD0, 7), p.byte(0xD8), p.byte(0xDA)), (bytes(7), 0, 0))

    def test_ce5b_positive_return_selects_one_count_one_level_fade(self):
        p = self.probe()
        # Isolate dispatch/return by advancing to the terminal short-route substate at the first yield.
        p.run(0xCE5B, stop={0xCE66}, hooks={0x008180: lambda c: c.put(0xD1, 12)})
        self.assertEqual(p.trace.count(0x13F847), 1)
        self.assertEqual((p.x, p.y, p.pc, p.s), (1, 1, 0xCE66, 0x1FF))

    def test_f8b7_check_registers_mark_failures_and_append_status_by_index(self):
        for detail, faults, initial, label, size in ((0, 0, 0, [], 0), (0, 2, 0, [0x4C], 12),
                                                   (1, 0, 0, [0x4C], 6), (1, 0, 1, [0x4C, 0x4C], 12)):
            p = self.probe()
            p.put(0xDA, detail)
            p.put(0x1F53, initial)
            p.put(0xC3, 0xB1)
            p.put(0xA5, 3)
            rows = read(self.image, 0x06A2F6, 30)
            for i in range(0, 30, 3):
                p.put(int.from_bytes(rows[i:i+2], "little"), rows[i+2] ^ int(i // 3 < faults))
            text, waits = [], []
            p.run(0x13F8B7, hooks={0x008665: lambda c: text.append(c.a & 255),
                                   0x008180: lambda c: waits.append(c.a & 255)})
            self.assertEqual((text, waits, p.byte(0x1F53)), (label, [1] * detail, initial + faults))
            self.assertEqual([v for a, v in p.writes if a == 0x064200], [1, 0xB1])
            self.assertEqual((p.byte(0xD1), p.byte(0xC3), p.byte(0xD8)), (2, 0xB1, 0))
            self.assertEqual((p.m, p.ix, p.trace.count(0x13F8C6)), (8, 8, 11))
            self.assertEqual(p.byte(0xA5), 3 + (4 + size if size else 0))
            if size:
                self.assertEqual((p.byte(0x603), p.word(0x604), p.byte(0x606)), (0x80, 0x08F8, size))
                self.assertEqual(span(p, 0x607, size), read(self.image, 0x06A2E0 + (8 if size == 12 else 0), size))

    def test_f8e9_sixteen_triplets_fail_fast_per_byte(self):
        for fault in (None, 0, 1, 2):
            p = self.probe()
            original = p.byte

            def response(addr):
                if 0x067F80 <= addr <= 0x067FAF:
                    actual = dict(p.writes[-3:])[addr]
                    return actual ^ int(fault is not None and addr == 0x067F8C + fault)
                return original(addr)

            p.byte = response
            text = []
            p.run(0x13F8E9, hooks={0x008665: lambda c: text.append(c.a & 255)}, limit=5000)
            requests = [(a, v) for a, v in p.writes if 0x067F80 <= a <= 0x067FAF]
            self.assertEqual(requests, [(0x067F80 + i + b, v) for i in range(0, 15 if fault is not None else 48, 3)
                                        for v in range(0, 1 if i == 12 and fault is not None else 256, 17)
                                        for b in range(3)])
            self.assertEqual((p.byte(0x1F54), text, p.word(0x601)), (0, [], 0) if fault is None else (1, [0x4D], 0x0938))

    def test_f92f_high_address_then_last_two_addresses_of_the_countdown(self):
        for mismatch in (False, True):
            p = self.probe()
            p.put(0x066BFF, 0xFF)
            p.run(0x13F92F, stop={0x13F954})
            self.assertEqual((p.x, p.y, p.m, p.ix, p.writes[-1]), (0xBFF, 16, 8, 16, (0x066BFF, 255)))
            # Resume with X=1 to bound the test to the final 32 writes.
            p.x = 1
            original = p.byte

            def response(addr):
                if addr in (0x066001, 0x066000):
                    target, v = p.writes[-1]
                    self.assertEqual(addr, target)
                    return v ^ int(mismatch and (target, v) == (0x066001, 0x77))
                return original(addr)

            p.byte = response
            p.run(0x13F93C, hooks={0x008665: lambda c: None})
            self.assertEqual([(a, v) for a, v in p.writes if 0x066000 <= a <= 0x066BFF],
                             [(a, v) for a in (0x066001, 0x066000) for v in range(255, -1, -17)])
            self.assertEqual((p.byte(0x1F55), p.byte(0xD1), p.ix, p.m), (int(mismatch), 2, 8, 8))

    def test_f96e_block_sums_and_mirrored_header(self):
        # Return each 2048-byte sum as a fixture. The command and CPU-side verification use native code.
        p = self.cartridge()
        original = p.byte
        sums = [sum(self.image[i:i+2048]) & 65535 for i in range(0, len(self.image), 2048)]

        busy = iter((0x40, 0x40, 0))

        def block_sum(addr):
            if addr == 0x067F5E and p.trace[-1] == 0x13FBAD:
                return next(busy, 0)
            if 0x067F80 <= addr <= 0x067F81:
                index = 16 * original(0x882) + (original(0x881) & 0x7F) // 8
                return sums[index] >> (8 * (addr & 1)) & 255
            return original(addr)

        p.byte = block_sum
        p.run(0x13F96E, limit=125000)
        self.assertEqual(p.trace.count(0x13FBAD), 770)
        self.assertEqual((p.byte(0x1F56), p.byte(0xD1), p.m, p.ix), (0, 2, 8, 8))
        self.assertEqual((p.word(0x885), p.word(0x887)), (sum(sums) & 65535, sum(sums[512:]) & 65535))
        self.assertEqual((p.word(0x885) + p.word(0x887)) & 65535, checksum(self.image, 11))
        self.assertEqual((p.word(0x881), p.byte(0x883), p.byte(0x884), p.byte(0x889)), (0x3080, 0, 0, 0))
        self.assertEqual([v for a, v in p.writes if a == 0x7F48], [0, 1] * 384)
        self.assertEqual([v for a, v in p.writes if a == 0x7F4F], [0x40] * 768)
        self.assertEqual([v for a, v in p.writes if a == 0x7F47], [0] * 768)
        self.assertEqual([v for a, v in p.writes if a == 0x067F42], [i for i in range(48) for _ in range(16)])
        self.assertEqual([v for a, v in p.writes if a == 0x067F41], list(range(0x80, 256, 8)) * 48)
        p.put(0x885, p.word(0x885) + 1, 2)
        p.run(0x13FB59)
        self.assertEqual(p.byte(0x1F56), 1)

    def test_f985_command_displacement_stops_on_first_mismatch(self):
        for fault in (None, 0, 14, 15):
            p = self.cartridge()
            values = iter([i ^ int(i == fault) for i in range(16)])
            original = p.byte
            p.byte = lambda a: next(values) if a == 0x067F80 else original(a)
            p.run(0x13F985, hooks={0x008665: lambda c: None}, limit=1800)
            count = 16 if fault is None else fault + 1
            self.assertEqual([v for a, v in p.writes if a == 0x7F48], [i & 1 for i in range(count)])
            self.assertEqual([v for a, v in p.writes if a == 0x7F4F], list(range(0, count * 4, 4)))
            self.assertEqual((p.byte(0x889), p.byte(0x88A), p.byte(0x88B), p.byte(0x1F57)),
                             (count & 1, 16 if fault is None else fault, 4 * count, int(fault is not None)))

    def test_f99c_signed_squares_use_all_ninety_six_result_bytes(self):
        for fault in (None, 0, 95):
            p = self.cartridge()
            original = p.byte

            def square(addr):
                if 0x067F83 <= addr <= 0x067F88:
                    pattern = original(0)
                    value = int.from_bytes(bytes([pattern]) * 3, "little", signed=True)
                    offset = addr - 0x067F83
                    index = 6 * (pattern // 17) + offset
                    return ((value * value >> (8 * offset)) & 255) ^ int(index == fault)
                return original(addr)

            p.byte = square
            p.run(0x13F99C, hooks={0x008665: lambda c: None}, limit=2300)
            expected = [(0x067F80 + i, v) for v in range(255, -1, -17) for i in range(3)]
            self.assertEqual([(a, v) for a, v in p.writes if 0x067F80 <= a <= 0x067F82], expected)
            self.assertEqual([v for a, v in p.writes if a == 0x7F4F], [0x54] * 16)
            self.assertEqual((p.trace.count(0x13F9C8), p.byte(0x1F58), p.byte(2)), (96, int(fault is not None), 255))

    def test_f9ef_command_5c_compares_a_full_48_byte_span(self):
        for fault in (None, 0, 47):
            p = self.cartridge()
            for i, v in enumerate(read(self.image, 0x06A316, 48)):
                p.put(0x6000 + i, v ^ int(i == fault))
            p.run(0x13F9EF, hooks={0x008665: lambda c: None})
            self.assertEqual([v for a, v in p.writes if a == 0x7F4F], [0x5C])
            self.assertEqual((p.trace.count(0x13FA06), p.byte(0x1F59)), (48, int(fault is not None)))

    def test_fa1f_command_89_short_circuits_on_the_first_changed_byte(self):
        for fault in (None, 0, 1, 2):
            p = self.cartridge()
            p.put(0x7F80, 0x054336 ^ (0 if fault is None else 1 << (8 * fault)), 3)
            p.run(0x13FA1F, hooks={0x008665: lambda c: None})
            self.assertEqual([v for a, v in p.writes if a == 0x7F4F], [0x89])
            self.assertEqual([pc for pc in p.trace if pc in (0x13FA31, 0x13FA38, 0x13FA3F)],
                             [0x13FA31, 0x13FA38, 0x13FA3F][:3 if fault is None else fault + 1])
            self.assertEqual((p.byte(0x1F5A), p.byte(0xD1)), (int(fault is not None), 2))


if __name__ == "__main__":
    unittest.main()
