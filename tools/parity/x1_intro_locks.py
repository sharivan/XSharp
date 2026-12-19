"""Check Intro type-2 locks and splitters, including the pending allocation sample."""
from functools import cache
import json
from pathlib import Path
from zipfile import ZipFile


@cache
def _markers():
    level = Path(__file__).resolve().parents[2] / 'XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel'
    with ZipFile(level) as package:
        events = json.loads(package.read('events/native.json'))
    return {r['subtype']: (r['x'], r['y']) for r in events if r['type'] == 2 and r['id'] == 0}


LOCK = 'CameraLockTrigger'
LINE = 'ChangeDynamicPropertyTrigger'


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
            x, y = _markers()[rec[11]]
        original.append((slot, kind, rec[1], x << 16, y << 16))
    managed = sorted((e.get('cameraEventSlot') or 0, e['type'],
                      0 if e['Spawning'] else 2, e['x'], e['y'])
                     for e in entities if e['type'] in kinds and not e['MarkedToRemove']
                     and (e['Alive'] or e['Spawning']))
    return max(len(managed), len(original)), managed == original


def audit_locks(entities, frame):
    return _audit(entities, frame, (LOCK,))


def audit_camera_events(entities, frame):
    return _audit(entities, frame, (LOCK, LINE))
