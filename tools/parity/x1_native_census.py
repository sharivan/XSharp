"""Rebuild candidate X1 identities solely from the sampled native scheduler.

No managed traces, visibility tests, actor mappings or verified-movie entries
feed this scan. An occupied run is evidence at sample boundaries, not proof
that a particular object lived continuously between those boundaries.
"""
import argparse
import gzip
import hashlib
import json
from pathlib import Path
from zipfile import ZipFile

from movie_identity import inspect_movie
from verified_movies import ROOT, digest, require, unique_fields


MANIFEST = Path(__file__).resolve().parents[2] / 'docs/parity/x1-native-census.json'
REVISION = 'C65216760BA99178100A10D98457CF11496C2097'
FRAME_BYTES = 0x2000
SOURCES = (('x1-intro/1.json', '1'), ('x1-intro/3.json', '3'),
           ('iceless/native/metadata.json', None),
           ('x1-collision-regression/native-metadata.json', None))

# Physical banks, not the order or multiplicity of calls during a sweep.
# See docs/parity/x1-native-census.md for the revision and scope limits.
BANKS = (
    ('final', 0x0C38, 3, 32),
    ('auxiliary', 0x0C98, 12, 32),
    ('vehicle', 0x0E18, 1, 80),
    ('enemy', 0x0E68, 15, 64),
    ('shot', 0x1228, 8, 64),
    ('child', 0x1428, 8, 64),
    ('item', 0x1628, 16, 48),
    ('effect', 0x1928, 31, 32),
    ('event', 0x1D08, 16, 16),
)
SLOTS = {base + k * size: (bank, size) for bank, base, count, size in BANKS for k in range(count)}

# Only annotations. Unknown selectors remain in the census.
SELECTORS = {
    'final': {0}, 'auxiliary': {1}, 'enemy': {0x16, 0x17, 0x22, 0x27, 0x36, 0x3D},
    'shot': {0, 1, 3}, 'child': {0x0D, 0x27}, 'item': {1, 8, 0x0B},
    'effect': {2, 9, 0x0B, 0x10, 0x1F, 0x22, 0x25, 0x31},
    'event': {0, 0x11, 0x15, 0x18, 0x1B},
}


def read_json(path):
    return json.loads(path.read_text(encoding='utf-8-sig'), object_pairs_hook=unique_fields)


def identity(address, selector, first):
    return f'{SLOTS[address][0]}:{address:04X}:{selector:02X}@{first}'


def add_actor(frame, address, selector, first):
    name = identity(address, selector, first)
    frame['entities'].append(name)
    if SLOTS[address][0] == 'event' and selector in SELECTORS['event']:
        # Logical events have no sprite animation or health. The highway
        # light has a scan gap in place of a position and still has a wait.
        for field in ('nonAnimated', 'noHealth'):
            frame.setdefault(field, []).append(name)
        if selector == 0x11:
            frame.setdefault('nonSpatial', []).append(name)


def empty_inventory(inputs, movie_sha):
    return dict(game='x1', movieSha256=movie_sha, inputs=inputs,
                frames=[dict(frame=i, entities=[]) for i in range(inputs + 1)])


def expand(report):
    """Recover all sampled identity sets from the published inclusive intervals."""
    inventory = empty_inventory(report['inputs'], report['movieSha256'])
    occupied_until = {}
    for slot, code, first, last in sorted(report['runs'], key=lambda r: (r[0], r[2])):
        address, selector = int(slot, 16), int(code, 16)
        require(address in SLOTS and slot == f'{address:04X}' and 0 <= selector <= 255
                and code == f'{selector:02X}', 'Invalid physical slot or selector')
        require(type(first) is int and type(last) is int
                and occupied_until.get(address, -1) < first <= last <= report['inputs'],
                'Overlapping or out-of-range slot interval')
        occupied_until[address] = last
        for i in range(first, last + 1):
            add_actor(inventory['frames'][i], address, selector, first)
    return inventory


def controls(data, live):
    # Level and global latches are state. They do not allocate a second actor.
    signal = data[0x1F3B]
    owner = None
    if signal == 6:
        owners = [identity(a, 0x0B, run[2]) for a, run in live.items()
                  if SLOTS[a][0] == 'item' and data[a + 10] == 0x0B
                  and data[a + 2] == 6 and data[a + 11] & data[0x1F9C]]
        require(len(owners) == 1, 'Heart signal without a unique sampled acquisition owner')
        owner = owners[0]
    return dict(playerPhase=data[0xBA9], cameraPhase=data[0x1E49], checkpoint=data[0x1F81],
                resources=list(data[0x1F08:0x1F0B]), equipment=data[0x1F99], capacity=data[0x1F9A],
                heartMask=data[0x1F9C], heartPhase=signal, heartOwner=owner,
                holdMask=sum(1 << n for n in range(6) if data[0x1F13 + n]), serviceHeld=bool(data[0x1F19]))


