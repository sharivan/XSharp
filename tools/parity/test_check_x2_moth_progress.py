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
        self.assertEqual(len(set(gate.FIELDS)), 24)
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


@unittest.skipUnless(os.environ.get('XSHARP_X2_MOTH_RUN'), 'Set XSHARP_X2_MOTH_RUN to check private traces')
class LocalMothProgressTests(unittest.TestCase):
    def test_unassisted_moth_progress(self):
        result = gate.check(Path(os.environ['XSHARP_PROGRESS_MOVIES']), Path(os.environ['XSHARP_X2_MOTH_RUN']),
                            [Path(p) for p in os.environ['XSHARP_PROGRESS_CAPTURES'].split(os.pathsep) if p])
        self.assertFalse(result['wholeSceneParity'])
        self.assertEqual(result['states'], 569)


if __name__ == '__main__':
    unittest.main()
