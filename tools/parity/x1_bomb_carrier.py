"""Track the Bomb Been carrier separately from its three possible child slots."""

from collections import Counter


def _native(z):
    # $82:9F8D initializes the carrier on its first dispatch. A reserved
    # slot can still contain its previous owner's timers and velocities.
    x = int.from_bytes(z[4:7], 'little') << 8
    y = int.from_bytes(z[7:10], 'little') << 8
    vx = int.from_bytes(z[26:28], 'little', signed=True) << 8
    vy = int.from_bytes(z[28:30], 'little', signed=True) << 8
    motion = (x, y, vx, vy, (z[39] & 127) << 16)
    phase = z[1]
    remaining = z[0x35] if phase in (4, 6) else z[0x38] if phase in (2, 8) else 0
    salvo = (z[2], bool(z[0x39] & 128)) if phase == 6 else None
    state = (motion, phase, remaining, z[0x37], salvo)
    return motion, state, (state, z[23] & 127, bool(z[14] & 128))


def _managed(e):
    sprite = e['sprite']
    carrier = e['bombCarrier']
    motion = (e['x'], e['y'], sprite['vx'], sprite['vy'], sprite['hp'])
    salvo = (carrier['salvo'], carrier['left']) if carrier['phase'] == 6 else None
    state = (motion, carrier['phase'], carrier['remaining'], carrier['history'], salvo)
    return motion, state, (state, carrier['image'], sprite['Visible'])


def audit_bomb_carrier(entities, frame):
    expected = [_native(frame[i:i+64]) for i in range(0xE68, 0x1228, 64)
                if frame[i] and frame[i+1] and frame[i+10] == 0x19]
    actual = [_managed(e) for e in entities
              if e['type'] == 'BombBeen' and not e['MarkedToRemove'] and not e['Spawning']]
    if not expected and not actual:
        return None
    return {key: Counter(row[index] for row in expected) == Counter(row[index] for row in actual)
            for index, key in enumerate(('bombCarrierMotion', 'bombCarrierState', 'bombCarrierImage'))}
