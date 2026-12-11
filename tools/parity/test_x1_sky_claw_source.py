import json
import os
from pathlib import Path
import unittest
from extract_x1_sky_claw_source import ROOT,extract,render


class SkyClawSourceTests(unittest.TestCase):
    def test_rejects_unsupported_rom_before_generating_data(self):
        with self.assertRaisesRegex(ValueError,'Unsupported'):
            extract(bytes(0x80000))

    def test_retained_body_blast_and_runtime_data_are_consistent(self):
        record=json.loads((ROOT/'docs/enemies/native/sky-claw-controller-source.json').read_text())
        self.assertNotEqual(record['body']['table'],record['blast']['table'])
        self.assertEqual(render(record),(ROOT/'XSharpShared/Engine/Enemies/X1/X1SkyClawData.g.cs').read_text())
        self.assertIn('newly pressed',record['input'])

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'),'Provide supported X1 ROM')
    def test_exact_source_and_tables_regenerate_from_the_supported_rom(self):
        self.assertEqual(extract(Path(os.environ['XSHARP_TEST_ROM_X1']).read_bytes()),
                         json.loads((ROOT/'docs/enemies/native/sky-claw-controller-source.json').read_text()))

    def test_shared_explosion_and_regular_blast_use_distinct_native_allocators(self):
        record=json.loads((ROOT/'docs/enemies/native/sky-claw-controller-source.json').read_text())
        spans={int(s['address'],16):bytes.fromhex(s['bytes']) for s in record['spans']}
        helper=spans[0x84A462]
        self.assertEqual(bytes.fromhex('08A92322A28880'),helper[0x49:0x50])
        self.assertEqual(bytes.fromhex('22D38282'),helper[5:9])
        self.assertEqual(bytes.fromhex('22218382'),spans[0x84A445][:4])
        allocator=spans[0x8282D3]
        self.assertEqual(bytes.fromhex('A22819'),allocator[2:5])
        self.assertEqual(bytes.fromhex('692000'),allocator[12:15])
        self.assertEqual(bytes.fromhex('E0081D'),allocator[16:19])
        self.assertEqual(31,(0x1D08-0x1928)//32)


if __name__=='__main__':unittest.main()
