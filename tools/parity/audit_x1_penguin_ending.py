"""Validate the continuous Penguin approach and report ending divergences."""
import argparse
import csv
import json
from pathlib import Path

from audit_movie_motion import audit, require
from audit_x1_lifetimes import audit_lifetimes
from audit_x1_penguin_ride import verify_ride_prefix


def verify(reference, engine):
    audit(reference, engine)
    meta = json.loads((reference / 'metadata.json').read_bytes())
    report = json.loads((engine / 'report.json').read_bytes())
    require([part['offset'] for part in meta['segments']] == [0, 1609, 2341, 2945]
            and meta['frames'] == 3783, 'Expected four consecutive Penguin movies')
    require(report['nativeCadenceAssistance'] and report['initialCameraBounds'] and report['muted'],
            'Expected a muted cadence-assisted replay')
    with (engine / 'comparison.csv').open(newline='') as stream:
        rows = list(csv.DictReader(stream))
    verify_ending_prefix(reference, engine, rows)


def check_snow_shooter_shots(i, sample, actors):
    # $87:DFCD reserves a slot and writes both speeds. The projectile's
    # $87:8968 initializer and the first displacement are separate visits.
    shots = [a for a in actors if a['type'] == 'SnowShooterShot' and not a['MarkedToRemove']
             and (a['Alive'] or a['Spawning'])]
    slots = [s for s in range(0x1428, 0x1628, 64) if sample[s] and sample[s+10] == 0x23]
    require(sorted(a['nativeSlot'] for a in shots) == slots, f'Ending shot allocation at {i}')
    for shot in shots:
        s = shot['nativeSlot']
        active = bool(sample[s+1])
        require(shot['Alive'] == active and shot['Spawning'] != active and
                shot['Visible'] == bool(sample[s+14] & 128), f'Ending shot activation at {i}')
        if active:
            require(shot['health'] == (sample[s+39] & 127), f'Ending shot HP at {i}')
        require(shot['direction'] == ('RIGHT' if sample[s+17] & 64 else 'LEFT'), f'Ending shot facing at {i}')
        for axis, offset in [('x', 4), ('y', 7)]:
            require(shot[axis] * 256 == int.from_bytes(sample[s+offset:s+offset+3], 'little'),
                    f'Ending shot {axis} at {i}')
        for axis, offset, sign in [('vx', 26, 1), ('vy', 28, -1)]:
            expected = sign * int.from_bytes(sample[s+offset:s+offset+2], 'little', signed=True)
            require(shot[axis] * 256 == expected, f'Ending shot {axis} at {i}')


def verify_ending_prefix(reference, engine, rows):
    require(len(rows) == 3784, 'Expected the full approach through the boss room')
    verify_ride_prefix(reference, engine, rows)
    rows = rows[2945:]
    memory = (reference / 'scene.bin').read_bytes()
    actors = audit_lifetimes(memory, engine / 'actors', rows, frame_origin=2945)
    (engine / 'ending-lifetimes.json').write_text(json.dumps(actors, indent=2) + '\n')
    for field in ('x', 'y', 'vx', 'vy', 'camera_x', 'camera_y', 'rng', 'health'):
        first = next((i for i, row in enumerate(rows) if row['original_'+field] != row['xsharp_'+field]), None)
        print('Ending', field, first)
    for i, row in enumerate(rows):
        require(row['original_health'] == row['xsharp_health'], f'Ending frame {i}: HP differs')
        require(row['original_camera_y'] == row['xsharp_camera_y'], f'Ending frame {i}: camera Y differs')
        require(int(row['dy']) == int(row['y_residue']) == 0, f'Ending frame {i}: Y differs')
        require(int(row['dx']) == int(row['x_residue']) == 0, f'Ending frame {i}: X differs')
        require(row['original_camera_x'] == row['xsharp_camera_x'], f'Ending frame {i}: camera X differs')
        for field in ('dvx', 'dvy', 'vx_residue', 'vy_residue'):
            require(int(row[field]) == 0, f'Ending frame {i}: {field} differs')
        require(row['original_rng'] == row['xsharp_rng'], f'Ending frame {i}: RNG differs')
    for index, state, scroll in [(556, 24, 7168), (608, 28, 7168), (726, 30, 7424), (810, 0, 7424)]:
        require(int(rows[index]['original_state']) == state and int(rows[index]['xsharp_camera_x']) == scroll,
                f'Ending frame {index}: door transition changed')
    require(rows[810]['xsharp_state'] == 'STAND', 'Door did not release the player to idle')
    # Compare every allocated Snowball's origin, including retained subpixels.
    for i in range(556):
        frame = 2945 + i
        block = memory[frame*8192:(frame+1)*8192]
        native = []
        for slot in range(0xE68, 0x1228, 64):
            if block[slot] and block[slot + 10] == 0x54:
                native.append((int.from_bytes(block[slot+4:slot+7], 'little'),
                               int.from_bytes(block[slot+7:slot+10], 'little')))
        snapshot = json.loads((engine / 'actors' / f'{frame}.json').read_bytes())
        check_snow_shooter_shots(i, block, snapshot['actors'])
        actual = [(a['x']*256, a['y']*256) for a in snapshot['actors']
                  if a['type'] == 'Snowball' and (a['Alive'] or a['Spawning']) and not a['MarkedToRemove']]
        require(sorted(native) == sorted(actual), f'Ending frame {i}: Snowball origins differ')
    approach = audit_lifetimes(memory, engine / 'actors', rows[:556], frame_origin=2945)
    spawns = approach['events']['spawn']
    require(spawns['original'] == spawns['xsharp'] == spawns['sameFrame'] == 32,
            'Mapped spawns before the door differ')
    for side in ('original', 'xsharp'):
        igloos = sorted((a['x'], a['y'], a['spawn'], a['despawn']) for a in actors[side] if a['kind'] == 'Igloo')
        require(igloos == [(4816, 890, None, 556), (5264, 682, None, 556), (5648, 602, None, 556)],
                f'{side} igloos must retain their slots until door entry: {igloos}')
        snowballs = [a for a in actors[side] if a['kind'] == 'Snowball']
        require([a['spawn'] for a in snowballs] == [141, 271, 356, 422, 446],
                f'{side} snowball placements changed')
        require([(a['active'], a['despawn']) for a in snowballs] ==
                [(142, 216), (272, 360), (357, 427), (423, 498), (447, 541)],
                f'{side} snowball lifetimes differ')
        shots = [a for a in actors[side] if a['kind'] == 'SnowShooterShot']
        require([(a['spawn'], a['active'], a['despawn']) for a in shots] == [(302, 303, 327)],
                f'{side} Snow Shooter projectile lifetime changed')
        shooters = [a for a in actors[side] if a['kind'] == 'SnowShooter' and a['spawn'] is not None and a['spawn'] <= 555]
        require([(a['spawn'], a['despawn']) for a in shooters] ==
                [(191, 221), (230, 365), (271, 324), (365, 419), (455, 505)],
                f'{side} Snow Shooter lifetimes changed')
    require(rows[96]['xsharp_state'] == 'DASH' and rows[97]['xsharp_state'] == 'JUMP'
            and rows[97]['original_state'] == '6', 'Lost the dash jump at the ledge')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('reference', type=Path)
    parser.add_argument('engine', type=Path)
    args = parser.parse_args()
    verify(args.reference, args.engine)
