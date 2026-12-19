"""Check Intro type-2 locks and splitters, including the pending allocation sample."""
from functools import cache
import json
from pathlib import Path
from zipfile import ZipFile


@cache
def _placements():
    level = Path(__file__).resolve().parents[2] / 'XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel'
    with ZipFile(level) as package:
        events = json.loads(package.read('events/native.json'))
    # $80:DD8F stores the address of the five-byte WRAM event, following
    # the 257 column offsets at $7E:F800. The index includes other types.
    return {0xFA02 + 5 * r['index']: r for r in events
            if r['type'] == 2 and (r['id'] in (0, 0x0B) or 0x15 <= r['id'] <= 0x1A)}


@cache
def _markers():
    return {r['subtype']: (r['x'], r['y']) for r in _placements().values() if r['id'] == 0}


LOCK = 'CameraLockTrigger'
LINE = 'ChangeDynamicPropertyTrigger'

# $86:E4FC -> $86:E646 etc. Pointer, horizontal and vertical region
# bounds, then the exclusive world bottom requested via $86:ECD0.
REGIONS = ((0xE646, 2496, 2559, 256, 400, 480),
           (0xE650, 2560, 2623, 256, 400, 736),
           (0xE65A, 3360, 3423, 256, 400, 736),
           (0xE664, 3424, 3487, 256, 400, 480))


def _audit(entities, frame, kinds):
    original = []
    for slot in range(0x1D08, 0x1E08, 16):
        rec = frame[slot:slot+16]
        if not rec[0]:
            continue
        kind = LOCK if rec[10] == 0 else LINE if 0x15 <= rec[10] <= 0x1A else None
        if kind not in kinds:
            continue
        if kind == LINE or rec[1] == 0:
            x, y = int.from_bytes(rec[5:7], 'little'), int.from_bytes(rec[8:10], 'little')
        else:
            # $81:F6B8 now stores a pointer and scratch words at +4..9.
            x, y = _markers().get(rec[11], (-1, -1))
        original.append((slot, kind, rec[1], x << 16, y << 16))
    managed = sorted((e.get('cameraEventSlot') or 0, e['type'],
                      0 if e['Spawning'] else 2, e['x'], e['y'])
                     for e in entities if e['type'] in kinds and not e['MarkedToRemove']
                     and (e['Alive'] or e['Spawning']))
    return max(len(managed), len(original)), managed == original


def audit_checkpoint(entities, frame):
    """Compare the streamed $0B record before and after the first dispatch."""
    native = []
    modes = ('PastX', 'PastY', 'AtOrBeforeX', 'AtOrBeforeY')
    for address in range(0x1D08, 0x1E08, 16):
        rec = frame[address:address+16]
        if not rec[0] or rec[10] != 0x0B:
            continue
        x, y = (int.from_bytes(rec[i:i+2], 'little') for i in (5, 8))
        marker = _placements().get(int.from_bytes(rec[12:14], 'little'))
        if (rec[0] != 1 or rec[1] not in (0, 1) or rec[2] != ((rec[11] & 64) if rec[1] else 0)
                or rec[3] or rec[14] or rec[15] or marker is None
                or (marker['id'], marker['subtype'], marker['x'], marker['y']) != (11, rec[11], x, y)):
            return len(native) + 1, False
        native.append((address, rec[1] == 0, x << 16, y << 16, modes[rec[11] >> 6], rec[11] & 63, False))
    managed = []
    for actor in entities:
        if (actor['type'] != 'CheckpointTriggerOnce' or actor['MarkedToRemove']
                or not (actor['Alive'] or actor['Spawning'])):
            continue
        values = actor.get('checkpointEvent') or {}
        if values.get('activation') != 'Touch':
            managed.append((actor.get('cameraEventSlot') or 0, actor['Spawning'], actor['x'], actor['y'],
                            values.get('activation'), values.get('target'), values.get('Triggered')))
    return max(len(native), len(managed)), native == sorted(managed)


def audit_locks(entities, frame):
    return _audit(entities, frame, (LOCK,))


def audit_camera_events(entities, frame):
    return _audit(entities, frame, (LOCK, LINE))


def audit_splitter_sides(entities, frame):
    """Compare actual controller history, independently of the current player position."""
    native = {}
    for slot in range(0x1D08, 0x1E08, 16):
        rec = frame[slot:slot+16]
        kind = rec[10] - 0x15
        if not rec[0] or not 0 <= kind < 6:
            continue
        # $83:FD95 initializes the latch at the first dispatch. A newly
        # allocated record also contains zero, but has not observed X yet.
        side = {(0, 0): None, (2, 0): 'FORWARD', (2, 2): 'BACKWARD'}.get((rec[1], rec[2]), 'INVALID')
        native[slot] = (rec[1], side, 'VERTICAL' if kind < 3 else 'HORIZONTAL',
                        ('OBJECT_TILE', 'BACKGROUND_TILE', 'PALETTE')[kind % 3],
                        rec[11] & 15, rec[11] >> 4)
    active = [e for e in entities if e['type'] == LINE and not e['MarkedToRemove']
              and (e['Alive'] or e['Spawning'])]
    count = max(len(active), len(native))
    for e in active:
        expected = native.pop(e.get('cameraEventSlot'), None)
        state = e.get('splitter')
        if expected is None or not state or 'side' not in state:
            return count, False
        actual = (0 if e['Spawning'] else 2, state['side'], state.get('orientation'),
                  state.get('property'), state.get('Forward'), state.get('Backward'))
        if expected != actual or expected[1] == 'INVALID':
            return count, False
    return count, not native


def audit_camera_records(entities, frame):
    """Also verify the event reference, bounds and initialized lock scratch words."""
    count, aligned = audit_camera_events(entities, frame)
    if not count or not aligned:
        return count, aligned
    if not audit_splitter_sides(entities, frame)[1]:
        return count, False
    for e in entities:
        if e['type'] not in (LOCK, LINE) or e['MarkedToRemove'] or not (e['Alive'] or e['Spawning']):
            continue
        slot = e['cameraEventSlot']
        rec = frame[slot:slot+16]
        if rec[0] != 1 or rec[3] or rec[14] or rec[15]:
            return count, False
        event = _placements().get(int.from_bytes(rec[12:14], 'little'))
        if not event or (event['id'], event['subtype'], event['x'] << 16, event['y'] << 16) != (
                rec[10], rec[11], e['x'], e['y']):
            return count, False
        if e['type'] == LINE:
            continue
        region = e.get('cameraRegion')
        if not region or rec[2] or rec[11] >= len(REGIONS):
            return count, False
        pointer, *bounds = REGIONS[rec[11]]
        if [region.get(field) for field in ('left', 'right', 'top', 'bottom', 'maxY')] != bounds:
            return count, False
        if rec[1] == 2:
            # $81:F722 overwrites the temporary horizontal pair with the
            # final vertical window. The world scroll includes camera shake.
            top = region.get('scrollY')
            if top is None or [int.from_bytes(rec[k:k+2], 'little') for k in (4, 6, 8)] != [
                    pointer, (top + 320) & 65535, (top - 64) & 65535]:
                return count, False
    return count, True
