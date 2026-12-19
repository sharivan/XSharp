"""Match X1 Intro dialogue portraits against one low-WRAM sample."""


def _slots(frame):
    for address in range(0x0E68, 0x1228, 64):
        if frame[address] and frame[address + 0x0A] == 0x3C:
            yield address, frame[address:address + 64]


def expected_portraits(frame) -> tuple[int, int]:
    """Count occupied and visible portraits, including hidden speaker waits."""
    total = visible = 0
    for _, z in _slots(frame):
        total += 1
        visible += int(bool(z[0x0E] & 0x80))
    return total, visible


def audit_portraits(frame, entities) -> list[str]:
    """Return per-slot errors for one native frame and IntroSeries entity list."""
    errors = []
    native = dict(_slots(frame))
    found = set()
    for e in entities:
        p = e.get('portrait')
        if e.get('MarkedToRemove') or p is None and e.get('type') != 'IntroDialoguePortrait':
            continue
        if not isinstance(p, dict) or type(p.get('slot')) is not int:
            errors.append(f"portrait entity {e.get('Index', '?')}: missing or invalid slot")
            continue
        slot = p['slot']
        label = f'portrait ${slot:04X}'
        if slot in found:
            errors.append(f'{label}: duplicate actor')
            continue
        found.add(slot)
        if slot not in native:
            errors.append(f'{label}: extra actor')
            continue
        z = native[slot]
        # $87:ABAE initializes every portrait on its allocation update, even
        # though its first image may be selected many updates later.
        if e.get('Spawning') or e.get('Alive') is False:
            errors.append(f'{label}: expected a live actor, found a pending or inactive one')

        def check(field, actual, expected):
            if type(actual) is not type(expected) or actual != expected:
                errors.append(f'{label}: {field} expected {expected}, got {actual!r}')

        check('speaker', p.get('speaker'), z[0x0B])
        check('phase', p.get('phase'), z[2])
        check('x', e.get('x'), int.from_bytes(z[4:7], 'little') << 8)
        check('y', e.get('y'), int.from_bytes(z[7:10], 'little') << 8)
        check('Visible', (e.get('sprite') or {}).get('Visible'), bool(z[0x0E] & 0x80))
        # Step zero retains the previous occupant's animation. Once selected,
        # $84:8FCA consumes the image upload bit before the end of the update.
        if z[2]:
            check('image', p.get('image'), z[0x17])
            check('sprite frame', (e.get('sprite') or {}).get('frame'), z[0x17])
            check('remaining', p.get('remaining'), z[0x13])
            check('cursor', p.get('cursor'), int.from_bytes(z[0x14:0x16], 'little'))
            check('flags', p.get('flags'), z[0x0F])

    for slot in sorted(native.keys() - found):
        errors.append(f'portrait ${slot:04X}: missing actor for speaker {native[slot][0x0B]}')
    return errors
