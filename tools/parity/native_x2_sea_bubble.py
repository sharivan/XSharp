"""P04. Carry the X2 USA Sea Canthller task across its first bubble launch."""
from collections import Counter
from dataclasses import dataclass
import csv
import json

from linux_movie_audit import require
import linux_x2_sea_bubble as live
import native_x2_sea_clock as clk
import native_x2_sea_replay as gate
from native_x2_wire_seed import after

FIRST, LAST, CHILD = live.FIRST, live.LAST, live.CHILD
BODY = 0x0D18
LINK = 0x0ED8
ORDER, ARMED, FLAGS, TIMER, HP = BODY+59, CHILD+3, CHILD+15, CHILD+19, CHILD+39
HANDOFF = (0x8103, 124)
INTERNAL = (0x03936B, 0x03936E, 0x039424, 0x039427, 0x03942F, 0x039431, 0x03943D, 0x039468)
OLD = (0x07D80E, 0x07D890, 0x0392F2, 0x03934B, 0x0393E5, 0x03925D)


def values(p):
    return tuple(p.byte(a) for a in (0x9CC, 0x9CE, ORDER, ARMED, FLAGS, TIMER, HP, 0x1F59))


def number(p, base):
    return p.byte(base)+256*p.word(base+1)


def prior_call(p, pc):
    """Original field receipt contains the caller state but no timing or launcher hooks."""
    base = p.word(p.d+51) if pc >> 16 == 3 else p.d
    require(base == BODY, "Unexpected parent in Sea callback")
    return (p.byte(0x9CC), pc, p.d, p.a & 255, p.x, p.word(0x9D6), number(p, base+4), number(p, base+7),
            p.word(base+26), p.word(base+28), p.byte(base+1), p.byte(base+2), p.byte(base+3),
            p.word(base+53), p.byte(base+51), p.byte(base+63), p.word(0), p.word(2), p.word(4))


def selected(pc, d):
    return pc in live.SITES and (pc != 0x03918C or d == CHILD)


class Trace(clk.Trace):
    @staticmethod
    def final_cycle(op, mode, cycles):
        if (op, mode, cycles) == ("TCD", "i", 14):
            return 6, True
        if (op, mode, cycles) in (("LDX", "w", 40), ("INC", "d", 54), ("PHX", "i", 30)):
            return 8, False
        return clk.Trace.final_cycle(op, mode, cycles)

    def append(self, pc):
        p = self.p
        if selected(pc, p.d):
            p.visited.append((pc, values(p)))
            if pc in OLD:
                p.prior.append(prior_call(p, pc))
        if pc in INTERNAL:
            p.edges.append((p.display, pc, p.d, p.x, *values(p)))
        start = self.elapsed
        super().append(pc)
        if self.edge is None or pc not in (0xD487, 0xDCDF, 0xD45E):
            return
        high = self.elapsed-self.edge
        if not 0 <= high < 8:
            return
        require(self.sample is not None, "Missing H0 sample")
        # At H0 a two-write instruction can have committed its first byte.
        # PHX pushes high first. STA writes low first.
        if pc == 0xD45E:
            require(not p.p & clk.game.X and self.elapsed-start == 30, "Unexpected PHX")
            address = p.s
            self.sample = clk.seed.slope.push_sample(self.sample, p.s, p.x, self.edge-start)
        else:
            require(not p.p & clk.game.M and p.d == 0 and self.elapsed-start == 32, "Unexpected STA")
            address = 0x18 if pc == 0xD487 else 0
            self.sample = self.sample[:address]+bytes([p.a & 255])+self.sample[address+1:]
        p.splits.append([pc, address, high-8, high])


@dataclass(frozen=True)
class Run:
    rows: list
    visited: list
    prior: list
    edges: list
    splits: list


def advance(p, phase, pc, offset, inputs):
    """Start between tasks. Do not read recorded memory, callback PCs or times here."""
    require(phase.display == FIRST+1 and (pc, offset) == HANDOFF and not p.calls and not p.scan and
            (p.unit.locked, p.unit.slot) == (3, 0) and p.s == 0x2FF and not p.byte(0x9CE),
            "Different Sea resumption")
    p.trace = Trace(p, None)
    p.visited, p.prior, p.edges = [], [], []
    p.sites = p.sites.union(live.SITES)
    p.extra_sites = p.sites.difference(clk.seed.moth.SITES)
    p.pending.clear()
    p.marks.clear()
    p.splits.clear()
    with p.unit.attach(p):
        rows = list(clk.game.advance(p, phase, pc, offset, inputs))
    return Run(rows, p.visited, p.prior, p.edges, p.splits)


def follow(p, previous, pads, last=LAST):
    """Accept the task returned by the gate prediction and its final idle field."""
    require(previous.phase.display == FIRST and FIRST < last <= LAST and len(pads) >= last and
            previous.low == clk.game.low_wram(p) and previous.end == 331874 and p.byte(0x7EFFFE) == 104,
            "Unexpected previous post")
    return advance(p, previous.phase.at(FIRST+1), *after(previous), pads[FIRST:last])


