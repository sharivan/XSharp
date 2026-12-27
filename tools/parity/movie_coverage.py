"""Index reviewed partial comparisons for an external BK2 corpus. Never runs a host."""
import argparse
from collections import Counter
import csv
import gzip
import hashlib
import json
from pathlib import Path
import re

from linux_wram_reference import references
from movie_identity import GAMES_BY_SHA1, inspect_movie
from verified_movies import REGISTRY, ROOT, require, unique_fields


IDENTITY = ('movie', 'movieSha256', 'inputs', 'game', 'romSha1', 'platform',
            'core', 'emuVersion', 'startsFromSavestate')
PARITY = 'docs/parity/'
INPUT_CHECK = 'XSharp.Tests/DemoMovieTests.cs'
LEVELS = ('input', 'trace', 'component', 'assisted', 'uncorrected')


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'), object_pairs_hook=unique_fields)


def sha(value):
    require(re.fullmatch('[0-9a-fA-F]{64}', value), 'Invalid receipt SHA-256')
    return value.lower()


def run(kind, source, scope, receipt=None, **fields):
    return dict(kind=kind, source=source, scope=scope, receipt=receipt, **fields)


def record(index, movie, game, rom, core, inputs, native, *managed):
    key = sha(movie)
    require(key not in index and GAMES_BY_SHA1.get(rom.upper()) == game and type(inputs) is int and inputs > 0,
            f'Duplicate or invalid native reference: {key}')
    index[key] = dict(game=game, romSha1=rom.upper(), core=core, inputs=inputs,
                      native=native, managed=list(managed))


def retained_x1(root, path, metadata, joined):
    """Validate the public native samples, including local frame zero."""
    path = root / path
    prefix = path.name.removesuffix('metadata.json')
    frames = path.with_name(prefix + 'frames.csv')
    scene = path.with_name(prefix + 'scene.bin.gz')
    count = metadata['frames'] + 1
    require(hashlib.sha256(frames.read_bytes()).hexdigest() == sha(metadata['trace_sha256']), str(frames))
    with frames.open(encoding='utf-8-sig', newline='') as stream:
        rows = csv.DictReader(stream)
        require([int(row['frame']) for row in rows] == list(range(count)), f'Native frame order: {frames}')
    digest = hashlib.sha256()
    size = 0
    with gzip.open(scene, 'rb') as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b''):
            digest.update(chunk)
            if joined is not None:
                overlap = not size and 'last' in joined
                require(not overlap or joined['last'] == chunk[:8192], f'Broken chain: {scene}')
                joined['digest'].update(chunk[8192:] if overlap else chunk)
                joined['last'] = chunk[-8192:]
            size += len(chunk)
    require(size == count * 8192 and digest.hexdigest() == sha(metadata['scene_sha256']), str(scene))
    return dict(framesPath=frames.relative_to(root).as_posix(), scenePath=scene.relative_to(root).as_posix())


