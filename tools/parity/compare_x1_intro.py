"""Replay the seven Intro clips and measure frame agreement without realigning after errors."""
import argparse
from collections import Counter, defaultdict
from contextlib import ExitStack
import csv
import gzip
import hashlib
import json
from pathlib import Path
import subprocess

from audit_x1_intro import CLIPS, SIZE, extract
from audit_x1_lifetimes import PLACEMENTS

ROOT = Path(__file__).resolve().parents[2]
LEVEL = ROOT / 'XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel'
HOST = ROOT / 'tools/XSharp.X1MovieParity/bin/Release/net9.0-windows7.0/XSharp.X1MovieParity.exe'
# Type $1A scrolls a background, $3C is a HUD portrait. Neither is a world sprite.
ACTORS = {**PLACEMENTS, 0x12: 'RoadAttackerBody', 0x1B: 'RoadAttackerClamp',
          0x32: 'RoadAttackerPassenger', 0x33: 'Zero'}
RUNS = [('chain', 0, 6), *[(f'local{i}', i, i) for i in range(1, 5)], ('cars', 5, 6),
        *[(f'paced{i}', i, i) for i in (0, 1, 2)], ('paced4', 4, 6)]


def check(ok, message):
    if not ok:
        raise ValueError(message)


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def replay(captures, output):
    startup = subprocess.STARTUPINFO()
    startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
    startup.wShowWindow = 0
    for name, first, last in RUNS:
        mode = '--intro-paced' if name.startswith('paced') else '--intro'
        subprocess.run([str(HOST), mode, str(captures), str(LEVEL), str(output / name), str(first), str(last)],
                       cwd=ROOT, startupinfo=startup, check=True, timeout=600)


def audit_trace(trace, clip, frame, memory):
    check((trace['clip'], trace['frame']) == (clip, frame), 'Out-of-order scene trace')
    entities = trace['entities']
    # Keep logical entities and hidden sprites in the audit even when no
    # native semantic mapping exists. Counts alone never certify their state.
    logical = sum(e['sprite'] is None for e in entities)
    hidden = sum(e['sprite'] is not None and not e['sprite']['Visible'] for e in entities)
    original, actual = Counter(), Counter()
    for i in range(0xE68, 0x1228, 64):
        data = memory[i:i+64]
        if not data[0] or data[10] != 0x36:
            continue
        # $01/$02 are the native phase and subphase. Before initialization
        # the recycled slot still contains stale motion and animation bytes.
        key = (int.from_bytes(data[4:7], 'little') * 256, int.from_bytes(data[7:10], 'little') * 256, data[1])
        if data[1]:
            key += (data[2], int.from_bytes(data[26:28], 'little', signed=True) * 256,
                    int.from_bytes(data[28:30], 'little', signed=True) * 256, data[23] & 127,
                    (data[0x27] & 127) * 65536, bool(data[14] & 128))
        original[key] += 1
    for e in entities:
        if e['type'] != 'Jamminger' or e['MarkedToRemove']:
            continue
        s = e['sprite']
        key = (e['x'], e['y'], e['phase'])
        if e['phase']:
            key += (e['subphase'], s['vx'], s['vy'], s['frame'], s['hp'], s['Visible'])
        actual[key] += 1
    return logical, hidden, bool(original or actual), original == actual


def audit_road_shells(entities, memory):
    # $81:DCD0 copies the chassis integer coordinates, then adjusts Y.
    # $82:80B4 updates the display flag even for an offscreen, live shell.
    original, actual = Counter(), Counter()
    for i in range(0xE68, 0x1228, 64):
        data = memory[i:i+64]
        if data[0] and data[10] == 0x12:
            key = (int.from_bytes(data[4:7], 'little') * 256, int.from_bytes(data[7:10], 'little') * 256,
                   data[23] & 127, bool(data[14] & 128))
            original[key] += 1
    for e in entities:
        if e['type'] == 'RoadAttackerBody' and not e['MarkedToRemove']:
            actual[e['x'], e['y'], e['sprite']['frame'], e['sprite']['Visible']] += 1
    return bool(original or actual), original == actual


def initialized_carriers(memory):
    # $82:FB58 recycles a slot. Its coordinates only become valid when
    # $88:93BA starts the first page, well before the hull is displayed.
    for i in range(0xE68, 0x1228, 64):
        data = memory[i:i+64]
        if data[0] and data[10] == 0x1A and (data[1] or data[2]):
            yield (int.from_bytes(data[4:7], 'little') * 256, int.from_bytes(data[7:10], 'little') * 256)


