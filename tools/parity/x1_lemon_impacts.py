"""Compare X1 ordinary buster impacts against the $09/01 small-effect slots."""
from collections import Counter


def audit_lemon_impacts(entities, frame):
    """Include unmatched and invisible effects, keeping each native slot distinct."""
    native = {}
    for slot, address in enumerate(range(0x1928, 0x1D08, 32)):
        z = frame[address:address + 32]
        if z[0] and z[10] == 9 and z[11] == 1:
            native[slot] = z
    actual = [e for e in entities if e['type'] == 'X1LemonImpact' and not e['MarkedToRemove']]
    if not native and not actual:
        return None

    def same(original, managed):
        return (Counter((slot, original(z)) for slot, z in native.items()) ==
                Counter((e['effectSlot'], managed(e)) for e in actual))

    # $81:F001 immediately ticks $AF:AE57. The last image retires at timer
    # one, giving four, two and one draws. XSharp expands those into seven
    # frames and advances the cursor after rendering, before tracing.
    ages = {(0, 4): 0, (0, 3): 1, (0, 2): 2, (0, 1): 3, (1, 2): 4, (1, 1): 5, (2, 2): 6}

    def native_animation(z):
        if not z[1]:
            return None
        image = z[23] & 127
        age = ages.get((image, z[19]))
        if (age is None or z[22] != 0x17 or int.from_bytes(z[20:22], 'little') != 0xAE57 + image * 3
                or z[15] != (0x80 if image == 2 else 0)):
            return ()  # An unknown initialized state must never match a pending allocation.
        return age, min(age + 1, 6), bool(z[14] & 128)

    return dict(
        lemonImpactAllocation=same(lambda z: z[1], lambda e: int(not e['Spawning'])),
        lemonImpactPosition=same(
            lambda z: (int.from_bytes(z[4:7], 'little') << 8, int.from_bytes(z[7:10], 'little') << 8),
            lambda e: (e['x'], e['y'])),
        # $84:A524 places the firing slot's address in +$1A instead of a speed.
        lemonImpactSource=same(lambda z: int.from_bytes(z[26:28], 'little'), lambda e: e['sourceShot']),
        lemonImpactAnimation=same(
            native_animation,
            lambda e: None if e['Spawning'] else (e['FrameCounter'], e['sprite']['frame'], e['sprite']['Visible'])))
