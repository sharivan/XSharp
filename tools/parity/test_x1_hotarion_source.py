import base64
import json
import os
from pathlib import Path
import unittest
from extract_x1_hotarion_source import ROOT, extract, render
from hotarion_window_reference import execute, fixtures


class HotarionSourceTests(unittest.TestCase):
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
    def test_rasterizer_anchor_includes_the_native_leading_blank_write(self):
        data = Path(os.environ['XSHARP_TEST_ROM_X1']).read_bytes()
        state = {0x34:128, 0x36:0, 0x38:0, 0x39:0, 0x3B:49, 0x3E:12, 0x1F:0, 0x03:0, 0x0B:1}
        result = execute(data, state)
        self.assertEqual(bytes([255,255]), base64.b64decode(result['left'])[:2])
        self.assertEqual(bytes([0,0]), base64.b64decode(result['right'])[:2])


if __name__ == '__main__': unittest.main()
