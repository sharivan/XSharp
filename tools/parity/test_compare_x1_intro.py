import csv
import gzip
import json
from pathlib import Path
import unittest

from compare_x1_intro import (SIZE, audio_transfers, audit_arrival, audit_arrival_effects, audit_bomb_motion, audit_charge,
                              audit_graphics, audit_jump_guns, audit_splitters,
                              audit_trace, audit_video_holds, capture_motion, check_continuation, check_regressions,
                              check_transfer_ticks, compare)


class IntroTests(unittest.TestCase):
    def setUp(self):
        self.scene = bytearray(2 * SIZE)
        self.native = [None, dict(x=256, y=512, vx=0, vy=0, state=0, camera_x=1, camera_y=2, health=132, rng=3)]
        self.row = dict(frame=1, x65536=65536, y65536=131072, vx65536=0, vy65536=0,
                        cameraX=1, cameraY=2, hp=4, rng=3, state='STAND', alive='True', actors='')
        self.trace = dict(clip=3, frame=1, entities=[])

    def test_opening_and_bomb_carrier_require_every_sample(self):
        receipt = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/slot-replay.json'
        report = json.loads(receipt.read_bytes())
        check_regressions(report)
        for clip, group, key in [(0, 'opening', 'samples'), (0, 'opening', 'forcedBlank'),
                                 (0, 'opening', 'enabled'), (0, 'exact', 'crusherImage'),
                                 (0, 'exact', 'crusherHeadVisibility'), (2, 'exact', 'bombCarrierState'),
                                 (2, 'exact', 'bombCarrierImage'), (2, 'exact', 'bombCarrierMotion'),
                                 (0, 'exact', 'hpDropDraw'), (5, 'exact', 'hpDropPose'),
                                 (3, 'exact', 'airPose'), (5, 'exact', 'busterSlotState'),
                                 (0, 'exact', 'carDrawState'), (4, 'exact', 'roadChassisState'),
                                 (5, 'exact', 'requestPose'), (6, 'exact', 'vilePoseState'),
                                 (1, 'exact', 'lockState'), (2, 'exact', 'lockPresent'),
                                 (3, 'exact', 'cameraEventState'), (4, 'exact', 'cameraEventPresent'),
                                 (2, 'exact', 'cameraRecordState'), (4, 'exact', 'cameraRecordPresent'),
                                 (0, 'exact', 'splitterSidePresent'), (3, 'exact', 'splitterSideState'),
                                 (4, 'exact', 'carrierSlotPresent'), (5, 'exact', 'carrierSlotState'),
                                 (6, 'exact', 'rescueShotPresent'), (6, 'exact', 'rescueShotState'),
                                 (6, 'exact', 'stunShotPresent'), (6, 'exact', 'stunShotState'),
                                 (2, 'exact', 'checkpointSlotState'), (2, 'exact', 'checkpointSlotPresent'),
                                 (4, 'exact', 'carrierApproach'), (5, 'exact', 'carrierPulse'),
                                 (6, 'exact', 'carrierAudioState'),
                                 (5, 'exact', 'standPose'), (6, 'exact', 'standPresent'),
                                 (6, 'exact', 'vilePoseDrawFlag'),
                                 (4, 'exact', 'semiDraw'), (6, 'exact', 'trafficEffectState'),
                                 (0, 'exact', 'trafficEffectVisible'), (0, 'exact', 'busterSlots'),
                                 (2, 'exact', 'walkPose'), (5, 'exact', 'walkPresent'),
                                 (4, 'exact', 'hurtPulseVisible'), (6, 'exact', 'hurtPulseState')]:
            with self.subTest(key=key):
                target = report['clips'][clip]['runs']['transfers0'][group]
                target[key] -= 1
                with self.assertRaises(ValueError):
                    check_regressions(report)
                target[key] += 1

    def test_dialogue_regressions_include_both_clocks_and_invisible_speakers(self):
        receipt = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/slot-replay.json'
        report = json.loads(receipt.read_bytes())
        check_regressions(report)
        runs = report['clips'][6]['runs']
        # Before the line-length correction, Start disguised the extra
        # glyph only on the transfer clock. Test the actual batch as well.
        for run, group, field, wrong in [('transfers0', 'warning', 'batch', 2),
                                         ('transfers6', 'exact', 'portraitActors', 443),
                                         ('transfers0', 'exact', 'zeroPresentation', 1416),
                                         ('transfers6', 'exact', 'rescueCell', 1862),
                                         ('paced4', 'warning', 'page', 1177),
                                         ('local6', 'warning', 'cleanup', 1305)]:
            with self.subTest(run=run, field=field):
                target = runs[run][group]
                original = target[field]
                target[field] = wrong
                with self.assertRaises(ValueError):
                    check_regressions(report)
                target[field] = original

    def test_continuation_compares_all_updates_and_preserves_actor_multiplicity(self):
        row = dict(self.row, clip=5, actors='A:1:2;B:3:4;A:1:2')
        start = dict(row, frame=0)
        other = dict(row, actors='A:1:2;A:1:2;B:3:4')
        self.assertEqual(check_continuation([row], [start, other]), 1)
        for change in (dict(x65536=65537), dict(actors='A:1:2;B:3:4'), dict(cameraY=3), dict(state='WALK')):
            with self.assertRaisesRegex(ValueError, 'Arrival import changed'):
                check_continuation([row], [start, dict(other, **change)])
        with self.assertRaisesRegex(ValueError, 'Incomplete arrival comparison'):
            check_continuation([row], [start])

    def test_charge_checks_presence_image_and_position_independently(self):
        entity = dict(x=838 << 16, y=336 << 16, MarkedToRemove=False,
                      charge=dict(Level=1, NativeParticleImage=3))
        self.assertIsNone(audit_charge([], self.scene))
        self.assertEqual(audit_charge([entity], self.scene), (False, False, False))
        self.scene[0xC98] = self.scene[0xCA2] = 1
        self.scene[0xC9D:0xC9F] = (838).to_bytes(2, 'little')
        self.scene[0xCA0:0xCA2] = (336).to_bytes(2, 'little')
        self.scene[0xCAE:0xCB0] = bytes([0x6F, 0x83])
        self.assertEqual(audit_charge([entity], self.scene), (True, True, True))
        self.assertEqual(audit_charge([dict(entity, y=335 << 16)], self.scene), (True, True, False))
        self.scene[0xCAE] = 0x70
        self.assertEqual(audit_charge([entity], self.scene), (True, False, False))
        self.assertEqual(audit_charge([dict(entity, MarkedToRemove=True)], self.scene), (False, False, False))

    def test_splitter_includes_reserved_slots_until_retirement(self):
        entity = dict(type='ChangeDynamicPropertyTrigger', x=512 << 16, y=0, Alive=False,
                      Spawning=True, MarkedToRemove=False)
        self.scene[0x1DF8] = 1
        self.scene[0x1DFE] = 2
        self.scene[0x1E02] = 0x1A
        self.assertEqual(audit_splitters([entity], self.scene), (True, True))
        self.scene[0x1DF9] = 2
        self.assertEqual(audit_splitters([entity], self.scene), (True, False))
        self.assertEqual(audit_splitters([dict(entity, MarkedToRemove=True)], self.scene), (False, False))
        self.scene[0x1DF8] = 0
        self.assertIsNone(audit_splitters([dict(entity, MarkedToRemove=True)], self.scene))

    def test_highway_decoder_queue_and_transfer_size(self):
        entry = dict(Group=1, Key=0x30, Busy=True, Tiles=8)
        sample = dict(HighwayGraphicsSample=entry)
        self.assertIsNone(audit_graphics({}, self.scene))
        self.assertEqual(audit_graphics(sample, self.scene), (False, False))
        self.scene[0x40] = self.scene[0x1F08] = self.scene[0xF4] = 1
        self.scene[0x98] = 0x30
        self.assertEqual(audit_graphics(sample, self.scene), (True, False))
        self.scene[0x1F25] = 8
        self.assertEqual(audit_graphics(sample, self.scene), (True, True))
        self.scene[0xF4] = 0
        self.assertEqual(audit_graphics(sample, self.scene), (False, False))

    def test_transfer_clock_detects_moved_waits_and_snapshots_even_at_equal_durations(self):
        samples = [json.dumps(dict(frame=i, clip=6, gameplayTick=t)) for i, t in enumerate((10, 11, 11, 12))]
        native = [dict(logic_counter=t) for t in (255, 0, 0, 1)]
        self.assertEqual(check_transfer_ticks(iter(samples), iter(samples), native, 3),
                         dict(dispatches=2, holds=1, snapshotSamples=4))
        native[2]['logic_counter'] = 1
        with self.assertRaisesRegex(ValueError, 'dispatch mismatch at 2'):
            check_transfer_ticks(iter(samples), iter(samples), native, 3)
        with self.assertRaisesRegex(ValueError, 'snapshot changed the scene at 1'):
            check_transfer_ticks(iter(samples), iter([samples[0], samples[2]]), native, 3)

    def test_video_holds_check_the_preceding_task_and_the_actual_clock(self):
        rows = [None, dict(frame=1, lag=0)]
        self.scene[0xB9D] = 255
        self.scene[SIZE + 0xB9E] = 1
        self.assertEqual(audit_video_holds(self.scene, rows, 1, 1)['pending'], 1)
        self.scene[0xB9D] = 0
        self.scene[0x90] = 3
        self.scene[0xFA] = 12
        self.assertEqual(audit_video_holds(self.scene, rows, 1, 1)['decompressionTail'], 1)
        self.scene[0xFA] = 32
        with self.assertRaisesRegex(ValueError, 'Unexplained logic clock'):
            audit_video_holds(self.scene, rows, 1, 1)
        self.scene[SIZE + 0xB9C] = 1
        self.assertEqual(audit_video_holds(self.scene, rows, 1, 1)['decompressionTail'], 0)
        self.scene[SIZE + 0xB9E] = 0
        with self.assertRaisesRegex(ValueError, 'video clock'):
            audit_video_holds(self.scene, rows, 1, 1)

    def test_import_tracks_the_last_occupied_slot_and_the_animation_cursor(self):
        ram = memoryview(self.scene)[:SIZE]
        ram[0x1948:0x1968] = bytes.fromhex(
            '01010000407e1c7cb3010205a80e81000024000172a8088b0000000140f94000')
        ram[0x1628:0x1658] = bytes.fromhex(
            '0102040100371cefb901010074fb8100002400021ca807820000000090fc3700'
            'a5d8371cb90113d80000060400103500')
        impact = dict(type='X1SmallExplosionEffect', MarkedToRemove=False, effectSlot=1,
                      x=0x1c7e40 * 256, y=0x1b37c * 256, FrameCounter=19, sprite=dict(frame=20, Visible=True))
        item = dict(type='BigAmmoRecover', MarkedToRemove=False,
                    x=0x1c3700 * 256, y=0x1b9ef * 256, sprite=dict(frame=2))
        actors = [impact, item]
        self.assertEqual(audit_arrival_effects(actors, ram),
                         {'explosion': (True, True), 'ammo': (True, True)})
        # Imported before the checkpoint view is replaced, both Vile bursts
        # still need to reflect the recorded OBJ submission at sample zero.
        impact['sprite']['Visible'] = False
        self.assertEqual(audit_arrival_effects(actors, ram)['explosion'], (True, False))
        ram[0x1948 + 14] &= 0x7F
        self.assertEqual(audit_arrival_effects(actors, ram)['explosion'], (True, True))
        impact['sprite']['Visible'] = True
        self.assertEqual(audit_arrival_effects(actors, ram)['explosion'], (True, False))
        ram[0x1948 + 14] |= 0x80
        impact['effectSlot'] = 2
        self.assertEqual(audit_arrival_effects(actors, ram)['explosion'], (True, False))
        ram[0x1629] = 4
        self.assertEqual(audit_arrival_effects(actors, ram)['ammo'], (True, True))
        item['sprite']['frame'] = 6
        self.assertEqual(audit_arrival_effects(actors, ram)['ammo'], (True, False))
        ram[0x1628] = 0
        self.assertEqual(audit_arrival_effects(actors, ram)['ammo'], (True, False))
        actors.pop()
        self.assertEqual(audit_arrival_effects(actors, ram)['ammo'], (False, True))

    def test_teleport_contact_is_still_the_beam_before_the_landing_pose(self):
        self.native[1].update(state=0x22, substate=2)
        self.row['state'] = 'SPAWN'
        self.assertEqual(self.score()['exact']['playerController'], 1)
        self.row['state'] = 'SPAWN_END'
        self.assertEqual(self.score()['firstMismatch']['playerController'], 1)
        self.native[1]['substate'] = 4
        self.assertEqual(self.score()['exact']['playerController'], 1)
        self.native[1]['substate'] = 6
        self.assertEqual(self.score()['firstMismatch']['playerController'], 1)

    def test_crusher_motion_includes_fraction_and_retiring_slot(self):
        z = memoryview(self.scene)[SIZE+0xEA8:SIZE+0xEE8]
        z[0], z[1], z[10], z[39] = 1, 4, 15, 4
        z[4], z[26], z[27] = 128, 64, 255
        body = dict(type='Crusher', Spawning=False, MarkedToRemove=False,
                    x=32768, y=0, sprite=dict(vx=-49152, vy=0, hp=4 << 16, Visible=False))
        self.trace['entities'].append(body)
        self.assertEqual(self.score()['exact']['crusherVisibility'], 1)
        z[14] = 128
        self.assertEqual(self.score()['firstMismatch']['crusherVisibility'], 1)
        self.assertEqual(self.score()['exact']['crusherMotionHP'], 1)
        body['sprite'].update(Visible=True, frame=7)
        self.assertEqual(self.score()['exact']['crusherVisibility'], 1)
        self.assertEqual(self.score()['firstMismatch']['crusherImage'], 1)
        z[23] = 7
        self.assertEqual(self.score()['exact']['crusherImage'], 1)
        body['x'] = 0
        self.assertEqual(self.score()['firstMismatch']['crusherMotionHP'], 1)
        body['x'] = 32768
        body['MarkedToRemove'] = True
        self.assertEqual(self.score()['firstMismatch']['crusherMotionHP'], 1)

    def test_crusher_head_has_separate_motion_hp_and_removal(self):
        z = memoryview(self.scene)[SIZE+0x1428:SIZE+0x1468]
        z[0], z[1], z[10], z[39] = 1, 2, 9, 0xB0
        z[7], z[28], z[29] = 64, 128, 254
        head = dict(type='CrusherHead', Spawning=False, MarkedToRemove=False, FrameCounter=2,
                    x=0, y=16384, sprite=dict(vx=0, vy=-98304, hp=48 << 16, Visible=False))
        self.trace['entities'].append(head)
        self.assertEqual(self.score()['exact']['crusherHeadVisibility'], 1)
        head['sprite'].update(Visible=True, frame=20)
        self.assertEqual(self.score()['firstMismatch']['crusherHeadVisibility'], 1)
        self.assertEqual(self.score()['exact']['crusherHeadMotionHP'], 1)
        z[14] = 128
        self.assertEqual(self.score()['exact']['crusherHeadVisibility'], 1)
        head['sprite']['hp'] = 0
        self.assertEqual(self.score()['firstMismatch']['crusherHeadMotionHP'], 1)
        z[1], head['FrameCounter'] = 0, 1
        self.assertEqual(self.score()['exact']['crusherHeadMotionHP'], 1)
        head['FrameCounter'] = 2
        self.assertEqual(self.score()['firstMismatch']['crusherHeadMotionHP'], 1)
        z[1], z[39] = 4, 0
        self.assertEqual(self.score()['exact']['crusherHeadMotionHP'], 1)
        head['MarkedToRemove'] = True
        self.assertEqual(self.score()['firstMismatch']['crusherHeadMotionHP'], 1)

    def test_x1_native_ground_jump_flags_and_shot_births(self):
        root = Path(__file__).resolve().parents[2] / 'docs/parity'
        counts = []
        for path in [*sorted(root.glob('penguin*/native')), root / 'iceless/native']:
            with (path / 'frames.csv').open(encoding='utf-8-sig') as stream:
                rows = [{k: int(v) for k, v in row.items()} for row in csv.DictReader(stream)]
            scene = gzip.decompress((path / 'scene.bin.gz').read_bytes())
            with self.subTest(clip=path.parent.name):
                counts.append(audit_jump_guns(rows, scene))
        self.assertEqual((1213, 13), tuple(map(sum, zip(*counts))))

    def test_ball_de_voux_reservation_dispatch_and_contact(self):
        z = memoryview(self.scene)[SIZE+0xE68:SIZE+0xEA8]
        z[0], z[10], z[23], z[29] = 1, 0x27, 129, 254
        actor = dict(type='BallDeVoux', Spawning=True, MarkedToRemove=False, x=0, y=0,
                     sprite=dict(vx=0, vy=0, frame=None, Visible=False))
        self.trace['entities'].append(actor)
        metric = 'ballMotionControl'
        self.assertEqual(self.score()['exact'][metric], 1)
        z[1], z[19], z[23], z[29], z[39] = 6, 12, 128, 0, 4
        self.assertEqual(self.score()['firstMismatch'][metric], 1)
        actor.update(Spawning=False, ball=dict(mode=6, remaining=12))
        actor['sprite'].update(frame=0, hp=4 * 65536)
        self.assertEqual(self.score()['exact'][metric], 1)
        z[39] = 130
        self.assertEqual(self.score()['firstMismatch'][metric], 1)
        actor['sprite']['hp'] = 2 * 65536
        self.assertEqual(self.score()['exact'][metric], 1)
        actor['ball']['remaining'] -= 1
        self.assertEqual(self.score()['firstMismatch'][metric], 1)

    def test_bee_round_inherits_speed_before_its_first_image_and_keeps_it_on_impact(self):
        z = memoryview(self.scene)[SIZE+0x1428:SIZE+0x1468]
        z[0], z[10], z[23], z[29], z[39] = 1, 13, 15, 2, 4
        shot = dict(type='BeeBladerShot', Spawning=True, MarkedToRemove=False, x=0, y=0, phase=0,
                    sprite=dict(vx=0, vy=512 * 256, hp=4 << 16, frame=None, Visible=False))
        self.trace['entities'].append(shot)
        metric = 'beeRoundsMotionControl'
        self.assertEqual(self.score()['exact'][metric], 1)
        for field, wrong in (('hp', 1 << 16), ('Visible', True)):
            previous = shot['sprite'][field]
            shot['sprite'][field] = wrong
            self.assertEqual(self.score()['firstMismatch'][metric], 1)
            shot['sprite'][field] = previous
        shot['sprite']['vy'] = 0
        self.assertEqual(self.score()['firstMismatch'][metric], 1)
        z[26:30] = bytes.fromhex('b8f4b8f4')
        shot['Spawning'] = False
        z[14], z[39] = 0x81, 1
        shot['sprite'].update(vx=-2888 * 256, vy=-2888 * 256, hp=1 << 16, Visible=True)
        for phase, image in [(2, 13), (4, 5), (4, 7)]:
            z[1], z[23] = phase, image
            self.assertEqual(self.score()['firstMismatch'][metric], 1)
            shot['phase'] = phase
            shot['sprite']['frame'] = image
            self.assertEqual(self.score()['exact'][metric], 1)
        z[0] = 0
        self.assertEqual(self.score()['firstMismatch'][metric], 1)
        shot['MarkedToRemove'] = True
        self.assertNotIn(metric, self.score()['firstMismatch'])

    def test_bee_blader_tracks_controller_and_recoil_in_addition_to_pixels(self):
        z = memoryview(self.scene)[SIZE+0xE68:SIZE+0xEA8]
        z[0], z[1], z[2], z[10], z[23], z[39], z[52], z[62] = 1, 8, 1, 0x22, 14, 0x97, 209, 15
        body = dict(type='BeeBlader', Spawning=False, MarkedToRemove=False, x=0, y=0,
                    sprite=dict(vx=0, vy=0, hp=23 << 16, frame=14, Visible=False),
                    bee=dict(phase=8, Step=1, Timer=209, Recoil=15))
        self.trace['entities'].append(body)
        self.assertEqual(self.score()['exact']['beeBladerMotionControl'], 1)
        for field in body['bee']:
            body['bee'][field] += 1
            self.assertEqual(self.score()['firstMismatch']['beeBladerMotionControl'], 1)
            body['bee'][field] -= 1
        del body['bee']
        self.assertEqual(self.score()['firstMismatch']['beeBladerMotionControl'], 1)

    def test_bee_placement_is_hidden_and_damage_dims_the_scene(self):
        z = memoryview(self.scene)[SIZE+0xE68:SIZE+0xEA8]
        z[0], z[10], z[4] = 1, 0x22, 192
        bee = dict(type='BeeBlader', Spawning=True, MarkedToRemove=False, x=192 << 8, y=0,
                   sprite=dict(vx=0, vy=0, hp=1 << 16, frame=0, Visible=False),
                   bee=dict(phase=8, Step=0, Timer=0, Recoil=0))
        self.trace['entities'].append(bee)
        self.assertEqual(self.score()['exact']['beeDisplayAllocation'], 1)
        bee['sprite']['Visible'] = True
        self.assertEqual(self.score()['firstMismatch']['beeDisplayAllocation'], 1)
        bee['Spawning'] = False
        z[1], z[14], z[17], z[39] = 8, 129, 0x21, 1
        self.scene[SIZE+0xB3] = self.trace['GameplayBrightness'] = 14
        bee['sprite']['beePalette'] = 'flashingPalette'
        for k in ('beeDisplayAllocation', 'beeDisplayPalette', 'beeDisplayBrightness'):
            self.assertEqual(self.score()['exact'][k], 1)
        bee['sprite']['beePalette'] = 'Bee Blader - Intro'
        self.trace['GameplayBrightness'] = 15
        for k in ('beeDisplayPalette', 'beeDisplayBrightness'):
            self.assertEqual(self.score()['firstMismatch'][k], 1)

    def test_gunvolt_requires_hp_and_attack_phase_even_if_hidden(self):
        z = memoryview(self.scene)[SIZE+0xEA8:SIZE+0xEE8]
        z[0], z[1], z[10], z[19], z[23], z[39] = 1, 4, 0x29, 3, 0x80, 0x82
        z[53], z[54], z[55] = 1, 2, 0x81
        gun = dict(type='GunVolt', Spawning=False, MarkedToRemove=False, x=0, y=0,
                   sprite=dict(hp=2 << 16, Visible=False),
                   gunVolt=dict(Phase=4, IdleTicks=0, History=129, Image=0, Remaining=3,
                                RemainingMissiles=1, Pattern=2))
        self.trace['entities'].append(gun)
        self.assertEqual(self.score()['exact']['gunVoltPositionHP'], 1)
        self.assertEqual(self.score()['exact']['gunVoltControl'], 1)
        gun['gunVolt']['Pattern'] = 3
        gun['sprite']['hp'] += 1
        self.assertEqual(self.score()['firstMismatch']['gunVoltPositionHP'], 1)
        self.assertEqual(self.score()['firstMismatch']['gunVoltControl'], 1)
        z[0] = 0
        self.assertEqual(self.score()['firstMismatch']['gunVoltControl'], 1)
        gun['MarkedToRemove'] = True
        self.assertNotIn('gunVoltPresent', self.score()['exact'])

    def test_reused_traffic_slot_requires_speed_then_new_animation(self):
        self.scene[SIZE+0x1928:SIZE+0x1948] = bytes.fromhex(
            '0100000000ff01006b0121271bfa0000002d0402e9be3b817c0000fe00000000')
        car = dict(type='HighwayCar', effectSlot=0, Spawning=True, MarkedToRemove=False,
                   x=511 << 16, y=363 << 16, sprite=dict(vx=-2 << 16, Visible=False))
        self.trace['entities'].append(car)
        self.assertEqual(self.score()['exact']['trafficMotion'], 1)
        car['sprite']['vx'] = 0
        self.assertEqual(self.score()['firstMismatch']['trafficMotion'], 1)
        self.scene[SIZE+0x1928:SIZE+0x1948] = bytes.fromhex(
            '0101000080fb01006b0121271bfa8100002ffe01f0be3c80bc0080fc00000000')
        car.update(Spawning=False, x=1015 << 15, traffic=dict(assembly=60, image=0, remaining=1, order=-2))
        car['sprite']['vx'] = -7 << 15
        self.assertEqual(self.score()['exact']['trafficAnimation'], 1)
        car['traffic']['remaining'] = 2
        self.assertEqual(self.score()['firstMismatch']['trafficAnimation'], 1)

    def score(self):
        return compare([self.row], self.native, self.scene, 1, 1, iter([json.dumps(self.trace)]), 3)

    def test_fragment_requires_slot_subpixels_velocity_and_image_even_when_hidden(self):
        slot = memoryview(self.scene)[SIZE+0x1948:SIZE+0x1968]
        slot[0], slot[1], slot[10], slot[23] = 1, 1, 15, 0x87
        slot[4:10] = bytes.fromhex('60 12 00 80 02 00')
        slot[26:30] = bytes.fromhex('46 ff 00 02')
        part = dict(type='RoadAttackerDebris', MarkedToRemove=False, effectSlot=1,
                    x=0x1260 * 256, y=0x280 * 256,
                    sprite=dict(Visible=False, frame=7, vx=-186 * 256, vy=512 * 256))
        self.trace['entities'].append(part)
        self.assertEqual(1, self.score()['exact']['debrisMotionImage'])
        for obj, key in ((part, 'effectSlot'), (part, 'x'), (part, 'y'), (part['sprite'], 'vx'),
                         (part['sprite'], 'vy'), (part['sprite'], 'frame')):
            obj[key] += 1
            self.assertEqual(1, self.score()['firstMismatch']['debrisMotionImage'], key)
            obj[key] -= 1
        slot[14] = 1  # stale in-bounds bit on a skipped draw
        self.assertEqual(1, self.score()['exact']['debrisMotionImage'])
        slot[14] = 0x81
        self.assertEqual(1, self.score()['firstMismatch']['debrisMotionImage'])
        part['sprite']['Visible'] = True
        self.assertEqual(1, self.score()['exact']['debrisMotionImage'])
        self.trace['entities'].append(part)
        self.assertEqual(1, self.score()['firstMismatch']['debrisMotionImage'])

    def test_boarding_clamp_requires_matching_pose_and_velocity_even_while_stationary(self):
        slot = memoryview(self.scene)[SIZE+0x1988:SIZE+0x19a8]
        slot[0], slot[1], slot[10], slot[14], slot[22], slot[23] = 1, 1, 0x2D, 0x81, 0x29, 0x85
        slot[4:10] = bytes.fromhex('10 29 1d 00 48 01')
        slot[26:30] = bytes.fromhex('00 00 80 ff')
        clamp = dict(type='IntroBoardingClamp', MarkedToRemove=False, effectSlot=3,
                     x=0x1d2910 * 256, y=328 * 65536, sprite=dict(Visible=True, vx=0, vy=-32768, frame=5))
        self.trace['entities'].append(clamp)
        self.assertEqual(1, self.score()['exact']['boardingClampMotionImage'])
        for obj, key in ((clamp, 'effectSlot'), (clamp, 'y'), (clamp['sprite'], 'frame'), (clamp['sprite'], 'vy')):
            obj[key] += 1
            self.assertEqual(1, self.score()['firstMismatch']['boardingClampMotionImage'], key)
            obj[key] -= 1

    def test_detached_arm_checks_hidden_ticks_and_slot_ownership(self):
        slot = memoryview(self.scene)[SIZE+0x1928:SIZE+0x1948]
        slot[0], slot[1], slot[10], slot[22] = 1, 1, 0x2B, 0x52
        slot[4:10] = bytes.fromhex('80 cb 1c 58 9e 01')
        slot[26:30] = bytes.fromhex('00 ff 00 03')
        arm = dict(type='IntroArmorFragment', MarkedToRemove=False, effectSlot=0,
                   x=0x1ccb80 * 256, y=0x19e58 * 256, sprite=dict(Visible=False, vx=-65536, vy=196608))
        self.trace['entities'].append(arm)
        self.assertEqual(1, self.score()['exact']['armMotionVisibility'])
        for obj, key in ((arm, 'effectSlot'), (arm, 'x'), (arm, 'y'), (arm['sprite'], 'vx'),
                         (arm['sprite'], 'vy'), (arm['sprite'], 'Visible')):
            obj[key] += 1
            self.assertEqual(1, self.score()['firstMismatch']['armMotionVisibility'], key)
            obj[key] -= 1
        slot[0] = 0
        self.assertEqual(1, self.score()['firstMismatch']['armMotionVisibility'])

    def test_damaged_armor_smoke_tracks_speed_and_fractional_origin_separately(self):
        slot = memoryview(self.scene)[SIZE+0x1928:SIZE+0x1948]
        slot[0], slot[1], slot[10], slot[11] = 1, 1, 9, 0x80
        slot[4:10] = bytes.fromhex('60 12 00 80 02 00')
        slot[19:24] = bytes.fromhex('05 40 ae 17 83')
        slot[26:30] = bytes.fromhex('46 ff 00 02')
        puff = dict(type='X1BossSmoke', Spawning=False, MarkedToRemove=False, effectSlot=0, x=0x1260 * 256, y=0x280 * 256,
                    sprite=dict(Visible=False, frame=0, vx=-186 * 256, vy=512 * 256),
                    smoke=dict(Image=3, Remaining=5, Cursor=0xAE40, Flags=0, Mirrored=False))
        self.trace['entities'].append(puff)
        self.assertEqual(1, self.score()['exact']['trafficEffectState'])
        self.assertEqual(1, self.score()['exact']['smokeSlotMotion'])
        self.assertEqual(1, self.score()['exact']['smokeAllocation'])
        slot[1] = 0
        self.assertEqual(1, self.score()['firstMismatch']['smokeAllocation'])
        puff['Spawning'] = True
        self.assertEqual(1, self.score()['exact']['smokeAllocation'])
        puff['effectSlot'] = 2
        self.assertEqual(1, self.score()['firstMismatch']['smokeSlotMotion'])
        self.assertEqual(1, self.score()['exact']['smokePosition'])
        puff['x'] += 1
        self.assertEqual(1, self.score()['firstMismatch']['smokePosition'])
        self.assertEqual(1, self.score()['exact']['smokeVelocity'])
        puff['sprite']['vx'] *= -1
        self.assertEqual(1, self.score()['firstMismatch']['smokeVelocity'])
        puff['MarkedToRemove'] = True
        slot[11] = 0
        self.assertNotIn('smokePresent', self.score()['exact'])

    def test_intro_exit_requires_the_right_pose_and_visibility(self):
        self.scene[SIZE+0x1F9B] = 4
        self.native[1].update(state=0x1A, substate=4)
        player = dict(type='Player', MarkedToRemove=False, sprite=dict(Visible=True))
        self.trace['entities'].append(player)
        self.assertEqual(1, self.score()['firstMismatch']['exitPose'])
        self.row['state'] = 'WALK'
        self.assertEqual(1, self.score()['exact']['exitPose'])
        self.assertEqual(0, self.score()['exact']['exitController'])
        self.trace.update(exitPhase='Walk')
        self.assertEqual(1, self.score()['exact']['exitController'])
        self.native[1].update(substate=6)
        self.row['state'] = 'STAND'
        self.scene[SIZE+0xC33] = 32
        self.trace.update(exitPhase='Centered', exitWait=32)
        self.assertEqual(1, self.score()['exact']['exitController'])
        self.native[1].update(substate=8)
        self.assertEqual(0, self.score()['exact']['exitController'])
        self.trace.update(exitPhase='Wait', exitWait=31)
        self.assertEqual(0, self.score()['exact']['exitController'])
        self.trace.update(exitWait=32)
        self.assertEqual(1, self.score()['exact']['exitController'])
        self.native[1].update(state=0x18, substate=0)
        self.row['state'] = 'TELEPORTING'
        self.assertEqual(1, self.score()['firstMismatch']['exitPose'])
        player['sprite']['Visible'] = False
        self.assertEqual(1, self.score()['exact']['exitPose'])
        self.scene[SIZE+0x1F9B] = 0
        self.assertNotIn('exitPose', self.score()['exact'])

    def test_passenger_includes_fractional_position_and_masks_only_the_hit_bit(self):
        slot = memoryview(self.scene)[SIZE+0xEA8:SIZE+0xEE8]
        slot[0], slot[1], slot[2], slot[10], slot[39] = 1, 2, 0x18, 0x32, 0xFE
        slot[4:10] = bytes.fromhex('40 01 00 80 02 00')
        slot[22] = 0x52
        actor = dict(type='RoadAttackerPassenger', MarkedToRemove=False, Spawning=False, x=81920, y=163840,
                     vilePose=dict(image=0, ticks=0, right=False, pilot=0, flash=False, offset=0),
                     sprite=dict(Visible=False, frame=0, hp=126 * 65536))
        self.trace['entities'].append(actor)
        self.assertEqual(1, self.score()['exact']['passengerPositionHP'])
        actor['sprite']['hp'] += 65536
        self.assertEqual(1, self.score()['firstMismatch']['passengerPositionHP'])
        actor['sprite']['hp'] -= 65536
        actor['x'] += 1
        self.assertEqual(1, self.score()['firstMismatch']['passengerPositionHP'])
        actor['x'] -= 1
        actor['MarkedToRemove'] = True
        self.assertEqual(1, self.score()['firstMismatch']['passengerPositionHP'])
        slot[0] = 0
        self.assertNotIn('passengerPresent', self.score()['exact'])

    def test_landing_uses_logic_ticks_only_for_the_unpaced_run(self):
        scene = bytearray(402 * SIZE)
        rows = [dict(cameraX=0, cameraY=0, actors='') for _ in range(401)]
        for i in range(1, 402):
            scene[i*SIZE + 0xB9C] = (i-1) & 255  # One repeated clock at the start.
        frame = memoryview(scene)[378*SIZE:379*SIZE]
        frame[0x1E50] = 2
        frame[0x1928] = 1
        frame[0x1932] = 9
        frame[0x192D] = 42
        frame[0x1930] = 60
        rows[376].update(cameraY=2, actors='RideArmorDust:42:60')
        self.assertEqual(audit_arrival(rows, scene, reference_clock=False),
                         dict(landingCamera=26, landingDust=26))
        self.assertEqual(audit_arrival(rows, scene, reference_clock=True),
                         dict(landingCamera=24, landingDust=24))

    def test_capture_motion_includes_attachment_and_last_pre_rescue_row(self):
        native = [dict(self.native[1], logic_counter=max(i-1, 0) % 256) for i in range(1549)]
        rows = [self.row.copy() for _ in range(1548)]
        self.assertEqual(capture_motion(rows, native, reference_clock=True), 767)
        rows[780]['x65536'] += 1
        rows[-1]['cameraX'] += 1
        rows[800]['alive'] = 'False'
        self.assertEqual(capture_motion(rows, native, reference_clock=True), 765)
        self.assertEqual(capture_motion(rows, native, reference_clock=False), 765)
        rows[780]['x65536'] -= 1
        self.assertEqual(capture_motion(rows, native, reference_clock=False), 766)

    def test_upload_keeps_the_entry_and_return_separate_from_repeated_clocks(self):
        scene = bytearray(6 * SIZE)
        # The video counter wraps during the call. Release occurs before
        # the logic counter resumes. The last hold has no audio call.
        for i, clock in enumerate([10, 11, 11, 11, 12, 12]):
            frame = memoryview(scene)[i*SIZE:(i+1)*SIZE]
            frame[0xB9C] = clock
            frame[0xB9E] = (254 + i) & 255
            frame[0x1F26] = 1
            if i in (1, 2):
                frame[0x115:0x11E] = bytes.fromhex('24 ac 87 a8 0e 30 d5 d6 83')
        self.assertEqual([dict(cue=36, entry=1, returned=3, resumed=4, repeated=2)],
                         audio_transfers(scene))
        self.scene = scene
        self.assertEqual(1, self.score()['firstMismatch']['musicUploadCue'])
        self.trace['upload'] = 0x25
        self.assertEqual(1, self.score()['firstMismatch']['musicUploadCue'])
        self.trace['upload'] = 0x24
        self.assertEqual(1, self.score()['exact']['musicUploadCue'])
        scene[SIZE+0x11D] ^= 1
        self.assertEqual(1, self.score()['firstMismatch']['musicUploadCue'])
        self.assertEqual([], audio_transfers(scene))

    def test_no_rounding_or_unavailable_player_match(self):
        self.assertEqual(1, self.score()['exact']['motionCameraHP'])
        self.row['x65536'] += 1
        self.assertEqual(0, self.score()['exact']['motion'])
        self.row.update(x65536=65536, state='DYING')
        self.assertEqual(0, self.score()['exact']['motion'])

    def test_standing_is_not_a_capture_and_pose_requires_animation_clock(self):
        self.native[1].update(state=0x30, substate=1)
        self.scene[SIZE+0xBBE:SIZE+0xBC0] = bytes([0x66, 4])
        self.scene[SIZE+0xBBB] = 8
        self.scene[SIZE+0xBB7] = 128
        self.assertEqual(0, self.score()['exact']['rescueController'])
        actor = dict(mode='Grip', step=1, held=False, captured=True, assembly=102, image=4, remaining=8, flags=128)
        self.trace['rescuePlayer'] = actor
        self.assertEqual(1, self.score()['exact']['rescueAnimation'])
        for key in ('assembly', 'image', 'remaining', 'flags', 'held', 'captured', 'step'):
            actor[key] ^= 1
            self.assertEqual(1, self.score()['firstMismatch']['rescueAnimation'], key)
            actor[key] ^= 1
        actor['mode'] = 'Conversation'
        self.assertEqual(0, self.score()['exact']['playerController'])

    def test_player_controller_checks_fall_even_with_exact_motion(self):
        self.native[1]['state'] = 6
        self.row['state'] = 'GOING_UP'
        self.assertEqual(1, self.score()['exact']['playerController'])
        self.native[1]['state'] = 8
        self.assertEqual(1, self.score()['exact']['motionCameraHP'])
        self.assertEqual(1, self.score()['firstMismatch']['playerController'])
        self.row['state'] = 'FALL'
        self.assertEqual(1, self.score()['exact']['playerController'])
        self.native[1]['state'] = 0x1E
        self.row['state'] = 'STAND'
        self.assertEqual(0, self.score()['exact']['playerController'])
        self.row['state'] = 'ENCOUNTER_HOLD'
        self.assertEqual(1, self.score()['exact']['playerController'])
        self.native[1]['state'] = 0xFF
        self.assertEqual(0, self.score()['exact']['playerController'])

    def test_invisible_actor_and_logic_are_retained(self):
        actor = dict(type='Jamminger', MarkedToRemove=False, x=256, y=0, phase=2, subphase=0,
                     sprite=dict(Visible=False, vx=0, vy=0, frame=0, hp=0))
        self.trace['entities'] = [actor, dict(type='Trigger', sprite=None)]
        self.scene[0xE68:0xE68+11] = bytes([1, 2, 0, 0, 1, 0, 0, 0, 0, 0, 0x36])
        self.assertEqual((1, 1, True, True), audit_trace(self.trace, 3, 1, self.scene))
        actor['phase'] = 4
        self.assertFalse(audit_trace(self.trace, 3, 1, self.scene)[-1])

    def test_unmatched_duplicate_and_empty_actor_sets(self):
        self.assertNotIn('actorsPresent', self.score()['exact'])
        self.scene[SIZE+0xE68] = 1
        self.scene[SIZE+0xE68+10] = 0x36
        self.row['actors'] = 'Jamminger:0:0;Jamminger:0:0'
        self.assertEqual(0, self.score()['exact']['actorRoster'])

    def test_carrier_tracks_the_invisible_transfer_and_ignores_uninitialized_slot_bytes(self):
        index = SIZE + 0xE68
        self.scene[index:index+11] = bytes([1, 0, 0, 0, 40, 1, 0, 152, 2, 0, 0x1A])
        carrier = dict(type='RoadAttackerCarrier', MarkedToRemove=False, x=296*256, y=664*256, sprite=None)
        self.trace['entities'] = [carrier]
        self.assertNotIn('carrierPresent', self.score()['exact'])
        self.scene[index+2] = 2
        self.assertEqual(1, self.score()['exact']['carrierPosition'])
        carrier['y'] += 1
        self.assertEqual(1, self.score()['firstMismatch']['carrierPosition'])
        carrier['y'] -= 1
        self.scene[index+1:index+3] = bytes([2, 0])
        self.assertEqual(1, self.score()['exact']['carrierPosition'])
        carrier['MarkedToRemove'] = True
        self.assertEqual(1, self.score()['firstMismatch']['carrierPosition'])

    def test_player_shots_include_fractions_impact_and_pending_removal(self):
        index = SIZE + 0x1228
        self.scene[index:index+11] = bytes([1, 8, 0, 0, 192, 196, 22, 0, 122, 1, 1])
        self.scene[index+20:index+24] = bytes.fromhex('60 ab 0e 00')
        shot = dict(type='BusterSemiCharged', MarkedToRemove=False, shotSlot=0x1228, CurrentStateID=2,
                    x=5828*65536+192*256, y=378*65536, sprite=dict(vx=0, vy=0, Visible=False))
        self.trace['entities'] = [shot]
        self.assertEqual(1, self.score()['exact']['busterPositions'])
        shot['x'] += 1
        self.assertEqual(1, self.score()['firstMismatch']['busterPositions'])
        shot['x'] -= 1
        shot['type'] = 'BusterLemon'
        self.assertEqual(0, self.score()['exact']['busterPositions'])
        self.scene[index] = 0
        self.assertEqual(0, self.score()['exact']['busterPositions'])
        shot['MarkedToRemove'] = True
        self.assertNotIn('busterPresent', self.score()['exact'])

    def test_player_shots_pair_signed_velocity_with_each_position(self):
        index = SIZE + 0x1228
        shots = []
        for x, vx in [(100, -1536), (110, 1536)]:
            self.scene[index:index+11] = bytes([1, 8, 2, 0, 0, x, 0, 0, 90, 0, 1])
            self.scene[index+26:index+30] = vx.to_bytes(2, 'little', signed=True) + bytes([0, 0xff])
            self.scene[index+20:index+24] = bytes.fromhex('60 ab 0e 00')
            shots.append(dict(type='BusterSemiCharged', MarkedToRemove=False, x=x*65536, y=90*65536,
                              shotSlot=index-SIZE, CurrentStateID=2,
                              sprite=dict(vx=vx*256, vy=-65536, Visible=False)))
            index += 64
        self.trace['entities'] = shots[::-1]
        self.assertEqual(1, self.score()['exact']['busterMotion'])
        for shot in shots:
            shot['sprite']['vx'] *= -1
        self.assertEqual(1, self.score()['exact']['busterPositions'])
        self.assertEqual(1, self.score()['firstMismatch']['busterMotion'])

    def test_road_shell_hidden_frame_and_fraction(self):
        index = SIZE + 0xE68
        self.scene[index:index+11] = bytes([1, 2, 0, 0, 40, 1, 0, 152, 2, 0, 0x12])
        self.scene[index+23] = 0x9D
        shell = dict(type='RoadAttackerBody', MarkedToRemove=False, Spawning=False, x=296*256, y=664*256,
                     sprite=dict(Visible=False, frame=29, roadDirection='LEFT', roadPalette=0, roadOrder=None))
        self.trace['entities'] = [shell]
        self.assertEqual(1, self.score()['exact']['roadShellsSample'])
        shell['sprite']['Visible'] = True
        self.assertEqual(1, self.score()['firstMismatch']['roadShellsSample'])
        self.scene[index+14] = 0x81
        shell['sprite']['roadOrder'] = 1
        self.assertEqual(1, self.score()['exact']['roadShellsSample'])
        shell['sprite']['frame'] = 28
        self.assertEqual(0, self.score()['exact']['roadShellsSample'])
        shell['sprite']['frame'] = 29
        shell['y'] -= 1
        self.assertEqual(0, self.score()['exact']['roadShellsSample'])

    def test_bomb_fraction_flight_and_stationary_fuse(self):
        memory = bytearray(SIZE)
        index = 0x1428
        memory[index:index+11] = bytes([1, 0, 0, 0, 168, 1, 0, 24, 2, 0, 11])
        bomb = dict(type='BombBeenBomb', MarkedToRemove=False, Spawning=True,
                    x=424*256, y=536*256, sprite=dict(vx=128*256, vy=0, Visible=False), bomb=dict(phase=0))
        self.assertEqual((1, False), audit_bomb_motion([bomb], memory))
        memory[index+26] = 128
        self.assertEqual((1, True), audit_bomb_motion([bomb], memory))
        memory[index+1] = 2
        bomb.update(Spawning=False, bomb=dict(phase=2, image=9))
        self.assertEqual((1, False), audit_bomb_motion([bomb], memory))
        memory[index+23] = 0x89
        self.assertEqual((1, True), audit_bomb_motion([bomb], memory))
        memory[index+14] = 0x81
        self.assertEqual((1, False), audit_bomb_motion([bomb], memory))
        bomb['sprite']['Visible'] = True
        self.assertEqual((1, True), audit_bomb_motion([bomb], memory))
        memory[index+1] = 4
        memory[index+23] = 11
        bomb.update(bomb=dict(phase=4, image=11, stage=2, remaining=7))
        self.assertEqual((1, False), audit_bomb_motion([bomb], memory))
        memory[index+55:index+57] = bytes([2, 7])
        self.assertEqual((1, True), audit_bomb_motion([bomb], memory))
        bomb['sprite']['vx'] = 0
        self.assertEqual((1, False), audit_bomb_motion([bomb], memory))
        bomb['sprite']['vx'] = 128*256
        self.assertEqual((1, True), audit_bomb_motion([bomb], memory))
        bomb['y'] -= 24*256
        self.assertEqual((1, False), audit_bomb_motion([bomb], memory))
        self.assertEqual((1, False), audit_bomb_motion([], memory))

    def test_road_shot_fraction_and_initialization(self):
        index = SIZE + 0x1428
        self.scene[index:index+11] = bytes([1, 0, 0, 0, 40, 1, 0, 152, 2, 0, 10])
        shot = dict(type='RoadAttackerShot', MarkedToRemove=False, Spawning=True,
                    x=296*256, y=664*256, sprite=dict(Visible=True, vx=0))
        self.trace['entities'] = [shot]
        self.assertEqual(1, self.score()['exact']['roadShotsSample'])
        self.scene[index+1] = 2
        self.scene[index+27] = 252
        self.assertEqual(1, self.score()['firstMismatch']['roadShotsSample'])
        shot['Spawning'] = False
        self.assertEqual(0, self.score()['exact']['roadShotsSample'])
        shot['sprite']['vx'] = -4*65536
        self.assertEqual(1, self.score()['exact']['roadShotsSample'])
        shot['x'] -= 1
        self.assertEqual(0, self.score()['exact']['roadShotsSample'])

    def test_reordered_trace_fails(self):
        self.trace['frame'] = 0
        with self.assertRaisesRegex(ValueError, 'Out-of-order'):
            self.score()
