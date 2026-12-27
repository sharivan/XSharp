"""Recheck the validated Iceless production-engine invariants without running an emulator."""
import argparse
import csv
import gzip
import json
import os
import shutil
import subprocess
from pathlib import Path
from audit_movie_motion import audit, require, sha256, verify_x1_resources

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / 'docs/parity/iceless/native'
LEVEL = ROOT / 'XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel'
STRIDE = 8192


def verify_contract(rows, report):
    with (SOURCE / 'frames.csv').open(encoding='utf-8-sig', newline='') as stream:
        original = list(csv.DictReader(stream))
    require(len(rows) == len(original) == 419, 'Expected all 418 input results and frame zero.')
    timing = report['timingAssistance']
    require(not report['nativeCadenceAssistance'] and not timing['enabled']
            and report['heldUpdates'] == timing['heldUpdates'] == 0,
            'A validated autonomous replay cannot use source-assisted cadence.')
    require(report['playFromState'] and report['muted'] and report['diagnostics']['traceActors']
            and not report['automaticWholeSceneParity'], 'Expected muted saved-state playback with actor tracing.')
    config = report['configuration']
    require(config['originalObjectSlots'] and all(config[k] == 'x1-strict' for k in
            ('playerProfile', 'physicsProfile', 'busterProfile')), 'Expected strict X1 profiles and original slots.')
    for frame, (row, source) in enumerate(zip(rows, original)):
        prefix = f'Iceless frame {frame}: '
        require(int(row['frame']) == int(source['frame']) == frame, prefix + 'nonconsecutive sample.')
        require(row['alive'] == 'True', prefix + 'player is not alive.')
        for axis in ('x', 'y', 'vx', 'vy'):
            require(int(row['d' + axis]) == int(row[axis + '_residue']) == 0
                    and int(row['original_' + axis]) == int(row['xsharp_' + axis]) == int(source[axis]),
                    prefix + f'{axis} motion regressed.')
        for key in ('camera_x', 'camera_y'):
            require(int(row['original_' + key]) == float(row['xsharp_' + key])
                    == int(row['render_' + key]) == int(source[key]), prefix + f'{key} regressed.')
        require(int(row['original_rng']) == int(row['xsharp_rng']) == int(source['rng']), prefix + 'RNG regressed.')
        require(int(row['original_health']) == float(row['xsharp_health']) == (int(source['health']) & 127),
                prefix + 'HP regressed.')
    require(report['completeMovie'] and report['firstComparedFrame'] == 0 and report['lastComparedFrame'] == 418
            and report['exactFrames'] == 419, 'Expected a complete Iceless motion comparison.')
    for key in ('comparedInputFrames', 'exactPosition', 'exactVelocity', 'exactMotion', 'exactCamera',
                'exactRenderCamera', 'exactRng'):
        require(report[key] == 418, f'Inconsistent Iceless report field {key}.')


