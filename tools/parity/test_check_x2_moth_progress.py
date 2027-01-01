"""Offline unit checks. The real recording is opt-in and remains outside this tree."""
from copy import deepcopy
import os
from pathlib import Path
import unittest
from unittest.mock import patch

import check_x2_moth_progress as gate


class MothProgressTests(unittest.TestCase):
    def setUp(self):
        inventory = gate.scene.document(gate.scene.ROOT / 'docs/parity/movie-coverage.json')
        self.entry = gate.one(inventory['movies'])
        self.identity = {k: self.entry[k] for k in ('movie', 'movieSha256', 'game', 'inputs', 'core',
                                                     'romSha1', 'platform', 'emuVersion', 'startsFromSavestate')}
        launch = dict(movie=gate.MOVIE, movieSha256=gate.BK2, stage='X2/01', checkpoint=0, profile='x2',
                      exitCode=0, movieStart='CoreState', x1TransferTiming=False, originalGroundJumps=True)
        self.receipt = dict(self.identity, sceneSha256=gate.WRAM, traceSha256='a'*64, status='compared',
                            observedStates=569, comparedStates=569, wholeSceneParity=False, unmapped=['actors'],
                            metrics={k: dict(equal=569, unavailable=0, different=0) for k in gate.FIELDS})
        self.script_fields = ('image', 'frameFlags', 'timer', 'flags', 'scriptAddress', 'cachedFrame', 'dispatch')
        self.receipt['x2PlayerAnimation'] = dict(status='compared', updates=568, restarts=0, shots=3,
            metrics={k: dict(equal=569, different=0, unavailable=0) for k in self.script_fields})
        self.report = dict(schema='xsharp-movie-scene-diagnostic-v1', wholeSceneParity=False,
                           launches=[launch], movies=[self.receipt], hostSha256='b'*64,
                           assets={'XSharp.Assets.X2.dll': 'c'*64}, levels={'X2/01': 'd'*64})

    def test_receipts_pin_only_one_unassisted_x2_core_state(self):
        def check():
            gate.validate(self.identity, self.entry, self.report)

        check()
        for rows in ([], [self.receipt, self.receipt], [self.receipt, dict(self.receipt, movieSha256='e'*64)]):
            with self.assertRaises(ValueError):
                gate.one(rows)
        for source, key, wrong in (
                (self.entry['native'], 'sceneSha256', 'e'*64), (self.entry, 'core', 'other'),
                (self.report, 'wholeSceneParity', True), (self.report, 'hostSha256', ''),
                (self.report['levels'], 'X2/01', None), (self.receipt, 'sceneSha256', 'd'*64),
                (self.receipt, 'traceSha256', 'bad'), (self.receipt, 'status', 'managed-only'),
                (self.receipt, 'comparedStates', 568), (self.receipt, 'inputs', 568.0),
                (self.receipt, 'wholeSceneParity', True)):
            old, source[key] = source[key], wrong
            with self.subTest(key=key), self.assertRaises(ValueError):
                check()
            source[key] = old
        for key in ('capturedHolds', 'capturedScriptedInputs', 'externalSchedule'):
            self.report[key] = [1]
            with self.subTest(key=key), self.assertRaises(ValueError):
                check()
            del self.report[key]
        launch = self.report['launches'][0]
        for key, wrong in (('stage', 'X2/02'), ('checkpoint', False), ('profile', 'x3'), ('exitCode', 1),
                           ('movieStart', 'PowerOn'), ('x1TransferTiming', True), ('originalGroundJumps', False),
                           ('capturedHolds', [1]), ('scriptedInputs', [2])):
            self.report['launches'] = [{**launch, key: wrong}]
            with self.subTest(key=key), self.assertRaises(ValueError):
                check()

    def test_recomputed_scores_cannot_be_replaced_by_a_green_receipt(self):
        self.assertEqual(len(set(gate.FIELDS)), 28)
        self.assertTrue({'chargePhase', 'chargeClock', 'chargePaletteTimer', 'selectedWeaponOffset'} <= set(gate.FIELDS))
        self.assertIn('rawStateFamily', gate.FIELDS)
        self.assertIn('controllerFamily', gate.FIELDS)
        gate.compare_receipt(self.receipt, deepcopy(self.receipt))
        for field in gate.FIELDS:
            for category in ('unavailable', 'different'):
                altered = deepcopy(self.receipt)
                altered['metrics'][field].update(equal=568, **{category: 1})
                with self.subTest(field=field, category=category), self.assertRaises(ValueError):
                    gate.compare_receipt(self.receipt, altered)
        for key, value in (('traceSha256', 'e'*64), ('sceneSha256', 'e'*64), ('comparedStates', 0),
                           ('wholeSceneParity', True), ('metrics', {})):
            with self.subTest(key=key), self.assertRaises(ValueError):
                gate.compare_receipt(self.receipt, {**self.receipt, key: value})

    def test_projected_images_cannot_certify_the_separate_animation_script(self):
        for key, wrong in (('status', 'unsupported'), ('updates', 567), ('restarts', 1), ('shots', 0),
                           ('metrics', {})):
            changed = deepcopy(self.receipt)
            changed['x2PlayerAnimation'][key] = wrong
            with self.subTest(key=key), self.assertRaises(ValueError):
                gate.compare_receipt(self.receipt, changed)
        for field in self.script_fields:
            changed = deepcopy(self.receipt)
            changed['x2PlayerAnimation']['metrics'][field].update(equal=568, different=1)
            with self.subTest(field=field), self.assertRaises(ValueError):
                gate.compare_receipt(changed, self.receipt)
        missing = deepcopy(self.receipt)
        del missing['x2PlayerAnimation']
        with self.assertRaises(ValueError):
            gate.compare_receipt(self.receipt, missing)

    def test_green_counts_without_observed_frames_fail(self):
        with patch.object(gate.scene, 'document', side_effect=[{'movies': [self.entry]}, self.report]), \
                patch.object(gate.scene, 'inspect_movie', return_value=self.identity), \
                patch.object(gate.scene, 'compare', return_value=self.receipt):
            with self.assertRaisesRegex(ValueError, 'Incomplete timeline'):
                gate.check(Path('.'), Path('.'), [])

    def test_no_external_holds_input_replacement_profile_change_or_camera_fallback(self):
        timeline = gate.Timeline()
        def row(frame, keys):
            level = dict(game='X2', stage=1, checkpoint=0, physics='x2', player='x2', buster='x2',
                         originalSlots=True, x1TransferTiming=False)
            timing = dict(engineFrame=28+frame, paused=False, ready=-1, x1MainTaskPending=False,
                          dispatched=True, freeze=False, freezeClock=0, freezeFrames=0, spriteFreeze=False,
                          spriteFreezeClock=0, spriteFreezeFrames=0)
            control = dict(controllerName='STAND', controller=2, physicalKeys=keys or 0, keys=keys or 0,
                           lastKeys=0, inputLocked=False, freezed=False, wallJumpAge=0)
            return dict(frame=frame, complete=False, assisted=False, unmapped=['actors'], movieSha256=gate.BK2,
                        inputs=568, input=keys, core=self.identity['core'], player=dict(state=dict(player=control)),
                        camera=dict(foreground=[0, 0]), entities={},
                        other=dict(timing=timing, level=level, globals={}, triggers={}, rng=1))

        for key, value in (('assisted', True), ('capturedHolds', [1]), ('scriptedInputs', [2])):
            with self.subTest(key=key), self.assertRaises(ValueError):
                gate.Timeline()(0, {**row(0, None), key: value})
        timeline(0, row(0, None))
        current = row(0, None)
        current['other']['timing']['readyTask'] = None
        gate.Timeline()(0, current)
        for task in (False, 0, {}, {'remaining': 0}):
            current['other']['timing']['readyTask'] = task
            with self.subTest(task=task), self.assertRaises(ValueError):
                gate.Timeline()(0, current)
        good = row(1, 4)
        for path, wrong in (('other.timing.engineFrame', 30), ('other.timing.dispatched', False),
                            ('other.timing.scriptedInputs', [1]), ('other.level.originalSlots', False),
                            ('other.level.physics', 'custom'), ('other.level.x1TransferTiming', True),
                            ('camera.foreground', None), ('player.state.player.physicalKeys', 0),
                            ('player.state.player.keys', 8), ('player.state.player.lastKeys', 4),
                            ('player.state.player.wallJumpAge', None), ('player.state.player.controllerName', 'FALL')):
            sample = deepcopy(good)
            target, *tail = path.split('.')
            branch = sample[target]
            for key in tail[:-1]:
                branch = branch[key]
            branch[tail[-1]] = wrong
            with self.subTest(path=path), self.assertRaises(ValueError):
                timeline(1, sample)
        # The old dispatcher exposed the slide state during a live kick.
        stale = deepcopy(good)
        stale['player']['state']['player'].update(controller=12, controllerName='WALL_SLIDE', wallJumpAge=1)
        with self.assertRaises(ValueError):
            timeline(1, stale)
        good['other']['level']['checkpoint'] = 1
        timeline(1, good)
        with self.assertRaises(ValueError):
            timeline(1, good)

    def test_actor_rows_require_unique_native_slots_and_typed_field_values(self):
        fields = dict(initialized=True, position=[64, 0], facingRight=False, particleStage=2, particleImage=0)
        row = dict(frame=41, address=0xB48, pool='pool0B48', outcome='matched', nativeSelector=1,
                   managedSelector=1, type='XSharp.Engine.Entities.Effects.ChargingEffect',
                   fields={k: dict(status='equal', native=v, managed=v) for k, v in fields.items()})
        actors = gate.ActorProgress()
        actors(row)
        with self.assertRaises(ValueError):
            actors(row)
        for key, wrong in (('address', 0xB49), ('frame', 569), ('nativeSelector', 3), ('managedSelector', True),
                           ('outcome', 'ambiguous'), ('type', 'Other'), ('fields', {})):
            with self.subTest(key=key), self.assertRaises(ValueError):
                gate.ActorProgress()({**row, key: wrong})
        for key, wrong in (('position', [64, False]), ('particleStage', 3), ('particleImage', None)):
            sample = deepcopy(row)
            sample['fields'][key]['managed'] = wrong
            with self.subTest(key=key), self.assertRaises(ValueError):
                gate.ActorProgress()(sample)
        # A fully matched actor row cannot stand in for all occupied slots.
        with self.assertRaises(ValueError):
            actors.report({}, {})

    def test_shield_rows_require_typed_modes_or_explicitly_missing_observations(self):
        def observe(mode, status='equal', managed=2):
            gate.ActorProgress()(dict(frame=41, address=0xD58, pool='enemy', outcome='matched',
                nativeSelector=0x4A, managedSelector=0x4A, type=gate.x2.SHIELD, fields=dict(
                    position=dict(status='equal', native=[0, 0], managed=[0, 0]),
                    routine=dict(status=status, native=mode, managed=managed))))

        observe(2)
        observe(4, managed=4)
        observe(2, 'unavailable', None)
        for mode, status, managed in ((True, 'equal', True), (0, 'equal', 0), (2, 'equal', 4),
                                      (2, 'different', 2), (4, 'unavailable', 4)):
            with self.subTest(mode=mode, status=status, managed=managed), self.assertRaises(ValueError):
                observe(mode, status, managed)

    def test_shield_routine_scores_are_disjoint_from_the_original_318(self):
        def metrics(equal, unavailable=0):
            return dict(routine=dict(equal=equal, different=0, unavailable=unavailable),
                        drawRequested=dict(equal=669, different=0, unavailable=0))

        actors = gate.ActorProgress()
        actors.shields.update({(2, 'equal'): 178, (4, 'equal'): 1})
        current = metrics(497)
        old = dict(routine=metrics(318)['routine'])
        reread = metrics(318, 179)
        self.assertEqual(actors.check_routines(current, current, 318), dict(equal=179, unavailable=0))
        changed = metrics(497)
        changed['routine']['different'] = 1
        for receipt, result in ((current, changed), (current, metrics(496)), (metrics(498), current), (old, current),
                                (current, reread), (metrics(497, 1), current)):
            with self.subTest(receipt=receipt, result=result), self.assertRaises(ValueError):
                actors.check_routines(receipt, result, 318)
        actors.shields.clear()
        actors.shields.update({(2, 'unavailable'): 178, (4, 'unavailable'): 1})
        self.assertEqual(actors.check_routines(old, reread, 318), dict(equal=0, unavailable=179))
        for receipt, result in ((current, reread), (old, metrics(318)), (old, metrics(317, 180))):
            with self.subTest(receipt=receipt, result=result), self.assertRaises(ValueError):
                actors.check_routines(receipt, result, 318)
        actors.shields.update({(2, 'unavailable'): -1, (2, 'equal'): 1})
        with self.assertRaises(ValueError):
            actors.check_routines(old, metrics(319, 178), 318)

    def test_only_live_palette_phases_have_clocks(self):
        fields = dict(position=[0, 0], paletteProgram=3, palettePhase=2)
        row = dict(frame=316, address=0x18B8, pool='effect', outcome='matched', nativeSelector=0x33,
                   managedSelector=0x33, type='XSharp.Engine.Entities.Logical.PaletteAnimation',
                   fields={k: dict(status='equal', native=v, managed=v) for k, v in fields.items()})
        gate.ActorProgress()(row)
        row['fields']['palettePhase'].update(native=0, managed=0)
        gate.ActorProgress()(row)
        row['fields']['palettePhase'].update(native=4, managed=4)
        with self.assertRaises(ValueError):
            gate.ActorProgress()(row)
        for key in ('paletteInstruction', 'paletteRemaining'):
            row['fields'][key] = dict(status='equal', native=1, managed=1)
        gate.ActorProgress()(row)
        for field in ('paletteInstruction', 'paletteRemaining', 'paletteProgram', 'palettePhase'):
            sample = deepcopy(row)
            sample['fields'][field].update(managed=None, status='unavailable')
            with self.subTest(field=field), self.assertRaises(ValueError):
                gate.ActorProgress()(sample)
        row['fields']['palettePhase'].update(native=2, managed=2)
        with self.assertRaises(ValueError):
            gate.ActorProgress()(row)

    def test_projectile_owner_and_conditional_fields_cannot_be_silently_changed(self):
        fields = dict(position=[10, 0], routine=2, owner=0xD18, assembly=8, drawRequested=True, facingRight=True)
        row = dict(frame=137, address=0x1318, pool='projectile', outcome='matched', nativeSelector=0x20,
                   managedSelector=0x20, type='XSharp.Enemies.X2.DiskBoyProjectile',
                   fields={k: dict(status='equal', native=v, managed=v) for k, v in fields.items()})
        gate.ActorProgress()(row)
        for field in ('owner', 'position'):
            sample = deepcopy(row)
            del sample['fields'][field]
            with self.subTest(field=field), self.assertRaises(ValueError):
                gate.ActorProgress()(sample)
        row['fields']['wait'] = dict(status='equal', native=1, managed=0)
        with self.assertRaises(ValueError):
            gate.ActorProgress()(row)
        with self.assertRaises(ValueError):
            gate.ActorProgress()({**row, 'pool': 'stage', 'address': 0x1518})


@unittest.skipUnless(os.environ.get('XSHARP_X2_MOTH_RUN'), 'Set XSHARP_X2_MOTH_RUN to check private traces')
class LocalMothProgressTests(unittest.TestCase):
    def test_unassisted_moth_progress(self):
        result = gate.check(Path(os.environ['XSHARP_PROGRESS_MOVIES']), Path(os.environ['XSHARP_X2_MOTH_RUN']),
                            [Path(p) for p in os.environ['XSHARP_PROGRESS_CAPTURES'].split(os.pathsep) if p])
        self.assertFalse(result['wholeSceneParity'])
        self.assertEqual(result['states'], 569)
        self.assertEqual(len(result['equalAnimationFields']), 7)
        self.assertEqual(result['actorSamples'], {'pool0AE8': 1707, 'pool0B48': 807, 'effect': 1387,
            'enemy': 677, 'weapon': 71, 'projectile': 101, 'event': 1017})
        self.assertEqual(result['actorComparisons'], 53078)
        self.assertIn(result['shieldRoutines'], (dict(equal=179, unavailable=0), dict(equal=0, unavailable=179)))
        self.assertGreaterEqual(result['activePaletteClocks'], 888)


if __name__ == '__main__':
    unittest.main()
