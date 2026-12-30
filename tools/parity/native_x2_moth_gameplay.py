"""P01/G08. Advance the X2 USA Moth CPU, scheduler, DMA and resident CX4 work through display 495."""

import argparse
from collections import Counter
from dataclasses import dataclass
from hashlib import sha1
import json
from pathlib import Path
from zipfile import ZipFile

from linux_movie_audit import require
import native_object_programs as programs
from native_probe import I, M, X, Probe
import native_x2_moth_hold as hold
import native_x2_moth_boot as boot
import native_x2_moth_ready as ready
from native_x3_frost_post import Trace, command_cost
from native_x3_poll_clock import Phase, dma_cost

cx, moth = ready.cx, ready.moth
DEST = ready.live.DEST / "p01-moth-gameplay"
FIRST, LAST = 189, 495


def preload(p):
    """Recover stage 01 selector zero bookkeeping, including the attribute bytes at $7F:8300."""
    require(p.byte(0x1F18) == 0, "Expected the stage entrance load set")
    stages, _ = programs.directory(p.image, programs.PROFILES["X2"].root)
    pos = programs.snes(stages[1]["selectors"][0])
    cursor = 0
    for _ in range(64):
        key = p.byte(pos)
        if key == 255:
            break
        tile = p.word(pos+1) >> 4
        p.put(0x7F8000+2*key, cursor, 2)
        p.put(0x7F8200+key, tile & 255)
        p.put(0x7F8300+key, tile >> 8 | p.byte(pos+5) >> 3 | 32)
        cursor += programs.streams.descriptor("X2", p.image, key)[2]
        pos += 6
    else:
        raise ValueError("Unterminated load set")
    p.put(0x7F830A, 4)
    # Verify the word used by CMP $7FD000 against each archive in begin().
    scratch = Probe(p.image, db=6)
    scratch.run(0x00A151, limit=25000)
    p.put(0x7FD000, scratch.word(0x7FD000), 2)


def low_wram(p):
    return bytes(p._ram[0x7E0000+i] for i in range(8192))


def sampling(op, mode, cycles):
    """Final-cycle length and possible replacement of a two-cycle implied idle."""
    if op in ("INX", "INY", "CLC", "SEC", "TXA", "NOP") and mode == "i" and cycles == 14:
        return 6, True
    # The final idle of $818B follows both stack pulls and is never
    # replaced by a program read. PLA/PLY end on the second pull.
    if op == "RTS" and mode == "i" and cycles == 42:
        return 6, False
    if mode == "i" and ((op == "PHY" and cycles == 30) or (op in ("PLA", "PLY") and cycles == 36)):
        return 8, False
    if op in ("SEP", "REP") and cycles == 22:
        return 6, False
    if mode == "r" and cycles in (16, 22):
        return (6 if cycles == 22 else 8), False
    if op in ("LDA", "LDY", "STA", "STZ", "SBC", "BIT", "DEC", "PLP", "PLB"):
        return 8, False
    if (op, mode, cycles) in (("JMP", "w", 24), ("ASL", "d", 38), ("PEA", "w", 40), ("PHA", "i", 30),
                              ("ADC", "d", 32), ("CMP", "l", 48), ("PHP", "i", 22), ("JSR", "w", 46)):
        return 8, False
    raise ValueError(f"Unreviewed interrupt candidate {op} {mode} {cycles}")


def masked_rtl(end, edge):
    """$7E:26D1 restores NMITIMEN after sampling. The following RTL can accept the NMI."""
    require(end-edge >= 44 and not (end-edge) % 2, "Expected a complete RTL after V225")
    return 0x7E26D4, end-edge-44, end-edge-8, end-edge


