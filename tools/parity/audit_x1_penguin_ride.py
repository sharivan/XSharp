"""Audit the mounted section without restoring a synthetic mid-vehicle state."""
import argparse
import csv
import json
from pathlib import Path

from audit_movie_motion import audit, require
from audit_x1_lifetimes import audit_lifetimes


def verify(reference, engine):
    audit(reference, engine)
    metadata = json.loads((reference / 'metadata.json').read_bytes())
    report = json.loads((engine / 'report.json').read_bytes())
    require([part['offset'] for part in metadata['segments']] == [0, 1609, 2341]
            and metadata['frames'] == 2945, 'Expected three consecutive Penguin movies')
    require(report['nativeCadenceAssistance'] and report['initialCameraBounds'] and report['muted'],
            'Expected a muted cadence-assisted replay')
    with (engine / 'comparison.csv').open(newline='') as stream:
        rows = list(csv.DictReader(stream))
    verify_ride_prefix(reference, engine, rows)


def verify_ride_prefix(reference, engine, rows):
    # A later clip can reconverge after an earlier mistake. Protect the
    # validated approach rather than only comparing the mounted section.
    for i, row in enumerate(rows[:2341]):
        for field in ('dx', 'dy', 'dvx', 'dvy', 'x_residue', 'y_residue', 'vx_residue', 'vy_residue'):
            require(int(row[field]) == 0, f'Approach frame {i}: {field} differs')
        for field in ('camera_x', 'camera_y', 'rng', 'health'):
            require(row['original_'+field] == row['xsharp_'+field], f'Approach frame {i}: {field} differs')
    rows = rows[2341:2946]
    memory = (reference / 'scene.bin').read_bytes()
    actors = audit_lifetimes(memory, engine / 'actors', rows, frame_origin=2341)
    (engine / 'ride-lifetimes.json').write_text(json.dumps(actors, indent=2) + '\n')
    with (reference / 'frames.csv').open(newline='') as stream:
        trace = list(csv.DictReader(stream))[2341:2946]
    require(len(rows) == len(trace) == 605, 'Incomplete Ride Armor trace')
    for field in ('x', 'y', 'vx', 'vy', 'camera_x', 'camera_y', 'rng', 'health'):
        first = next((i for i, r in enumerate(rows) if r['original_'+field] != r['xsharp_'+field]), None)
        print(field, first)
    vehicle, = [a for a in actors['xsharp'] if a['kind'] == 'RideArmor']
    native_clear = next(i for i, r in enumerate(trace) if r['vehicle'] == '0')
    require(vehicle['despawn'] == native_clear, f"Vehicle removed at {vehicle['despawn']}, expected {native_clear}")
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
        # Rev 1 $84:A341 initializes length, vertical amplitude and phase.
        start = (2341 + i) * 8192
        offset = memory[start + 0x1E83] if memory[start + 0x1E7A] and not memory[start + 0x1E85] else 0
        require(armor['shakeY'] == offset, f'Ride frame {i}: landing shake differs')
        # The reference retains the previous +2 through the one-tick rise at 87.
        # Accept an eventual exact fix, but no other new or larger discrepancy.
        error = int(row['original_camera_y']) - int(row['xsharp_camera_y']) - armor['shakeY']
        require(error == 0 or (i == 87 and error == 2), f'Ride frame {i}: displayed camera differs by {error}')
        require(armor['health'] == (int(trace[i]['vehicle_health']) & 127), f'Ride frame {i}: HP differs')
        for field in ('x', 'y', 'vx', 'vy'):
            scale = -256 if field == 'vy' else 256
            require(armor[field]*scale == int(trace[i]['vehicle_'+field]), f'Ride frame {i}: vehicle {field} differs')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('reference', type=Path)
    parser.add_argument('engine', type=Path)
    args = parser.parse_args()
    verify(args.reference, args.engine)
