"""Synthetic coverage regressions, with opt-in checks on real, unassisted LevelSmoke traces."""
import os
from pathlib import Path
import unittest

import check_x1_movie_progress as gate


class ProgressTests(unittest.TestCase):
    def test_equal_and_measured_are_separate_floors(self):
        fields = gate.Coverage()
        fields.add('frame 0', {'bounds': 'equal'})
        fields.add('frame 1', {'bounds': 'different'})
        fields.add('frame 2', {})
        scope = {'equal': {'bounds': '0'}, 'measured': {'bounds': '0-1'}}
        fields.check(scope, 'camera')
        fields.check({'equal': {'bounds': '0'}, 'measured': {'bounds': '0'}}, 'camera')
        with self.assertRaisesRegex(ValueError, 'bounds.*frame 2'):
            fields.check({'equal': {'bounds': '0'}, 'measured': {'bounds': '0,2'}}, 'camera')
        with self.assertRaisesRegex(ValueError, 'bounds.*frame 1'):
            fields.check({'full': ['bounds']}, 'camera')

    def test_shifting_equal_frame_preserves_counts_but_fails(self):
        fields = gate.Coverage()
        fields.add('frame 0', {'facing': 'different'})
        fields.add('frame 1', {'facing': 'equal'})
        with self.assertRaisesRegex(ValueError, 'facing.*frame 0'):
            fields.check({'equal': {'facing': '0'}, 'measured': {'facing': '0-1'}}, 'X')

    def test_fixing_prior_mismatch_and_measuring_new_frame_pass(self):
        fields = gate.Coverage()
        for i in range(3):
            fields.add(f'frame {i}', {'facing': 'equal'})
        fields.check({'equal': {'facing': '0'}, 'measured': {'facing': '0-1'}}, 'X')

    def test_actor_field_cannot_move_between_slots_on_one_frame(self):
        fields = gate.Coverage()
        fields.add('frame 9 $0E68', {'position': 'equal'})
        fields.add('frame 9 $0EA8', {'position': 'equal', 'health': 'equal'})
        with self.assertRaisesRegex(ValueError, 'enemy/03.*health.*0E68'):
            fields.check({'full': ['position'], 'equal': {'health': '0'}}, 'enemy/03')

    def test_malformed_coverage_is_rejected(self):
        fields = gate.Coverage()
        fields.add('frame 0', {'image': 'equal'})
        fields.add('frame 1', {'image': 'equal'})
        for spans in ('', '-1', '1-0', '0-2', '0-1,1', '1,0', '0,0'):
            with self.subTest(spans=spans), self.assertRaises(ValueError):
                fields.check({'equal': {'image': spans}}, 'X')
        with self.assertRaises(ValueError):
            fields.check({'equal': {'image': '1'}, 'measured': {'image': '0'}}, 'X')
        with self.assertRaises(ValueError):
            fields.check({'ful': ['image']}, 'X')

    def test_occupied_native_slots_include_selector_zero_and_empty_pools(self):
        memory = bytearray(8192)
        memory[0x0E68] = 1
        event = dict(frame=0, pool='enemy', address=0x0E68, nativeSelector=0,
                     managedSelector=0, outcome='matched', key='actor',
                     fields={'position': dict(status='equal')})
        linked = gate.occupied(memory, 0, [event])
        self.assertEqual(list(linked), [('enemy/00', 0x0E68, event)])
        for events in ([], [event, event], [dict(event, frame=1)],
                       [dict(event, managedSelector=False)], [dict(event, managedSelector=1)],
                       [dict(event, outcome='unlinked')], [dict(event, pool='child')],
                       [dict(event, address=0x0EA8)], [event, dict(event, address=0x1228)]):
            with self.subTest(events=events), self.assertRaises(ValueError):
                gate.occupied(memory, 0, events)

    def test_profile_is_checked_in_each_row(self):
        level = dict(game='X1', player='x1-strict', physics='x1-strict', buster='x1-strict',
                     originalSlots=True, x1TransferTiming=True)
        gate.check_profile(level, 3)
        for key, bad in [('x1TransferTiming', 1), ('originalSlots', False), ('buster', 'classic')]:
            with self.subTest(key=key), self.assertRaisesRegex(ValueError, 'frame 3'):
                gate.check_profile({**level, key: bad}, 3)

    def test_launch_requires_native_correspondence_and_exact_profile(self):
        case = dict(movie='Demo.bk2', movieSha256='a'*64, sceneSha256='b'*64,
                    states=2, stage='X1/00', checkpoint=1)
        launch = dict(movie='Demo.bk2', movieSha256='a'*64, stage='X1/00', checkpoint=1, exitCode=0,
                      x1TransferTiming=True, profile='x1-strict', movieStart='CoreState', originalGroundJumps=False)
        receipt = dict(movie='Demo.bk2', movieSha256='a'*64, sceneSha256='b'*64, inputs=1, comparedStates=2,
                       observedStates=2, wholeSceneParity=False, status='compared', game='x1')
        gate.check_launch(case, launch, receipt)
        for key, value in (('stage', 'X1/07'), ('checkpoint', True), ('profile', 'x1'),
                           ('movieStart', 'PowerOn'), ('x1TransferTiming', False), ('exitCode', 1)):
            with self.subTest(launch=key), self.assertRaises(ValueError):
                gate.check_launch(case, {**launch, key: value}, receipt)
        for key, value in (('game', 'x2'), ('status', 'managed-only'), ('comparedStates', 1),
                           ('movieSha256', 'c'*64), ('sceneSha256', 'c'*64), ('wholeSceneParity', True)):
            with self.subTest(receipt=key), self.assertRaises(ValueError):
                gate.check_launch(case, launch, {**receipt, key: value})
        for rows in ([], [receipt, receipt]):
            with self.assertRaises(ValueError):
                gate.one(rows, case, 'movie receipt')

    def test_no_legacy_camera_fallback_even_if_position_agrees(self):
        level = dict(game='X1', player='x1-strict', physics='x1-strict', buster='x1-strict',
                     originalSlots=True, x1TransferTiming=True)
        row = dict(camera={'position': [0, 0]}, other={'level': level})
        with self.assertRaisesRegex(ValueError, 'foreground.*frame 0'):
            gate.Scan(None).observe(0, row)

    def test_fixture_uses_pinned_inventory_and_per_selector_fields(self):
        fixture = gate.scene.document(gate.FIXTURE)
        inventory = gate.scene.document(gate.scene.ROOT / 'docs/parity/movie-coverage.json')['movies']
        core = {'motionCameraHealthRng', 'position', 'velocity', 'camera', 'health', 'rng', 'image',
                'imageTimer', 'controllerFamily', 'requestedBounds', 'logicCounter', 'taskCounter'}
        counts = [0, 0, 0]
        for case in fixture['cases']:
            entry = gate.one(inventory, case, 'inventory')
            self.assertEqual((entry['game'], entry['inputs'] + 1), ('x1', case['states']))
            self.assertEqual(entry['native']['sceneSha256'], case['sceneSha256'])
            self.assertTrue(core <= set(case['fields']['full']))
            counts[0] += case['states']
            for selector, item in case['actors'].items():
                self.assertRegex(selector, r'^(enemy|shot|child|item|effect|event)/[A-F0-9]{2}$')
                self.assertTrue(item['fields']['full'])
                counts[1] += item['count']
                counts[2] += 1
        self.assertEqual(counts, [1919, 5891, 23])


@unittest.skipUnless(os.environ.get('XSHARP_PROGRESS_RUNS'), 'Set XSHARP_PROGRESS_RUNS for local captures')
class LocalMovieProgressTests(unittest.TestCase):
    def test_local_x1_movie_progress(self):
        def paths(variable):
            return [Path(value) for value in os.environ[variable].split(os.pathsep) if value]

        result = gate.check(Path(os.environ['XSHARP_PROGRESS_MOVIES']),
                            paths('XSHARP_PROGRESS_RUNS'), paths('XSHARP_PROGRESS_CAPTURES'))
        self.assertFalse(result['wholeSceneParity'])
        self.assertEqual(len(result['movies']), 3)
        self.assertEqual(sum(movie['states'] for movie in result['movies']), 1919)


if __name__ == '__main__':
    unittest.main()
