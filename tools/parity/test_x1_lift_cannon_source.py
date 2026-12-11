import base64
import json
import os
from pathlib import Path
import unittest
from extract_x1_lift_cannon_source import ROOT,extract,render

class LiftCannonSourceTests(unittest.TestCase):
    def test_rejects_an_unsupported_rom(self):
        with self.assertRaisesRegex(ValueError,'Unsupported'):extract(bytes(0x80000))

    def test_retained_programs_and_runtime_sidecar_regenerate_without_a_rom(self):
        d=json.loads((ROOT/'docs/enemies/native/lift-cannon-controller-source.json').read_text())
        self.assertEqual(render(d),(ROOT/'XSharpShared/Engine/Enemies/X1/X1LiftCannonData.g.cs').read_text())
        sidecar=json.loads((ROOT/'XSharp.Enemies.X1/Assets/Enemies/LiftCannon.animations.json').read_text())
        self.assertEqual(d['body']['table'],sidecar['Table'])
        for source,runtime in zip(d['body']['segments'],sidecar['Segments'],strict=True):
            self.assertEqual(source['address'],runtime['Address'])
            self.assertEqual(bytes.fromhex(source['bytes']),base64.b64decode(runtime['Bytes']))

    def test_separate_pools_and_projectile_identity_are_pinned(self):
        d=json.loads((ROOT/'docs/enemies/native/lift-cannon-controller-source.json').read_text())
        spans={int(s['address'],16):bytes.fromhex(s['bytes']) for s in d['spans']}
        gun=spans[0x87E547]
        self.assertIn(bytes.fromhex('22588382'),gun)  # hostile allocator
        self.assertIn(bytes.fromhex('22D38282'),gun)  # independent small allocator
        self.assertIn(bytes.fromhex('A9139D0A00'),gun)
        self.assertIn(bytes.fromhex('A9279D0A00'),gun)
        self.assertIn('no direct action queue',d['audio'])

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'),'Provide pinned X1 ROM')
    def test_supported_original_source_regenerates_exactly(self):
        self.assertEqual(extract(Path(os.environ['XSHARP_TEST_ROM_X1']).read_bytes()),json.loads((ROOT/'docs/enemies/native/lift-cannon-controller-source.json').read_text()))

if __name__=='__main__':unittest.main()
