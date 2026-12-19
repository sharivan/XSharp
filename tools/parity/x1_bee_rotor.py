"""Audit Bee Blader's independently allocated X1 rotor, including hidden updates."""
from collections import Counter


def audit_bee_rotor(entities, frame):
    """Compare one native small-effect scan with the matching scene trace."""
    native = {}
    for slot, address in enumerate(range(0x1928, 0x1D08, 32)):
        z = frame[address:address + 32]
        if z[0] and z[10] == 0x1F:
            native[slot] = z
    actual = [(e, e['beeRotor']) for e in entities
              if e['type'] == 'BeeBladerRotor' and not e['MarkedToRemove']]
    if not native and not actual:
        return None

    def same(original, managed):
        return (Counter((slot, original(z)) for slot, z in native.items()) ==
                Counter((e['effectSlot'], managed(e, rotor)) for e, rotor in actual))

    # $82:B904 stores the parent address and clears only the integer words
    # before $82:F486 selects the image. Position still matters on a hidden tick.
    result = dict(
        beeRotorAllocation=same(
            lambda z: (z[1] == 0, z[1], int.from_bytes(z[12:14], 'little')),
            lambda e, r: (e['Spawning'], r['Phase'], r['OwnerAddress'])),
        beeRotorPosition=same(
            lambda z: (int.from_bytes(z[4:7], 'little') << 8, int.from_bytes(z[7:10], 'little') << 8),
            lambda e, r: (e['x'], e['y'])))

    # A reserved slot still holds the previous owner's animation and timer.
    native = {slot: z for slot, z in native.items() if z[1]}
    actual = [(e, r) for e, r in actual if not e['Spawning']]
    if native or actual:
        # $AF:BE76 cycles four one-tick images. The final entry sets bit 7
        # before the cursor wraps. The six-tick sound divider is independent.
        result['beeRotorAnimation'] = same(
            lambda z: (z[22], z[23] & 127, z[19], int.from_bytes(z[20:22], 'little'),
                       z[15], bool(z[14] & 128)),
            lambda e, r: (0x36, r['Image'], 1, 0xBE76 + 3 * r['Image'],
                          0x80 if r['Image'] == 3 else 0, e['sprite']['Visible']))
        # When the local rotor atlas is installed, also check the selected
        # renderer frame. Headless packages may have no animation resource.
        result['beeRotorAnimation'] &= all(
            e['sprite'].get('frame') in (None, r['Image']) for e, r in actual)
        result['beeRotorSoundClock'] = same(lambda z: z[11], lambda e, r: r['SoundTimer'])

    # Attached rotors copy the owner's pixel words and ignore retained speeds.
    # $82:F4B7 writes launch velocity immediately, then $82:F4D2 integrates
    # from the next update. IntroSeries records sprite.vy positive upwards.
    native = {slot: z for slot, z in native.items() if z[1] == 4}
    actual = [(e, r) for e, r in actual if r['Phase'] == 4]
    if native or actual:
        result['beeRotorReleaseMotion'] = same(
            lambda z: (int.from_bytes(z[26:28], 'little', signed=True) << 8,
                       int.from_bytes(z[28:30], 'little', signed=True) << 8, z[30]),
            lambda e, r: (e['sprite']['vx'], e['sprite']['vy'], r['Gravity']))
    return result
