"""Audit the mounted section without restoring a synthetic mid-vehicle state."""
import argparse
from collections import Counter
import csv
import json
from pathlib import Path

from audit_movie_motion import audit, require, verify_x1_resources
from audit_x1_lifetimes import audit_lifetimes
from audit_x1_penguin_player import player_pose, state_category
from audit_x1_penguin_post_capsule import verify as verify_approach, verify_sample_slot, verify_slot_reuse


def verify_ride_dispatches(memory, actors, native_clear, samples):
    """Check dispatches around ejection without supplying a logic clock to the engine."""
    tracked = {'Player', 'RideArmor', 'RideArmorRider', 'RideArmorDust', 'Flammingle',
               'Igloo', 'Tombot', 'TombotLoad', 'TombotTakeoffDust', 'X1MovementFlash'}
    before, previous = None, None
    poses = Counter()
    waits = []
    occupied = Counter()
    for local in range(samples):
        frame = 2341 + local
        base = frame * 8192
        snapshot = json.loads((actors / f'{frame}.json').read_bytes())
        prefix = f'Ride frame {local}: '
        require(snapshot['frame'] == frame, prefix + 'wrong actor sample')
        verify_x1_resources(prefix, snapshot, memory, base)
        # All fifteen enemy records and eight player shots. Check empty
        # records too, including the gap between Tombot and Igloo at $0F68.
        for address in range(0x0E68, 0x1428, 64):
            verify_sample_slot(memory, snapshot, frame, address)
            offset = base + address
            if memory[offset]:
                occupied[memory[offset + 10]] += 1
        for actor in snapshot['actors']:
            if actor['MarkedToRemove'] or not (actor['Alive'] or actor['Spawning']):
                continue
            if actor['type'] in ('BusterLemon', 'BusterSemiCharged', 'X1FullCharge'):
                address = actor['nativeSlot']
                require(address in range(0x1228, 0x1428, 64), prefix + 'unnumbered shot')
                flags = memory[base + address + 17]
                require(actor['direction'] == ('RIGHT' if flags & 64 else 'LEFT'),
                        prefix + 'shot direction differs')
                require(actor['Visible'] == bool(memory[base + address + 14] & 128),
                        prefix + 'shot visibility differs')
            if actor['type'] in ('Igloo', 'Flammingle', 'Tombot'):
                address = actor['nativeSlot']
                require(address in range(0x0E68, 0x1228, 64), prefix + 'unnumbered ' + actor['type'])
                if actor['Alive']:
                    flags = memory[base + address + 17]
                    require(actor['direction'] == ('RIGHT' if flags & 64 else 'LEFT'),
                            prefix + f'enemy direction differs at ${address:04X}')
                    require(actor['Visible'] == bool(memory[base + address + 14] & 128),
                            prefix + f'enemy visibility differs at ${address:04X}')
        after = {(a['type'], a['Index']): a['actorFrame'] for a in snapshot['actors']
                 if a['type'] in tracked and a['Alive'] and not a['MarkedToRemove']}
        require(sum(name == 'Player' for name, _ in after) == 1, prefix + 'missing player')
        require(sum(name == 'RideArmor' for name, _ in after) == int(local < native_clear),
                prefix + 'unexpected armor count')
        current = memory[base + 0xB9C]
        if before is not None:
            step = (current - previous) & 255
            require(step in (0, 1), prefix + 'unexpected logic clock change')
            for key in before.keys() & after.keys():
                require(after[key] - before[key] == step, prefix + f'{key} dispatch differs')
            if not step:
                require(before == after and sum(name == 'Tombot' for name, _ in after) == 1,
                        prefix + 'actor change during main-task wait')
                prior = base - 8192
                require(memory[prior + 0x30] == 3 and memory[base + 0x30] == 2 and
                        not any(memory[prior + k] for k in (0x40, 0x90, 0xA0, 0xF4)),
                        prefix + 'unexpected decoder or task')
                waits.append(local)
        before, previous = after, current

        state = snapshot['playerState']
        category = memory[base + 0xBAA]
        require(state_category(state, snapshot['actors']) == category, prefix + 'player state differs')
        facing = 'RIGHT' if memory[base + 0xBB9] & 64 else 'LEFT'
        require(state['facing'] == facing, prefix + 'player direction differs')
        if category == 0x2C:
            # The rider and armor supply the mounted presentation.
            poses['rider'] += 1
            continue
        kind, image, timer = player_pose(state)
        require(image == memory[base + 0xBBF] & 127, prefix + f'{kind} image differs')
        if kind in ('air', 'walk', 'stand', 'landing'):
            require(timer == memory[base + 0xBBB], prefix + f'{kind} timer differs')
        poses[kind] += 1
    require(occupied == {0x04: 1815, 0x57: 1208, 0x3A: 117, 0x00: 35, 0x06: 57, 0x03: 49},
            f'Unexpected enemy or weapon coverage {occupied}')
    require(poses == {'rider': 141, 'air': 263, 'walk': 30, 'stand': 105, 'slide': 4, 'request': 2, 'dash': 60},
            f'Unexpected ride pose coverage {poses}')
    require(waits == [145, 151, 156, 177, 188], 'Unexpected ride dispatch windows')


