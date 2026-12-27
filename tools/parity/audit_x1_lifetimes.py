"""Compare X1 actor lifetimes from WRAM and post-update XSharp snapshots.

Only map reviewed pools and types. Slots and entity indexes are local identities,
never cross-engine join keys. A missing boundary is not an observed event.
"""
from collections import Counter
import json
from pathlib import Path

PLACEMENTS = {0x0F: 'Crusher', 0x11: 'RoadAttacker', 0x22: 'BeeBlader',
              0x27: 'BallDeVoux', 0x29: 'GunVolt',
              0x36: 'Jamminger', 0x04: 'Flammingle',
              0x53: 'SnowShooter', 0x54: 'Snowball', 0x57: 'Igloo',
              0x51: 'RayBit', 0x0B: 'AxeMax', 0x19: 'BombBeen',
              0x15: 'Spiky', 0x2D: 'BattonBone', 0x4D: 'ArmorCapsule'}
PLACED_TYPES = set(PLACEMENTS.values()) | {'BattonM501'}
POOLS = [
    ('enemy', range(0xE68, 0x1228, 64), {**PLACEMENTS, 0x3A: 'Tombot'}),
    ('shot', range(0x1228, 0x1428, 64), {0: 'BusterLemon', 1: 'BusterSemiCharged', 3: 'X1FullCharge', 6: 'BusterLemon'}),
    ('child', range(0x1428, 0x1628, 64), {0x0B: 'BombBeenBomb', 0x23: 'SnowShooterShot'}),
    ('item', range(0x1628, 0x1928, 48), {}),
    ('effect', range(0x1928, 0x1D08, 32), {2: 'X1SmallExplosionEffect'}),
]
TYPES = PLACED_TYPES | {kind for _, _, mapping in POOLS for kind in mapping.values()} | {
    'X1LemonImpact', 'AxeMaxTrunkBase', 'AxeMaxTrunk', 'SmallAmmoRecover', 'BigAmmoRecover', 'BigHealthRecover', 'SmallHealthRecover'}


def native_actors(frame):
    for pool, slots, mapping in POOLS:
        for slot in slots:
            if not frame[slot]:
                continue
            data = frame[slot:slot+32]
            kind = mapping.get(data[10])
            if pool == 'enemy' and data[10] == 0x2D and data[11] == 0:
                kind = 'BattonM501'
            if pool == 'child' and data[10] == 8:
                kind = {2: 'AxeMaxTrunkBase', 3: 'AxeMaxTrunk'}.get(data[12])
            if pool == 'effect' and data[10] == 9:
                # $09/00 is also emitted under the vehicle during dash and landing.
                kind = 'X1LemonImpact' if data[11] == 1 else f'effect/09/{data[11]:02X}'
            if pool == 'item' and data[10] == 1:
                kind = {0: 'BigAmmoRecover', 1: 'SmallAmmoRecover'}.get(data[11])
            if pool == 'item' and data[10] == 2:
                # Rev 1 $84:A3B9 loads 02 for small health, unlike small ammo (01).
                kind = {0: 'BigHealthRecover', 1: 'SmallHealthRecover', 2: 'SmallHealthRecover'}.get(data[11])
            kind = kind or f'{pool}/{data[10]:02X}'
            yield f'{slot:04X}', kind, bool(data[1]), int.from_bytes(data[5:7], 'little'), int.from_bytes(data[8:10], 'little')


def host_actors(snapshot):
    for a in snapshot['actors']:
        if (a['Alive'] or a['Spawning']) and not a['MarkedToRemove']:
            yield a['Index'], a['type'], a['Alive'], int(a['x'] // 1), int(a['y'] // 1)


class Lifetimes:
    def __init__(self):
        self.live = {}
        self.records = []

    def update(self, frame, actors, camera, initial):
        current = {}
        for slot, kind, active, x, y in actors:
            key = (slot, kind)
            if key in current:
                raise ValueError(f'Duplicate actor at frame {frame}: {key}')
            entry = self.live.get(key)
            # A recycled native slot may hold another placement of the same
            # type before the next snapshot (Penguin ending, $0FE8 at 365).
            if (entry is not None and kind in PLACED_TYPES and not active
                    and (entry.get('alreadyActive') or entry['active'] is not None)
                    and (entry['x'], entry['y']) != (x, y)):
                entry['despawn'] = frame
                entry = None
            if entry is None:
                entry = dict(slot=slot, kind=kind, x=x, y=y, spawn=None if initial else frame,
                             active=None, despawn=None, firstInside=None, lastInside=None)
                self.records.append(entry)
            if active and entry['active'] is None and not initial and not entry.get('alreadyActive'):
                entry['active'] = frame
            if initial and active:
                entry['alreadyActive'] = True
            if active and 0 <= x - camera[0] < 256 and 0 <= y - camera[1] < 224:
                if entry['firstInside'] is None:
                    entry['firstInside'] = frame
                entry['lastInside'] = frame
            current[key] = entry
        for key in self.live.keys() - current.keys():
            self.live[key]['despawn'] = frame
        self.live = current


def compare(native, host):
    # Match placed enemies by exact map coordinates. Compare transient events
    # as multisets to avoid pairing a missed shot with the next one.
    def key(entry):
        if entry['kind'] in PLACED_TYPES:
            return entry['kind'], entry['x'], entry['y']
        return (entry['kind'],)

    def events(records, field):
        return Counter((*key(a), a[field]) for a in records if a[field] is not None and a['kind'] in TYPES)

    result = {}
    for field in ('spawn', 'active', 'despawn'):
        source, actual = events(native, field), events(host, field)
        result[field] = dict(original=source.total(), xsharp=actual.total(), sameFrame=(source & actual).total(),
                             onlyOriginal=sorted((source - actual).elements(), key=lambda event: event[-1]),
                             onlyXSharp=sorted((actual - source).elements(), key=lambda event: event[-1]))
    return result


def audit_lifetimes(scene, directory, rows, *, frame_origin=0):
    native, host = Lifetimes(), Lifetimes()
    start = int(rows[0]['frame'])
    for offset, row in enumerate(rows):
        frame = start + offset
        snapshot = json.loads((Path(directory) / f'{frame}.json').read_text(encoding='utf-8-sig'))
        block = scene[frame*8192:(frame+1)*8192]
        if len(block) != 8192 or int(row['frame']) != frame or snapshot['frame'] != frame:
            raise ValueError(f'Incomplete or misaligned actor trace at {frame}')
        for prefix, trace, actors in [('original', native, native_actors(block)), ('xsharp', host, host_actors(snapshot))]:
            camera = tuple(float(row[f'{prefix}_camera_{axis}']) for axis in ('x', 'y'))
            trace.update(frame - frame_origin, actors, camera, offset == 0)
    return dict(firstFrame=start - frame_origin, lastFrame=int(rows[-1]['frame']) - frame_origin,
                criterion='Placed enemies by type and initial XY. Other events by type and frame, with multiplicity.',
                visibility='First and last active origin inside a 256x224 camera rectangle, not pixel visibility.',
                events=compare(native.records, host.records),
                unclassifiedOriginal=sorted({a['kind'] for a in native.records} - TYPES),
                unclassifiedXSharp=sorted({a['kind'] for a in host.records} - TYPES),
                original=native.records, xsharp=host.records)