BUSTERS = {0: 'BusterLemon', 1: 'BusterSemiCharged', 3: 'X1FullCharge'}


def audit_busters(entities, memory):
    # Compare all mapped player shots, including occupied impact slots.
    original = Counter()
    for i in range(0x1228, 0x1428, 64):
        data = memory[i:i+64]
        if data[0] and data[10] in BUSTERS:
            original[BUSTERS[data[10]], int.from_bytes(data[4:7], 'little') * 256,
                     int.from_bytes(data[7:10], 'little') * 256] += 1
    actual = Counter((e['type'], e['x'], e['y']) for e in entities
                     if e['type'] in BUSTERS.values() and not e['MarkedToRemove'])
    return bool(original or actual), original == actual


def audit_road_shots(entities, memory):
    # $82:8358 allocates separately from the 15 enemy slots. An allocated
    # projectile has coordinates immediately, but only phase 2 has velocity.
    original, actual = Counter(), Counter()
    for i in range(0x1428, 0x1628, 64):
        data = memory[i:i+64]
        if not data[0] or data[10] != 0x0A:
            continue
        key = (int.from_bytes(data[4:7], 'little') * 256, int.from_bytes(data[7:10], 'little') * 256, data[1])
        if data[1]:
            # This horizontal projectile only initializes VX, not the old VY.
            key += (int.from_bytes(data[26:28], 'little', signed=True) * 256,)
        original[key] += 1
    for entity in entities:
        if entity['type'] == 'RoadAttackerShot' and not entity['MarkedToRemove']:
            key = (entity['x'], entity['y'], 0 if entity['Spawning'] else 2)
            if not entity['Spawning']:
                key += (entity['sprite']['vx'],)
            actual[key] += 1
    return bool(original or actual), original == actual


# USA Rev 1 $81:82A6. The engine splits $06 into launch and ascent.
# Compare only reviewed dispatch families. An unmapped phase cannot match.
PLAYER_CONTROLLERS = {
    0x00: ('STAND',), 0x02: ('PRE_WALK',), 0x04: ('WALK',),
    0x06: ('JUMP', 'GOING_UP'), 0x08: ('FALL',), 0x0A: ('LAND',),
    0x0E: ('TAKING_DAMAGE',), 0x1E: ('ENCOUNTER_HOLD',)
}


