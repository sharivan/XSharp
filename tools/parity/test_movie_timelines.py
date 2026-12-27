"""Partial timeline checks stay distinct from whole-scene certification."""
from copy import deepcopy
import os
from pathlib import Path
import unittest
from unittest.mock import patch

import check_movie_timelines as gate


class TimelineTests(unittest.TestCase):
    def test_committed_scope(self):
        cases = gate.cases()
        self.assertEqual(len(cases), 21)
        self.assertEqual(sum(c['states'] for c in cases), 24196)
        self.assertEqual(sum(c['states'] * len(c['fields']) for c in cases), 89456)
        self.assertEqual(sum(tuple(c['fields']) == gate.FIELDS for c in cases), 9)
        inventory = gate.scene.document(gate.scene.ROOT / 'docs/parity/movie-coverage.json')['movies']
        for case in cases:
            entry = gate.one(inventory, case, 'inventory record')
            self.assertEqual((case['movie'], case['game'], case['states']),
                             (entry['movie'], entry['game'], entry['inputs'] + 1))
            self.assertIs(entry['startsFromSavestate'], True)
            pin = (entry.get('native') or {}).get('sceneSha256')
            if pin:
                self.assertEqual(case['sceneSha256'], pin)

    def test_rejects_damaged_or_mislabeled_scopes(self):
        fixture = gate.scene.document(gate.FIXTURE)
        for replacement in (dict(movie='../other.bk2'), dict(fields=['velocity', 'velocity']),
                            dict(fields=['health']), dict(states=True), dict(stage='X2/05'),
                            dict(sceneSha256='')):
            changed = deepcopy(fixture)
            changed['cases'][0].update(replacement)
            with self.subTest(replacement=replacement), patch.object(gate.scene, 'document', return_value=changed):
                with self.assertRaises(ValueError):
                    gate.cases()
        with patch.object(gate.scene, 'document', return_value={**fixture, 'wholeSceneParity': True}):
            with self.assertRaises(ValueError):
                gate.cases()

    def test_missing_and_initial_states_do_not_count_as_matches(self):
        case = dict(movie='test.bk2', fields=['position'], states=2)
        counts = dict(equal=2, different=0, unavailable=0)
        gate.check_fields(case, dict(metrics=dict(position=counts)))
        for change in (dict(firstDifference=dict(frame=0)), dict(firstUnavailable=0),
                       dict(equal=1), dict(different=1), dict(unavailable=1), dict(unavailable=False)):
            with self.subTest(change=change), self.assertRaisesRegex(ValueError, 'position'):
                gate.check_fields(case, dict(metrics=dict(position={**counts, **change})))

    def test_replay_validates_the_new_measurements_and_both_digests(self):
        root = Path('synthetic')
        for game in ('x1', 'x2', 'x3'):
            case = next(c for c in gate.cases() if c['game'] == game)
            identity = dict(movie=case['movie'], movieSha256=case['movieSha256'], game=game,
                            inputs=case['states'] - 1, startsFromSavestate=True)
            launch = dict(identity, stage=case['stage'], checkpoint=case['checkpoint'], exitCode=0,
                          profile='x1-strict' if game == 'x1' else game, movieStart='CoreState',
                          x1TransferTiming=game == 'x1', originalGroundJumps=game != 'x1')
            ok = dict(equal=case['states'], different=0, unavailable=0)
            receipt = dict(identity, sceneSha256=case['sceneSha256'], traceSha256='f'*64,
                           status='compared', wholeSceneParity=False, observedStates=case['states'],
                           comparedStates=case['states'], metrics=dict.fromkeys(case['fields'], ok),
                           actorComparison=dict(states=case['states'], wholeSceneParity=False))

            def replay(actual, **settings):
                report = dict(movies=[receipt], launches=[{**launch, **settings}])
                with patch.object(gate.scene, 'inspect_movie', return_value=identity), \
                        patch.object(gate.scene, 'compare', return_value=actual):
                    return gate.check_case(case, root, root, report, [identity], [])

            self.assertEqual(replay(receipt)['fields'], case['fields'])
            for changed in (dict(sceneSha256='0'*64), dict(traceSha256='1'*64),
                            dict(status='managed-only'), dict(observedStates=case['states'] - 1),
                            dict(metrics={**receipt['metrics'], case['fields'][0]: {**ok, 'different': 1}})):
                with self.subTest(game=game, changed=changed), self.assertRaises(ValueError):
                    replay({**receipt, **changed})
            for setting in (dict(profile='custom'), dict(originalGroundJumps=game == 'x1'),
                            dict(x1TransferTiming=game != 'x1'), dict(exitCode=False)):
                with self.subTest(game=game, setting=setting), self.assertRaises(ValueError):
                    replay(receipt, **setting)


@unittest.skipUnless(os.environ.get('XSHARP_TIMELINE_RUN'), 'Set XSHARP_TIMELINE_RUN for local captures')
class RecordedTimelineTests(unittest.TestCase):
    def test_all_recorded_fields(self):
        paths = os.environ['XSHARP_PROGRESS_CAPTURES'].split(os.pathsep)
        result = gate.check(Path(os.environ['XSHARP_PROGRESS_MOVIES']), Path(os.environ['XSHARP_TIMELINE_RUN']),
                            [Path(p) for p in paths if p])
        self.assertFalse(result['wholeSceneParity'])
        self.assertEqual(result['comparisons'], 89456)


if __name__ == '__main__':
    unittest.main()
