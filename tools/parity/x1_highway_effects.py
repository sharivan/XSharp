"""Compare X1 falling highway effects and live or imported Bee Blader impacts."""
import base64
from collections import Counter


class ImportedBeeImpactAudit:
    """Follow only initialized $22 deck impacts from the imported snapshot.

    Pass None for a continuous replay without a new import. Call once for each
    subsequent frame, including the frame in which the last owner disappears.
    """

    def __init__(self, initial):
        self._slots = None if initial is None else {
            slot: initial[address + 11]
            for slot, address in enumerate(range(0x1928, 0x1D08, 32))
            if initial[address] and initial[address + 1] and initial[address + 10] == 0x22
            and initial[address + 11] in (3, 4)
        }

    def __call__(self, entities, frame):
        if self._slots is None:
            return None
        actual = []
        for e in entities:
            if e['type'] != 'HighwayCollapseEffect' or e['MarkedToRemove']:
                continue
            fx = e['highwayEffect']
            if fx['Imported'] and not fx['Debris'] and fx['Variant'] in (3, 4):
                actual.append((e, fx))
        if not self._slots and not actual:
            return None

        # $82:8398 clears the routine without clearing the selector. Once a
        # slot is released, never follow another owner, even of the same kind.
        native = {}
        for slot, variant in self._slots.items():
            address = 0x1928 + slot * 32
            z = frame[address:address + 32]
            if z[0] and z[1] and z[10] == 0x22 and z[11] == variant:
                native[slot] = z
        self._slots = {slot: self._slots[slot] for slot in native}

        return _compare_impacts(native, actual, 'importedBeeImpact')


def audit_bee_impacts(entities, frame):
    """Check the stationary effects in their real slots, even outside the draw window."""
    native = {}
    for slot, start in enumerate(range(0x1928, 0x1D08, 32)):
        z = frame[start:start + 32]
        if z[0] and z[10] == 0x22 and z[11] in (3, 4):
            native[slot] = z
    actual = [(e, fx) for e in entities
              if e['type'] == 'HighwayCollapseEffect' and not e['MarkedToRemove']
              and (fx := e['highwayEffect']) and not fx['Debris'] and fx['Variant'] in (3, 4)]
    if not native and not actual:
        return None
    return _compare_impacts(native, actual, 'beeImpact')


def _compare_impacts(native, actual, prefix):
    # Keep checking for late retirement even after the last native death.
    # Empty slots do not earn matches for motion or animation.
    if not native:
        return {prefix + 'Lifetime': not actual}

    def same(original, managed):
        return (Counter((slot, original(z)) for slot, z in native.items()) ==
                Counter((e['effectSlot'], managed(e, fx)) for e, fx in actual))

    return {
        prefix + 'Lifetime': same(
            lambda z: (z[11], z[1]),
            lambda e, fx: (fx['Variant'], int(not e['Spawning']))),
        prefix + 'Motion': same(
            lambda z: (int.from_bytes(z[4:7], 'little') << 8, int.from_bytes(z[7:10], 'little') << 8),
            lambda e, fx: (e['x'], e['y'])),
        prefix + 'Animation': same(
            lambda z: (z[22], z[23] & 127, z[19], int.from_bytes(z[20:22], 'little'),
                       z[15], z[17], z[24], bool(z[14] & 128)),
            lambda e, fx: (fx['Sheet'], fx['Image'], fx['Timer'], fx['Cursor'],
                           fx['AnimationFlags'], fx['Attributes'], fx['Palette'], fx['Visible'])),
        # $82:F618 leaves these bytes untouched, never integrating them.
        prefix + 'Retention': same(
            lambda z: (int.from_bytes(z[26:28], 'little', signed=True) << 8,
                       int.from_bytes(z[28:30], 'little', signed=True) << 8, z[30]),
            lambda e, fx: (e['sprite']['vx'], e['sprite']['vy'], fx['Gravity']))}


def audit_bee_bursts(entities, frame):
    # The wreck retires before its stationary impact. Check the entire
    # impact tail for stray bursts even after the hull slot is free.
    if not (any(frame[p] and frame[p+10] == 0x22 for p in range(0x0E68, 0x1228, 64)) or
            any(frame[p] and frame[p+10] == 0x22 and frame[p+11] == 4
                for p in range(0x1928, 0x1D08, 32))):
        return None
    native = Counter()
    for slot, start in enumerate(range(0x1928, 0x1D08, 32)):
        z = frame[start:start + 32]
        if z[0] and z[10] == 2 and z[11] == 5:
            native[slot, int.from_bytes(z[4:7], 'little') << 8, int.from_bytes(z[7:10], 'little') << 8,
                   bool(z[14] & 128)] += 1
    actual = Counter((e['effectSlot'], e['x'], e['y'], e['sprite']['Visible']) for e in entities
                     if e['type'] == 'X1SmallExplosionEffect' and not e['MarkedToRemove'])
    return dict(beeBurstSlotMotion=native == actual) if native or actual else None


