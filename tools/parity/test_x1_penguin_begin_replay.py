import csv
import gzip
import hashlib
import json
from pathlib import Path
import unittest
from run_x1_penguin_begin_replay import verify_contract

ROOT = Path(__file__).resolve().parents[2]/'docs/parity/penguin-stage-begin/engine'


class PenguinBeginContractTests(unittest.TestCase):
    def setUp(self):
        with (ROOT/'comparison.csv').open(encoding='utf-8-sig') as stream:
            self.rows = list(csv.DictReader(stream))
        self.report = json.loads((ROOT/'report.json').read_text())

    def test_retained_source_and_reports_preserve_their_pinned_bytes(self):
        root=ROOT.parent
        receipt=json.loads((root/'validation.json').read_text())
        for relative,expected in receipt['artifacts'].items():
            self.assertEqual(expected,hashlib.sha256((root/relative).read_bytes()).hexdigest().upper(),relative)
        raw=gzip.decompress((root/'native/scene.bin.gz').read_bytes())
        metadata=json.loads((root/'native/metadata.json').read_text())
        self.assertEqual(992*8192,len(raw))
        self.assertEqual(metadata['scene_sha256'],hashlib.sha256(raw).hexdigest().upper())

    def test_retained_production_prefix_keeps_its_bounds_and_excludes_the_later_discrepancy(self):
        verify_contract(self.rows, self.report)
        self.assertEqual('-256', next(r for r in self.rows if r['frame']=='271')['dy'])
        self.assertFalse(self.report['automaticWholeSceneParity'])

    def test_regressed_subpixel_position_or_walking_state_is_not_hidden_by_later_frames(self):
        self.rows[1]['y_residue']='1'
        with self.assertRaisesRegex(ValueError, '159.*y_residue'):
            verify_contract(self.rows, self.report)
        self.rows[1]['y_residue']='0'; self.rows[1]['xsharp_state']='STAND'
        with self.assertRaisesRegex(ValueError, '159.*transition'):
            verify_contract(self.rows, self.report)

    def test_velocity_or_source_assistance_cannot_be_mislabeled_as_the_validated_contract(self):
        self.rows[200]['dvx']='1'
        with self.assertRaisesRegex(ValueError, 'velocity'):
            verify_contract(self.rows, self.report)
        self.rows[200]['dvx']='0'; self.report['nativeCadenceAssistance']=True
        with self.assertRaisesRegex(ValueError, 'unassisted'):
            verify_contract(self.rows, self.report)


if __name__ == '__main__':
    unittest.main()
