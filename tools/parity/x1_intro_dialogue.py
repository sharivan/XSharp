"""X1 USA Rev 1 Intro. Audit the $2A window and $0060 text scheduler, not typography."""
from hashlib import sha256


# Actor ($01,$02) at $83:F51A..F66A -> X1CapsuleDialogueWindowControl.Phase.
_WINDOW = {(0, 0): 0, (0, 1): 1, (1, 0): 2, (1, 2): 3, (1, 4): 4, (1, 6): 5}

# Saved JSR return addresses in bank $80, before RTS adds one.
# $E803 is the mandatory first tick. $E81A polls again without an edge.
_WAITS = {0xE6B8: 1, 0xE97A: 2, 0xE79A: 3, 0xE803: 4, 0xE81A: 4,
          0xE931: 5, 0xE941: 6, 0xE8D2: 7, 0xE918: 8, 0xE928: 9}


def _script(base, lines, rows):
    """Map each possible native yield to the localized timing program's PC.

    $84:C8D6 and $84:CB02. Retain timing commands and replace glyphs by
    zeros. Cursor ($89), palette, newline ($80) and indentation ($83)
    advance the ROM pointer only. No localized character counts or movie
    frame numbers are needed.
    """
    program = bytearray()
    positions = {}
    pc = base

    def emit(*values):
        nonlocal pc
        for value in values:
            pc += 1
            program.append(value)
            positions[pc] = len(program)

    farewell = base == 0xC8D6
    emit(0x8A)
    pc += 4  # cursor and palette
    emit(0x88, 4)
    if farewell:
        emit(0x8A)
    for page, lengths in enumerate(lines):
        if page == 1:
            emit(0x8A)
            pc += 1  # new speaker palette
        for line, count in enumerate(lengths):
            for column in range(count):
                if page == 2 and line == 0 and column == 10:
                    emit(0x8A)
                emit(0)
            pc += 2  # two newlines
        pc += 2  # indentation before the prompt
        if farewell and not page:
            emit(0x8A)
        emit(0x81)
        pc += 1  # newline
        if page < len(rows):
            emit(0x86, rows[page])
            if farewell:
                emit(0x87, 30)  # $E931 yields before the parameter fetch.
    emit(0x82)
    return positions, len(program), sha256(program).hexdigest().upper()


_SCRIPTS = {
    1: _script(0xCB02, [(19, 19, 13, 16)], [9]),
    0: _script(0xC8D6, [(11, 19, 16), (16, 21, 20, 14), (18, 16, 10), (18, 18, 18, 13, 11),
                        (19, 20), (20, 15, 14, 16, 9), (21, 19, 14), (20, 3)],
               [7, 9, 7, 11, 5, 11, 7]),
}


def _word(frame, address):
    return int.from_bytes(frame[address:address + 2], 'little')


def _windows(frame):
    return (s for s in range(0x1928, 0x1D08, 32) if frame[s] and frame[s + 10] == 0x2A)


def expected_window(frame):
    """Include the allocation and final cleanup updates, even without a mask."""
    return any(_windows(frame))


def expected_text(frame):
    """Count scheduled task updates, excluding the completed snapshot."""
    return frame[0x60] == 2


def _compare(label, actual, expected):
    if not isinstance(actual, dict):
        return [f'{label} missing']
    return [f'{label}.{key} expected {value!r}, got {actual.get(key)!r}'
            for key, value in expected.items()
            if type(actual.get(key)) is not type(value) or actual[key] != value]


def _audit_text(frame, message, actual):
    if frame[0x1F32] != message:
        return ['dialogue text message differs from its window']
    positions, length, digest = _SCRIPTS[message]
    if expected_text(frame):
        # $80:8100/$810C save X,Y,P then the task stack pointer. $80:E97E
        # fetches from [$68 + Y]. A newline folds Y into $68 and resets Y.
        sp = _word(frame, 0x64)
        ret = _word(frame, sp + 4)
        phase = _WAITS.get(ret)
        if phase is None:
            return [f'dialogue text unknown wait at $80:{ret:04X}']
        position = 0
        if phase != 1:
            pc = _word(frame, 0x68) + frame[sp + 2]
            position = positions.get(pc)
            if position is None:
                return [f'dialogue text unknown pointer $84:{pc:04X}']
    else:
        # $80:E826 releases the task a tick before the window starts closing.
        phase, position = 10, length
    expected = dict(ProgramSha256=digest, Phase=phase, Position=position, WaitRemaining=frame[0x61])
    # $80:E6C7 initializes this workspace only after the startup yield.
    # The farewell initially retains the warning's scroll and mouth bytes.
    if phase != 1:
        expected.update(CharacterDelay=frame[0x6F], BatchRemaining=frame[0x1F36],
                        ScrollOffset=_word(frame, 0xBE), LastRenderedScroll=_word(frame, 0x1F38),
                        ScrollRows=frame[0x1F3A], Visible=frame[0x1F3C], Mouth=frame[0x1F3D])
    return _compare('dialogue.text', actual, expected)


def audit_dialogue(frame, actual):
    """List mismatches in the two Intro clocks for one low-WRAM sample."""
    slots = list(_windows(frame))
    printing = bool(frame[0x1F2C] & 0x80)
    if not slots:
        if printing or frame[0x60]:
            return ['dialogue native task without window']
        return [] if actual is None else ['dialogue unexpected window']
    if len(slots) != 1:
        return [f'dialogue expected one window, found {len(slots)}']
    if not isinstance(actual, dict):
        return ['dialogue missing']
    s = slots[0]
    phase = _WINDOW.get((frame[s + 1], frame[s + 2]))
    message = frame[s + 6]
    if phase is None or message not in _SCRIPTS:
        return [f'dialogue unknown window at ${s:04X}']
    height = 40 if message else 48
    if (frame[s + 4], frame[s + 5], frame[s + 7], frame[s + 8]) != (128, height + 32, 88, height):
        return ['dialogue unexpected window geometry']
    errors = _compare('dialogue.window', actual.get('window'),
                      dict(Stage=0, Phase=phase, IntroFarewell=not message,
                           HalfWidth=frame[s + 26], HalfHeight=frame[s + 27]))
    if printing != (phase != 5):
        errors.append('dialogue printing flag inconsistent with window cleanup')
    if frame[0x60] not in (0, 2) or expected_text(frame) and phase != 3:
        errors.append('dialogue task outside WaitForText')
    if phase >= 3:
        errors.extend(_audit_text(frame, message, actual.get('text')))
    elif actual.get('text') is not None:
        errors.append('dialogue text before window opened')
    return errors
