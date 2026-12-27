"""Recheck all occupied slots in explicitly named pools, independent of player coverage.

Every event and input is compared on a fresh pass over the unassisted trace.
Excluded pools are reported separately. No result certifies an entire scene.
"""
import argparse
import json
from pathlib import Path
import re

from check_movie_timelines import check_case
import compare_movie_scene as scene
from movie_progress_receipts import one
from verified_movies import require


FIXTURE = scene.ROOT / 'docs/parity/movie-actor-pools.json'
INVENTORY = scene.ROOT / 'docs/parity/movie-coverage.json'
IDENTITY = ('movie', 'game', 'stage', 'checkpoint', 'states', 'movieSha256', 'sceneSha256')
HASHES = ('movieSha256', 'sceneSha256', 'linksSha256', 'baselineTraceSha256')


def cases():
    fixture = scene.document(FIXTURE)
    scopes = fixture['cases']
    require(fixture['schema'] == 'xsharp-movie-actor-pools-v1' and fixture['wholeSceneParity'] is False
            and len(scopes) == 5 and sum(c.get('pools') == '*' for c in scopes) == 1
            and all(len({c.get(k) for c in scopes}) == len(scopes) for k in ('movie', 'movieSha256', 'sceneSha256')),
            'Missing, duplicate or downgraded actor scope')
    rows = []
    for scope in scopes:
        name = scope['movie']
        require(scope.keys() == set(IDENTITY + HASHES) | {'occupied', 'measured', 'pools', 'selectors'}
                and name.endswith('.bk2') and not any(c in name for c in '/\\:')
                and scope['game'] in ('x1', 'x2', 'x3')
                and re.fullmatch(scope['game'].upper() + r'/[0-9]{2}', scope['stage'])
                and type(scope['states']) is int and scope['states'] > 1 and type(scope['checkpoint']) is int
                and scope['checkpoint'] >= 0 and all(re.fullmatch('[0-9a-f]{64}', scope[k]) for k in HASHES),
                f'Invalid independent actor scope for {name}')
        # Reuse all launch, identity and fresh trace checks. This separate gate
        # protects no player fields and cannot add to the player timeline count.
        rows.append(dict({k: scope[k] for k in IDENTITY}, actors=scope, fields=[]))
    return rows


def check(movies, run, captures):
    report = scene.document(run / 'report.json')
    require(report['schema'] == 'xsharp-movie-scene-diagnostic-v1' and report['wholeSceneParity'] is False,
            'Expected an unassisted scene diagnostic')
    inventory = scene.document(INVENTORY)['movies']
    results = []
    for case in cases():
        entry = one(inventory, case, 'actor inventory record')
        require((entry.get('native') or {}).get('sceneSha256') == case['sceneSha256'],
                f"Changed native actor reference for {case['movie']}")
        results.append(check_case(case, movies, run, report, inventory, captures))
    return dict(wholeSceneParity=False, movies=results, states=sum(r['states'] for r in results),
                occupied=sum(r['actors']['occupied'] for r in results),
                measuredEqual=sum(r['actors']['measuredEqual'] for r in results))


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--movies', required=True, type=Path)
    parser.add_argument('--run', required=True, type=Path)
    parser.add_argument('--captures', action='append', type=Path, default=[])
    args = parser.parse_args()
    print(json.dumps(check(args.movies, args.run, args.captures), indent=2))
