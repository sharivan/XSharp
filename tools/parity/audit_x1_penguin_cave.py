"""Audit the cave movie after continuous Penguin opening playback."""
import csv
import json
from pathlib import Path
from audit_movie_motion import audit, require
from audit_x1_lifetimes import audit_lifetimes
from run_x1_penguin_begin_replay import verify_contract


def verify_ledge(rows):
    require(len(rows) == 2839, 'Expected all cave states including the shared boundary')
    for i, row in enumerate(rows[:469]):
        require(row['original_rng'] == row['xsharp_rng'], f'Cave frame {i}: RNG mismatch')
        for field in ('dx', 'dy', 'dvx', 'dvy', 'x_residue', 'y_residue', 'vx_residue', 'vy_residue'):
            require(int(row[field]) == 0, f'Cave frame {i}: {field} mismatch')
        for axis in ('x', 'y'):
            require(float(row['original_camera_'+axis]) == float(row['xsharp_camera_'+axis]),
                    f'Cave frame {i}: camera {axis} mismatch')
    for i in range(271, 274):
        row = rows[i]
        require(int(row['frame']) == 991 + i, 'Incorrect cave offset')
    for i, native, sub, state in [(271, 4, 2, 'WALK'), (272, 8, 0, 'FALL'),
                                  (273, 8, 2, 'FALL'), (320, 8, 2, 'FALL'),
                                  (321, 8, 2, 'FALL'), (322, 4, 2, 'WALK')]:
        row = rows[i]
        require((int(row['original_state']), int(row['original_substate']), row['xsharp_state'])
                == (native, sub, state), f'Cave frame {i}: wrong ledge transition')


def verify_first_bat(scene, actors):
    for local in range(157, 205):
        frame = 991 + local
        slot = frame * 8192 + 0xE68
        require(scene[slot] and scene[slot+10] == 0x2D, f'Cave frame {local}: missing native bat')
        snapshot = json.loads((actors/f'{frame}.json').read_bytes())
        bats = [a for a in snapshot['actors'] if a['type'] == 'BattonBone'
                and (a['Alive'] or a['Spawning']) and not a['MarkedToRemove']]
        require(len(bats) == 1, f'Cave frame {local}: expected one Batton Bone')
        for axis, offset in [('x', 4), ('y', 7)]:
            expected = int.from_bytes(scene[slot+offset:slot+offset+3], 'little')
            require(bats[0][axis] * 256 == expected, f'Cave frame {local}: bat {axis} differs')


def verify_second_bat_drop(scene, actors):
    # Resolve local identity at spawn. A third bat joins this one at 289.
    index = None
    for local in range(244, 453):
        frame = 991 + local
        kind, slot = ('BattonBone', 0xE68) if local < 308 else ('BigAmmoRecover', 0x1628)
        snapshot = json.loads((actors/f'{frame}.json').read_bytes())
        candidates = [a for a in snapshot['actors'] if a['type'] == kind
                      and (a['Alive'] or a['Spawning']) and not a['MarkedToRemove']
                      and (local >= 308 or index is None or a['Index'] == index)]
        address = frame * 8192 + slot
        if local == 452:
            require(not candidates and not scene[address], 'Cave frame 452: ammo still present')
            continue
        require(len(candidates) == 1 and scene[address], f'Cave frame {local}: missing {kind}')
        actor = candidates[0]
        if local == 244:
            index = actor['Index']
        for axis, offset in [('x', 4), ('y', 7)]:
            expected = int.from_bytes(scene[address+offset:address+offset+3], 'little')
            require(actor[axis] * 256 == expected, f'Cave frame {local}: {kind} {axis} differs')


def verify_timing_mode(report, scheduled):
    expected_holds = 0 if scheduled else 2
    require(report.get('transferTiming', False) is scheduled and
            report['nativeCadenceAssistance'] is not scheduled and
            report['heldUpdates'] == expected_holds and
            report['timingAssistance'] == dict(enabled=not scheduled, heldUpdates=expected_holds),
            'Expected autonomous transfer timing' if scheduled else 'Expected two assisted holds')


