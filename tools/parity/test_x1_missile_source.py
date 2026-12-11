import json
import os
from pathlib import Path
import unittest
from extract_x1_missile_source import ROOT, extract, render


class MissileSourceTests(unittest.TestCase):
    def test_unsupported_revision_is_rejected(self):
        with self.assertRaisesRegex(ValueError, 'Unsupported'):
            extract(bytes(0x80000))

    def test_retained_data_regenerates_and_patterns_are_native_vertical_columns(self):
        d=json.loads((ROOT/'docs/enemies/native/missile-controller-source.json').read_text())
        self.assertEqual(render(d),(ROOT/'XSharpShared/Engine/Enemies/X1/X1MissileData.g.cs').read_text())
        self.assertEqual([6,6,7,1,22,4],[v['strips'] for v in d['variants']])
        self.assertEqual([[56,58,58,61],[57,59,59,61],[0,0,0]],[[w['map'] for w in p['writes']] for p in d['patches']])
        self.assertEqual(['84BD39','84BD4A','84BD5B'],[p['address'] for p in d['patches']])

    def test_body_clears_draw_flag_and_uses_two_random_explosions_without_a_projectile(self):
        d=json.loads((ROOT/'docs/enemies/native/missile-controller-source.json').read_text())
        body=bytes.fromhex(d['spans'][0]['bytes'])
        self.assertIn(bytes.fromhex('640EA6027CCCBC'),body)
        self.assertIn(bytes.fromhex('A205A002A906221AA384'),body)
        self.assertIn(bytes.fromhex('A001'),body)
        self.assertIn(bytes.fromhex('A9230022A28880'),body)
        self.assertIn('foreground map',d['graphics'])

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'),'Provide supported X1 ROM')
    def test_all_source_and_pattern_bytes_regenerate_from_the_rom(self):
        self.assertEqual(extract(Path(os.environ['XSHARP_TEST_ROM_X1']).read_bytes()),json.loads((ROOT/'docs/enemies/native/missile-controller-source.json').read_text()))
