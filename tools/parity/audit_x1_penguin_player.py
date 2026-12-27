"""Bounded Penguin replay diagnostics for continuous X1MovieParity --trace-actors runs.

The two supported chains are begin + cave and capsule + post capsule + ride.
Shared boundary snapshots appear as the last frame and the following frame zero.
This compares controller presentations, not submitted pixels or complete entities.
"""
import argparse
from collections import Counter
import csv
import hashlib
import json
from pathlib import Path

from audit_movie_motion import audit, require
from audit_x1_lifetimes import TYPES, native_actors

STRIDE = 8192
WALK = (0, 1, 3, 6, 9, 12, 14, 16, 19, 22)
CATEGORIES = dict(STAND=0, PRE_WALK=2, WALK=4, JUMP=6, GOING_UP=6, FALL=8, LAND=10,
                  WALL_JUMP=16, WALL_SLIDE=18, PRE_DASH=20, DASH=20, POST_DASH=32,
                  SPAWN=34, SPAWN_END=34, RIDE_ARMOR=44)


def state_category(player, actors=()):
    # The underlying player stands hidden while the vehicle owns input.
    if (any(a['type'] == 'RideArmorRider' and (a['Alive'] or a['Spawning'])
            and not a['MarkedToRemove'] for a in actors)
            and any(a['type'] == 'Player' and not a['Visible'] for a in actors)):
        return 0x2C
    # The controller accepts a wall kick before the atlas changes animation.
    if 1 <= player['WallJumpAge'] <= 13:
        return 0x10
    return CATEGORIES.get(player['state'])


def player_pose(player):
    """Read only presentations supplied by the engine. Atlas tick is not a native timer."""
    for name in ('dash', 'request', 'slide', 'stand', 'landing', 'air', 'walk'):
        pose = player.get(name)
        if pose is None:
            continue
        if name == 'walk':
            image = (0x0D if player['Shooting'] else 3) + WALK.index(pose)
            return name, image, player['walkTimer']
        if name == 'dash':
            return name, pose['image'], None
        return name, pose['Image'], pose['Ticks'] if name in ('stand', 'landing', 'air') else None
    # The first tick may still belong to the outgoing idle request.
    if (player.get('state') == 'PRE_WALK' and player.get('sequence') == 'PreWalking'
            and player.get('tick', 0) > 0 and not player['Shooting']):
        return 'prewalk', 0x51, None
    return None, None, None


def vehicle_shake(frame):
    # Rev 1 $84:A341 stores a vertical amplitude and alternating phase.
    # The native foreground already contains that offset.
    return frame[0x1E83] if frame[0xE18] and frame[0x1E7A] and not frame[0x1E85] else 0


def controller_slots(frame):
    # $1D08..$1E07 is separate from the sprite pools. Some controller types
    # store pointers in their coordinate fields. Only compare slot lifecycles.
    return [(slot, bool(frame[slot + 1]), not frame[slot + 1])
            for slot in range(0x1D08, 0x1E08, 16) if frame[slot]]


def mapped_actors(frame, actors):
    """Compare full X/Y multisets. Neither visibility nor pool iteration order is a key."""
    original, host = Counter(), Counter()
    unknown, other = Counter(), Counter()

    def add(slot, kind, active):
        def units(offset):
            return int.from_bytes(frame[slot + offset:slot + offset + 3], 'little', signed=True)
        original[kind, active, units(4), units(7)] += 1

    for slot, kind, active, _, _ in native_actors(frame):
        if kind in TYPES:
            add(int(slot, 16), kind, active)
        else:
            unknown[kind] += 1
    if frame[0xE18]:
        add(0xE18, 'RideArmor', bool(frame[0xE19]))
    # Slot $0B follows the lumberjack while present and returns to the
    # placement on body death. XSharp keeps a separate stationary root.
    active_piles = {a['Index'] for a in actors
                    if a['type'] == 'AxeMax' and a['Alive'] and not a['MarkedToRemove']}
    occupied = {a['parent'] for a in actors
                if a['type'] == 'AxeMaxLumberjack' and a['Alive'] and not a['MarkedToRemove']}
    for actor in actors:
        if actor['MarkedToRemove'] or not (actor['Alive'] or actor['Spawning']):
            continue
        kind = actor['type']
        if kind == 'Player' or kind == 'AxeMax' and actor['Index'] in active_piles & occupied:
            continue
        if kind == 'AxeMaxLumberjack' and actor['parent'] in active_piles:
            kind = 'AxeMax'
        if kind in TYPES or kind == 'RideArmor':
            # No rounding. The host can have an extra fractional byte.
            host[kind, actor['Alive'], actor['x'] * 256, actor['y'] * 256] += 1
        else:
            other[kind] += 1
    return original, host, unknown, other


def record(metrics, key, frame, expected, actual):
    result = metrics.setdefault(key, dict(exact=0, different=0, unmapped=0))
    if expected is None or actual is None:
        result['unmapped'] += 1
        result.setdefault('firstUnmapped', frame)
    elif actual != expected:
        result['different'] += 1
        result.setdefault('firstDifference', dict(frame=frame, original=expected, xsharp=actual))
    else:
        result['exact'] += 1


