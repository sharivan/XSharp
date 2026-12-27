"""Guard the continuous capsule / post-capsule X1 movie boundary."""
import argparse
import csv
import json
from pathlib import Path

from audit_movie_motion import audit, require
from audit_x1_lifetimes import POOLS, audit_lifetimes


def verify_reused_slot(memory, actors, frame, address):
    """Compare a pending, running or retired record without rounding to pixels."""
    offset = frame * 8192 + address
    slot = memory[offset:offset+64]
    sample = json.loads((actors / f'{frame}.json').read_bytes())
    label = f'Frame {frame} slot ${address:04X}'
    require(sample['frame'] == frame and len(slot) == 64, f'{label}: incomplete sample')
    owned = [a for a in sample['actors'] if a['nativeSlot'] == address and
             (a['Alive'] or a['Spawning']) and not a['MarkedToRemove']]
    owner_count = int(bool(slot[0]))
    require(len(owned) == owner_count, f'{label}: expected {owner_count} owners, got {len(owned)}')
    if not owned:
        return
    actor, = owned
    pool, types = next((kind, types) for kind, addresses, types in POOLS if address in addresses)
    require(slot[10] in types, f'{label}: unmapped {pool} type {slot[10]:02X}')
    expected = dict(type=types[slot[10]], Alive=bool(slot[1]), Spawning=not slot[1],
                    x=int.from_bytes(slot[4:7], 'little') / 256, y=int.from_bytes(slot[7:10], 'little') / 256)
    if slot[1]:
        # Before the first dispatch the speed and script belong to the last occupant.
        expected.update(vx=int.from_bytes(slot[26:28], 'little', signed=True) / 256,
                        vy=-int.from_bytes(slot[28:30], 'little', signed=True) / 256)
        if pool == 'enemy':
            expected.update(health=slot[0x27] & 127)
        if expected['type'] == 'Jamminger':
            expected.update(Visible=bool(slot[14] & 128), jamminger=dict(
                phase=slot[1], subphase=slot[2], timer=slot[0x34], image=slot[23] & 127,
                cursor=int.from_bytes(slot[20:22], 'little'), remaining=slot[19]))
    for key, value in expected.items():
        require(actor.get(key) == value, f'{label}: {key} = {actor.get(key)}, expected {value}')


def verify_slot_reuse(memory, actors, *, assisted):
    # The first muzzle should already have inherited the vacant shot speed and
    # fraction. Both clips run independently of any logic holds up to post 75.
    for frame in (85, 86, 930, 931, 1609 + 26, 1609 + 27):
        verify_reused_slot(memory, actors, frame, 0x1228)
    if not assisted:
        return
    # All six pursuits, including the three occupied records held at post 197.
    # Check both neighbors of each occupied interval to catch early admission
    # and late retirement independently of the next camera placement.
    spans = set()
    for frame in range(1610, 2342):
        for address in range(0x0E68, 0x1228, 64):
            offset = frame * 8192 + address
            if memory[offset] and memory[offset + 10] == 0x36:
                spans.add((frame, address))
    require(len(spans) == 267, 'Unexpected post-capsule Jamminger sample count')
    for frame, address in sorted({(i + d, addr) for i, addr in spans for d in (-1, 0, 1)}):
        verify_reused_slot(memory, actors, frame, address)
    # Stationary placements immediately before and after the two pursuits
    # sharing $0EE8 expose the retained fractions across both lethal updates.
    for local in (181, 182, 183, 184, 215, 216, 388, 389, 390):
        verify_reused_slot(memory, actors, 1609 + local, 0x0EE8)
    for local in range(379, 386):
        verify_reused_slot(memory, actors, 1609 + local, 0x1228)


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
    verify_slot_reuse(memory, engine / 'actors', assisted=report['nativeCadenceAssistance'])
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
        launch = 1609 + 181
        snapshot = json.loads((engine / 'actors' / f'{launch}.json').read_bytes())
        shot = next(a for a in snapshot['actors'] if a['type'] == 'X1FullCharge')
        require((int(shot['x']), int(shot['y'])) == (3222, 651), 'Early jump full charge attachment differs')
        # The first Flammingle occupies $0EE8. The camera allocates it one
        # update before initialization, so compare HP only from 183 onward.
        for local in range(183, 217):
            frame = 1609 + local
            slot = frame * 8192 + 0xEE8
            expected = [memory[slot + 0x27] & 127] if memory[slot] and memory[slot + 10] == 4 else []
            snapshot = json.loads((engine / 'actors' / f'{frame}.json').read_bytes())
            actual = [a['health'] for a in snapshot['actors'] if a['type'] == 'Flammingle' and a['Alive']]
            require(actual == expected, f'Post-capsule {local}: Flammingle HP {actual}, expected {expected}')

        def lifetimes(side, kind):
            return [(a['spawn'], a['despawn']) for a in actors[side] if a['kind'] == kind]

        for kind in ('Flammingle', 'Jamminger', 'BigHealthRecover'):
            expected = lifetimes('original', kind)
            actual = lifetimes('xsharp', kind)
            require(expected and expected == actual, f"{kind} lifetimes: {actual}, expected {expected}")
        # $2F/01 is an event slot, handed over to the separate fixed vehicle
        # slot on the next update. Compare the transition independently.
        event = next(a for a in actors['original'] if a['kind'] == 'enemy/2F')
        vehicle = next(a for a in actors['xsharp'] if a['kind'] == 'RideArmor')
        require(memory[(1609 + event['spawn']) * 8192 + int(event['slot'], 16) + 11] == 1 and
                all(vehicle[k] == event[k] for k in ('spawn', 'x', 'y')) and
                vehicle['active'] == event['despawn'] == 590 and vehicle['despawn'] is None,
                'Neutral vehicle event or fixed-slot handoff differs')
        for local in range(590, 733):
            frame = 1609 + local
            snapshot = json.loads((engine / 'actors' / f'{frame}.json').read_bytes())
            armor = next(a for a in snapshot['actors'] if a['type'] == 'RideArmor')
            player = next(a for a in snapshot['actors'] if a['type'] == 'Player')
            slot = frame * 8192 + 0xE18
            require(memory[slot] != 0, f'Post-capsule {local}: empty native vehicle slot')
            mounted = rows[frame]['original_state'] == '44'
            require(player['Visible'] == (not mounted), f'Post-capsule {local}: rider visibility differs')
            for axis, offset in [('x', 5), ('y', 8)]:
                coordinate = int.from_bytes(memory[slot + offset:slot + offset + 2], 'little')
                require(int(armor[axis]) == coordinate,
                        f"Post-capsule {local}: vehicle {axis} {armor[axis]}, expected {coordinate}")
    motion_end = 732 if assisted else 75
    prefix = actors if assisted else audit_lifetimes(memory, engine / 'actors', rows[1609:1610 + motion_end], frame_origin=1609)
    for field in ('spawn', 'active', 'despawn'):
        counts = prefix['events'][field]
        require(counts['sameFrame'] == counts['original'] == counts['xsharp'],
                f'{field} mismatch through {motion_end}: {counts}')
    for frame, row in enumerate(rows[:1610 + motion_end]):
        for field in ('dx', 'dy', 'dvx', 'dvy', 'x_residue', 'y_residue', 'vx_residue', 'vy_residue'):
            require(int(row[field]) == 0, f'Frame {frame}: {field} differs')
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