def verify_graphics_dispatches(scene, actors):
    """Check real controller visits through both task windows, including their terminators."""
    def ages(frame):
        rows = json.loads((actors/f'{frame}.json').read_bytes())['actors']
        return {(row['type'], row['Index']): row['actorFrame'] for row in rows
                if row['type'] in ('Player', 'BattonBone') and row['Alive'] and not row['MarkedToRemove']}

    checked, holds = 0, []
    for local in range(1, 2839):
        frame = 991 + local
        previous, current = (frame - 1) * 8192, frame * 8192
        if not (scene[previous + 0x40] or scene[current + 0x40]):
            continue
        step = (scene[current + 0xB9C] - scene[previous + 0xB9C]) & 255
        before, after = ages(frame - 1), ages(frame)
        shared = before.keys() & after.keys()
        require(step in (0, 1) and sum(kind == 'Player' for kind, _ in shared) == 1,
                f'Cave frame {local}: missing player or invalid source clock')
        if step == 0:
            holds.append(local)
            require(before == after and any(kind == 'BattonBone' for kind, _ in shared),
                    f'Cave frame {local}: controller changed during decoder tail')
        for key in shared:
            require(after[key] - before[key] == step, f'Cave frame {local}: {key} dispatch mismatch')
        checked += 1
    require(checked == 29 and holds == [469, 472], 'Unexpected cave object transfer windows')


def verify_spiky(reference, engine, *, scheduled=False):
    """Run the same detailed checks, retaining the timing provenance of each replay."""
    report = json.loads((engine/'report.json').read_bytes())
    require(report['muted'] and report['configuration']['playerProfile'] == 'x1-strict',
            'Expected a muted strict X1 replay')
    verify_timing_mode(report, scheduled)
    mode = 'Scheduled' if scheduled else 'Assisted'
    scene = (reference/'scene.bin').read_bytes()
    if scheduled:
        verify_graphics_dispatches(scene, engine/'actors')
    with (engine/'comparison.csv').open(encoding='utf-8-sig') as stream:
        rows = list(csv.DictReader(stream))[833:]
    require(len(rows) == 2839, f'Missing {mode.lower()} cave rows')
    for i, row in enumerate(rows):
        for field in ('health', 'rng'):
            require(row['original_'+field] == row['xsharp_'+field], f'{mode} frame {i}: {field} mismatch')
        for field in ('dx', 'dy', 'dvx', 'dvy', 'x_residue', 'y_residue', 'vx_residue', 'vy_residue'):
            require(int(row[field]) == 0, f'{mode} frame {i}: {field} mismatch')
        for field in ('camera_x', 'camera_y'):
            require(row['original_'+field] == row['xsharp_'+field], f'{mode} frame {i}: {field} mismatch')

    for i, native, state in [(714, 4, 'WALK'), (747, 8, 'FALL'), (1727, 6, 'GOING_UP')]:
        row = rows[i]
        require((int(row['original_state']), int(row['original_substate']), row['xsharp_state'])
                == (native, 2, state), f'{mode} frame {i}: player state')
    for i in range(1848, 2751):
        row = rows[i]
        action = (30, 0) if i == 1848 else (30, 4) if i < 2749 else (0, 2 * (i - 2749))
        require((int(row['original_state']), int(row['original_substate'])) == action
                and row['xsharp_state'] == ('FALL' if i == 1848 else 'STAND'),
                f'{mode} frame {i}: capsule wait transition')
    events = audit_lifetimes(scene, engine/'actors', rows, frame_origin=991)['events']
    for field, count in [('spawn', 70), ('active', 70), ('despawn', 71)]:
        event = events[field]
        require(event['original'] == event['sameFrame'] == event['xsharp'] == count,
                f'{mode} cave {field} regressed')

    for start, removed in [(411, 812), (848, 1582)]:
        index = None
        for i in range(start, removed):
            frame = 991 + i
            actors = json.loads((engine/'actors'/f'{frame}.json').read_bytes())['actors']
            address = frame * 8192 + 0xE68
            require(scene[address] and scene[address+10] == 0x2D, f'{mode} frame {i}: native bat')
            if index is None:
                index, = [a['Index'] for a in actors if a['type'] == 'BattonBone' and a['Spawning']]
            bat = next(a for a in actors if a['Index'] == index)
            for axis, offset in [('x', 4), ('y', 7)]:
                expected = int.from_bytes(scene[address+offset:address+offset+3], 'little')
                require(bat[axis] * 256 == expected, f'{mode} frame {i}: bat {axis}')

    for i in range(695, 736):
        frame = 991 + i
        actors = json.loads((engine/'actors'/f'{frame}.json').read_bytes())['actors']
        for kind, slot in [('Spiky', 0xEE8), ('BusterSemiCharged', 0x1228)]:
            address = frame * 8192 + slot
            live = [a for a in actors if a['type'] == kind and (a['Alive'] or a['Spawning'])
                    and not a['MarkedToRemove']]
            require(len(live) == int(bool(scene[address])), f'{mode} frame {i}: {kind} lifetime')
            if not live:
                continue
            actor = live[0]
            for axis, offset in [('x', 4), ('y', 7)]:
                expected = int.from_bytes(scene[address+offset:address+offset+3], 'little')
                require(actor[axis] * 256 == expected, f'{mode} frame {i}: {kind} {axis}')
            if kind == 'Spiky':
                require(actor['Alive'] == (i > 696), f'{mode} frame {i}: activation')
                if i > 696:
                    require(actor['health'] == scene[address+0x27] & 0x7F, f'{mode} frame {i}: shell HP')


