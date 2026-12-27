"""Compare X1 Intro's detached decks and falling road submissions."""

from collections import Counter


def audit_road_draws(entities, frame, kind):
    """Count recorded submissions separately from live slots, even offscreen."""
    name = {8: 'BeeBladerDeck', 9: 'HighwayCollapse'}[kind]
    expected, observed = Counter(), Counter()
    for address in range(0x1628, 0x1928, 48):
        r = frame[address:address + 48]
        if not r[0] or r[10] != kind:
            continue
        if kind == 9 and r[1] not in (4, 8, 12, 16):
            continue
        # The ship reserves $08 before the stage-object dispatcher writes
        # position and HP. The record's draw flag is already meaningful.
        position = tuple(int.from_bytes(r[i:i + 3], 'little') << 8 for i in (4, 7)) if r[1] else None
        hp = (r[39] & 127) << 16 if kind == 8 and r[1] else None
        speed = tuple(int.from_bytes(r[i:i + 2], 'little', signed=True) << 8 for i in (26, 28)) if r[1] else None
        expected[position, speed, hp, bool(r[14] & 128)] += 1

    for actor in entities:
        if actor['type'] != name or actor['MarkedToRemove']:
            continue
        if kind == 9 and (actor['Spawning'] or (actor.get('highway') or {}).get('Mode') not in (4, 8, 12, 16)):
            continue
        sprite = actor.get('sprite') or {}
        position = None if actor['Spawning'] else (actor['x'], actor['y'])
        hp = sprite.get('hp') if kind == 8 and not actor['Spawning'] else None
        speed = None if actor['Spawning'] else (sprite.get('vx'), sprite.get('vy'))
        observed[position, speed, hp, sprite.get('Visible')] += 1
    return sum(expected.values()), sum(n for key, n in expected.items() if key[-1]), expected == observed