def landing_shake_y(memory, frame):
    # Rev 1 $84:A341 initializes length, vertical amplitude and phase.
    start = frame * 8192
    return memory[start + 0x1E83] if memory[start + 0x1E7A] and not memory[start + 0x1E85] else 0


def ride_camera_differences(memory, rows, frame_origin, *, render=True):
    """Return the first differing Ride sample for each camera, starting at zero."""
    first = dict(tracking_camera_x=None, tracking_camera_y=None)
    if render:
        first.update(render_camera_x=None, render_camera_y=None)
    for i, row in enumerate(rows):
        # The captured foreground already contains the landing pulse. The
        # tracking reference removes only the native pulse, independent of
        # the host's RideArmor or its reported camera offsets.
        foreground_x = int(row['original_camera_x'])
        foreground_y = int(row['original_camera_y'])
        expected = dict(tracking_camera_x=foreground_x,
                        tracking_camera_y=foreground_y - landing_shake_y(memory, frame_origin + i))
        if render:
            expected.update(render_camera_x=foreground_x, render_camera_y=foreground_y)
        for key, value in expected.items():
            field = key.replace('tracking_', 'xsharp_')
            if first[key] is None and int(row[field]) != value:
                first[key] = i
    return first


def verify(reference, engine, *, scheduled=False, write_lifetimes=True):
    if scheduled:
        verify_approach(reference, engine, scheduled=True, write_lifetimes=False)
    else:
        audit(reference, engine)
    metadata = json.loads((reference / 'metadata.json').read_bytes())
    report = json.loads((engine / 'report.json').read_bytes())
    require([part['offset'] for part in metadata['segments']] == [0, 1609, 2341]
            and metadata['frames'] == 2945, 'Expected three consecutive Penguin movies')
    require(report['initialCameraBounds'] and report['muted'], 'Expected muted replay with initial camera bounds')
    if not scheduled:
        require(report['nativeCadenceAssistance'] and not report.get('transferTiming'),
                'Use --scheduled for autonomous transfer timing')
    with (engine / 'comparison.csv').open(newline='') as stream:
        rows = list(csv.DictReader(stream))
    if scheduled:
        require(len(rows) == metadata['frames'] + 1, 'Incomplete joined camera trace')
        for frame, row in enumerate(rows[:2341]):
            require((row['render_camera_x'], row['render_camera_y']) ==
                    (row['original_camera_x'], row['original_camera_y']),
                    f'Joined frame {frame}: effective camera differs')
    verify_ride_prefix(reference, engine, rows, scheduled=scheduled, write_lifetimes=write_lifetimes)


