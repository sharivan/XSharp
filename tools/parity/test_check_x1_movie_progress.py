"""Synthetic coverage regressions, with opt-in checks on real, unassisted LevelSmoke traces."""
import os
from pathlib import Path
import unittest
from unittest.mock import patch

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

    def test_matching_owner_and_address_also_require_the_reviewed_selector(self):
        memory = bytearray(8192)
        memory[0x1428], memory[0x1432] = 1, 13
        owners = {'child/0D': 'DemoShot'}
        owned = dict(frame=8, pool='child', address=0x1428, nativeSelector=13, type='DemoShot',
                     key='entity:1', managedSelector=None, outcome='unmappedSelector', fields={})
        matched = dict(owned, managedSelector=13, outcome='matched')
        self.assertEqual(gate.occupied(memory, 8, [matched], owners=owners), [('child/0D', 0x1428, matched)])
        for event in (owned, dict(matched, type='OtherShot'), dict(matched, claims=2),
                      dict(owned, outcome='unlinked', claims=0), dict(owned, outcome='ambiguous'),
                      dict(owned, managedSelector=13), dict(matched, managedSelector=12),
                      dict(owned, fields={'phase': {'status': 'equal'}})):
            with self.subTest(event=event), self.assertRaises(ValueError):
                gate.occupied(memory, 8, [event], owners=owners)

    def test_native_only_count_still_requires_each_actual_slot_and_rejects_bad_links(self):
        memory = bytearray(8192)
        memory[0x1D08], memory[0x1D12] = 1, 27
        native_only = {'event/1B': 1}
        vacant = dict(frame=5, pool='event', address=0x1D08, nativeSelector=27,
                      claims=0, outcome='unlinked', fields={})
        linked = dict(frame=5, pool='event', address=0x1D08, nativeSelector=27, key='entity:1',
                      type='DemoEvent', outcome='matched', managedSelector=27, fields={})
        owned = dict(linked, outcome='unmappedSelector', managedSelector=None)
        for event in (vacant, owned, linked):
            self.assertEqual(gate.occupied(memory, 5, [event], native_only=native_only),
                             [('event/1B', 0x1D08, event)])
        for events in ([], [vacant, vacant], [dict(vacant, claims=1)], [dict(vacant, nativeSelector=26)],
                       [dict(vacant, key='owner')], [dict(linked, claims=2)], [dict(owned, managedSelector=26)],
                       [dict(linked, outcome='selectorMismatch')], [dict(linked, managedSelector=28)]):
            with self.subTest(events=events), self.assertRaises(ValueError):
                gate.occupied(memory, 5, events, native_only=native_only)
        memory[0x1D08] = 0
        with self.assertRaisesRegex(ValueError, 'Extra actor'):
            gate.occupied(memory, 5, [vacant], native_only=native_only)

    def test_strict_and_native_only_selector_scopes_cannot_overlap(self):
        actor = dict(count=1, owner='DemoShot', fields={'full': ['position']})
        case = dict(movie='Demo.bk2', actors={'child/0D': actor}, nativeOnly={'child/0D': 1})
        with self.assertRaisesRegex(ValueError, 'Overlapping'):
            gate.Scan(None, case)
        del case['nativeOnly']
        for bad in (None, '', ' ', False):
            actor['owner'] = bad
            with self.subTest(owner=bad), self.assertRaisesRegex(ValueError, 'owner'):
                gate.Scan(None, case)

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
                       observedStates=2, wholeSceneParity=False, status='compared', game='x1',
                       traceSha256='c'*64, actorComparison=dict(states=2, wholeSceneParity=False))
        gate.check_launch(case, launch, receipt)
        for key, value in (('stage', 'X1/07'), ('checkpoint', True), ('profile', 'x1'),
                           ('movieStart', 'PowerOn'), ('x1TransferTiming', False), ('exitCode', 1)):
            with self.subTest(launch=key), self.assertRaises(ValueError):
                gate.check_launch(case, {**launch, key: value}, receipt)
        for key, value in (('game', 'x2'), ('status', 'managed-only'), ('comparedStates', 1),
                           ('movieSha256', 'c'*64), ('sceneSha256', 'c'*64), ('wholeSceneParity', True),
                           ('traceSha256', ''), ('observedStates', 2.0), ('inputs', True),
                           ('actorComparison', dict(states=1, wholeSceneParity=False)),
                           ('actorComparison', dict(states=2, wholeSceneParity=True))):
            with self.subTest(receipt=key), self.assertRaises(ValueError):
                gate.check_launch(case, launch, {**receipt, key: value})
        for rows in ([], [receipt, receipt]):
            with self.assertRaises(ValueError):
                gate.one(rows, case, 'movie receipt')

    def test_report_and_inventory_identity_are_checked_against_the_bk2(self):
        identity = dict(movie='Demo.bk2', movieSha256='a'*64, inputs=2, game='x1', romSha1='C'*40,
                        platform='SNES', core='TestCore', emuVersion='Demo', startsFromSavestate=True)
        receipt = dict(identity, metrics={'position': {'equal': 0}})
        gate.check_identity(identity, identity, receipt)
        for key, value in (('core', 'Other'), ('romSha1', 'A'*40), ('startsFromSavestate', 1),
                           ('emuVersion', 'Unknown'), ('inputs', 2.0), ('movie', 'Other.bk2')):
            wrong = {**identity, key: value}
            for entry, result in ((wrong, receipt), (identity, wrong)):
                with self.subTest(key=key), self.assertRaises(ValueError):
                    gate.check_identity(identity, entry, result)

    def test_all_four_launches_must_be_unambiguous_and_share_sources_before_replay(self):
        document = gate.scene.document
        reports = {}
        for case in document(gate.FIXTURE)['cases']:
            identity = dict(movie=case['movie'], movieSha256=case['movieSha256'])
            launch = dict(**identity, stage=case['stage'], checkpoint=case['checkpoint'], exitCode=0,
                          x1TransferTiming=True, profile='x1-strict', movieStart='CoreState', originalGroundJumps=False)
            states = case['states']
            receipt = dict(**identity, game='x1', status='compared', inputs=states-1, wholeSceneParity=False,
                           observedStates=states, comparedStates=states, traceSha256='a'*64,
                           sceneSha256=case['sceneSha256'], actorComparison=dict(states=states, wholeSceneParity=False))
            reports[Path(case['movieSha256'])] = dict(
                schema='xsharp-movie-scene-diagnostic-v1', wholeSceneParity=False, movies=[receipt], launches=[launch],
                hostSha256='b'*64, assets={'XSharp.Assets.X1.dll': 'c'*64}, levels={case['stage']: 'd'*64})

        def read(path):
            return reports[path.parent] if path.name == 'report.json' else document(path)

        with patch.object(gate.scene, 'document', read), patch.object(gate, 'replay') as replay:
            runs = list(reports)
            with self.assertRaisesRegex(ValueError, 'single run'):
                gate.check(Path(), runs[:-1], [])
            stage, = reports[runs[-1]]['levels']
            reports[runs[-1]]['levels'][stage] = 'e'*64
            with self.assertRaisesRegex(ValueError, 'digest'):
                gate.check(Path(), runs, [])
            reports[runs[-1]]['levels'][stage] = 'd'*64
            reports[runs[0]]['launches'].extend(reports[runs[-1]]['launches'])
            with self.assertRaisesRegex(ValueError, 'single run'):
                gate.check(Path(), runs, [])
            replay.assert_not_called()
            reports[runs[0]]['launches'].pop()
            result = gate.check(Path(), runs, [])
            self.assertFalse(result['wholeSceneParity'])
            self.assertEqual(replay.call_count, 4)

    def test_initial_stage_and_checkpoint_must_match_the_launch(self):
        level = dict(game='X1', player='x1-strict', physics='x1-strict', buster='x1-strict',
                     originalSlots=True, x1TransferTiming=True, stage=0, checkpoint=1)
        case = dict(actors={}, stage='X1/00', checkpoint=1)
        for key, value in (('stage', 7), ('checkpoint', 0), ('checkpoint', True)):
            row = dict(camera={'foreground': [0, 0]}, other={'level': {**level, key: value}})
            with self.subTest(key=key), self.assertRaisesRegex(ValueError, 'frame zero'):
                gate.Scan(None, case).observe(0, row)

    def test_no_legacy_camera_fallback_even_if_position_agrees(self):
        level = dict(game='X1', player='x1-strict', physics='x1-strict', buster='x1-strict',
                     originalSlots=True, x1TransferTiming=True)
        row = dict(camera={'position': [0, 0]}, other={'level': level})
        with self.assertRaisesRegex(ValueError, 'foreground.*frame 0'):
            gate.Scan(None, {'actors': {}}).observe(0, row)

    def test_fixture_uses_pinned_inventory_and_per_selector_fields(self):
        fixture = gate.scene.document(gate.FIXTURE)
        inventory = gate.scene.document(gate.scene.ROOT / 'docs/parity/movie-coverage.json')['movies']
        core = {'motionCameraHealthRng', 'position', 'velocity', 'camera', 'health', 'rng', 'image',
                'imageTimer', 'controllerFamily', 'requestedBounds', 'logicCounter', 'taskCounter',
                'bounds', 'x1Facing', 'x1BusterShooting'}
        # States, selector-confirmed slots, selector groups, frame equal/measured and actor equal/measured.
        expected = {
            'X1 Intro Stage (Jamminger area).bk2': (350, 941, 8, 13024, 13024, 10446, 10446),
            'Iceless.bk2': (419, 1404, 10, 16173, 16173, 8089, 8089),
            'X Physics Collision Regresion in XSharp.bk2': (1150, 3546, 5, 43768, 43768, 18645, 18645),
            'X1 Intro Stage (ultil second Bee Blade).bk2': (704, 3958, 16, 26374, 26374, 28401, 28401),
        }

        def counts(scope, length):
            equal = measured = len(scope['full']) * length
            spans = scope.get('equal', {})
            samples = scope.get('measured', {})
            for name in spans.keys() | samples.keys():
                hits = gate.indices(spans[name], length) if name in spans else set()
                available = gate.indices(samples[name], length) if name in samples else hits
                self.assertLessEqual(hits, available)
                equal += len(hits)
                measured += len(available)
            return equal, measured

        self.assertCountEqual([case['movie'] for case in fixture['cases']], expected.keys())
        for case in fixture['cases']:
            entry = gate.one(inventory, case, 'inventory')
            self.assertEqual((entry['movie'], entry['game'], entry['inputs'] + 1),
                             (case['movie'], 'x1', case['states']))
            self.assertEqual(entry['native']['sceneSha256'], case['sceneSha256'])
            self.assertTrue(core <= set(case['fields']['full']))
            slots = equal = measured = 0
            for selector, item in case['actors'].items():
                self.assertRegex(selector, r'^(enemy|shot|child|item|effect|event)/[A-F0-9]{2}$')
                self.assertTrue(item['fields']['full'])
                slots += item['count']
                hits, samples = counts(item['fields'], item['count'])
                equal += hits
                measured += samples
            self.assertEqual((case['states'], slots, len(case['actors']),
                              *counts(case['fields'], case['states']), equal, measured), expected[case['movie']])
            if case['movie'] == 'Iceless.bk2':
                self.assertEqual(case['fields']['equal']['x1WallSide'], '124-129')
                self.assertTrue({'rawStateFamily', 'x1PreviousScroll'} <= set(case['fields']['full']))
            if case['movie'] == 'X1 Intro Stage (ultil second Bee Blade).bk2':
                self.assertEqual(case['fields']['equal']['x1ActionTimer'], '527-529,609-614')
                self.assertEqual(case['actors']['event/00']['fields']['equal']['position'], '48,87')
                self.assertNotIn('nativeOnly', case)
                # Keep the owner, selector and equality floors together for all 755 new links.
                reviewed = {
                    'child/0D': (542, 'XSharp.Bosses.X1.BeeBladerShot', 4283),
                    'item/08': (57, 'XSharp.Bosses.X1.BeeBladerDeck', 511),
                    'event/1B': (3, 'XSharp.Engine.Entities.Logical.X1ForegroundEdit', 15),
                    'effect/22': (110, 'XSharp.Enemies.X1.HighwayCollapseEffect', 1540),
                    'effect/25': (46, 'XSharp.Bosses.X1.HighwayImpactDebris', 644),
                }
                for label, (size, owner, comparisons) in reviewed.items():
                    item = case['actors'][label]
                    self.assertEqual((item['count'], item['owner']), (size, owner))
                    self.assertEqual(counts(item['fields'], size), (comparisons, comparisons))
                self.assertEqual(case['actors']['item/08']['fields']['equal'], {'gravity': '1-56', 'image': '1-56'})
                images = gate.indices(case['actors']['child/0D']['fields']['equal']['image'], 542)
                self.assertEqual(len(images), 489)
                self.assertNotIn(0, images)
            else:
                self.assertNotIn('nativeOnly', case)


@unittest.skipUnless(os.environ.get('XSHARP_PROGRESS_RUNS'), 'Set XSHARP_PROGRESS_RUNS for local captures')
class LocalMovieProgressTests(unittest.TestCase):
    def test_local_x1_movie_progress(self):
        def paths(variable):
            return [Path(value) for value in os.environ[variable].split(os.pathsep) if value]

        result = gate.check(Path(os.environ['XSHARP_PROGRESS_MOVIES']),
                            paths('XSHARP_PROGRESS_RUNS'), paths('XSHARP_PROGRESS_CAPTURES'))
        self.assertFalse(result['wholeSceneParity'])
        self.assertEqual(len(result['movies']), 4)
        self.assertEqual(sum(movie['states'] for movie in result['movies']), 2623)


if __name__ == '__main__':
    unittest.main()
