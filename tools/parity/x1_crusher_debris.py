"""Compare X1 Crusher terrain fragments with the $12 small-effect slots."""
from collections import Counter


def audit_crusher_debris(entities, frame):
    """Match each fragment by allocation, even when offscreen or not drawn."""
    native = {}
    for slot, address in enumerate(range(0x1928, 0x1D08, 32)):
        z = frame[address:address + 32]
        if z[0] and z[10] == 0x12:
            native[slot] = z
    actual = [(e, e['crusherDebris']) for e in entities
              if e['type'] == 'CrusherDebris' and not e['MarkedToRemove']]
    if not native and not actual:
        return None

    def same(original, managed):
        return (Counter((slot, original(z)) for slot, z in native.items()) ==
                Counter((e['effectSlot'], managed(e, d)) for e, d in actual))

    # $82:8AAC writes the head's X and Y+32 in whole pixels, preserving both
    # fractions. Speeds and presentation belong to the new owner only once
    # $81:F437 has initialized it.
    result = dict(
        crusherDebrisAllocation=same(
            lambda z: (z[1], z[11]), lambda e, d: (int(not e['Spawning']), d['Variant'])),
        crusherDebrisPosition=same(
            lambda z: (int.from_bytes(z[4:7], 'little') << 8, int.from_bytes(z[7:10], 'little') << 8),
            lambda e, d: (e['x'], e['y'])))
    native = {slot: z for slot, z in native.items() if z[1]}
    actual = [(e, d) for e, d in actual if not e['Spawning']]
    if native or actual:
        result['crusherDebrisVelocity'] = same(
            lambda z: (int.from_bytes(z[26:28], 'little', signed=True) << 8,
                       int.from_bytes(z[28:30], 'little', signed=True) << 8, z[30]),
            lambda e, d: (e['sprite']['vx'], e['sprite']['vy'], d['Gravity']))
        result['crusherDebrisTimer'] = same(lambda z: z[12], lambda e, d: d['Timer'])
        # Each $86:DDDD selector holds one image. $81:F47D advances gravity
        # and the lifetime but never advances the animation cursor.
        result['crusherDebrisAnimation'] = same(
            lambda z: (z[22], z[23] & 127, z[19], int.from_bytes(z[20:22], 'little'), z[15]),
            lambda e, d: (0x20, d['Image'], 8, 0xB348 + (d['Image'] - 17) * 5, 0x80))
        # Even lifetimes skip $82:80B4 and may leave bit 0 from the last draw.
        result['crusherDebrisVisibility'] = same(
            lambda z: bool(z[14] & 128), lambda e, d: e['sprite']['Visible'])
    return result
