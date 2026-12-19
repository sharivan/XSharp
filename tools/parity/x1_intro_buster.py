"""X1 player projectile slots and semi-charge rendering in the Intro."""
from collections import Counter


BUSTERS = {0: 'BusterLemon', 1: 'BusterSemiCharged', 3: 'X1FullCharge'}
# Weapons.png crops with the origin measured relative to the shot, facing right.
CELLS = ((138, 274, 15, 14, 4, 7), (158, 269, 24, 24, 4, 12),
         (187, 275, 28, 12, 4, 6), (221, 277, 32, 8, 4, 4),
         (388, 270, 40, 19, 4, 11), (344, 275, 38, 12, 4, 6),
         (303, 270, 36, 22, 3, 10), (434, 274, 15, 14, 4, 7),
         (454, 269, 24, 24, 4, 12))

# $8D:8606, after applying the native horizontal flip. The two impact
# poses use the first two assemblies with a different tile source.
PARTS = (
    ((-4, 0, 8), (4, 0, 8), (-4, -8, 8), (4, -8, 8)),
    ((-4, 4, 8), (4, 4, 8), (12, 4, 8), (-4, -4, 8), (-4, -12, 8), (4, -12, 16)),
    ((-4, -4, 8), (4, -4, 8), (12, -8, 8), (12, 0, 8), (20, -8, 8), (20, 0, 8)),
    ((4, -4, 8), (12, -4, 8), (20, -4, 8), (-4, -4, 8)),
    ((-4, 0, 8), (-4, -8, 8), (20, 0, 8), (28, 0, 8),
     (20, -8, 8), (28, -8, 8), (12, -16, 8), (4, -8, 16)),
    ((-4, -4, 8), (4, -4, 8), (12, 0, 8), (20, 0, 8), (28, 0, 8),
     (12, -8, 8), (20, -8, 8), (28, -8, 8)),
    ((-4, -4, 8), (20, 9, 8), (20, -15, 8), (20, 1, 8), (28, 1, 8),
     (20, -7, 8), (28, -7, 8), (4, -7, 16)))


def expected_draws(image, x, y, mirror):
    """The assembler rejects OBJ anchors at column 255 before clipping."""
    cell = CELLS[image]
    parts = PARTS[image % 7]
    if not any(x + (-a - n if mirror else a) == 255 for a, _, n in parts):
        return [(*cell, mirror)]
    left, top, width, height, px, py = cell
    result = []
    for a, b, size in reversed(parts):
        if -16 <= x + (-a - size if mirror else a) < 255 and -15 <= y + b < 224:
            u, v = max(0, a + px), max(0, b + py)
            w, h = min(width, a + px + size) - u, min(height, b + py + size) - v
            result.append((left + u, top + v, w, h, px - u, py - v, mirror))
    return result


def semi_matches(e, data, camera):
    # The contact update sets +01 to 8 before the hit pose is installed.
    # The current script pointer distinguishes all three drawing phases.
    cursor = int.from_bytes(data[20:22], 'little')
    image = data[23] & 127
    if cursor in range(0xAB41, 0xAB50, 3) and image <= 3:
        state = 0
    elif cursor in range(0xAB52, 0xAB5E, 3) and 4 <= image <= 6:
        state = 1
    elif cursor in range(0xAB60, 0xAB6C, 3) and image <= 1:
        state = 2
        image += 7
    else:
        raise ValueError(f'Unexpected semi-charge pose ${cursor:04X}/{image}')
    x = int.from_bytes(data[5:7], 'little') - camera['camera_x']
    y = int.from_bytes(data[8:10], 'little') - camera['camera_y']
    expected = expected_draws(image, x, y, not data[17] & 64) if data[14] & 128 else []
    draws = e['sprite'].get('busterDraws') or []
    actual = [tuple(d[key] for key in ('left', 'top', 'width', 'height', 'pivotX', 'pivotY', 'mirrored'))
              for d in draws]
    return data[22] == 14 and e['CurrentStateID'] == state and actual == expected


def audit_busters(entities, memory, camera):
    # Keep the position and motion comparisons independent of slot ownership.
    original, native_motion, expected_slots = Counter(), Counter(), {}
    for i in range(0x1228, 0x1428, 64):
        data = memory[i:i+64]
        if data[0] and data[10] in BUSTERS:
            key = (BUSTERS[data[10]], int.from_bytes(data[4:7], 'little') * 256,
                   int.from_bytes(data[7:10], 'little') * 256)
            original[key] += 1
            native_motion[key, int.from_bytes(data[26:28], 'little', signed=True) * 256,
                          int.from_bytes(data[28:30], 'little', signed=True) * 256] += 1
            expected_slots[i] = (*key, bool(data[14] & 128))
    actual, motion, slots = Counter(), Counter(), {}
    for e in entities:
        if e['type'] in BUSTERS.values() and not e['MarkedToRemove']:
            key = (e['type'], e['x'], e['y'])
            actual[key] += 1
            motion[key, e['sprite']['vx'], e['sprite']['vy']] += 1
            slots[e['shotSlot']] = e
    seen = {i: (e['type'], e['x'], e['y'], e['sprite']['Visible']) for i, e in slots.items()}
    semis = [i for i, value in expected_slots.items() if value[0] == BUSTERS[1]]
    draws = sum(i in slots and slots[i]['type'] == BUSTERS[1] and
                semi_matches(slots[i], memory[i:i+64], camera) for i in semis)
    return (bool(original or actual), original == actual, native_motion == motion,
            len(expected_slots), seen == expected_slots and len(slots) == actual.total(), len(semis), draws)