def audit_impact_debris(sample, frame, previous):
    """Check live $24/$25 and the final writes of fragments retired before drawing."""
    native, released = Counter(), {}
    for slot, start in enumerate(range(0x1928, 0x1D08, 32)):
        z = frame[start:start + 32]
        if z[10] not in (0x24, 0x25):
            continue
        if z[0]:
            native[slot, z[10], z[11], z[1], int.from_bytes(z[4:7], 'little') << 8,
                   int.from_bytes(z[7:10], 'little') << 8, int.from_bytes(z[26:28], 'little', signed=True) << 8,
                   int.from_bytes(z[28:30], 'little', signed=True) << 8, z[30], z[17], z[22], z[23] & 127,
                   z[19], int.from_bytes(z[20:22], 'little'), z[15], bool(z[14] & 128)] += 1
        elif previous is not None and previous[start:start+32] != z:
            released[slot] = bytes(z[4:10]) + bytes(z[26:31])
    actual, retired = Counter(), Counter()
    # A video hold repeats the removal markers from the previous dispatch.
    # Only a new logic tick can add a retirement to the released records.
    advanced = previous is not None and frame[0xB9C] != previous[0xB9C]
    for e in sample['entities']:
        if e['type'] != 'HighwayImpactDebris':
            continue
        fx = e['highwayImpactDebris']
        if e['MarkedToRemove']:
            if advanced:
                retired[e['effectSlot'], fx['Kind'], fx['Variant']] += 1
            continue
        actual[e['effectSlot'], fx['Kind'], fx['Variant'], int(not e['Spawning']), e['x'], e['y'],
               e['sprite']['vx'], e['sprite']['vy'], fx['Gravity'], fx['Attributes'], fx['Sheet'],
               fx['Image'], fx['Timer'], fx['Cursor'], fx['AnimationFlags'], fx['Visible']] += 1
    if not (actual or native or released or retired):
        return None
    result = {}
    if native or actual:
        result['impactDebrisState'] = native == actual
    if released or retired:
        expected = Counter((i, frame[0x1928 + i*32 + 10], frame[0x1928 + i*32 + 11]) for i in released)
        slots = base64.b64decode(sample.get('releasedEffects') or '', validate=True)
        result['impactDebrisRetirement'] = retired == expected and all(
            slots[i*12:(i+1)*12] == b'\x01' + data for i, data in released.items())
    return result


def audit_highway_effects(entities, frame):
    """Match the small-effect pool by slot, including hidden and reserved actors."""
    motion, speeds, poses = Counter(), Counter(), Counter()
    for slot, address in enumerate(range(0x1928, 0x1D08, 32)):
        z = frame[address:address+32]
        debris = z[10] == 0x23
        # $22 selectors 3 and 4 are the two Bee Blader deck effects.
        if not z[0] or not (debris or z[10] == 0x22 and z[11] == 2):
            continue
        key = slot, debris, z[11]
        motion[key, z[1], int.from_bytes(z[4:7], 'little') * 256,
               int.from_bytes(z[7:10], 'little') * 256] += 1
        # $82:F618 leaves the previous owner's speed and gravity in stationary
        # dust. Only $82:F63E integrates those fields as debris movement.
        if debris:
            speeds[key, int.from_bytes(z[26:28], 'little', signed=True) * 256,
                   int.from_bytes(z[28:30], 'little', signed=True) * 256, z[30]] += 1
        if z[1]:
            poses[key, z[23] & 127, z[19], bool(z[14] & 128),
                  int.from_bytes(z[20:22], 'little'), z[15]] += 1

    actual_motion, actual_speeds, actual_poses = Counter(), Counter(), Counter()
    for entity in entities:
        if entity['type'] != 'HighwayCollapseEffect' or entity['MarkedToRemove']:
            continue
        effect = entity['highwayEffect']
        if not effect['Debris'] and effect['Variant'] != 2:
            continue
        key = entity['effectSlot'], effect['Debris'], effect['Variant']
        actual_motion[key, int(not entity['Spawning']), entity['x'], entity['y']] += 1
        if effect['Debris']:
            sprite = entity['sprite']
            actual_speeds[key, sprite['vx'], sprite['vy'], effect['Gravity']] += 1
        # A reservation has no new animation until its first dispatch.
        if not entity['Spawning']:
            actual_poses[key, effect['Image'], effect['Timer'], effect['Visible'],
                         effect['Cursor'], effect['AnimationFlags']] += 1

    if not motion and not actual_motion:
        return None
    return dict(highwayEffectMotion=motion == actual_motion,
                highwayDebrisVelocity=speeds == actual_speeds,
                highwayEffectAnimation=poses == actual_poses)
