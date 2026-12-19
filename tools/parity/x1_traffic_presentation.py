"""Audit $09 smoke and the two associated Vile jump/landing effects."""

KINDS = {(9, 128): 'X1BossSmoke', (9, 0): 'RideArmorDust',
         (0x10, 11): 'IntroArmorTrail', (0x2C, 12): 'IntroArmorTrail'}


def audit_traffic_presentation(entities, frame):
    slots = {}
    for slot, address in enumerate(range(0x1928, 0x1D08, 32)):
        r = frame[address:address + 32]
        if not r[0]:
            continue
        kind = KINDS.get((r[10], r[11]))
        if kind is None:
            continue
        # During a music upload the uninitialized slot still contains bytes
        # from its prior owner. They do not yet describe this puff's pose.
        position = (kind, not r[1], int.from_bytes(r[4:7], 'little') << 8,
                    int.from_bytes(r[7:10], 'little') << 8)
        if r[1]:
            expected_sheet = {9: 0x17, 0x10: 0x4A, 0x2C: 0x4F}[r[10]]
            if r[1] != 1 or r[22] != expected_sheet or r[14] not in (0, 0x81):
                raise ValueError(f'Unknown smoke or armor trail at ${address:04X}')
            image = r[23] & 127
            cell = image if r[10] != 9 else 5 if image == 31 else image - 3
            position += (bool(r[14]), image, r[19], int.from_bytes(r[20:22], 'little'), r[15], cell)
            position += (bool(r[17] & 64) if r[10] == 9 else r[10] == 0x2C,)
        slots[slot] = position

    errors = []
    seen = set()
    for e in entities:
        if e['type'] not in ('X1BossSmoke', 'RideArmorDust', 'IntroArmorTrail') or e['MarkedToRemove']:
            continue
        slot = e['effectSlot']
        if slot in seen or slot not in slots:
            errors.append(f"Unexpected {e['type']} in slot {slot}")
            continue
        seen.add(slot)
        actual = (e['type'], e['Spawning'], e['x'], e['y'])
        if not e['Spawning']:
            trail = e['type'] == 'IntroArmorTrail'
            state = e.get('armorTrail' if trail else 'smoke') or {}
            actual += (e['sprite']['Visible'], state.get('Image'), state.get('Remaining'),
                       state.get('Cursor'), state.get('Flags'), e['sprite']['frame'])
            actual += (state.get('Jump' if trail else 'Mirrored'),)
        if actual != slots[slot]:
            errors.append(f'Smoke/trail {slot} expected {slots[slot]}, got {actual}')
    for slot in slots.keys() - seen:
        errors.append(f'Missing {slots[slot][0]} in slot {slot}')
    return len(slots), sum(bool(not r[1] and r[4]) for r in slots.values()), errors
