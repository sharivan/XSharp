"""Supplemental actor-only coverage stays separate from player and scene checks."""
from copy import deepcopy
from io import BytesIO
import os
from pathlib import Path
import unittest
from unittest.mock import patch

import check_movie_actor_pools as gate
from movie_timeline_actors import Scan


class ActorPoolScopeTests(unittest.TestCase):
    def test_committed_scope_and_movie_identity(self):
        cases = gate.cases()
        self.assertEqual([(c['movie'], c['states'], c['actors']['pools'], c['actors']['occupied'],
                           c['actors']['measured']) for c in cases], [
            ('X1 Intro Stage (Vile).bk2', 3108, '*', 14747, 122377),
            ('Catfish Stage (heart tank).bk2', 482, ['weapon'], 18, 176),
            ('Catfish Stage (neons to heart tank).bk2', 702, ['enemy', 'projectile', 'stage'], 417, 3363),
            ('Penguin Stage (ride armor).bk2', 605, ['enemy', 'shot', 'event'], 3875, 34813),
            ('Moth Stage (begin with burner).bk2', 798, ['event'], 1571, 4312),
        ])
        inventory = gate.scene.document(gate.INVENTORY)['movies']
        for case in cases:
            self.assertEqual(case['fields'], [])
            movie = gate.one(inventory, case, 'movie')
            self.assertEqual((case['movie'], case['game'], case['states']),
                             (movie['movie'], movie['game'], movie['inputs'] + 1))
            self.assertEqual(case['sceneSha256'], movie['native']['sceneSha256'])
            Scan(case, BytesIO())

    def test_cannot_omit_duplicate_or_promote_a_scope(self):
        fixture = gate.scene.document(gate.FIXTURE)
        cases = fixture['cases']
        for change in (dict(wholeSceneParity=True), dict(cases=cases[1:]), dict(cases=[*cases[:-1], cases[1]])):
            with patch.object(gate.scene, 'document', return_value={**fixture, **change}), self.assertRaises(ValueError):
                gate.cases()

    def test_missing_launch_or_misidentified_capture_fails_before_replay(self):
        case = gate.cases()[0]
        entry = gate.one(gate.scene.document(gate.INVENTORY)['movies'], case, 'inventory')
        report = dict(schema='xsharp-movie-scene-diagnostic-v1', wholeSceneParity=False, launches=[], movies=[])
        for entries in ([], [entry, entry], [dict(entry, movieSha256='0' * 64)],
                        [dict(entry, native=dict(sceneSha256='0' * 64))], [entry]):
            with patch.object(gate, 'cases', return_value=[case]), \
                    patch.object(gate.scene, 'document', side_effect=[report, dict(movies=entries)]), \
                    patch.object(gate.scene, 'compare') as compare:
                with self.assertRaises(ValueError):
                    gate.check(Path('movies'), Path('run'), [])
                compare.assert_not_called()

    def test_rejects_a_downgraded_or_malformed_actor_only_case(self):
        fixture = gate.scene.document(gate.FIXTURE)
        for change in (dict(movie='../invalid.bk2'), dict(game='x2'), dict(stage='X2/00'), dict(stage='X1/'),
                       dict(checkpoint=False),
                       dict(states=True), dict(pools=['enemy']), dict(movieSha256='wrong'), dict(linksSha256=''),
                       dict(sceneSha256=''), dict(baselineTraceSha256=''), dict(fields=['position'])):
            changed = deepcopy(fixture)
            changed['cases'][0].update(change)
            with self.subTest(change=change), patch.object(gate.scene, 'document', return_value=changed):
                with self.assertRaises(ValueError):
                    gate.cases()


@unittest.skipUnless(os.environ.get('XSHARP_ACTOR_POOLS_RUN'), 'Set XSHARP_ACTOR_POOLS_RUN for local captures')
class RecordedActorPoolTests(unittest.TestCase):
    def test_unassisted_actor_only_recordings(self):
        paths = os.environ['XSHARP_PROGRESS_CAPTURES'].split(os.pathsep)
        result = gate.check(Path(os.environ['XSHARP_PROGRESS_MOVIES']), Path(os.environ['XSHARP_ACTOR_POOLS_RUN']),
                            [Path(p) for p in paths if p])
        self.assertIs(result['wholeSceneParity'], False)
        self.assertEqual(len(result['movies']), 5)
        self.assertEqual((result['states'], result['occupied'], result['measuredEqual']), (5695, 20628, 165041))
        self.assertTrue(all(row['fields'] == [] and row['actors']['wholeSceneParity'] is False
                            for row in result['movies']))


if __name__ == '__main__':
    unittest.main()
