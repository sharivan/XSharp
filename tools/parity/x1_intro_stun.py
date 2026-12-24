"""X1 Intro Vile's $16 rounds, including hidden and attached slots."""

from collections import Counter


def audit_stun(entities, frame):
    expected = Counter()
    for address in range(0x1428, 0x1628, 64):
        r = frame[address:address+64]
        if not r[0] or r[10] != 0x16:
            continue
        # Allocation keeps the previous assembly. Both allocation and
        # initialization precede the first $81:B444 draw-window check.
        if (r[1], r[2]) not in ((0, 0), (1, 0), (1, 2)) or r[1] and r[22] != 0x52:
            raise ValueError(f'Unknown X1 stun shot controller or assembly at ${address:04X}')
        # Assembly $52 selects 53/54 in flight, then 55..57 at contact.
        pose = (int(r[2] == 2), (r[23] & 127) - (55 if r[2] == 2 else 53)) if r[1] else None
        expected[address, int.from_bytes(r[4:7], 'little') << 8, int.from_bytes(r[7:10], 'little') << 8,
                 not r[1], r[2] == 2, bool(r[14] & 128), pose] += 1

    actual = Counter()
    for actor in entities:
        if actor['type'] != 'IntroStunShot' or actor['MarkedToRemove']:
            continue
        sprite = actor['sprite']
        pose = None if actor['Spawning'] else (sprite.get('CurrentAnimationIndex'), sprite.get('frame'))
        actual[actor.get('stunSlot'), actor['x'], actor['y'], actor['Spawning'],
               actor.get('stunAttached'), sprite['Visible'], pose] += 1
    return sum(expected.values()), expected == actual
