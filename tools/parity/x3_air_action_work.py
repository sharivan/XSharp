"""X3 air controls between the action selector and common cleanup."""
from struct import unpack_from


def enter(p):
    d = p.d
    if d != 0x09D8 or p.byte(d+0x59) or p.byte(d+0x3B) & 0xC0 or not p.byte(d+0x50) & 128:
        return None
    action, phase = p.byte(d+2), p.byte(d+3)
    held, touch = p.byte(d+0x37), p.byte(d+0x5E)
    if (action, phase) == (0x10, 4):
        if touch & 8 or p.byte(d+0x4E) <= 1:
            return None
    elif (action, phase) in ((6, 2), (8, 2)):
        if held & 8 or p.byte(d+0xB8):
            return None
        if action == 6 and (touch & 8 or not held & 128 or p.byte(d+29) & 128):
            return None
        if action == 8 and (touch & 4 or touch & held & 3):
            return None
    else:
        return None

    def signed(i):
        return unpack_from("<h", bytes((p.byte(d+i), p.byte(d+i+1))))[0]
    return dict(Entry=dict(Action=action, Direction=held & 3, Timer=p.byte(d+0x4E), Speed=p.word(d+0x5C),
                           XSpeed=signed(26), YSpeed=signed(28), Bound=signed(0x5F), Shift=signed(0x79)))


def project(trace, result, clocks, other):
    if (not trace.air or "Action" not in result or "Motion" not in result or "Display" not in result or
            "NextTimer" not in trace.air or not result["Visits"]):
        return None
    start = trace.action.boundaries[1][1]+1
    end = trace.action.boundaries[2][1]
    entry = {6: 0x04845C, 8: 0x0484DA, 0x10: 0x048837}[trace.air["Entry"]["Action"]]
    if trace[start] != entry or trace[end-1] != 0x04B8FF:
        return None
    # Exclude both inner services from the body cost. The two caller
    # JSRs already belong to the action setup and cleanup.
    ticks = [(a, b) for a, b, k, _ in trace.display.calls if k == "Ticks"]
    moves = [(a, b, i) for i, (a, b, *_) in enumerate(trace.motion.calls) if start <= a < b <= end]
    visits = [(a, b, i) for i, (a, b) in enumerate(ticks) if start <= a < b <= end]
    if len(moves) != 1 or len(visits) != 1:
        return None
    a, b, move = moves[0]
    c, d, tick = visits[0]
    if (trace[a-1] != 0x04B86C or trace[a] != 0x02D6F8 or trace[b] != 0x04B870 or
            not b < c or trace[c-1] != 0x04B8FB or d != end-1):
        return None
    other -= sum(clocks[start:a]) + sum(clocks[b:c]) + sum(clocks[d:end])
    return dict(trace.air, Move=move, Tick=tick, Other=other)
