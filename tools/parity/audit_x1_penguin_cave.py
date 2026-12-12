"""Audit the cave movie after continuous Penguin opening playback."""
import csv
import json
from pathlib import Path
from audit_movie_motion import audit, require
from audit_x1_lifetimes import audit_lifetimes
from run_x1_penguin_begin_replay import verify_contract


def verify_ledge(rows):
    for i, row in enumerate(rows[:320]):
        for field in ('dx', 'dy', 'dvx', 'dvy', 'x_residue', 'y_residue', 'vx_residue', 'vy_residue'):
            require(int(row[field]) == 0, f'Cave frame {i}: {field} mismatch')
        for axis in ('x', 'y'):
            require(float(row['original_camera_'+axis]) == float(row['xsharp_camera_'+axis]),
                    f'Cave frame {i}: camera {axis} mismatch')
        if i < 205:
            require(row['original_rng'] == row['xsharp_rng'], f'Cave frame {i}: RNG mismatch')
    for i in range(271, 274):
        row = rows[i]
        require(int(row['frame']) == 991 + i, 'Incorrect cave offset')
    for i, native, sub, state in [(271, 4, 2, 'WALK'), (272, 8, 0, 'FALL')]:
        row = rows[i]
        require((int(row['original_state']), int(row['original_substate']), row['xsharp_state'])
                == (native, sub, state), f'Cave frame {i}: wrong ledge transition')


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
    timing['globalOffset'] = 991
    for side in ('original', 'xsharp'):
        inherited = [r['despawn'] for r in timing[side]
                     if r['kind'] == 'BombBeenBomb' and r['spawn'] is None]
        require(len(inherited) == 2 and set(inherited) == {42, 122}, f'{side}: bomb lifetimes changed')
    (engine/'cave-lifetimes.json').write_text(json.dumps(timing, indent=2)+'\n', encoding='utf-8')
    (engine/'chain-motion.json').write_text(json.dumps(motion, indent=2)+'\n', encoding='utf-8')
    verify_ledge(cave)


if __name__ == '__main__':
    import argparse
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('reference', type=Path)
    parser.add_argument('engine', type=Path)
    args = parser.parse_args()
    audit_cave(args.reference, args.engine)
