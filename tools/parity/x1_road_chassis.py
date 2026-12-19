"""Compare both initialized Road Attacker slots, including hidden ones."""
from collections import Counter


PARTS = {0x11: 'RoadAttacker', 0x12: 'RoadAttackerBody'}


def audit_chassis(entities, frame):
    # $81:D551 and $81:DCD0 share attributes, but each slot retains its
    # own fractional position, animation cursor and $82:80B4 draw flag.
    # Multiple cars can reach identical integer coordinates in TAScar.
    original = Counter()
    for pos in range(0xE68, 0x1228, 64):
        record = frame[pos:pos + 64]
        if not record[0] or not record[1] or record[10] not in PARTS:
            continue
        x = int.from_bytes(record[4:7], 'little') << 8
        y = int.from_bytes(record[7:10], 'little') << 8
        facing = 'RIGHT' if record[17] & 64 else 'LEFT'
        original[PARTS[record[10]], x, y, record[23] & 127, bool(record[14] & 128),
                 facing, (record[17] >> 1) & 7] += 1

    actual = Counter()
    columns = {}
    submitted = True
    for entity in entities:
        if entity['type'] not in PARTS.values() or entity['MarkedToRemove'] or entity['Spawning']:
            continue
        sprite = entity['sprite']
        order = sprite['roadOrder']
        if sprite['Visible'] != (order is not None):
            submitted = False
        if order is not None:
            wheels, shells = columns.setdefault(entity['x'] >> 16, ([], []))
            (wheels if entity['type'] == 'RoadAttacker' else shells).append(order)
        actual[entity['type'], entity['x'], entity['y'], sprite['frame'], sprite['Visible'],
               sprite['roadDirection'], sprite['roadPalette']] += 1
    # The body discards the fractional part of X. Compare draw order
    # only when one visible pair can be identified in this column.
    for wheels, shells in columns.values():
        if len(wheels) == len(shells) == 1 and wheels[0] >= shells[0]:
            submitted = False
    return max(original.total(), actual.total()), original == actual and submitted