def compare(rows, native, scene, first, last, trace, clip):
    # Frame zero and any aligned start are never scored.
    check([int(r['frame']) for r in rows] == list(range(first, last + 1)), 'Missing or reordered input')
    counts, diff = Counter(), {}
    for a in rows:
        j = int(a['frame'])
        b = native[j]
        frame = memoryview(scene)[j*SIZE:(j+1)*SIZE]
        line = next(trace, None)
        check(line is not None, 'Incomplete scene trace')
        sample = json.loads(line)
        logical, hidden, present, matches = audit_trace(sample, clip, j, frame)
        busters, equal = audit_busters(sample['entities'], frame)
        if busters:
            counts['busterPresent'] += 1
            counts['busterPositions'] += int(equal)
            if not equal:
                diff.setdefault('busterPositions', j)
        carriers = Counter(initialized_carriers(frame))
        if carriers:
            positions = Counter((e['x'], e['y']) for e in sample['entities']
                                if e['type'] == 'RoadAttackerCarrier' and not e['MarkedToRemove'])
            counts['carrierPresent'] += 1
            counts['carrierPosition'] += int(carriers == positions)
            if carriers != positions:
                diff.setdefault('carrierPosition', j)
        shells, equal = audit_road_shells(sample['entities'], frame)
        if shells:
            counts['roadShellsPresent'] += 1
            counts['roadShellsSample'] += int(equal)
            if not equal:
                diff.setdefault('roadShellsSample', j)
        shots, equal = audit_road_shots(sample['entities'], frame)
        if shots:
            counts['roadShotsPresent'] += 1
            counts['roadShotsSample'] += int(equal)
            if not equal:
                diff.setdefault('roadShotsSample', j)
        counts['logicalObservations'] += logical
        counts['hiddenObservations'] += hidden
        if present:
            counts['jammingerPresent'] += 1
            counts['jammingerSample'] += int(matches)
            if not matches:
                diff.setdefault('jammingerSample', j)
        valid = a['alive'] == 'True' and a['state'] not in ('DYING', 'NONE')
        def exact(keys, tolerance=0):
            return valid and all(abs(int(a[k + '65536']) - 256 * b[k]) <= tolerance for k in keys)

        position = exact(('x', 'y'))
        velocity = exact(('vx', 'vy'))
        hp = valid and int(a['hp']) == (b['health'] & 127)
        camera = int(a['cameraX']) == b['camera_x'] and int(a['cameraY']) == b['camera_y']
        controller = valid and a['state'] in PLAYER_CONTROLLERS.get(b['state'], ())
        for key, ok in [('playerController', controller), ('position', position), ('velocity', velocity), ('motion', position and velocity),
                        ('within2px', exact(('x', 'y'), 2*65536)), ('hp', hp), ('camera', camera),
                        ('motionCameraHP', position and velocity and hp and camera),
                        ('rng', int(a['rng']) == b['rng'])]:
            counts[key] += int(ok)
            if not ok:
                diff.setdefault(key, j)
        if not valid:
            diff.setdefault('playerUnavailable', j)

        # Compare multisets of (type, integer X, integer Y), independent of slot order.
        original = Counter()
        for i in range(0xE68, 0x1228, 64):
            kind = ACTORS.get(frame[i+10])
            if frame[i] and kind:
                original[kind, int.from_bytes(frame[i+5:i+7], 'little'), int.from_bytes(frame[i+8:i+10], 'little')] += 1
        actual = Counter()
        for item in filter(None, a['actors'].split(';')):
            kind, x, y = item.split(':')
            if kind in ACTORS.values():
                actual[kind, int(x), int(y)] += 1
        if original or actual:
            counts['actorsPresent'] += 1
            counts['actorPositions'] += int(original == actual)
            counts['actorRoster'] += int(Counter(k for k, _, _ in original.elements()) ==
                                         Counter(k for k, _, _ in actual.elements()))
            if original != actual:
                diff.setdefault('actorPositions', j)
    return dict(first=first, last=last, frames=len(rows), exact=dict(counts), firstMismatch=diff)


def report(captures, output):
    groups = defaultdict(dict)
    for name, first, last in RUNS:
        with (output / name / 'engine.csv').open(encoding='utf-8-sig') as stream:
            current = first
            for row in csv.DictReader(stream):
                clip = int(row['clip'])
                check(first <= clip <= last and clip in (current, current + 1), 'Invalid clip order')
                current = clip
                groups[name].setdefault(clip, []).append(row)
        check(set(groups[name]) == set(range(first, last + 1)), 'Missing clip')
    with ExitStack() as stack:
        traces = {name: stack.enter_context(gzip.open(output / name / 'scene.jsonl.gz')) for name in groups}
        results = score(captures, groups, traces)
        for trace in traces.values():
            check(next(trace, None) is None, 'Extra scene records')
    return dict(level=sha(LEVEL), wholeSceneParity=False, clips=results)


def score(captures, groups, traces):
    results = []
    previous = None
    for i, label in enumerate(CLIPS):
        folder = captures / str(i)
        source = extract(folder, label)['source']
        check(sha(folder / 'source.bk2') == source['movie_sha256'], 'Unexpected movie')
        check(source == json.loads((ROOT / f'docs/parity/x1-intro/{i}.json').read_text())['source'],
              'Capture differs from reviewed reference')
        scene = (folder / 'scene.bin').read_bytes()
        check(previous is None or scene[:SIZE] == previous, 'Discontinuous scene')
        previous = scene[-SIZE:]
        with (folder / 'frames.csv').open(encoding='utf-8-sig') as stream:
            native = [dict((k, int(v)) for k, v in row.items()) for row in csv.DictReader(stream)]
        first, last = (234 if i == 0 else 1), source['frames']
        runs = {}
        for name, by_clip in groups.items():
            if i not in by_clip:
                continue
            runs[name] = compare(by_clip[i], native, scene, first, last, traces[name], i)
        results.append(dict(clip=i, movie=source['movie'], runs=runs))
    return results