def x1_sources(index, root):
    def capture(path, *checks, clip=None, joined=None):
        data = read(root / (PARITY + path))
        if clip is None:
            files = retained_x1(root, PARITY + path, data, joined)
        else:
            files = {}
            data = data['source']
            require(data['movie'] == clip['movie'] and data['frames'] == clip['runs']['transfers0']['last'],
                    f'Wrong Intro segment: {path}')
        require(data['scene_bytes_per_frame'] == 8192, path)
        native = dict(kind='low-wram', receipt=PARITY + path, retained=clip is None, firstFrame=0,
                      lastFrame=data['frames'], sceneSha256=sha(data['scene_sha256']),
                      traceSha256=sha(data['trace_sha256']), **files)
        record(index, data['movie_sha256'], 'x1', data['rom_sha1'], data['core'], data['frames'], native, *checks)
        return data

    for folder, script in [('iceless', 'validated'), ('x1-collision-regression', 'wall')]:
        metadata = 'native/metadata.json' if folder == 'iceless' else 'native-metadata.json'
        notes = 'iceless/landing-fix' if folder == 'iceless' else folder
        row = capture(f'{folder}/{metadata}')
        index[sha(row['movie_sha256'])]['managed'].append(run(
            'uncorrected', f'tools/parity/run_x1_{script}_replay.py',
            'saved start, motion, cameras and selected actors', PARITY + notes + '/README.md',
            firstFrame=0, lastFrame=row['frames']))

    report = PARITY + 'penguin-stage-begin/slope-fix/engine/report.json'
    start = read(root / report)
    row = capture('penguin-stage-begin/native/metadata.json', run(
        'uncorrected', 'tools/parity/run_x1_penguin_begin_replay.py', 'aligned gameplay suffix', report,
        firstFrame=start['firstComparedFrame'], lastFrame=start['lastComparedFrame'],
        firstMotionDifference=start['firstDifference']))
    require(sha(start['movieSha256']) == sha(row['movie_sha256']) and start['nativeCadenceAssistance'] is False
            and sha(start['referenceSceneSha256']) == sha(row['scene_sha256']), report)

    cave = PARITY + 'penguin-stage-cave/README.md'
    capture('penguin-stage-cave/native/metadata.json',
            run('uncorrected', 'tools/parity/audit_x1_penguin_cave.py', 'chained motion prefix', cave,
                firstFrame=1, lastFrame=468),
            run('assisted', 'tools/parity/audit_x1_penguin_cave.py', 'two supplied holds', cave,
                firstFrame=1, lastFrame=2838))

    # Each join reuses the preceding endpoint. The assisted validation ends
    # before the final recording does. Preserve segment-local frame numbers.
    report = PARITY + 'penguin-fight/native/validation.json'
    joined = read(root / report)['engine']
    require(joined['nativeCadenceAssistance'] is True and joined['firstComparedFrame'] == 0
            and joined['timingAssistance']['enabled'] is True, report)
    offset = 0
    chain = {'digest': hashlib.sha256()}
    for part in ('stage-capsule', 'stage-post-capsule', 'stage-ride-armor', 'stage-ending', 'fight'):
        row = capture(f'penguin-{part}/native/metadata.json', joined=chain)
        checks = index[sha(row['movie_sha256'])]['managed']
        if part == 'stage-capsule':
            checks.append(run('uncorrected', 'tools/parity/audit_x1_penguin_capsule.py', 'aligned player and camera',
                              cave, firstFrame=0, lastFrame=row['frames']))
        if part == 'stage-post-capsule':
            checks.append(run('uncorrected', 'tools/parity/audit_x1_penguin_post_capsule.py', 'chained motion prefix',
                              PARITY + 'penguin-stage-post-capsule/README.md', firstFrame=1, lastFrame=75))
        checks.append(run('assisted', 'tools/parity/audit_x1_penguin_fight.py', 'recorded cadence in joined replay',
                          report, firstFrame=1 if offset else 0, chainOffset=offset,
                          lastFrame=min(row['frames'], joined['lastComparedFrame'] - offset)))
        offset += row['frames']
    require(offset >= joined['lastComparedFrame']
            and chain['digest'].hexdigest() == sha(joined['referenceSceneSha256']), report)

    report = PARITY + 'x1-intro/slot-replay.json'
    offset = 0
    for i, clip in enumerate(read(root / report)['clips']):
        data = clip['runs']['transfers0']
        require(i == clip['clip'] and data['frames'] == data['last'] - data['first'] + 1, report)
        capture(f'x1-intro/{i}.json', run(
            'uncorrected', 'tools/parity/compare_x1_intro.py', 'transfers0 chain, selected gameplay fields', report,
            firstFrame=data['first'], lastFrame=data['last'], chainOffset=offset,
            exactMotionCameraHp=data['exact']['motionCameraHP'], exactController=data['exact']['playerController']),
            clip=clip)
        offset += data['last']

    # This recording has queue observations only. They are sparse events,
    # with no claim of continuous player, actor or camera state.
    report = 'docs/native-sound-movie-observations.json'
    for capture_data in read(root / report)['captures']:
        data = capture_data['metadata']
        if data['game'] == 'X1':
            record(index, data['movieSha256'], 'x1', data['romSha1'], data['core'], data['frames'],
                   dict(kind='events', receipt=report, traceSha256=sha(data['traceSha256']),
                        queueEvents=data['queueEntries']))


