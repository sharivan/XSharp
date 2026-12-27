"""Inspect X1 Intro's $33 support actor, including hidden and pending updates."""


def audit_zero(entities, frame, held=None):
    slots = [i for i in range(0xE68, 0x1228, 64) if frame[i] and frame[i + 10] == 0x33]
    allies = [e for e in entities if e['type'] == 'Zero' and not e['MarkedToRemove']]
    if not slots and not allies:
        return None
    if len(slots) != 1 or len(allies) != 1:
        return dict(zeroOccupancy=False)

    actor = allies[0]
    sprite = actor.get('sprite') or {}
    address = slots[0]
    native = frame[address:address + 64]
    # $88:A65D may suspend after changing $17 but before another $82:80B4
    # submission. Only the displayed image and draw flag use the held record.
    display = native if held is None else held[address:address + 64]
    same_actor = bool(display[0]) and display[10] == 0x33
    image = display[23] & 127
    # $88:A39C has initialized the slot, but the first charge dispatch
    # is still pending. The second charge retains a nonzero pose on entry.
    pending = not native[2] and not native[3] and not (native[23] & 127)
    pose = pending or (sprite.get('zeroSequence') == 'Intro' and sprite.get('frame') == image)
    position = tuple(int.from_bytes(native[i:i + 3], 'little') << 8 for i in (4, 7))
    velocity = tuple(int.from_bytes(native[i:i + 2], 'little', signed=True) << 8 for i in (26, 28))
    return dict(
        zeroOccupancy=actor.get('Alive') == (not pending) and actor['Spawning'] == pending,
        zeroPosition=(actor.get('x'), actor.get('y')) == position,
        zeroVelocity=(sprite.get('vx'), sprite.get('vy')) == velocity,
        zeroVisibility=same_actor and sprite.get('Visible') == bool(display[14] & 128),
        zeroPresentation=same_actor and actor['Spawning'] == pending and pose)
