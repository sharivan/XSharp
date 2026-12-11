import gzip
import hashlib
import json
import os
from pathlib import Path
import tempfile
import unittest
import extract_x1_axemax_source as source

class AxeMaxSourceTests(unittest.TestCase):
    def test_declared_input_clock_fixture_regenerates_from_the_retained_native_capture(self):
        raw=gzip.decompress((source.ROOT/'docs/parity/penguin-stage-begin/native/scene.bin.gz').read_bytes())
        expected=json.loads((source.ROOT/'docs/enemies/native/axemax-penguin-window.json').read_text())
        self.assertEqual(expected,source.extract_window(raw))
        with self.assertRaisesRegex(ValueError,'capture'):source.extract_window(bytes(8192))

    def test_revisions_keep_distinct_body_and_projectile_entries_and_identical_scripts(self):
        path=source.ROOT/'MegaEDXCore/Research/mmx1-axemax.json'
        self.assertNotIn(b'\r',path.read_bytes())
        data=json.loads(path.read_text())
        self.assertEqual('mmx1-axemax-research-v1',data['schema'])
        self.assertEqual([source.USA,source.REV1],[v['romSha1'] for v in data['variants']])
        self.assertEqual(data['variants'][0]['script'],data['variants'][1]['script'])
        for row,body,log in zip(data['variants'],['81D023','81D033'],['81B187','81B191']):
            self.assertEqual(7,len(row['spans']))
            self.assertEqual(body,row['spans'][0]['address']);self.assertEqual(log,row['spans'][1]['address'])
            for span in row['spans']:
                raw=bytes.fromhex(span['bytes'])
                self.assertEqual(span['length'],len(raw));self.assertEqual(span['sha256'],hashlib.sha256(raw).hexdigest().upper())

    def test_unknown_rom_is_rejected_before_source_publication(self):
        with tempfile.TemporaryDirectory() as directory:
            p=Path(directory)/'wrong.sfc';p.write_bytes(bytes(32768))
            with self.assertRaisesRegex(ValueError,'revision'):source.extract(p)

    @unittest.skipUnless((source.ROOT/'XSharp/Assets/ROMs/ShittyDash.mmx').is_file(),'Supported local source ROM unavailable')
    def test_supported_rom_regenerates_the_retained_primary_packet(self):
        rom=Path(os.environ.get('XSHARP_TEST_ROM_X1',source.ROOT/'XSharp/Assets/ROMs/ShittyDash.mmx'))
        data=json.loads((source.ROOT/'MegaEDXCore/Research/mmx1-axemax.json').read_text())
        self.assertEqual(data['variants'][0],source.extract(rom))

if __name__=='__main__':unittest.main()