def x23_sources(index, root):
    path = PARITY + 'cloud-reviews/linux-wram.json'
    linux = read(root / path)
    require(linux['firstFrame'] == 0 and linux['bytesPerSample'] == 8192, path)
    captures = {sha(item['movieSha256']): item for item in linux['recordings']}
    require(len(captures) == len(linux['recordings']), path)
    for ref in references(root):
        key = sha(ref['movie_sha256'])
        data = captures.pop(key)
        inputs = ref['inputs']
        game = ref['game']
        rom = linux['romSha1'][game.upper()]
        require(data['game'].lower() == game and data['samples'] == inputs + 1 and data['inputs'] == inputs
                and linux['core'] == ref['core'], f'Linux reference mismatch: {key}')
        checks = []
        if data['lowWramReference'] is True:
            scene = sha(ref['scene_sha256'])
            require(scene == sha(data['lowWramSha256']), f'Wrong low WRAM: {key}')
            native = dict(kind='low-wram', receipt=ref['source'], corroboratedBy=path, retained=False,
                          firstFrame=0, lastFrame=inputs,
                          sceneSha256=scene)
        else:
            # Basic Movements only matched the old player trace, starting at 1.
            trace = sha(ref['from_one'])
            require(trace == sha(data['matchedTraceCrlfByFirstFrame']['1']), path)
            native = dict(kind='player', receipt=ref['source'], corroboratedBy=path,
                          firstFrame=1, lastFrame=inputs, traceSha256=trace)
            checks.append(run('component', 'XSharp.Tests/X2StageOpeningTests.cs', 'READY startup'))
        if 'trace_sha256' in ref:
            trace = sha(ref['trace_sha256'])
            require(trace == sha(data['matchedTraceCrlfByFirstFrame']['0']), path)
            native['traceSha256'] = trace
            checks.extend(x2_motion(root, ref['source'], key, inputs, trace))
        elif 'scene_sha256' in ref:
            checks.append(run('component', 'XSharp.Tests/PairedMovieClockTests.cs',
                              'paired dispatch clock or bounded prefix'))
        record(index, key, game, rom, ref['core'], inputs, native, *checks)
    require(not captures, 'Unexpected Linux capture')
    sea = linux['seaCanthller']
    trace = sea['matches']['scene.csv']
    require(trace['rows'] == sea['samples'] == sea['inputs'] + 1, path)
    record(index, sea['movieSha256'], 'x2', linux['romSha1']['X2'], linux['core'], sea['inputs'],
           dict(kind='scene-csv', receipt=path, firstFrame=0, lastFrame=sea['inputs'],
                traceSha256=sha(trace['referenceCrlfSha256'])),
           run('component', 'XSharp.Tests/SeaCanthllerRouteTests.cs', 'measured steering and exit'))


def x2_motion(root, source, key, inputs, trace):
    # Select the post-camera-fix audits, keeping externally supplied cadence separate.
    prefix = Path(source).stem.split('-')[0]
    if prefix in ('gap', 'stag'):
        for mode, assisted in [('autonomous', False), ('cadence-diagnostic', True)]:
            path = PARITY + f'{prefix}-camera-request-fix-{mode}-audit.json'
            audit = read(root / path)
            require(sha(audit['movie_sha256']) == key and sha(audit['original_frames_sha256']) == trace
                    and audit['reference_cadence_assistance'] is assisted and audit['input_results'] == inputs
                    and audit['compared_states'] == inputs + 1, path)
            joint = audit['metrics']['joint']
            yield run('assisted' if assisted else 'uncorrected', 'tools/parity/audit_movie_motion.py',
                      'position and stored velocity', path, firstFrame=0, lastFrame=inputs,
                      exactMotionInputs=joint['exact_input_results'], firstMotionDifference=joint['first_difference'])
        return
    path = PARITY + 'gator-capsule-baseline.json'
    report = read(root / path)
    require(sha(report['movieSha256']) == key and report['movieInputFrames'] == inputs
            and sha(report['referenceSha256']) == trace and report['timingAssistance']['enabled'] is False, path)
    yield run('uncorrected', 'tools/XSharp.MovieParity/Program.cs', 'aligned gameplay suffix', path,
              firstFrame=report['firstComparedFrame'], lastFrame=report['lastComparedFrame'],
              firstMotionDifference=report['firstDifference'])