class TraceGame(ready.TaskTrace):
    """Keep the task stacks separate across ordinary and retained posts."""

    final_cycle = staticmethod(sampling)

    def __init__(self, p, observe):
        self.observe = observe
        self.edge = None
        super().__init__(p)

    def clear(self):
        super().clear()
        self.accepted = False
        self.sample = None
        self.poll = None

    def append(self, pc):
        p = self.p
        before = self.elapsed
        if self.observe is not None and pc in (0xCF49, cx.LIST, cx.FIRST):
            self.observe(pc, p)
        if pc == 0x819D:
            # $8186 found a new post. Preserve slot six and return to
            # $80F8 with the signal still available to task zero.
            require(p.byte(0xA0) == 0x60 and p.calls and 0x60 not in p.saved, "Decoder yield")
            p.saved[0x60] = tuple(p.calls)
            p.calls.clear()
            Trace.append(self, pc)
        elif pc == 0x8156 and p.byte(0xA0) in (0x10, 0x60):
            key = p.byte(0xA0)
            require(not p.calls and key in p.saved, "Missing transfer task")
            p.calls.extend(p.saved.pop(key))
            Trace.append(self, pc)
        else:
            super().append(pc)
        # A command can straddle V225 while NMI is masked. Charge both busy
        # loops before testing the RTL after the $4200 write in Game.execute.
        if 0x7E26A8 <= pc <= 0x7E26D4:
            return
        if self.edge is None or self.elapsed < self.edge:
            return
        if self.sample is None:
            # The observed writes crossing the edge have not reached
            # low WRAM at H0. Still complete the CPU step before NMI.
            self.sample = low_wram(p)
        if self.elapsed < self.edge+6:
            return
        op = p.executed[pc, p.p & (M | X)]
        last, implied = self.final_cycle(op.mnemonic, moth.asm.OPCODES[op.raw[0]][1], self.elapsed-before)
        point = self.elapsed-last-self.edge
        if point >= 6:
            self.accepted = True
            if implied:
                self.elapsed += 2
            self.poll = (pc, before-self.edge, point, self.elapsed-self.edge)


@dataclass
class Until:
    trace: TraceGame
    target: int

    def __contains__(self, pc):
        return self.trace.accepted or pc == self.target


@dataclass(frozen=True)
class Command:
    display: int
    count: int
    parts: int
    ticks: int
    meters: int
    lists: int
    entry: int
    cost: cx.Cost


@dataclass(frozen=True)
class Field:
    phase: Phase
    pc: int
    kind: str
    schedule: tuple
    strobes: tuple
    pad: tuple
    low: bytes
    service: int
    dma: int
    command: Command | None
    edge: tuple | None
    end: int