def check_regressions(result):
    # Enforce only demonstrated equalities. Never bless a specific mismatch.
    section = result['clips'][3]['runs']['local3']
    check(section['frames'] == 349, 'Expected the complete Jamminger segment')
    for metric in ('motionCameraHP', 'rng', 'actorRoster', 'playerController'):
        expected = section['exact']['actorsPresent'] if metric == 'actorRoster' else section['frames']
        check(expected > 0 and section['exact'][metric] == expected, f'Jamminger regression: {metric}')
    check(section['exact'].get('jammingerPresent') == 142 and section['exact'].get('jammingerSample') == 142,
          f"Jamminger motion, state or image mismatch at {section['firstMismatch'].get('jammingerSample')}")
    tascar = result['clips'][4]['runs']['local4']
    check(tascar['exact'].get('jammingerPresent') == 221 and tascar['exact'].get('jammingerSample') == 221,
          f"TAScar Jamminger mismatch at {tascar['firstMismatch'].get('jammingerSample')}")
    check(tascar['frames'] == 1170, 'Incomplete TAScar segment')
    check(tascar['exact']['actorRoster'] == 1170, 'TAScar mapped actor roster regression')
    check(tascar['exact'].get('roadShotsPresent', 0) > 0, 'Missing TAScar shot observations')
    for metric, first_allowed in [('actorPositions', 582), ('roadShotsSample', 582),
                                  ('roadShellsSample', 582), ('playerController', 582),
                                  ('motionCameraHP', 582), ('rng', 582), ('hp', 635)]:
        check(tascar['firstMismatch'].get(metric, 1171) >= first_allowed, f'TAScar regression: {metric}')
    paced = result['clips'][4]['runs']['paced4']
    check(paced['frames'] == 1170 and paced['exact']['actorRoster'] == 1170,
          'Incomplete paced TAScar actor roster')
    check(paced['exact'].get('roadShellsPresent') == paced['exact'].get('roadShellsSample') == 1090,
          f"Shell position, image or visibility mismatch at {paced['firstMismatch'].get('roadShellsSample')}")
    check(paced['exact'].get('roadShotsPresent') == paced['exact'].get('roadShotsSample') == 429,
          'Paced TAScar shot lifecycle or motion differs')
    for metric in ('hp', 'rng', 'motionCameraHP', 'position', 'velocity', 'camera',
                   'actorPositions', 'playerController'):
        check(paced['exact'].get(metric) == paced['frames'],
              f"Paced TAScar regression: {metric} at {paced['firstMismatch'].get(metric)}")
    handoff = result['clips'][5]['runs']['paced4']
    check(handoff['frames'] == handoff['exact'].get('hp') == 489, 'Carrier handoff health regression')
    check(paced['exact'].get('carrierPresent') == paced['exact'].get('carrierPosition') == 240,
          'TAScar carrier position regression during transfer or flight')
    check(paced['exact'].get('busterPresent', 0) > 0 and
          paced['firstMismatch'].get('busterPositions', 1171) > 92, 'TAScar early buster regression')
    for metric in ('carrierPresent', 'carrierPosition', 'motionCameraHP', 'playerController', 'rng'):
        check(handoff['exact'].get(metric) == 489, f'Carrier handoff regression: {metric}')
    for metric in ('actorsPresent', 'actorRoster', 'actorPositions', 'roadShellsPresent', 'roadShellsSample'):
        check(handoff['exact'].get(metric) == 416, f'Delivered cars regression: {metric}')
    encounter = result['clips'][6]['runs']['paced4']
    for metric, prefix in [('carrierPosition', 49), ('rng', 49), ('actorPositions', 199),
                           ('camera', 377), ('playerController', 616), ('motion', 617), ('position', 782)]:
        check(encounter['exact'].get(metric, 0) > 0 and encounter['firstMismatch'].get(metric, 3108) > prefix,
              f'Encounter regression: {metric}')
    floor = result['clips'][2]['runs']['paced2']
    check(floor['exact']['actorsPresent'] == floor['exact']['actorPositions'] == 236,
          'Falling road mapped positions differ with reference pacing')
    check(floor['frames'] == 1108 and floor['exact']['hp'] == 1108, 'Falling road health regression')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('captures', type=Path)
    parser.add_argument('output', type=Path)
    parser.add_argument('--analyze-only', action='store_true')
    parser.add_argument('--check', action='store_true')
    args = parser.parse_args()
    if not args.analyze_only:
        replay(args.captures.resolve(), args.output.resolve())
    result = report(args.captures, args.output)
    (args.output / 'results.json').write_text(json.dumps(result, indent=2) + '\n', encoding='utf8')
    if args.check:
        check_regressions(result)
    for clip in result['clips']:
        for name, r in clip['runs'].items():
            print(clip['clip'], name, r['frames'], r['exact'], r['firstMismatch'])


if __name__ == '__main__':
    main()