def verify_actors(frame, sample, scene):
    """Check only the lift, platform and its mobile cannon, including pending allocations."""
    prefix = f'Iceless frame {frame}: '
    require(sample['frame'] == frame, prefix + 'wrong actor frame.')
    live = [a for a in sample['actors'] if (a['Alive'] or a['Spawning']) and not a['MarkedToRemove']]

    def occupant(kind, slot, code, allocated, active):
        start = frame * STRIDE + slot
        source = scene[start:start + 64]
        matches = [a for a in live if a['type'] == kind or a.get('nativeSlot') == slot]
        require(bool(source[0]) == allocated and len(matches) == int(allocated),
                prefix + f'{kind} occupancy at {slot:X} regressed.')
        if not allocated:
            return None, source
        actor = matches[0]
        require(source[10] == code and actor['type'] == kind and actor.get('nativeSlot') == slot,
                prefix + f'wrong {kind} slot.')
        require(bool(source[1]) == active == actor['Alive'] and actor['Spawning'] == (not active),
                prefix + f'{kind} admission regressed.')
        # Integer placement coordinates discard distinct retained fractions in these two mobile slots.
        for key, offset in (('x', 4), ('y', 7)):
            expected = int.from_bytes(source[offset:offset + 3], 'little') / 256
            require(actor[key] == expected, prefix + f'{kind} {key} expected {expected}, got {actor[key]}.')
        return actor, source

    lift, source = occupant('BoomerKuwangerElevator', 0xE68, 0x3D, True, True)
    require(lift.get('nativePhase') == source[2] == 4 and (lift['x'], lift['y']) == (1408, 2767.5),
            prefix + 'lift phase or position regressed.')
    platform, source = occupant('HoverPlatform', 0xEA8, 0x16, frame >= 229, frame >= 318)
    if platform:
        vx = int.from_bytes(source[26:28], 'little', signed=True) / 256
        vy = -int.from_bytes(source[28:30], 'little', signed=True) / 256
        require((platform['vx'], platform['vy']) == (vx, vy),
                prefix + f'HoverPlatform retained velocity expected {(vx, vy)}.')
    cannon, source = occupant('TurnCannon', 0xEE8, 0x17, frame >= 318, frame >= 318)
    if cannon:
        facing = 'RIGHT' if source[0x11] & 64 else 'LEFT'
        require(cannon['direction'] == facing == ('RIGHT' if frame >= 336 else 'LEFT'),
                prefix + 'TurnCannon reversal regressed.')
        turning = source[1] == 4
        phase = frame - (318 if turning else 367)
        expected = dict(state='TURNING_TO_SHOT_DIAGONALLY' if turning else 'SHOOTING_DIAGONALLY',
                        animation='TurningToShotDiagonallyMobile' if turning else 'ShootingDiagonallyMobile',
                        frame=phase)
        require(cannon.get('cannon') == expected, prefix + f'expected cannon animation {expected}.')
        image = (2 + phase // 8) % 4 if turning else 4 if 32 <= phase < 37 else 0
        require(source[1] in (4, 6) and source[22] == 0x8D and image == (source[23] & 127),
                prefix + 'cannon image differs from the native sequence.')


def verify_heart(frame, sample, scene, comparison):
    """Match the complete 16-slot item bank, including frozen and terminal dispatches."""
    prefix = f'Iceless frame {frame}: '
    base = frame * STRIDE
    slots = [offset for offset in range(0x1628, 0x1928, 48) if scene[base + offset]]
    live = [actor for actor in sample['actors'] if (actor['Alive'] or actor['Spawning'])
            and not actor['MarkedToRemove'] and (actor['type'] == 'HeartTank'
            or 0x1628 <= (actor.get('nativeSlot') or 0) < 0x1928)]
    require([actor.get('nativeSlot') for actor in live] == slots, prefix + 'item slot occupancy.')
    require(int(comparison['health_capacity']) == scene[base + 0x1F9A], prefix + 'max HP.')
    frozen = comparison['freezing'] == 'True'
    require(scene[base + 0x1F13:base + 0x1F19] == bytes([int(frozen)]) * 6, prefix + 'item dispatch hold.')
    if not live:
        return 0
    require(len(live) == 1, prefix + 'unexpected occupied item slot.')
    actor = live[0]
    source = scene[base + slots[0]:base + slots[0] + 48]
    require(source[10:12] == b'\x0b\x20' and actor['type'] == 'HeartTank', prefix + 'heart slot owner.')
    active = bool(source[1])
    require(active == actor['Alive'] and actor['Spawning'] == (not active), prefix + 'heart admission.')
    for key, offset in (('x', 4), ('y', 7)):
        require(int.from_bytes(source[offset:offset + 3], 'little') / 256 == actor[key], prefix + f'heart {key}.')
    for key, offset, sign in (('vx', 26, 1), ('vy', 28, -1)):
        expected = sign * int.from_bytes(source[offset:offset + 2], 'little', signed=True) / 256
        require(actor[key] == expected, prefix + f'heart {key}.')
    if active:
        require(actor['Visible'] == bool(source[14] & 128), prefix + 'heart draw bit.')
        image = source[23] & 127
        require(source[22] == 0x38 and 0 <= image < 4 and 1 <= source[19] <= 11
                and int.from_bytes(source[20:22], 'little') == 0xBEB6 + 3 * image, prefix + 'heart script.')
        require(actor.get('heart') == dict(Collected=source[2] == 6, frame=image * 11 + 11 - source[19]),
                prefix + 'heart pickup or animation timer.')
        x, y = actor['x'], actor['y']
        require(actor['hitbox'] == dict(left=x - 6, right=x + 6, top=y - 8, bottom=y + 8), prefix + 'heart box.')
    return 1


def verify_volley(frame, sample, scene):
    """The shot bank defers initialization. The small-effect bank runs in the firing update."""
    prefix = f'Iceless frame {frame}: '
    actors = [a for a in sample['actors'] if (a['Alive'] or a['Spawning']) and not a['MarkedToRemove']]
    emitted = [a for a in actors if a['type'] in ('TurnCannonShot', 'TurnCannonSmoke')]
    count = 0
    for slot in (0x1428, 0x1468, 0x1928, 0x1948):
        smoke = slot >= 0x1928
        kind = 'TurnCannonSmoke' if smoke else 'TurnCannonShot'
        start = frame * STRIDE + slot
        record = scene[start:start + 32]
        allocated = frame >= 399 and (smoke or frame < (401 if slot == 0x1428 else 417))
        code = 9 if smoke else 0x27
        require(bool(record[0] and record[10] == code) == allocated,
                prefix + f'unexpected reference allocation at {slot:X}.')
        if not allocated:
            continue
        count += 1
        matches = [a for a in actors if a.get('nativeSlot') == slot]
        require(len(matches) == 1 and matches[0]['type'] == kind,
                prefix + f'expected a single {kind} at {slot:X}.')
        actor = matches[0]
        active = bool(record[1])
        require(actor['Alive'] == active and actor['Spawning'] == (not active),
                prefix + f'{kind} initialization at {slot:X}.')
        for key, offset in (('x', 4), ('y', 7)):
            expected = int.from_bytes(record[offset:offset + 3], 'little') / 256
            require(actor[key] == expected, prefix + f'{kind} {key} at {slot:X} expected {expected}, got {actor[key]}.')
        if smoke:
            expected = dict(Image=record[23] & 127, Remaining=record[19],
                            Cursor=int.from_bytes(record[20:22], 'little'))
            require(actor.get('smoke') == expected, prefix + f'smoke animation at {slot:X} expected {expected}.')
        else:
            vx = int.from_bytes(record[26:28], 'little', signed=True) / 256
            vy = -int.from_bytes(record[28:30], 'little', signed=True) / 256
            require((actor['vx'], actor['vy']) == (vx, vy), prefix + f'shot velocity at {slot:X}.')
    require(len(emitted) == count, prefix + 'unexpected shot or smoke lifetime.')


def verify_small_effects(frame, sample, scene):
    """Compare all 31 effect slots, including the hidden first tick and the vacant slots."""
    prefix = f'Iceless frame {frame}: '
    start = frame * STRIDE
    bank = range(0x1928, 0x1D08, 32)
    names = {(49, 0): 'X1DashDust', (11, 1): 'X1MovementFlash',
             (16, 14): 'X1MovementFlash', (9, 0): 'TurnCannonSmoke'}
    actors = [a for a in sample['actors'] if (a['Alive'] or a['Spawning']) and not a['MarkedToRemove']
              and (a.get('nativeSlot') in bank or a['type'] in names.values())]
    live = {a.get('nativeSlot'): a for a in actors}
    expected = {s for s in bank if scene[start + s]}
    require(len(live) == len(actors) and set(live) == expected, prefix + 'small-effect pool occupancy.')
    for slot in expected:
        record = scene[start + slot:start + slot + 32]
        item = live[slot]
        key = (record[10], record[11])
        label = prefix + f'small effect at {slot:04X} '
        require(key in names and item['type'] == names[key], label + f'expected original selector {key}.')
        require(item['Alive'] and not item['Spawning'] and record[1], label + 'expected immediate activation.')
        require(item['Visible'] == bool(record[14] & 128), label + 'visibility.')
        for field, offset in (('x', 4), ('y', 7)):
            value = int.from_bytes(record[offset:offset + 3], 'little') / 256
            require(item[field] == value, label + f'{field} expected {value}, got {item[field]}.')
        state = dict(Image=record[23] & 127, Cursor=int.from_bytes(record[20:22], 'little'), Remaining=record[19])
        if item['type'] == 'X1MovementFlash':
            state.update(WallKick=key == (16, 14), Flags=record[15])
            require(item.get('movementEffect') == state, label + f'expected flash clock {state}.')
        else:
            require(item.get('smoke') == state, label + f'expected smoke clock {state}.')
            if item['type'] == 'X1DashDust':
                vy = -int.from_bytes(record[28:30], 'little', signed=True) / 256
                require(item['vy'] == vy, label + f'expected dust velocity {vy}.')
    return len(expected)


def verify_player_pose(frame, sample, scene):
    """Compare the image and remaining time of each mapped player presentation."""
    prefix = f'Iceless frame {frame}: '
    player = sample['playerState']
    offset = frame * STRIDE + 0xBA8
    original = scene[offset:offset + 24]
    # The continuous ladder script at $AF:A329 starts with an eight-tick cell.
    # The top request retains it. The next update selects the exit script.
    if original[2:4] in (bytes((0x2A, 1)), bytes((0x26, 0))):
        state = 'LADDER' if original[2] == 0x2A else 'TOP_LADDER_CLIMB'
        require(player['state'] == state and player['sequence'] == 'LadderMoving'
                and all(player.get(key) is None for key in ('dash', 'request', 'slide', 'stand', 'air', 'walk', 'landing'))
                and player['tick'] is not None and 0 <= player['tick'] < 8
                and original[0x17] == 0x47, prefix + 'held ladder cell mismatch.')
        return 'ladder'
    if original[2:4] == bytes((2, 2)):
        require(player['state'] == 'PRE_WALK' and player['sequence'] == 'PreWalking'
                and all(player.get(key) is None for key in ('dash', 'request', 'slide', 'stand', 'air', 'walk', 'landing'))
                and player['tick'] is not None and 0 <= player['tick'] < 5
                and original[0x17] == 0x51, prefix + 'pre-walk cell mismatch.')
        return 'prewalk'
    if original[2:4] == bytes((0x26, 1)):
        # Selector $41 at $AF:A313. Its terminal record repeats the second image.
        tick = player['tick']
        require(player['state'] == 'TOP_LADDER_CLIMB' and player['sequence'] == 'TopLadderClimbing'
                and all(player[key] is None for key in ('dash', 'request', 'stand', 'air', 'walk'))
                and tick is not None and 0 <= tick < 8
                and original[0x17] == (0x48 if tick < 4 else 0x49), prefix + 'top climb image mismatch.')
        return 'climb'
    if (frame and original[2:4] == bytes((0, 0))
            and scene[offset - STRIDE + 2:offset - STRIDE + 4] == bytes((0x26, 1))):
        require(player['state'] == 'STAND' and player['dash'] is None and player['stand'] is None
                and player['request'] == dict(Image=0x49, Sequence='TopLadderClimbing', Index=4)
                and original[0x17] == 0x49, prefix + 'missing terminal climb pose on idle request.')
    # The last wall-kick update enters the rising script without moving.
    if player['WallJumpAge'] and original[2:4] == bytes((6, 2)):
        require(player['air'] is not None, prefix + 'missing wall-kick exit pose.')
    for name in ('dash', 'request', 'slide', 'landing', 'stand', 'air', 'walk'):
        item = player.get(name)
        if item is None:
            continue
        ticks = None
        if name == 'walk':
            # Only Walking 0 and 1 occur in this movie, with images 03 and 04.
            image, ticks = {0: 3, 1: 4}.get(item), player['walkTimer']
        elif name == 'dash':
            image = item['image']
        else:
            image = item['Image']
            if name in ('stand', 'air', 'landing'):
                ticks = item['Ticks']
        require(image == original[0x17], prefix + f'{name} image mismatch.')
        if name == 'slide':
            require(item['Sequence'] == 'WallSliding' and item['Index'] == {0x27: 0, 0x28: 5}.get(original[0x17]),
                    prefix + 'slide atlas cell mismatch.')
        if name == 'landing':
            require(item['Sequence'] == 'Landing' and item['Index'] == {0x1C: 0, 0x1D: 2}.get(original[0x17])
                    and item['Cursor'] == int.from_bytes(original[0x14:0x16], 'little'),
                    prefix + 'landing atlas cell or cursor mismatch.')
        if name in ('stand', 'air', 'walk', 'landing'):
            require(ticks == original[0x13], prefix + f'{name} timer mismatch.')
        return name
    return None


def verify_splitters(frame, sample, scene):
    """Match occupied type-2 slots, including the update before the trigger becomes active."""
    prefix = f'Iceless frame {frame}: '
    base = frame * STRIDE
    expected = []
    for slot in range(0x1D08, 0x1E08, 16):
        data = scene[base + slot:base + slot + 16]
        if not data[0]:
            continue
        require(data[0] == 1 and data[1] in (0, 2) and data[10:12] == bytes((0x15, 0x87)),
                prefix + f'unreviewed native event at {slot:04X}.')
        expected.append(dict(slot=slot, type='ChangeDynamicPropertyTrigger', Alive=data[1] == 2,
                             Spawning=data[1] == 0, x=int.from_bytes(data[5:7], 'little'),
                             y=int.from_bytes(data[8:10], 'little'),
                             line=dict(property='OBJECT_TILE', Forward=data[11] & 15,
                                       Backward=data[11] >> 4, orientation='VERTICAL')))
    require(sample.get('controllers') == expected, prefix + 'splitter slots or lifecycle regressed.')
    verify_x1_resources(prefix, sample, scene, base)
    return len(expected)


def verify_replay(reference, comparison):
    result = audit(reference, comparison)
    with (comparison / 'comparison.csv').open(encoding='utf-8-sig', newline='') as stream:
        rows = list(csv.DictReader(stream))
    report = json.loads((comparison / 'report.json').read_text(encoding='utf-8-sig'))
    verify_contract(rows, report)
    require(report['referenceSceneSha256'] == sha256(reference / 'scene.bin')
            and report['levelSha256'] == sha256(LEVEL), 'Iceless scene or level hash mismatch.')
    scene = (reference / 'scene.bin').read_bytes()
    require(len(scene) == 419 * STRIDE, 'Expected a complete Iceless scene trace.')
    effect_samples = heart_samples = splitter_samples = 0
    pose_samples = {}
    for frame in range(419):
        path = comparison / 'actors' / f'{frame}.json'
        sample = json.loads(path.read_text(encoding='utf-8-sig'))
        verify_actors(frame, sample, scene)
        verify_volley(frame, sample, scene)
        splitter_samples += verify_splitters(frame, sample, scene)
        pose = verify_player_pose(frame, sample, scene)
        if pose:
            pose_samples[pose] = pose_samples.get(pose, 0) + 1
        heart_samples += verify_heart(frame, sample, scene, rows[frame])
        effect_samples += verify_small_effects(frame, sample, scene)
    require(pose_samples == dict(ladder=54, climb=13, stand=96, request=5, prewalk=4, walk=2,
                                 dash=32, slide=6, air=204, landing=3),
            f'Incomplete Iceless player pose coverage {pose_samples}.')
    require(splitter_samples == 297, 'Incomplete Iceless splitter sample set.')
    require(effect_samples == 217, 'Incomplete Iceless effect sample set.')
    require(heart_samples == 160, 'Incomplete Iceless heart sample set.')
    result.update(wholeSceneParity=False, playFromState=True, checkedActorSamples=419,
                  checkedSplitterSamples=splitter_samples, checkedHeartSamples=heart_samples,
                  checkedResourceSamples=419, checkedPlayerPoses=pose_samples,
                  checkedEffectSamples=effect_samples)
    return result


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--movie', type=Path, required=True)
    p.add_argument('--output', type=Path, required=True)
    args = p.parse_args()
    output = args.output.resolve()
    require(not output.exists(), 'Use an absent output directory.')
    metadata = json.loads((SOURCE / 'metadata.json').read_text(encoding='utf-8-sig'))
    require(sha256(args.movie) == metadata['movie_sha256'], 'Wrong Iceless movie SHA-256.')
    reference = output/'reference'
    reference.mkdir(parents=True)
    for name in ('frames.csv', 'metadata.json'):
        shutil.copyfile(SOURCE/name, reference/name)
    (reference/'scene.bin').write_bytes(gzip.decompress((SOURCE/'scene.bin.gz').read_bytes()))
    require(sha256(reference/'scene.bin') == metadata['scene_sha256']
            and sha256(reference/'frames.csv') == metadata['trace_sha256'], 'Iceless reference hash mismatch.')
    subprocess.run(['dotnet', 'build', str(ROOT/'tools/XSharp.X1MovieParity/XSharp.X1MovieParity.csproj'),
                    '--no-restore', '--verbosity', 'quiet'], cwd=ROOT, check=True)
    host = ROOT/'tools/XSharp.X1MovieParity/bin/Debug/net9.0-windows7.0/XSharp.X1MovieParity.exe'
    startup = subprocess.STARTUPINFO()
    startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
    startup.wShowWindow = 0
    comparison = output/'engine'
    with (output/'host.log').open('w', encoding='utf-8') as log:
        subprocess.run([str(host), str(args.movie.resolve()), str(reference), str(LEVEL), str(comparison),
                        '--play-bizhawk-start', '--trace-actors'],
                       cwd=ROOT, startupinfo=startup, env=dict(os.environ, XSHARP_MUTE_AUDIO='1'),
                       stdout=log, stderr=subprocess.STDOUT,
                       check=True, timeout=240)
    result = verify_replay(reference, comparison)
    (output/'motion-audit.json').write_text(json.dumps(result, indent=2)+'\n', encoding='utf-8')
    print('Verified Iceless motion, HP, RNG, both cameras and selected actors across 419 states. '
          'Whole-scene parity remains open.')


if __name__ == '__main__':
    main()
