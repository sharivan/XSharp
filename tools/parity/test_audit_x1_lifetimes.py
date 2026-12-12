import csv
import gzip
import hashlib
import json
from pathlib import Path
import tempfile
import unittest
from audit_x1_lifetimes import Lifetimes, compare, native_actors, host_actors
from run_x1_penguin_begin_replay import (
    audit_lifetimes, verify_first_encounters, verify_gameplay,
    verify_normal_buster_flight, verify_axemax_clocks, verify_raybit_contacts)


class LifecycleTests(unittest.TestCase):
    def test_penguin_ending_placements_and_snow_shooter_projectile(self):
        root = Path(__file__).resolve().parents[2] / 'docs/parity/penguin-stage-ending/native'
        scene = gzip.decompress((root / 'scene.bin.gz').read_bytes())
        for frame, kind, x, y in [(0, 'Igloo', 4816, 890), (141, 'Snowball', 6463, 623),
                                  (191, 'SnowShooter', 6608, 555), (302, 'SnowShooterShot', 6750, 589)]:
            actors = native_actors(scene[frame*8192:(frame+1)*8192])
            self.assertIn((kind, x, y), [(k, px, py) for _, k, _, px, py in actors])


    def test_ending_reuses_the_same_snow_shooter_slot_without_a_gap(self):
        root = Path(__file__).resolve().parents[2] / 'docs/parity/penguin-stage-ending/native'
        scene = gzip.decompress((root / 'scene.bin.gz').read_bytes())
        trace = Lifetimes()
        for i in range(364, 367):
            actors = native_actors(scene[i*8192:(i+1)*8192])
            trace.update(i, (a for a in actors if a[0] == '0FE8'), (0, 0), i == 364)
        self.assertEqual([(a['kind'], a['x'], a['spawn'], a['active'], a['despawn']) for a in trace.records],
                         [('SnowShooter', 6750, None, None, 365), ('SnowShooter', 7085, 365, 366, None)])

    def test_ride_armor_dust_is_not_a_buster_impact(self):
        root = Path(__file__).resolve().parents[2] / 'docs/parity/penguin-stage-ride-armor/native'
        scene = gzip.decompress((root / 'scene.bin.gz').read_bytes())
        effects = [actor for actor in native_actors(scene[83*8192:84*8192]) if actor[0] in ('1948', '1968')]
        self.assertEqual([(a[1], a[3], a[4]) for a in effects],
                         [('effect/09/00', 4799, 862), ('effect/09/00', 4779, 862)])


    def test_penguin_gameplay_tracks_every_frame_and_rejects_shifted_events(self):
        root = Path(__file__).resolve().parents[2] / 'docs/parity/penguin-stage-begin'
        capture = root / 'gameplay'
        scene = gzip.decompress((root / 'native/scene.bin.gz').read_bytes())
        report = json.loads((capture / 'report.json').read_text())
        self.assertEqual(report['referenceSceneSha256'], hashlib.sha256(scene).hexdigest().upper())
        with (capture / 'comparison.csv').open(encoding='utf-8-sig') as stream:
            rows = list(csv.DictReader(stream))
        with tempfile.TemporaryDirectory() as temp:
            for snapshot in json.loads(gzip.decompress((capture / 'actors.json.gz').read_bytes())):
                (Path(temp) / f"{snapshot['frame']}.json").write_text(json.dumps(snapshot))
            lifetimes = audit_lifetimes(scene, temp, rows)
            self.assertEqual(json.loads((capture / 'actor-lifetimes.json').read_text()),
                             json.loads(json.dumps(lifetimes)))
            verify_gameplay(rows, report, lifetimes)
            verify_raybit_contacts(scene, temp)
            verify_axemax_clocks(scene, temp, regeneration_last=364, health_last=364)
            verify_normal_buster_flight(scene, temp)
            verify_first_encounters(scene, temp)
            landing = Path(temp) / '249.json'
            snapshot = json.loads(landing.read_text())
            pickup = next(a for a in snapshot['actors'] if a['type'] == 'SmallAmmoRecover' and a['Alive'])
            pickup['y'] += 1 / 256
            landing.write_text(json.dumps(snapshot))
            with self.assertRaisesRegex(ValueError, 'Pickup motion at 249'):
                verify_first_encounters(scene, temp)
            lifetimes['events']['active']['onlyXSharp'].append(['AxeMaxTrunkBase', 293])
            with self.assertRaisesRegex(ValueError, 'active onlyXSharp'):
                verify_gameplay(rows, report, lifetimes)
            lifetimes['events']['active']['onlyXSharp'].pop()
            lifetimes['events']['despawn']['onlyXSharp'].append(['BombBeenBomb', 824])
            with self.assertRaisesRegex(ValueError, 'despawn onlyXSharp'):
                verify_gameplay(rows, report, lifetimes)
            lifetimes['events']['despawn']['onlyXSharp'].pop()
            lifetimes['events']['spawn']['onlyOriginal'].append(['RayBit', 1176, 1193, 750])
            with self.assertRaisesRegex(ValueError, 'spawn onlyOriginal'):
                verify_gameplay(rows, report, lifetimes)
            rows[-1]['dx'] = '1'
            with self.assertRaisesRegex(ValueError, '991'):
                verify_gameplay(rows, report, lifetimes)

    def test_slot_reuse_and_camera_exit_are_not_confused_with_death(self):
        trace = Lifetimes()
        for frame, slot in enumerate([
            [(1, 'RayBit', True, 1, 2)],
            [(1, 'RayBit', True, 256, 2)],
            [(1, 'BombBeen', False, 300, 2)],
            [(1, 'BombBeen', True, 254, 2)],
            [],
        ]):
            trace.update(frame, slot, (0, 0), frame == 0)
        first, second = trace.records
        self.assertIsNone(first['spawn'])
        self.assertIsNone(first['active'])
        self.assertEqual((0, 2), (first['lastInside'], first['despawn']))
        self.assertEqual((2, 3, 4), (second['spawn'], second['active'], second['despawn']))

    def test_pending_and_removed_slots_have_distinct_boundaries(self):
        data = bytearray(8192)
        data[0xE68] = 1
        data[0xE68+10] = 0x51
        data[0xE68+5:0xE68+7] = (347).to_bytes(2, 'little')
        self.assertEqual([('0E68', 'RayBit', False, 347, 0)], list(native_actors(data)))
        actor = dict(Index=1, type='RayBit', Spawning=True, Alive=False, MarkedToRemove=False, x=347, y=0)
        snapshot = {'actors': [actor]}
        self.assertEqual([(1, 'RayBit', False, 347, 0)], list(host_actors(snapshot)))
        actor.update(Alive=True, Spawning=False, MarkedToRemove=True)
        self.assertEqual([], list(host_actors(snapshot)))

    def test_wrong_placement_and_missing_twin_cannot_cancel_out(self):
        ray = dict(kind='RayBit', x=347, y=1173, spawn=205, active=206, despawn=216)
        shot = dict(ray, kind='BusterLemon')
        result = compare([ray, shot, shot], [dict(ray, x=579), dict(shot, despawn=217)])
        self.assertEqual(1, result['spawn']['sameFrame'])
        self.assertEqual(0, result['despawn']['sameFrame'])
        self.assertEqual(3, result['despawn']['original'])
        self.assertEqual(2, result['despawn']['xsharp'])
