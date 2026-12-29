"""P02. Resume the X3 USA Frost Shield movie at the interrupted opcode fetch."""
import argparse
from collections import Counter
import csv
from dataclasses import dataclass
from hashlib import sha1
import json
from pathlib import Path
from zipfile import ZipFile

from linux_movie_audit import require
from native_probe import I, M, X, Z
import native_x2_moth_boot as boot
from native_x2_moth_cx4 import stamp
import native_x3_catfish_scenes as scenes
from native_x3_catfish_scheduler import TaskProbe
import native_x3_frost_post as fp
from native_x3_frost_schedule import PAUSE, SAVED
import native_x3_poll_clock as clk

rx, live = boot.rx, boot.live
DEST = live.DEST / "p02-frost-origin"
WRAM = boot.modes.WRAM
NMI = (fp.POST, 0x7E2027, 0x7E2034, 0x7E2042)
SITES = NMI + (0x8108, 0x812E, 0x8131, 0x817F, 0x819E, 0xCCDF, 0xCB2B, 0xC5DB, 0x998C,
               0x9987, 0x9C54, 0xDD59, 0x038DAE, 0x038DEC, 0x7E26C8, 0x7E26F4, 0x038DF0)
MOVES = (0x7E2326, 0xCD49, 0xCFD8, 0xCFE4, 0xCB54, 0xA39B, 0xA3A7)
LAST = 18
SPIN = (8, 8, 8, 8, 8, 8, 6)


def cpu_page(data):
    """Use the pinned Waterbox layout. The four live thread pages end at the thread set."""
    pos = data.index(rx.BLOCK, 0, 1024)+len(rx.BLOCK)+32+16
    flags, dirty = data[pos:pos+rx.LIMIT], data[pos+rx.LIMIT:pos+2*rx.LIMIT]
    visible = pos+2*rx.LIMIT
    slots = [i for i in range(visible, len(data), rx.PAGE) if data.startswith(b"GuestThreadSet", i)]
    require(len(slots) == 1 and slots[0] >= visible+4*rx.PAGE, "Missing guest thread records")
    active = [i for i in range(0xA468, len(dirty)) if dirty[i]]
    require(active == [0xA674, 0xA680, 0xA68C, 0xA698] and all(flags[i] == 5 for i in active),
            "Unexpected guest thread stack pages")
    return data[slots[0]-4*rx.PAGE:slots[0]-3*rx.PAGE]


def pending(page, debt):
    """Native slow-bus BEQ. Four clocks before the bus read, four after it."""
    require(len(page) == rx.PAGE and debt in (2, 4), "Unreviewed CPU substep")
    for offset, ret in ((0xEC8, 0x10EBB8), (0xF28, 0x11EB17)):
        require(int.from_bytes(page[offset:offset+8], "little") == rx.HOST+ret,
                "Expected the trailing half of the saved opcode fetch")
    return 22-4-debt


