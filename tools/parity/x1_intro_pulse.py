"""X1 small effect $0B/00. Includes the hidden spawn and $2E's one-tick reservations."""


def audit_hurt_pulses(entities, frame):
    expected = {}
    for slot, start in enumerate(range(0x1928, 0x1D08, 32)):
        r = frame[start:start + 32]
        if not r[0] or r[10] != 0x0B or r[11]:
            continue
        if r[0] != 0x81 or r[1] != 1 or r[22] != 0x60:
            raise ValueError(f'Unexpected native hurt pulse at ${start:04X}')
        expected[slot] = (int.from_bytes(r[4:7], 'little') << 8, int.from_bytes(r[7:10], 'little') << 8,
                          bool(r[14] & 128), r[23] & 127, r[19], int.from_bytes(r[20:22], 'little'), r[15])
    errors = []
    seen = set()
    for e in entities:
        if e['type'] != 'X1HurtPulse' or e['MarkedToRemove']:
            continue
        slot = e['effectSlot']
        if slot in seen or slot not in expected or e['Spawning']:
            errors.append(f'Unexpected hurt pulse allocation {slot}')
            continue
        seen.add(slot)
        control = e.get('pulse') or {}
        actual = (e['x'], e['y'], e['sprite']['Visible'], control.get('Image'), control.get('Remaining'),
                  control.get('Cursor'), control.get('Flags'))
        if actual != expected[slot]:
            errors.append(f'Hurt pulse {slot} expected {expected[slot]}, got {actual}')
    for slot in expected.keys() - seen:
        errors.append(f'Missing hurt pulse {slot}')
    return len(expected), sum(r[2] for r in expected.values()), errors
