import json
import os
from pathlib import Path
import unittest
from extract_x1_ladder_yadder_source import ROOT, extract, animation, render


class LadderYadderSourceTests(unittest.TestCase):
    def test_rejects_unsupported_rom(self):
        with self.assertRaisesRegex(ValueError, 'Unsupported'):
            extract(bytes(0x80000))

    def test_retained_programs_and_generated_runtime_are_consistent(self):
        d=json.loads((ROOT/'docs/enemies/native/ladder-yadder-controller-source.json').read_text())
        self.assertEqual(4,len(d['animation']['entries']))
        self.assertEqual(render(d),(ROOT/'XSharpShared/Engine/Enemies/X1/X1LadderYadderData.g.cs').read_text())
        self.assertEqual(animation(d),json.loads((ROOT/'XSharp.Enemies.X1/Assets/Enemies/LadderYadder.animations.json').read_text()))

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Provide supported X1 ROM')
    def test_exact_source_regenerates(self):
        self.assertEqual(extract(Path(os.environ['XSHARP_TEST_ROM_X1']).read_bytes()),
                         json.loads((ROOT/'docs/enemies/native/ladder-yadder-controller-source.json').read_text()))


if __name__=='__main__':unittest.main()
