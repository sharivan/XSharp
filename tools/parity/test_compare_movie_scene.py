"""Synthetic controls for the diagnostic JSONL reader. No ROMs, engine or emulator."""
import gzip
import hashlib
import json
from pathlib import Path
import struct
import tempfile
import unittest
import zipfile

import compare_movie_scene as scene


class SceneComparisonTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        self.movie = self.root / 'synthetic.bk2'
        self.trace = self.root / 'synthetic.jsonl.gz'
        self.native = self.root / 'scene.bin.gz'
        self.fixture('x1')

    def test_x2_dash_uses_only_the_visible_horizontal_clock(self):
        dash = {'dashImage': 56, 'dashSequence': 'Dashing'}
        player = {'state': {'player': dash}, 'animation': {'timer': 99}}
        self.assertEqual(scene.managed_pose(player, 'x2'), (56, None))
        dash.update(dashTicks=2)
        self.assertEqual(scene.managed_pose(player, 'x2'), (56, 2))
        for game in ('x1', 'x3'):
            self.assertEqual(scene.managed_pose(player, game), (56, None))
        dash.update(x3DashTicks=1)
        self.assertEqual(scene.managed_pose(player, 'x3'), (56, 1))
        self.assertEqual(scene.managed_pose(player, 'x2'), (56, 2))
        dash.update(dashImage=57, dashSequence='ShootPostDashing', dashTicks=6)
        self.assertEqual(scene.managed_pose(player, 'x2'), (57, 6))
        dash.update(armorImage=101)
        self.assertEqual(scene.managed_pose(player, 'x2'), (101, None))

    def test_x3_armor_timing_follows_the_active_arm_or_accepted_pose(self):
        p = {'armorImage': 27, 'dashImage': 54, 'x3DashTicks': 2}
        actor = {'state': {'player': p}, 'animation': {'timer': 99}}
        self.assertEqual(scene.managed_pose(actor, 'x3'), (27, None))
        p.update(x3ArmorTicks=3, arm={'active': False, 'remaining': 0})
        self.assertEqual(scene.managed_pose(actor, 'x3'), (27, 3))
        self.assertEqual(scene.managed_pose(actor, 'x2'), (27, None))
        self.assertEqual(scene.managed_pose(actor, 'x1'), (27, None))
        p.update(armorImage=94, x3ArmorTicks=255)
        self.assertEqual(scene.managed_pose(actor, 'x3'), (94, 255))
        p.update(arm={'active': True, 'remaining': 4})
        self.assertEqual(scene.managed_pose(actor, 'x3'), (94, 4))
        self.assertEqual(scene.managed_pose(actor, 'x2'), (94, 4))
        p.update(arm={'active': False}, x3ArmorTicks=0)
        with self.assertRaisesRegex(ValueError, 'Invalid X3 armor clock'):
            scene.managed_pose(actor, 'x3')
        p.update(armorImage=None)
        self.assertEqual(scene.managed_pose(actor, 'x3'), (54, 2))

    def test_x2_prewalk_uses_the_controller_clock_and_prioritizes_the_held_request(self):
        p = {'controllerName': 'PRE_WALK'}
        actor = {'state': {'player': p}, 'animation': {'sequence': 'PreWalking', 'frame': 1, 'timer': 4}}
        self.assertEqual(scene.managed_pose(actor, 'x2'), (81, None))
        p.update(preWalkTicks=7)
        self.assertEqual(scene.managed_pose(actor, 'x2'), (81, 7))
        self.assertEqual(scene.managed_pose(actor, 'x3'), (81, None))
        p.update(groundRequest=dict(image=1, ticks=4, sequence='Stand', index=80))
        self.assertEqual(scene.managed_pose(actor, 'x2'), (1, 4))

    def test_x3_startup_prefers_the_request_and_keeps_its_own_clock(self):
        p = {'controllerName': 'PRE_WALK', 'preWalkTicks': 3, 'x3PreWalkTicks': 7}
        actor = {'state': {'player': p}, 'animation': {'sequence': 'PreWalking', 'frame': 1}}
        self.assertEqual(scene.managed_pose(actor, 'x3'), (81, 7))
        self.assertEqual(scene.managed_pose(actor, 'x2'), (81, 3))
        p.update(request=dict(image=1, ticks=4, sequence='Stand', index=80))
        self.assertEqual(scene.managed_pose(actor, 'x3'), (1, 4))

    def test_x3_recoil_needs_the_controller_clock_not_the_animation_index(self):
        self.assertEqual(('TAKING_DAMAGE',), scene.X3[0x0E])
        p = {'controllerName': 'TAKING_DAMAGE'}
        actor = {'state': {'player': p}, 'animation': {'sequence': 'TakingDamage', 'frame': 25, 'timer': 1}}
        self.assertEqual(scene.managed_pose(actor, 'x3'), (None, None))
        p.update(x3Recoil=dict(image=52, ticks=13))
        self.assertEqual(scene.managed_pose(actor, 'x3'), (52, 13))
        self.assertEqual(scene.managed_pose(actor, 'x2'), (None, None))
        p.update(x3Recoil=dict(image=52, ticks=14))
        with self.assertRaises(ValueError):
            scene.managed_pose(actor, 'x3')

    def test_x3_landing_and_kick_keep_the_raw_family_observation(self):
        self.assertEqual(('LAND',), scene.X3[0x0A])
        self.assertNotIn(0x24, scene.X3)
        for age in (1, 2, 3):
            observed = scene.controller_fields(scene.X3[0x10], dict(wallJumpAge=age, controllerName='WALL_SLIDE'))
            self.assertEqual((('WALL_JUMP',), 'WALL_SLIDE'), observed['rawStateFamily'])
            self.assertEqual((('WALL_JUMP',), 'WALL_JUMP' if age < 3 else 'WALL_SLIDE'), observed['controllerFamily'])

    def test_x2_stand_follows_the_twelve_recorded_atlas_cells(self):
        elapsed = 0
        for index, (duration, image) in enumerate((
                (80, 0), (4, 1), (8, 2), (4, 1), (48, 0), (4, 1),
                (4, 2), (4, 1), (4, 0), (4, 1), (4, 2), (4, 1))):
            for offset in range(duration):
                with self.subTest(frame=elapsed + offset):
                    actor = dict(state=dict(player={}), animation=dict(
                        sequence='Stand', frame=elapsed + offset, cell=8 + index, timer=duration - offset))
                    self.assertEqual(scene.managed_pose(actor, 'x2'), (image, duration - offset))
            elapsed += duration
        self.assertEqual(elapsed, 172)

    def test_x2_late_stand_requires_matching_art_and_reports_the_observed_clock(self):
        a = dict(sequence='Stand', frame=144)
        actor = dict(state=dict(player={}), animation=a)
        self.assertEqual(scene.managed_pose(actor, 'x2'), (None, None))
        self.assertEqual(scene.managed_pose(actor, 'x1'), (None, None))
        self.assertEqual(scene.managed_pose(actor, 'x3'), (1, 4))
        for cell in (12, 14, 13.0, '13', True, None):
            a['cell'] = cell
            self.assertEqual(scene.managed_pose(actor, 'x2'), (None, None))
        a['cell'] = 13
        self.assertEqual(scene.managed_pose(actor, 'x2'), (1, None))
        a['timer'] = 2
        self.assertEqual(scene.managed_pose(actor, 'x2'), (1, 2))
        self.assertEqual(scene.managed_pose(actor, 'x1'), (None, None))
        self.assertEqual(scene.managed_pose(actor, 'x3'), (1, 4))
        for frame in (-1, 172, None, True, 144.0, '144'):
            a['frame'] = frame
            self.assertEqual(scene.managed_pose(actor, 'x2'), (None, None))

    def fixture(self, game):
        rom = {'x1': 'C65216760BA99178100A10D98457CF11496C2097',
               'x2': '637079014421563283CDED6AEAA0604597B2E33C',
               'x3': 'B226F7EC59283B05C1E276E2F433893F45027CAC'}[game]
        with zipfile.ZipFile(self.movie, 'w') as archive:
            archive.writestr('Header.txt', f'Platform SNES\nCore BSNESv115+\nemuVersion Version 2.11\n'
                                          f'SHA1 {rom}\nStartsFromSavestate True\n')
            archive.writestr('Input Log.txt', '[Input]\rLogKey:#Reset|Power|#P1 Right|P1 Y|\r'
                                              ' |..|RY| \r|..|..|\r[/Input]\r')
        self.identity = scene.inspect_movie(self.movie)
        self.rows = []
        self.samples = bytearray()
        for frame, keys in enumerate([None, 20, 0]):
            x = 0xBA8 if game == 'x1' else 0x9D8
            view = 0x1E4D if game == 'x1' else 0x1E5D
            data = bytearray(8192)
            data[x+1:x+4] = bytes((2, 0, 2))
            data[x+0x27] = 0x90
            data[x+4:x+7] = (0x12345 + frame).to_bytes(3, 'little')
            data[x+7:x+10] = (0x6789).to_bytes(3, 'little')
            struct.pack_into('<hh', data, x+26, -2, 5)
            struct.pack_into('<H', data, x-2, 12345)
            struct.pack_into('<H', data, view, 13)
            struct.pack_into('<H', data, view+3, 31)
            data[x+0x13] = 80 - frame
            data[x+0x17] = 0
            data[{'x1': 0x1F7A, 'x2': 0x1FAD, 'x3': 0x1FAE}[game]] = 7
            self.samples.extend(data)
            actor = dict(visible=False, position=[0, 0], state=dict(spawning=False, alive=True),
                         slot=0, type='Hidden')
            logic = dict(visible=None, position=[0, 0], state=dict(spawning=True, alive=False),
                         slot=0, type='Logic')
            controller = dict(controllerName='STAND', controllerVelocity=[-512, -1280],
                              stand=dict(image=0, ticks=80-frame) if game == 'x1' else None)
            self.rows.append(dict(
                frame=frame, inputs=2, input=keys, movieSha256=self.identity['movieSha256'], core='BSNESv115+',
                complete=False, assisted=False, unmapped=['native identities'],
                player=dict(position=[(0x12345 + frame) << 8, 0x6789 << 8], velocity=[-512, -1280],
                            health=16 << 16, state=dict(player=controller, alive=True),
                            animation=dict(sequence='Stand', frame=frame, timer=80-frame)),
                entities={'entity:2:1': actor, 'entity:4:1': logic},
                camera=dict(position=[13 << 16, 31 << 16], state=dict(size=[256 << 16, 224 << 16])),
                other=dict(rng=12345, timing=dict(engineFrame=30), level=dict(game=game.upper(), stage=7, checkpoint=0),
                           triggers={})))
        self.write()

    def write(self):
        self.trace.write_bytes(gzip.compress(''.join(json.dumps(r)+'\n' for r in self.rows).encode()))
        self.native.write_bytes(gzip.compress(self.samples))
        self.entry = dict(self.identity, native=dict(
            kind='low-wram', firstFrame=0, lastFrame=2, scenePath=self.native.name,
            sceneSha256=hashlib.sha256(self.samples).hexdigest()))

    def compare(self):
        return scene.compare(self.movie, self.trace, self.entry, [], self.root)

    def test_archive_without_a_decoder_is_reported_separately_from_a_missing_trace(self):
        from unittest.mock import patch
        with patch.object(scene, 'zstd', None):
            self.assertEqual(self.compare()['status'], 'compared')
            self.trace.rename(self.trace.with_suffix('.zst'))
            result = scene.batch([self.movie], self.root, {}, [], self.root)['movies'][0]
            self.assertEqual(result['status'], 'invalid')
            self.assertIn('Zstandard', result['reason'])

    def test_archived_trace_retains_the_full_report_and_cannot_mask_conflicts(self):
        try:
            from compression import zstd
        except ImportError:
            self.skipTest("Zstandard trace reader requires Python 3.14")
        entries = {self.identity['movieSha256']: self.entry}

        def batch():
            return scene.batch([self.movie], self.root, entries, [], self.root)

        expected = batch()
        archive = self.trace.with_suffix('.zst')
        content = gzip.decompress(self.trace.read_bytes())
        packed = zstd.compress(content, options={zstd.CompressionParameter.checksum_flag: 1})
        archive.write_bytes(packed)
        self.assertEqual(batch()['byStatus'], {'invalid': 1})
        self.trace.unlink()
        self.assertEqual(batch(), expected)
        for invalid in (packed[:-1], packed[:-1] + bytes([packed[-1] ^ 1]), zstd.compress(content + b'{}\n')):
            with self.subTest(length=len(invalid)):
                archive.write_bytes(invalid)
                report = batch()
                self.assertEqual(report['byStatus'], {'invalid': 1})
                self.assertEqual(report['movies'][0]['comparedStates'], 0)
        archive.unlink()
        archived_by_hash = self.root / (self.identity['movieSha256'] + '.jsonl.zst')
        archived_by_hash.write_bytes(packed)
        self.assertEqual(batch(), expected)

    def test_exact_only_for_measured_fields_including_zero_and_held_game_ticks(self):
        for game in ('x1', 'x2', 'x3'):
            with self.subTest(game=game):
                self.fixture(game)
                result = self.compare()
                self.assertFalse(result['wholeSceneParity'])
                self.assertEqual(result['status'], 'compared')
                self.assertEqual(result['observedStates'], 3)
                self.assertEqual(result['observations']['hiddenSprites'], 3)
                self.assertEqual(result['observations']['logical'], 3)
                self.assertEqual(result['observations']['pending'], 3)
                for name in ('position', 'velocity', 'camera', 'health', 'rng', 'stage', 'checkpoint',
                             'motionCameraHealthRng', 'controllerFamily', 'image', 'imageTimer'):
                    self.assertEqual(result['metrics'][name]['equal'], 3, name)

    def test_live_obj_bits_are_independent_of_animation_facing_and_same_plane_order(self):
        for game, x in (('x1', 0xBA8), ('x2', 0x9D8), ('x3', 0x9D8)):
            with self.subTest(game=game):
                self.fixture(game)
                for i, row in enumerate(self.rows):
                    # The last byte here is intentionally different from the scene mask.
                    self.samples[i * scene.SIZE + x + 0x11] = [0x62, 0xF6, 0x32][i]
                    self.samples[i * scene.SIZE + x + 0xA2] = 0x20
                    row['player'].update(visible=True, layers=[dict(frame=99)],
                                         draw=dict(group='actors', layer=int(i == 2), order=12 - i))
                self.write()
                metrics = self.compare()['metrics']
                self.assertEqual(metrics['motionCameraHealthRng']['equal'], 3)
                self.assertEqual(metrics['playerObjPriority'], dict(equal=2, different=1, unavailable=0,
                                 firstDifference=dict(frame=1, native=3, managed=2)))

    def test_missing_draw_queues_stale_slots_and_other_passes_cannot_claim_obj_parity(self):
        self.fixture('x2')
        for i, row in enumerate(self.rows):
            self.samples[i * scene.SIZE + 0x9E9] = 0x22
            row['player']['visible'] = True
        self.rows[1]['player']['draw'] = dict(group='hud', layer=0, order=0)
        self.rows[2]['player']['draw'] = dict(group='actors', layer=0, order=0)
        self.samples[2 * scene.SIZE + 0x9D9] = 0
        self.write()
        self.assertEqual(self.compare()['metrics']['playerObjPriority'],
                         dict(equal=0, different=0, unavailable=3, firstUnavailable=0))

    def test_invalid_graphics_metadata_fails_even_on_managed_only_inspection(self):
        for field, value in (('layer', True), ('order', -1), ('group', ''), ('layer', 2)):
            for target in ('player', 'entity'):
                with self.subTest(field=field, value=value, target=target):
                    self.fixture('x1')
                    actor = self.rows[0]['player'] if target == 'player' else self.rows[0]['entities']['entity:2:1']
                    actor['draw'] = dict(group='actors', layer=0, order=4)
                    actor['draw'][field] = value
                    self.write()
                    with self.assertRaisesRegex(ValueError, 'draw'):
                        self.compare()

    def test_entity_census_includes_hidden_and_dormant_actors_but_only_links_live_or_pending(self):
        for game, slot in (('x1', 0xE68), ('x2', 0xD18), ('x3', 0xD58)):
            with self.subTest(game=game):
                self.fixture(game)
                for frame, row in enumerate(self.rows):
                    self.samples[frame * scene.SIZE + slot] = 1
                    actors = row['entities']
                    if frame == 2:
                        actors.clear()
                        continue
                    hidden = actors['entity:2:1']
                    hidden['slot'] = slot
                    actors['entity:5:1'] = dict(hidden, visible=True, slot=slot + 64, position=[1, 0])
                    actors['entity:6:1'] = dict(hidden, state=dict(alive=False, spawning=False))
                self.samples[slot + 64] = 1
                self.rows[1]['entities']['entity:4:1']['slot'] = slot
                self.write()
                totals = dict(actors=8, logical=2, hiddenSprites=4, pending=2)
                self.assertEqual(self.compare()['observations'], dict(
                    totals, occupiedEnemySlots=4, linkedPositionsEqual=1, linkedPositionsDifferent=1,
                    noUniqueManagedLink=2, linksToEmptySlots=1))
                managed = scene.compare(self.movie, self.trace, None, [], self.root)
                self.assertEqual(managed['observations'], totals)

    def test_two_generations_cannot_link_different_slots_in_one_registry_frame(self):
        self.fixture('x2')
        row = self.rows[1]
        for generation, address in ((1, 0xD18), (2, 0xD58)):
            row['entities'][f'entity:2:{generation}'] = dict(
                type='XSharp.Engine.Entities.Enemies.Scriver', index=2, slot=address,
                position=[0, 0], visible=False, state=dict(alive=True, spawning=False))
            self.samples[scene.SIZE + address] = 1
            self.samples[scene.SIZE + address + 10] = 9
        self.rows[0]['entities'].pop('entity:2:1')
        self.rows[2]['entities'].pop('entity:2:1')
        self.write()
        for entry in (self.entry, None):
            with self.subTest(paired=bool(entry)):
                observed = []
                with self.assertRaisesRegex(ValueError, 'identity.*frame 1'):
                    scene.compare(self.movie, self.trace, entry, [], self.root, actor_observer=observed.append)
                self.assertFalse(observed)

    def test_managed_registry_identity_and_trigger_references_are_checked_per_frame(self):
        for fault in ('malformed', 'zero', 'alias', 'index', 'bool', 'player', 'type', 'stale', 'trigger'):
            with self.subTest(fault=fault):
                self.fixture('x1')
                row = self.rows[1]
                actors = row['entities']
                key = 'entity:2:1'
                if fault in ('malformed', 'zero', 'alias'):
                    bad = dict(malformed='other', zero='entity:2:0', alias='entity:02:1')[fault]
                    actors[bad] = actors.pop(key)
                elif fault == 'index':
                    actors[key]['index'] = 3
                elif fault == 'bool':
                    actors['entity:1:1'] = dict(actors.pop(key), index=True)
                elif fault == 'player':
                    row['player']['index'] = 2
                elif fault == 'type':
                    actors[key]['type'] = 'DifferentOwner'
                elif fault == 'stale':
                    actors['entity:2:2'] = actors.pop(key)
                    # The last frame still claims generation one.
                else:
                    row['other']['triggers']['entity:2:2'] = dict(enabled=True, contacts=[])
                self.write()
                with self.assertRaisesRegex(ValueError, 'identity'):
                    self.compare()

    def test_repeated_entity_key_reuses_only_its_parsed_numbers(self):
        # The same textual key can belong to unrelated actors in another movie.
        scene._entity_parts.cache_clear()
        self.addCleanup(scene._entity_parts.cache_clear)
        self.compare()
        before = scene._entity_parts.cache_info()
        for row in self.rows:
            row['entities']['entity:2:1']['type'] = 'NewMovieActor'
        self.write()
        self.assertEqual(self.compare()['actorComparison']['states'], 3)
        after = scene._entity_parts.cache_info()
        self.assertGreater(after.hits, before.hits)
        self.assertEqual(after.misses, before.misses)
        self.assertIsNotNone(after.maxsize)
        self.rows[1]['entities']['entity:2:1']['type'] = 'UnannouncedReplacement'
        self.write()
        with self.assertRaisesRegex(ValueError, 'identity at frame 1'):
            self.compare()

    def test_integer_vectors_preserve_exact_types_and_lengths(self):
        for length in (0, 1, 2, 3, 4):
            for value in (None, (), (0, 1), [], [1], [-1, 0], [1, True], [False, 2],
                          [None, 3], [2, 0.0], [1, 2, 3], [1, 2, 3, 4], [1, 2, 3, False]):
                with self.subTest(length=length, value=value):
                    expected = isinstance(value, list) and len(value) == length and all(
                        type(n) is int for n in value)
                    self.assertIs(scene.vector(value, length), expected)

    def test_reused_index_can_change_type_with_a_new_generation(self):
        for row in self.rows[1:]:
            actors = row['entities']
            actors['entity:2:2'] = dict(actors.pop('entity:2:1'), index=2, type='Replacement')
            row['other']['triggers']['entity:2:2'] = dict(enabled=True, contacts=[])
        self.write()
        self.assertEqual(self.compare()['actorComparison']['states'], 3)

    def test_census_preserves_zero_counts_and_the_empty_inventory(self):
        for row in self.rows:
            row['entities'].clear()
        self.write()
        self.assertEqual(self.compare()['observations'], {})
        self.rows[1]['entities']['entity:5:1'] = dict(
            type='Visible', slot=0, position=[1, 0], visible=True, state=dict(spawning=False, alive=True))
        self.write()
        self.assertEqual(self.compare()['observations'], dict(actors=1, logical=0, hiddenSprites=0, pending=0))

    def test_order_observer_does_not_replace_the_recorded_layer_result(self):
        self.fixture("x3")
        for index, address in ((5, 0x1858), (6, 0x1878)):
            slot = scene.SIZE + address
            self.samples[slot:slot+2] = bytes((1, 1))
            self.samples[slot+10] = 0x37
            self.samples[slot+14] = 0x81
            self.samples[slot+17] = 0x20
            self.rows[1]["entities"][f"entity:{index}:1"] = dict(
                type="XSharp.Engine.Entities.Effects.X3FrostFragment", index=index, slot=address,
                position=[0, 0], velocity=[0, 0], visible=True, state=dict(alive=True, spawning=False),
                draw=dict(group="actors", layer=0, order=10-index))
        for selector, expected in ((0, None), (2, 0)):
            self.samples[scene.SIZE + 0x1878 + 18] = selector
            self.write()
            observed = []
            result = scene.compare(self.movie, self.trace, self.entry, [], self.root,
                                   order_observer=lambda *pair: observed.append(pair))
            self.assertEqual([(1, 0x1878, 0x1858, expected, 0)], observed)
            self.assertEqual(self.compare(), result)

    def test_observer_receives_validated_rows_only_and_never_replaces_final_checks(self):
        seen = []

        def observe(frame, row):
            seen.append((frame, row['input']))

        def run():
            return scene.compare(self.movie, self.trace, self.entry, [], self.root, observer=observe)

        self.assertEqual(run(), self.compare())
        self.assertEqual(seen, [(0, None), (1, 20), (2, 0)])
        seen.clear()
        self.rows[1]['input'] = 0
        self.write()
        with self.assertRaisesRegex(ValueError, 'input'):
            run()
        self.assertEqual(seen, [(0, None)])
        self.rows[1]['input'] = 20
        self.write()
        self.entry['native']['sceneSha256'] = '0' * 64
        with self.assertRaisesRegex(ValueError, 'digest'):
            run()

    def x2_animation_trace(self):
        self.fixture('x2')
        for frame, row in enumerate(self.rows):
            probe = dict(supported=True, updates=frame, shots=[], transfers=[],
                         frameFlags=0, flags=0, scriptAddress=0, timer=80-frame, cachedFrame=0)
            controller = row['entities']['entity:2:1']
            controller['type'] = 'XSharp.Gameplay.X2.PlayerWeaponController'
            controller['nativeActor'] = dict(x2PlayerAnimation=probe)
            self.samples[8192 * frame + 0x9CC] = (255 + frame) & 255
        self.write()
        return [r['entities']['entity:2:1']['nativeActor']['x2PlayerAnimation'] for r in self.rows]

    def test_opting_into_x2_script_does_not_replace_the_visible_image(self):
        probes = self.x2_animation_trace()
        probes[1]['frameFlags'] = 128
        probes[2].update(frameFlags=34, shots=[44], transfers=[
            dict(vramIncrement=128, destinationWord=24576, sourceAddress=3069344, byteCount=512)])
        self.write()
        output = self.compare()
        self.assertFalse(output['wholeSceneParity'])
        self.assertEqual(output['metrics']['image']['equal'], 3)
        report = output['x2PlayerAnimation']
        self.assertEqual(report['status'], 'compared')
        self.assertEqual(report['metrics']['scriptAddress']['equal'], 3)
        self.assertEqual(report['metrics']['frameFlags']['firstDifference']['frame'], 1)
        self.assertEqual(report['metrics']['image']['firstDifference']['frame'], 2)
        self.assertEqual(report['metrics']['dispatch']['equal'], 3)
        self.assertEqual(report['transferBytes'], 512)
        self.assertEqual(report['shots'], 1)
        self.assertNotIn('transferQueue', report['metrics'])

    def test_x2_animation_rejects_missing_source_and_malformed_updates(self):
        for fault in ('missing', 'timer', 'shot', 'dispatch', 'repeat'):
            with self.subTest(fault=fault):
                probes = self.x2_animation_trace()
                if fault == 'missing':
                    del self.rows[1]['entities']['entity:2:1']
                elif fault == 'timer':
                    probes[1]['timer'] = True
                elif fault == 'shot':
                    probes[1]['shots'] = [3]
                elif fault == 'dispatch':
                    probes[1]['updates'] = 3
                else:
                    probes[1]['updates'] = 0
                self.write()
                with self.assertRaisesRegex(ValueError, 'X2 animation'):
                    self.compare()

    def x2_animation_reload(self):
        probes = self.x2_animation_trace()
        before, now = self.rows[1:3]
        before['player']['state'].update(alive=False, dead=True)
        before['player']['state']['player']['controllerName'] = 'DYING'
        now['player']['state'].update(alive=False, dead=False)
        now['player']['state']['player']['controllerName'] = 'NONE'
        now['entities']['entity:2:2'] = now['entities'].pop('entity:2:1')
        probes[2].clear()
        probes[2].update(supported=True, updates=1, restarts=1, awaitingSpawn=True, shots=[], transfers=[])
        return probes

    def test_x2_animation_distinguishes_reload_from_observer_loss(self):
        self.x2_animation_reload()
        self.write()
        report = self.compare()['x2PlayerAnimation']
        self.assertEqual(report['restarts'], 1)
        self.assertEqual(report['updates'], 1)
        self.assertEqual(report['metrics']['image']['unavailable'], 1)
        self.assertEqual(report['metrics']['dispatch']['different'], 1)

    def test_x2_animation_rejects_unverified_restarts_and_extra_observers(self):
        for fault in ('alive', 'wrong-state', 'wrong-generation', 'advance', 'shot', 'duplicate', 'same'):
            with self.subTest(fault=fault):
                probes = self.x2_animation_reload()
                last = self.rows[2]
                if fault == 'alive':
                    self.rows[1]['player']['state']['dead'] = False
                elif fault == 'wrong-state':
                    last['player']['state']['player']['controllerName'] = 'WALK'
                elif fault == 'wrong-generation':
                    probes[2]['restarts'] = 3
                elif fault == 'advance':
                    probes[2]['updates'] = 2
                elif fault == 'shot':
                    probes[2]['shots'] = [0]
                elif fault == 'duplicate':
                    self.rows[1]['entities']['entity:7:1'] = self.rows[1]['entities']['entity:2:1']
                elif fault == 'same':
                    last['entities']['entity:2:1'] = last['entities'].pop('entity:2:2')
                self.write()
                with self.assertRaisesRegex(ValueError, 'X2 animation'):
                    self.compare()

    def test_x2_animation_unsupported_start_is_explicit(self):
        for probe in self.x2_animation_trace():
            probe.clear()
            probe.update(supported=False, reason='Unsupported sprite page')
        self.write()
        output = self.compare()
        self.assertEqual(output['x2PlayerAnimation']['status'], 'unsupported')
        self.assertNotIn('metrics', output['x2PlayerAnimation'])
        self.assertEqual(output['metrics']['image']['equal'], 3)

    def test_x2_transfer_queue_is_pinned_and_uses_display_frame_order(self):
        probes = self.x2_animation_trace()
        probes[1]['transfers'] = [
            dict(vramIncrement=128, destinationWord=24576, sourceAddress=3069344, byteCount=512)]
        self.samples[8192 * 2 + 0x9CC] = 0  # No native dispatch on the last display.
        self.write()
        directory = self.root / 'XSharp.Tests/Fixtures/X2'
        directory.mkdir(parents=True)
        csv = ('frame,transfers\n1,128:24576:3069344:512\n')
        path = directory / 'player-graphics-transfers-control.csv'
        path.write_bytes(csv.replace('\n', '\r\n').encode())
        meta = dict(movie_sha256=self.identity['movieSha256'], rom_sha1=self.identity['romSha1'],
                    fixture_sha256=hashlib.sha256(csv.encode()).hexdigest(),
                    logic_updates=1, requests=1, transfers=1, transfer_bytes=512)
        (directory / 'x2-player-graphics-source.json').write_text(json.dumps(meta), encoding='utf-8')
        result = self.compare()['x2PlayerAnimation']
        self.assertEqual(result['metrics']['dispatch']['firstDifference']['frame'], 2)
        self.assertEqual(result['metrics']['transferQueue']['equal'], 3)
        probes[1]['transfers'][0]['sourceAddress'] += 1
        self.write()
        result = self.compare()['x2PlayerAnimation']
        self.assertEqual(result['metrics']['transferQueue']['firstDifference']['frame'], 1)
        path.write_bytes(b'changed')
        with self.assertRaisesRegex(ValueError, 'X2 animation'):
            self.compare()

    def test_x2_landing_request_keeps_its_own_image_and_timer_before_idle(self):
        self.fixture('x2')
        self.rows[0]['player']['state']['player'].update(
            landing=dict(image=29, ticks=3), request=dict(image=29))
        self.samples[0x9D8 + 0x13] = 3
        self.samples[0x9D8 + 0x17] = 29
        self.write()
        result = self.compare()
        self.assertEqual(result['metrics']['image']['equal'], 3)
        self.assertEqual(result['metrics']['imageTimer']['equal'], 3)

    def test_x1_uses_post_shake_scroll_even_if_another_camera_value_would_match(self):
        first = self.rows[0]['camera']
        first['position'][1] = 29 << 16
        first['foreground'] = [13 << 16, 31 << 16]
        # A correct anchor cannot rescue a wrong foreground, even by one subpixel.
        self.rows[1]['camera']['foreground'] = [13 << 16, (31 << 16) + 1]
        self.write()
        metrics = self.compare()['metrics']
        self.assertEqual(metrics['camera']['equal'], 2)
        self.assertEqual(metrics['camera']['firstDifference']['frame'], 1)
        self.assertEqual(metrics['motionCameraHealthRng']['equal'], 2)

    def test_x2_compares_the_post_clamp_pulse_without_selecting_the_closer_coordinate(self):
        self.fixture('x2')
        # $00:E104 adds the surviving pulse to $1E5D. The anchor stays put.
        struct.pack_into('<H', self.samples, 0x1E5D, 15)
        self.rows[0]['camera']['foreground'] = [15 << 16, 31 << 16]
        self.rows[1]['camera']['foreground'] = [(13 << 16) + 1, 31 << 16]
        # Legacy row 2 has only the anchor.
        self.write()
        metrics = self.compare()['metrics']
        self.assertEqual(metrics['camera']['equal'], 2)
        self.assertEqual(metrics['camera']['firstDifference']['frame'], 1)
        self.assertEqual(metrics['motionCameraHealthRng']['equal'], 2)

    def test_x3_camera_keeps_its_own_measurement(self):
        self.fixture('x3')
        self.rows[0]['camera']['foreground'] = [13 << 16, 33 << 16]
        self.write()
        self.assertEqual(self.compare()['metrics']['camera']['equal'], 3)

    def test_invalid_foreground_cannot_fall_back_to_tracking_position(self):
        self.rows[1]['camera']['foreground'] = [13 << 16]
        self.write()
        with self.assertRaisesRegex(ValueError, 'camera'):
            self.compare()

    def test_subpixels_and_stored_vs_physical_velocity(self):
        self.rows[0]['player']['position'][0] += 1
        self.rows[1]['player']['velocity'][0] += 2
        self.rows[2]['player']['state']['player']['controllerVelocity'][1] *= -1
        self.rows[2]['camera']['position'][1] += 1
        self.write()
        metrics = self.compare()['metrics']
        self.assertEqual(metrics['position']['firstDifference']['frame'], 0)
        self.assertEqual(metrics['velocity']['firstDifference']['frame'], 2)
        self.assertEqual(metrics['camera']['firstDifference']['frame'], 2)
        self.assertEqual(metrics['motionCameraHealthRng']['equal'], 1)

    def test_zeroed_slot_and_unmapped_pose_are_not_matches(self):
        self.samples[0xBA9] = 0
        self.rows[1]['player']['state']['player']['stand'] = None
        self.rows[1]['player']['animation'] = None
        self.write()
        metrics = self.compare()['metrics']
        self.assertEqual(metrics['position']['unavailable'], 1)
        self.assertEqual(metrics['image']['unavailable'], 2)
        self.assertEqual(metrics['camera']['equal'], 3)

    def test_game_specific_globals_use_observed_values_on_every_input(self):
        for game, counter, light, lives, equipment, tanks, flags in (
                ('x1', 0xB9C, 0xB3, 0x1F80, 0x1F99, 0x1F83, 0x1F88),
                ('x2', 0x9CC, 0xB4, 0x1FB3, 0x1FD0, 0x1FB6, 0x1FBB),
                ('x3', 0x9CC, 0xB4, 0x1FB4, 0x1FD1, 0x1FB7, 0x1FBC)):
            with self.subTest(game=game):
                self.fixture(game)
                slot = 0xBA8 if game == 'x1' else 0x9D8
                for i, row in enumerate(self.rows):
                    data = memoryview(self.samples)[i * 8192:(i + 1) * 8192]
                    data[counter], data[light], data[lives] = (255 + i) & 255, 0x87, 2
                    data[equipment], data[equipment+1], data[equipment+3] = 0xF6, 21, 0xA1
                    data[tanks:tanks+4] = bytes((0x80, 0x8E, 4, 0))
                    data[flags], data[flags+14] = 0xC1, 0x4B
                    data[flags-1], data[flags+13] = 128, 0
                    data[slot+0x33], data[slot+0x6B] = 16, 3-i
                    row['player']['timers'] = dict(invincibility=3-i)
                    row['player']['state']['invincible'] = True
                    if game == 'x3':
                        data[0x1FD7], data[0x9CB] = 0x49, 17
                    row['other']['globals'] = dict(
                        logicCounter=(255+i) & 255, taskCounter=17 if game == 'x3' else None,
                        brightness=7, healthCapacity=21 << 16, chargeMapped=False,
                        inventory=dict(lives=2, heartTankCount=3, armorMask=6, subTanks=[0, 14, -1, -1],
                                       chipMask=4 if game == 'x3' else None, rideArmorMask=9 if game == 'x3' else None,
                                       weaponMask=129, selectedWeaponOffset=16,
                                       weaponEnergy=[[3, 2]] + [None]*6 + [[11, 1]]))
                self.rows[1]['other']['globals']['logicCounter'] = 255  # repeated engine frame
                self.rows[2]['other']['globals']['inventory']['lives'] -= 1
                self.samples[2*8192+flags-1] = 129  # one fractional unit, unchanged flag byte
                self.write()
                result = self.compare()
                self.assertFalse(result['wholeSceneParity'])
                metrics = result['metrics']
                self.assertEqual(dict(frame=1, native=0, managed=255), metrics['logicCounter']['firstDifference'])
                self.assertEqual(2, metrics['lives']['firstDifference']['frame'])
                for key in ('healthCapacity', 'heartTankCount', 'armorMask', 'subTanks', 'weaponMask',
                            'selectedWeaponOffset', 'brightness', 'invincibilityTimer'):
                    self.assertEqual(3, metrics[key]['equal'], key)
                for key in ('taskCounter', 'chipMask', 'rideArmorMask'):
                    self.assertEqual(3, metrics[key]['equal' if game == 'x3' else 'unavailable'], key)
                self.assertEqual(2, metrics['weaponEnergy']['equal'])
                self.assertEqual(2, metrics['weaponEnergy']['firstDifference']['frame'])
                if game == 'x1':  # Legacy globals contained no X1 energy observation.
                    for row in self.rows:
                        row['other']['globals']['inventory']['weaponEnergy'] = None
                    self.write()
                    self.assertEqual(3, self.compare()['metrics']['weaponEnergy']['unavailable'])

    def test_old_rows_keep_finite_damage_timers_without_inventing_inventory_or_charge(self):
        for row in self.rows:
            row['player']['timers'] = dict(invincibility=0)
            row['player']['state']['invincible'] = False
        self.rows[1]['player']['state']['invincible'] = True  # indefinite
        self.samples[2*8192+0xBA9] = 0
        self.write()
        metrics = self.compare()['metrics']
        self.assertEqual(1, metrics['invincibilityTimer']['equal'])
        self.assertEqual(2, metrics['invincibilityTimer']['unavailable'])
        for key in ('logicCounter', 'brightness', 'healthCapacity', 'armorMask', 'chargePhase', 'weaponMask'):
            self.assertEqual(3, metrics[key]['unavailable'], key)

    def test_ready_uses_an_active_native_record_and_rejects_stale_progress(self):
        for game, base, cursor in (('x1', 0x1CE8, 0xAF76), ('x2', 0x1CF8, 0xC7D1), ('x3', 0x1CF8, 0xAAC4)):
            with self.subTest(game=game):
                self.fixture(game)
                for i, row in enumerate(self.rows):
                    data = memoryview(self.samples)[i * 8192:(i + 1) * 8192]
                    data[0xBA9 if game == 'x1' else 0x9D9] = 0
                    if game == 'x1':
                        data[0xD3], data[0xD4] = 2, 1
                    else:
                        data[0xD0:0xD4] = bytes((2, 4, 2, 1))
                        if game == 'x3':
                            data[0x1FAE] = 5
                    data[base], data[base+1], data[base+10] = (0 if i == 2 else 1), 1, 10
                    data[base+12], data[base+0x16] = (11 if i == 0 else 0), 0x19
                    data[base+0x13] = 2 if i == 0 else 8
                    struct.pack_into('<H', data, base+0x14, cursor if i == 0 else cursor+75)
                    row['other']['timing']['ready'] = 142 if i == 0 else 2
                self.write()
                metric = self.compare()['metrics']['readyRemaining']
                self.assertEqual(1, metric['equal'])
                self.assertEqual(dict(frame=1, native=1, managed=2), metric['firstDifference'])
                self.assertEqual(2, metric['firstUnavailable'])

    def test_charge_requires_an_applicable_native_controller_and_a_live_slot(self):
        for game in ('x1', 'x2', 'x3'):
            with self.subTest(game=game):
                self.fixture(game)
                slot = 0xBA8 if game == 'x1' else 0x9D8
                for i, row in enumerate(self.rows):
                    data = memoryview(self.samples)[i * 8192:(i + 1) * 8192]
                    data[slot+0x57], data[slot+0x58], data[slot+0x5A] = 7, 2, 1
                    row['other']['globals'] = dict(logicCounter=None, taskCounter=None, healthCapacity=16 << 16,
                                                   brightness=15, inventory=None, chargeMapped=i != 1)
                    player = row['player']['state']['player']
                    player['x1Charge' if game == 'x1' else 'charge'] = dict(
                        countdown=7, counter=7, phase=4, paletteTimer=1)
                self.samples[2*8192+slot+1] = 0
                self.write()
                metrics = self.compare()['metrics']
                self.assertEqual(1, metrics['chargeClock']['equal'])
                self.assertEqual(1, metrics['chargePaletteTimer']['equal'])
                self.assertEqual(dict(frame=0, native=2, managed=4), metrics['chargePhase']['firstDifference'])
                self.assertEqual(2, metrics['chargePhase']['unavailable'])
                self.assertEqual(3, metrics['weaponMask']['unavailable'])

    def test_armor_actions_extend_only_the_live_native_selection(self):
        for game, offsets in (('x2', (20, 18, 16)), ('x3', (18, 16, 14))):
            with self.subTest(game=game):
                self.fixture(game)
                for i, (row, offset) in enumerate(zip(self.rows, offsets, strict=True)):
                    data = memoryview(self.samples)[i*8192:(i+1)*8192]
                    data[0xA0B] = offset
                    data[(0x1FB9 if game == 'x2' else 0x1FBA) + offset] = 0x40
                    data[0xA2F], data[0xA30], data[0xA32] = 183, 8, 2
                    data[0x1FD0 if game == 'x2' else 0x1FD1] = 7
                    if game == 'x3':
                        data[0x1FD7] = 0x20
                    mapped = game == 'x2' or offset != 18  # Hyper Charge owns a separate controller.
                    row['other']['globals'] = dict(
                        logicCounter=None, taskCounter=None, brightness=15, healthCapacity=16 << 16,
                        chargeMapped=mapped, inventory=dict(lives=2, heartTankCount=0, armorMask=7,
                            chipMask=2 if game == 'x3' else None, rideArmorMask=0 if game == 'x3' else None,
                            subTanks=[-1]*4, weaponMask=0 if offset > 16 else 1 << (offset//2-1),
                            selectedWeaponOffset=offset if i != 1 else 0, weaponEnergy=[None]*8))
                    row['player']['state']['player']['charge'] = dict(counter=183, phase=8, paletteTimer=2)
                self.write()
                metrics = self.compare()['metrics']
                selection = metrics['selectedWeaponOffset']
                self.assertEqual(2, selection['equal'])
                self.assertEqual(dict(frame=1, native=offsets[1], managed=0), selection['firstDifference'])
                self.assertEqual(3, metrics['weaponMask']['equal'])
                self.assertEqual(3, metrics['weaponEnergy']['unavailable'])
                for key in ('chargePhase', 'chargeClock', 'chargePaletteTimer'):
                    self.assertEqual(3 if game == 'x2' else 2, metrics[key]['equal'], key)
                self.samples[0x9D9] = 0
                self.samples[8192+0xA0B] = offsets[0]+2
                self.rows[2]['other']['globals']['inventory']['selectedWeaponOffset'] = None
                self.write()
                self.assertEqual(3, self.compare()['metrics']['selectedWeaponOffset']['unavailable'])

    def test_weapon_selection_rejects_odd_and_out_of_family_offsets(self):
        for game, maximum in (('x1', 16), ('x2', 20), ('x3', 18)):
            self.fixture(game)
            for invalid in (True, maximum-1, maximum+2):
                with self.subTest(game=game, invalid=invalid):
                    self.rows[0]['other']['globals'] = dict(
                        logicCounter=None, taskCounter=None, brightness=15, healthCapacity=16 << 16,
                        chargeMapped=False, inventory=dict(lives=2, heartTankCount=0, armorMask=0,
                            chipMask=0 if game == 'x3' else None, rideArmorMask=0 if game == 'x3' else None,
                            subTanks=[-1]*4, weaponMask=0, selectedWeaponOffset=invalid, weaponEnergy=[None]*8))
                    self.write()
                    with self.assertRaisesRegex(ValueError, 'global'):
                        self.compare()

    def test_native_x2_base_charge_includes_idle_counter_and_excludes_armed_or_special_slots(self):
        self.fixture('x2')
        for i, row in enumerate(self.rows):
            data = memoryview(self.samples)[i*8192:(i+1)*8192]
            data[0xA2F], data[0xA30], data[0xA32] = ((103, 0, 0), (0, 2, 0), (20, 4, 4))[i]
            row['other']['globals'] = dict(logicCounter=None, taskCounter=None, healthCapacity=16 << 16,
                                           brightness=15, chargeMapped=True, x2BaseCharge=None,
                                           inventory=dict(lives=2, heartTankCount=0, armorMask=0, subTanks=[-1]*4,
                                                          chipMask=None, rideArmorMask=None, weaponMask=0,
                                                          selectedWeaponOffset=0, weaponEnergy=[None]*8))
            row['player']['state']['player']['charge'] = dict(
                counter=(103, 0, 20)[i], phase=(0, 0, 4)[i], paletteTimer=(0, 0, 4)[i])
        self.write()
        metrics = self.compare()['metrics']
        self.assertEqual(3, metrics['chargeClock']['equal'])
        self.assertEqual(3, metrics['chargePaletteTimer']['equal'])
        self.assertEqual(2, metrics['x2BaseCharging']['equal'])
        self.assertEqual(dict(frame=1, native=True, managed=False), metrics['x2BaseCharging']['firstDifference'])

        self.samples[0x1FD0] = 2
        self.samples[8192+0xA0B] = 2
        self.rows[2]['other']['globals']['inventory']['armorMask'] = 2
        self.write()
        self.assertEqual(3, self.compare()['metrics']['x2BaseCharging']['unavailable'])

    def test_x2_elapsed_buster_observes_real_active_clock_and_skips_released_native_bytes(self):
        self.fixture('x2')
        for i, row in enumerate(self.rows):
            data = memoryview(self.samples)[i * 8192:(i + 1) * 8192]
            data[0xA2F], data[0xA30] = ((7, 2), (70, 0), (13, 6))[i]
            row['other']['globals'] = dict(logicCounter=None, taskCounter=None, healthCapacity=16 << 16,
                                           brightness=15, inventory=None, chargeMapped=False,
                                           x2BaseCharge=dict(active=i != 1, elapsed=(6, 0, 269)[i]))
        self.write()
        metrics = self.compare()['metrics']
        self.assertEqual(3, metrics['x2BaseCharging']['equal'])
        self.assertEqual(1, metrics['chargeClock']['equal'])
        self.assertEqual(1, metrics['chargeClock']['unavailable'])
        self.assertEqual(dict(frame=0, native=7, managed=6), metrics['chargeClock']['firstDifference'])
        self.assertEqual(3, metrics['chargePhase']['unavailable'])
        self.assertEqual(3, metrics['chargePaletteTimer']['unavailable'])

        self.rows[0]['other']['globals']['x2BaseCharge']['active'] = False
        self.rows[1]['other']['globals']['x2BaseCharge'] = None
        self.samples[2*8192+0x9D9] = 0
        self.write()
        metrics = self.compare()['metrics']
        self.assertEqual(3, metrics['chargeClock']['unavailable'])
        self.assertEqual(2, metrics['x2BaseCharging']['unavailable'])
        self.assertEqual(dict(frame=0, native=True, managed=False), metrics['x2BaseCharging']['firstDifference'])

        for invalid in (dict(active=1, elapsed=7), dict(active=True, elapsed=-1), [], dict(active=False)):
            self.rows[0]['other']['globals']['x2BaseCharge'] = invalid
            self.write()
            with self.assertRaisesRegex(ValueError, 'global'):
                self.compare()

    def test_x1_resource_key_requires_a_settled_request_and_matching_stage(self):
        for i, row in enumerate(self.rows):
            data = memoryview(self.samples)[i * 8192:(i + 1) * 8192]
            data[0xD2:0xD4] = bytes((4, 4))
            data[0x1F08:0x1F0B] = bytes((6, 1, 2))
            row['other']['globals'] = dict(logicCounter=None, taskCounter=None, healthCapacity=16 << 16,
                                           brightness=15, inventory=None, chargeMapped=False,
                                           resourceKey=[6, 1, 2 if i == 0 else 3])
        self.samples[8192+0x40] = 2
        self.write()
        result = self.compare()['metrics']['resourceKey']
        self.assertEqual(1, result['equal'])
        self.assertEqual(1, result['firstUnavailable'])
        self.assertEqual(dict(frame=2, native=[6, 1, 2], managed=[6, 1, 3]), result['firstDifference'])
        self.samples[0x1F7A] = 2
        self.write()
        self.assertEqual(2, self.compare()['metrics']['resourceKey']['unavailable'])

    def test_missing_weapon_scale_or_different_ownership_never_matches_energy(self):
        self.fixture('x3')
        for i, row in enumerate(self.rows):
            data = memoryview(self.samples)[i * 8192:(i + 1) * 8192]
            data[0x1FBC] = 0x40 if i else 0
            data[0xA0B] = 18  # outside the eight Maverick slots
            row['other']['timing']['paused'] = True
            row['other']['globals'] = dict(
                logicCounter=0, taskCounter=0, brightness=0, healthCapacity=16 << 16, chargeMapped=False,
                inventory=dict(lives=2, heartTankCount=0, armorMask=0, subTanks=[-1]*4,
                               chipMask=0, rideArmorMask=0, weaponMask=1 if i == 1 else 0,
                               selectedWeaponOffset=0, weaponEnergy=[None]*8))
        self.write()
        metrics = self.compare()['metrics']
        self.assertEqual(2, metrics['weaponMask']['equal'])
        self.assertEqual(2, metrics['weaponMask']['firstDifference']['frame'])
        for key in ('selectedWeaponOffset', 'weaponEnergy', 'brightness'):
            self.assertEqual(3, metrics[key]['unavailable'], key)
        inventory = self.rows[1]['other']['globals']['inventory']
        for malformed in ([True, 1], [1, False], [1, 0], [-1, 1], [1]):
            with self.subTest(malformed=malformed):
                inventory['weaponEnergy'][0] = malformed
                self.write()
                with self.assertRaisesRegex(ValueError, 'global'):
                    self.compare()

    def test_malformed_globals_are_rejected_even_without_a_capture(self):
        for field, value in (('logicCounter', True), ('brightness', 16), ('taskCounter', -1),
                             ('chargeMapped', 1), ('healthCapacity', False), ('inventory', {})):
            with self.subTest(field=field):
                obs = dict(logicCounter=None, taskCounter=None, brightness=15, healthCapacity=16 << 16,
                           chargeMapped=False, inventory=None)
                obs[field] = value
                self.rows[1]['other']['globals'] = obs
                self.write()
                self.native.unlink()
                with self.assertRaisesRegex(ValueError, 'global'):
                    self.compare()

    def test_untrusted_or_incomplete_streams_are_rejected(self):
        for change in ('cadence', 'complete', 'hash', 'order', 'input', 'missing', 'extra', 'duplicate', 'rounded', 'bool', 'no-other', 'invalid-actor'):
            with self.subTest(change=change):
                self.fixture('x2')
                row = self.rows[1]
                if change == 'cadence': row['assisted'] = True
                if change == 'complete': row['complete'] = True
                if change == 'hash': row['movieSha256'] = '0' * 64
                if change == 'order': row['frame'] = True
                if change == 'input': row['input'] = 0
                if change == 'missing': self.rows.pop()
                if change == 'extra': self.rows.append(row)
                if change == 'rounded': row['player']['position'][0] = float(row['player']['position'][0])
                if change == 'bool': row['player']['health'] = False
                if change == 'no-other': row['other'].pop('triggers')
                if change == 'invalid-actor': row['entities']['entity:2:1'].pop('visible')
                self.write()
                if change == 'duplicate':
                    data = gzip.decompress(self.trace.read_bytes()).replace(b'"frame": 0', b'"frame": 2, "frame": 0', 1)
                    self.trace.write_bytes(gzip.compress(data))
                with self.assertRaises(ValueError):
                    self.compare()

    def test_wrong_native_digest_and_short_trace(self):
        self.entry['native']['sceneSha256'] = '0' * 64
        with self.assertRaisesRegex(ValueError, 'digest'):
            self.compare()
        self.samples.pop()
        self.write()
        with self.assertRaisesRegex(ValueError, 'length'):
            self.compare()

    def test_missing_native_source_retains_managed_inventory_and_never_scores(self):
        self.native.unlink()
        data = self.compare()
        self.assertEqual(data['status'], 'managed-only')
        self.assertEqual(data['observedStates'], 3)
        self.assertEqual(data['comparedStates'], 0)
        self.assertNotIn('metrics', data)

    def test_power_on_failure_keeps_every_expected_state_and_no_observations(self):
        self.trace.unlink()
        with zipfile.ZipFile(self.movie, 'w') as archive:
            archive.writestr('Header.txt', 'Platform SNES\nCore BSNESv115+\nemuVersion Version 2.11\n'
                                          'SHA1 637079014421563283CDED6AEAA0604597B2E33C\n')
            archive.writestr('Input Log.txt', '[Input]\n|..|............|\n|..|.....S......|\n[/Input]\n')
        receipt = dict(exitCode=1, movieSha256=scene.inspect_movie(self.movie)['movieSha256'],
                       reason='Unsupported power-on start', movieStart='PowerOn')
        path = self.root / 'synthetic.failure.json'
        path.write_text(json.dumps(receipt))
        report = scene.batch([self.movie], self.root, {}, [], self.root)
        self.assertEqual(report['byStatus'], {'failed': 1})
        self.assertEqual(report['movies'][0]['movieStart'], 'PowerOn')
        self.assertEqual(report['statesIncludingStarts'], 3)
        self.assertEqual(report['observedStates'], 0)
        self.assertEqual(report['comparedStates'], 0)
        self.assertFalse(report['wholeSceneParity'])
        for override in (dict(movieStart='unknown'), dict(stage='X2/00'), dict(checkpoint=0),
                         dict(movieSha256='0' * 64)):
            with self.subTest(override=override):
                path.write_text(json.dumps(receipt | override))
                report = scene.batch([self.movie], self.root, {}, [], self.root)
                self.assertEqual(report['byStatus'], {'invalid': 1})

    def test_missing_failed_and_invalid_are_distinct_and_keep_all_denominators(self):
        self.trace.unlink()
        for status in ('missing', 'failed', 'invalid'):
            if status == 'failed':
                (self.root/'synthetic.failure.json').write_text(json.dumps(
                    dict(exitCode=1, reason='No starting pose adapter', stage='X1/07')))
            if status == 'invalid':
                self.write()  # conflicting failure and trace
            report = scene.batch([self.movie], self.root, {self.identity['movieSha256']: self.entry}, [], self.root)
            self.assertEqual(report['byStatus'], {status: 1})
            self.assertEqual(report['statesIncludingStarts'], 3)
            self.assertEqual(report['observedStates'], 0)
            self.assertFalse(report['wholeSceneParity'])


if __name__ == '__main__':
    unittest.main()
