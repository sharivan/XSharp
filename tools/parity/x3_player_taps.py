"""Optional X3 player setup around the separate $04:AF13 palette call."""


def state(p, d):
    return dict(Window=p.byte(d+0x51), Mask=p.byte(d+0x53), Phase=p.byte(d+0x54),
                Timer=p.byte(d+0x57), Level=p.byte(d+0x58), Flags=p.byte(d+0xAC))


def enter(p, d):
    held, pressed, locked = bool(p.byte(d+0x37) & 64), p.byte(d+0x3B), bool(p.byte(d+0x6E))
    initial = state(p, d)
    if (initial["Level"] not in (0, 2) or initial["Phase"] not in (0, 2) or
            initial["Phase"] and initial["Mask"] & pressed or p.byte(d+0x3A) & 128 or
            p.byte(d+0x8F) or p.byte(d+0xB7)):
        return None
    row = dict(Before=initial, Held=held, Pressed=pressed, Locked=locked)
    if not locked and held and initial["Level"] == 2 and ((initial["Timer"]+1) & 255) >= 20:
        cursor = p.byte(0x09D3)
        if cursor & ~30:
            return None
        suppressed = bool(p.byte(d+0x87) & 1)
        first = None if suppressed else next((i for i in range(12) if not p.word(0x0B48+32*i)), 12)
        row["Threshold"] = dict(Cursor=cursor, Latch=p.byte(d+0xA5), Suppressed=suppressed, FirstFree=first)
    return row


def finish(p, d, row):
    row["After"] = state(p, d)
    if event := row.get("Threshold"):
        first = event["FirstFree"]
        page = 0x0B48 + 32*first if first is not None and first < 12 else None
        event.update(Next=p.byte(0x09D3), LatchAfter=p.byte(d+0xA5),
                     Command=None if event["Suppressed"] else p.word(0x09A2+event["Cursor"]),
                     Slot=p.byte(page) if page else None, Family=p.byte(page+10) if page else None,
                     Blink=p.word(d+0x5A), Index=p.byte(d+0x82))


def project(trace, result, clocks, other):
    row = trace.action.taps
    if not row or "After" not in row or not (result["Visits"] or "Recovery" in result):
        return None
    if "Action" not in result or "Prepare" in result["Action"] or "Display" not in result:
        return None
    # PlayerActionTrace has already checked both indexed calls, the
    # enclosing window and the stack. This slice includes the second JSR.
    start, select = (i for _, i, _ in trace.action.boundaries[:2])
    palettes = [(a, b) for a, b, k, _ in trace.display.calls if k == "Palette" and start < a < b < select]
    if len(palettes) != 1:
        return None
    a, b = palettes[0]
    if trace[a-1] != 0x04AB67 or trace[b] != 0x04AB6A:
        return None
    return dict(row, Other=other-sum(clocks[start:a])-sum(clocks[b:select+1]))