def predict(image, prefix, *, whole=False, last=LAST):
    """Either predict from input one or resume using just the authenticated field-660 block."""
    require(FIRST < last <= LAST, "Outside the first bubble interval")
    if whole:
        p, initial, rows = gate.predict(image, prefix)
        gate.check(p, rows, initial, *live.start.receipt(prefix)[:2])
        pads = clk.seed.slope.pads(prefix/"recording.bk2", 6086)
        return follow(p, rows[-1], pads, last)

    low, _, _ = live.start.receipt(prefix)
    p, phase, _, _, pads = gate.origin(image, prefix/"recording.bk2", prefix/"emulator/Firmware/SNES_cx4.rom")
    p._ram.update({0x7E0000+i: v for i, v in enumerate(live.start.block(low, FIRST))})
    p.p, p.pc = 0x34, 0x8100
    p.put(0x7EFFFE, 104)
    p.enabled = p.dma_ports[0x420C] = 12
    p.saved = {0: (("RTS", 0x13B),)}
    # Only mode, register, descriptor and indirect bank are used by the window scan.
    for base, target, table in ((0x4330, 0x26, 0x0C), (0x4320, 0x27, 0x13)):
        for i, byte in zip((0, 1, 2, 3, 4, 7), (0x40, target, table, 9, 0, 127)):
            p.dma_ports[base+i] = byte
    return advance(p, phase.at(FIRST+1), *HANDOFF, pads[FIRST:last])


def check(result, low, calls):
    """Verify every scheduled machine visit against the private extension after prediction."""
    events = iter(calls)
    marks = iter(result.visited)
    sites = Counter()
    old = iter(result.prior)
    prior = []
    require(len(result.rows) == LAST-FIRST, "Truncated Sea simulation")
    for row in result.rows:
        n = row.phase.display
        expected = live.block(low, n)
        if row.low != expected:
            i = next(i for i in range(8192) if row.low[i] != expected[i])
            raise ValueError(f"Different low WRAM on {n} at ${i:04X}")
        for pc, tick, a, x, y, status, d, _, s in row.schedule:
            if not selected(pc, d):
                continue
            event = next(events)
            mark, fields = next(marks)
            require(mark == pc, f"Different launcher event on {n}")
            want = (n, pc, tick, *event[3:5], d, a, x, y, status, s, *fields)
            if event != want:
                changed = [k for k, i, j in zip(live.HEADER.split(","), want, event) if i != j]
                raise ValueError(f"Different callback on {n} at ${pc:06X} {changed}")
            require(row.phase.matches(dict(frame=n, cycles=tick, v=event[3], h=event[4])),
                    f"Different beam at {n} ${pc:06X}")
            sites[pc] += 1
            if pc in OLD:
                prior.append((n, *next(old)))
    require(next(events, None) is None and next(marks, None) is None and next(old, None) is None,
            "Trailing launcher observation")
    return sites, prior


def scene(w):
    def integer(a, n=2):
        return int.from_bytes(w[a:a+n], "little")

    require(w[BODY] and w[BODY+10] == 0x29, "Missing Sea body")
    return (w[0x1FAD], w[0xD1], w[0xD2], w[0x9CC], integer(0x9DC, 3), integer(0x9DF, 3), w[0x9FF],
            integer(0x1E5D), integer(0x1E60), BODY, integer(BODY+4, 3), integer(BODY+7, 3),
            integer(BODY+26), integer(BODY+28), w[BODY+1], w[BODY+2], w[BODY+3],
            integer(BODY+53), w[BODY+51], w[BODY+63], w[ORDER], w[BODY+60])


def compare_field(directory, result, prior):
    """Cross-check only gameplay fields with the older, separate full movie trace."""
    record = live.audit.ROOT/"docs/parity/cloud-reviews/linux-wram.json"
    proof = json.loads(record.read_bytes())["seaCanthller"]
    require(live.start.MOVIE == proof["movieSha256"], "Different full recording")

    def table(name):
        path = directory/"Sea Canthller"/name
        info = proof["matches"][name]
        require(live.audit.digest(path) == info["linuxSha256"], "Different field observation")
        with path.open(encoding="utf-8", newline="") as fp:
            rows = list(csv.DictReader(fp))
        require(len(rows) == info["rows"], "Truncated field observation")
        return [r for r in rows if FIRST < int(r["frame"]) <= LAST]

    expected = table("scene.csv")
    for row, ref in zip(result.rows, expected, strict=True):
        state = tuple(int(v) for k, v in ref.items() if k not in ("lag", "cgram"))
        require((row.phase.display, *scene(row.low)) == state,
                f"Different field sample at {row.phase.display}")
    calls = table("calls.csv")
    for entry, ref in zip(prior, calls, strict=True):
        state = tuple(int(v, 16 if k == "pc" else 10) for k, v in ref.items() if k != "role")
        require(entry == state and ref["role"] == ("child" if entry[2] >> 16 == 3 else "body"),
                f"Different field call at {entry[0]} ${entry[2]:06X}")
    return len(expected), len(calls)
