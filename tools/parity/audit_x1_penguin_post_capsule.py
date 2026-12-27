"""Guard the continuous capsule / post-capsule X1 movie boundary."""
import argparse
import csv
import hashlib
import json
from pathlib import Path

from audit_movie_motion import audit, require, verify_x1_resources
from audit_x1_lifetimes import POOLS, audit_lifetimes


def verify_reused_slot(memory, actors, frame, address):
    sample = json.loads((actors / f'{frame}.json').read_bytes())
    verify_sample_slot(memory, sample, frame, address)


def verify_sample_slot(memory, sample, frame, address):
    """Compare a pending, running or retired record without rounding to pixels."""
    offset = frame * 8192 + address
    slot = memory[offset:offset+64]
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
        elif expected['type'] == 'Tombot':
            expected.update(Visible=bool(slot[14] & 128), direction='RIGHT' if slot[17] & 64 else 'LEFT',
                            tombot=dict(phase=slot[1], subphase=slot[2], timer=slot[0x34], interval=slot[0x35],
                                        angle=slot[0x36], turnPending=bool(slot[0x37]), image=slot[23] & 127,
                                        cursor=int.from_bytes(slot[20:22], 'little'), remaining=slot[19]))
    for key, value in expected.items():
        require(actor.get(key) == value, f'{label}: {key} = {actor.get(key)}, expected {value}')


def verify_slot_reuse(memory, actors, *, assisted, scheduled=False):
    # The first muzzle should already have inherited the vacant shot speed and
    # fraction. Both clips run independently of any logic holds up to post 75.
    for frame in (85, 86, 930, 931, 1609 + 26, 1609 + 27):
        verify_reused_slot(memory, actors, frame, 0x1228)
    if not (assisted or scheduled):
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


def verify_timing(report, scheduled, repeats):
    assisted = report['nativeCadenceAssistance']
    require(report.get('transferTiming', False) is scheduled,
            'Expected --transfer-timing playback for --scheduled audit' if scheduled
            else 'Use --scheduled to audit transfer timing')
    require(not scheduled or not assisted, 'Scheduled playback cannot use cadence assistance')
    expected = repeats if assisted else 0
    require(report['heldUpdates'] == expected and
            report['timingAssistance'] == dict(enabled=assisted, heldUpdates=expected),
            'Inconsistent reported cadence assistance')
    return scheduled or assisted


def verify_dispatches(memory, actors):
    """Check both queue windows and the separate main-task interruption."""
    tracked = {'Player', 'Jamminger', 'Flammingle', 'X1FullCharge', 'BusterLemon',
               'X1DashDust', 'X1SmallExplosionEffect'}

    def ages(frame):
        sample = json.loads((actors / f'{frame}.json').read_bytes())
        require(sample['frame'] == frame, f'Wrong actor sample at {frame}')
        verify_x1_resources(f'Frame {frame}: ', sample, memory, frame * 8192)
        return {(a['type'], a['Index']): a['actorFrame'] for a in sample['actors']
                if a['type'] in tracked and a['Alive'] and not a['MarkedToRemove']}

    repeats, checked = [], 0
    for local in range(1, 733):
        frame = 1609 + local
        previous, current = (frame - 1) * 8192, frame * 8192
        if not (memory[previous + 0x40] or memory[current + 0x40] or 195 <= local <= 199):
            continue
        step = (memory[current + 0xB9C] - memory[previous + 0xB9C]) & 255
        before, after = ages(frame - 1), ages(frame)
        shared = before.keys() & after.keys()
        require(step in (0, 1) and sum(name == 'Player' for name, _ in shared) == 1,
                f'Post-capsule {local}: player or logic clock missing')
        if not step:
            require(before == after, f'Post-capsule {local}: actor changed during wait')
            if memory[previous + 0x90] == 3:
                repeats.append((local, 'decoder'))
            else:
                require(memory[previous + 0x30] == 3 and not memory[previous + 0x40] and
                        sum(name == 'Jamminger' for name, _ in shared) == 3,
                        f'Post-capsule {local}: missing main-task wait or Jamminger')
                repeats.append((local, 'main'))
        for key in shared:
            require(after[key] - before[key] == step, f'Post-capsule {local}: {key} dispatch differs')
        checked += 1
    require(checked == 45 and repeats == [(76, 'decoder'), (197, 'main'), (549, 'decoder')],
            'Unexpected post-capsule dispatch windows')


def verify(reference, engine, *, scheduled=False, write_lifetimes=True):
    audit(reference, engine)
    meta = json.loads((reference / 'metadata.json').read_bytes())
    report = json.loads((engine / 'report.json').read_bytes())
    offsets = [s['offset'] for s in meta['segments']]
    require((offsets == [0, 1609] and meta['frames'] == 2341) or
            (offsets == [0, 1609, 2341] and meta['frames'] == 2945),
            'Expected the capsule, post-capsule and optional ride armor recordings')
    require(report['initialCameraBounds'] and report['muted'] and report['restoredIdleCapsules'] == 1,
            'Expected muted playback from the capsule savestate')
    with (engine / 'comparison.csv').open(newline='') as stream:
        rows = list(csv.DictReader(stream))
    memory = (reference / 'scene.bin').read_bytes()
    require(len(memory) == (meta['frames'] + 1) * 8192 and
            hashlib.sha256(memory).hexdigest().upper() == meta['scene_sha256'] == report['referenceSceneSha256'],
            'Unexpected source scene')
    total_repeats = sum(memory[i * 8192 + 0xB9C] == memory[(i - 1) * 8192 + 0xB9C]
                        for i in range(1, meta['frames'] + 1))
    complete = verify_timing(report, scheduled, total_repeats)
    if scheduled:
        require(report['configuration']['playerProfile'] == 'x1-strict', 'Expected strict X1 playback')
        verify_dispatches(memory, engine / 'actors')
    # A third segment can continue past the same boundary. The audit
    # below certifies only the capsule and post-capsule recordings.
    rows = rows[:2342]
    verify_slot_reuse(memory, engine / 'actors', assisted=report['nativeCadenceAssistance'], scheduled=scheduled)
    repeats = [i for i in range(1, 733) if memory[(1609 + i)*8192 + 0xB9C] == memory[(1608 + i)*8192 + 0xB9C]]
    require(repeats == [76, 197, 549], 'Unexpected reference logic cadence')
    actors = audit_lifetimes(memory, engine / 'actors', rows[1609:], frame_origin=1609)
    if write_lifetimes:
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
    if complete:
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
    motion_end = 732 if complete else 75
    prefix = actors if complete else audit_lifetimes(memory, engine / 'actors', rows[1609:1610 + motion_end], frame_origin=1609)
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
    parser.add_argument('--scheduled', action='store_true', help='Require autonomous X1 transfer timing')
    args = parser.parse_args()
    verify(args.reference, args.engine, scheduled=args.scheduled)