def measure(scene, inputs, movie_sha):
    require(type(inputs) is int and inputs >= 0 and len(scene) == FRAME_BYTES * (inputs + 1),
            'Expected frame zero and exactly one 8 KiB state per input')
    inventory = empty_inventory(inputs, movie_sha)
    active = {bank: 0 for bank, *_ in BANKS}
    runs, vacant_writes, changes, restarts, inactive = [], [], [], [], []
    live = {}
    unknown = set()
    controller_changes, last = [], {}
    previous = None
    retained = blocked = zero = phase_zero = holds = 0
    for i, frame in enumerate(inventory['frames']):
        data = scene[i * FRAME_BYTES:(i + 1) * FRAME_BYTES]
        if previous and previous[0xB9C] == data[0xB9C]:
            holds += 1
        storage = hashlib.sha256()
        stale, reserved = [], []
        for address, (bank, size) in SLOTS.items():
            record = data[address:address + size]
            status, phase, selector = record[0], record[1], record[10]
            if not status:
                live.pop(address, None)
                # Preserve every inactive byte, including the first word
                # used by allocators, fractions, old links and velocities.
                storage.update(address.to_bytes(2, 'little'))
                storage.update(record)
                if phase:
                    blocked += 1
                    reserved.append(f'{address:04X}')
                elif any(record):
                    retained += 1
                    stale.append(f'{address:04X}')
                else:
                    zero += 1
                if previous and not previous[address]:
                    old = previous[address:address + size]
                    if old != record:
                        offsets = [k for k in range(size) if old[k] != record[k]]
                        vacant_writes.append([i, f'{address:04X}', f'{selector:02X}', offsets])
                continue

            active[bank] += 1
            phase_zero += phase == 0
            if selector not in SELECTORS.get(bank, ()):
                unknown.add(f'{bank}/{selector:02X}')
            if address in live and previous[address + 10] != selector:
                changes.append([i, f'{address:04X}'])
                del live[address]
            elif address in live and previous[address + 1] and not phase:
                # Retain the run but disclose the possible reset/reuse.
                restarts.append([i, f'{address:04X}'])
            if address not in live:
                live[address] = [f'{address:04X}', f'{selector:02X}', i, i]
                runs.append(live[address])
            live[address][3] = i
            add_actor(frame, address, selector, live[address][2])
        inactive.append(dict(frame=i, sha256=storage.hexdigest(), retained=stale, blocked=reserved))
        current = controls(data, live)
        if current != last:
            delta = {k: v for k, v in current.items() if k not in last or last[k] != v}
            controller_changes.append(dict(frame=i, **delta))
            last = current
        previous = data

    report = dict(complete=False, movieSha256=movie_sha, inputs=inputs,
                  sceneSha256=hashlib.sha256(scene).hexdigest(),
                  candidateSha256=digest(inventory), inactiveSha256=digest(inactive),
                  occupied=sum(active.values()), activeByBank=active, phaseZero=phase_zero,
                  retained=retained, zero=zero, blocked=blocked, repeatedLogic=holds,
                  unclassified=sorted(unknown), selectorChanges=changes, phaseRestarts=restarts,
                  controls=controller_changes, vacantWrites=vacant_writes, runs=runs)
    require(expand(report) == inventory, 'Run intervals lost an original identity')
    return report, dict(complete=False, inventory=inventory, inactive=inactive)


def word(data, address):
    return int.from_bytes(data[address:address + 2], 'little')


