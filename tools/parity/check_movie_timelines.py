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
                fields and fields == [k for k in (*FIELDS, 'playerObjPriority') if k in fields], f'Invalid timeline case for {name}')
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
    # Older receipts pinned controller fields before drawing was observable.
    # Keep layer coverage separate until a complete series can be pinned.
    if 'playerObjPriority' in actual['metrics']:
        summary['layers'] = {'player': actual['metrics']['playerObjPriority']}
        for pool, data in actual.get('actorComparison', {}).get('pools', {}).items():
            if 'objPriority' in data['metrics']:
                summary['layers'][pool] = data['metrics']['objPriority']
    return summary


def summarize(rows, checked):
    results = []
    for case in rows:
        item = dict(checked[case['movieSha256']], fields=case['fields'])
        if 'actors' not in case:
            item.pop('actors', None)
        results.append(item)
    return dict(wholeSceneParity=False, movies=results, states=sum(r['states'] for r in results),
                comparisons=sum(r['states'] * len(r['fields']) for r in results))


def check_scopes(movies, run, captures, **scopes):
    """Join compatible requests for this invocation only. Always replay the streams."""
    requests = {}
    for rows in scopes.values():
        for case in rows:
            digest = case['movieSha256']
            if digest in requests:
                other = requests[digest]
                require(all(case[k] == other[k] for k in
                            ('movie', 'game', 'stage', 'checkpoint', 'states', 'sceneSha256')) and
                        not ('actors' in case and 'actors' in other),
                        f"Conflicting checks for {case['movie']}")
                # Keep the actor observer even when only one scope requests it.
                fields = list(dict.fromkeys(other['fields'] + case['fields']))
                case = {**other, **case, 'fields': fields}
            requests[digest] = case

    report = scene.document(run / 'report.json')
    require(report['schema'] == 'xsharp-movie-scene-diagnostic-v1' and report['wholeSceneParity'] is False,
            'Expected an unassisted scene diagnostic')
    inventory = scene.document(scene.ROOT / 'docs/parity/movie-coverage.json')['movies']
    checked = {key: check_case(case, movies, run, report, inventory, captures)
               for key, case in requests.items()}
    return {name: summarize(rows, checked) for name, rows in scopes.items()}


def check(movies, run, captures):
    return check_scopes(movies, run, captures, timelines=cases())['timelines']


def arguments(description):
    parser = argparse.ArgumentParser(description=description)
    parser.add_argument('--movies', required=True, type=Path)
    parser.add_argument('--run', required=True, type=Path)
    parser.add_argument('--captures', action='append', type=Path, default=[])
    return parser


if __name__ == '__main__':
    args = arguments(__doc__).parse_args()
    print(json.dumps(check(args.movies, args.run, args.captures), indent=2))
