import json
import os
from pathlib import Path
import unittest
from extract_x1_sky_claw_source import ROOT,extract,render
from annotated_routines import load_game
from native_probe import Probe


class SkyClawSourceTests(unittest.TestCase):
    @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Provide supported X1 ROM')
    def test_capture_placement_uses_player_facing_and_preserves_both_actors_fractions(self):
        image = load_game("X1")
        for carrier in (0, 0x40):
            for facing in (0, 0x40):
                for health in (0, 0x80, 0x90):
                    with self.subTest(carrier=carrier, facing=facing, health=health):
                        body, player = 0x0E28, 0x0BA8
                        p = Probe(image, d=body, db=0x86)
                        p.put(body + 4, 404 * 256 + 211, 3)
                        p.put(body + 7, 1650 * 256 + 12, 3)
                        p.put(body + 15, 0x81)
                        p.put(body + 17, carrier)
                        p.put(player + 4, 404 * 256 + 37, 3)
                        p.put(player + 7, 1668 * 256 + 91, 3)
                        p.put(player + 17, facing)
                        p.put(player + 25, 0xFF)
                        p.put(player + 39, health)
                        p.run(0x87C6B1, limit=32)
                        placed = bool(health & 127)
                        self.assertEqual(0x87C6D0 in p.trace, placed)
                        self.assertEqual(p.word(player + 5), (398 if facing else 410) if placed else 404)
                        self.assertEqual(p.word(player + 8), 1666 if placed else 1668)
                        self.assertEqual(p.byte(player + 25), 1 if placed else 0xFF)
                        self.assertEqual((p.byte(player + 4), p.byte(player + 7)), (37, 91))
                        self.assertEqual((p.byte(body + 4), p.byte(body + 7)), (211, 12))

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
