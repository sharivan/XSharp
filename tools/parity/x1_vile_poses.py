"""Compare the attached and detached poses of the Intro passenger ($32)."""

# Vile.png contains a separate pilot and chassis. The torso moves by two
# and three pixels on the two recoil images while the chassis moves by one
# and two.
CELLS = {0: 0, 12: 1, 13: 2, 14: 3, 15: 4, 16: 5, 20: 14, 21: 15, 22: 16,
         9: 17, 10: 18, 11: 19, 17: 17, 18: 18, 19: 19, 23: 20, 24: 21, 25: 22,
         33: 23, 32: 24, 40: 25, 34: 26, 27: 27, 31: 28, 52: 29, 42: 0, 43: 0, 44: 0,
         **{i: i + 5 for i in range(1, 9)}}


def audit_vile_poses(entities, frame, held_oam=None):
    actual = [e for e in entities if e['type'] == 'RoadAttackerPassenger' and not e['MarkedToRemove']]
    slots = {i: frame[i:i+64] for i in range(0xE68, 0x1228, 64) if frame[i] and frame[i+10] == 0x32}
    errors = []
    if len(actual) != len(slots):
        errors.append(f'Passenger count {len(actual)} vs {len(slots)}')
    for e, (address, r) in zip(actual, slots.items()):
        control = e.get('vilePose') or {}
        image = r[23] & 127
        if e['Spawning']:
            if r[14] or image != 31:
                errors.append('Passenger still pending during an initialized pose')
            continue
        display = r if held_oam is None else held_oam[address:address + 64]
        if not display[0] or display[10] != 0x32 or bool(display[14] & 128) != e['sprite']['Visible']:
            errors.append('Passenger visibility disagrees with displayed slot')
        if image not in CELLS or r[22] != 0x52:
            raise ValueError(f'Unknown passenger pose {r[22]:02X}/{image}')
        pilot = (3 if image in (43, 44) else 2 if image in (10, 11, 18, 19, 24, 25, 32, 33, 40)
                 else 1 if image in (9, 17, 23, 34) else 0)
        expected = (image, r[19], bool(r[17] & 64), CELLS[image], pilot, image == 42,
                    {43: 1, 44: 2}.get(image, 0))
        observed = (control.get('image'), control.get('ticks'), control.get('right'), e['sprite']['frame'],
                    control.get('pilot'), control.get('flash'), control.get('offset'))
        if expected != observed:
            errors.append(f'Passenger pose expected {expected}, got {observed}')
    return len(slots), sum(bool(r[14] & 128) for r in slots.values()), errors