def origins(report, scene, events):
    """Corroborate runs after enumeration. No table row can create or drop an ID."""
    require([r['index'] for r in events] == list(range(len(events))), 'Bad stage event indices')
    placements = {}
    markers = mounted = attached = detached = 0
    for slot, code, first, last in report['runs']:
        address, selector = int(slot, 16), int(code, 16)
        bank = SLOTS[address][0]
        if bank not in ('item', 'enemy', 'event') and (bank, selector) != ('effect', 0x1F):
            continue
        name = identity(address, selector, first)
        for i in range(first, last + 1):
            base = i * FRAME_BYTES
            start = base + address
            phase, parameter = scene[start + 1], scene[start + 11]
            pointer = word(scene, start + 12)
            if bank == 'effect':
                # $82:F49B uses +$0C as the parent address until launch.
                if phase == 4:
                    detached += 1
                else:
                    require(phase in (0, 2) and SLOTS.get(pointer, (None,))[0] == 'enemy'
                            and scene[base + pointer] and scene[base + pointer + 10] == 0x22,
                            f'{name} has no sampled Bee Blader at {i}')
                    attached += 1
                continue
            if bank == 'enemy' and selector == 0x17 and parameter & 128:
                # +$0C can retain an unrelated placement. Check both +$33
                # links and the parent's mount flag before assigning the role.
                parent = word(scene, start + 51)
                owner = base + parent
                require(SLOTS.get(parent, (None,))[0] == 'enemy' and scene[owner]
                        and scene[owner + 10] == 0x16 and scene[owner + 53] == 1
                        and word(scene, owner + 51) == address, f'Broken mount link for {name} at {i}')
                mounted += 1
                continue
            # Dynamic drops, deck, light and patch edit do not gain an
            # admission record even when +$0C happens to be aligned.
            if not (bank == 'enemy' and selector in SELECTORS['enemy']
                    or bank == 'event' and selector in (0, 0x15, 0x18)
                    or bank == 'item' and (selector == 0x0B or selector == 1 and parameter & 128)):
                continue
            index, remainder = divmod(pointer - 0xFA02, 5)
            require(not remainder and 0 <= index < len(events), f'Invalid placement for {name} at {i}')
            event = events[index]
            role = {'enemy': 3, 'event': 2, 'item': 0}[bank]
            require((event['type'], event['id'], event['subtype']) == (role, selector, parameter)
                    and placements.setdefault(name, index) == index, f'Placement mismatch for {name} at {i}')
            if not phase:
                require((word(scene, start + 5), word(scene, start + 8)) == (event['x'], event['y']),
                        f'Initial marker mismatch for {name} at {i}')
                markers += 1
    return dict(stageEventsSha256=digest(events), placements=placements, pendingMarkers=markers,
                mountedCannon=mounted, attachedRotor=attached, detachedRotor=detached)


def corroborate(root, report, scene):
    stage = scene[0x1F7A]
    require(set(scene[0x1F7A::FRAME_BYTES]) == {stage}, 'Expected a single stage')
    path = root / 'XSharp.LevelSandbox/Assets/Levels/X1' / f'{stage:02X}.xlevel'
    with ZipFile(path) as package:
        require(package.namelist().count('events/native.json') == 1, 'Expected one native event table')
        events = json.loads(package.read('events/native.json'), object_pairs_hook=unique_fields)
    return dict(stage=stage, **origins(report, scene, events))


# Read-only capture.lua columns after frame and lag. Positive widths are
# unsigned and -2 is signed 16-bit. Include fields of the inactive vehicle.
TRACE_COLUMNS = (
    (0x1F7A, 1), (0x1F81, 1), (0xBAC, 3), (0xBAF, 3), (0xBC2, -2), (0xBC4, -2),
    (0xBAA, 1), (0xBAB, 1), (0xBCF, 1), (0xBA6, 2), (0x1E4D, 2), (0x1E50, 2),
    (0xE18, 1), (0xE1C, 3), (0xE1F, 3), (0xE32, -2), (0xE34, -2), (0xE1A, 1),
    (0xE1B, 1), (0xE22, 1), (0xE3F, 1), (0xE2C, 1), (0xE2F, 1), (0xE44, 1),
    (0xB9C, 1), (0xB9E, 1), (0xE43, 1),
)


def verify_trace(trace, scene, expected_sha):
    require(hashlib.sha256(trace).hexdigest() == expected_sha.lower(), 'Native trace digest mismatch')
    header, *rows = trace.splitlines()
    require(header.startswith(b'frame,lag,') and len(rows) * FRAME_BYTES == len(scene),
            'Native trace does not cover the scene')
    for i, row in enumerate(rows):
        frame, lag, *values = map(int, row.split(b','))
        base = i * FRAME_BYTES
        expected = [int.from_bytes(scene[base + offset:base + offset + abs(width)], 'little', signed=width < 0)
                    for offset, width in TRACE_COLUMNS]
        require(frame == i and lag in (0, 1) and values == expected, f'Trace and WRAM disagree at sample {i}')