class Game(hold.MothTask):
    dma_sites = moth.DMA

    def __init__(self, image, low, observe=None):
        super().__init__(image, low)
        preload(self)
        self.put(0x7EFFFE, 1)
        self.saved = {}
        self.trace = TraceGame(self, observe)
        self.a, self.y, self.p, self.d, self.db = 0x100, 0, 0x34, 0, 6
        self.run(0x80F8, stop=(ready.IDLE,), limit=6)
        require(self.pc == ready.IDLE and not self.calls and self.s == 0x2FF, "Unexpected waiting stack")

    def transfers(self, phase, offset):
        """Derive each DMA request and strobe from this handler's CPU writes."""
        schedule, strobes = [], []
        size = 0
        pending = iter(self.trace.dma)
        for addr, value in self.writes:
            if addr == 0x064305:
                size = value
            elif addr == 0x064306:
                size |= value << 8
            elif addr == 0x06420B:
                delay, site = next(pending)
                require(value == 1 and size and site+3 in self.dma_sites, "Unexpected DMA")
                at = cx.stamp(phase, offset+delay-14+dma_cost(phase.origin+offset, schedule))
                strobes.append((self.dma_sites[site+3], size, at))
                schedule.append((delay+94, 6 if self.byte(site+3) == 0x8A else 8, size))
                size = 0
        require(len(schedule) == len(self.trace.dma), "Missing strobe")
        return schedule, tuple(strobes)

    def service(self, pc, phase, offset, pad):
        tr = self.trace
        tr.edge = None
        waiting = pc in (ready.IDLE, ready.BRANCH)
        blocked = bool(self.byte(0x09CE))
        scripted = tuple(self.word(a) for a in (0xA8, 0xAA, 0xAC)) if self.byte(0x1F63) else None
        kind = "poll" if waiting else "blocked" if blocked else "retained"
        if waiting:
            ready.Scheduler.idle(self, pc)
        else:
            require(pc == self.pc, "Unexpected continuation")
        self._push(pc, 24)
        self._push(self.p, 8)
        self.p |= I
        self.put(0x4210, 128)
        self.put(0x4218, pad, 2)
        self.put(0x421A, 0, 2)
        self.put(0x2142, self.byte(0x7EFFFE))  # Ready peripheral.
        self.put(0x4212, 0)
        if blocked:
            available = ((phase.origin+130+255)//256)*256+33*128
            read = self.byte

            def busy(addr):
                if self._address(addr) == 0x4212:
                    return int(cx.stamp(phase, offset+tr.elapsed-4) < available)
                return read(addr)

            self.byte = busy
        try:
            self.run(moth.VECTOR, stop=(moth.RTI,), limit=5000)
        finally:
            if blocked:
                del self.byte
        require(self.pc == moth.RTI and self.byte(0x09CE) == 255, "NMI exit")
        if scripted is None:
            require(self.word(0xA8) == pad, "Unexpected port-one input")
        else:
            require(tuple(self.word(a) for a in (0xA8, 0xAA, 0xAC)) == scripted, "Changed scripted input")
        tr.visits.append(ready.state(self, moth.RTI, tr.elapsed))
        counts, strobes = self.transfers(phase, offset)
        require(bool(counts) != blocked, "Transfer gate changed")
        visits = []
        for site, t, *regs in tr.visits:
            dma = dma_cost(phase.origin+offset, [v for v in counts if v[0]-94 <= t])
            visits.append((site, offset+t+dma, *regs))
        cpu = tr.elapsed
        end = offset+cpu+dma+52
        self._status(self._pull(8))
        require(self._pull(24) == pc, "Changed interrupt return")
        if waiting:
            end += self.part(pc, moth.ADMIT, 5)
        else:
            self.pc = pc
        return visits, end, kind, strobes, cpu, dma

    def command(self, phase, start):
        tr = self.trace
        count = self.byte(0x6620)
        parts, ticks = command_cost(self)
        meters, first, entry = [tr.start[a] for a in (cx.LIST, cx.FIRST, cx.ENTRY)]
        require(count == tr.count(0xD42A) == 3+sum(self.byte(0xE8+j) for j in range(6)) and
                entry-first == 6890+1996*(count-3) and tr.elapsed-entry == 708,
                "Unexpected packing or command path")
        cost = cx.timing(start+entry, phase.odd, ticks)
        return Command(phase.display, count, parts, ticks, first-meters, entry-first, start+entry, cost)

    def execute(self, phase, start, target):
        tr = self.trace
        tr.edge = hold.WINDOW-4*phase.odd-start
        require(tr.edge > 0, "Missed a task boundary")
        self.run(self.pc, stop=Until(tr, target), limit=90000)
        require(not tr.dma, "Unexpected task DMA")
        visits = [(pc, start+t, *regs) for pc, t, *regs in tr.visits]
        now = start+tr.elapsed
        if tr.accepted:
            return visits, now, target, None
        require(self.pc == target and not tr.sample, "Unfinished task")
        if target == cx.RETURN:
            command = self.command(phase, start)
            now += command.cost.extra
            edge = hold.WINDOW - 4*phase.odd
            if now >= edge:
                # No low-WRAM stores from the interrupt mask through the RTL.
                # The zero-retry trace has already popped the return stack.
                shadow = self.byte(0xC3)
                writes = [v for a, v in self.writes if a & 0xFFFF == 0x4200]
                require(shadow & 128 and writes[-2:] == [shadow & 1, shadow] and
                        tr.elapsed - tr.start[0x7E26D4] == 44 and
                        start + tr.start[0x7E26A8] < edge <= start + tr.start[0x7E26CD] + command.cost.extra,
                        "Unreviewed masked command boundary")
                tr.sample = low_wram(self)
                tr.poll = masked_rtl(now, edge)
                tr.accepted = True
            return visits, now, ready.IDLE, command
        if self.byte(0x09CE):
            # The decoder yielded with a retained post. Re-enter directly.
            now += self.part(ready.IDLE, moth.ADMIT, 5)
            return visits, now, cx.RETURN, None
        return visits, now, None, None


def predict(image, low, phase, pc, offset, pads, *, observe=None):
    """Continue from READY without later clocks, interrupt PCs or post decisions.

    An optional passive observer receives (PC, probe) just before the
    post-main armor copy, meter dispatch and first priority scan.
    """
    require(phase.display == FIRST and len(pads) == LAST-FIRST+1, "Unexpected gameplay window")
    yield from advance(Game(image, low, observe), phase, pc, offset, pads)


def advance(p, phase, pc, offset, pads):
    """Advance a prepared task from its first waiting or resumed vector."""
    target = cx.RETURN
    carry = []
    for pad in pads:
        masked = pc == cx.RETURN and p.trace.poll and p.trace.poll[0] == 0x7E26D4
        require(not offset % 2 and (offset == p.trace.poll[-1]+94 if masked else 100 <= offset < 160),
                "Unexpected vector phase")
        visits, now, kind, strobes, cpu, dma = p.service(pc, phase, offset, pad)
        pads_at_rti = tuple(p.word(a) for a in (0xA8, 0xAA, 0xAC))
        command = None
        while target is not None:
            extra, now, target, issued = p.execute(phase, now, target)
            visits.extend(extra)
            if issued:
                require(command is None, "Two commands in one display")
                command = issued
            if p.trace.accepted:
                break
        # An opcode can be fetched in the new display before vectoring.
        edge = hold.WINDOW-4*phase.odd
        current = carry+[row for row in visits if row[1] < edge]
        carry = [(site, t-edge, *regs) for site, t, *regs in visits if t >= edge]
        schedule = tuple((a, cx.stamp(phase, t), *regs) for a, t, *regs in current)
        sample = p.trace.sample or low_wram(p)
        yield Field(phase, pc, kind, schedule, strobes, pads_at_rti, sample, cpu, dma, command,
                    p.trace.poll, now)
        if target is None:
            require(not carry and not p.trace.poll, "Carried idle callback")
            pc, offset = ready.interrupt(now-edge)
            target = cx.RETURN
        else:
            require(p.trace.accepted and p.trace.poll, "Lost task continuation")
            pc, offset = p.pc, now-edge+94
        phase = phase.at(phase.display+1)


def begin(image, archive, key):
    """Continue into gameplay using only the ROM and pinned recording."""
    start, low = ready.bootstrap(image, archive, key)
    control = Probe(image, db=6)
    preload(control)
    boot.check_high(boot.rx.read_state(archive, key), control._ram)
    return from_boot(image, archive, start, low)


def from_boot(image, archive, start, low23):
    """Return arguments for predict(image, *args) using a bootstrap continuation and low WRAM."""
    require(start[0].display == ready.FIRST and len(low23) == 8192, "Unexpected READY seed")
    with ZipFile(archive) as z:
        lines = z.read("Input Log.txt").decode("utf-8-sig").splitlines()
    require(lines[:2] == ["[Input]", cx.nmi.KEY] and lines[-1] == "[/Input]", "Unexpected pad format")
    pads = [cx.nmi.buttons(lines[i+1]) for i in range(ready.FIRST, LAST+1)]
    saved = None
    for phase, pc, visits, _, _, state in ready.predict(image, low23, *start, pads[:FIRST-ready.FIRST+1]):
        if phase.display == FIRST-1:
            saved = state
        if phase.display == FIRST:
            require(saved is not None and visits[0][0] == moth.VECTOR, "Missing READY handoff")
            return saved, phase, pc, visits[0][1]-phase.origin, pads[FIRST-ready.FIRST:]
    raise ValueError("READY stopped before gameplay")


def compare(row, block, transfers, memory):
    phase = row.phase
    i = phase.display
    vector = ready.live.single(block, i, moth.VECTOR)
    rti = ready.live.single(block, i, moth.RTI)
    require(vector["stacked"] == row.pc and vector["status"] == vector["p"] and
            bool(vector["post"]) == (row.kind == "blocked"), f"Wrong interrupt state at {i}")
    require(row.pad == tuple(rti[k] for k in ("held", "old", "edge")), f"Pad difference at {i}")
    require(list(row.strobes) == transfers, f"Different DMA at {i}")
    require(len(row.schedule) == len(block), f"Different callback count at {i}")
    for calculated, ref in zip(row.schedule, block, strict=True):
        require(calculated == tuple(ref[k] for k in ("pc", "cycles", *ready.REGS)) and phase.matches(ref),
                f"Different callback at {i} ${calculated[0]:06X}")
    require(row.low == memory[i*8192:(i+1)*8192], f"Low WRAM differs at {i}")


def elapsed(phase, clock):
    """Remove refresh from one predicted callback. Also test the short-line conversion."""
    delta = clock-phase.origin
    short = 4 if phase.odd and delta >= 16*1364-4 else 0
    lines, h = divmod(delta+short, 1364)
    require(0 <= lines < 262, "Outside display interval")
    position = delta-40*(lines+int(h >= 538-(clock-h) % 8))
    require(cx.stamp(phase, position) == clock, "Ambiguous callback phase")
    return position


def summary(run):
    returns, sites, kinds, meters, totals, dma, lists = (Counter() for _ in range(7))
    edges, selected = [], []
    for index, row in enumerate(run):
        phase = row.phase
        i = phase.display
        require(i == FIRST+index, "Missing display")
        at = {pc: elapsed(phase, clock) for pc, clock, *_ in row.schedule}
        kinds[row.kind] += 1
        returns[f"{row.pc:06X}"] += 1
        sites.update(f"{pc:06X}" for pc, *_ in row.schedule)
        totals.update(dict(callbacks=len(row.schedule), low=len(row.low), service=row.service, dma=row.dma))
        require(at[moth.RTI]-at[moth.VECTOR] == row.service+row.dma, "Incomplete handler")
        for kind, _, _ in row.strobes:
            dma[kind] += 1
        if row.command is not None:
            item, cost = row.command, row.command.cost
            require(item.entry == at[cx.ENTRY] and at[cx.RETURN] == item.entry+cost.intrinsic,
                    "Submission and return differ")
            lists[item.count] += 1
            meters[item.meters] += 1
            totals.update(dict(commands=1, records=item.count, components=item.parts, device=item.ticks,
                               meters=item.meters, lists=item.lists, wrapper=cost.intrinsic,
                               pageReads=cost.page_reads, commandReads=cost.command_reads))
        if row.edge and i < LAST:
            pc, before, point, end = row.edge
            following = run[index+1]
            require(following.schedule and following.kind != "poll" and
                    any(site == moth.VECTOR and t-following.phase.origin == end+94
                        for site, t, *_ in following.schedule), "Missing vector at predicted phase")
            edges.append([i+1, f"{pc:06X}", before, point, end, f"{following.pc:06X}", following.kind])
        if i in (189, 190, 210, 211, 289, 397, 475, 479, 482, 483, 484, 485, 490, 491, 492, 493, 494, 495):
            selected.append([i, f"{row.pc:06X}", *[at.get(k) for k in (
                moth.VECTOR, moth.RTI, moth.ADMIT, 0xCE75, 0xCEA4, 0xCEA8, 0xCF49,
                cx.LIST, cx.FIRST, cx.ENTRY, cx.RETURN, 0x812B)]])
    return dict(totals=dict(totals), interrupts=dict(sorted(returns.items())), kinds=dict(sorted(kinds.items())),
                sites=dict(sorted(sites.items())), dma=dict(sorted(dma.items())),
                lists=[list(x) for x in sorted(lists.items())], meters=[list(x) for x in sorted(meters.items())],
                edges=edges, selected=selected)


def case(base, root, key):
    folder = base/key/"normal"
    image = (folder/"source.sfc").read_bytes()
    require(sha1(image).hexdigest() == moth.asm.REVISIONS["X2"], "Unexpected X2 image")
    memory = root/Path(ready.live.MOVIES[key][1]).stem/"scene-memory.bin"
    seed = begin(image, folder/"recording.bk2", key)
    calculation = list(predict(image, *seed))
    # No callback, bus log or later WRAM sample was read before this point.
    expected = memory.read_bytes()
    for mode in ready.live.MODES:
        path = base/key/mode
        blocks = moth.grouping(ready.live.events(path/"beam.csv", key))
        transfers = moth.transfer_rows(moth.writes(path/"ports.csv")[1:])
        for row in calculation:
            i = row.phase.display
            compare(row, blocks[i], transfers[i], expected)
    return summary(calculation)


def evidence(base, root):
    results = {key: case(base, root, key) for key in moth.CLIPS}
    prior = json.loads(moth.DEST.with_suffix(".json").read_bytes())
    moth.verify(prior)
    require(moth.private(base, root) == prior, "Earlier paired Moth controls changed")
    return dict(schema=1, rom=moth.asm.REVISIONS["X2"], first=FIRST, last=LAST, **results)


# Independent instruction checks on the published edge observations only.
# Each record gives the continuation, fetch-to-poll time and final cycle.
POLL_CHECKS = {
    "00DD15": ("00DD18", 16, 8),  # LDY #word
    "00817C": ("00817E", 16, 6),  # SEP
    "00B31D": ("00B31E", 8, 8),   # INY, idle replaced by a read
    "00B317": ("00B319", 40, 8),
    "00B2ED": ("00B2EF", 24, 8),
    "008186": ("008189", 24, 8),
    "00B2EB": ("00B2ED", 24, 8),
    "00B327": ("00B329", 46, 8),
    "00B332": ("00B334", 8, 8),   # BEQ, not taken
    "00B2E8": ("00B2EA", 24, 8),
    "00B2AB": ("00B2AD", 40, 8),
    "00B294": ("00B295", 20, 8),
}


def verify_edges(rows, expected):
    require([r[0] for r in rows] == expected, "Changed non-poll displays")
    for _, pc, before, point, end, resume, kind in rows:
        require(pc in POLL_CHECKS and POLL_CHECKS[pc] == (resume, point-before, end-point) and
                point >= 6 and not point % 2 and
                kind == ("blocked" if pc in ("00DD15", "00817C") else "retained"),
                "Changed interrupt sample or continuation")


def verify_selected(item):
    edges = {i: (pc, end+94) for i, _, _, _, end, pc, _ in item["edges"]}
    for i, pc, vector, rti, admit, main, player, end, cf49, hud, lists, entry, done, clear in item["selected"]:
        require(FIRST <= i <= LAST and 100 <= vector < 160 and rti > vector, "Invalid service")
        if i in edges:
            require(edges[i] == (pc, vector), "Vector does not follow the sample")
        elif pc == "008100":
            require(admit-rti == 52+48, "Changed branch interruption")
        else:
            require(pc == "008103" and admit-rti == 52+22+48, "Changed load interruption")
        actual = [value for value in (vector, rti, admit, main, player, end, cf49, hud, lists, entry, done, clear)
                  if value is not None]
        require(all(type(n) is int and n % 2 == 0 and n < hold.WINDOW for n in actual) and
                actual == sorted(set(actual)), "Unordered callback times")
        require((admit is None) == (pc in ("00DD18", "00817E")), "Changed admission")
        if admit is not None:
            require(main-admit == 3476 and player-main == 596, "Unexpected admission work")
        if entry is not None:
            require(lists-hud in (10396, 14894, 14958) and entry-lists >= 6890 and
                    (entry-lists-6890) % 1996 == 0 and done-entry >= 708 and
                    (done-entry-708) % 78 == 0, "Changed list or command cost")


def verify(data):
    require((data["schema"], data["rom"], data["first"], data["last"]) ==
            (1, moth.asm.REVISIONS["X2"], FIRST, LAST), "Unexpected gameplay scope")
    for key, admitted, shifted in (("MN", 305, [484, 491, 494, 495]),
                                    ("MB", 307, [485, 486, 487, 490, 491, 492, 493, 494, 495])):
        item = data[key]
        verify_edges(item["edges"], shifted)
        verify_selected(item)
        total = item["totals"]
        count = LAST-FIRST+1
        kinds = Counter(row[-1] for row in item["edges"])
        kinds["poll"] = count-len(shifted)
        paths = Counter(row[-2] for row in item["edges"])
        idle = sum(item["interrupts"][pc] for pc in ("008100", "008103"))
        require(kinds == item["kinds"] and idle == kinds["poll"] and
                paths == {k: v for k, v in item["interrupts"].items() if k not in ("008100", "008103")},
                "Changed interrupt partition")
        common = (moth.ADMIT, moth.READY, 0x98FB, 0xCE75, 0xCEA4, 0xCEA8, 0xCF49, 0xCF4E,
                  cx.LIST, cx.FIRST, cx.ENTRY, cx.RETURN, 0x812B)
        require(all(item["sites"][f"{pc:06X}"] == admitted for pc in common) and
                all(item["sites"][f"{pc:06X}"] == count for pc in (moth.VECTOR, moth.RTI)) and
                total["callbacks"] == sum(item["sites"].values()) and total["low"] == 8192*count and
                item["dma"]["oam"] == admitted, "Changed site coverage")
        require(sum(n for _, n in item["lists"]) == admitted == total["commands"] and
                sum(x*n for x, n in item["lists"]) == total["records"] and
                sum((6890+1996*(x-3))*n for x, n in item["lists"]) == total["lists"] and
                total["wrapper"] == 708*admitted+78*(total["pageReads"]+total["commandReads"]-2*admitted),
                "Inconsistent packing or wait work")
        require(item["meters"] == ([[10396, 305]] if key == "MN" else
                [[10396, 16], [14894, 131], [14958, 160]]) and
                total["meters"] == sum(x*n for x, n in item["meters"]), "Unexpected meter path")
        quantities = ("callbacks", "service", "dma", "records", "components", "device", "pageReads", "commandReads")
        checks = {"MN": (7835, 2860296, 2235306, 2179, 12754, 1880874, 2821, 27575),
                  "MB": (8122, 2922754, 2406590, 2037, 13470, 1947088, 3053, 28531)}
        require(tuple(total[k] for k in quantities) == checks[key], "Changed work totals")
        require(sum(item["dma"].values()) == (1146 if key == "MN" else 1204), "Changed DMA count")
    left, right = (data[k]["selected"][0] for k in ("MN", "MB"))
    require(left[:7] == right[:7] == [189, "008103", 132, 11908, 12030, 15506, 16102] and
            (left[7], right[7]) == (32750, 52792), "Changed first player visits")


def check_join(data, initial, gate, entry):
    """Partition the original observations without double-counting the first player prefix."""
    require(initial["nextVector"] == [gate["selected"][0][0], False, *gate["selected"][0][1:3]],
            "Different first READY vector")
    prefix = gate["selected"][-1][-1]
    before = FIRST-ready.FIRST
    require(prefix == len(gate["at189"]) == 9 and gate["selected"][-1][0] == FIRST,
            "Lost the shared player prefix")
    n = sum(initial["sites"].values()) + gate["totals"]["callbacks"] - prefix
    low = initial["lowBytes"] + gate["totals"]["bytes"]
    for key in moth.CLIPS:
        case, prior = data[key], entry["cases"][key]
        proof, total = prior["proof"], case["totals"]
        require(initial["module"] == gate["module"] == proof["module"] and
                initial["rom"] == gate["rom"] == entry["rom"] == data["rom"], "Different sources")
        require(n+total["callbacks"] == proof["callbacks"] and
                low+total["low"] == proof["samples"]*8192 == (LAST+1)*8192, "Coverage gap or overlap")
        require(case["sites"]["00CEA4"] == prior["players"] and
                before+total["commands"] == prior["starts"] and
                boot.LAST+case["kinds"].get("blocked", 0) == prior["holds"], "Changed admission totals")
        dma = Counter(case["dma"])
        dma["oam"] += before
        require(dma == {name: value[0] for name, value in prior["dma"].items()}, "Wrong DMA partition")
        row = case["selected"][0]
        require(row[0:2] == [FIRST, "00"+gate["selected"][-1][1]], "Wrong first player interrupt")
        # All shared arrivals precede the short scanline and avoid the
        # two-dot refresh ambiguity. Try all four half-dot alignments.
        for h in range(0, 8, 2):
            translated = [cx.stamp(Phase(FIRST, h, True), t)-h for t in row[2:7]]
            require(translated == [gate["at189"][i] for i in (0, 3, 4, 7, 8)], "Changed shared prefix")


def render(data):
    verify(data)
    prior = []
    for module in (boot, ready, moth):
        item = json.loads(module.DEST.with_suffix(".json").read_bytes())
        module.verify(item)
        prior.append(item)
    check_join(data, *prior)
    mn, mb = data["MN"], data["MB"]
    names = (("callbacks", "CPU callbacks"), ("commands", "Admitted player visits and commands"),
             ("low", "Low-WRAM bytes compared"), ("service", "NMI CPU clocks to RTI"),
             ("dma", "DMA master clocks"), ("meters", "Meter CPU clocks"), ("lists", "List CPU clocks"),
             ("records", "Submitted records"), ("components", "Components examined"),
             ("device", "HG51B cycles"), ("pageReads", "Page reads"), ("commandReads", "Command reads"),
             ("wrapper", "Wrapper CPU clocks including retries"))
    work = "\n".join(f"| {label} | {mn['totals'][k]:,} | {mb['totals'][k]:,} |" for k, label in names)
    table = "\n".join(f"| {key} | {i} | {pc} | {at} | {test} | {end} | {end+94} | {dest} | {state} |"
                      for key in moth.CLIPS for i, pc, at, test, end, dest, state in data[key]["edges"])
    return f"""# P01 and G08 · Continuous X2 Moth gameplay

The CPU predicts **two blocked displays on Neons and none on Burner**
through display 495. The Neons camera holds the old post on 484.
The task yield holds it on 491. Eleven other interrupts arrive
inside the transfer worker after the old post was cleared. All
eleven admit the next player visit on that same display.

The [replay](../../../tools/parity/native_x2_moth_gameplay.py) starts
from each recording's [initial CPU and RAM](p01-moth-boot.md), the
X2 USA image and the controller log. It calculates the [transfer
schedule](p01-moth-modes.md) and carries the [READY state](p01-moth-ready.md)
through 188, rebuilds the two map directories, active links and
selector-zero resource metadata, then predicts the entire interval.
No subsequent frame observation supplies a clock, register, worker
cursor, upload length, random seed, admission or interrupt PC.

## Complete interval from the saved state

Each route covers low WRAM at all **496** samples including the
starting state. Count 24 samples through 23, 165 in READY through
188 and 307 in gameplay. That is 4,063,232 byte comparisons each.
The nine shared callbacks through the first player entry at 189
count once. The totals are 10,944 PC and register sets on Neons and
11,231 on Burner. Adding 165 READY transfers per entrance to the
gameplay counts gives 2,680 DMA starts across both routes. Each
category agrees with the [paired original observations](p01-moth-entry.md).
The paired controls preserve the emulator's load warnings there.

## Independent checks on displays 189 through 495

Normal and individually advanced playbacks agree with **15,957**
predicted callbacks. Each test compares the PC, master clock,
beam, A, X, Y, P, D, DBR and S. At each NMI it also checks the stacked
PC, status, pending post and three controller words. The 2,350
channel-zero starts agree on class, length and clock. All 614 samples
match all 8,192 bytes of low WRAM. Counts below are per route,
without doubling the work for the two playback modes.

| Observation | Neons (MN) | Burner (MB) |
| --- | ---: | ---: |
{work}

The first player calls both enter `$CEA4` at 16,102 usable
clocks after line 225. They reach `$CEA8` at 32,750 and 52,792.
The two routes already differ by 20,042 clocks here. The first
`$CF49` arrivals retain that difference at 68,356 and 88,398.
The `$D25A` to `$D36D` meter interval costs 10,396 on all
305 Neons visits. Burner uses 10,396 on 16 visits, 14,894 on
131 and 14,958 on 160. The two longer paths exceed the ordinary
HUD assumed by the published `999a448e` sprite preparation helper.

From `$D36D` to `$7E:2680` the player and two visible fixed
records bring base work to 6,890. Each additional priority record
adds 1,996. The [resident command model](p01-moth-cx4.md) uses
the actual submission writes and HG51B work. With both status loops
included, the wrapper costs 708 plus 78 per additional poll.
Each return feeds the following CPU work and wait loop.

## Which interrupts retain the post

The ordinary `$8100` and `$8103` waits account for 303 MN and
298 MB vectors. Every other vector is below. Positions count usable
master clocks relative to line 225 H0. Sample means the poll before
the final CPU cycle. H6 is the first eligible sample. The vector
callback follows completion by 94 clocks.

| Route | Display | Instruction | Start | Sample | End | Vector | Saved PC | Post |
| --- | ---: | --- | ---: | ---: | ---: | ---: | --- | --- |
{table}

* On MN 484, `$DD18` resumes the ninth column. The task reaches
  `$D25A` at 8,958 and `$D2AA` at 53,138. See the
  [player timer controls](p01-moth-hold.md).
* On MN 490, `$D2AA` occurs at 345,760. The next 1,132 clocks
  put `$817C` four clocks **inside** display 491, ahead of the
  interrupt callback. SEP samples at H20 and completes at H26.
  The vector enters at H120. After RTI at 5,338 the task resumes
  at `$817E` at 5,390. The `$812B` clear arrives at 8,824.
  Neither held interrupt performs DMA or admits another player visit.
* The worker runs after `$812B`. An interrupt there posts with
  DMA enabled. Its return continues the interrupted instruction
  stream. The next set post at `$8186` saves slot six
  at `$819D` and returns to `$80F8` without clearing the post.
  The scheduler can admit task zero immediately. On MN 494 the
  accepted INY uses an eight-clock PC read instead of its six-clock
  idle. The resulting continuation is `$B31E` at vector H118.

## State boundaries and limits

The attribute table at `$7F:8300` matters even when callback
times agree. The stage 01 load set supplies the high metadata used
by the hanging actor on MN 289. For the `$B2F7` comparison, the
word produced by `$00:A151` equals the word in both initial states
and reproduces carry across the worker polls. The same archive check
covers every reconstructed load-set byte, including `$7F:830A`.
This establishes initial values without identifying their last writer.
The model also assumes the [ready peripheral](p01-moth-nmi.md)
and resident command pages throughout the measured interval.

The field sample and interrupt stack belong to distinct instants.
For example, at the start of MB 485 the word store at `$B2ED`
has begun but has not committed to low WRAM. Use the earlier bytes
for the observation at H0, complete the CPU operation, and then
deliver the interrupt. The pre-instruction copy is valid for these
observed crossings. Other bus alignments need their own checks.

The [receipt](p01-moth-gameplay.json) records selected callback
offsets in the order display, saved PC, vector, RTI, `$8105`,
`$CE75`, `$CEA4`, `$CEA8`, `$CF49`, `$D25A`, `$D36D`,
`$7E:2680`, `$D2AA`, `$812B`. A missing callback remains null.
No observations after display 495 are asserted.

Run `python3 -B tools/parity/native_x2_moth_gameplay.py` for the
published arithmetic. For both private playbacks, supply
`--moth-pairs PAIRS --reference-dir ROOT` as in the
[entry study](p01-moth-entry.md). Add `--write` to regenerate.
The optional replay test uses `XSHARP_TEST_MOTH_PAIRS` and
`XSHARP_TEST_SCENE_DIR`. Keep images, movie states, low WRAM and
transfer contents private. This test covers the original CPU
schedule. It does not run a managed stage or compare rendered output.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("moth-pairs", "reference-dir"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    roots = args.moth_pairs, args.reference_dir
    if any(roots) or args.write:
        require(all(roots), "Supply both private roots")
        data = evidence(*roots)
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    page = render(data)
    for suffix, text in ((".json", json.dumps(data, indent=2)+"\n"), (".md", page)):
        path = DEST.with_suffix(suffix)
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == text, f"Stale {path.name}")
    print("Checked 614 Moth gameplay displays and 612 admitted commands.")


if __name__ == "__main__":
    main()
