import json
import os
from pathlib import Path
import unittest
from extract_x1_tombot_source import ROOT,extract,render

class TombotSourceTests(unittest.TestCase):
    def test_unsupported_revision_is_rejected(self):
        with self.assertRaisesRegex(ValueError,'Unsupported X1'):extract(bytes(0x80000))

    def test_generator_receipt_retains_native_order_and_full_word_intervals(self):
        receipt=json.loads((ROOT/'docs/enemies/native/tombot-source.json').read_text(encoding='utf-8-sig'))
        source=receipt['igloo']
        self.assertEqual((60,288,288,384,96,6,156),tuple(source[k] for k in
            ['initialWait','initialBurst','cooldown','laterBurst','spawnInterval','globalActiveLimit','firstAttempt']))
        self.assertIn('Shared native body',receipt['implementation']['tombot'])
        self.assertIn('80F42F',[row['address'] for row in receipt['source']])

    def test_runtime_tables_match_retained_source_without_rom_or_host(self):
        receipt=json.loads((ROOT/'docs/enemies/native/tombot-source.json').read_text(encoding='utf-8-sig'))
        self.assertEqual((ROOT/'XSharpShared/Engine/Enemies/X1/X1TombotData.g.cs').read_text(encoding='utf-8-sig'),render(receipt))

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'),'Provide the supported X1 ROM')
    def test_supported_rom_regenerates_the_exact_receipt(self):
        result=extract(Path(os.environ['XSHARP_TEST_ROM_X1']).read_bytes())
        expected=json.loads((ROOT/'docs/enemies/native/tombot-source.json').read_text(encoding='utf-8-sig'))
        self.assertEqual(expected,result)

if __name__=='__main__':unittest.main()