def sources(root=ROOT):
    index = {}
    x1_sources(index, root)
    x23_sources(index, root)
    for source in index.values():
        for entry in source['managed']:
            for path in (entry['source'], entry['receipt']):
                if path:
                    require((root / path).is_file(), f'Missing evidence source: {path}')
    require((root / INPUT_CHECK).is_file(), INPUT_CHECK)
    return index


def registrations(root=ROOT):
    # The independent verifier owns replay and complete-state validation.
    # An offline cross-reference alone must never mark a movie as passed.
    reports = {}
    for path in read(root / REGISTRY)['references']:
        require(Path(path).as_posix() == path and path.startswith('docs/') and '..' not in Path(path).parts, path)
        report = read(root / path)
        key = sha(report['movieSha256'])
        require(key not in reports and report['fullSceneParityPassed'] is True and report['complete'] is True
                and report['assisted'] is False and report['unmapped'] == [], path)
        reports[key] = dict(path=path, game=report['game'], inputs=report['inputs'], movie=report['movie'])
    return reports


def project(identities, evidence, registry):
    movies = []
    observed = set()
    for identity in sorted(identities, key=lambda m: (m['game'], m['movie'].casefold())):
        key = sha(identity['movieSha256'])
        require(key not in observed, f'Duplicate movie content: {key}')
        observed.add(key)
        identity = {field: identity[field] for field in IDENTITY}
        inputs = identity['inputs']
        require(type(inputs) is int and inputs > 0 and identity['platform'] == 'SNES'
                and GAMES_BY_SHA1.get(identity['romSha1']) == identity['game'], f'Invalid identity: {key}')
        source = evidence.get(key, {})
        native, checks = source.get('native'), source.get('managed', [])
        if native:
            require(all(identity[k] == source[k] for k in ('inputs', 'core', 'game', 'romSha1')),
                    f'Native identity mismatch: {key}')
            for item in [native, *checks]:
                if item['kind'] in ('component', 'events'):
                    continue
                first, last = item['firstFrame'], item['lastFrame']
                require(type(first) is type(last) is int and 0 <= first <= last <= inputs, f'Invalid range: {key}')
                difference = item.get('firstMotionDifference')
                require(difference is None or first <= difference <= last, f'Invalid difference: {key}')
        registration = registry.get(key)
        if registration:
            require(all(identity[k] == registration[k] for k in ('inputs', 'game', 'movie')),
                    f'Registry identity mismatch: {key}')
        level = max([c['kind'] for c in checks], key=LEVELS.index, default='trace' if native else 'input')
        movies.append(dict(**identity, coverage=level, native=native, managed=checks,
                           registration=registration['path'] if registration else None))
    require(movies, 'No BK2 movies found')
    total = sum(movie['inputs'] for movie in movies)
    return dict(schema=1, inputCheck=INPUT_CHECK, registry=REGISTRY, movieCount=len(movies),
                inputs=total, statesIncludingStarts=total + len(movies),
                byGame=dict(Counter(m['game'] for m in movies)),
                byCoverage=dict(Counter(m['coverage'] for m in movies)),
                registered=sum(m['registration'] is not None for m in movies), movies=movies)


def inventory(movies, root=ROOT):
    paths = (p for p in movies.iterdir() if p.is_file() and p.suffix.lower() == '.bk2')
    movies = [inspect_movie(path) for path in paths]
    require(movies, 'No BK2 movies found')
    return project(movies, sources(root), registrations(root))


