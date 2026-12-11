import json
import os
from pathlib import Path
import unittest
from extract_x1_gulpfer_source import ROOT,extract,render


class GulpferSourceTests(unittest.TestCase):
    def test_rejects_unsupported_rom_before_generating_data(self):
        with self.assertRaisesRegex(ValueError,'Unsupported'):
            extract(bytes(0x80000))

    def test_retained_body_bubble_and_runtime_data_are_consistent(self):
        record=json.loads((ROOT/'docs/enemies/native/gulpfer-controller-source.json').read_text())
        self.assertNotEqual(record['body']['table'],record['bubble']['table'])
        self.assertEqual(render(record),(ROOT/'XSharpShared/Engine/Enemies/X1/X1GulpferData.g.cs').read_text())
        self.assertIn('configured logical jump',record['input'])

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'),'Provide supported X1 ROM')
    def test_exact_source_and_tables_regenerate_from_the_supported_rom(self):
        self.assertEqual(extract(Path(os.environ['XSHARP_TEST_ROM_X1']).read_bytes()),
                         json.loads((ROOT/'docs/enemies/native/gulpfer-controller-source.json').read_text()))


if __name__=='__main__':unittest.main()
