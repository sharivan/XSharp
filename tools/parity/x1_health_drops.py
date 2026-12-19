"""X1 $82:E342 health pickups. Compare every occupied and unoccupied slot pass."""
from collections import Counter


def _reference(z):
    pending = z[1] == 0
    # $82:E34E chooses the large script when the low seven bits are zero.
    small = bool(z[11] & 127)
    name = 'SmallHealthRecover' if small else 'BigHealthRecover'
    pose, draw = None, ()
    if not pending:
        image = z[23] & 127
        cursor = int.from_bytes(z[20:22], 'little') - (0xACAD if small else 0xAC9A)
        if cursor == 0 and z[19] == 8 and image == (6 if small else 2):
            pose = (0, 0)
            cell = (6, 138, 8, 8) if small else (3, 150, 14, 12)
        elif cursor in (5, 8, 11, 14) and z[19] in (1, 2):
            # The first cell loses a tick on the settlement dispatch. The
            # last entry loops to it, so tick 7 also shows that first pose.
            entry = (cursor - 5) // 3
            delta = (0, 1, 2, 1)[entry]
            if image != (7 if small else 3) + delta:
                raise ValueError('Health pickup image does not match its animation cursor')
            pose = (1, (entry * 2 + 1 - z[19]) % 8)
            cell = (22 + delta * 18, 138, 10, 8) if small else (19 + delta * 18, 150, 16, 12)
        else:
            raise ValueError(f'Unknown {name} script at {z[19:24].hex()}')
        if z[14] & 128:
            draw = ((*cell, cell[2] // 2, cell[3], False),)

    def word(offset, width=3):
        return int.from_bytes(z[offset:offset + width], 'little', signed=width == 2) * 256

    return name, pending, z[1] == 4 and z[2] == 6, word(4), word(7), word(26, 2), word(28, 2), pose, draw


def _managed(e):
    sprite, recovery = e['sprite'], e['recovery']
    pose = None if e['Spawning'] else (sprite['CurrentAnimationIndex'], sprite['frame'])
    draw = tuple(tuple(d[key] for key in ('left', 'top', 'width', 'height', 'pivotX', 'pivotY', 'mirrored'))
                 for d in recovery.get('draws') or ())
    return (e['type'], e['Spawning'], recovery['Collected'], e['x'], e['y'],
            sprite['vx'], sprite['vy'], pose, draw)


def audit_health_drops(entities, frame):
    expected = [_reference(frame[k:k + 48]) for k in range(0x1628, 0x1928, 48)
                if frame[k] and frame[k + 10] == 2]
    actual = [_managed(e) for e in entities if e['type'] in ('SmallHealthRecover', 'BigHealthRecover')
              and not e['MarkedToRemove']]
    if not expected and not actual:
        return None
    return {key: Counter(row[:n] for row in expected) == Counter(row[:n] for row in actual)
            for n, key in enumerate(('hpDropMotion', 'hpDropPose', 'hpDropDraw'), start=7)}