def metadata(root, source):
    filename, intro = source
    meta = read_json(root / 'docs/parity' / filename)
    if intro:
        meta = meta['source']
    require(meta['rom_sha1'] == REVISION and meta['core'] == 'BSNESv115+'
            and meta['scene_bytes_per_frame'] == FRAME_BYTES
            and type(meta['frames']) is int and meta['frames'] > 0
            and Path(meta['movie']).name == meta['movie'] and meta['movie'].endswith('.bk2'),
            'Expected an X1 USA Rev 1 capture')
    return meta


def verify_movie(path, meta):
    movie = inspect_movie(path)
    require(movie['movieSha256'] == meta['movie_sha256'].lower()
            and movie['romSha1'] == meta['rom_sha1'] and movie['core'] == meta['core']
            and movie['game'] == 'x1' and movie['startsFromSavestate']
            and movie['inputs'] == meta['frames'], 'BK2 does not match the native capture')


def inspect(root, source, captures, movies=None):
    filename, intro = source
    meta = metadata(root, source)
    if movies is not None:
        verify_movie(movies / meta['movie'], meta)
    if intro:
        directory = captures / intro
        require(read_json(directory / 'metadata.json') == meta, 'Intro capture metadata mismatch')
        verify_movie(directory / 'source.bk2', meta)
        scene = (directory / 'scene.bin').read_bytes()
        trace = (directory / 'frames.csv').read_bytes()
    else:
        path = root / 'docs/parity' / filename
        prefix = path.name.removesuffix('metadata.json')
        scene = gzip.decompress(path.with_name(prefix + 'scene.bin.gz').read_bytes())
        trace = path.with_name(prefix + 'frames.csv').read_bytes()
    require(hashlib.sha256(scene).hexdigest() == meta['scene_sha256'].lower(), 'Native scene digest mismatch')
    verify_trace(trace, scene, meta['trace_sha256'])
    report, details = measure(scene, meta['frames'], meta['movie_sha256'].lower())
    report['origins'] = corroborate(root, report, scene)
    return dict(movie=meta['movie'], traceSha256=meta['trace_sha256'].lower(), **report), details


def render(manifest):
    # Keep each interval or inactive transition on a single reviewable line.
    lines = ['{']
    for key, value in manifest.items():
        if key != 'captures':
            lines.append(f'  "{key}": {json.dumps(value)},')
    lines.append('  "captures": [')
    cases = []
    for report in manifest['captures']:
        fields = []
        for key, value in report.items():
            if key in ('runs', 'vacantWrites', 'controls') and value:
                text = '[\n        ' + ',\n        '.join(map(json.dumps, value)) + '\n      ]'
            else:
                text = json.dumps(value)
            fields.append(f'      "{key}": {text}')
        cases.append('    {\n' + ',\n'.join(fields) + '\n    }')
    return '\n'.join(lines) + '\n' + ',\n'.join(cases) + '\n  ]\n}\n'


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--movies', type=Path, required=True, help='Directory containing the four BK2s')
    parser.add_argument('--captures', type=Path, required=True, help='Directory containing Intro captures 1 and 3')
    parser.add_argument('--frames', type=Path, help='Optional private diagnostic directory')
    action = parser.add_mutually_exclusive_group(required=True)
    action.add_argument('--check', action='store_true', help='Compare against the published native census')
    action.add_argument('--output', type=Path, help='Write a new partial census for review')
    args = parser.parse_args()
    cases, diagnostics = zip(*(inspect(ROOT, s, args.captures, args.movies) for s in SOURCES))
    manifest = dict(schema='x1-native-census-v1', game='x1', romSha1=REVISION, core='BSNESv115+',
                    complete=False, wholeSceneParity=False, captures=list(cases))
    if args.check:
        require(digest(read_json(MANIFEST)) == digest(manifest), 'Native census drift')
    else:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(render(manifest), encoding='utf-8', newline='\n')
    if args.frames:
        args.frames.mkdir(parents=True, exist_ok=True)
        for case, details in zip(cases, diagnostics):
            name = case['movieSha256'] + '.diagnostic.json'
            (args.frames / name).write_text(json.dumps(details) + '\n', encoding='utf-8', newline='\n')
    for case in cases:
        print(f"{case['movie']} | {case['inputs'] + 1} samples | {case['occupied']} occupied records | "
              f"{len(case['runs'])} runs | {len(case['vacantWrites'])} inactive changes")
    print('Native sample census only. Whole-scene parity remains unverified.')


if __name__ == '__main__':
    main()
