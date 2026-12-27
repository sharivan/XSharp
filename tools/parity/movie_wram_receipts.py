"""Verify original BK2 low-WRAM captures offline. No emulator or game host is run.

Supply --movies DIR and repeat --captures DIR for individual capture directories
or their immediate parent. Use --output FILE to generate the public digest list,
--check to regenerate it in memory, or --movie FILE --check for one local pair.
The coverage index identifies retained sources and the expected corpus. Keep
alternate runs in separate roots. The scene hash covers uncompressed 8192-byte
WRAM samples at 0..N. The trace hash covers the raw CSV, including lag flags
and original line endings. Neither hash attests to a managed replay.
"""
import argparse
import gzip
from hashlib import sha256
import json
from pathlib import Path

from linux_wram_reference import FIELDS, SIZE, memory_fields
from movie_coverage import read, sha
from movie_identity import inspect_movie
from verified_movies import ROOT, require


RECEIPT = 'docs/parity/movie-wram-receipts.json'
PUBLIC = ('movieSha256', 'game', 'romSha1', 'core', 'emuVersion', 'startsFromSavestate', 'inputs')
X1_FIELDS = ('frame,lag,stage,checkpoint,x,y,vx,vy,state,substate,health,rng,camera_x,camera_y,vehicle,'
             'vehicle_x,vehicle_y,vehicle_vx,vehicle_vy,vehicle_state,vehicle_substate,vehicle_flags,'
             'vehicle_health,vehicle_animation_cursor_low,vehicle_frame,vehicle_timer,logic_counter,'
             'video_counter,vehicle_contacts').split(',')


def x1_fields(data):
    """Decode the columns in MMX1_RideArmor_Capture.lua, including the fixed vehicle slot."""
    def word(pos, size=2, signed=False):
        return int.from_bytes(data[pos:pos + size], 'little', signed=signed)

    return [data[0x1F7A], data[0x1F81], word(0xBAC, 3), word(0xBAF, 3), word(0xBC2, 2, True),
            word(0xBC4, 2, True), data[0xBAA], data[0xBAB], data[0xBCF], word(0xBA6), word(0x1E4D),
            word(0x1E50), data[0xE18], word(0xE1C, 3), word(0xE1F, 3), word(0xE32, 2, True),
            word(0xE34, 2, True), data[0xE1A], data[0xE1B], data[0xE22], data[0xE3F], data[0xE2C],
            data[0xE2F], data[0xE44], data[0xB9C], data[0xB9E], data[0xE43]]


def expect(obj, **fields):
    for k, v in fields.items():
        require(type(obj.get(k)) is type(v) and obj[k] == v, f'Unexpected capture field {k}')


def metadata(path, identity):
    doc = read(path)
    count, game = identity['inputs'], identity['game']
    expect(doc, rom_sha1=identity['romSha1'])
    require(sha(doc['movie_sha256']) == identity['movieSha256'], 'Wrong BK2 in capture')
    if game == 'x1':
        expect(doc, core=identity['core'], frames=count, scene_bytes_per_frame=SIZE)
        for key, value in [('first_frame', 0), ('last_frame', count), ('first_captured_frame', 0)]:
            if key in doc:
                expect(doc, **{key: value})
        return 'scene.bin', sha(doc['scene_sha256']), sha(doc['trace_sha256'])
    expect(doc, input_frames=count, first_captured_frame=0)
    expect(doc['header'], Core=identity['core'], SHA1=identity['romSha1'], Platform='SNES',
           emuVersion=identity['emuVersion'])
    start = doc['header'].get('StartsFromSavestate', 'False')
    require(isinstance(start, str) and start.lower() == str(identity['startsFromSavestate']).lower(),
            'Capture start differs from BK2')
    scene = doc['scene_memory']
    expect(scene, file='scene-memory.bin', layout=f'{game}-usa-low-wram-v1', frame_count=count + 1,
           bytes_per_frame=SIZE, first_frame=0, first_address=0, domain='WRAM')
    return scene['file'], sha(scene['sha256']), sha(doc['trace_sha256'])


def measure(path, identity, linux=None):
    name, scene_hash, trace_hash = metadata(path, identity)
    prefix = path.name.removesuffix('metadata.json')
    raw = path.with_name(prefix + 'frames.csv').read_bytes()
    require(sha256(raw).hexdigest() == trace_hash, 'CSV digest mismatch')
    if linux:
        require(sha256(raw.replace(b'\r\n', b'\n')).hexdigest() == sha(linux['traceLfSha256']),
                'CSV conflicts with independent Linux capture')
    lines = raw.decode('ascii').splitlines()
    game, count = identity['game'], identity['inputs'] + 1
    fields = X1_FIELDS if game == 'x1' else FIELDS
    require(len(lines) == count + 1 and lines[0].split(',') == fields, 'Wrong CSV length or columns')
    payload = path.with_name(prefix + name)
    packed = payload.with_suffix('.bin.gz')
    require(payload.is_file() != packed.is_file(), 'Missing or ambiguous low WRAM file')
    digest = sha256()
    with (payload.open('rb') if payload.is_file() else gzip.open(packed, 'rb')) as stream:
        for i, line in enumerate(lines[1:]):
            block = stream.read(SIZE)
            require(len(block) == SIZE, f'Incomplete low WRAM at frame {i}')
            digest.update(block)
            row = line.split(',')
            require(len(row) == len(fields) and row[0] == str(i) and row[1] in ('0', '1'),
                    f'Invalid frame or lag flag at {i}')
            values = x1_fields(block) if game == 'x1' else memory_fields(game.upper(), block)
            require(row[2:] == list(map(str, values)), f'CSV differs from low WRAM at frame {i}')
        require(not stream.read(1), 'Trailing low WRAM bytes')
    require(digest.hexdigest() == scene_hash, 'Low WRAM digest mismatch')
    return scene_hash, trace_hash


