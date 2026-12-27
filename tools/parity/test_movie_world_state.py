"""All-frame world observations remain separate from whole-movie certification."""
import os
from pathlib import Path
import unittest
from unittest.mock import patch

import check_movie_world_state as gate


class WorldStateTests(unittest.TestCase):
    def test_scope_includes_every_recording_with_an_initial_save(self):
        cases = gate.cases()
        self.assertEqual(len(cases), 38)
        self.assertEqual(sum(c['states'] for c in cases), 75425)
        self.assertEqual(sum(len(c['fields']) for c in cases), 571)
        self.assertEqual(sum(c['states'] * len(c['fields']) for c in cases), 974045)
        self.assertEqual({f for c in cases for f in c['fields']}, set(gate.FIELDS))
        self.assertEqual(sum('rng' in c['fields'] for c in cases), 22)
        self.assertIn('rng', next(c for c in cases if c['movie'] == 'Penguin Stage.bk2')['fields'])

    def test_missing_duplicate_and_incompatible_world_records_are_rejected(self):
        fixture = gate.scene.document(gate.FIXTURE)
        rows = fixture['cases']
        first = rows[0]
        other = dict(first, checkpoint=False)
        for changed in (rows[1:], rows + [first], [other, *rows[1:]],
                        [dict(first, stage='X9/00'), *rows[1:]],
                        [dict(first, fields=first['fields'] + ['stage']), *rows[1:]],
                        [dict(first, fields=first['fields'][1:]), *rows[1:]],
                        [dict(first, fields=first['fields'] + ['invented']), *rows[1:]]):
            with self.subTest(first=changed[0]['movie'], length=len(changed)), self.assertRaises(ValueError):
                gate.cases(dict(fixture, cases=changed))
        with self.assertRaises(ValueError):
            gate.cases(dict(fixture, wholeSceneParity=True))

    def test_regression_in_an_unrelated_world_field_rejects_an_otherwise_exact_trace(self):
        case = next(c for c in gate.cases() if c['movie'] == 'Penguin Stage.bk2')
        states = case['states']
        perfect = dict(equal=states, different=0, unavailable=0)
        fields = dict.fromkeys(case['fields'], perfect)
        gate.timeline.check_fields(case, dict(metrics=fields))
        for mismatch in (
                dict(equal=states-1, different=1, firstDifference={'frame': 1963}),
                dict(equal=states-1, unavailable=1, firstUnavailable=0),
                dict(firstDifference={'frame': states-1}),
                dict(equal=True)):
            with self.subTest(mismatch=mismatch), self.assertRaisesRegex(ValueError, 'rng'):
                gate.timeline.check_fields(case, dict(metrics={**fields, 'rng': {**perfect, **mismatch}}))

    def test_an_existing_report_does_not_replace_reobserving_the_actual_stream(self):
        run = Path('independent-run')
        case = gate.cases()[0]
        report = {'schema': 'xsharp-movie-scene-diagnostic-v1', 'wholeSceneParity': False}
        with patch.object(gate, 'cases', return_value=[case]), \
                patch.object(gate.scene, 'document', side_effect=[report, {'movies': []}]), \
                patch.object(gate.timeline, 'check_case', side_effect=ValueError('changed stream')) as replay:
            with self.assertRaisesRegex(ValueError, 'changed stream'):
                gate.check(Path('movies'), run, [])
            replay.assert_called_once_with(case, Path('movies'), run, report, [], [])

    def test_shared_run_replays_each_movie_once_and_keeps_both_scopes(self):
        worlds = gate.cases()
        timelines = gate.timeline.cases()[::-1]
        report = {'schema': 'xsharp-movie-scene-diagnostic-v1', 'wholeSceneParity': False}
        args = Path('movies'), Path('run'), []

        def replay(case, *_):
            summary = dict(movie=case['movie'], states=case['states'], fields=case['fields'])
            if 'actors' in case:
                summary['actors'] = {'occupied': case['actors']['occupied']}
            return summary

        with patch.object(gate, 'cases', return_value=worlds), \
                patch.object(gate.timeline, 'cases', return_value=timelines), \
                patch.object(gate.scene, 'document', side_effect=[report, {'movies': []}] * 4), \
                patch.object(gate.timeline, 'check_case', side_effect=replay) as checked:
            world = gate.check(*args)
            player = gate.timeline.check(*args)
            checked.reset_mock()
            both = gate.check(*args, with_timelines=True)
            self.assertEqual(both, dict(wholeSceneParity=False, world=world, timelines=player))
            self.assertEqual(checked.call_count, len(worlds))
            requests = {call.args[0]['movie']: call.args[0] for call in checked.call_args_list}
            for case in worlds + timelines:
                self.assertTrue(set(case['fields']) <= set(requests[case['movie']]['fields']))
            checked.side_effect = ValueError('changed trace')
            with self.assertRaisesRegex(ValueError, 'changed trace'):
                gate.check(*args, with_timelines=True)

    def test_shared_run_rejects_conflicting_pins_before_replay(self):
        case = gate.timeline.cases()[0]
        world = gate.one(gate.cases(), case, 'world')
        for change in (dict(sceneSha256='0' * 64), dict(states=case['states'] - 1),
                       dict(checkpoint=case['checkpoint'] + 1), dict(stage='X3/FF'), dict(movie='other.bk2')):
            with self.subTest(change=change), patch.object(gate, 'cases', return_value=[world]), \
                    patch.object(gate.timeline, 'cases', return_value=[{**case, **change}]), \
                    patch.object(gate.timeline, 'check_case') as replay:
                with self.assertRaisesRegex(ValueError, 'Conflicting'):
                    gate.check(Path('movies'), Path('run'), [], with_timelines=True)
                replay.assert_not_called()


@unittest.skipUnless(os.environ.get('XSHARP_WORLD_STATE_RUN'), 'Set XSHARP_WORLD_STATE_RUN for local captures')
class RecordedWorldStateTests(unittest.TestCase):
    def test_recorded_world_fields(self):
        paths = os.environ['XSHARP_PROGRESS_CAPTURES'].split(os.pathsep)
        result = gate.check(Path(os.environ['XSHARP_PROGRESS_MOVIES']), Path(os.environ['XSHARP_WORLD_STATE_RUN']),
                            [Path(p) for p in paths if p])
        self.assertFalse(result['wholeSceneParity'])
        self.assertEqual(result['comparisons'], 974045)


if __name__ == '__main__':
    unittest.main()
