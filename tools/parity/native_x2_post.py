"""Bounded P01 comparisons for two X2 player calls. No movie or console required."""
import annotated_routines as asm
from native_probe import M, X, Probe


class PlayerPath(list):
    """Retain fetch widths, non-aligned D and page carry on these two slow-memory paths."""

    def __init__(self, p):
        super().__init__()
        self.cpu = p
        self.steps = []

    def clear(self):
        super().clear()
        self.steps.clear()

    def append(self, pc):
        super().append(pc)
        p = self.cpu
        ins = p.executed[pc, p.p & (M | X)]
        op, mode = asm.OPCODES[ins.raw[0]]
        carry = False
        if mode in ("wx", "wy", "iy"):
            arg = int.from_bytes(ins.raw[1:], "little")
            carry = (p._effective(mode, arg) & 255) < (p.x if mode == "wx" else p.y)
        self.steps.append((ins, op, mode, bool(p.d & 255), carry))

    def clocks(self, include_return):
        # Match master 999a448e, test_x2_airborne_buster_work.cost for
        # this subset. No I/O, DMA, HDMA, interrupt or refresh is charged.
        if not self or self.steps[-1][1] != "RTS":
            raise ValueError("Expected an observed outer return")
        last = len(self) if include_return else len(self)-1
        return sum(self.charge(i) for i in range(last))

    def charge(self, i):
        ins, op, mode, unaligned, carry = self.steps[i]
        fixed = {"PHP": 22, "PHD": 30, "PLP": 28, "PLD": 36, "PEA": 40,
                 "RTL": 44, "RTS": 42, "JSL": 62, "REP": 22, "SEP": 22}
        if op in fixed:
            return fixed[op]
        if op == "JMP" and mode == "J":
            return 46
        if mode == "r":
            return 16 + 6 * (self[i+1] != ins.bus + 2)
        if mode in ("i", "a"):
            return 14
        if mode in ("m", "x"):
            return 8 * len(ins.raw)
        if mode not in ("d", "iy", "ily", "w", "wx", "wy"):
            raise ValueError(f"Unreviewed path at {asm.label(ins.bus)}")
        width = (ins.x if op in ("LDX", "LDY", "STX", "STY") else ins.m) // 8
        modify = op in ("DEC", "INC", "ASL")
        transfers = len(ins.raw) + {"iy": 2, "ily": 3}.get(mode, 0) + width * (1 + modify)
        internal = int(unaligned and mode in ("d", "iy", "ily")) + int(modify)
        if mode in ("wx", "wy", "iy"):
            internal += int(ins.x == 16 or op.startswith("ST") or modify or carry)
        return 8 * transfers + 6 * internal


def control(image, selector, enabled, ticks, *, right=True):
    """Use identical facing, equipment, direction and phase except for the named factor."""
    p = Probe(image, db=6, d=0x9D8, s=0x12C, x=2, y=0x48, p=0x36)
    for offset, value in ((0x37, 0xC1 if right else 0xC2), (0x69, 0x40),
                          (0x7F, selector), (0x80, 9 if selector else 0),
                          (0x5A, ticks), (0x5B, enabled), (0x82, 4), (0x8F, 2)):
        p.put(p.d+offset, value)
    p.put(0x9CC, 0xB6)
    p.trace = PlayerPath(p)
    p.run(0x08C52E)
    direction = p.trace.clocks(True)
    state = p.byte(p.d+0x7F), p.byte(p.d+0x80)
    p.run(0x08BE18, limit=500)
    palette = p.trace.clocks(False)
    if p.pc != 0x08BE73 or (p.d, p.db, p.m, p.ix, p.s) != (0x09D8, 6, 8, 8, 0x12C):
        raise ValueError("Unexpected charge return context")
    return dict(direction=direction, motion=list(state), palette=palette,
                ticks=p.byte(p.d+0x5A), selector=p.byte(p.d+0x82), copies=p.trace.count(0x018000),
                published=p.word(0xA1))


def decomposition(image):
    baseline = control(image, 2, 0, 0)
    direction = control(image, 0, 0, 0)
    flash = control(image, 2, 1, 1)
    both = control(image, 0, 1, 1)
    direction_delta = direction["direction"] - baseline["direction"]
    palette_delta = flash["palette"] - baseline["palette"]
    if (both["direction"] != direction["direction"] or both["palette"] != flash["palette"]
            or direction["palette"] != baseline["palette"] or flash["direction"] != baseline["direction"]):
        raise ValueError("The two measured paths no longer separate")
    return dict(directionDelta=direction_delta, paletteDelta=palette_delta,
                total=direction_delta+palette_delta, baseline=baseline, observed=both)
