import hashlib
import json
import os
from pathlib import Path
import tempfile
import unittest
import extract_x1_slope_contact as source

ROM=Path(os.environ.get('XSHARP_TEST_ROM_X1',str(source.ROOT/'XSharp/Assets/ROMs/ShittyDash.mmx')))


class X1SlopeContactSourceTests(unittest.TestCase):
    def test_unreviewed_source_is_rejected(self):
        with tempfile.TemporaryDirectory() as directory:
            p=Path(directory)/'wrong.sfc';p.write_bytes(bytes(32768))
            with self.assertRaisesRegex(ValueError,'Unsupported'):source.extract(p)

    def test_retained_one_based_sampler_and_separate_slope_entries_have_pinned_bytes(self):
        data=json.loads((source.OUT/'ground-contact-source.json').read_text())
        self.assertEqual((source.OUT/'ground-contact-source.json').read_bytes(),(source.ROOT/'MegaEDXCore/Research/mmx1-slope-contact.json').read_bytes())
        self.assertTrue(data['retainedSpansEqualAcrossRevisions'])
        self.assertEqual(source.REV1,data['secondRevisionSha1'])
        self.assertEqual(['8496D3','8496EB','849733','849745','84977D','849781','849785','849789','8497CD','8497D1','8497D5','8497D9'],data['slopeEntries'])
        self.assertEqual(['84977A']*12,data['sideSlopeEntries'])
        raw=bytes.fromhex(data['spans'][0]['bytes'])
        self.assertIn(bytes.fromhex('A500290F1A850C'),raw)
        for row in data['spans']:
            raw=bytes.fromhex(row['bytes'])
            self.assertEqual(row['length'],len(raw));self.assertEqual(row['sha256'],hashlib.sha256(raw).hexdigest().upper())

    @unittest.skipUnless(ROM.is_file(),'Provide supported X1 USA source')
    def test_supported_source_regenerates_every_retained_byte(self):
        data=json.loads((source.OUT/'ground-contact-source.json').read_text())
        current=source.extract(ROM)
        self.assertEqual(data['spans'],current['spans']);self.assertEqual(data['slopeEntries'],current['slopeEntries'])
        self.assertEqual(data['sideSlopeEntries'],current['sideSlopeEntries'])

    def test_native_walking_fixture_regenerates_from_the_original_trace_and_imported_cells(self):
        data=json.loads((source.OUT/'ground-contact-fixture.json').read_text())
        self.assertEqual(data,source.fixture())
        self.assertEqual(35,len(data['frames']))
        self.assertEqual(159*256,next(r for r in data['frames'] if r['frame']==271)['y'])
        self.assertEqual(157*256,next(r for r in data['frames'] if r['frame']==275)['y'])



if __name__=='__main__':unittest.main()
