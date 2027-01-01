"""Replay each certified BizHawk movie against every reviewed original scene state."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess
import sys
import zipfile

from movie_identity import inspect_movie

ROOT = Path(__file__).resolve().parents[2]
REGISTRY = 'docs/parity/verified-movies.json'
FLAGS = ('fullSceneParityPassed', 'wholeSceneParity', 'automaticWholeSceneParity')
DOMAINS = ('player', 'entities', 'camera', 'other', 'layers')
FRAME_META = ('frame', 'complete', 'assisted', 'unmapped')
FRAME_FIELDS = frozenset(DOMAINS + FRAME_META)
REVIEW_FIELDS = {'movie', 'movieSha256', 'game', 'inputs', 'core', 'romSha1', 'originalSha256',
                 'entityInventorySha256', 'complete', 'assisted', 'unmapped'}
ABSENCES = ('nonSpatial', 'nonAnimated', 'noHealth', 'noTimers')
GAMES = ('x1', 'x2', 'x3')


def require(ok, message):
    if not ok:
        raise ValueError(message)


def unique_fields(pairs):
    # The JSON decoder supplies a list. Build each object once on the hot
    # path and rescan only on loss of a key, preserving the first diagnostic.
    if not isinstance(pairs, list):
        pairs = list(pairs)
    fields = dict(pairs)
    if len(fields) != len(pairs):
        seen = set()
        for key, _ in pairs:
            if key in seen:
                raise ValueError(f'Duplicate JSON field: {key}')
            seen.add(key)
    return fields


def claims(value):
    if isinstance(value, dict):
        return any((k in FLAGS and v is True) or claims(v) for k, v in value.items())
    return isinstance(value, list) and any(map(claims, value))


def collection(root):
    # Keep the reviewed list independent of the reports. Dropping a reference
    # or adding an unregistered success must break the regression run.
    paths = json.loads((root / REGISTRY).read_text(encoding='utf-8-sig'), object_pairs_hook=unique_fields)['references']
    require(isinstance(paths, list) and all(isinstance(name, str) for name in paths)
            and len(set(paths)) == len(paths), 'Invalid or duplicate reference')
    found = {}
    for path in (root / 'docs').rglob('*.json'):
        name = path.relative_to(root).as_posix()
        # An unregistered report can also hide a positive claim in a duplicate key.
        report = json.loads(path.read_text(encoding='utf-8-sig'), object_pairs_hook=unique_fields)
        if claims(report):
            found[name] = report
    require(set(found) == set(paths), f'Unregistered or missing whole-scene evidence: {set(found) ^ set(paths)}')
    cases = [found[path] for path in paths]
    for case in cases:
        check_metadata(case)
    require(len({case['movieSha256'] for case in cases}) == len(cases), 'Duplicate certified movie')
    return cases


def digest(value):
    raw = json.dumps(value, sort_keys=True, separators=(',', ':'), allow_nan=False).encode()
    return hashlib.sha256(raw).hexdigest()


def complete(record, context):
    require(record.get('complete') is True and record.get('assisted') is False
            and record.get('unmapped') == [], context + ': incomplete, assisted or unmapped')


def check_metadata(reference):
    require(isinstance(reference, dict), 'Invalid reference')
    name = reference.get('movie')
    require(reference.get('game') in GAMES and isinstance(name, str) and name.lower().endswith('.bk2')
            and Path(name).name == name and not any(c in name for c in '/\\:'), 'Invalid game or movie')
    require(type(reference.get('inputs')) is int and reference['inputs'] > 0, 'Invalid input count')
    for key in ('movieSha256', 'originalSha256'):
        require(isinstance(reference.get(key), str) and re.fullmatch('[a-f0-9]{64}', reference[key]),
                'Invalid ' + key)
    require(isinstance(reference.get('core'), str) and reference['core'].strip()
            and isinstance(reference.get('romSha1'), str) and re.fullmatch('[A-F0-9]{40}', reference['romSha1']),
            'Invalid BK2 core or ROM revision')
    complete(reference, name)


def check_exact(value, context):
    # Never round a fractional position, clock, or an extension field into an
    # integer. This includes nested game-specific fields outside our minimum set.
    if isinstance(value, dict):
        for key, item in value.items():
            require(key.strip(), context + ': empty state key')
            check_exact(item, context + '.' + key)
    elif isinstance(value, list):
        for item in value:
            check_exact(item, context)
    else:
        require(type(value) in (int, bool) or (isinstance(value, str) and value.strip()),
                context + ': expected exact value')


def vector(value, length):
    return isinstance(value, list) and len(value) == length and all(type(v) is int for v in value)


def has_state(value, numeric=False):
    # A controller action, clock or transition can legitimately be zero.
    if isinstance(value, (list, dict)):
        fields = value.values() if isinstance(value, dict) else value
        return any(has_state(item, numeric) for item in fields)
    return type(value) is int or (not numeric and isinstance(value, str) and bool(value.strip()))


def check_actor(actor, context, absent=()):
    spatial = 'nonSpatial' not in absent
    require(isinstance(actor, dict), context)
    for field in ('position', 'velocity'):
        value = actor.get(field)
        require(vector(value, 2) if spatial else value == 'none', context + ': invalid ' + field)
    require(has_state(actor.get('state')), context + ': invalid state')
    require(type(actor.get('visible')) is bool and (spatial or not actor['visible']), context + ': invalid visible')
    health = actor.get('health')
    require(health == 'none' if 'noHealth' in absent else type(health) is int, context + ': invalid health')
    timers = actor.get('timers')
    timed = isinstance(timers, dict) and timers and all(type(n) is int for n in timers.values())
    require(timers == 'none' if 'noTimers' in absent else timed, context + ': invalid timers')
    animation = actor.get('animation')
    if 'nonAnimated' not in absent:
        # A rendered image can repeat in two sequence cells with different clocks.
        require(isinstance(animation, dict) and type(animation.get('sequence')) in (int, str)
                and type(animation.get('frame')) is int and type(animation.get('timer')) is int,
                context + ': invalid animation sequence, frame or timer')
    else:
        require(animation == 'none', context + ': unexpected animation')


def load_inventory(reference, root):
    # A shared omission in the state exporters survives the domain digests.
    # Pin the independent native census separately. Never send it to the adapter.
    movie = reference['movieSha256']
    path = root / 'docs/parity/entity-inventories' / (movie + '.json')
    inventory = json.loads(path.read_text(encoding='utf-8-sig'), object_pairs_hook=unique_fields)
    require(digest(inventory) == reference.get('entityInventorySha256'), 'Entity inventory digest mismatch')
    require(isinstance(inventory, dict) and type(inventory.get('inputs')) is int
            and all(inventory.get(k) == reference[k] for k in ('game', 'movieSha256', 'inputs')),
            'Entity inventory does not match game, movie or input count')
    frames = inventory.get('frames')
    require(isinstance(frames, list) and len(frames) == reference['inputs'] + 1,
            'Entity inventory must include frame zero and every input')
    return frames


def check_frame(record, n, context):
    require(isinstance(record, dict) and type(record.get('frame')) is int and record['frame'] == n,
            context + ' frame order')


def check_observation(record, n, context):
    check_frame(record, n, context)
    complete(record, context)
    extra = record.keys() - FRAME_FIELDS
    require(not extra, f'{context}: uncompared fields {sorted(extra)}')


def identities(values, context):
    require(isinstance(values, list) and all(isinstance(key, str) and key.strip() for key in values)
            and len(set(values)) == len(values), context + ': invalid inventory identities')
    return set(values)


def check_layers(layers, inventory, row, context):
    """Inspect the composition, including overlap order even when coordinates match."""
    context += ': layers'
    require(isinstance(layers, dict), context + ' missing')
    stack = identities(layers.get('stack'), context)
    require(stack == identities(inventory.get('planes'), context) and
            all(re.fullmatch(r'OBJ[0-3]|BG[1-4]\.(?:low|high)', plane) for plane in stack),
            context + ' plane inventory mismatch')
    backgrounds = layers.get('backgrounds')
    require(isinstance(backgrounds, dict) and
            backgrounds.keys() == {p[:3] for p in stack if p.startswith('BG')} and
            all(isinstance(value, str) and re.fullmatch('[a-f0-9]{64}', value)
                for value in backgrounds.values()), context + ' invalid background priority masks')

    def pieces(actor, records, name):
        require(isinstance(records, list) and (records or not actor['visible']),
                context + ' missing pieces for ' + name)
        for piece in records:
            require(isinstance(piece, dict) and isinstance(piece.get('plane'), str) and
                    piece['plane'] in stack and type(piece.get('order')) is int and piece['order'] >= 0,
                    context + ' invalid plane or order for ' + name)

    pieces(row['player'], layers.get('player'), 'player')
    entities = layers.get('entities')
    require(isinstance(entities, dict) and entities.keys() == row['entities'].keys(),
            context + ' entity inventory mismatch')
    for identity, entity in row['entities'].items():
        pieces(entity, entities[identity], identity)


def check_scene(row, inventory, context):
    check_actor(row.get('player'), context + ': player')
    expected = identities(inventory.get('entities'), context)
    exemptions = {key: identities(inventory.get(key, []), context) for key in ABSENCES}
    require(all(ids <= expected for ids in exemptions.values()), context + ': invalid inventory exemptions')
    entities = row.get('entities')
    require(isinstance(entities, dict), context + ': expected entities by stable identity')
    actual = entities.keys()
    if expected != actual:
        raise ValueError(f'{context}: entities mismatch, missing {sorted(expected - actual)}, '
                         f'unexpected {sorted(actual - expected)}')
    for identity, entity in entities.items():
        absent = {key for key, ids in exemptions.items() if identity in ids}
        check_actor(entity, context + ': ' + identity, absent)

    camera = row.get('camera')
    require(isinstance(camera, dict) and vector(camera.get('position'), 2)
            and all(vector(camera.get(k), 4) for k in ('bounds', 'requestedBounds'))
            and all(has_state(camera.get(k)) for k in ('state', 'target', 'transition')),
            context + ': incomplete camera')
    other = row.get('other')
    require(isinstance(other, dict) and type(other.get('rng')) is int
            and has_state(other.get('timing'), numeric=True) and has_state(other.get('level'))
            and (type(other.get('triggers')) is int or isinstance(other.get('triggers'), (list, dict))),
            context + ': incomplete other state')
    check_layers(row.get('layers'), inventory, row, context)
    for key in DOMAINS:
        check_exact(row[key], context + ': ' + key)


def observations(reference, stream, inventory, side):
    for n, census in enumerate(inventory):
        context = f"Frame {n} of {reference['movie']}: {side}"
        line = next(stream, None)
        require(line is not None, context + ': missing frame')
        try:
            row = json.loads(line, object_pairs_hook=unique_fields)
        except ValueError as error:
            raise ValueError(f'{context}: {error}') from error
        check_observation(row, n, context)
        check_frame(census, n, context + ' inventory')
        check_scene(row, census, context)
        yield row
    require(next(stream, None) is None, f'Unexpected {side} frames after movie end')


def verify(reference, stream, root=ROOT):
    check_metadata(reference)
    expected = reference.get('frames')
    require(isinstance(expected, list) and len(expected) == reference['inputs'] + 1,
            'Reference must include frame zero and every input')
    inventory = load_inventory(reference, root)
    for n, row in enumerate(observations(reference, stream, inventory, 'engine')):
        context = f"Frame {n} of {reference['movie']}"
        target = expected[n]
        check_observation(target, n, context + ': original')
        for key in DOMAINS:
            require(digest(row[key]) == target.get(key), context + ': ' + key + ' mismatch')


def replay(reference, movies, output, root):
    game, name = reference['game'], reference['movie']
    movie = movies / name
    try:
        identity = inspect_movie(movie)
    except zipfile.BadZipFile as error:
        raise ValueError(f'Wrong movie: {name}') from error
    require(identity['movieSha256'] == reference['movieSha256'], f'Wrong movie: {name}')
    require(identity['inputs'] == reference['inputs'], f'Wrong input count: {name}')
    require(all(identity[k] == reference[k] for k in ('game', 'core', 'romSha1')),
            f'Wrong BK2 game, ROM revision or core: {name}')
    # Only a game-specific production adapter receives the BK2. Never pass it
    # the expected frames, cadence or other original traces during playback.
    adapter = root / 'tools/parity' / f'run_{game}_full_scene.py'
    require(adapter.is_file(), f'Missing production replay adapter: {adapter}')
    output.mkdir(parents=True)
    actual = output / 'engine.jsonl'
    subprocess.run([sys.executable, str(adapter), '--movie', str(movie.resolve()), '--output', str(actual.resolve())],
                   cwd=root, env={**os.environ, 'XSHARP_MUTE_AUDIO': '1'}, check=True)
    with actual.open(encoding='utf-8-sig') as stream:
        verify(reference, stream, root)
    print(f"PASS {name} ({reference['inputs'] + 1} states)")


def run_case(reference, movies, output, root=ROOT):
    check_metadata(reference)
    require(reference.get('fullSceneParityPassed') is True, 'Uncertified movie')
    replay(reference, movies, output, root)


def review_case(manifest, original, movies, output, root=ROOT):
    """Build an unregistered report from a reviewed original and a fresh production replay."""
    reference = json.loads(manifest.read_text(encoding='utf-8-sig'), object_pairs_hook=unique_fields)
    check_metadata(reference)
    # Never publish arbitrary capture metadata or inherit a previous verdict.
    require(reference.keys() == REVIEW_FIELDS, 'Invalid review manifest fields')
    inventory = load_inventory(reference, root)
    source = hashlib.sha256()
    frames = []
    with original.open('rb') as stream:
        def lines():
            for line in stream:
                source.update(line)
                yield line

        for row in observations(reference, lines(), inventory, 'original'):
            frame = {key: row[key] for key in FRAME_META}
            frame.update((key, digest(row[key])) for key in DOMAINS)
            frames.append(frame)
    require(source.hexdigest() == reference['originalSha256'], 'Original capture digest mismatch')
    reference['frames'] = frames
    replay(reference, movies, output, root)
    reference['fullSceneParityPassed'] = True
    return reference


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
