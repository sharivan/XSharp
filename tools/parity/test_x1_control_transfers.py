"""Bounded USA X1 transfer probes. Tests model CPU state and queue metadata only.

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


TRILOGY = all(os.environ.get("XSHARP_TEST_ROM_" + game) for game in ("X1", "X2", "X3"))


def ignore(cpu):
    """Hook a dependency outside the reviewed contract."""


def values(cpu, addr, count):
    return tuple(cpu.byte(addr + i) for i in range(count))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for the X1 USA cases")
class X1ControlTransfers(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def probe(self, **registers):
        return Probe(self.rom, db=0x86, **registers)

    def test_e9d8_queue_boundary_and_unconditional_worker_wait(self):
        for charges in ((0,), (0x3F,), (0x40, 0x3F), (0xFF, 0x90, 0x40, 0)):
            cpu = self.probe(m=16, ix=16, p=V | C)
            cpu.put(0x1F25, charges[0])
            cpu.put(0xC0, 0x80)
            observations = []

            def resume(probe):
                observations.append((probe.trace[-1], probe.byte(0x1F25), probe.byte(0xC0)))
                if len(observations) < len(charges):
                    probe.put(0x1F25, charges[len(observations)])

            cpu.run(0x80E6C7, hooks={0x808100: resume}, stop=(0x80E6D3,))
            self.assertEqual(observations, [(0x80E9DF, val, 0x80) for val in charges[:-1]]
                             + [(0x80E6CC, charges[-1], 0x80)])
            self.assertEqual((cpu.byte(0xC0), cpu.p), (0x84, M | X | V | Z))
        for charge in range(64):
            cpu = self.probe(a=0xABCD, x=3, y=9, p=V | C)
            cpu.put(0x1F25, charge)
            cpu.run(0x80E9D8)
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.p, cpu.writes),
                             (0xAB00 | charge, 3, 9, M | X | V | N, []))

    def test_e9d8_consumer_requires_a_nonempty_descriptor_queue(self):
        for end in (0, 8, 16):
            cpu = Probe(self.rom, db=0x80)
            cpu.put(0xA3, end)
            cpu.put(0x1F25, 0x40)
            for i in range(0, end, 8):
                cpu.put(0x503 + i, 0x100, 2)
            cpu.run(0x808332, stop=(0x808378,))
            self.assertEqual(cpu.trace.count(0x808366), end // 8)
            self.assertEqual((cpu.byte(0xA3), cpu.byte(0x1F25)), (0, 0 if end else 0x40))
            cpu.db = 0x86
            cpu.run(0x80E9D8, stop=(0x80E9DF,))
            self.assertEqual(cpu.pc, 0x80E9E4 if end else 0x80E9DF)

    def test_e9e5_two_nibbles_and_resampling_start_after_character_wait(self):
        for lo in range(16):
            for hi in range(16):
                cpu = self.probe(x=5, y=3, p=C | V)
                cpu.put(0x0BDE, 0x0F0F | lo << 4 | hi << 12, 2)
                cpu.run(0x80E9E5)
                expect = (lo | hi) << 4
                self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.p, cpu.writes),
                                 (expect, 5, 3, M | X | C | V | (expect & N) | (0 if expect else Z), []))
        for speed, pressed, later, waits, batch in (
            (0, 0x1000, 0, [], 8), (4, 0, 0x1000, [4], 8),
            (4, 0x1000, 0, [1], 3), (4, 0x80, 0x80, [1], 3), (4, 0x0F0F, 0, [4], 3)
        ):
            cpu = self.probe()
            cpu.put(0x6F, speed)
            cpu.put(0x1F33, 3)
            cpu.put(0x1F36, 1)
            cpu.put(0x1F7F, 1)
            cpu.put(0xBDE, pressed, 2)
            seen = []

            def timed(probe):
                seen.append(probe.a & 255)
                probe.put(0xBDE, later, 2)

            cpu.run(0x80E777, stop=(0x80E6FF,), hooks={0x80810C: timed})
            self.assertEqual((seen, cpu.byte(0x1F36)), (waits, batch))

    def test_e9e5_page_wait_blinks_then_dismisses_at_wrapped_address(self):
        cpu = self.probe()
        cpu.put(0x6A, 0x0FDF, 2)
        cpu.put(0x6C, 3, 2)
        seen = []

        def resume(probe):
            seen.append(probe.byte(0x1F3D))
            probe.put(0xB9C, 16 if len(seen) == 1 else 0)
            probe.put(0xBDE, 0x20 if len(seen) == 3 else 0)

        cpu.run(0x80E814, stop=(0x80E6FF,), hooks={0x808100: resume})
        self.assertEqual((seen, cpu.byte(0x1F3D), cpu.byte(0xA4)), ([1, 1, 1], 0, 18))
        for at, val in zip((0x600, 0x606, 0x60C), (0x2025, 0x2000, 0x2000)):
            self.assertEqual((cpu.byte(at), cpu.word(at + 1), cpu.byte(at + 3), cpu.word(at + 4)),
                             (0x80, 0x802, 2, val))

    def test_e9e5_delay_consumes_one_argument_on_both_paths(self):
        for advance in (0, 0x1000):
            for delay in (0, 9):
                cpu = self.probe(y=0xFF)
                cpu.put(0x68, 0x301, 2)
                cpu.put(0x400, delay)
                cpu.put(0x1F33, 3)
                cpu.put(0xBDE, advance, 2)
                timed = []
                cpu.run(0x80E942, stop=(0x80E6FF,), hooks={
                    0x808100: ignore, 0x80810C: lambda p: timed.append(p.a & 255)})
                self.assertEqual(timed, [] if advance else [delay])
                self.assertEqual((cpu.y, cpu.db, cpu.byte(0x1F36), cpu.byte(0x1F3D)), (0, 0x86, 3, 0))
                self.assertEqual((cpu.trace.count(0x80E945), cpu.trace.count(0x80E994)), (1, 1))

    @unittest.skipUnless(TRILOGY, "Set all three XSHARP_TEST_ROM variables")
    def test_e9d8_successor_charge_and_input_addresses(self):
        for game, gate, blocked in (("X2", 0xE9F1, 0xE9F8), ("X3", 0xE965, 0xE96C)):
            cpu = Probe(asm.load_game(game), db=6)
            for charge in (0x3F, 0x40, 0x80):
                cpu.put(0x1F38, charge)
                cpu.run(gate, stop=(blocked,))
                self.assertEqual(cpu.pc, blocked if charge >= 0x40 else gate + 12)
            cpu.put(0xA0E, 0x4F9A, 2)
            cpu.run(gate + 13)
            self.assertEqual(cpu.a, 0xD0)

    def test_ecfb_all_masks_select_the_first_set_bit_or_the_ninth_record(self):
        for mask in range(256):
            cpu = self.probe(a=mask, p=C | V)
            cpu.put(0x10, 0x958, 2)
            cpu.put(0xA4, 0x10)
            cpu.run(0x80ED5C)
            row = 8 - mask.bit_length()
            self.assertEqual((cpu.x, cpu.y, cpu.a, cpu.p, cpu.byte(0)), (16, 6 * row, 32, M | X, row))
            self.assertEqual(values(cpu, 0x610, 4), (0x80, 0x58, 9, 12))
            for i in range(6):
                self.assertEqual(cpu.word(0x614 + 2 * i), 0x2000 | cpu.byte(0x86BCE5 + 6 * row + i))
            self.assertEqual(cpu.writes[-1], (0xA4, 32))

    def test_ecfb_six_publications_with_and_without_cursor_wrap(self):
        for start in (0x10, 0xA0, 0xF0):
            cpu = self.probe()
            cpu.put(0xA4, start)
            masks = (0x40, 0x80, 0x20, 8, 0x05, 0)
            for row, mask in enumerate(masks):
                cpu.put(0x7EFFC0 + row, mask)
            cpu.run(0x80ECFB)
            end = (start + 96) & 255
            self.assertEqual([v for addr, v in cpu.writes if addr == 0xA4],
                             [(start + 16 * i) & 255 for i in range(1, 7)])
            for i, mask in enumerate(masks):
                at = 0x600 + ((start + i * 16) & 255)
                self.assertEqual((cpu.byte(at), cpu.word(at + 1), cpu.byte(at + 3)), (0x80, 0x953 + 32 * i, 12))
                self.assertEqual(cpu.word(at + 4), 0x2000 | cpu.byte(0x86BCE5 + 6 * (8 - mask.bit_length())))
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.d, cpu.db, cpu.m, cpu.ix),
                             (0x900 | end, (end - 16) & 255, 48, 0, 0x86, 8, 8))
            self.assertEqual(bool(cpu.p & C), end == 0)
            self.assertEqual(values(cpu, 0x7EFFC0, 6), masks)

    def test_ecfb_initial_draws_and_wait_order_with_staged_requests_intercepted(self):
        cpu = self.probe()
        seen = []

        def wait(probe):
            seen.append(("wait", probe.byte(0xA4)))
            probe.put(0xA4, 0)

        cpu.run(0x80EA2D, stop=(0x80EA9D,), hooks={
            0x808100: wait, 0x80B301: lambda p: seen.append(("stage", p.y)),
            0x828011: lambda p: seen.append(("palette", p.y))}, limit=3000)
        self.assertEqual(seen, [("wait", 192), ("stage", 0x4E), ("wait", 108), ("stage", 0x50),
                                ("wait", 0), ("palette", 0x132), ("wait", 16)])
        self.assertEqual((cpu.byte(0xA4), cpu.byte(0xA2), cpu.trace.count(0x80ED5C)), (20, 7, 6))
        self.assertEqual((cpu.trace.count(0x80EA4E), cpu.trace.count(0x8089E1)), (10, 13))

    def test_ecfb_both_nibbles_and_counter_wrap_independent_of_commands(self):
        for start, addr, dest, maximum in ((0x80EC37, 0x7EFFC8, 0xAD3, 0x20),
                                           (0x80EC7B, 0x7EFFC9, 0xAF3, 0xA2)):
            for old, edge, new in ((0, 3, maximum), (maximum, 1, 0), (0x1F, 1, 0x20), (10, 0, 10)):
                cpu = self.probe()
                cpu.put(0xAC, edge)
                cpu.put(addr, old)
                cpu.run(start, stop=(0x80EAA6,), hooks={0x808100: ignore})
                self.assertEqual((cpu.byte(addr), cpu.byte(0xA4), cpu.byte(0xBA3)), (new, 8, 0))
                self.assertEqual((cpu.byte(0x600), cpu.word(0x601), cpu.byte(0x603)), (0x80, dest, 4))
                self.assertEqual((cpu.word(0x604), cpu.word(0x606)),
                                 (0x2000 | cpu.byte(0x86EE10 + (new >> 4)), 0x2000 | cpu.byte(0x86EE10 + (new & 15))))

    def test_ecfb_two_command_boundaries_and_second_cooldown(self):
        for action in (0x4000, 0x80):
            cpu = self.probe()
            cpu.put(0xAB, action | 0x100, 2)
            submitted = []
            cpu.run(0x80EC37, stop=(0x80EAA6,), hooks={
                0x8087A2: lambda p: submitted.append(p.a & 255), 0x808100: ignore})
            self.assertEqual((submitted, cpu.byte(0x7EFFC8)), ([0x11], 1))
            for value, command in ((0, 1), (0x17, 1), (0xA2, 0xA2)):
                for delay in (0, 1):
                    cpu = self.probe()
                    cpu.put(0x7EFFC9, value)
                    cpu.put(0x7EFF86, delay)
                    cpu.put(0xAB, action, 2)
                    waits = []
                    cpu.run(0x80EC7B, stop=(0x80EAA6,), hooks={
                        0x808100: lambda p: waits.append((p.byte(0xBA3), p.byte(0xA4)))})
                    self.assertEqual(waits, [(0, 8)] if delay else [(2, 0), (4, 8)])
                    self.assertEqual((cpu.byte(0x7EFFC9), cpu.byte(0x7EFF86)), (value, delay or 60))
                    if not delay:
                        self.assertEqual(values(cpu, 0xB72, 4), (0xF1, 0, command, 0))

    def test_ee49_fresh_hold_wraps_then_repeats_on_visits_42_and_46(self):
        for direction, row, delta in ((4, 9, 1), (8, 0, -1)):
            cpu = self.probe()
            cpu.put(0x7EFF80, row)
            cpu.put(0x7EFF86, 2)
            changes = []
            interrupt = Probe(self.rom, db=0x80)
            interrupt.put(0x4218, direction << 8, 2)
            for visit in range(1, 47):
                interrupt.run(0x8081A1, stop=(0x8081C4,))
                for at in (0xA7, 0xA9, 0xAB):
                    cpu.put(at, interrupt.word(at), 2)
                cpu.run(0x80EAA6, stop=(0x80EB3C, 0x80EB3F), hooks={0x808100: ignore})
                self.assertEqual(cpu.byte(0x7EFF86), max(0, 2 - visit))
                if visit == 1:
                    self.assertNotIn(0x80EE49, cpu.trace)
                else:
                    self.assertIn(0x80EE49, cpu.trace)
                if cpu.pc == 0x80EB3C:
                    changes.append(visit)
                    self.assertEqual(cpu.trace.count(0x8089E1), 2)
                    row = (row + delta) % 10
                    cpu.put(0xA4, 0)
                self.assertEqual(cpu.byte(0x7EFF80), row)
                if visit in (1, 2, 41, 42, 46):
                    expected = {1: (0, 0), 2: (2, 40), 41: (2, 1), 42: (2, 4), 46: (2, 4)}
                    self.assertEqual(values(cpu, 0x7EFF84, 2), expected[visit])
            self.assertEqual(changes, [1, 42, 46])

    def test_ee49_all_direction_pairs_release_stale_zero_and_expiry(self):
        for now in (0, 4, 8, 12):
            for past in (0, 4, 8, 12):
                for phase in (0, 2):
                    for old in (0, 1, 2, 0x81):
                        cpu = self.probe(a=0xA000, y=0x81, p=C | V)
                        cpu.put(0xA8, now | 0xF3)
                        cpu.put(0xAA, past | 0xF3)
                        cpu.put(0x7EFF84, phase)
                        cpu.put(0x7EFF85, old)
                        cpu.run(0x80EE49)
                        row = 0
                        if not phase:
                            new, timer = (2, 40) if now else (0, old)
                        elif not now & past:
                            new, timer = 0, old
                        elif old == 1:
                            new, timer = 2, 4
                            row = 255 if now & 8 else 1
                        else:
                            new, timer = 2, (old - 1) & 255
                        result = timer if new else 0
                        self.assertEqual((cpu.byte(0x7EFF80), cpu.byte(0x7EFF84), cpu.byte(0x7EFF85)),
                                         (row, new, timer))
                        self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.p), (0xA000 | result, phase, 0x81,
                                         M | X | C | V | (result & N) | (0 if result else Z)))

    def test_ee49_edge_priority_redraw_order_and_retained_timer(self):
        for old, edge, new in ((5, 12, 6), (6, 8, 5), (9, 4, 0), (0, 8, 9)):
            for state in (0xF7, 0xF8):
                cpu = self.probe()
                cpu.put(0x7EFF80, old)
                cpu.put(0x7EFFCA, state)
                cpu.put(0x7EFF84, 0x0102, 2)
                cpu.put(0xAC, edge)
                submitted = []
                cpu.run(0x80EAA6, stop=(0x80EB3C,), hooks={
                    0x808100: ignore, 0x8089E1: lambda p: submitted.append(p.a & 255)})

                def normal(index):
                    if index == 6:
                        return 0x40 if state == 0xF7 else 0x42
                    return cpu.byte(0x86BCDB + index)

                self.assertEqual(submitted, [normal(old), normal(new) + 1])
                self.assertEqual((cpu.byte(0x7EFF80), cpu.word(0x7EFF84)), (new, 0x0102))
                self.assertNotIn(0x80EE49, cpu.trace)

    def test_ee49_row_six_toggles_after_first_wait_and_exit_restores_status(self):
        for state, new in ((0xF7, 0xF8), (0xF8, 0xF7)):
            cpu = self.probe()
            cpu.put(0x7EFF80, 6)
            cpu.put(0x7EFFCA, state)
            cpu.put(0xAC, 3)
            waits = []
            cpu.run(0x80EB3F, stop=(0x80EAA6,), hooks={
                0x808100: lambda p: waits.append((p.byte(0x7EFFCA), p.byte(0xBA3)))})
            self.assertEqual(waits, [(state, 2), (new, 4)])
            self.assertEqual((cpu.byte(0xB72), cpu.byte(0xB74)), (0xF0, new))
        cpu = self.probe(d=0x500, p=C | V)
        cpu.run(0x80EA1D, stop=(0x80EA27,))
        self.assertEqual((cpu.d, cpu.s), (0, 0x1FC))
        cpu.put(0x7EFF80, 9)
        cpu.put(0xAB, 0x80)
        cpu.run(0x80EB3F, stop=(0x808995,))
        self.assertEqual((cpu.d, cpu.s, cpu.p), (0x500, 0x1FF, M | X | C | V))
        self.assertEqual(values(cpu, 0xB72, 4), (0xF6, 4, 0xF1, 0))

    @unittest.skipUnless(TRILOGY, "Set all three XSHARP_TEST_ROM variables")
    def test_ecfb_ee49_successor_packet_and_repeat_contracts(self):
        for game, rows, table, repeat in (("X2", 0xEC69, 0x06B43E, 0xED33),
                                          ("X3", 0xEBE0, 0x06B66A, 0xECAA)):
            cpu = Probe(asm.load_game(game), db=6)
            masks = (0x81, 0x40, 0x20, 5, 1, 0)
            for row, mask in enumerate(masks):
                cpu.put(0x7EFFC0 + row, mask)
            cpu.run(rows)
            self.assertEqual(cpu.byte(0xA5), 96)
            for i, mask in enumerate(masks):
                at = 0x600 + 16 * i
                self.assertEqual((cpu.byte(at), cpu.word(at + 1), cpu.byte(at + 3)), (0x90, 0x933 + 32 * i, 12))
                for col in range(6):
                    self.assertEqual(cpu.word(at + 4 + col * 2),
                                     0x3400 | cpu.byte(table + 6 * (8 - mask.bit_length()) + col))
            cpu.put(0xA9, 12)
            cpu.run(repeat)
            self.assertEqual(values(cpu, 0x7EFF84, 2), (2, 40))
            cpu.put(0xAB, 4)
            for _ in range(40):
                cpu.run(repeat)
            self.assertEqual((cpu.byte(0x7EFF80), cpu.byte(0x7EFF85)), (255, 4))

    def test_9c85_all_shifts_saturate_separately_in_descending_word_order(self):
        cpu = self.probe(d=0xBA8, y=23, p=C | V)
        colors = [(i & 31) | ((7 * i) & 31) << 5 | ((31 - i) & 31) << 10 | ((i & 32) << 10)
                  for i in range(256)]
        for i, word in enumerate(colors):
            cpu.put(0x300 + 2 * i, word, 2)
        cpu.put(0x2FF, 0x3E)
        cpu.put(0x500, 0x7A)
        cpu.run(0x819C85, limit=8000)
        for i, word in enumerate(colors):
            expected = sum(min(((word >> shift) & 31) + 1, 31) << shift for shift in (0, 5, 10))
            self.assertEqual(cpu.word(0x300 + 2 * i), expected)
        self.assertEqual((cpu.byte(0x2FF), cpu.byte(0x500)), (0x3E, 0x7A))
        self.assertEqual([addr & 0xFFFF for addr, _ in cpu.writes if 0x300 <= (addr & 0xFFFF) < 0x500],
                         [at + byte for at in range(0x4FE, 0x2FF, -2) for byte in (0, 1)])
        self.assertEqual((cpu.a, cpu.p, cpu.x, cpu.y, cpu.d, cpu.db), (0x7C21, M | X | C, 0xFE, 23, 0xBA8, 0x86))
        self.assertEqual((cpu.word(0), cpu.word(2), cpu.writes[-1]), (0x7C00, 0x7C21, (0x8600A1, 1)))

    def test_9c85_byte_wrap_suppresses_optional_palette_request(self):
        for old in (0, 0x7F, 0xFF):
            cpu = self.probe(d=0xBA8, p=V)
            for i in range(256):
                cpu.put(0x300 + i * 2, 0xFFFF, 2)
            cpu.put(0xA1, old)
            cpu.run(0x819C85, limit=8000)
            self.assertEqual((cpu.a, cpu.byte(0xA1)), (0x7FFF, (old + 1) & 255))
            self.assertEqual(cpu.p, M | X | C | V | {0: 0, 0x7F: N, 0xFF: Z}[old])
            cpu.d, cpu.db = 0, 0x80
            cpu.run(0x8081E3, stop=(0x808226,))
            self.assertEqual([v for addr, v in cpu.writes if addr == 0x804301],
                             [4] if old == 255 else [4, 0x22])
            self.assertEqual(cpu.byte(0xA1), 0)
            if old != 255:
                self.assertEqual(cpu.writes[-4:], [(0x804305, 0), (0x804306, 2), (0x80420B, 1), (0xA1, 0)])

    def test_9c85_initial_delay_and_all_160_long_interval_visits(self):
        player = 0xBA8
        cpu = self.probe(d=player)
        cpu.put(player + 3, 4)
        cpu.run(0x818AC2, stop=(0x818ACA,))
        steps, bursts = [], []

        def record_burst(probe):
            bursts.append(probe.byte(player + 0x8B))

        for visit in range(1, 161):
            cpu.run(0x818A45, hooks={0x818AD3: record_burst}, limit=8000)
            if 0x819C85 in cpu.trace:
                steps.append(visit)
            self.assertEqual(cpu.byte(player + 0x8B), 160 - visit)
            self.assertEqual((cpu.word(0x300), cpu.byte(0xA1)), (min(31, len(steps)) * 0x421, len(steps)))
            self.assertEqual(cpu.byte(0x1F0B), int(visit == 160))
        self.assertEqual(steps, list(range(60, 160, 3)))
        self.assertEqual((len(steps), steps[30], steps[-1]), (34, 150, 159))
        self.assertEqual(bursts, [160, 128, 96, 64, 32])
        cpu.run(0x818A45)
        self.assertEqual((cpu.pc, cpu.writes), (0x818B30, []))

    def test_9e0e_first_free_header_preserves_every_unspecified_byte(self):
        player = 0xBA8
        for slot in (0x1928, 0x1948, 0x1CE8, 0x1D08):
            cpu = self.probe(d=player, y=0xFF, p=C | V)
            for addr in range(0x1928, slot, 32):
                cpu.put(addr + 1, 1)
            for offset in range(2, 32):
                cpu.put(slot + offset, 0xA5)
            cpu.put(player + 0x11, 0xEA)
            cpu.put(player + 5, 0x1234, 2)
            cpu.put(player + 8, 0xFEDC, 2)
            cpu.run(0x819E0E)
            self.assertEqual((cpu.x, cpu.y, cpu.d, cpu.db, cpu.m, cpu.ix), (slot & 255, 255, player, 0x86, 8, 8))
            written = [(addr & 0xFFFF, val) for addr, val in cpu.writes if addr >> 16 == 0x86]
            if slot == 0x1D08:
                self.assertEqual((written, cpu.a, cpu.p), ([], 0x1D01, M | X | C))
                continue
            self.assertEqual(written, [(slot + offset, value) for offset, value in (
                (0, 0xFF), (10, 0x10), (11, 0x11), (17, 0xEA),
                (5, 0x34), (6, 0x12), (8, 0xDC), (9, 0xFE))])
            self.assertEqual((cpu.word(slot), cpu.byte(slot + 2), cpu.byte(slot + 4), cpu.byte(slot + 7)),
                             (255, 0xA5, 0xA5, 0xA5))
            self.assertEqual((cpu.a, cpu.p), (0xFEDC, M | X | N | (C | V if slot == 0x1928 else 0)))

    def test_9e0e_death_setup_to_six_restricted_effect_passes(self):
        player, slot = 0xBA8, 0x1928
        cpu = self.probe(d=player)
        cpu.put(player + 5, 0x80, 2)
        cpu.put(player + 8, 0x99, 2)
        cpu.put(player + 17, 0xFF)
        cpu.put(0x7F82FF, 0x44)
        cpu.put(0x7F83FF, 0xA9)
        cpu.run(0x818A45, hooks={0x819E85: ignore, 0x848F07: ignore})
        self.assertLess(cpu.trace.index(0x819E0E), cpu.trace.index(0x818A83))
        self.assertEqual((cpu.byte(player + 3), cpu.byte(player + 0x8B), cpu.byte(0x1F17)), (2, 30, 1))
        self.assertEqual(values(cpu, 0x86DD65, 4), (0xFF, 0x1D, 2, 0))
        states = []
        for visit in range(1, 7):
            cpu.run(0x80D293, stop=(0x80D2A0,))
            self.assertIn(0x80F4A7, cpu.trace)
            self.assertIn(0x82ED9E, cpu.trace)
            if visit == 1:
                self.assertEqual((cpu.byte(slot + 17), cpu.byte(slot + 22), cpu.byte(slot + 24)), (0x79, 0x1D, 0x44))
                self.assertEqual(cpu.word(slot + 20), 0xB10A)
            states.append((cpu.word(slot), cpu.byte(slot + 19), cpu.byte(slot + 15)))
        self.assertEqual(states, [(0x1FF, 2, 0), (0x1FF, 1, 0), (0x1FF, 2, 0),
                                  (0x1FF, 1, 0), (0x1FF, 2, 0x80), (0, 2, 0)])
        self.assertEqual((cpu.word(slot + 2), cpu.word(slot + 14)), (0, 0))

    def test_9fd7_player_initialization_hold_pause_and_resume(self):
        player = 0xBA8
        cpu = self.probe(d=player)
        cpu.run(0x81819E, stop=(0x8181BB,))
        self.assertEqual(cpu.byte(player + 0x78), 4)
        elapsed, injected = 0, []
        for selected, held, owners, level in (
                (8, 64, 0, 0), (8, 0, 0, 0), (2, 64, 0, 0), (8, 64, 1, 0), (8, 64, 0, 1),
                (8, 64, 0, 2), (8, 64, 0, 3), (8, 64, 0, 0), (8, 64, 0, 4), (8, 64, 0, 2)):
            for offset, value in ((0x33, selected), (0x37, held), (0x7D, owners), (0x5B, level), (0x3B, 0x82)):
                cpu.put(player + offset, value)
            before = cpu.byte(player + 0x78)
            cpu.run(0x819FD7)
            if 0x819FED in cpu.trace:
                elapsed += 1
            else:
                self.assertEqual((cpu.byte(player + 0x78), cpu.writes), (before, []))
            if cpu.byte(player + 0x3B) & 64:
                injected.append(elapsed)
                self.assertEqual((cpu.byte(player + 0x3B), cpu.byte(player + 0x78)), (0xC2, 2))
        self.assertEqual((elapsed, injected), (6, [4, 6]))

    def test_9fd7_edge_or_precedes_ownership_cap_and_energy_spend(self):
        player = 0xBA8
        for cap, held_back, edge, level in ((0, 0, 0, 0), (1, 0, 0x40, 0), (1, 1, 0, 2)):
            cpu = self.probe(d=player)
            for offset, value in ((0x33, 8), (0x37, 64), (0x78, 1), (0x67, cap),
                                  (0x3D, held_back), (0x3B, edge), (0x5B, level)):
                cpu.put(player + offset, value)
            cpu.put(0x1F8D, 0xDC00, 2)
            cpu.run(0x819FD7)
            self.assertEqual((cpu.a, cpu.p), (64, M | X | V | (0 if edge else Z) | (C if level else 0)))
            self.assertEqual((cpu.byte(player + 0x3B), cpu.byte(player + 0x78)), (64, 2))
            cpu.run(0x818327, stop=(0x818339,))
            self.assertEqual(cpu.byte(0x1F0D), 0x0B if cap else 0)
            self.assertEqual(cpu.word(0x1F8D), 0xDBF0 if cap else 0xDC00)
            self.assertEqual((cpu.byte(0x1228), cpu.byte(player + 0x35)), (cap - held_back,) * 2)

    def test_9fd7_temporary_column_eight_uses_the_same_absolute_byte(self):
        for marker in (8, 9, 11):
            cpu = self.probe(d=0xE68)
            cpu.put(0xC20, 1)
            cpu.put(0x1F0D, marker)
            cpu.run(0x849DC8, stop=(0x849DE3,))
            self.assertEqual(cpu.byte(0xC20), int(marker != 9))
            self.assertEqual(cpu.byte(0x1232), marker - 1)
        cpu = self.probe(d=0xBA8)
        cpu.put(0xBDB, 8)
        cpu.put(0xBDF, 64)
        cpu.run(0x819FD7)
        self.assertEqual((cpu.byte(0xC20), cpu.byte(0xBE3)), (255, 0))

    @unittest.skipUnless(TRILOGY, "Set all three XSHARP_TEST_ROM variables")
    def test_9c85_9e0e_successor_color_step_and_larger_effect_pool(self):
        for game, color, child in (("X2", 0x08C253, 0x08C3C9), ("X3", 0x04B4C0, 0x04B66B)):
            image = asm.load_game(game)
            cpu = Probe(image, db=6, d=0x9D8)
            cpu.put(0x300, 0xFC1F, 2)
            cpu.put(0x4FE, 0x83E0, 2)
            cpu.run(color, limit=8000)
            self.assertEqual((cpu.byte(0xA1), cpu.word(0x300), cpu.word(0x4FE)), (1, 0x7C3F, 0x7E1))
            for slot in range(0x1818, 0x1CF8, 32):
                cpu.put(slot + 1, 1)
            cpu.put(cpu.d + 5, 0xFEDC, 2)
            cpu.run(child)
            self.assertEqual((cpu.word(0x1CF8), cpu.word(0x1D02), cpu.word(0x1CFD)), (255, 0x1110, 0xFEDC))
            cpu.run(child)
            self.assertEqual((cpu.a & 255, cpu.x, cpu.byte(0x1D18)), (1, 0x18, 0))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2")
    def test_9fd7_x2_uses_offset_four(self):
        cpu = Probe(asm.load_game("X2"), db=6, d=0x9D8)
        cpu.put(cpu.d + 0x78, 1)
        cpu.put(cpu.d + 0x37, 0x40)
        for selected in (8, 4):
            cpu.put(cpu.d + 0x33, selected)
            cpu.run(0x08C452)
            self.assertEqual((cpu.byte(cpu.d + 0x78), cpu.byte(cpu.d + 0x3B)), (1, 0) if selected == 8 else (2, 64))

    def cutter(self):
        cpu = self.probe(d=0x1228)
        self.assertEqual(values(cpu, 0x86BF68, 4), (0, 0, 7, 7))
        self.make_candidate(cpu, cpu.d, 13)
        return cpu

    @staticmethod
    def make_candidate(cpu, slot, kind, dx=0, dy=0, header=1):
        cpu.put(slot, header, 2)
        cpu.put(slot + 10, kind)
        cpu.put(slot + 5, 0x100 + dx, 2)
        cpu.put(slot + 8, 0x80 + dy, 2)
        cpu.put(slot + 32, 0xBF68, 2)

    def test_8538_empty_probe_and_all_sixteen_addresses(self):
        cpu = self.cutter()
        cpu.run(0x828538)
        self.assertEqual((cpu.y, cpu.byte(cpu.d + 0x3A), cpu.p & C), (0, 0, C))
        self.assertNotIn(0x828551, cpu.trace)
        for i in range(16):
            self.make_candidate(cpu, 0x1628 + i * 48, i)
        cpu.run(0x828538)
        self.assertEqual([cpu.word(0x7FB700 + i * 2) for i in range(5)],
                         [0x1628 + i * 48 for i in (1, 2, 4, 5, 11)])
        self.assertEqual(cpu.word(cpu.d + 12), 0x1628 + 11 * 48)
        cpu = self.cutter()
        for i in range(16):
            self.make_candidate(cpu, 0x1628 + i * 48, 4, dx=15)
        cpu.run(0x828538, limit=2500)
        self.assertEqual((cpu.trace.count(0x828551), cpu.trace.count(0x849C0E)), (32, 16))
        self.assertEqual((cpu.y, cpu.p & C, cpu.byte(cpu.d + 0x3A)), (0xFE, 0, 0))
        self.assertEqual([cpu.word(0x7FB700 + i * 2) for i in range(16)],
                         [0x1628 + i * 48 for i in range(16)])

    def test_8538_closed_overlap_reverse_priority_and_snapshot_tail(self):
        for dx, dy, hit in ((14, -14, True), (-14, 14, True), (-15, 0, False), (0, 15, False)):
            cpu = self.cutter()
            cpu.put(30, 0xCAFE, 2)
            self.make_candidate(cpu, 0x1628, 4)
            self.make_candidate(cpu, 0x1658, 1, dx, dy)
            self.make_candidate(cpu, 0x1688, 11, 20)
            self.make_candidate(cpu, 0x16B8, 2)
            cpu.put(0x16B8 + 32, 0, 2)
            cpu.run(0x828538)
            target = 0x1658 if hit else 0x1628
            self.assertEqual(cpu.word(cpu.d + 12), target)
            self.assertEqual((cpu.p & C, cpu.db, cpu.m, cpu.ix, cpu.y), (C, 0x86, 8, 8, 2 if hit else 0))
            self.assertEqual(cpu.trace.count(0x849C0E), 3 if hit else 4)
            self.assertEqual((cpu.byte(target + 40), cpu.byte(cpu.d + 18), cpu.byte(cpu.d + 58)), (1, 2, 1))
            self.assertEqual((cpu.word(0x7FB71E), cpu.word(0x7FB704)), (0xCAFE, 0x1688))
            if hit:
                self.assertEqual(cpu.word(target + 5), 0x100 + dx)

    def test_8538_word_header_then_byte_activity_and_release_order(self):
        slot = 0x1628
        for header in (1, 0x100):
            cpu = self.cutter()
            self.make_candidate(cpu, slot, 4, dx=8, header=header)
            cpu.put(slot + 4, 0xB1)
            cpu.put(slot + 7, 0xD2)
            cpu.put(slot + 0x28, 0xC8FF, 2)
            cpu.run(0x828538)
            self.assertEqual((cpu.word(slot + 0x28), cpu.word(slot + 5)), (0xC800, 0x108))
            cpu.put(cpu.d + 5, 0x5678, 2)
            cpu.put(cpu.d + 8, 0x1234, 2)
            cpu.run(0x828538)
            self.assertNotIn(0x84AC63, cpu.trace)
            self.assertEqual(values(cpu, slot + 4, 6), (0xB1, 0x78, 0x56, 0xD2, 0x34, 0x12))
            self.assertEqual((cpu.byte(cpu.d + 58), cpu.byte(cpu.d + 18), cpu.word(cpu.d + 12)),
                             (header & 255, 2, slot))
            if header == 0x100:
                self.assertEqual(cpu.writes[-1], (cpu.d + 58, 0))

    def test_8538_two_blades_can_attach_and_either_can_clear_the_byte(self):
        slot = 0x1628
        for teardown in (0x8284E0, 0x82843F, 0x80CE97):
            cpu = self.cutter()
            self.make_candidate(cpu, slot, 4)
            cpu.put(0xBDD, 2)
            cpu.run(0x828538)
            cpu.d = 0x1268
            self.make_candidate(cpu, cpu.d, 13)
            cpu.run(0x828538)
            self.assertEqual((cpu.word(0x1234), cpu.word(0x1274), cpu.byte(slot + 40)), (slot, slot, 2))
            cpu.d = slot
            cpu.run(0x81E0F9)
            self.assertNotIn(0x81E102, cpu.trace)
            cpu.put(slot + 38, 0x102, 2)
            cpu.run(0x81E44C, stop=(0x81E46B,))
            self.assertEqual(cpu.word(slot + 38), 0x102)
            cpu.d = 0 if teardown == 0x80CE97 else 0x1268
            cpu.run(teardown)
            self.assertEqual((cpu.byte(slot + 40), cpu.byte(0x1228 + 58)), (0, 1))
            self.assertEqual(cpu.byte(0xBDD), 2 if not cpu.d else 1)

    def test_bca9_two_masks_and_three_draws_before_a_full_pool(self):
        actor = 0xE68
        for start, mask in ((0x82BAC3, 3), (0x82BB24, 7), (0x82BB4A, 7)):
            for frame in (0, 1, 4, 8):
                cpu = self.probe(d=actor)
                cpu.put(0xB9C, frame)
                cpu.put(0xBA6, 0xBE35, 2)
                cpu.put(actor + 5, 128, 2)
                cpu.put(actor + 8, 128, 2)
                cpu.put(actor + 28, 0xFB10, 2)
                cpu.put(actor + 30, 0x20)
                for slot in range(0x1928, 0x1D08, 32):
                    cpu.put(slot, 1)
                seen = []

                def terrain(probe):
                    seen.append((probe.word(actor + 8), probe.word(actor + 28)))
                    probe.put(actor + 43, 4)

                cpu.run(start, stop=(start + 5,), hooks={0x8491BE: terrain, 0x84AB77: ignore})
                self.assertEqual(seen, [(133, 0xFB00)])
                self.assertEqual((cpu.a & 255, cpu.p & Z), (4, 0))
                self.assertLess(cpu.trace.index(0x82BCA9), cpu.trace.index(0x82BBBC))
                self.assertLess(cpu.trace.index(0x82BD45), cpu.trace.index(0x82BCCD))
                if frame & mask:
                    self.assertNotIn(0x849086, cpu.trace)
                    self.assertEqual((cpu.word(0xBA6), cpu.word(4), cpu.word(6), cpu.byte(0xBA3)),
                                     (0xBE35, 63, 31, 0))
                else:
                    self.assertEqual((cpu.trace.count(0x849086), cpu.trace.count(0x8282D8)), (3, 31))
                    self.assertLess(cpu.trace.index(0x8088A2), cpu.trace.index(0x84A462))
                    self.assertEqual((cpu.word(0xBA6), cpu.word(4), cpu.word(6), cpu.byte(0xB72)),
                                     (0x0D2B, 0x508, 11, 0x96))

    def test_bca9_mask_limits_wrap_and_pre_motion_coordinates(self):
        for random, x, y in ((0, 0xFFE1, 0xFFF2), (0xFFFF, 32, 17)):
            cpu = self.probe(d=0xE68, a=7, p=C | V)
            cpu.put(cpu.d + 5, 1, 2)
            cpu.put(cpu.d + 8, 2, 2)
            cpu.put(9, 0xA4)
            cpu.run(0x82BCA9, hooks={0x849086: lambda p: setattr(p, "a", random), 0x84A462: ignore})
            self.assertEqual((cpu.word(0), cpu.word(2), cpu.word(4), cpu.word(8)), (x, y, 0x0508, 0xA407))
            self.assertEqual((cpu.a, cpu.p, cpu.d, cpu.db), (0x508, M | X | C | V, 0xE68, 0x86))

    def wreck(self, dx, dy, contact=4, speed=0xFFFF, hp=0x20, armor=0):
        cpu = self.probe(d=0xE68)
        for addr, value in ((cpu.d + 5, 200), (cpu.d + 8, 200), (0xBAD, 200 + dx), (0xBB0, 200 + dy),
                            (0xBD3, contact), (cpu.d + 32, 0xCCC2), (0xBC8, 0xA552), (cpu.d + 28, speed)):
            cpu.put(addr, value, 2)
        cpu.put(0xBCF, hp)
        cpu.put(0x1F99, armor)
        cpu.run(0x82BCCD)
        self.assertEqual((cpu.word(cpu.d + 32), cpu.m, cpu.ix, cpu.d), (0xCCC2, 8, 8, 0xE68))
        return cpu

    def test_bccd_restores_hitbox_on_both_inclusive_boundary_paths(self):
        for dx, dy, hit in ((46, 33, True), (-46, -11, True), (47, 0, False), (-47, 0, False),
                            (0, -12, False), (0, 34, False)):
            cpu = self.wreck(dx, dy)
            self.assertEqual(values(cpu, 0x86CC2C, 4), (0, 10, 40, 8))
            self.assertEqual(values(cpu, 0x86A552, 4), (0, 0xFF, 6, 14))
            self.assertEqual([v for addr, v in cpu.writes if addr == cpu.d + 32], [0x2C, 0xC2])
            self.assertEqual(cpu.byte(0xBCF), 0x81 if hit else 0x20)
        for contact, speed in ((0, 0xFFFF), (0x0201, 0xFE00), (4, 0), (0x400, 1)):
            cpu = self.wreck(0, 0, contact, speed)
            self.assertNotIn(0x849C0E, cpu.trace)
            self.assertEqual(cpu.writes, [])

    def test_bccd_armor_rounds_up_and_hp_zero_never_resubmits_damage(self):
        for damage, armor in ((31, 0), (16, 4)):
            for hp in (0, 1, damage, damage + 1, 127):
                cpu = self.wreck(0, 0, contact=0x400, hp=0x80 | hp, armor=armor)
                self.assertEqual(cpu.byte(0xBCF), 0x80 | max(0, hp - damage))
                self.assertEqual(cpu.byte(0xBAA), 0 if not hp else 0x0C if hp <= damage else 0x0E)
                self.assertEqual(cpu.byte(0xBCE), 31 if hp else 0)
                self.assertEqual(cpu.trace.count(0x849F2A), int(hp > 0))

    def test_c4e5_row_one_bucket_edges_and_position_before_each_roll(self):
        for draws in ((0, 157, 158, 189, 190, 221), (222, 237, 238, 253, 157, 254), (0, 0, 0, 0, 0, 255)):
            cpu = self.probe(d=0xE68, p=C | N | V)
            cpu.put(cpu.d + 4, 0x73)
            cpu.put(cpu.d + 5, 0xFFF8, 2)
            cpu.put(cpu.d + 8, 211, 2)
            seen = []

            def draw(probe):
                probe.a = draws[len(seen)]
                seen.append(probe.word(probe.d + 5))

            cpu.run(0x82C4E5, stop=(0x84A413,), hooks={0x849086: draw}, limit=1800)
            self.assertEqual(seen, [0xFFFA, 0xFFFC, 0xFFFE, 0, 2, 4])
            self.assertEqual(cpu.byte(cpu.d + 4), 0x73)
            self.assertEqual(values(cpu, 0x86BBA7, 6), (158, 32, 32, 16, 16, 2))
            slot = 0x1628
            for sample, pos in zip(draws, seen):
                if sample < 158:
                    continue
                kind = (0x202 if sample < 190 else 2 if sample < 222 else
                        0x101 if sample < 238 else 1 if sample < 254 else 4)
                self.assertEqual((cpu.word(slot), cpu.word(slot + 10), cpu.word(slot + 5), cpu.word(slot + 8)),
                                 (1, kind, pos, 211))
                slot += 48
            if draws[-1] >= 254:
                # The life constructor already wrote both coordinates.
                # Stop before the subsequent bank comparison.
                self.assertEqual(cpu.pc, 0x84A413)
            else:
                self.assertEqual((cpu.pc, cpu.x, cpu.p), (0x82C4FF, 0, M | X | C | N | V))

    def test_c4e5_six_draws_even_with_no_free_item_headers(self):
        cpu = self.probe(d=0xE68)
        for slot in range(0x1628, 0x1928, 48):
            cpu.put(slot + 1, 1)
        cpu.run(0x82C4E5, hooks={0x849086: lambda p: setattr(p, "a", 222)}, limit=2000)
        self.assertEqual(cpu.trace.count(0x8282B9), 6)
        self.assertEqual(cpu.word(cpu.d + 5), 12)
        self.assertFalse(any(0x1628 <= (addr & 0xFFFF) < 0x1928 for addr, _ in cpu.writes))

    def segment(self, dx=0, dy=0, moved_x=0, moved_y=0, speed=0, action=0):
        cpu = self.probe(d=0xE68)
        for addr, value in ((cpu.d + 5, 500), (cpu.d + 8, 500), (cpu.d + 34, 500), (cpu.d + 36, 500),
                            (cpu.d + 12, 0xEA8), (0xEA8 + 0x34, 84), (0x7FD204, 504), (0x7FD206, 503),
                            (0xBC8, 0xA552), (0xBAD, 500 + dx), (0xBCA, 500 + dx - moved_x),
                            (0xBB0, 500 + dy), (0xBCC, 500 + dy - moved_y), (0xBC4, speed)):
            cpu.put(addr, value, 2)
        for addr, value in ((cpu.d, 1), (cpu.d + 10, 0x24), (cpu.d + 22, 0x30), (cpu.d + 55, 3),
                            (0xEA8 + 39, 10), (0xBD7, action), (0xBCF, 8), (0xB9C, 1)):
            cpu.put(addr, value)
        return cpu

    def test_c4e5_first_and_second_retirement_leave_different_integer_positions(self):
        for phase, kind, expected in ((2, 0x25, 504), (2, 0x24, 504), (6, 0x25, 512), (6, 0x24, 500)):
            cpu = self.segment()
            cpu.put(cpu.d + 2, phase)
            cpu.put(cpu.d + 10, kind)
            cpu.put(cpu.d + 43, 4)
            cpu.put(cpu.d + 54, 3)
            cpu.run(0x82C402, hooks={0x849086: lambda p: setattr(p, "a", 0),
                                     0x8491BE: ignore, 0x84A4AB: ignore, 0x828174: ignore})
            self.assertEqual(cpu.trace.count(0x82C4E5), int(kind == 0x25))
            self.assertEqual(cpu.trace.count(0x82C6B9), int(phase == 2))
            self.assertEqual((cpu.word(cpu.d), cpu.word(cpu.d + 5), cpu.byte(cpu.d + 55)), (0, expected, 2))

    def test_c533_every_post_side_support_sample_and_extra_reach(self):
        indexes = set()
        for dx in range(-16, 16):
            for action in (0, 8):
                cpu = self.segment(dx=dx, dy=-16, action=action)
                cpu.put(0xBD5, 0xA5)
                cpu.put(cpu.d + 45, 0x5A)
                cpu.run(0x82C533)
                if not -15 <= dx <= 14:
                    self.assertNotIn(0x82C609, cpu.trace)
                    self.assertEqual(cpu.word(0xBB0), 484)
                    continue
                self.assertIn(0x82C609, cpu.trace)
                self.assertEqual(cpu.x, dx + 16)
                indexes.add(cpu.x)
                offset = cpu.byte(0x86CCD0 + cpu.x) - 256
                self.assertEqual(cpu.word(0xBB0), 500 + offset - 15)
                self.assertEqual((cpu.word(0xBD4), cpu.word(cpu.d + 44)), (0xA504, 0x5A04))
                self.assertEqual((cpu.a, cpu.p & (C | Z)), (4, C | Z))
        self.assertEqual(indexes, set(range(1, 31)))
        for action, dy, supported in ((0, -36, True), (0, -37, False), (8, -32, True), (8, -33, False)):
            cpu = self.segment(dy=dy, action=action)
            cpu.run(0x82C533)
            self.assertEqual(cpu.byte(cpu.d + 44), 4 if supported else 0)

    def test_c533_direction_priority_fallback_and_lower_face(self):
        for dx, moved_x, expected in ((0, 0, -1), (0, -1, 1), (-26, -1, -1), (26, 1, 1),
                                      (-27, -1, 0), (27, 1, 0), (6, 1, -1), (7, 1, 1)):
            cpu = self.segment(dx=dx, dy=5, moved_x=moved_x)
            cpu.run(0x82C533)
            self.assertEqual((cpu.word(0xBAD), cpu.byte(0xBD4)), (500 + dx + expected, {-1: 1, 0: 0, 1: 2}[expected]))
        for dy, moved, speed, adjusted in ((18, -1, 0, True), (17, -1, 0, False), (18, 0, 1, True),
                                           (18, 0, -1, False), (18, 0, 0, False), (18, 1, 1, False)):
            cpu = self.segment(dy=dy, moved_y=moved, speed=speed)
            cpu.run(0x82C533)
            self.assertEqual((cpu.word(0xBB0), cpu.byte(0xBD4)), (516, 9) if adjusted else (500 + dy, 1))
            self.assertEqual(cpu.byte(cpu.d + 44), 0)

    def test_c533_old_position_contact_precedes_history_and_transport(self):
        for hp, dy, mask, x, y in ((8, -5, 5, 503, 472), (8, 5, 1, 499, 505), (0x80, -5, 0, 500, 495)):
            cpu = self.segment(dy=dy)
            cpu.put(0xBCF, hp)
            cpu.put(cpu.d + 44, 0xFE)
            cpu.run(0x82C3B7, stop=(0x82C3FA,))
            self.assertLess(cpu.trace.index(0x82C533), cpu.trace.index(0x82C6B9))
            self.assertEqual((cpu.word(cpu.d + 5), cpu.word(cpu.d + 8), cpu.word(cpu.d + 32)), (504, 503, 0xCCC2))
            self.assertEqual(cpu.trace.count(0x82C70E), int(bool(mask & 4)))
            self.assertEqual((cpu.word(0xBAD), cpu.word(0xBB0), cpu.byte(0xBD4)), (x, y, mask))

    def spider(self, state=4, phase=8, y=256, timer=48):
        cpu = self.probe(d=0xE68)
        cpu.put(cpu.d, 1)
        cpu.put(cpu.d + 1, state)
        cpu.put(cpu.d + 2, phase)
        cpu.put(cpu.d + 5, 128, 2)
        cpu.put(cpu.d + 8, y, 2)
        cpu.put(cpu.d + 10, 0x63)
        cpu.put(cpu.d + 18, 4)
        cpu.put(cpu.d + 22, 0x9F)
        cpu.put(cpu.d + 28, 0xFD80, 2)
        cpu.put(cpu.d + 53, timer)
        cpu.run(0x848F07)
        return cpu

    def test_de86_setup_delay_hp_gate_and_sixteen_entry_moves(self):
        for stage, handled in ((8, True), (9, False)):
            cpu = self.spider(state=0, phase=0)
            cpu.put(0x1F7A, stage)
            cpu.put(0x1F86 + 2 * stage, 0x40)
            cpu.run(0x82DB76)
            self.assertEqual(cpu.byte(0x1F23), int(handled))
            self.assertEqual(cpu.word(cpu.d), int(not handled))
        cpu = self.spider(state=0, phase=0, y=224)
        cpu.put(cpu.d + 22, 0)
        for visit in range(60):
            cpu.run(0x82DB76)
            self.assertEqual(cpu.byte(cpu.d + 53), 59 - visit)
        self.assertEqual((cpu.byte(cpu.d + 22), cpu.word(cpu.d + 28), cpu.word(cpu.d + 1)), (0x9F, 0xFD80, 2))
        cpu.run(0x82DB76)
        self.assertEqual(cpu.word(0x1F0E), cpu.d)
        for tick in range(66):
            cpu.put(0xB9C, tick)
            cpu.run(0x82DB76)
            hp = min(32, (tick + 1) // 2)
            self.assertEqual(cpu.byte(cpu.d + 39), (hp | 0x80) if hp else 0)
            self.assertEqual(cpu.trace.count(0x8088CD), int(tick < 64 and tick % 2 == 1))
        self.assertEqual((cpu.byte(cpu.d + 2), cpu.byte(cpu.d + 53), cpu.word(0xBAA)), (4, 16, 0))
        for visit in range(1, 18):
            cpu.run(0x82DB76)
            for pc in (0x82825D, 0x848EEA, 0x8280B4):
                self.assertEqual(cpu.trace.count(pc), int(visit <= 16))
            self.assertEqual(cpu.word(cpu.d + 8), 224 + 5 * min(16, visit) // 2)
        self.assertEqual((cpu.word(cpu.d + 1), cpu.byte(cpu.d + 53), cpu.word(cpu.d + 20)), (0x0804, 48, 0xE545))

    def test_de86_word_and_byte_arrivals_preserve_different_flags(self):
        for y, moves, flags in ((255, True, N), (256, False, C), (0x8100, True, C | N)):
            cpu = self.spider(y=y)
            cpu.put(cpu.d + 7, 0x80)
            cpu.put(cpu.d + 13, 1)
            cpu.p |= V
            cpu.run(0x82DE1D)
            self.assertEqual(cpu.trace[-2:], [0x848F51, 0x82DE8C])
            self.assertEqual(cpu.trace.count(0x82DE86), 1)
            self.assertEqual(cpu.trace.count(0x82825D), int(moves))
            self.assertEqual((cpu.byte(cpu.d + 7), cpu.word(cpu.d + 8)), (0, y + 3) if moves else (0x80, y))
            self.assertEqual((cpu.byte(cpu.d + 13), cpu.byte(cpu.d + 53)), (1, 48) if moves else (0, 47))
            self.assertEqual((cpu.p, cpu.db, cpu.d, cpu.byte(cpu.d + 19)), (M | X | V | flags, 0x86, 0xE68, 3))

    def test_de86_draw_before_countdown_and_launch_skips_tick(self):
        for latch in (0, 1):
            for busy in (0, 1):
                for skip in (0, 1):
                    for roll in range(4):
                        cpu = self.spider()
                        cpu.put(cpu.d + 31, latch)
                        cpu.put(cpu.d + 30, busy)
                        cpu.put(cpu.d + 13, skip)
                        calls = []

                        def draw(probe):
                            calls.append(probe.byte(probe.d + 53))
                            probe.a = roll

                        cpu.run(0x82DB76, hooks={0x849086: draw})
                        eligible = not (latch or busy or skip)
                        launched = eligible and roll == 0
                        self.assertEqual(calls, [48] if eligible else [])
                        self.assertEqual(cpu.trace.count(0x82DE86), int(not launched))
                        self.assertEqual((cpu.word(cpu.d + 2), cpu.byte(cpu.d + 53), cpu.byte(cpu.d + 19)),
                                         (0x0C0A, 32, 4) if launched else (8, 47, 3))
                        self.assertEqual((cpu.word(cpu.d + 28), cpu.byte(cpu.d + 30), cpu.byte(cpu.d + 31)),
                                         (0x0300, 1, 0) if launched else (0xFD80, busy, 1))
                        self.assertEqual(cpu.byte(cpu.d + 13), skip if latch or busy else int(launched))

    def test_de86_expiration_wrap_and_relative_loop(self):
        cpu = self.spider()
        cpu.put(cpu.d + 30, 1)
        for visit in range(1, 49):
            cpu.run(0x82DE1D)
            self.assertEqual(cpu.byte(cpu.d + 53), 48 - visit)
            self.assertEqual(cpu.trace.count(0x82DE86), int(visit < 48))
            self.assertEqual(cpu.word(cpu.d + 20), 0xE545 + 3 * ((visit // 4) % 4))
            self.assertEqual(cpu.byte(cpu.d + 19), 4 - visit % 4)
        self.assertEqual((cpu.byte(cpu.d + 2), cpu.byte(cpu.d + 30), values(cpu, cpu.d + 58, 3)),
                         (2, 0, (128, 8, 128)))
        cpu = self.spider(timer=0)
        cpu.put(cpu.d + 31, 1)
        cpu.run(0x82DE1D)
        self.assertEqual((cpu.byte(cpu.d + 53), cpu.byte(cpu.d + 19), cpu.p & (C | N | Z)), (255, 3, C | N))

    def test_de86_vulnerability_then_retreat_runs_at_equality(self):
        cpu = self.spider(phase=4, y=430)
        cpu.put(cpu.d + 47, 1)
        cpu.run(0x82DB76)
        self.assertEqual((cpu.byte(cpu.d + 2), cpu.word(cpu.d + 8), cpu.byte(cpu.d + 53)), (16, 432, 24))
        self.assertEqual((cpu.word(cpu.d + 20), cpu.word(cpu.d + 28)), (0xE5B1, 0x0300))
        for visit in range(1, 26):
            cpu.put(cpu.d + 63, int(visit == 1))
            cpu.run(0x82DB76)
            self.assertEqual(cpu.byte(cpu.d + 40), 10 if 2 <= visit <= 24 else 0)
            self.assertEqual(cpu.byte(cpu.d + 2), 16 if visit < 25 else 12)
            self.assertEqual(cpu.trace.count(0x848F07), int(visit in (9, 25)))
        self.assertEqual(cpu.byte(cpu.d + 19), 3)
        cpu.put(cpu.d + 8, 224, 2)
        for phase in (12, 0):
            cpu.run(0x82DB76)
            self.assertEqual((cpu.byte(cpu.d + 2), cpu.word(cpu.d + 8)), (phase, 221))
            self.assertIn(0x848EEA, cpu.trace)

    def test_dfc0_zero_player_hp_blocks_entry_and_the_hold_pretests_40(self):
        for player, hp, defeat in ((0x80, 0x80, False), (1, 0x81, False), (0x81, 0x80, True)):
            cpu = self.spider(y=112)
            cpu.put(cpu.d + 39, hp)
            cpu.put(0xBCF, player)
            # Start after the weapon call with Z clear for a hit.
            cpu.p &= ~Z
            cpu.run(0x82DC7C, hooks={0x849B03: ignore})
            self.assertEqual((cpu.byte(0xBD8), cpu.byte(0x1F0C)), (int(defeat),) * 2)
            if not defeat:
                self.assertEqual((cpu.byte(cpu.d + 1), cpu.byte(cpu.d + 63)), (4, 24))
                continue
            self.assertEqual(values(cpu, cpu.d + 1, 3), (6, 0, 0))
            self.assertEqual((cpu.byte(0xBAA), cpu.byte(cpu.d + 53)), (24, 40))
            self.assertEqual((cpu.word(0x1F13), cpu.byte(0x1F17)), (0x101, 1))
            cpu.put(0x1F14, 3)
            cpu.put(0x1F17, 5)
            cpu.put(0xBB9, 0x81)
            for visit in range(1, 42):
                cpu.put(0x1F13, 0)
                cpu.run(0x82DB76)
                self.assertEqual(cpu.trace.count(0x82DFC0), 1)
                self.assertEqual(cpu.trace[-1], 0x828149)
                self.assertEqual((cpu.byte(cpu.d + 53), cpu.byte(cpu.d + 2)),
                                 (40 - visit, 0) if visit <= 40 else (255, 2))
                self.assertEqual((cpu.word(0x1F13), cpu.byte(0x1F17)),
                                 (0x301, 5) if visit <= 40 else (0, 0))
            self.assertEqual((cpu.word(0xB74), cpu.byte(0xBA3), cpu.word(0xBAA)), (0x02F6, 4, 30))
            self.assertEqual((cpu.byte(0xC16), cpu.byte(0xBB9)), (30, 0xB1))

    def test_dfc0_submission_window_and_queue_capacity(self):
        for x, y, inside in ((-33, 0, False), (-32, -16, True), (-32, -17, False),
                             (287, 239, True), (288, 239, False), (287, 240, False)):
            for count in (0, 31, 32):
                cpu = self.spider()
                cpu.put(cpu.d + 5, x, 2)
                cpu.put(cpu.d + 8, y, 2)
                cpu.put(cpu.d + 14, 8)
                cpu.put(0xEA, count)
                cpu.run(0x82DFC0)
                admitted = inside and count < 32
                self.assertEqual(cpu.byte(cpu.d + 14), 0x81 if inside else 0)
                self.assertEqual(cpu.byte(0xEA), count + int(admitted))
                self.assertEqual(cpu.word(0x9E0 + 2 * count), cpu.d if admitted else 0)
                self.assertEqual((cpu.s, cpu.db, cpu.m, cpu.ix), (0x1FF, 0x86, 8, 8))
                self.assertEqual(bool(cpu.p & C), not admitted)

    def test_dfc0_staged_descriptor_clear_and_two_overlapping_shifts(self):
        cpu = self.spider(state=6, phase=4, y=112)
        cpu.put(0x7FCFFF, 0x91)
        cpu.put(0x7FD0E0, 0x92)
        cpu.put(0xCC, 0x7345, 2)
        for j in range(224):
            cpu.put(0x7FD000 + j, 0xEE)
        cpu.run(0x82DB76, limit=2000)
        self.assertEqual(values(cpu, 0xAA1, 7), (1, 0x40, 0x32, 0xD2, 0x0A, 0, 0x7F))
        self.assertEqual(values(cpu, 0xB22, 10), (0xF0, 0, 0xD0, 0xF0, 0x70, 0xD0, 1, 0xE0, 0xD0, 0))
        self.assertEqual(values(cpu, 0xCA, 4), (0x3F, 0, 0x45, 0x73))
        self.assertEqual(values(cpu, 0x7FD000, 224), (0,) * 112 + (0xE1,) + (0,) * 111)
        self.assertEqual((cpu.byte(cpu.d + 2), cpu.byte(cpu.d + 53)), (6, 192))
        for pc in (0x82E212, 0x82E239):
            for j in range(224):
                cpu.put(0x7FD000 + j, j)
            cpu.put(cpu.d + 12, 14)
            cpu.run(pc)
            if pc == 0x82E212:
                expected = (*range(1, 113), 0xEE, *range(112, 223))
            else:
                # MVN has already replaced the first three surviving MVP sources.
                expected = (*range(8, 116), *((0xEE,) * 8), 114, 115, 116, *range(109, 214))
            self.assertEqual(values(cpu, 0x7FD000, 224), expected)
            self.assertEqual((cpu.byte(0x7FCFFF), cpu.byte(0x7FD0E0)), (0x91, 0x92))
            self.assertEqual((cpu.db, cpu.m, cpu.ix, cpu.p & (Z | N)), (0x86, 8, 8, N))

    def test_dfc0_full_defeat_with_both_global_tick_alignments(self):
        for first_tick in (0, 1):
            cpu = self.spider(state=6, phase=0, y=112, timer=40)
            cpu.put(0xBD8, 1)
            cpu.put(0x1F0C, 1)
            # Exhaust every small-effect slot to isolate the attempted scatter.
            for slot in range(0x1928, 0x1D08, 32):
                cpu.put(slot, 1)
            visits = submissions = shakes = scatters = narrow = wide = 0
            while cpu.byte(cpu.d) and visits < 553:
                tick = (visits + first_tick) % 256
                cpu.put(0xB9C, tick)
                cpu.put(0xEA, 0)
                old_phase = cpu.byte(cpu.d + 2)
                old_timer = cpu.byte(cpu.d + 53)
                cpu.run(0x82DB76, limit=2000)
                visits += 1
                self.assertEqual((cpu.db, cpu.s, cpu.d), (0x86, 0x1FF, 0xE68))
                self.assertEqual(cpu.trace.count(0x82DFC0), int(visits <= 41))
                submissions += cpu.trace.count(0x8280B4)
                if old_phase == 2:
                    shakes += cpu.trace.count(0x84A333)
                    scatters += cpu.trace.count(0x8282D3)
                    self.assertLess(cpu.trace.index(0x8280B4), cpu.trace.index(0x84A4C6))
                    self.assertEqual(cpu.trace.count(0x84A333), int(tick % 32 == 0))
                    self.assertEqual(cpu.trace.count(0x849086), 3 if tick % 4 == 0 else 0)
                    self.assertEqual(cpu.byte(cpu.d + 53), old_timer - 1)
                elif old_phase == 6:
                    narrow += cpu.trace.count(0x82E212)
                    wide += cpu.trace.count(0x82E239)
                    self.assertEqual(cpu.trace.count(0x8088CD), int(old_timer == 176))
                    if old_timer == 176:
                        self.assertIn(0x82E239, cpu.trace)
                    self.assertEqual(cpu.byte(0xAA1), int(old_timer > 1))
                    self.assertEqual(cpu.byte(cpu.d + 53), old_timer - 1)
                if visits == 489:
                    self.assertEqual((cpu.byte(cpu.d + 2), cpu.byte(cpu.d + 12)), (8, 31))
                    self.assertEqual(values(cpu, 0xCB, 3), (31, 31, 31))
                if old_phase == 8:
                    self.assertEqual(cpu.trace.count(0x82E085), int(tick % 2 == 0))
                    self.assertEqual(cpu.byte(0x1F23), int(cpu.byte(0xCD) == 0))
                    self.assertEqual(cpu.word(0xBAA), 30)
            self.assertEqual((visits, submissions, narrow, wide), (552 - first_tick, 488, 16, 175))
            self.assertEqual((shakes, scatters), (8, 63 + first_tick))
            self.assertEqual((cpu.word(cpu.d), cpu.word(cpu.d + 2), cpu.word(cpu.d + 14)), (0, 0, 0))
            self.assertEqual((cpu.byte(0x1F10), cpu.byte(0x1F7B), cpu.byte(0x1F23)), (4, 1, 1))
            self.assertEqual((cpu.word(0xBAA), cpu.byte(0xC16), cpu.byte(0xBD8), cpu.byte(0x1F0C)), (0, 0, 0, 0))


if __name__ == "__main__":
    unittest.main()
