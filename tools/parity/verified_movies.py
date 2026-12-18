"""Replay each certified BizHawk movie against every reviewed original scene state."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys
import zipfile

ROOT = Path(__file__).resolve().parents[2]
REGISTRY = 'docs/parity/verified-movies.json'
FLAGS = ('fullSceneParityPassed', 'wholeSceneParity', 'automaticWholeSceneParity')
DOMAINS = ('player', 'entities', 'camera', 'other')
GAMES = ('x1', 'x2', 'x3')


def require(ok, message):
    if not ok:
        raise ValueError(message)


def claims(value):
    if isinstance(value, dict):
        return any((k in FLAGS and v is True) or claims(v) for k, v in value.items())
    return isinstance(value, list) and any(map(claims, value))


def collection(root):
    # Keep the reviewed list independent of the reports. Dropping a reference
    # or adding an unregistered success must break the regression run.
    paths = json.loads((root / REGISTRY).read_text(encoding='utf-8-sig'))['references']
    require(isinstance(paths, list) and len(set(paths)) == len(paths), 'Invalid or duplicate reference')
    found = {}
    for path in (root / 'docs').rglob('*.json'):
        report = json.loads(path.read_text(encoding='utf-8-sig'))
        if claims(report):
            found[path.relative_to(root).as_posix()] = report
    require(set(found) == set(paths), f'Unregistered or missing whole-scene evidence: {set(found) ^ set(paths)}')
    return [found[path] for path in paths]


def digest(value):
    raw = json.dumps(value, sort_keys=True, separators=(',', ':'), allow_nan=False).encode()
    return hashlib.sha256(raw).hexdigest()


def check_actor(actor, context):
    require(isinstance(actor, dict) and {'position', 'state'} <= actor.keys()
            and actor['position'] is not None and actor['state'] is not None, context)


def verify(reference, stream):
    expected = reference['frames']
    require(len(expected) == reference['inputs'] + 1, 'Reference must include frame zero and every input')
    for n, target in enumerate(expected):
        line = next(stream, None)
        require(line is not None, f'Missing frame {n}')
        row = json.loads(line)
        context = f"Frame {n} of {reference['movie']}"
        require(row['frame'] == n and target['frame'] == n, context + ': frame order')
        require(row['complete'] is True and row['assisted'] is False, context + ': incomplete or assisted')
        check_actor(row['player'], context + ': missing player state')
        require(isinstance(row['entities'], dict), context + ': expected entities by stable identity')
        for identity, entity in row['entities'].items():
            check_actor(entity, context + ': missing state for ' + identity)
        check_actor(row['camera'], context + ': missing camera state')
        require({'bounds', 'requestedBounds', 'target', 'transition'} <= row['camera'].keys(),
                context + ': incomplete camera')
        require(isinstance(row['other'], dict) and row['other'], context + ': missing other state')
        for key in DOMAINS:
            require(digest(row[key]) == target[key], context + ': ' + key + ' mismatch')
    require(next(stream, None) is None, 'Unexpected frames after movie end')


def run_case(reference, movies, output, root=ROOT):
    game, name = reference['game'], reference['movie']
    require(game in GAMES and Path(name).name == name and name.lower().endswith('.bk2'), 'Invalid game or movie')
    movie = movies / name
    require(hashlib.sha256(movie.read_bytes()).hexdigest() == reference['movieSha256'], f'Wrong movie: {name}')
    with zipfile.ZipFile(movie) as archive:
        with archive.open('Input Log.txt') as log:
            inputs = sum(line.startswith(b'|') for line in log)
    require(inputs > 0 and inputs == reference['inputs'], f'Wrong input count: {name}')
    require(reference['fullSceneParityPassed'] is True and reference['assisted'] is False
            and reference['unmapped'] == [] and reference['complete'] is True, f'Incomplete evidence: {name}')
    # Only a game-specific production adapter receives the BK2. Never pass it
    # the expected frames, cadence or other original traces during playback.
    adapter = root / 'tools/parity' / f'run_{game}_full_scene.py'
    require(adapter.is_file(), f'Missing production replay adapter: {adapter}')
    output.mkdir(parents=True)
    actual = output / 'engine.jsonl'
    subprocess.run([sys.executable, str(adapter), '--movie', str(movie.resolve()), '--output', str(actual.resolve())],
                   cwd=root, env={**os.environ, 'XSHARP_MUTE_AUDIO': '1'}, check=True)
    with actual.open(encoding='utf-8-sig') as stream:
        verify(reference, stream)
    print(f'PASS {name} ({inputs + 1} states)')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--movies', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    cases = collection(ROOT)
    failures = []
    for i, case in enumerate(cases):
        try:
            run_case(case, args.movies, args.output / str(i))
        except (OSError, ValueError, KeyError, subprocess.CalledProcessError, zipfile.BadZipFile) as error:
            failures.append(f"{case.get('movie', i)}: {error}")
    if not cases:
        print('No certified movies. Whole-scene coverage is empty.')
    else:
        print(f'Certified movies: {len(cases)}, replayed successfully: {len(cases) - len(failures)}')
    if failures:
        raise SystemExit('\n'.join(failures))


if __name__ == '__main__':
    main()
