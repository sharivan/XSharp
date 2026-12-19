"""Compare every Spiky, including pending camera births and hidden wheels."""

from collections import Counter


def _word(record, offset, *, signed=False):
    return int.from_bytes(record[offset:offset + 2], 'little', signed=signed)


def _native(z):
    x = int.from_bytes(z[4:7], 'little') << 8
    y = int.from_bytes(z[7:10], 'little') << 8
    if not z[1]:
        # Slot reservation writes position but leaves the old script, wheel
        # scratch bytes and velocity intact until the first dispatch.
        return x, y, True
    # $82:9EBD only reads +$34 as a countdown when +$3B is set.
    # $82:9BE8 masks the high bit of the spent HP byte. The final
    # hit also sets the one-update death latch before retirement.
    return (x, y, False,
            z[1], z[2], z[3], z[0x38],
            z[0x2B], z[0x2E], z[0x2D], z[0x2F], z[0x1E],
            z[0x34] if z[0x3B] else 0,
            _word(z, 0x1A, signed=True), _word(z, 0x1C, signed=True),
            bool(z[0x11] & 0x40), bool(z[0x0E] & 0x80),
            bool(z[0x3D]), bool(z[0x3E]), z[0x27] << 16,
            _word(z, 0x14), z[0x13], z[0x0F], z[0x17] & 0x7F)


def _managed(e):
    if e['Spawning']:
        return (e['x'], e['y'], True) if not e['Alive'] else None
    if not e.get('spiky'):
        return None
    c, sprite = e['spiky'], e['sprite']
    a = c['Animation']
    # The control uses signed 8.8 speeds. The host exports signed 16.16,
    # with positive Y upward in IntroSeries. Check both representations.
    state = 2 if c['Phase'] == 4 else 1 if c['Subphase'] == 4 else 0
    if not (e['Alive'] and c['Alive'] and e['phase'] == c['Phase'] and
            e['CurrentStateID'] == sprite['CurrentAnimationIndex'] == state and
            sprite['frame'] == a['Frame'] and sprite['Visible'] == c['Visible'] and
            sprite['vx'] == c['Horizontal'] << 8 and sprite['vy'] == c['Upward'] << 8):
        return None
    hp = sprite['hp']
    if hp == 0 and c['DeathCounter']:
        hp = 0x80 << 16  # $82:9BF8 spent-HP marker on the exposed wheel.
    return (e['x'], e['y'], False,
            c['Phase'], c['Subphase'], c['SlopePhase'], c['Grade'],
            c['Contact'], c['Below'], c['Side'], c['Airborne'], c['Gravity'],
            c['DeathCounter'], c['Horizontal'], c['Upward'], c['Right'], c['Visible'],
            c['Destruction'], c['SuppressDrop'], hp,
            a['ScriptAddress'], a['Remaining'], a['Flags'], a['Frame'])


def audit_spiky(entities, frame):
    """Return native occupied count and full-record equality for one video sample."""
    native = Counter(_native(frame[i:i+64]) for i in range(0x0E68, 0x1228, 64)
                     if frame[i] and frame[i+10] == 0x15)
    actual = Counter(_managed(e) for e in entities
                     if e['type'] == 'Spiky' and not e['MarkedToRemove'])
    return sum(native.values()), native == actual
