"""P04. Two direct mode-zero HDMA channels for the X3 dialogue window."""
from collections import Counter

from linux_movie_audit import require
import native_x3_frost_post as fp
import native_x3_poll_clock as clk


def source(ports):
    """Accept only the two WH0 and WH1 streams written by the original task."""
    a = [ports.get(k) for k in range(0x4370, 0x4375)]
    b = [ports.get(k) for k in range(0x4360, 0x4365)]
    require(a == [0, 0x26, 2, 9, 0] and b in ([0, 0x27, 9, 9, 0], [0, 0x27, 11, 9, 0]),
            "Different window mode or table")
    return 0x900+b[2]


def requests(p, phase):
    """Reload a direct count every active line. A nonrepeat run transfers at its first line only."""
    line0 = 37*clk.USABLE-4*phase.odd
    yield line0+12+(phase.origin+line0) % 8, 24
    second = p.word(0x8DB)
    require(second in (0x909, 0x90B) and p.word(0x8D4) == 0x902, "Different dialogue pointers")
    active, first = Counter(), Counter()
    for table in (0x902, second):
        y = 0
        for at in range(table, table+24, 2):
            count = p.byte(at)
            require(count < 128, "Unexpected repeating window row")
            if count == 0:
                break
            first[y] += 1
            limit = min(y+count, 225)
            active.update(range(y, limit))
            y = limit
            if y == 225:
                break
        else:
            raise ValueError("Unterminated dialogue table")
    for line, channels in sorted(active.items()):
        yield line0+clk.USABLE*line+1104-clk.REFRESH, 8*(1+channels+first[line])


def cycles(op, n, fallback):
    """Split only operations that overlap an HDMA request or the following halt."""
    name, mode = fp.asm.OPCODES[op.raw[0]]
    if name == "JSR":
        if n == 46:
            # Absolute JSR fetches both operands before the idle cycle and the two pushes.
            return (8, 8, 8, 6, 8, 8)
        require(n == 62 and mode == "J", "Unexpected indexed call")
        return (8, 8, 8, 8, 8, 6, 8, 8)
    if name == "JMP" and n == 46:
        return (8, 8, 8, 6, 8, 8)
    if name in ("JMP", "JML", "PEA") and n % 8 == 0:
        return (8,)*(n//8)
    if name == "BRL":
        return (8, 8, 8, 6)
    if name in ("REP", "SEP"):
        return (8, 8, 6)
    if mode in ("i", "a") and n == 14:
        return (8, 6)
    if name in ("PHA", "PHB", "PHD", "PHP", "PHX", "PHY"):
        return (8, 6)+(8,)*((n-14)//8)
    if name in ("PLA", "PLB", "PLD", "PLP", "PLX", "PLY", "RTL"):
        return (8, 6, 6)+(8,)*((n-20)//8)
    if name == "JSL" or mode not in ("d", "w", "dx", "dy", "wx", "wy", "di", "ix", "iy", "il", "ily",
                                     "l", "lx", "s"):
        return fallback(op, n)
    short = mode in ("w", "wx", "wy", "l", "lx") and 0x2000 <= int.from_bytes(op.raw[1:], "little") < 0x6000
    data = ((6 if short else 8),)*((op.x if name in fp.INDEX_WIDTH else op.m)//8)
    fetch = (8,)*len(op.raw)
    pointer = (8,)*{"di": 2, "ix": 2, "iy": 2, "il": 3, "ily": 3}.get(mode, 0)
    tail = data+((6,)+data if name in fp.MODIFY else ())
    idle = n-sum(fetch+pointer+tail)
    require(idle in (0, 6, 12), "Unknown address calculation")
    return fetch+(6,)*(idle//6)+pointer+tail


def boundaries(width, height):
    """$02:FBDD for the Catfish capsule centered at (128,80), in the ordinary range."""
    require(0 <= width <= 88 and 0 <= height <= 48, "Outside the default capsule extents")
    # The first interval is 32..80 lines and the middle 0..96. Only the last can exceed 127.
    # The zero middle count at height zero is still stored and terminates both hardware streams.
    def encode(outside, value):
        tail = 144-height
        row = [80-height, outside, 2*height, value]
        if tail >= 128:
            row.extend((127, outside))
            tail -= 127
        return bytes(row+[tail, outside, 0])
    # A left difference of $80 still has the sign bit. The controller substitutes zero.
    return encode(255, 128-width if width else 0), encode(0, 128+width)


def verify_lists(previous, active):
    """Return which controls would differ if the next staging list or pointer were used too early."""
    at = 0x1858
    require(previous[at:at+2] == bytes((1, 1)) and previous[at+10] == 42 and
            previous[at+4:at+6] == bytes((128, 80)) and previous[0x8D1] == previous[0x8D8] == 1,
            "Expected ordinary active capsule window")
    first, second = boundaries(*previous[at+26:at+28])
    require(previous[0x952:0x952+len(first+second)] == first+second and
            active[0x902:0x952] == previous[0x952:0x9A2], "Different shadow lists or NMI copy")
    pointer = int.from_bytes(previous[0x8DB:0x8DD], "little")
    require(pointer == 0x902+len(first), "Unexpected second list")
    return active[0x902:0x952] != active[0x952:0x9A2], previous[0x8DB:0x8DD] != active[0x8DB:0x8DD]