def verify_ride_prefix(reference, engine, rows, *, scheduled=False, write_lifetimes=True):
    # A later clip can reconverge after an earlier mistake. Protect the
    # validated approach rather than only comparing the mounted section.
    memory = (reference / 'scene.bin').read_bytes()
    if not scheduled:
        verify_slot_reuse(memory, engine / 'actors', assisted=True)
    for i, row in enumerate(rows[:2341]):
        for field in ('dx', 'dy', 'dvx', 'dvy', 'x_residue', 'y_residue', 'vx_residue', 'vy_residue'):
            require(int(row[field]) == 0, f'Approach frame {i}: {field} differs')
        for field in ('camera_x', 'camera_y', 'rng', 'health'):
            require(row['original_'+field] == row['xsharp_'+field], f'Approach frame {i}: {field} differs')
    rows = rows[2341:2946]
    actors = audit_lifetimes(memory, engine / 'actors', rows, frame_origin=2341)
    if write_lifetimes:
        (engine / 'ride-lifetimes.json').write_text(json.dumps(actors, indent=2) + '\n')
    with (reference / 'frames.csv').open(newline='') as stream:
        trace = list(csv.DictReader(stream))[2341:2946]
    require(len(rows) == len(trace) == 605, 'Incomplete Ride Armor trace')
    for field in ('x', 'y', 'vx', 'vy', 'rng', 'health'):
        first = next((i for i, r in enumerate(rows) if r['original_'+field] != r['xsharp_'+field]), None)
        print(field, first)
    cameras = ride_camera_differences(memory, rows, 2341, render=scheduled)
    for field, first in cameras.items():
        print(field, first)
    for field, first in cameras.items():
        require(first is None, f'Ride frame {first}: {field} differs')
    vehicle, = [a for a in actors['xsharp'] if a['kind'] == 'RideArmor']
    native_clear = next(i for i, r in enumerate(trace) if r['vehicle'] == '0')
    require(vehicle['despawn'] == native_clear, f"Vehicle removed at {vehicle['despawn']}, expected {native_clear}")
    if scheduled:
        verify_ride_dispatches(memory, engine / 'actors', native_clear, len(rows))
    # $09/00 is shared with dash dust. Check both landing emissions against
    # the native slot origins and retirement times, independently of slot IDs.
    def dust(side, kind):
        return sorted((a['x'], a['y'], a['despawn']) for a in actors[side]
                      if a['kind'] == kind and a['spawn'] == 83)

    landing = dust('original', 'effect/09/00')
    require(len(landing) == 2 and dust('xsharp', 'RideArmorDust') == landing,
            'Landing dust allocation, position or lifetime differs')
    for i, row in enumerate(rows):
        require(row['original_rng'] == row['xsharp_rng'], f'Ride frame {i}: RNG differs')
        require(row['original_health'] == row['xsharp_health'], f'Ride frame {i}: HP differs')
    for i, row in enumerate(rows):
        if i in (372, 374):
            expected = ('6', 'GOING_UP') if i == 372 else ('4', 'WALK')
            require((row['original_state'], row['xsharp_state']) == expected,
                    f'Ride frame {i}: slope transition differs')
        for field in ('dx', 'dy', 'dvx', 'dvy', 'x_residue', 'y_residue', 'vx_residue', 'vy_residue'):
            require(int(row[field]) == 0, f'Ride frame {i}: {field} differs')
        require(row['original_camera_x'] == row['xsharp_camera_x'], f'Ride frame {i}: horizontal camera differs')
        if i >= native_clear:
            require(row['original_camera_y'] == row['xsharp_camera_y'], f'Ride frame {i}: camera Y differs')
            continue
        snapshot = json.loads((engine / 'actors' / f'{2341+i}.json').read_bytes())
        armor, = [a for a in snapshot['actors'] if a['type'] == 'RideArmor' and a['Alive']]
        player, = [a for a in snapshot['actors'] if a['type'] == 'Player']
        require((row['original_state'] == '44') == (i <= 140) and player['Visible'] == (i > 140),
                f'Ride frame {i}: rider differs')
        if i == 141:
            require(row['original_state'] == '6' and row['xsharp_state'] == 'JUMP',
                    'Dismount must start the airborne player update immediately')
        require(armor['nativePhase'] == int(trace[i]['vehicle_state']), f'Ride frame {i}: controller state differs')
        require(armor['vehicleFrame'] == (int(trace[i]['vehicle_frame']) & 0x7f), f'Ride frame {i}: animation differs')
        offset = landing_shake_y(memory, 2341 + i)
        require(armor['shakeY'] == offset, f'Ride frame {i}: landing shake differs')
        error = int(row['original_camera_y']) - int(row['xsharp_camera_y']) - armor['shakeY']
        require(error == 0, f'Ride frame {i}: displayed camera differs by {error}')
        require(armor['health'] == (int(trace[i]['vehicle_health']) & 127), f'Ride frame {i}: HP differs')
        for field in ('x', 'y', 'vx', 'vy'):
            scale = -256 if field == 'vy' else 256
            require(armor[field]*scale == int(trace[i]['vehicle_'+field]), f'Ride frame {i}: vehicle {field} differs')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('reference', type=Path)
    parser.add_argument('engine', type=Path)
    parser.add_argument('--scheduled', action='store_true', help='Require autonomous X1 transfer timing')
    args = parser.parse_args()
    verify(args.reference, args.engine, scheduled=args.scheduled)
