"""Exercise retained X1 Rev 1 low WRAM and deliberately incomplete diagnostic rows."""
import gzip
import hashlib
import json
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

from verified_movies import ROOT
from movie_scene_x1_inventory import snapshot
from audit_x1_inventory import Inventory, audit


def actor(index, kind, slot=0, parent=None):
    return dict(index=index, type='XSharp.Engine.Entities.' + kind, slot=slot, visible=True,
                position=[0, 0], velocity=[0, 0], health=0, animation=None,
                state=dict(alive=True, spawning=False, removing=False, parent=parent, player=None))


def host(*actors):
    return dict(frame=0, inputs=0, input=None, movieSha256='a'*64, core='BSNESv115+',
                complete=False, assisted=False, unmapped=['inactive slots'], player=None, camera=None,
                entities={f"entity:{a['index']}:1": a for a in actors},
                other=dict(level=dict(game='X1', stage=7, checkpoint=1), rng=0,
                           timing=dict(engineFrame=0, freeze=False), triggers={}))


def result(raw, *actors, **parts):
    check = Inventory()
    check.observe(0, dict(host(*actors), **parts), raw)
    return check.report()


class X1NativeInventoryTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        def reference(prefix):
            path = ROOT / 'docs/parity'
            body = gzip.decompress((path / (prefix + 'scene.bin.gz')).read_bytes())
            metadata = json.loads((path / (prefix + 'metadata.json')).read_text(encoding='utf-8-sig'))
            assert metadata['scene_bytes_per_frame'] == 8192
            assert hashlib.sha256(body).hexdigest() == metadata['scene_sha256'].lower()
            assert len(body) == (metadata['frames'] + 1) * 8192
            return lambda i: body[i*8192:(i+1)*8192]
        cls.wall = staticmethod(reference('x1-collision-regression/native-'))
        cls.ice = staticmethod(reference('iceless/native/'))

    def test_scheduler_covers_each_record_once_including_nonstandard_slots(self):
        scene = snapshot(self.wall(0))
        self.assertEqual(110, len(scene['slots']))
        self.assertEqual(0xBA8, scene['player']['address'])
        self.assertEqual(2, scene['player']['phase'])
        self.assertEqual(0, self.wall(0)[0xBA8])
        self.assertTrue(scene['slots'][0xC78]['occupied'])
        for address in (0xC38, 0xC58, 0xC98, 0xDF8, 0xE18, 0x1DF8):
            self.assertFalse(scene['slots'][address]['occupied'])
        self.assertIsNone(scene['slots'][0xC78]['pending'])
        with self.assertRaises(ValueError):
            snapshot(self.wall(0)[:-1])

    def test_retained_tortoise_links_are_not_living_actors(self):
        entries = snapshot(self.wall(0))['slots']
        for address, index in zip((0xEA8, 0xEE8, 0xF28), (22, 25, 28)):
            slot = entries[address]
            self.assertFalse(slot['occupied'])
            self.assertIsNone(slot['placementIndex'])
            self.assertEqual(0x5B, slot['retained']['selector'])
            self.assertEqual(0xFA02 + 5 * index, slot['retained']['word0C'])
        self.assertEqual(31, entries[0xE68]['placementIndex'])
        self.assertTrue(entries[0xE68]['sleeping'])
        self.assertEqual([1408 << 16, (4480 << 16) + 32768], entries[0xE68]['position'])

    def test_elevator_gate_has_half_open_bounds_independent_of_draw_request(self):
        for x, y, asleep in ((-64, -64, False), (319, 287, False), (-65, 10, True),
                             (320, 10, True), (10, 288, True), (10, -65, True)):
            raw = bytearray(self.wall(0))
            raw[0x1E4D:0x1E4F] = (1408 - x).to_bytes(2, 'little')
            raw[0x1E50:0x1E52] = (4480 - y).to_bytes(2, 'little')
            self.assertEqual(asleep, snapshot(raw)['slots'][0xE68]['sleeping'])

    def test_holds_are_separate_from_pending_and_exemptions(self):
        at = snapshot(self.ice(229))
        self.assertEqual([1]*6, at['controllers']['dispatchHolds'])
        platform, heart, line = (at['slots'][s] for s in (0xEA8, 0x1628, 0x1D08))
        self.assertTrue(platform['pending'] and platform['restricted'])
        self.assertTrue(heart['occupied'] and not heart['sleeping'])
        self.assertEqual(6, heart['action'])
        self.assertTrue(line['sleeping'] and not line['pending'])
        self.assertEqual(53, line['placementIndex'])
        self.assertEqual([7, 8], line['values'])
        self.assertIsNone(line['drawBit'])
        self.assertFalse(snapshot(self.ice(318))['slots'][0xEA8]['pending'])

    def test_pending_camera_lock_keeps_marker_then_repurposes_coordinates(self):
        for address, marker in ((0x1D18, 24), (0x1D28, 26)):
            pending = snapshot(self.wall(620))['slots'][address]
            active = snapshot(self.wall(621))['slots'][address]
            self.assertEqual(marker, pending['placementIndex'])
            self.assertTrue(pending['pending'])
            self.assertIsNotNone(pending['position'])
            self.assertFalse(active['pending'])
            self.assertIsNone(active['position'])
            self.assertTrue(active['regionPointer'])

    def test_mutable_child_scratch_and_placement_pointer_cannot_establish_ownership(self):
        raw = bytearray(self.ice(400))
        entries = snapshot(raw)['slots']
        self.assertEqual(0xEA8, entries[0xEE8]['parentSlot'])
        self.assertIsNone(entries[0xEE8]['placementIndex'])
        self.assertIsNone(entries[0x1428]['parentSlot'])
        self.assertEqual(0xEE8, int.from_bytes(raw[0x1428+51:0x1428+53], 'little'))
        self.assertEqual(49, entries[0xEA8]['placementIndex'])
        raw[0xEA8+53] = 0
        self.assertIsNone(snapshot(raw)['slots'][0xEE8]['parentSlot'])
        raw[0xEA8+53] = 1
        raw[0xEA8+51] ^= 1
        self.assertIsNone(snapshot(raw)['slots'][0xEE8]['parentSlot'])

    def test_player_needs_the_real_controller_and_an_active_phase(self):
        raw = bytearray(self.wall(0))
        self.assertEqual(1, result(raw)['metrics']['player.position']['unavailable'])
        x = actor(1, 'Player')
        x['position'] = snapshot(raw)['player']['position']
        x['state'].update(player=dict(controllerName='STAND', controllerVelocity=[0, 0]))
        self.assertEqual(1, result(raw, player=x)['metrics']['player.position']['equal'])
        x['position'][1] += 1
        self.assertEqual(1, result(raw, player=x)['metrics']['player.position']['different'])
        x['type'] = 'example.Player'
        self.assertEqual(1, result(raw, player=x)['metrics']['player.position']['unavailable'])
        x['type'] = 'XSharp.Engine.Entities.Player'
        raw[0xBA9] = 0
        self.assertEqual(1, result(raw, player=x)['metrics']['player.position']['unavailable'])

    def test_managed_parent_needs_two_unique_live_owners(self):
        platform = actor(57, 'Objects.HoverPlatform', 0xEA8)
        gun = actor(137, 'Enemies.TurnCannon.TurnCannon', 0xEE8, parent=57)
        raw = self.ice(400)

        def metric(*actors):
            return result(raw, *actors)['metrics']['TurnCannon.parentIndex']
        self.assertEqual(1, metric(gun, platform)['equal'])
        gun['state']['parent'] = 73
        self.assertEqual(1, metric(gun, platform)['different'])
        self.assertEqual(1, metric(gun)['unavailable'])
        gun['state']['parent'] = True
        self.assertEqual(1, metric(gun, platform)['unavailable'])
        gun['state']['parent'] = 57
        clone = actor(58, 'Objects.HoverPlatform', 0xEA8)
        self.assertEqual(1, metric(gun, platform, clone)['unavailable'])
        platform['state']['removing'] = True
        self.assertEqual(1, metric(gun, platform)['unavailable'])

    def test_hidden_active_effect_is_not_assigned_to_an_unlinked_entity(self):
        dust = actor(137, 'Effects.X1DashDust')
        dust['visible'] = False
        raw = self.ice(83)
        native = snapshot(raw)['slots'][0x1928]
        self.assertFalse(native['drawBit'])
        dust['position'] = native['position']
        self.assertEqual(1, result(raw, dust)['families']['X1DashDust']['links']['unlinked'])
        dust['ownedSlots'] = [0x1928]
        self.assertEqual(1, result(raw, dust)['families']['X1DashDust']['links']['matched'])

    def test_restricted_vehicle_has_no_negative_activity_escape_and_shot_is_not_counted_twice(self):
        raw = bytearray(8192)
        raw[0xE18] = raw[0x1228] = 0x81
        raw[0xE26] = 128
        raw[0x1F13:0x1F16] = bytes([1, 1, 1])
        slots = snapshot(raw)['slots']
        self.assertTrue(slots[0xE18]['restricted'])
        self.assertTrue(slots[0xE18]['drawBit'])
        self.assertFalse(slots[0x1228]['restricted'])
        self.assertTrue(slots[0x1228]['restrictedRevisit'])
        self.assertEqual(1, result(raw)['pools']['shot']['occupied'])
        self.assertEqual(0, result(raw)['pools']['item']['occupied'])

    def test_native_pose_record_does_not_become_an_extra_managed_player(self):
        raw = self.wall(0)
        overlay = snapshot(raw)['slots'][0xC78]
        self.assertEqual(0x5F, overlay['sheet'])
        self.assertEqual(2, overlay['parameter'])
        self.assertIsNone(overlay['parentSlot'])
        stats = result(raw)
        self.assertEqual(1, stats['families']['final/$00']['links']['unsupportedPool'])
        self.assertEqual(1, stats['metrics']['player.position']['unavailable'])

    def test_raw_heart_action_and_saved_action_must_both_match(self):
        x = actor(1, 'Player')
        held = dict(heartHold=True, savedControllerName='GOING_UP')
        x['state']['player'] = dict(controllerName='HEART_HOLD', x1=held)
        raw = bytearray(self.ice(229))
        stats = result(raw, player=x)['metrics']
        self.assertEqual(1, stats['player.controllerFamily']['equal'])
        self.assertEqual(1, stats['player.savedFamily']['equal'])
        held['savedControllerName'] = 'FALL'
        self.assertEqual(1, result(raw, player=x)['metrics']['player.savedFamily']['different'])
        raw[0xC16] = 0
        self.assertEqual(1, result(raw, player=x)['metrics']['player.savedFamily']['unavailable'])

    def test_contact_and_kick_clocks_are_distinct_from_the_managed_state_name(self):
        x = actor(1, 'Player')
        x['state']['player'] = dict(controllerName='WALL_SLIDE', wallJumpAge=1)
        stats = result(self.ice(129), player=x)['metrics']
        self.assertEqual(1, stats['player.kickAge']['equal'])
        self.assertEqual('WALL_SLIDE', stats['player.controllerFamily']['firstDifference']['managed'])
        self.assertEqual(1, stats['player.contact']['unavailable'])
        for step, age in ((130, 2), (133, 5), (134, 6), (141, 13)):
            self.assertEqual(age, snapshot(self.ice(step))['player']['kickAge'])
        x['state']['player'] = dict(controllerName='WALL_JUMP', wallJumpAge=1, x1=dict(kickSubstate=0))
        self.assertEqual(1, result(self.ice(129), player=x)['metrics']['player.step']['equal'])
        self.assertEqual(1, result(self.ice(130), player=x)['metrics']['player.step']['different'])
        x['state']['player']['wallJumpAge'] = 2
        self.assertEqual(1, result(self.ice(129), player=x)['metrics']['player.kickAge']['different'])

    def test_mobile_cannon_script_tracks_native_command_split_without_requiring_drawing(self):
        gun = actor(137, 'Enemies.TurnCannon.TurnCannon', 0xEE8, parent=57)
        gun['visible'] = False
        for frame, tick in ((366, 48), (367, 0), (398, 31), (399, 32), (400, 33), (404, 37)):
            gun['animation'] = dict(frame=tick, timer=99,
                                    name='TurningToShotDiagonallyMobile' if frame == 366 else
                                    'ShootingDiagonallyMobile')
            stats = result(self.ice(frame), gun)['metrics']
            self.assertEqual(1, stats['TurnCannon.mobilePose']['equal'])
            self.assertEqual(1, stats['TurnCannon.parentIndex']['unavailable'])
        gun['animation']['frame'] = 38
        self.assertEqual(1, result(self.ice(404), gun)['metrics']['TurnCannon.mobilePose']['different'])

    def test_frame_dump_and_vacant_interval_do_not_claim_linked_owners(self):
        inventory = Inventory(details=True, frame=1)
        for frame in range(2):
            inventory.observe(frame, dict(host(), frame=frame), self.wall(frame))
        data = inventory.report()
        self.assertEqual(1, data['intervals']['0EA8'][0]['end'])
        self.assertEqual('vacant', data['intervals']['0EA8'][0]['record']['outcome'])
        self.assertEqual(1, data['sample']['frame'])
        self.assertEqual(110, len(data['sample']['native']['slots']))
        self.assertFalse(data['wholeSceneParity'])

    def test_unrelated_owners_must_not_share_an_index_or_an_invalid_key(self):
        gun = actor(137, 'Enemies.TurnCannon.TurnCannon', 0xEE8, parent=57)
        for key in ('entity:137:2', 'entity:138:2', 'entity:137:0'):
            row = host(gun)
            row['entities'][key] = dict(gun)
            with self.assertRaises(ValueError):
                Inventory().observe(0, row, self.ice(400))

    def test_setup_camera_and_invalid_bounds_are_unavailable(self):
        raw = bytearray(self.ice(0))
        current = snapshot(raw)['controllers']
        camera = dict(position=current['camera'], bounds=current['bounds'], requestedBounds=None)
        data = result(raw, camera=camera)['metrics']
        self.assertEqual(1, data['camera.bounds']['equal'])
        self.assertEqual(1, data['camera.requestedBounds']['unavailable'])
        raw[0x1E56:0x1E58] = b'\xff\xff'
        self.assertEqual(1, result(raw, camera=camera)['metrics']['camera.bounds']['unavailable'])
        raw[0x1E49] = 0
        self.assertEqual(1, result(raw, camera=camera)['metrics']['camera.position']['unavailable'])

    def test_observer_rejects_assisted_and_false_complete_rows(self):
        for change in (dict(assisted=True), dict(complete=True), dict(unmapped=[]), dict(frame=False)):
            with self.subTest(change=change), self.assertRaises(ValueError):
                Inventory().observe(0, dict(host(), **change), self.wall(0))

    def test_partial_receipt_digests_and_identity_are_required(self):
        raw = self.ice(0)
        row = host()
        line = json.dumps(row).encode() + b'\n'
        receipt = dict(status='compared', game='x1', movieSha256=row['movieSha256'], core=row['core'],
                       romSha1='C65216760BA99178100A10D98457CF11496C2097', inputs=0, observedStates=1,
                       comparedStates=1, wholeSceneParity=False, traceSha256=hashlib.sha256(line).hexdigest(),
                       sceneSha256=hashlib.sha256(raw).hexdigest())
        with TemporaryDirectory() as path:
            trace, scene = Path(path) / 'trace.gz', Path(path) / 'scene.bin'
            trace.write_bytes(gzip.compress(line))
            scene.write_bytes(raw)
            data = audit(trace, scene, receipt)
            self.assertEqual(1, data['states'])
            self.assertFalse(data['wholeSceneParity'])
            for change in (dict(game='x2'), dict(core='different'), dict(observedStates=0),
                           dict(sceneSha256='0'*64), dict(traceSha256='0'*64), dict(wholeSceneParity=True)):
                with self.subTest(change=change), self.assertRaises(ValueError):
                    audit(trace, scene, dict(receipt, **change))
            scene.write_bytes(raw + b'!')
            with self.assertRaises(ValueError):
                audit(trace, scene, receipt)


if __name__ == '__main__':
    unittest.main()
