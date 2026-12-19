"""X1 Intro ship. Compare the enemy-slot controller separately from its passenger."""


def _word(record, offset, *, signed=False):
    return int.from_bytes(record[offset:offset + 2], 'little', signed=signed)


def expected_carrier(frame):
    slots = [i for i in range(0xE68, 0x1228, 64) if frame[i] and frame[i + 10] == 0x1A]
    if not slots:
        return None
    if len(slots) != 1:
        raise ValueError('Multiple live Intro carriers')
    slot, = slots
    x = frame[slot:slot + 64]
    outer, phase, step = x[1:4]
    if not outer or (outer == 2 and phase == 0):
        # $82:FB58 reserves a recycled slot. $88:93BA and $88:93FC
        # stream two BG2 pages, 17 rows each, 16 pixels per update.
        if outer:
            startup = 35
        elif phase == 0:
            startup = 0
        elif phase in (2, 4):
            offset = _word(frame, 0x1E90) - _word(x, 0x14)
            if not 0 <= offset <= 256 or offset % 16:
                raise ValueError('Invalid Intro carrier page offset')
            startup = (17 if phase == 2 else 34) - offset // 16
        else:
            raise ValueError('Unknown Intro carrier loading phase')
        result = dict(slot=slot, startup=startup, phase=None, step=None, turn=None,
                      drop=None, horizontal=None, bob=None, finished=None)
        if startup:
            result['retired'] = x[0x0E]
            result['engineTimer'] = x[0x39]
        return result

    # $88:94A5 sets horizontal speed. +$37 is the signed vertical
    # displacement for the next even stage tick, independent of speed.
    if outer not in (2, 4) or phase not in (2, 4, 6, 8, 10):
        raise ValueError('Unknown Intro carrier flight phase')
    vx = _word(x, 0x1A, signed=True)
    if vx % 32:
        raise ValueError('Carrier horizontal speed is not an eighth-pixel value')
    result = dict(slot=slot, startup=36, engineTimer=x[0x39], retired=x[0x0E], phase=phase, step=step,
                  horizontal=vx // 32, bob=_word(x, 0x37, signed=True), finished=outer == 4)
    # Recycled speed and timer words are undefined until their respective
    # controllers initialize them. +$35 starts on reaching y=320. +$33
    # starts on choosing a direction. $88:95DC uses its low byte during
    # the camera hold. $88:963C resets both bytes for the passenger.
    if phase >= 4:
        result['drop'] = _word(x, 0x35)
    if phase >= 6:
        result['turn'] = x[0x33] if phase == 10 and 4 <= step < 10 else _word(x, 0x33)
    return result


def carrier_requests(scene, sample):
    """Read only newly queued engine and approach commands, ignoring pan bytes."""
    if sample == 0:
        return []
    offset = sample * 8192
    start = scene[offset - 8192 + 0xBA3]
    end = scene[offset + 0xBA3]
    queued = (scene[offset + 0xB72 + ((start + j) & 31)] for j in range(0, (end - start) & 31, 2))
    return [command for command in queued if command in (0x18, 0x19)]


def audit_carrier(entities, frame):
    expected = expected_carrier(frame)
    actual = [e['carrier'] for e in entities if e['type'] == 'RoadAttackerCarrier' and
              not e['MarkedToRemove'] and e.get('carrier') and e['carrier']['slot'] is not None]
    if expected is None:
        return 0, not actual
    return 1, len(actual) == 1 and expected.items() <= actual[0].items()