def markdown(report):
    lines = [
        '# BK2 coverage by recording', '',
        f"{report['movieCount']} files, {report['inputs']:,} inputs, "
        f"{report['statesIncludingStarts']:,} states counting each start. "
        f"**{report['registered']} [registered whole-scene references](verified-movies.md).**",
        '',
        'The [machine-readable inventory](movie-coverage.json) joins original file SHA-256 values, ROM revisions,',
        'core headers and input counts to selected historical receipts and regression sources. This offline index',
        'runs no emulator or XSharp host. A registration still requires the independent verified-movies replay.',
        '',
        '* **Input** counts controller lines. The [managed importer](../../XSharp.Tests/DemoMovieTests.cs) has',
        '  a separate corpus test. A dash means no reviewed native receipt was linked.',
        '* **Trace** covers selected native observations. Low WRAM covers 8 KiB. Queue events are sparse.',
        '* **Component** checks isolated behavior. **Assisted** uses recorded timing.',
        '* **Uncorrected** uses no ongoing state or timing correction. It can start with alignment, depend on',
        '  earlier clips, skip domains or diverge. All ranges are inclusive local samples, with 0 before input 1.',
        '  Ranges identify inspected windows. A match across the window requires checking the linked metrics.',
        '  The first reported motion mismatch appears in parentheses where a report provides it.',
        '',
        'The JSON marks retained low WRAM with repository paths and lists external captures by digest.',
        'The savestate flag comes from the header. A missing flag alone cannot identify a boot method.',
        'In a chain, add the segment offset to a local frame to obtain the comparison frame.',
        '',
        '| Game | Recording | Inputs | Native receipt | Managed evidence |',
        '| --- | --- | ---: | --- | --- |',
    ]

    def link(entry, key):
        name = entry['kind']
        if 'firstFrame' in entry:
            name += f" {entry['firstFrame']}..{entry['lastFrame']}"
        if entry.get('firstMotionDifference') is not None:
            name += f" (difference at {entry['firstMotionDifference']})"
        target = entry.get(key) or entry['source']
        link_path = target.removeprefix(PARITY) if target.startswith(PARITY) else '../../' + target
        return f'[{name}]({link_path})'

    for movie in report['movies']:
        native = link(movie['native'], 'receipt') if movie['native'] else '-'
        checks = ', '.join(link(check, 'receipt') for check in movie['managed'])
        title = Path(movie['movie']).stem.replace('|', r'\|')
        lines.append(f"| {movie['game'].upper()} | {title} | {movie['inputs']} | {native} | {checks or 'input'} |")
    lines.extend([
        '', '## Reproduce', '',
        'Use a dedicated directory of supported USA trilogy recordings. Each row identifies the complete BK2',
        'by hash. A renamed file can still link to historical evidence. The registry also requires the exact name.',
        'Review file names before publishing. Controller data, savestates, authors and absolute paths stay local.',
        '',
        '```powershell',
        'python -B tools/parity/movie_coverage.py --movies "$env:XSHARP_TEST_MOVIES" --check',
        'python -B tools/parity/movie_coverage.py --movies "$env:XSHARP_TEST_MOVIES" --output docs/parity',
        '```', '',
    ])
    return '\n'.join(lines)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--movies', type=Path, required=True)
    parser.add_argument('--output', type=Path, help='Directory for both generated files')
    parser.add_argument('--check', action='store_true', help='Reject changes without writing the inventory')
    args = parser.parse_args()
    if not args.output and not args.check:
        parser.error('Choose --output DIR to generate the index or --check to compare it')
    output = args.output or ROOT / PARITY
    report = inventory(args.movies)
    files = {'movie-coverage.json': json.dumps(report, indent=2) + '\n', 'movie-coverage.md': markdown(report)}
    if args.check:
        for name, content in files.items():
            if (output / name).read_text(encoding='utf-8') != content:
                raise SystemExit(f'Stale {name}. Check the corpus, receipts and registration list.')
    else:
        output.mkdir(parents=True, exist_ok=True)
        for name, content in files.items():
            (output / name).write_text(content, encoding='utf-8', newline='\n')
    print(json.dumps({k: v for k, v in report.items() if k != 'movies'}))


if __name__ == '__main__':
    main()
