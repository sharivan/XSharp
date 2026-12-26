"""X2 USA bank-zero services and two bank-2A dependencies with bounded CPU tests."""
import base64
import json
import os
from pathlib import Path
import sys
import unittest
import zipfile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game, read
from native_probe import C, I, N, V, Z, Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


def ports(cpu, first, last):
    return [(a & 65535, v) for a, v in cpu.writes if first <= a & 65535 <= last and a >> 16 < 0x40]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank00High(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        with zipfile.ZipFile(ROOT / "XSharp.Assets.X2/Menus/equipment.xmenu") as menu:
            manifest = json.loads(menu.read("manifest.json"))
            cls.menu_tables = {name: base64.b64decode(data) for name, data in manifest["Tables"].items()}
            cls.menu_template = menu.read("vram.bin")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def interrupt_copy(self):
        p = self.probe()
        p.run(0x801A, stop={0x8047}, limit=4000)
        self.assertEqual((p.db, p.m, p.ix), (6, 8, 8))
        return p

    def test_d883_stage_eighteen_only_centers_the_low_coordinate_bytes(self):
        for bypass in (0, 255):
            p = self.probe(0xD18)
            p.put(0xD1A, 0x18)
            p.put(0xD1D, 0x1234, 2)
            p.put(0xD20, 0x56AA, 2)
            p.put(0x880, 1)
            p.put(0x8A4, bypass)
            p.put(0x8A5, 255)
            commands = []
            p.run(0x2AD679, stop={0x2AD68F}, hooks={0x00851E: lambda cpu: commands.append(cpu.a & 255)})
            self.assertEqual((p.word(0xD1D), p.word(0xD20), p.byte(0xD51)), (0x1280, 0x5680, 240))
            self.assertEqual((p.byte(0xD1A), p.byte(0x8A4), p.byte(0x8A5)), (0x1A, (bypass + 1) & 255, 0))
            self.assertEqual((commands, 0x2ADD04 in p.trace), ([0x7C], bypass == 255))
            if bypass:
                continue
            for remaining in reversed(range(240)):
                p.run(0x2AD679, stop={0x2AD68F})
                self.assertEqual((p.byte(0xD51), p.byte(0xD1A)), (remaining, 0x1A if remaining else 0x1C))
                self.assertNotIn(0x2ADD04, p.trace)
            p.run(0x2AD679, stop={0x2AD8A2})
            self.assertEqual(p.pc, 0x2AD8A2)

    def test_e671_countdown_and_phase_mask_precede_camera_admission(self):
        for remaining in (0, 1, 2):
            for tick in (0, 1, 2, 3, 4, 7, 255):
                p = self.probe(0xD18)
                p.put(0xD4F, remaining)
                p.put(0xD40, 5)
                p.put(0x9CC, tick)
                p.put(0xD29, 0xEF)
                p.run(0x2AE65A)
                self.assertIn(0x2AE671, p.trace)
                self.assertEqual((p.byte(0xD4F), p.byte(0xD40)), (max(0, remaining - 1), 27 if remaining == 1 else 5))
                self.assertEqual(p.byte(0xD29), 0xE1 if remaining and tick & 2 else 0xEF)
                self.assertEqual((p.byte(0xD26), p.word(0x740), p.byte(0xE9)), (0x81, 0xD18, 1))

    def test_e671_positive_hit_and_defeat_have_different_exits(self):
        for result in (0, N, Z):
            p = self.probe(0xD18)
            p.put(0xD19, 0x060402, 3)
            p.put(0xD1D, 288, 2)
            p.put(0xD26, 0x55)
            p.put(0xD4B, 0xFF)
            for i in range(5):
                p.put(0xC9 + i, 255)
            calls = []

            def hit(cpu):
                cpu.p = (cpu.p & ~(N | Z)) | result

            p.run(0x2AE644, hooks={0x08D79A: hit, 0x00851E: lambda cpu: calls.append(cpu.a & 255)})
            self.assertEqual(calls, [] if result == Z else [0x21])
            self.assertEqual((p.byte(0xD40), p.byte(0xD4F)), (5, 59) if result == 0 else (0, 0))
            self.assertEqual((0x2AE671 in p.trace, p.byte(0xD26)), (False, 0x55) if result == N else (True, 0))
            if result == N:
                self.assertEqual((p.pc, p.byte(0x1F1D), p.byte(0xD4B)), (0x2AE699, 1, 0))
                self.assertEqual(span(p, 0xD19, 3), bytes([4, 0, 0]))
                self.assertEqual(span(p, 0xC9, 5), bytes(5))

    def vram_writes(self, p):
        # Track only the reviewed VMAIN=$80 word writes. No rendering or graphics export.
        address = low = None
        writes = []
        for port, value in ports(p, 0x2115, 0x2119):
            if port == 0x2115:
                self.assertEqual(value, 0x80)
            elif port == 0x2116:
                address = value
            elif port == 0x2117:
                address |= value << 8
            elif port == 0x2118:
                self.assertIsNone(low)
                low = value
            else:
                self.assertIsNotNone(low)
                writes.append((address, low | (value << 8)))
                address += 1
                low = None
        self.assertIsNone(low)
        return writes

    def menu_word(self, key, i):
        return int.from_bytes(self.menu_tables[key][2 * i:2 * i + 2], "little")

    def bar(self, index, energy):
        address = self.menu_word("bar-positions", index)
        attributes = 0x3C00 if index in (8, 9) else 0x2800
        cells = [0x10] + [0x11 + min(4, max(0, energy - 4 * i)) for i in range(7)] + [0x16]
        return [(address + i, attributes | cell) for i, cell in enumerate(cells)]

    def test_c838_all_energy_inputs_clamp_acquired_bars_and_keep_the_fixed_row(self):
        self.assertTrue(self.menu_tables["bar-positions"] == read(self.image, 0x069C86, 22))
        for raw in range(256):
            p = self.probe()
            index = raw % 10
            p.put(0x1FBB + 2 * index, raw)
            p.run(0xC838)
            expected = self.bar(10, 28)
            if raw & 0x40:
                expected.extend(self.bar(index, min(28, raw & 31)))
            self.assertEqual(self.vram_writes(p), expected)
            self.assertEqual((p.x, p.ix, p.m, p.p & (N | Z)), (254, 8, 8, N))

    def test_c838_order_uses_high_bytes_and_all_eleven_rows(self):
        p = self.probe()
        expected = self.bar(10, 28)
        for i in reversed(range(10)):
            p.put(0x1FBA + 2 * i, 0x40)
            p.put(0x1FBB + 2 * i, 0x40 | (i * 3))
            expected.extend(self.bar(i, i * 3))
        p.run(0xC838, limit=2600)
        self.assertEqual(self.vram_writes(p), expected)
        self.assertEqual((p.trace.count(0xC871), p.trace.count(0xC8BC)), (11, 11))

    def test_c8c8_menu_tables_and_each_optional_row_agree_with_the_package(self):
        for name, address in (("icon-positions", 0x069C9C), ("label-positions", 0x069CB4), ("icon-tiles", 0x069CCC)):
            self.assertTrue(self.menu_tables[name] == read(self.image, address, 24))
        for i in range(12):
            pointer = int.from_bytes(read(self.image, 0x069CE2 + 2 * i, 2), "little")
            label = self.menu_tables[f"label-{i}"]
            self.assertTrue(label + bytes(1) == read(self.image, 0x060000 + pointer, len(label) + 1))
            self.assertNotIn(0, label)
        self.assertEqual(self.menu_word("icon-tiles", 11), int.from_bytes(read(self.image, 0x069CE2, 2), "little"))

        def row(i):
            position = self.menu_word("label-positions", i)
            label = [(position + j, byte | 0x2800) for j, byte in enumerate(self.menu_tables[f"label-{i}"])]
            icon = self.menu_word("icon-positions", i)
            first = self.menu_word("icon-tiles", i)
            return label + [(icon + dx, first + dt) for dx, dt in ((0, 0), (1, 1), (32, 16), (33, 17))]

        for mask in (0, 1023, 0x155, 0x2AA, *(1 << bit for bit in range(10))):
            p = self.probe(p=C)
            expected = row(10)
            for i in reversed(range(10)):
                p.put(0x1FBB + 2 * i, 0xFF if mask & 1 << i else 0xBF)
                if mask & 1 << i:
                    expected.extend(row(i))
            p.run(0xC8C8, limit=2000)
            self.assertTrue(self.vram_writes(p) == expected)
            self.assertEqual((p.x, p.ix, p.m, p.p & (N | Z | C)), (254, 8, 8, N))
            self.assertEqual(p.trace.count(0xC91D), 1 + mask.bit_count())

    def test_c8e7_exit_label_and_icon_are_already_in_the_host_template(self):
        p = self.probe()
        p.run(0xC8E7)
        self.assertEqual((p.x, p.y, p.ix, p.m), (22, 4, 8, 8))
        output = self.vram_writes(p)
        self.assertEqual([addr for addr, _ in output], [0x5219, 0x521A, 0x521B, 0x521C, 0x519A, 0x519B, 0x51BA, 0x51BB])
        self.assertNotIn(0xC93D, p.trace)
        for addr, word in output:
            self.assertTrue(self.menu_template[2 * addr:2 * addr + 2] == word.to_bytes(2, "little"))

    def test_c9c0_direct_carry_affects_first_add_but_not_second_add(self):
        for lives in (*range(10), 0x99, 0xA9, 0xAA, 255):
            for carry in (0, C):
                p = self.probe(p=carry)
                p.put(0x1FB3, lives)
                p.run(0xC9C0)
                tile = (lives + 0x56 + carry) & 255
                self.assertEqual(self.vram_writes(p), [(0x58B5, 0x2800 | tile), (0x58D5, 0x2800 | ((tile + 16) & 255))])
                self.assertEqual((p.p & C, p.p & (N | Z), p.a & 255, p.s), (int(tile >= 240), 0, 0x28, 0x1FF))

    def test_c9c0_opening_calls_order_the_components_and_clear_carry_before_lives(self):
        for carry, acquired in ((0, 0), (C, 0), (C, 0x5C)):
            p = self.probe(p=carry)
            p.put(0xC3, 0x31)
            p.put(0x1FB3, 9)
            for i in range(10):
                p.put(0x1FBB + i * 2, acquired)
            p.run(0xC43A, stop={0xC456}, limit=5000)
            order = [0x08E484, 0xC838, 0xC8C8, 0xC9C0, 0xC8E7, 0x08E47B]
            self.assertEqual([pc for pc in p.trace if pc in order], order)
            self.assertEqual(ports(p, 0x4200, 0x420C), [(0x4200, 1), (0x420C, 0), (0x4200, 0xB1)])
            output = dict(self.vram_writes(p))
            self.assertEqual((output[0x58B5], output[0x58D5]), (0x285F, 0x286F))

    def test_cb05_save_and_restore_channel_zero_are_directional(self):
        for readback in (False, True):
            for shadow in (0, 1, 0x31, 0xFF):
                p = self.probe(p=C | V)
                p.put(0xC3, shadow)
                p.put(0x213A, 0x55)
                calls = []
                original = p.byte

                def register(addr):
                    if addr & 0xFFFF == 0x213A:
                        calls.append((p.trace[-1], p.writes[-1]))
                    return original(addr)

                p.byte = register
                p.run(0xC3D2 if readback else 0xC47E, stop={0xC3D5 if readback else 0xC481})
                self.assertEqual(calls, [(0xCB36, (0x062117, 0x58))] if readback else [])
                expected = [(0x4200, shadow & 1), (0x420C, 0), (0x2115, 0x80),
                            (0x4301, 0x39 if readback else 0x18), (0x4304, 0x7F),
                            (0x4300, 0x81 if readback else 1), (0x4302, 0), (0x4303, 0xA4),
                            (0x4305, 0), (0x4306, 16), (0x2116, 0), (0x2117, 0x58),
                            (0x420B, 1), (0x4200, shadow | 0x80)]
                self.assertEqual(ports(p, 0x2100, 0x437F), expected)
                self.assertEqual((p.byte(0xC3), p.a, p.p & (C | V | N | Z), p.m, p.ix),
                                 (shadow, 0x5800 | (shadow | 0x80), C | V | N, 8, 8))

    def test_c46e_close_reposts_two_tasks_waiting_only_on_the_low_bytes(self):
        p = self.probe(0x1ED8, p=C | V)
        p.put(0x1FAD, 7)
        p.put(0x09C5, 0x041200, 3)  # Synthetic mirrored definitions. All cell and page indices are zero.
        p.put(0xC3, 0x31)
        p.put(0xA0B, 6)
        p.put(0xF5, 0xFF01, 2)
        for i in range(512):
            p.put(0x7FBC00 + i, i ^ 0x55)
        waits = []

        def yield_task(cpu):
            call = cpu.trace[-1]
            waits.append((call, cpu.word(0xA6)))
            cpu.put(0xA6, 0, 2)
            if len(waits) > 1 and waits[-2][0] == call and call in (0xC48A, 0xC4A8, 0xC4B3):
                cpu.put({0xC48A: 0xF5, 0xC4A8: 0x40, 0xC4B3: 0x50}[call], 0)

        p.run(0xC38F, stop={0xC392}, hooks={0x815F: yield_task}, limit=24000)
        self.assertEqual(waits, [(0xC484, 0)] + [(0xB365, 320)] * 7 +
                         [(0xC48A, 320), (0xC48A, 0), (0xC496, 0), (0xC4A8, 0), (0xC4A8, 0), (0xC4B3, 0), (0xC4B3, 0)])
        self.assertEqual((p.d, p.db, p.p & (C | V | N | Z), p.m, p.ix), (0x1ED8, 6, C | V, 8, 8))
        self.assertEqual((p.word(0xF5), p.word(0x40), p.word(0x50)), (0xFF00, 0x0100, 0x0100))
        self.assertEqual((p.word(0x42), p.word(0x52), p.byte(0xB4)), (0xAD38, 0xB101, 0))
        self.assertEqual(p.trace.count(0xC4C7), 512)
        self.assertIn(0xCB43, p.trace)
        expected = [(0x300 + i, (i ^ 0x55) & 255) for i in range(512)]
        palette = [(addr, v) for addr, v in p.writes if 0x300 <= addr < 0x500]
        self.assertTrue(any(palette[i:i + 512] == expected for i in range(len(palette) - 511)))

    def test_c46e_close_posts_resource_arguments_after_earlier_checks(self):
        for stage, selector in ((0, 0), (5, 2), (12, 0x14)):
            p = self.probe(0x1ED8)
            p.put(0x1FAD, stage)
            p.put(0x0A0B, selector)
            calls = []

            def observe(cpu):
                calls.append((cpu.trace[-1], cpu.d, cpu.y, cpu.x))

            hooks = {a: observe for a in (0x8713, 0x018011, 0x018000, 0xAD1C, 0xB0E5)}
            hooks.update({0x815F: lambda cpu: None, 0xB347: lambda cpu: None})
            p.run(0xC46E, hooks=hooks)
            self.assertEqual([call for call, *_ in calls], [0xC493, 0xC4A1, 0xC4A5, 0xC4B0, 0xC4D6, 0xC4DE, 0xC4E4])
            self.assertTrue(all(d == 0 for _, d, _, _ in calls))
            self.assertEqual((calls[0][2], calls[1][2]), (0, 0x60 + 2 * stage))
            self.assertEqual([values[2:] for values in calls[4:]], [(0x40 + selector, 16), (28, 32), (160, 32)])
            self.assertEqual((p.pc, p.d, p.db, p.m, p.ix), (0xC4EB, 0x1ED8, 6, 8, 8))

    def test_e4d5_split_destination_banks_and_all_32_header_offsets(self):
        p = Probe(self.image, db=0x7F, d=0x0D18, y=0x3A, p=V | C)
        destinations = [0x1FB6, 0x1FB7, 0x1FB8, 0x1FB9, 0x1FD1, 0x1FD0, *range(0x1FBA, 0x1FD0),
                        0x1FD3, 0x1FD6, 0x1FD7, 0x1FD8]
        for index in range(32):
            p.put(0x7F8410 + index, index + 0x40)
        for addr in (0x1FAE, 0x1FB1):
            p.put(addr, 0x55)
            p.put(0x7F0000 + addr, 0xA5)
        p.run(0xE4D5)
        order = [*range(6), *range(28, 32), *reversed(range(6, 28))]
        expected = [(destinations[i], 0x40 + i) for i in order] + [(0x7F1FAE, 0), (0x7F1FB1, 0)]
        self.assertEqual(p.writes, expected)
        self.assertEqual((p.byte(0x1FAE), p.byte(0x1FB1), p.byte(0x7F1FAE), p.byte(0x7F1FB1)), (0x55, 0x55, 0, 0))
        self.assertEqual((p.a, p.x, p.y, p.d, p.db, p.p & (N | C | V | Z)), (0x46, 255, 0x3A, 0xD18, 0x7F, N | C | V))

    def test_e4d5_playback_dispatch_restores_dbr_and_replaces_the_first_input_pair(self):
        p = self.probe()
        p.put(0x7F840A, 0x070551, 3)
        p.put(0x7F8414, 0x0B20, 2)
        p.put(0x7F8440, 0xC2F7, 2)
        p.put(0x09D6, 0x5A9C, 2)
        p.put(0x1FAE, 4)
        p.put(0x1FB1, 0x80)
        p.run(0xE28B)
        self.assertIn(0xE4D5, p.trace)
        self.assertEqual((p.byte(0x9CC), p.byte(0x1FAD), p.byte(0x1FB4)), (0x51, 5, 7))
        self.assertEqual((p.byte(0x1FD1), p.byte(0x1FD0), p.byte(0x1FAE), p.byte(0x1FB1)), (32, 11, 4, 128))
        self.assertEqual((p.word(0x7F8400), p.word(0x7F8402), p.word(0x7F8408)), (0x0202, 0x5A9C, 0))
        self.assertEqual((p.d, p.db, p.ix, p.m), (0, 6, 8, 8))
        self.assertEqual([p.word(i) for i in (0xA0E, 0xA10, 0xA12)], [0xF700] * 3)
        p.run(0xE28B)
        self.assertNotIn(0xE4D5, p.trace)
        self.assertEqual((p.word(0xA0E), p.word(0xA10), p.word(0xA12)), (0xD7B0, 0xF700, 0x00B0))

    @staticmethod
    def pad(compressed, directions):
        return ((compressed & 0xC0) << 8) | ((compressed & 3) << 12) | ((compressed & 0x3C) << 2) | (directions << 8)

    def test_e56b_default_mapper_preserves_directions_and_all_256_button_combinations(self):
        p = self.probe()
        p.run(0x82A7, stop={0x82B4})
        self.assertEqual(span(p, 0x7EFFC0, 6), bytes([64, 128, 32, 8, 4, 1]))
        previous = 0
        for current in range(256):
            raw = self.pad(current, current & 15)
            p.put(0xA8, raw | 0xF, 2)
            p.run(0x98EE, stop={0x98F6})
            mapped = raw & 0xDFB0
            self.assertEqual((p.byte(2), p.word(0xA0E), p.word(0xA10), p.word(0xA12)),
                             (current, mapped, previous, mapped & ~previous))
            self.assertEqual((p.a, p.m, p.ix), (mapped & ~previous, 8, 8))
            previous = mapped

    def test_e56b_all_assignments_disabled_preserve_only_the_current_directions(self):
        p = self.probe()
        p.put(0xA8, 0xFFFF, 2)
        p.put(0xA0E, 0xC0B0, 2)
        p.run(0xE52E)
        self.assertEqual((p.word(0xA0E), p.word(0xA10), p.word(0xA12)), (0x0F00, 0xC0B0, 0x0F00))

    def test_e56b_chords_require_every_bit_and_zero_never_matches(self):
        p = self.probe()
        masks = (0, 0x03, 0xFF, 0x80, 0x7E, 0x03)
        destinations = (0x4000, 0x8000, 0x0080, 0x0020, 0x0010, 0x1000)
        for i, mask in enumerate(masks):
            p.put(0x7EFFC0 + i, mask)
        for current in range(256):
            p.put(0xA8, self.pad(current, 15), 2)
            p.run(0x9BB7, stop={0x9BBA})
            expected = 0x0F00 | sum(dest for mask, dest in zip(masks, destinations) if mask and current & mask == mask)
            self.assertEqual(p.word(0xA0E), expected)
        p.put(0x1F24, 1)
        p.put(0xA8, 0, 2)
        before = span(p, 0xA0E, 6)
        p.run(0x98EE, stop={0x98F6})
        self.assertNotIn(0xE56B, p.trace)
        self.assertEqual(span(p, 0xA0E, 6), before)

    def test_e56b_initial_default_copy_only_after_header_change(self):
        p = self.probe()
        p.put(0x7EFFC0, 37)
        p.run(0x828E, stop={0x82B4, 0x82B9})
        self.assertEqual((p.pc, p.byte(0x7EFFC0)), (0x82B4, 64))
        p.put(0x7EFFC0, 37)
        p.run(0x828E, stop={0x82B4, 0x82B9})
        self.assertEqual((p.pc, p.byte(0x7EFFC0)), (0x82B9, 37))
        p.put(0x7EFFBF, p.byte(0x7EFFBF) ^ 1)
        p.run(0x828E, stop={0x82B4, 0x82B9})
        self.assertEqual((p.pc, p.byte(0x7EFFC0)), (0x82B4, 64))

    def test_e56b_configurable_assignment_uses_highest_button_and_swaps_previous_owner(self):
        for slot in range(6):
            for candidate in (0x01, 0x02, 0x20, 0x40, 0x80, 0x99, 0xFF):
                p = self.probe()
                p.run(0x82A7, stop={0x82B4})
                expected = list(span(p, 0x7EFFC0, 6))
                p.put(0x7EFF80, slot)
                p.put(0xAC, self.pad(candidate, 3), 2)
                p.run(0xEB54, stop={0xEBF7})
                single = 1 << (candidate.bit_length() - 1)
                if single in expected:
                    expected[expected.index(single)] = expected[slot]
                expected[slot] = single
                self.assertEqual(list(span(p, 0x7EFFC0, 6)), expected)
                p.put(0xA8, self.pad(single, 0), 2)
                p.run(0xE52E)
                self.assertEqual(p.word(0xA0E), (0x4000, 0x8000, 0x80, 0x20, 0x10, 0x1000)[slot])

    def test_e56b_directional_assignment_and_no_selection(self):
        for old, direction, new in ((8, 0, 8), (8, 1, 4), (8, 2, 16), (8, 3, 16),
                                    (0, 1, 128), (0, 2, 1), (1, 1, 1), (128, 2, 1)):
            p = self.probe()
            p.put(0x7EFFC0, old)
            p.put(0xAD, direction)
            p.run(0xEB54, stop={0xEBF7})
            self.assertEqual(p.byte(0x7EFFC0), new)

    def test_d7e6_tracking_skips_clean_values_and_consumes_the_dirty_bit_once(self):
        for value in (0, 8, 16, 32):
            p = self.probe(ix=16)
            p.put(0x1F1F, 0x0D18, 2)
            p.put(0x1F21, 2)
            p.put(0x0D3F, value)
            p.run(0xD6E5)
            self.assertIn(0xD750, p.trace)
            self.assertEqual((p.pc, p.y, p.a, p.word(0xE4), p.byte(0xE6)), (0xD7E6, 0xD18, value, 24, 6))
            self.assertEqual(ports(p, 0x6040, 0x62FF), [])
            p.put(0xD3F, 128 | value)
            p.run(0xD6E5)
            self.assertEqual((p.pc, p.y, p.a, p.byte(0xD3F)), (0xD7E6, 0xD18, 0x84, value))
            self.assertEqual(len(ports(p, 0x6040, 0x62FF)), 12)
            p.run(0xD6E5)
            self.assertEqual(ports(p, 0x6040, 0x62FF), [])

    def test_d7e6_all_normal_values_emit_six_y_and_tile_pairs_including_the_empty_tail(self):
        for health in range(33):
            p = self.probe(ix=16)
            p.put(0x1F1F, 0xD58, 2)
            p.put(0x1F21, 2)
            p.put(0xD7F, 128 | health)
            p.run(0xD6E5)
            full, partial = divmod(health, 8)
            rows = [(64 - i * 16, 0x80) for i in range(full)]
            if partial:
                rows.append((80 - 2 * health, 0x80))
            empty = 32 - health
            rows.extend((2 * empty - i * 16, 0x82) for i in range(empty // 8))
            rows.extend(((16, 0x82), (0, 0x84)))
            self.assertEqual(len(rows), 6)
            expected = [(0x6045 + 4 * i + j, value) for i, row in enumerate(rows) for j, value in enumerate(row)]
            self.assertEqual(ports(p, 0x6040, 0x62FF), expected)
            self.assertEqual((p.a, p.x, p.y, p.m, p.ix, p.byte(1), p.byte(0xD7F)), (0x84, 24, 0xD58, 8, 16, 0, health))

    def test_d7e6_initialization_and_unclamped_synthetic_values(self):
        for health, x in ((0, 24), (32, 24), (33, 28), (127, 72)):
            p = self.probe(ix=16)
            p.put(0x1F1F, 0xD18, 2)
            p.put(0xD3F, health)
            p.run(0xD6E5)
            self.assertEqual(ports(p, 0x6203, 0x6205), [(i, 0xAA) for i in range(0x6203, 0x6206)])
            slots = ports(p, 0x6040, 0x6090)
            self.assertEqual(slots[:32], list(enumerate([0xE8, 0xE0, 0x80, 0x34] * 8, 0x6040)))
            self.assertEqual(slots[32:34], [(0x6041, 0x50), (0x6042, 0xAA)])
            self.assertEqual(slots[-2:], [(0x6041 + x, 0), (0x6042 + x, 0x84)])
            self.assertEqual([v for a, v in p.writes if a == 0x060D3F], [128 | health, health])
            self.assertEqual((p.x, p.byte(0x1F21)), (x, 0))

    def test_d7e6_null_owner_and_hold_or_release_modes(self):
        p = self.probe(ix=16)
        p.run(0xD6E5)
        self.assertEqual((p.pc, p.writes), (0xD6E4, []))
        for mode, next_mode, owner in ((4, 0, 0), (6, 8, 0xD18), (8, 8, 0xD18)):
            p.put(0x1F1F, 0xD18, 2)
            p.put(0x1F21, mode)
            p.run(0xD6E5)
            self.assertEqual((p.byte(0x1F21), p.word(0x1F1F)), (next_mode, owner))
            self.assertEqual(ports(p, 0x6040, 0x605F), [(addr, 224) for addr in range(0x6059, 0x6040, -4)] if mode < 8 else [])

    def test_f013_presentation_uses_one_random_draw_and_sixteen_descending_writes(self):
        for weapon_byte, flags in ((0, 0), (0x40, 1), (0xFF, 0x80)):
            p = self.probe(0x1E58)
            p.put(0x9D6, 0x4231, 2)
            for i in range(8):
                p.put(0x1FBB + 2 * i, weapon_byte)
            p.put(0x1FD2, flags)
            p.put(0x1FD0, flags)
            p.put(0x1FD3, flags)
            p.put(0x1FB1, flags)
            for i in range(3):
                p.put(0x1FD6 + i, flags)
            before = span(p, 0x1FB1, 40)
            p.run(0xF013, limit=1400)
            self.assertEqual((p.pc, p.d, p.db, p.m, p.ix, p.x, p.p & (N | Z)), (0xF162, 0x1E58, 6, 8, 8, 255, N))
            self.assertEqual((p.trace.count(0x08CB42), p.trace.count(0xF021)), (1, 8))
            self.assertEqual((0xF05F in p.trace, 0xF041 in p.trace, 0xF052 in p.trace),
                             (weapon_byte & 0x40 != 0, flags != 0, flags & 0x80 != 0))
            self.assertEqual([p.trace.count(pc) for pc in (0xF067, 0xF07C, 0xF092, 0xF0A9, 0xF0C1)], [8] * 5)
            self.assertEqual([a for a, _ in p.writes if 0x1E64 <= a <= 0x1E73], list(range(0x1E73, 0x1E63, -1)))
            self.assertEqual([a for a, _ in p.writes if 0x7EFFCB <= a <= 0x7EFFDA], list(range(0x7EFFDA, 0x7EFFCA, -1)))
            self.assertTrue(all(value < 8 for value in span(p, 0x1E64, 16)))
            self.assertTrue(all(value < 8 for value in span(p, 0x7EFFCB, 16)))
            self.assertEqual(span(p, 0x1FB1, 40), before)

    def test_f013_slot_bounds_follow_the_number_of_nonempty_sources(self):
        table = read(self.image, 0x06B47D, 96)
        self.assertEqual([sum(bool(v) for v in table[i::16]) for i in range(16)], [3] * 16)
        for i in range(16):
            self.assertEqual(set(read(self.image, 0x06B4ED + 8 * i, 8)), set(range(8)))

    def test_f418_initializes_all_cells_and_posts_in_physical_order(self):
        p = self.probe(0x1E58, m=16, ix=16, p=V | C)
        status = p.p
        p.put(0x1A18, 0xAABB, 2)
        p.run(0xF418, limit=3000)
        self.assertEqual((p.d, p.db, p.p, p.a), (0x1E58, 6, status, 0x1A18))
        self.assertEqual((p.byte(0xE9), p.word(0x1A18)), (16, 0xAABB))
        self.assertEqual([p.trace.count(pc) for pc in (0xF434, 0x08C690, 0xD859, 0xD8B0)], [16] * 4)
        for i in range(16):
            slot = 0x1818 + 32 * i
            self.assertEqual(p.word(0x740 + 2 * i), slot)
            self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (56 + 48 * (i % 4), 35 + 40 * (i // 4)))
            self.assertEqual([p.byte(slot + j) for j in (0, 1, 0xB, 0xE, 0x16, 0x18)], [0, 1, i, 0x81, 0x55, 0])

    def test_f418_choice_domain_and_global_override_use_the_same_dispatch_order(self):
        for choice in range(8):
            p = self.probe()
            for i in range(16):
                p.put(0x1E64 + i, choice)
            dispatches = []
            hooks = {0x08C690: lambda c: dispatches.append((c.d, c.a & 255, c.byte(c.d + 0x11))),
                     0xD859: lambda c: dispatches.append(c.d)}
            p.run(0xF418, hooks=hooks, limit=2000)
            expected = []
            for i in range(16):
                d = 0x1818 + 32 * i
                item = read(self.image, 0x06B4ED + 8 * i + choice, 1)[0]
                expected.extend([(d, item, read(self.image, 0x06B4E5 + item, 1)[0] | 0x30), d])
            self.assertEqual(dispatches, expected)
            p.put(0x181D, 0xABC, 2)
            p.put(0x1E98, 0xFE, 2)
            p.put(0x1E99, 0x80)
            dispatches.clear()
            p.run(0xF418, hooks=hooks)
            self.assertEqual((p.word(0x181D), 0xF438 in p.trace, 0xF47D in p.trace), (0xABC, False, False))
            self.assertEqual(dispatches, [item for d in range(0x1818, 0x1A18, 32) for item in ((d, 0xFE, 0x38), d)])

    def test_f418_full_priority_bucket_drops_tail_without_skipping_cell_visits(self):
        p = self.probe()
        p.put(0xE9, 31)
        p.put(0x780, 0xAAAA, 2)
        p.run(0xF418, limit=3000)
        self.assertEqual((p.byte(0xE9), p.word(0x77E), p.word(0x780)), (32, 0x1818, 0xAAAA))
        self.assertEqual((p.trace.count(0xD859), p.trace.count(0xD8BC)), (16, 1))

    def test_f4a4_fixed_controls_increment_and_keep_unrelated_fields(self):
        p = self.probe(0x1E58, m=16, ix=16, x=0xABCD, y=0xABBA, p=C | V)
        p.put(0x9FF, 0xFF)
        for d, active in ((0x1A38, 0xFF), (0x1A58, 2)):
            p.put(d, active)
            p.put(d + 1, 0xFFFF, 2)
            p.put(d + 0x0C, 0x1234, 2)
        p.run(0xF4A4)
        self.assertEqual((p.d, p.db, p.m, p.ix, p.x, p.y), (0x1E58, 6, 8, 16, 0xABCD, 0xABBA))
        self.assertEqual((p.a, p.p & (C | N | Z | V), p.byte(0x9FF)), (0x1A4A, C | V, 1))
        for d, active, selector in ((0x1A38, 0, 0x49), (0x1A58, 3, 0x4A)):
            self.assertEqual([p.byte(d + j) for j in (0, 1, 2, 10, 11)], [active, 0, 0, 0x33, selector])
            self.assertEqual(p.word(d + 12), 0x1234)

    def test_f4da_unconditional_order_with_no_active_records(self):
        p = self.probe(0x1E58)
        called = []
        p.run(0xF4DA, hooks={0x01F1BB: lambda c: called.append((c.d, c.m, c.ix, c.byte(c.d)))})
        self.assertEqual(called, [(0x1A38, 8, 8, 0), (0x1A58, 8, 8, 0)])
        self.assertEqual((p.d, p.a), (0x1E58, 0x1A58))

    def test_f4da_admission_bounds_and_independent_clocks(self):
        for axis in (0x9DD, 0x9E0):
            p = self.probe()
            p.run(0xF4A4)
            controls = (0x1A38, 0x1A58)
            p.run(0xF4DA)
            self.assertEqual([p.word(d) for d in controls], [0x281, 0x281])
            for health, coord in ((0x80, 0), (1, 0x1FFF)):
                p.put(0x9FF, health)
                p.put(axis, coord, 2)
                p.run(0xF4DA)
                self.assertEqual(([p.byte(d + 1) for d in controls], p.trace.count(0x08C956)), ([2, 2], 0))
            p.put(axis, 0x1FFE, 2)
            p.run(0xF4DA)
            self.assertEqual([p.byte(d + 1) for d in controls], [4, 4])
            self.assertEqual([p.word(d + 0x14) for d in controls], [0x8561, 0x8572])
            self.assertEqual((p.trace.count(0x08C956), p.byte(0xA1)), (2, 2))
            for pause, timers in ((1, [6, 6]), (0, [5, 5])):
                p.put(0x1F2C, pause)
                p.run(0xF4DA)
                self.assertEqual([p.byte(d + 0x13) for d in controls], timers)
            p.put(0x1A4B, 1)
            p.run(0xF4DA)
            self.assertEqual((p.word(0x1A4C), p.word(0x1A6C), p.byte(0x1A6B), p.byte(0xA1)), (0x8564, 0x8572, 4, 3))

    def test_f4da_duplicate_cleanup_of_the_last_control_leaves_word_indexes(self):
        for duplicate, ix in ((0x49, 8), (0x4A, 16)):
            p = self.probe()
            p.put(0x1818, 1)
            p.put(0x1822, (duplicate << 8) | 0x33, 2)
            p.run(0xF4A4)
            p.run(0xF4DA)
            self.assertEqual((p.trace.count(0xDB4B), p.d, p.ix), (1, 0, ix))
            self.assertEqual([p.word(d) for d in (0x1A38, 0x1A58)], [0 if v == duplicate else 0x281 for v in (0x49, 0x4A)])


if __name__ == "__main__":
    unittest.main()
