import csv
import gzip
import hashlib
import json
import shutil
import tempfile
from pathlib import Path
import unittest
from run_x1_penguin_begin_replay import verify_contract, verify_raybit_contacts, verify_axemax_clocks, verify_normal_buster_flight

ROOT = Path(__file__).resolve().parents[2]/'docs/parity/penguin-stage-begin/engine'


class PenguinBeginContractTests(unittest.TestCase):
    def test_normal_buster_flight_matches_all_retained_preimpact_states_and_rejects_corruption(self):
        milestone = ROOT.parent / 'basic-buster-fix'
        receipt = json.loads((milestone / 'validation.json').read_text())
        for relative, expected in receipt['artifacts'].items():
            self.assertEqual(expected, hashlib.sha256((milestone / relative).read_bytes()).hexdigest().upper(), relative)
        with (milestone / 'engine/comparison.csv').open(encoding='utf-8-sig') as stream:
            rows = list(csv.DictReader(stream))
        report = json.loads((milestone / 'engine/report.json').read_text())
        verify_contract(rows, report, motion_last=403, velocity_last=405, camera_last=403)
        self.assertEqual(406, report['firstVelocity'])
        current = milestone / 'engine/actors'
        scene = gzip.decompress((ROOT.parent / 'native/scene.bin.gz').read_bytes())
        verify_normal_buster_flight(scene, current)
        for field in ('x', 'y', 'vx', 'vy'):
            with self.subTest(field=field), tempfile.TemporaryDirectory() as temporary:
                target = Path(temporary) / 'actors'; shutil.copytree(current, target)
                path = target / '205.json'; data = json.loads(path.read_text())
                next(a for a in data['actors'] if a['type'] == 'BusterLemon')[field] += 0.25
                path.write_text(json.dumps(data))
                with self.assertRaisesRegex(ValueError, field): verify_normal_buster_flight(scene, target)

    def test_axemax_receipt_preserves_its_exact_reviewed_evidence_bytes(self):
        root=ROOT.parent/'axemax-fix'
        receipt=json.loads((root/'validation.json').read_text())
        for relative,expected in receipt['artifacts'].items():
            self.assertEqual(expected,hashlib.sha256((root/relative).read_bytes()).hexdigest().upper(),relative)

    def test_axemax_repair_protects_extended_motion_and_actual_controller_prefixes(self):
        current=ROOT.parent/'axemax-fix/engine'
        with (current/'comparison.csv').open(encoding='utf-8-sig') as stream:rows=list(csv.DictReader(stream))
        report=json.loads((current/'report.json').read_text())
        verify_contract(rows,report,motion_last=403,velocity_last=404,camera_last=403)
        self.assertEqual(404,report['firstPosition']);self.assertEqual(405,report['firstVelocity'])
        scene=gzip.decompress((ROOT.parent/'native/scene.bin.gz').read_bytes())
        verify_axemax_clocks(scene,current/'actors')
        rows[400-158]['dx']='1'
        with self.assertRaisesRegex(ValueError,'400.*dx'):verify_contract(rows,report,motion_last=403,velocity_last=404,camera_last=403)

    def test_axemax_clock_or_admission_corruption_is_rejected_without_certifying_later_contact(self):
        current=ROOT.parent/'axemax-fix/engine/actors'
        scene=gzip.decompress((ROOT.parent/'native/scene.bin.gz').read_bytes())
        for frame,actor_type,field,value,message in [(292,'AxeMax','Spawning',False,'admission'),
            (323,'AxeMaxLumberjack','nativePhase',2,'nativePhase'),(330,'AxeMaxLumberjack','nativeActionTimer',99,'nativeActionTimer'),
            (336,'AxeMaxTrunkBase','nativeRegenerationTimer',16,'regeneration'),(330,'AxeMaxLumberjack','health',4,'HP')]:
            with self.subTest(field=field),tempfile.TemporaryDirectory() as temporary:
                target=Path(temporary)/'actors';shutil.copytree(current,target);p=target/f'{frame}.json';data=json.loads(p.read_text())
                actor=next(a for a in data['actors'] if a['type']==actor_type and a['Index'] in (8,9,10));actor[field]=value
                p.write_text(json.dumps(data))
                with self.assertRaisesRegex(ValueError,message):verify_axemax_clocks(scene,target)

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
        verify_contract(self.rows, self.report, motion_last=270, rng_last=215)
        self.assertEqual('-256', next(r for r in self.rows if r['frame']=='271')['dy'])
        self.assertFalse(self.report['automaticWholeSceneParity'])

    def test_regressed_subpixel_position_or_walking_state_is_not_hidden_by_later_frames(self):
        self.rows[1]['y_residue']='1'
        with self.assertRaisesRegex(ValueError, '159.*y_residue'):
            verify_contract(self.rows, self.report, motion_last=270, rng_last=215)
        self.rows[1]['y_residue']='0'; self.rows[1]['xsharp_state']='STAND'
        with self.assertRaisesRegex(ValueError, '159.*transition'):
            verify_contract(self.rows, self.report, motion_last=270, rng_last=215)

    def test_velocity_or_source_assistance_cannot_be_mislabeled_as_the_validated_contract(self):
        self.rows[200]['dvx']='1'
        with self.assertRaisesRegex(ValueError, 'velocity'):
            verify_contract(self.rows, self.report, motion_last=270, rng_last=215)
        self.rows[200]['dvx']='0'; self.report['nativeCadenceAssistance']=True
        with self.assertRaisesRegex(ValueError, 'unassisted'):
            verify_contract(self.rows, self.report, motion_last=270, rng_last=215)

    def test_slope_repair_evidence_keeps_pinned_bytes_and_original_log_lifecycle(self):
        root=ROOT.parent
        receipt=json.loads((root/'ground-contact-validation.json').read_text())
        for relative,expected in receipt['artifacts'].items():
            self.assertEqual(expected,hashlib.sha256((root/relative).read_bytes()).hexdigest().upper(),relative)
        raw=gzip.decompress((root/'native/scene.bin.gz').read_bytes())
        logs=json.loads((root/'slope-fix/native-log-retirement.json').read_text())
        self.assertEqual(logs['rawSha256'],hashlib.sha256(raw).hexdigest().upper())
        for row in logs['slots']:
            at=row['frame']*8192+int(row['slot'],16)
            self.assertEqual(bytes.fromhex(row['bytes']),raw[at:at+64])
        for slot in ('1468','14A8'):
            row=next(r for r in logs['slots'] if r['frame']==338 and r['slot']==slot)
            self.assertEqual('00000000',row['lifecyclePrefix'])
            self.assertEqual(128,row['healthByte'])

    def test_repaired_production_prefix_protects_every_motion_result_through380(self):
        current=ROOT.parent/'slope-fix/engine'
        with (current/'comparison.csv').open(encoding='utf-8-sig') as stream:
            rows=list(csv.DictReader(stream))
        report=json.loads((current/'report.json').read_text())
        verify_contract(rows,report,rng_last=215)
        self.assertEqual(381,report['firstPosition'])
        rows[379-158]['dy']='1'
        with self.assertRaisesRegex(ValueError,'379.*dy'):
            verify_contract(rows,report,rng_last=215)

    def test_native_drop_repair_protects_the_rng_prefix_through419(self):
        current=ROOT.parent/'raybit-fix/engine'
        with (current/'comparison.csv').open(encoding='utf-8-sig') as stream:
            rows=list(csv.DictReader(stream))
        report=json.loads((current/'report.json').read_text())
        verify_contract(rows,report)
        self.assertEqual(420,report['firstRng'])
        rows[418-158]['xsharp_rng']='0'
        with self.assertRaisesRegex(ValueError,'418.*RNG'):
            verify_contract(rows,report)

    def test_raybit_followup_retains_the_exact_reviewed_evidence_bytes(self):
        root=ROOT.parent/'raybit-fix'
        receipt=json.loads((root/'validation.json').read_text())
        for relative,expected in receipt['artifacts'].items():
            self.assertEqual(expected,hashlib.sha256((root/relative).read_bytes()).hexdigest().upper(),relative)

    def test_native_raybit_admission_damage_phase_and_facing_are_checked(self):
        root=ROOT.parent
        scene=gzip.decompress((root/'native/scene.bin.gz').read_bytes())
        source=root/'raybit-fix/engine/actors'
        verify_raybit_contacts(scene,source)
        for frame,field,value,message in [(205,'Spawning',False,'lifecycle'),
                                          (211,'health',4,'HP'),
                                          (211,'nativePhase',4,'phase'),
                                          (211,'direction','RIGHT','facing')]:
            with self.subTest(field=field), tempfile.TemporaryDirectory() as temporary:
                target=Path(temporary)/'actors'
                shutil.copytree(source,target)
                path=target/f'{frame}.json'
                data=json.loads(path.read_text())
                actor=next(a for a in data['actors'] if a['type']=='RayBit' and a['x']==347 and a['y']==1173)
                actor[field]=value
                path.write_text(json.dumps(data),encoding='utf-8')
                with self.assertRaisesRegex(ValueError,message):
                    verify_raybit_contacts(scene,target)


if __name__ == '__main__':
    unittest.main()
