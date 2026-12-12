"""Guard the continuous capsule / post-capsule X1 movie boundary."""
import argparse
import csv
import json
from pathlib import Path

from audit_movie_motion import audit, require
from audit_x1_lifetimes import audit_lifetimes


def verify(reference, engine):
    audit(reference, engine)
    meta = json.loads((reference / 'metadata.json').read_bytes())
    report = json.loads((engine / 'report.json').read_bytes())
    require([s['offset'] for s in meta['segments']] == [0, 1609] and meta['frames'] == 2341,
            'Expected the capsule followed by the 732 post-capsule inputs')
    require(report['initialCameraBounds'] and report['muted'] and report['restoredIdleCapsules'] == 1,
            'Expected muted playback from the capsule savestate')
    with (engine / 'comparison.csv').open(newline='') as stream:
        rows = list(csv.DictReader(stream))
    memory = (reference / 'scene.bin').read_bytes()
    repeats = [i for i in range(1, 733) if memory[(1609 + i)*8192 + 0xB9C] == memory[(1608 + i)*8192 + 0xB9C]]
    require(repeats == [76, 197, 549], 'Unexpected reference logic cadence')
    actors = audit_lifetimes(memory, engine / 'actors', rows[1609:], frame_origin=1609)
    (engine / 'post-capsule-lifetimes.json').write_text(json.dumps(actors, indent=2) + '\n')
    for side in ('original', 'xsharp'):
        records = actors[side]
        require([a['despawn'] for a in records if a['kind'] == 'ArmorCapsule'] == [35],
                f'{side}: capsule retirement differs')
        require([(a['x'], a['y']) for a in records if a['kind'] == 'BusterLemon' and a['spawn'] == 26]
                == [(2709, 668)], f'{side}: pre-walk shot origin differs')
    edge = rows[1609 + 26]
    require(edge['original_state'] == '4' and edge['original_vx'] == '256'
            and edge['original_x'] == rows[1609 + 25]['original_x']
            and edge['xsharp_state'] == 'WALK' and edge['xsharp_vx'] == '256',
            'Post-capsule 26: shooting interrupted the pre-walk transition')
    assisted = report['nativeCadenceAssistance']
    require(report['heldUpdates'] == (len(repeats) if assisted else 0), 'Incorrect cadence')
    if assisted:
        # The first Flammingle occupies $0EE8. The camera allocates it one
        # update before initialization, so compare HP only from 183 onward.
        for local in range(183, 217):
            frame = 1609 + local
            slot = frame * 8192 + 0xEE8
            expected = [memory[slot + 0x27] & 127] if memory[slot] and memory[slot + 10] == 4 else []
            snapshot = json.loads((engine / 'actors' / f'{frame}.json').read_bytes())
            actual = [a['health'] for a in snapshot['actors'] if a['type'] == 'Flammingle' and a['Alive']]
            require(actual == expected, f'Post-capsule {local}: Flammingle HP {actual}, expected {expected}')
        def bodies(side):
            return [(a['spawn'], a['despawn']) for a in actors[side] if a['kind'] == 'Flammingle']
        require(bodies('original') == bodies('xsharp'), f"Flammingle lifetimes: {bodies('xsharp')}")
        for local in range(652, 733):
            frame = 1609 + local
            snapshot = json.loads((engine / 'actors' / f'{frame}.json').read_bytes())
            armor = next(a for a in snapshot['actors'] if a['type'] == 'RideArmor')
            player = next(a for a in snapshot['actors'] if a['type'] == 'Player')
            slot = frame * 8192 + 0xE18
            mounted = rows[frame]['original_state'] == '44'
            require(player['Visible'] == (not mounted), f'Post-capsule {local}: rider visibility differs')
            for axis, offset in [('x', 5), ('y', 8)]:
                coordinate = int.from_bytes(memory[slot + offset:slot + offset + 2], 'little')
                require(int(armor[axis]) == coordinate,
                        f"Post-capsule {local}: vehicle {axis} {armor[axis]}, expected {coordinate}")
    motion_end = 732 if assisted else 75
    actor_end = 186 if assisted else 75
    prefix = audit_lifetimes(memory, engine / 'actors', rows[1609:1610 + actor_end], frame_origin=1609)
    for field in ('spawn', 'active', 'despawn'):
        counts = prefix['events'][field]
        require(counts['sameFrame'] == counts['original'] == counts['xsharp'],
                f'{field} mismatch through {actor_end}: {counts}')
    for frame, row in enumerate(rows[:1610 + motion_end]):
        for field in ('dx', 'dy', 'dvx', 'dvy', 'x_residue', 'y_residue', 'vx_residue', 'vy_residue'):
            require(int(row[field]) == 0, f'Frame {frame}: {field} differs')
        if frame <= 1609 + actor_end:
            require(row['original_rng'] == row['xsharp_rng'], f'Frame {frame}: RNG differs')
        for field in ('camera_x', 'camera_y', 'health'):
            require(row['original_' + field] == row['xsharp_' + field], f'Frame {frame}: {field} differs')
    for i in range(27, 51):
        row = rows[1609 + i]
        require(row['original_state'] == '20' and row['xsharp_state'] in ('PRE_DASH', 'DASH'),
                f'Post-capsule {i}: first manual dash interrupted')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('reference', type=Path)
    parser.add_argument('engine', type=Path)
    args = parser.parse_args()
    verify(args.reference, args.engine)
