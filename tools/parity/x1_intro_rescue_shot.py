"""X1 Intro Zero's two $1C rounds, including the hidden retirement slot."""

from collections import Counter


def audit_rescue_shot(entities, frame):
    expected = Counter()
    for address in range(0x1228, 0x1428, 64):
        r = frame[address:address+64]
        if not r[0] or r[10] != 0x1C:
            continue
        if r[1] not in (0, 2, 8) or r[1] and r[22] != 0x0E:
            raise ValueError('Unknown X1 rescue shot controller or assembly')
        # $88:A744 keeps the old animation cursor until $81:A5CA.
        image, ticks = (r[23] & 127, r[19]) if r[1] else (0, 0)
        expected[address, int.from_bytes(r[4:7], 'little') << 8, int.from_bytes(r[7:10], 'little') << 8,
                 not r[1], bool(r[14] & 128), r[1], r[2], image, ticks,
                 image if r[1] else None] += 1

    actual = Counter()
    for actor in entities:
        if actor['type'] != 'IntroRescueShot' or actor['MarkedToRemove']:
            continue
        shot = actor.get('rescueShot') or {}
        actual[actor.get('shotSlot'), actor['x'], actor['y'], actor['Spawning'], actor['sprite']['Visible'],
               shot.get('phase'), shot.get('step'), shot.get('image'), shot.get('ticks'),
               None if actor['Spawning'] else actor['sprite'].get('frame')] += 1
    return sum(expected.values()), expected == actual