def compare_segment(segment, memory, source, rows, engine, first_frame):
    offset, capture = segment['offset'], segment['capture']
    end = offset + capture['frames']
    start = max(first_frame, offset)
    block = memory[offset * STRIDE:(end + 1) * STRIDE]
    require(hashlib.sha256(block).hexdigest().upper() == capture['scene_sha256'],
            f'Changed scene or segment boundary at {offset}')
    metrics, poses = {}, Counter()
    unknown, other = Counter(), Counter()
    counts = Counter()
    for frame in range(start, end + 1):
        local = frame - offset
        native = memory[frame * STRIDE:(frame + 1) * STRIDE]
        row, ref = rows[frame - first_frame], source[frame]
        sample = json.loads((engine / 'actors' / f'{frame}.json').read_bytes())
        require(sample['frame'] == frame, f'Misaligned actor frame {frame}')
        player = sample['playerState']
        require(player and row['xsharp_state'] == player['state'], f'Missing or inconsistent player at {frame}')
        require((int(ref['state']), int(ref['substate'])) == (native[0xBAA], native[0xBAB]),
                f'Misaligned controller state at {frame}')

        def check(key, a, b):
            record(metrics, key, local, a, b)

        for key, fields in [('position', ('x', 'y')), ('velocity', ('vx', 'vy'))]:
            check(key, [int(ref[f]) for f in fields],
                  [int(row['xsharp_' + f]) + int(row[f + '_residue']) / 256 for f in fields])
        camera = [int(ref['camera_' + axis]) for axis in 'xy']
        shake = vehicle_shake(native)
        check('trackingCamera', [camera[0], camera[1] - shake],
              [float(row['xsharp_camera_' + a]) for a in 'xy'])
        if native[0xE18] and native[0xE19]:
            vehicle = [a for a in sample['actors'] if a['type'] == 'RideArmor'
                       and a['Alive'] and not a['MarkedToRemove']]
            check('vehicleShake', [shake], [a['shakeY'] for a in vehicle])
            check('vehiclePhaseImageHealth', [(native[0xE1A], native[0xE2F] & 127, native[0xE3F] & 127)],
                  [(a['nativePhase'], a['vehicleFrame'], a['health']) for a in vehicle])
        check('renderCamera', camera, [int(row['render_camera_' + a]) for a in 'xy'])
        check('health', int(ref['health']) & 127, float(row['xsharp_health']))
        check('rng', int(ref['rng']), int(row['xsharp_rng']))
        check('selectors', list(native[0x1F08:0x1F0B]), [sample[k] for k in ('objectTile', 'backgroundTile', 'palette')])

        state = native[0xBAA]
        check('category', state if state in CATEGORIES.values() else None, state_category(player, sample['actors']))
        check('facing', 'RIGHT' if native[0xBB9] & 0x40 else 'LEFT', player['facing'])
        name, image, ticks = player_pose(player)
        poses[name or 'unmapped'] += 1
        check('image', native[0xBBF], image)
        check('ticks', native[0xBBB], ticks)
        expected = controller_slots(native)
        actual = sorted((c['slot'], c['Alive'], c['Spawning']) for c in sample['controllers'])
        check('controllerSlots', expected, actual)
        original, host, unclassified, extra = mapped_actors(native, sample['actors'])
        unknown.update(unclassified)
        other.update(extra)
        counts.update(original=original.total(), xsharp=host.total(), intersection=(original & host).total())
        # Only the unmatched entries are needed to reproduce the first difference.
        check('actorPositions', sorted((original - host).elements()), sorted((host - original).elements()))
    return dict(movie=capture['movie'], movieSha256=capture['movie_sha256'], offset=offset,
                firstFrame=start - offset, lastFrame=end - offset, observedStates=end - start + 1,
                metrics=metrics, presentations=poses, mappedActorSamples=counts,
                unclassifiedOriginal=unknown, unclassifiedXSharp=other)


def compare(reference, engine):
    motion = audit(reference, engine, allow_clip=True)
    metadata = json.loads((reference / 'metadata.json').read_bytes())
    report = json.loads((engine / 'report.json').read_bytes())
    require(report['muted'] and report['diagnostics']['traceActors'], 'Expected muted --trace-actors playback')
    scene = memoryview((reference / 'scene.bin').read_bytes())
    require(len(scene) == (metadata['frames'] + 1) * STRIDE and
            hashlib.sha256(scene).hexdigest().upper() == metadata['scene_sha256'] == report['referenceSceneSha256'],
            'Original scene mismatch')
    with (reference / 'frames.csv').open(encoding='utf-8-sig', newline='') as stream:
        source = list(csv.DictReader(stream))
    with (engine / 'comparison.csv').open(encoding='utf-8-sig', newline='') as stream:
        rows = list(csv.DictReader(stream))
    segments = metadata['segments']
    expected = 0
    for part in segments:
        require(part['offset'] == expected and part['capture']['movie'].startswith('Penguin Stage ('),
                'Expected consecutive Penguin Stage captures')
        expected += part['capture']['frames']
    require(expected == metadata['frames'] and report['firstComparedFrame'] <= segments[0]['capture']['frames'],
            'Incomplete segment list')
    return dict(wholeSceneVerified=False, nativeCadenceAssistance=report['nativeCadenceAssistance'],
                heldUpdates=report['heldUpdates'], comparisonSha256=motion['comparison_csv_sha256'],
                engineBuild=motion['engine_build'],
                scope='Local frames include each available initial snapshot. X/Y and speeds use 1/256 pixel units. '
                      'Tracking excludes the recorded Ride Armor shake. Vehicle fields cover initialized slots. '
                      'Only supported categories and emitted controller poses are mapped. Actor differences show '
                      'unmatched (kind, active, x, y) multisets. Controller slots compare occupancy and activation. '
                      'This excludes full actor and controller state, missing actor types and rendered pixels.',
                segments=[compare_segment(part, scene, source, rows, engine, report['firstComparedFrame'])
                          for part in segments])


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('reference', type=Path)
    parser.add_argument('engine', type=Path)
    parser.add_argument('--output', type=Path)
    args = parser.parse_args()
    result = json.dumps(compare(args.reference, args.engine), indent=2) + '\n'
    if args.output:
        args.output.write_text(result, encoding='utf-8')
    else:
        print(result, end='')
