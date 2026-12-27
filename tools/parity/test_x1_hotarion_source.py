import base64
import hashlib
import json
import os
from pathlib import Path
import unittest
from extract_x1_hotarion_source import ROOT, SHA1, extract, render
from hotarion_window_reference import execute, fixtures


class HotarionSourceTests(unittest.TestCase):
    def supported_rom(self):
        data = Path(os.environ['XSHARP_TEST_ROM_X1']).read_bytes()
        if len(data) % 32768 == 512:
            data = data[512:]
        self.assertEqual(hashlib.sha1(data).hexdigest().upper(), SHA1)

        def read(address, size):
            start = (address >> 16 & 127) * 32768 + (address & 32767)
            return data[start:start + size]
        return read

    def test_rejects_unsupported_rom_before_generating_data(self):
        with self.assertRaisesRegex(ValueError, 'Unsupported'):
            extract(bytes(0x80000))

    def test_retained_programs_tables_and_animation_sidecar_are_consistent(self):
        record = json.loads((ROOT/'docs/enemies/native/hotarion-controller-source.json').read_text())
        self.assertEqual(render(record), (ROOT/'XSharpShared/Engine/Enemies/X1/X1HotarionData.g.cs').read_text())
        sidecar = json.loads((ROOT/'XSharp.Enemies.X1/Assets/Enemies/Hotarion.animations.json').read_text())
        self.assertEqual(record['table'], sidecar['Table'])
        for source, runtime in zip(record['segments'], sidecar['Segments'], strict=True):
            self.assertEqual(source['address'], runtime['Address'])
            self.assertEqual(bytes.fromhex(source['bytes']), base64.b64decode(runtime['Bytes']))
        self.assertEqual(2, bytes.fromhex(record['tables'][2]['bytes'])[0])
        self.assertIn('Cosmetic, no attack or RNG', record['emission'])
        self.assertEqual(512, len(bytes.fromhex(record['tables'][1]['bytes'])))

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Provide supported X1 ROM')
    def test_exact_source_and_window_fixture_regenerate_from_supported_rom(self):
        data = Path(os.environ['XSHARP_TEST_ROM_X1']).read_bytes()
        self.assertEqual(extract(data), json.loads((ROOT/'docs/enemies/native/hotarion-controller-source.json').read_text()))
        result = fixtures(data)
        self.assertEqual(24, len(result['cases']))
        self.assertEqual(result, json.loads((ROOT/'docs/enemies/native/hotarion-window-fixtures.json').read_text()))

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Provide supported X1 ROM')
    def test_power_plant_subtraction_is_gated_by_hotarion_without_obj_color_math(self):
        read = self.supported_rom()

        def expect(address, code):
            expected = bytes.fromhex(code)
            self.assertEqual(read(address, len(expected)), expected, f'{address:06X}')

        # Small $3A selects both windows, OR logic, fixed-color subtraction
        # for BG1..4 and backdrop, and clears the three component shadows.
        expect(0x87F628, 'A9 A0 8D 25 21 8D C8 00 9C 2A 21 9C 2B 21')
        expect(0x87F645, 'A9 AF 8D CA 00 8D 31 21 A9 00 8D CB 00 8D CC 00 8D CD 00')
        for address in (0x87F6F4, 0x87F72F, 0x87F78D):
            expect(address, '8D CB 00 8D CC 00 8D CD 00')
        # Regular $37 enables its pair before switching CGWSEL on phase two.
        expect(0x87A6C6, 'EE A1 0A EE A8 0A 4C D5 A6 EE AF 0A EE B6 0A')
        expect(0x87A740, 'A9 04 85 02 A9 20 8D C9 00 8D 30 21 60')
        expect(0x87A94B, '20 F6 A7 60')
        expect(0x87A964, 'A5 2D 1C 2C 1F AD 2C 1F D0 05 A9 00 8D C9 00 60')
        # Common presentation uploads the shadows to $2130..$2132.
        expect(0x808262, 'A5 C9 8D 30 21 A5 CA 8D 31 21 A5 CB 09 20 8D 32 21 '
                         'A5 CC 09 40 8D 32 21 A5 CD 09 80 8D 32 21')

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Provide supported X1 ROM')
    def test_airport_and_power_plant_load_cgram_zero_before_dynamic_palette_updates(self):
        read = self.supported_rom()

        def word(address):
            return int.from_bytes(read(address, 2), 'little')

        # LDY = 2 * stage + $60, $86:8133 pointer table, source bank $85.
        self.assertEqual(read(0x809DEF, 12), bytes.fromhex('AD 7A 1F 0A 18 69 60 A8 22 11 80 82'))
        self.assertEqual(read(0x828021, 14), bytes.fromhex('B9 33 81 85 10 B9 34 81 85 11 A9 85 85 16'))
        self.assertEqual(read(0x828058, 5), bytes.fromhex('B7 14 9D 00 03'))
        # The next CGRAM DMA starts at color zero and covers all 512 bytes.
        self.assertEqual(read(0x80820B, 22), bytes.fromhex(
            '9C 21 21 A9 22 8D 01 43 A0 00 03 8C 02 43 A0 00 02 8C 05 43 A9 01'))
        self.assertEqual(read(0x808221, 3), bytes.fromhex('8D 0B 42'))
        # The later common player load targets OBJ palette zero (CGRAM $80).
        self.assertEqual(read(0x868133 + 0xA0, 2), bytes.fromhex('3D 83'))
        self.assertEqual(read(0x86833D, 5), bytes.fromhex('10 E0 B7 80 00'))
        self.assertEqual(read(0x80B53C, 3), bytes.fromhex('B9 60 A2'))
        self.assertEqual(read(0x80B556, 8), bytes.fromhex('B9 62 A2 29 FF 00 0A AA'))
        self.assertEqual(read(0x80B56B, 5), bytes.fromhex('B1 10 9D 00 03'))

        dynamic = 0x86A260
        for stage, descriptor, colors, backdrop, count in (
                (5, 0x86843C, 0x85DC40, 0x7ECB, 5),
                (6, 0x868441, 0x85E1E0, 0x0C40, 10)):
            self.assertEqual(0x860000 | word(0x868193 + 2 * stage), descriptor)
            self.assertEqual(0x850000 | word(descriptor + 1), colors)
            self.assertEqual(read(descriptor, 1), b'\x80')
            self.assertEqual(read(descriptor + 3, 2), b'\x00\x00')
            self.assertEqual(word(colors), backdrop)
            start = word(dynamic + 2 * stage)
            stop = word(dynamic + 2 * (stage + 1))
            self.assertEqual(stop - start, 2 * count)
            for selector in range(start, stop, 2):
                at = dynamic + word(dynamic + selector)
                while word(at) != 0xFFFF:
                    # $80:B556 takes the low byte as a starting color index.
                    # Each record replaces exactly sixteen consecutive colors.
                    self.assertIn(read(at + 2, 1)[0], (0x20, 0x30, 0x40, 0x60, 0x70))
                    at += 3

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Provide supported X1 ROM')
    def test_activation_after_an_early_hit_uses_contracted_rows_in_both_directions(self):
        data = Path(os.environ['XSHARP_TEST_ROM_X1']).read_bytes()
        # $87:A94B runs before $87:A740 activates the gate. Phase four then
        # recomputes the horizontal vertex after the next flight update.
        for facing, vertex, top, height, first, last, edges in (
                (0, 124, 79, 43, 80, 122, (124, 255)),
                (1, 332, 79, 43, 80, 122, (0, 76)),
                (0, 112, 82, 37, 82, 118, (112, 255)),
                (1, 344, 82, 37, 82, 118, (0, 88))):
            state = {0x34: vertex, 0x36: top, 0x38: 0, 0x39: 0, 0x3B: height,
                     0x3E: 0, 0x1F: 0, 0x03: 1, 0x0B: facing}
            result = execute(data, state)
            rows = list(zip(base64.b64decode(result['left']), base64.b64decode(result['right'])))
            self.assertEqual(rows[:224], [edges if first <= y <= last else (255, 0) for y in range(224)])

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Provide supported X1 ROM')
    def test_rasterizer_anchor_includes_the_native_leading_blank_write(self):
        data = Path(os.environ['XSHARP_TEST_ROM_X1']).read_bytes()
        state = {0x34:128, 0x36:0, 0x38:0, 0x39:0, 0x3B:49, 0x3E:12, 0x1F:0, 0x03:0, 0x0B:1}
        result = execute(data, state)
        self.assertEqual(bytes([255,255]), base64.b64decode(result['left'])[:2])
        self.assertEqual(bytes([0,0]), base64.b64decode(result['right'])[:2])


if __name__ == '__main__': unittest.main()