def sources(root):
    doc = read(root / 'docs/parity/movie-coverage.json')
    index = {sha(row['movieSha256']): row for row in doc['movies']}
    require(index and len(index) == len(doc['movies']) == doc['movieCount'], 'Duplicate or missing movie ID')
    recordings = read(root / 'docs/parity/cloud-reviews/linux-wram.json')['recordings']
    linux = {sha(row['movieSha256']): row for row in recordings}
    require(len(linux) == len(recordings), 'Duplicate Linux source')
    return index, linux


def locations(directories):
    paths = {}
    for folder in directories:
        own = folder / 'metadata.json'
        files = [own] if own.is_file() else list(folder.glob('*/metadata.json'))
        require(files, 'Missing capture metadata')
        for path in files:
            key = sha(read(path)['movie_sha256'])
            require(key not in paths or paths[key] == path, f'Duplicate capture for {key}')
            paths[key] = path
    return paths


def project(index, linux, hashes):
    """Only public identity fields and measured digests can enter the receipt."""
    require(index.keys() == hashes.keys(), 'Local BK2 set differs from coverage')
    rows = []
    for key in sorted(index):
        entry = index[key]
        native = entry['native'] or {}
        scene, trace = hashes[key]
        if native.get('kind') == 'low-wram':
            require(scene == sha(native['sceneSha256']), f'WRAM conflicts with coverage for {key}')
            if 'traceSha256' in native:
                require(trace == sha(native['traceSha256']), f'CSV conflicts with coverage for {key}')
        if key in linux:
            require(scene == sha(linux[key]['lowWramSha256']), f'WRAM conflicts with Linux for {key}')
        rows.append(dict(**{field: entry[field] for field in PUBLIC}, states=entry['inputs'] + 1,
                         sceneSha256=sha(scene), traceSha256=sha(trace)))
    inputs = sum(row['inputs'] for row in rows)
    return dict(schema=1, scope='Native low WRAM and CSV labels only', domain='WRAM',
                firstAddress=0, bytesPerFrame=SIZE, firstFrame=0, movieCount=len(rows),
                inputs=inputs, statesIncludingStarts=inputs + len(rows), movies=rows)


def render(report):
    return json.dumps(report, indent=2, allow_nan=False) + '\n'


def read_manifest(path, root=ROOT):
    """Validate public coverage links and canonical formatting without private captures."""
    doc = read(path)
    hashes = {row['movieSha256']: (row['sceneSha256'], row['traceSha256']) for row in doc['movies']}
    report = project(*sources(root), hashes)
    require(path.read_text(encoding='utf-8') == render(report), 'Noncanonical or stale WRAM receipt')
    return report


def collect(movies, directories, root=ROOT, *, single=False):
    index, linux = sources(root)
    paths = locations(directories)
    if not single:
        require(paths.keys() <= index.keys(), 'Unrecognized capture source')
    archives = [movies] if single else (p for p in movies.iterdir() if p.is_file() and p.suffix.lower() == '.bk2')
    hashes = {}
    for archive in archives:
        identity = inspect_movie(archive)
        key = identity['movieSha256']
        require(key not in hashes, f'Duplicate BK2 for {key}')
        require(key in index, f'Unknown BK2 for {key}')
        entry = index[key]
        expect(identity, **{k: entry[k] for k in (*PUBLIC, 'platform')})
        native = entry['native'] or {}
        path = paths.get(key)
        # A single explicit pair must validate the supplied capture, even if a retained one exists.
        if path is None and native.get('retained') and not (single and directories):
            path = root / native['receipt']
        require(path is not None, f'Missing capture for {key}')
        hashes[key] = measure(path, identity, linux.get(key))
    if single:
        index = {key: index[key] for key in hashes}
    return project(index, linux, hashes)


def main(argv=None, root=ROOT):
    parser = argparse.ArgumentParser(description=__doc__)
    group = parser.add_mutually_exclusive_group(required=True)
    group.add_argument('--movies', type=Path)
    group.add_argument('--movie', type=Path, help='Check one BK2 against its published receipt')
    parser.add_argument('--captures', type=Path, action='append', default=[])
    parser.add_argument('--output', type=Path)
    parser.add_argument('--check', action='store_true')
    args = parser.parse_args(argv)
    if not args.check and (args.movie or not args.output):
        parser.error('Use --check to verify or --movies DIR --output FILE to generate')
    path = args.output or root / RECEIPT
    report = collect(args.movie or args.movies, args.captures, root, single=bool(args.movie))
    if args.movie:
        rows = read_manifest(path, root)['movies']
        require(report['movies'][0] in rows, 'Local capture differs from the published receipt')
    elif args.check:
        require(path.read_text(encoding='utf-8') == render(report), 'Stale WRAM receipt')
    else:
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(render(report), encoding='utf-8', newline='\n')
    print(json.dumps({key: value for key, value in report.items() if key != 'movies'}))


if __name__ == '__main__':
    main()
