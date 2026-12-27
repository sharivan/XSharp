"""Recheck independently observed player, camera and selected actor fields over complete timelines.

This diagnostic is separate from whole-scene certification. Neither its
fixture nor any native samples are input to the simulator.
"""
import argparse
import json
from pathlib import Path
import re

import compare_movie_scene as scene
import movie_timeline_actors
from movie_progress_receipts import check_identity, check_launch, one
from verified_movies import require


FIXTURE = scene.ROOT / 'docs/parity/movie-timeline-progress.json'
FIELDS = ('position', 'velocity', 'camera', 'controllerFamily', 'image', 'imageTimer')


def cases():
    fixture = scene.document(FIXTURE)
    rows = fixture['cases']
    require(fixture['schema'] == 'xsharp-movie-timeline-progress-v1' and fixture['wholeSceneParity'] is False
            and rows and all(len({r[key] for r in rows}) == len(rows)
                             for key in ('movie', 'movieSha256', 'sceneSha256')), 'Invalid timeline fixture')
    for row in rows:
        fields, name = row['fields'], row['movie']
        require(name.endswith('.bk2') and not any(c in name for c in '/\\:') and
                row['game'] in ('x1', 'x2', 'x3') and row['stage'].startswith(row['game'].upper() + '/') and
                type(row['states']) is int and row['states'] > 1 and
                type(row['checkpoint']) is int and row['checkpoint'] >= 0 and
                all(re.fullmatch('[0-9a-f]{64}', row[k]) for k in ('movieSha256', 'sceneSha256')) and
                fields and fields == [k for k in FIELDS if k in fields], f'Invalid timeline case for {name}')
    movie_timeline_actors.attach(rows)
    return rows


def check_fields(case, result):
    for key in case['fields']:
        counts = result['metrics'][key]
        frame = counts.get('firstDifference', {}).get('frame')
        missing = counts.get('firstUnavailable')
        require(all(type(counts[k]) is int for k in ('equal', 'different', 'unavailable')) and
                counts['equal'] == case['states'] and counts['different'] == counts['unavailable'] == 0 and
                frame is None and missing is None,
                f"{case['movie']} {key}: {counts['equal']}/{case['states']} equal, "
                f"first difference {frame}, first unavailable {missing}")


def check_case(case, movies, run, report, inventory, captures):
    name, game = case['movie'], case['game']
    entry = one(inventory, case, 'inventory record')
    launch = one(report['launches'], case, 'launch')
    receipt = one(report['movies'], case, 'receipt')
    check_launch(case, launch, receipt, game=game)
    movie = movies / name
    identity = scene.inspect_movie(movie)
    check_identity(identity, entry, receipt)
    require(identity['startsFromSavestate'] is True, f'Missing initial state for {name}')

    # A previously successful receipt is insufficient. Re-read the actual
    # stream and the pinned reference. compare verifies every input plus
    # frame zero, identities, unassisted status, length and native digest.
    trace = run / (movie.stem + '.jsonl.gz')
    summary = dict(movie=name, states=case['states'], fields=case['fields'])
    if 'actors' in case:
        actual, summary['actors'] = movie_timeline_actors.replay(case, movie, trace, entry, captures, identity, receipt)
    else:
        actual = scene.compare(movie, trace, entry, captures)
    check_launch(case, launch, actual, game=game)
    require(actual['traceSha256'] == receipt['traceSha256'], f'Changed managed trace for {name}')
    check_fields(case, actual)
    return summary


def check(movies, run, captures):
    report = scene.document(run / 'report.json')
    require(report['schema'] == 'xsharp-movie-scene-diagnostic-v1' and report['wholeSceneParity'] is False,
            'Expected an unassisted scene diagnostic')
    inventory = scene.document(scene.ROOT / 'docs/parity/movie-coverage.json')['movies']
    results = [check_case(c, movies, run, report, inventory, captures) for c in cases()]
    return dict(wholeSceneParity=False, movies=results, states=sum(r['states'] for r in results),
                comparisons=sum(r['states'] * len(r['fields']) for r in results))


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--movies', required=True, type=Path)
    parser.add_argument('--run', required=True, type=Path)
    parser.add_argument('--captures', action='append', type=Path, default=[])
    args = parser.parse_args()
    print(json.dumps(check(args.movies, args.run, args.captures), indent=2))