def restore(image, data):
    require(sha1(image).hexdigest() == fp.asm.REVISIONS["X3"], "Unexpected X3 revision")
    spans = [(0, scenes.SIZE), (0xFFFE, 1)]+[(0x10000+at, n) for at, n in SAVED]
    wanted = {n//rx.PAGE for n in (rx.COUNTER, rx.SMP, rx.CPU)}
    for offset, size in spans:
        wanted.update(range((WRAM+offset)//rx.PAGE, (WRAM+offset+size-1)//rx.PAGE+1))
    pages = rx.pages(data, wanted)

    def take(address, length):
        first, start = divmod(address, rx.PAGE)
        last = (address+length-1)//rx.PAGE
        return b"".join(pages[i] for i in range(first, last+1))[start:start+length]

    def field(address, size=1, signed=False):
        return int.from_bytes(take(address, size), "little", signed=signed)

    c = rx.CPU
    origin = field(rx.COUNTER, 8)
    phase = boot.moth.vblank_phase(1, origin)
    seed = rx.Seed(origin, 1, 0, 0, field(c+0x48, 8), field(rx.SMP+0x20, 8), field(rx.SMP+0x28, 8, True))
    require(phase.origin == origin and (seed.cpu_rate, seed.receiver_rate) == (clk.CPU_HZ, 2050560)
            and (field(c+8, 3), field(c+0x28, 3)) == (fp.WAIT+4, fp.WAIT+3), "Different fetch phase")
    flags = take(c+25, 8)
    status = sum(bit << i for i, bit in enumerate(flags))
    require(max(flags) == 1 and status & Z and not field(c+33), "Expected a taken native BEQ")
    low = take(WRAM, scenes.SIZE)
    p = TaskProbe(image, low, y=field(c+16, 2), returns=PAUSE)
    require(boot.state(p) == (field(c+12, 2), field(c+14, 2), field(c+16, 2), status,
                              field(c+22, 2), field(c+24), field(c+20, 2)), "Different suspended registers")
    for offset, size in spans[1:]:
        for j, value in enumerate(take(WRAM+offset, size)):
            p.put(0x7E0000+offset+j, value)
    require(p.byte(0x7EFFFE) == field(rx.SMP+0x86), "Initial receiver mismatch")
    # Check the relocated service, wrapper and comparison word reconstructed from the ROM.
    boot.check_high(data, {addr: p.byte(addr) for base, n in ((0x7E2000, 0x622), (0x7E26A0, 0x55),
                                                               (0x7FD000, 2)) for addr in range(base, base+n)})
    remain = pending(cpu_page(data), seed.debt)
    p.run(fp.WAIT+3, stop=(fp.WAIT,), limit=1)
    require(p.pc == fp.WAIT and not p.byte(0x09CE), "Expected an empty wait")
    return p, phase, remain+94


def inputs(archive):
    with ZipFile(archive) as z:
        lines = z.read("Input Log.txt").decode("utf-8-sig").splitlines()
    require(len(lines) == scenes.SCENES[scenes.FROST][0]+2 and lines[:2] == ["[Input]", scenes.KEY]
            and lines[-1] == "[/Input]", "Unexpected movie controls")
    return tuple(map(scenes.buttons, lines[2:-1]))


class Transfers(fp.Trace):
    def append(self, pc):
        if pc not in MOVES:
            return super().append(pc)
        op = self.p.executed[pc, self.p.p & (M | X)]
        require(op.mnemonic == "MVN", "Unexpected block transfer")
        list.append(self, pc)
        self.start.setdefault(pc, self.elapsed)
        self.elapsed += 52


class Service(Transfers):
    def clear(self):
        super().clear()
        self.rows = []

    def mark(self, pc):
        self.rows.append((pc, self.elapsed, *boot.state(self.p)))

    def append(self, pc):
        if pc in NMI:
            self.mark(pc)
        super().append(pc)


def transfer_queue(p, tr):
    schedule, ports = [], {}
    for a, v in p.writes:
        if 0x064200 <= a < 0x064380:
            ports[a & 65535] = v
        if a == 0x06420B:
            require(v == 1 and len(schedule) < len(tr.dma), "Expected DMA channel zero")
            delay, pc = tr.dma[len(schedule)]
            schedule.append((delay+94, 6 if p.byte(pc+3) == 0x8A else 8,
                             ports[0x4305]+256*ports[0x4306]))
    require(len(schedule) == len(tr.dma), "Missing transfer length")
    enabled = ports.get(0x420C, 0)
    if enabled:
        require(enabled == 128 and [ports[i] for i in range(0x4370, 0x4375)] == [1, 38, 2, 9, 0],
                "Unreviewed HDMA channel or source")
    return schedule, enabled


def service(p, phase, pc, offset, pad):
    status = p.p
    p.put(0x4218, pad, 2)
    p.put(0x2142, p.byte(0x7EFFFE))
    p._push(pc, 24)
    p._push(status, 8)
    p.p |= I
    p.trace = tr = Service(p)
    p.run(fp.POST, stop=(NMI[-1],), limit=8000)
    require(p.pc == NMI[-1], "Missing return from NMI")
    tr.mark(p.pc)
    schedule, enabled = transfer_queue(p, tr)
    rows = []
    for site, delay, *registers in tr.rows:
        active = [item for item in schedule if item[0] <= delay+94]
        dma = clk.dma_cost(phase.origin+offset, active)
        rows.append((site, stamp(phase, offset+delay+dma), *registers))
    p._status(p._pull(8))
    require(status == p.p and pc == p._pull(24), "Changed return from NMI")
    return rows, offset+tr.elapsed+dma+52, schedule, enabled, dma


def events(p, phase):
    """Channel 7 mode 1. The non-repeat rows send one pair per run, then reload."""
    line0 = 37*clk.USABLE-4*phase.odd
    yield line0+12+(phase.origin+line0) % 8, 16
    y = 0
    for addr in range(0x902, 0x902+80-2, 3):
        length = p.byte(addr)
        require(0 < length < 128, "Expected a non-repeat HDMA run")
        for j in range(length):
            yield line0+clk.USABLE*y+1104-clk.REFRESH, 16+16*(j == 0)
            y += 1
            if y == 225:
                return
    raise ValueError("Missing visible HDMA lines")


def cycles(op, n):
    """Only expanded for the instructions crossing an HDMA request or its halt."""
    name, mode = fp.asm.OPCODES[op.raw[0]]
    if name == "MVN":
        return (8, 8, 8, 8, 8, 6, 6)
    if name == "RTS":
        return (8, 6, 6, 8, 8, 6)
    if name == "JSL":
        return (8, 8, 8, 8, 6, 8, 8, 8)
    if name in ("PHP", "PHX"):
        return (8, 6)+(8,)*((n-14)//8)
    if name == "XBA":
        return (8, 6, 6)
    if n % 8 == 0:
        return (8,)*(n//8)
    if mode == "r" or name in ("TXA", "INX"):
        return (8,)*(n//8)+(6,)
    if name == "DEC" and mode == "d":
        return (8,)*(2+op.m//8)+(6,)+(8,)*(op.m//8)
    if mode in ("d", "dx", "wx", "wy"):
        return (8,)*len(op.raw)+(6,)+(8,)*(op.m//8)
    raise ValueError(f"Unreviewed HDMA instruction at ${op.bus:06X}")


def halt(absolute, cost, step):
    require(step in (6, 8) and cost in (16, 32), "Unexpected HDMA request")
    used = 8-absolute % 8+cost
    return used+step-used % step


class Scan:
    def __init__(self, p, phase, start, enabled):
        self.phase, self.at = phase, start
        self.requests = list(events(p, phase)) if enabled else []
        self.index = self.total = 0
        self.pending = False

    def pay(self, step):
        if self.index == len(self.requests):
            return
        when, cost = self.requests[self.index]
        if self.at >= when:
            if not self.pending:
                self.pending = True
                return
            stall = halt(stamp(self.phase, self.at), cost, step)
            self.at += stall
            self.total += stall
            self.index += 1
            self.pending = False

    def advance(self, op, n):
        if self.index == len(self.requests) or self.at+n <= self.requests[self.index][0]:
            self.at += n
            return
        steps = cycles(op, n)
        require(n == sum(steps), "Incorrect CPU bus steps")
        for step in steps:
            self.pay(step)
            self.at += step

    def finish(self):
        # Skip only entire idle loops before the next request.
        while self.index < len(self.requests):
            when, _ = self.requests[self.index]
            self.at += 54*max(0, (when-self.at)//54-1)
            for step in SPIN:
                self.pay(step)
                self.at += step
        return clk.wait(self.at-fp.FIELD+4*self.phase.odd)


class Task(Transfers):
    def __init__(self, p, scan):
        self.scan = scan
        self.rows, self.commands = [], []
        self.ready = self.reads = self.trigger = 0
        super().__init__(p)

    def append(self, pc):
        p, scan = self.p, self.scan
        if pc in SITES:
            self.rows.append((pc, stamp(scan.phase, scan.at), *boot.state(p)))
        old = self.elapsed
        super().append(pc)
        scan.advance(p.executed[pc, p.p & (M | X)], self.elapsed-old)
        if pc == 0x7E26D4:
            self.ready = scan.at+clk.USABLE-(scan.at+4*scan.phase.odd) % clk.USABLE
            self.reads = 0
        if pc == 0x7E26E1:
            self.trigger = scan.at-self.ready
            self.device = fp.command_cost(p)[1]
            if scan.requests:
                # With HDMA in the loop a fixed 78-clock retry is unsafe.
                # Both adjacent whole-line choices are far from the retirement threshold.
                work = self.device*clk.CPU_HZ
                line = 1364*clk.CX4_HZ
                lines = work//line+1
                require(min(work % line, line-work % line) > 64*clk.CX4_HZ,
                        "Need a finer device phase under HDMA")
            else:
                lines, _ = clk.retirement(self.trigger, self.device)
            self.ready += lines*clk.USABLE
            self.page, self.reads = self.reads, 0
        if pc in (0x7E26D8, 0x7E26E5):
            require(self.ready, "Missing CX4 request")
            p.put(0x7F5E, 64*int(scan.at-4 < self.ready))
            self.reads += 1
        if pc == 0x7E26F4:
            self.commands.append([self.device, self.page, self.reads])


@dataclass
class Display:
    phase: clk.Phase
    vector: int
    status: int
    rows: list
    sizes: list
    dma: int
    hdma: int
    stops: int
    tasks: list
    low: bytes
    following: tuple


def idle(p, pc):
    require(pc in (fp.WAIT, fp.WAIT+3) and not p.byte(0x09CE), "Expected unposted wait")
    p.trace = []
    p.run(fp.WAIT, stop=(fp.WAIT+3,))
    if pc == fp.WAIT:
        p.run(fp.WAIT+3, stop=(fp.WAIT,))


def ordinary(p, phase, pc, offset, pad):
    status = p.p
    rows, after, queue, enabled, dma = service(p, phase, pc, offset, pad)
    p.run(pc, stop=(0x8108,))
    scan = Scan(p, phase, after+p.trace.elapsed, enabled)
    p.trace = task = Task(p, scan)
    p.run(0x8108, stop=(fp.WAIT,), limit=90000)
    require(p.pc == fp.WAIT and not task.dma, "Unexpected post boundary or task DMA")
    next_pc, end = scan.finish()
    return Display(phase, pc, status, rows+task.rows, [size for _, _, size in queue],
                   dma, scan.total, scan.index, task.commands, p.low(), (next_pc, end+94))


def replay(image, archive, last=LAST):
    """Predictions before any subsequent observations, starting in the saved opcode."""
    p, initial, offset = restore(image, rx.read_state(archive, "P02"))
    controls = inputs(archive)
    pc, low, displays = fp.WAIT, p.low(), []
    for i in range(1, last+1):
        if i > 1:
            idle(p, pc)
        display = ordinary(p, initial.at(i), pc, offset, controls[i-1])
        displays.append(display)
        pc, offset = display.following
    return low, displays


def prefix(path, end):
    """Require the next vector, so an incomplete last display cannot pass."""
    with path.open(encoding="ascii", newline="") as stream:
        reader = csv.DictReader(stream)
        require(reader.fieldnames == live.COLUMNS, "Unexpected columns")
        for row in reader:
            sample = {k: int(row[k]) for k in ("frame", "pc", "cycles", "v", "h", *boot.REGS, "stacked", "status")}
            if sample["frame"] > end:
                require(sample["frame"] == end+1 and sample["pc"] == fp.POST, "Missing next vector")
                yield sample
                return
            yield sample
    raise ValueError("Unterminated prefix")


def compare(displays, rows):
    for display in displays:
        i = display.phase.display
        for expected in display.rows:
            sample = next(rows, None)
            require(sample and sample["frame"] == i and display.phase.matches(sample), f"Field position at {i}")
            require(tuple(sample[k] for k in ("pc", "cycles", *boot.REGS)) == expected,
                    f"Different registers or time at {i} ${expected[0]:06X}")
            saved = (display.vector, display.status) if expected[0] == fp.POST else (-1, -1)
            require((sample["stacked"], sample["status"]) == saved, f"Changed return at {i}")
    after = next(rows, None)
    last = displays[-1]
    phase = last.phase.at(last.phase.display+1)
    require(after and phase.matches(after) and after["frame"] == phase.display and after["pc"] == fp.POST and
            last.following == (after["stacked"], after["cycles"]-phase.origin) and next(rows, None) is None,
            "Different following vector")


def describe(low, displays):
    sites = Counter()
    summary = []
    for d in displays:
        sites.update(f"{r[0]:06X}" for r in d.rows)
        visits = {row[0]: row[1]-d.phase.origin for row in d.rows}
        summary.append(dict(display=d.phase.display, stacked=f"{d.vector:06X}", vector=visits[fp.POST],
                            rti=visits[NMI[-1]], admission=visits[0x8108], player=visits.get(0x9C54),
                            cleared=visits[0x8131], dma=d.dma, sizes=d.sizes, hdma=d.hdma, stops=d.stops,
                            commands=d.tasks))
    next_pc, offset = displays[-1].following
    return dict(game="X3 USA", case="P02", last=len(displays), lowBytes=len(low)*(1+len(displays)),
                callbacks=sites.total(), sites=dict(sorted(sites.items())), next=[f"{next_pc:06X}", offset],
                fields=summary)


def evidence(pair, root):
    archive = root/scenes.FROST/"source.bk2"
    low, displays = replay(fp.asm.load_game("X3"), archive)
    scene = scenes.load_scene(root, scenes.FROST)
    require(low == scene.sample(0), "Initial low WRAM differs")
    for display in displays:
        i = display.phase.display
        require(display.low == scene.sample(i), f"Changed low WRAM at {i}")
    import linux_x3_frost_capture as capture
    for mode in live.MODES:
        compare(displays, prefix(pair/mode/"beam.csv", LAST))
    normal, paused = [capture.checkpoints(pair/mode, mode, scene, LAST) for mode in live.MODES]
    require(normal == paused, "Different movie states or images")
    return dict(describe(low, displays), checkpoints=len(normal[2]))


def verify(data):
    require((data["game"], data["case"], data["last"], data["lowBytes"], data["checkpoints"]) ==
            ("X3 USA", "P02", LAST, (LAST+1)*8192, 16), "Changed origin evidence")
    fields = data["fields"]
    require(len(fields) == LAST and data["next"] == ["008106", 126], "Unexpected range or successor")
    expected = dict(zip((f"{pc:06X}" for pc in SITES),
                        (18, 18, 18, 18, 18, 18, 18, 16, 0, 1, 1, 1, 8, 7, 6, 9, 9, 9, 9, 9, 9), strict=True))
    require(data["sites"] == {k: v for k, v in expected.items() if v} and
            data["callbacks"] == sum(expected.values()) == 220, "Different site totals")
    require([f["hdma"] for f in fields] == [6102, 6216, 6196]+[0]*15 and
            [f["stops"] for f in fields] == [226]*3+[0]*15, "Different line transfers")
    require(sum(f["dma"] for f in fields) == 87040 and
            [f["sizes"] for f in fields] == [[544]+[512]*(i in (4, 16)) for i in range(1, LAST+1)],
            "Different ordinary transfer schedule")
    require([f["vector"] for f in fields] ==
            [110, 108, 108, 110, 106, 110, 132, 126, 126, 120, 128, 118, 122, 126, 130, 132, 118, 122],
            "Different NMI phase")
    require([f["player"] for f in fields] == [None]*12+[93440, 94018, 95172, 97990, 93436, 94014],
            "Changed first player updates")
    require([c for f in fields for c in f["commands"]] ==
            [[3180, a, b] for a, b in ((14, 49), (11, 49), (2, 50), (6, 50), (15, 51),
                                       (1, 50), (17, 50), (6, 50), (15, 51))], "Different command waits")
    for i, f in enumerate(fields, 1):
        saved = "008103" if i in (1, 2, 3, 4, 5, 8, 10) else "008106"
        require(f["display"] == i and f["stacked"] == saved and
                f["vector"] < f["rti"] < f["admission"] < f["cleared"] and
                len(f["commands"]) == (2 if i == 3 else int(i == 4 or i >= 13)), "Changed task ordering")
    require(fields[2]["cleared"] == 139026, "Changed pause unwind")


def render(data):
    verify(data)
    table = []
    for f in data["fields"]:
        waits = ", ".join(f"{p}/{c}" for _, p, c in f["commands"]) or "—"
        table.append(f'| {f["display"]} | ${f["stacked"]} | {f["vector"]} | {f["dma"]:,} | {f["hdma"]:,} | '
                     f'{f["rti"]:,} | {f["admission"]:,} | {f["player"] or "—"} | {f["cleared"]:,} | {waits} |')
    return f"""# P02 · X3 USA · From the saved opcode to the first six player updates

The first player call is on display **13**, at V225 + 93,440 master clocks.
The saved scene begins inside the scheduler's branch. Channel 7 is still
enabled for three displays and the third runs two sprite commands before
the scheduler clears the pending post. Preserve this phase when testing
the [later hold at 734](p02-frost-clock.md).

The [CPU probe](../../../tools/parity/native_x3_frost_origin.py) reads the
pinned recording and X3 USA image. It predicts all 18 displays before
opening later observations. It checks **{data["callbacks"]} callbacks**
per playback for PC, time, beam position, A, X, Y, P, D, DB and S. It
also checks the stacked PC and P at entry, all **{data["lowBytes"]:,}**
low-WRAM bytes across observations 0–18 and the following vector.
Normal and individually advanced playback agree on the 16 selected
native images and memory domain checks at 0–14 and 18. This checks
repeatability of the original. Desktop rendering, the full movie and
equivalent engine execution are separate tests.

## Establish the first vector

The saved CPU has A=$0100, X=$FF, Y=$06, P=$36, D=$0000, DB=$06 and
S=$02FF. It is native, with 8-bit operands and Z set. At V225 H0 the
address register still names $00:8106 while PC already reads $00:8107.
The two returns in the BSNESv115+ thread page identify the trailing
part of a slow opcode read. This interpretation depends on the pinned
Linux 2.11 Waterbox module. See [CPU::read](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cpu/memory.cpp)
and [the substeps and DMA edges](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cpu/timing.cpp).

| LoROM file | SNES bus | Operation and consequence |
|---|---|---|
| $000103 | $00:8103 | `LDA $09CE` reads the pending post in 32 clocks. |
| $000106 | $00:8106 | `BEQ $8103` takes 22 clocks with Z set. Two of the four trailing fetch clocks have elapsed. |
| $040000 | $08:8000 → $7E:2000 | The [relocated NMI](../native-code/x3/x3-interrupts.md) saves the interrupted context and tests the post. |
| $040326 | $08:8326 → $7E:2326 | `MVN $00,$00` copies 80 bytes for the active descriptor, at 52 clocks per byte. |
| $00012E | $00:812E | Clear the consumed request. $00:8131 is the observation after that store. |
| $001C54 | $00:9C54 | The first player call follows the pause, task and stage gates. |

The serialized CPU and secondary clock counters uniquely select two
unsettled clocks. The first half of the read already cost four. The
branch needs 22 − 4 − 2 = 16 more, followed by 94 for native entry.
The first vector therefore sees +110 and $00:8103 on the stack. Moving
the save to the first half of the same read would predict +114. This
distinction matters when reusing the [X2 method](p01-moth-boot.md).

## Account for transfers before the next wait

The task's four saved near returns are checked on the live stack at
$013B, $0136, $0134 and $012E. They unwind on display 3 through
$00:CCDF, $00:CB2B, $00:C5DB and $00:998C. The recording supplies
1,261 earlier bytes in five spans of bank $7F. They restore the list
controls, seven descriptors, companion buffer, palette and seven small
slots. The high word at $7F:D000 and both relocated code regions are
independently rebuilt from the image and compared with the initial state.

Each of the first three ordinary services costs 12,054 CPU clocks plus
4,376 for a 544-byte DMA. The output writes $80 to $420C with mode 1,
destination $26 and direct source $00:0902. Use the latched registers.
Re-reading the owner at $08D1 after the third task would drop that
display's transfers.

Setup occurs on line 0 at H12 plus the eight-clock divider residue.
The visible requests occur on lines 0–224 at H1104. Their non-repeat
lengths are 24, 64, 16, 88, 32 and 17. Only the first line of the last
run is visible. Charge 16 for setup and 16 per line, plus 16 on the
first line of each run. Allow one CPU cycle before the halt. Align
to the next eight-clock edge, then resume on the next boundary of the
interrupted six- or eight-clock cycle. Both alignments charge a full
period on equality. See [channel behavior](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cpu/dma.cpp).

The 678 stalls cost 18,514 clocks. The first 6,102 equal 113 whole
idle loops, so omitting them leaves the second vector unchanged.
Omitting 6,216 on display 2 predicts $00:8106 at +134 on display 3,
where the actual vector stacks $00:8103 at +108. This adjacent check
distinguishes the models. Ordinary DMA costs 87,040 clocks
across 20 starts and 10,816 bytes. Both commands on display 3 take
3,180 device ticks. Apply line stalls during the polling instructions
as well. The page and command counts below include successful reads.

## Checkpoints for the engine

NMI, RTI, admission ($00:8108), player and cleared are elapsed master
clocks from the same display's V225 H0, including refresh. DMA and
HDMA are durations. A dash means the site was absent.

| Display | Stacked PC | NMI | DMA | HDMA | RTI | Admission | Player | Cleared | Page/command |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---|
{chr(10).join(table)}

The next NMI enters with $00:8106 and +126. A blocked service or
a sprite-list interruption needs a separate return path. This prefix
alone cannot establish what interrupts the later task.

## Repeat the measurement

Use Python 3.14. Run `python -B tools/parity/native_x3_frost_origin.py`
to check the [public receipt](p02-frost-origin.json). For private
reproduction, set `XSHARP_TEST_ROM_X3` to the pinned X3 USA image.
Use `linux_x3_frost_capture.py` with `--pair PAIR --emulator EXE
--movie BK2 --image ROM --firmware CX4` and run once per `--mode`,
`normal` and `paused-a`. The [collector](../../../tools/parity/linux_x3_frost_capture.py)
uses muted Xvfb sessions and the recorded core. Keep the new pair
outside Git. Run the first command with `--pair PAIR --reference-dir
ROOT` where ROOT holds the private Frost Shield folder from
`linux_wram_reference.py`. Add `--write` to regenerate both files.
The [tests](../../../tools/parity/test_x3_frost_origin.py) use
`XSHARP_TEST_X3_FROST_PAIR` and `XSHARP_TEST_X3_CAPTURES` for these
folders. No frame, controller stream or save data enters this report.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--pair", type=Path)
    parser.add_argument("--reference-dir", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.pair or args.reference_dir or args.write:
        require(args.pair and args.reference_dir, "Both private roots are needed")
        data = evidence(args.pair, args.reference_dir)
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    page = render(data)
    for suffix, text in ((".json", json.dumps(data, indent=2)+"\n"), (".md", page)):
        path = DEST.with_suffix(suffix)
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == text, f"Stale {path.name}")
    print("Checked the saved X3 scheduler through the first six player calls.")


if __name__ == "__main__":
    main()
