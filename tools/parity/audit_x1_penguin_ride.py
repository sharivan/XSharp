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
        rows = list(csv.DictReader(stream))[2341:]
    memory = (reference / 'scene.bin').read_bytes()
    actors = audit_lifetimes(memory, engine / 'actors', rows, frame_origin=2341)
    (engine / 'ride-lifetimes.json').write_text(json.dumps(actors, indent=2) + '\n')
    with (reference / 'frames.csv').open(newline='') as stream:
        trace = list(csv.DictReader(stream))[2341:]
    require(len(rows) == len(trace) == 605, 'Incomplete Ride Armor trace')
    for field in ('x', 'y', 'vx', 'vy', 'camera_x', 'camera_y', 'rng', 'health'):
        first = next((i for i, r in enumerate(rows) if r['original_'+field] != r['xsharp_'+field]), None)
        print(field, first)
    for i, row in enumerate(rows[:68]):
        for field in ('dx', 'dy', 'dvx', 'dvy', 'x_residue', 'y_residue', 'vx_residue', 'vy_residue'):
            require(int(row[field]) == 0, f'Ride frame {i}: {field} differs')
        for field in ('camera_x', 'camera_y', 'rng', 'health'):
            require(row['original_'+field] == row['xsharp_'+field], f'Ride frame {i}: {field} differs')
        snapshot = json.loads((engine / 'actors' / f'{2341+i}.json').read_bytes())
        armor, = [a for a in snapshot['actors'] if a['type'] == 'RideArmor' and a['Alive']]
        player, = [a for a in snapshot['actors'] if a['type'] == 'Player']
        require(row['original_state'] == '44' and not player['Visible'], f'Ride frame {i}: rider differs')
        require(armor['health'] == int(trace[i]['vehicle_health']), f'Ride frame {i}: HP differs')
        for field in ('x', 'y', 'vx', 'vy'):
            scale = -256 if field == 'vy' else 256
            require(armor[field]*scale == int(trace[i]['vehicle_'+field]), f'Ride frame {i}: vehicle {field} differs')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('reference', type=Path)
    parser.add_argument('engine', type=Path)
    args = parser.parse_args()
    verify(args.reference, args.engine)