def audit_cave(reference, engine):
    motion = audit(reference, engine, allow_clip=True)
    metadata = json.loads((reference/'metadata.json').read_text())
    require([s['offset'] for s in metadata['segments']] == [0, 991] and
            metadata['frames'] == 3829, 'Expected the opening and cave in order')
    report = json.loads((engine/'report.json').read_text(encoding='utf-8-sig'))
    require(report['muted'] and report['configuration']['playerProfile'] == 'x1-strict',
            'Expected a muted strict X1 replay')
    with (engine/'comparison.csv').open(encoding='utf-8-sig') as stream:
        rows = list(csv.DictReader(stream))
    verify_contract(rows[:834], report, motion_last=991, velocity_last=991,
                    camera_last=991, rng_last=991, hp_last=991)
    scene = (reference/'scene.bin').read_bytes()
    opening = audit_lifetimes(scene, engine/'actors', rows[:834])
    for field, count in [('spawn', 81), ('active', 81), ('despawn', 79)]:
        event = opening['events'][field]
        require(event['original'] == event['xsharp'] == event['sameFrame'] == count,
                f'Opening {field} regressed')
    cave = rows[833:]
    timing = audit_lifetimes(scene, engine/'actors', cave, frame_origin=991)
    prefix = audit_lifetimes(scene, engine/'actors', cave[:335], frame_origin=991)
    for field, count in [('spawn', 13), ('active', 13), ('despawn', 10)]:
        event = prefix['events'][field]
        require(event['original'] == event['xsharp'] == event['sameFrame'] == count,
                f'Cave {field} regressed through frame 334')
    timing['validatedThrough334'] = prefix['events']
    before_lag = audit_lifetimes(scene, engine/'actors', cave[:469], frame_origin=991)
    for field, count in [('spawn', 28), ('active', 28), ('despawn', 29)]:
        event = before_lag['events'][field]
        require(event['original'] == event['xsharp'] == event['sameFrame'] == count,
                f'Cave {field} regressed through frame 468')
    timing['observedThrough468'] = before_lag['events']
    timing['globalOffset'] = 991
    for side in ('original', 'xsharp'):
        inherited = [r['despawn'] for r in timing[side]
                     if r['kind'] == 'BombBeenBomb' and r['spawn'] is None]
        require(len(inherited) == 2 and set(inherited) == {42, 122}, f'{side}: bomb lifetimes changed')
    (engine/'cave-lifetimes.json').write_text(json.dumps(timing, indent=2)+'\n', encoding='utf-8')
    (engine/'chain-motion.json').write_text(json.dumps(motion, indent=2)+'\n', encoding='utf-8')
    verify_ledge(cave)
    verify_first_bat(scene, engine/'actors')
    verify_second_bat_drop(scene, engine/'actors')
    if report.get('transferTiming'):
        verify_spiky(reference, engine, scheduled=True)
    for side in ('original', 'xsharp'):
        capsule = [(r['x'], r['y'], r['spawn'], r['active']) for r in timing[side] if r['kind'] == 'ArmorCapsule']
        require(capsule == [(2528, 624, 1727, 1728)], f'{side}: capsule activation diverged: {capsule}')
        bats = [(r['x'], r['y'], r['spawn'], r['active']) for r in timing[side] if r['kind'] == 'BattonBone']
        require(bats[:5] == [(1637, 1104, 157, 158), (1784, 1204, 244, 245),
                             (1825, 1268, 289, 290), (1874, 1325, 311, 312),
                             (1906, 1359, 331, 332)],
                f'{side}: early cave Batton Bone placements diverged: {bats[:5]}')
        first = next(r for r in timing[side] if r['kind'] == 'BattonBone')
        require(first['despawn'] == 205, f"{side}: first Batton Bone retired at {first['despawn']}")
        ammo = next((r for r in timing[side] if r['kind'] == 'BigAmmoRecover'), None)
        require(ammo and (ammo['spawn'], ammo['active']) == (308, 309), f'{side}: missing ammo after second bat')


if __name__ == '__main__':
    import argparse
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('reference', type=Path)
    parser.add_argument('engine', type=Path)
    parser.add_argument('--assisted', type=Path, help='Additional diagnostic replay with --native-cadence')
    args = parser.parse_args()
    audit_cave(args.reference, args.engine)
    if args.assisted:
        verify_spiky(args.reference, args.assisted)
