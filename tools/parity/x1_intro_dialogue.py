"""X1 USA Rev 1 Intro. Audit the $2A window and $0060 text scheduler, not typography."""


# Actor ($01,$02) at $83:F51A..F66A -> X1CapsuleDialogueWindowControl.Phase.
_WINDOW = {(0, 0): 0, (0, 1): 1, (1, 0): 2, (1, 2): 3, (1, 4): 4, (1, 6): 5}

# Saved JSR return addresses in bank $80, before RTS adds one.
# $E803 is the mandatory first tick. $E81A polls again without an edge.
_WAITS = {0xE6B8: 1, 0xE97A: 2, 0xE79A: 3, 0xE803: 4, 0xE81A: 4,
          0xE931: 5, 0xE941: 6, 0xE8D2: 7, 0xE918: 8, 0xE928: 9}


# Native pointers now include the cursor, palette, line and indentation
# bytes. Pin the programs independently of the runtime and build target.
_SCRIPTS = {
    1: (0xCB02, 0x59, '8C2D46A0E8051D0EBF99547C5558D5E44921D84CA4E1F244B711BE70FF6BDCC6'),
    0: (0xC8D6, 0x22C, 'D1FB2FBA1B1274A7A660C6FB3A7469A40404244D7E6E320A1DC99BA6883E47BB'),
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
    base, length, digest = _SCRIPTS[message]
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
            position = pc - base
            if not 0 < position < length:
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
