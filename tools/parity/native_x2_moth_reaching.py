"""P04. Predict the X2 USA Moth approach to the capsule from the archive and input log."""

import argparse
from collections import Counter
from copy import copy
import json
from pathlib import Path

from linux_movie_audit import require
import native_x2_moth_gameplay as game
import native_x2_moth_slope as slope
import native_x3_frost_origin as frost
from native_x3_poll_clock import RETRY, USABLE, elapsed_ticks, overrun, reads

cx, moth = game.cx, game.moth
DEST = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/p04-moth-reaching"
LAST = 967
MOVES = (0x02E54B, 0x02E5F5, 0x02E6CF, 0x7E2326)
HISTORY = (cx.LIST, cx.FIRST)


def timing(phase, offset, ticks):
    """An interrupted command setup can resume before V240, including on the short line."""
    require(type(offset) is int and offset >= 0 and not offset % 2 and ticks > 0, "Invalid command")
    if offset+4*phase.odd >= 16*USABLE:
        return slope.timing(phase, offset, ticks)
    at = offset+396
    passed = int(phase.odd and at >= 16*USABLE-4)
    line, page = divmod(at+4*passed, USABLE)
    short = 4*int(phase.odd and line == 15)
    samples = reads(USABLE-short-page)
    trigger = page+126+(samples-1)*RETRY-(USABLE-short)
    require(90 <= trigger <= 166 and not trigger % 2, "Unexpected page selection")
    boundary = phase.origin+1364*(line+1)-4*int(phase.odd and line >= 15)
    start = boundary+overrun(126-trigger)
    for n in range(1, 32):
        missing = 4*int(phase.odd and line < 15 <= line+n)
        distance = USABLE*n-missing-trigger
        debit = 1364*n-missing+overrun(distance)-overrun(126-trigger)
        if elapsed_ticks(start, start+debit) > ticks:
            return cx.Cost(page, trigger, samples, reads(distance), n, debit)
    raise ValueError("Command exceeded the reviewed window")


def crossing(pc, elapsed, into):
    """Remainder of the CPU step at H0 in the two slow status loops."""
    require(0 < into <= elapsed and into % 2 == 0, "Outside the line crossing")
    if pc in (0x7E26BE, 0x7E26CB) and elapsed == 22 and into > 16:
        return 22-into
    require((pc, elapsed) in (
        (0x7E26B8, 40), (0x7E26BC, 16), (0x7E26BE, 22),
        (0x7E26C5, 40), (0x7E26C9, 16), (0x7E26CB, 22),
    ), "Unexpected CX4 poll crossing")
    return (-into) % 4


class Status:
    """Time both $7F5E polling loops while HDMA competes with the CPU."""

    def __init__(self, scan):
        line, self.page = divmod(scan.at + 4*scan.phase.odd, USABLE)
        # A resumed command can precede the first HDMA request. A short
        # line either lies behind it or is absent on the current field.
        require(0 <= line < 262 and (line >= 16 or not scan.phase.odd), "Unexpected status-loop phase")
        self.ready = scan.at+USABLE-self.page
        self.phase = scan.phase
        self.reads = self.lines = 0
        self.page_start = self.debit = None

    def step(self, p, scan, pc, before, cpu):
        # Every active line request precedes H0 by more than the longest halt.
        # Reads step in four-clock halves. A taken branch ends in a six-clock idle.
        if before < self.ready <= scan.at:
            require(scan.at-before == cpu, "HDMA halted a status loop across H0")
            extra = crossing(pc, cpu, self.ready-before)
            delivery = cx.stamp(self.phase, self.ready)+extra
            if self.page_start is None:
                self.page_start = delivery
            else:
                self.lines += 1
                if elapsed_ticks(self.page_start, delivery) > self.ticks:
                    self.debit = delivery-self.page_start
                else:
                    self.ready += USABLE
        if pc == 0x7E26C1:
            require(self.page_start is not None and self.reads, "Missing page selection")
            self.trigger = scan.at-self.ready
            self.parts, self.ticks = game.command_cost(p)
            self.ready += USABLE
            self.npage, self.reads = self.reads, 0
        if pc in (0x7E26B8, 0x7E26C5):
            p.put(0x7F5E, 64 * int(scan.at-4 < self.ready))
            self.reads += 1

    def cost(self):
        require(self.debit and self.reads and self.lines < 32, "Missing command retirement")
        return cx.Cost(self.page, self.trigger, self.npage, self.reads, self.lines, self.debit)


def indirect_y(op, n, direct):
    """(d),Y idles for an unaligned D before fetching the pointer, then for indexing."""
    require(moth.asm.OPCODES[op.raw[0]][1] == "iy", "Expected indirect indexed addressing")
    data = (8,)*(op.m//8)
    address = (8, 8)+(6,)*int(bool(direct & 255))+(8, 8)
    index = n-sum(address+data)
    require(index in (0, 6), "Unexpected indirect indexed timing")
    return address+(6,)*(index//6)+data


class WindowScan(frost.Scan):
    """Use the common window requests, preserving both sides of a (d),Y pointer fetch."""

    def __init__(self, p, phase, start, enabled):
        super().__init__(p, phase, start, enabled)
        self.p = p

    def advance(self, op, n):
        if self.index == len(self.requests) or self.at+n <= self.requests[self.index][0]:
            self.at += n
            return
        if moth.asm.OPCODES[op.raw[0]][1] != "iy":
            return super().advance(op, n)
        steps = indirect_y(op, n, self.p.d)
        old = self.at
        when, cost = self.requests[self.index]
        for step in steps:
            self.pay(step)
            self.at += step
        self.p.indirect.append([self.phase.display, op.bus, self.p.d, old, when-old, cost, self.at-old-n])


class ReachingTrace(slope.SlopeTrace):
    moves = MOVES

    @staticmethod
    def final_cycle(op, mode, cycles):
        if (op, mode, cycles) in (("TAY", "i", 14), ("LSR", "a", 14), ("ASL", "a", 14)):
            return 6, True
        if (op, mode, cycles) in (("INC", "d", 38), ("ADC", "m", 24), ("CMP", "m", 24),
                                  ("LDX", "wy", 46), ("AND", "m", 24), ("PLX", "i", 36)):
            return 8, False
        return game.sampling(op, mode, cycles)

    def append(self, pc):
        p, old = self.p, self.elapsed
        if pc in p.extra_sites:
            self.visits.append(game.ready.state(p, pc, old))
        if pc in self.moves:
            op = p.executed[pc, p.p & (game.M | game.X)]
            require(op.mnemonic == "MVN", "Unexpected transfer")
            list.append(self, pc)
            self.start.setdefault(pc, old)
            self.elapsed += 52
            p.moves[pc] += 1
            require(self.edge is None or self.elapsed < self.edge, "Split block move")
        elif pc == 0x8156 and p.byte(0xA0) == 0x30:
            require(not p.calls and 0x30 in p.saved, "Missing task three")
            p.calls.extend(p.saved.pop(0x30))
            p.worker.append([p.display, p.s, p.word(p.s+1)+1])
            game.Trace.append(self, pc)
        else:
            super().append(pc)
        scan = p.scan
        if scan is None:
            return
        before, cpu = scan.at, self.elapsed-old
        scan.advance(p.executed[pc, p.p & (game.M | game.X)], cpu)
        self.elapsed = old+scan.at-before
        if pc == 0x7E26B4:
            p.status = Status(scan)
        elif 0x7E26B8 <= pc <= 0x7E26CB:
            p.status.step(p, scan, pc, before, cpu)


class Reaching(slope.Slope):
    scan_type = WindowScan
    dma_sites = {**game.Game.dma_sites, 0x7E21F5: "wide", 0x7E22BF: "pair"}

    def __init__(self, image, low, high, registers):
        super().__init__(image, low, high, registers)
        self.extra_sites = frozenset()
        self.moves = Counter()
        self.indirect = []
        self.worker, self.windows, self.carries = [], [], []
        self.old_table, self.old_count = {}, 0
        self.scan = self.status = None
        self.trace = ReachingTrace(self, None)

    def transfers(self, phase, offset):
        ports = {a & 65535: v for a, v in self.writes if 0x064200 <= a < 0x064380}
        self.enabled = ports.get(0x420C, 0)
        if self.enabled:
            require(self.enabled == 192 and frost.window.source(ports) == self.word(0x8DB),
                    "Unexpected HDMA channel or list")
        return super().transfers(phase, offset)

    def service(self, pc, phase, offset, pad):
        self.display = phase.display
        require(self.scan is None, "Previous window unfinished")
        result = super().service(pc, phase, offset, pad)
        if self.enabled:
            self.scan = self.scan_type(self, phase, result[1], self.enabled)
            require(self.scan.at < self.scan.requests[0][0], "HDMA already active at task admission")
        return result

    def execute(self, phase, start, target):
        if self.scan is not None:
            return self.window(phase, start, target)
        result = super().execute(phase, start, target)
        tr = self.trace
        if target == cx.RETURN and tr.accepted and result[3] is None:
            # Save instruction offsets relative to the interruption. The resumed
            # task excludes the handler from the meter and packing intervals.
            table = {**self.old_table, **tr.start}
            self.old_table = {pc: table[pc]-tr.elapsed for pc in HISTORY if pc in table}
            self.old_count += tr.count(0xD42A)
        return result

    def command(self, phase, start):
        tr = self.trace
        count = self.byte(0x6620)
        queued = sum(self.byte(0xE8+i) for i in range(6))
        fixed = sum(bool(self.byte(a) and self.byte(a+14)) for a in slope.FIXED)
        visible = bool(self.byte(0x09E6))
        raw = {**self.old_table, **tr.start}
        meters, first, entry = (raw[a] for a in (*HISTORY, cx.ENTRY))
        added = tr.count(0xD42A)
        require(count == self.old_count+added == fixed+visible+queued, "Unexpected submission count")
        if self.old_table:
            self.carries.append([phase.display, self.old_count, added, count])
        self.old_table, self.old_count = {}, 0
        if self.scan is None:
            require(tr.elapsed-entry == 708, "Unexpected zero-retry command")
            parts, ticks = game.command_cost(self)
            cost = timing(phase, start+entry, ticks)
        else:
            parts, ticks, cost = self.status.parts, self.status.ticks, self.status.cost()
            require(tr.count(0x7E26B8) == cost.page_reads and tr.count(0x7E26C5) == cost.command_reads,
                    "Unexpected number of actual status reads")
        return game.Command(phase.display, count, parts, ticks, first-meters, entry-first, start+entry, cost)

    def window(self, phase, start, target):
        """Advance the two task segments and the entire idle loop with HDMA enabled."""
        scan, tr = self.scan, self.trace
        require(scan.at == start and tr.edge is None, "Misaligned window task")
        self.run(self.pc, stop=(target,), limit=90000)
        require(self.pc == target and not tr.dma and start+tr.elapsed == scan.at and
                scan.at < game.hold.WINDOW-4*phase.odd, "Unexpected window task stop")
        visits = [(pc, start+t, *regs) for pc, t, *regs in tr.visits]
        if target == cx.RETURN:
            return visits, scan.at, game.ready.IDLE, self.command(phase, start)
        require(target == game.ready.IDLE and not self.byte(0x09CE), "Window skipped idle")
        end, tail = scan.at, scan.total
        pc, offset = self.finish(phase, scan, visits)
        # The X3 polling loop is three bytes later in bank zero. Its taken
        # LDA/BEQ pair costs the same 54 clocks. Check the X2 loop directly.
        now = end+scan.total-tail
        require((pc-3, offset+94) == game.ready.interrupt(now-game.hold.WINDOW+4*phase.odd),
                "Window idle loop lost CPU phase")
        self.windows.append([phase.display, scan.index, scan.total, tail])
        self.scan = self.status = None
        return visits, now, None, None

    def finish(self, phase, scan, visits):
        return scan.finish()


# For the first case in the paired clock, the comparison spans half-open
# intervals [start,end) within the actor, game state and foreground regions.
BOUNDARIES = (0x09D0, 0x09D8, 0x0A98, 0x0D18, 0x10D8, 0x1518, 0x1818, 0x1D18, 0x1E5D, 0x1E62)
ANCHORS = (1, 103, 104, 105, 106, 114, 115, 116, 281, 282, 283, 284, 285, 448, 449, 497,
           586, 636, 637, 808, 846, 847, LAST)


def changes(left, right):
    require(len(left) == len(right) == slope.LOW, "Expected a pair of low-WRAM states")
    return [sum(left[a] != right[a] for a in range(start, end))
            for start, end in zip(BOUNDARIES, BOUNDARIES[1:])]


def anchor(i, frame, pc, delay, cpu, dma):
    player = [slope.word(frame, a)*256+frame[a-1] for a in (0x09DD, 0x09E0)]
    camera = [slope.word(frame, a) for a in (0x1E5D, 0x1E60)]
    return [i, pc, delay, cpu, dma, frame[0x09CB], frame[0x09CE], slope.word(frame, 0x09D6),
            *player, *camera, frame[0x09EB], frame[0x0A2F], frame[0x0A32]]


def group_worker(rows):
    groups = []
    for i, sp, pc in rows:
        if groups and i == groups[-1][1]+1 and groups[-1][2:] == [sp, pc]:
            groups[-1][1] = i
        else:
            groups.append([i, i, sp, pc])
    return groups


def record(p, initial, rows, memory, *, last=LAST, checkpoints=ANCHORS,
           selected=(497, 498, 586, 635, 636, 637, 807, 808)):
    """Check independent observations only after the scheduler has crossed the final field."""
    require(len(memory) == last+1 and len(rows) == last and initial == memory[0], "Incomplete recording")
    sites, counts, kinds, transfers, sizes, total = (Counter() for _ in range(6))
    holds, partial, masked, early, anchors, edges = [], [], [], [], [], []
    window = {row[0]: row for row in p.windows}
    pre_vector = []
    old = initial
    for i, r in enumerate(rows, 1):
        require(r.phase.display == i and r.low == memory[i], f"Low WRAM mismatch on display {i}")
        callbacks = [v for v in r.schedule if v[0] in moth.SITES]
        vector, = [v for v in callbacks if v[0] == moth.VECTOR]
        delay = game.elapsed(r.phase, vector[1])
        pre_vector.extend([i, pc, clock-r.phase.origin] for pc, clock, *_ in callbacks if clock < vector[1])
        sites.update(f"{pc:06X}" for pc, *_ in callbacks)
        calls = sum(pc == 0xCEA4 for pc, *_ in callbacks)
        require(calls <= 1 and (r.low[0x09CB]-old[0x09CB]) % 256 == calls, "Player and logic disagree")
        if not calls:
            holds.append(i)
            delta = changes(old, r.low)
            if any(delta):
                partial.append([i, *delta])
        require((r.kind == "blocked") == bool(old[0x09CE]) == (not r.strobes), "Wrong transfer gate")
        if r.edge:
            after = rows[i]
            require(after.kind != "poll" and r.edge[2] >= 6 and
                    r.end-game.hold.WINDOW+4*r.phase.odd == r.edge[-1], "Lost interrupt")
            edges.append([i, *r.edge, after.pc])
        if i in checkpoints:
            anchors.append(anchor(i, r.low, r.pc, delay, r.service, r.dma))
        kinds[r.kind] += 1
        total["nmi"] += r.service
        total["dma"] += r.dma
        for key, size, _ in r.strobes:
            transfers[key] += 1
            sizes[key] += size
        c = r.command
        if c:
            counts[c.count] += 1
            total["components"] += c.parts
            total["ticks"] += c.ticks
            total["reads"] += c.cost.page_reads+c.cost.command_reads
            if r.edge and r.edge[0] == 0x7E26D4:
                masked.append([i, c.count, c.parts, c.ticks, c.entry, c.cost.extra, r.edge[-1]])
            if c.entry+4*r.phase.odd < 16*USABLE:
                early.append([i, c.entry, c.ticks, c.cost.lines, c.cost.debit])
        old = r.low
    require(not p.old_table and not p.old_count and not p.scan and not rows[-1].edge, "Unfinished final task")
    return dict(origin=rows[0].phase.origin, lowBytes=len(memory)*slope.LOW, kinds=dict(kinds),
                sites=dict(sites), preVector=pre_vector, holds=holds, partial=partial, masked=masked, early=early,
                anchors=anchors, edges=edges, commands=[list(pair) for pair in sorted(counts.items())],
                transfers={k: [n, sizes[k]] for k, n in transfers.items()}, total=dict(total),
                moves={f"{pc:06X}": n for pc, n in p.moves.items()}, splits=p.splits, carries=p.carries,
                worker=group_worker(p.worker), indirect=p.indirect,
                window=dict(first=min(window), last=max(window), displays=len(window),
                            halts=sum(v[1] for v in window.values()), clocks=sum(v[2] for v in window.values()),
                            active=sum(v[3] for v in window.values()),
                            selected=[window[i] for i in selected]))


def adjacent_idles(p, before, pad):
    """Counterfactual one-field fork. Keep CPU time and addresses, move just the index idle."""
    class Adjacent(WindowScan):
        def advance(self, op, n):
            if op.bus != 0x08C9DF or self.index == len(self.requests) or self.at+n <= self.requests[self.index][0]:
                return super().advance(op, n)
            require(indirect_y(op, n, self.p.d) == (8, 8, 6, 8, 8, 6, 8, 8), "Different (d),Y control")
            for step in (8, 8, 6, 6, 8, 8, 8, 8):
                self.pay(step)
                self.at += step

    require(before.phase.display == 635 and not before.edge and p.pc == game.ready.IDLE and not p.calls,
            "Control requires an idle predecessor")
    trial = copy(p)
    for k, v in vars(p).items():
        if isinstance(v, (list, dict)) and k not in ("trace", "_instructions"):
            setattr(trial, k, copy(v))
    trial.trace = ReachingTrace(trial, None)
    trial.scan_type = Adjacent
    phase = before.phase
    pc, offset = game.ready.interrupt(before.end-game.hold.WINDOW+4*phase.odd)
    row, = game.advance(trial, phase.at(636), pc, offset, (pad,))
    return row


def order_control(actual, alternate):
    def describe(r):
        pc, delay = game.ready.interrupt(r.end-game.hold.WINDOW+4*r.phase.odd)
        c = r.command
        return [c.entry, c.cost.page_reads, c.cost.command_reads, r.end, pc, delay]
    require(actual.low == alternate.low and actual.command.ticks == alternate.command.ticks,
            "Changing the order alone changed the data path")
    return [describe(r) for r in (actual, alternate)]


def evidence(image, root, pair=None):
    task = Reaching
    if pair is not None:
        import linux_x2_moth_reaching as live
        import native_x2_moth_reaching_sites as sites
        task = sites.instrumented(live.SITES, live.EXTRA)
    p, phase, pc, offset, controls = slope.begin(image, root, slope.REACH, task=task)
    initial = game.low_wram(p)
    rows = []
    for row in game.advance(p, phase, pc, offset, controls):
        rows.append(row)
        if row.phase.display == 635:
            alternate = adjacent_idles(p, row, controls[635])
    data = record(p, initial, rows, slope.frames(root, slope.references()[slope.REACH]))
    data["orderControl"] = order_control(rows[635], alternate)
    if pair is not None:
        sites.compare(rows, pair)
    return data


def verify(data):
    """Public consistency checks at first divergences, split commands and transfer boundaries."""
    require(data["origin"] == 2513304612 and data["lowBytes"] == 7929856 and
            data["kinds"] == {"poll": 824, "retained": 104, "blocked": 39}, "Changed playback totals")
    sites = data["sites"]
    require(sites["7E2000"] == sites["7E2042"] == LAST and sum(sites.values()) == 28267 and
            all(sites[pc] == 927 for pc in ("008105", "00CEA4", "00CEA8", "00CF49", "00D25A",
                                           "00D36D", "7E2680", "00D2AA", "00812B")), "Changed callbacks")
    expected = [105, 115, *range(282, 317, 2), *range(331, 358, 2), *range(360, 376, 3)]
    require(data["holds"] == expected and len(expected)+sites["00CEA4"] == LAST, "Different holds")
    require([(i, sum(changes)) for i, *changes in data["partial"]] == [
        (284, 176), (286, 109), (288, 102), (290, 126), (292, 229), (294, 30),
        (296, 9), (298, 8), (300, 264), (308, 131),
    ] and data["partial"][0][1:] == [2, 2, 4, 0, 0, 0, 167, 0, 1], "Changed actor continuation")
    anchors = {row[0]: row[1:] for row in data["anchors"]}
    require(tuple(anchors) == ANCHORS and anchors[1][:2] == [0x8103, 114] and
            anchors[105] == [0xD2AA, 4232, 2380, 0, 32, 0, 24352, 211573, 221495, 698, 737, 2, 183, 2] and
            anchors[284] == [0x08D875, 124, 5218, 0, 208, 0, 9024, 353769, 224784, 1253, 760, 3, 200, 0],
            "Unexpected first holds")
    for i in (105, 115, 282):
        require(anchors[i-1][4] == anchors[i][4] and anchors[i-1][6:] == anchors[i][6:],
                "Early hold changed the controlled fields")
    require(anchors[115][0] == 0xB2E1 and anchors[115][3] == 5456 and
            anchors[283][9] == 1250 and anchors[284][9] == 1253, "Wrong decoder or camera tail")
    edges = {i: fields for i, *fields in data["edges"]}
    require(len(edges) == len(data["edges"]) == 143 and
            edges[104] == [0x7E26D4, 4094, 4130, 4138, 0xD2AA] and
            edges[114] == [0xB2DF, -8, 22, 30, 0xB2E1] and
            edges[281] == [0xD397, -18, 12, 20, 0xD399] and
            edges[283] == [0x08D870, 8, 24, 30, 0x08D875] and
            edges[374] == [0x817C, 6, 22, 28, 0x817E] and data["preVector"] == [[375, 0x817C, 6]],
            "Unexpected preemption")
    for _, begin, test, end, _ in edges.values():
        require(begin < test and test >= 6 and end-test in (6, 8), "Invalid interrupt cycle")
    require(data["masked"] == [
        [104, 8, 64, 8603, 340486, 9828, 4138], [342, 25, 67, 10041, 343516, 10764, 8104],
        [350, 26, 70, 10197, 346622, 12948, 13394], [368, 15, 39, 6342, 346184, 6786, 6794],
        [371, 14, 32, 5611, 339052, 7332, 204],
    ], "Different masked commands")
    phase = moth.vblank_phase(1, data["origin"])
    for i, _, _, ticks, offset, extra, end in data["masked"]:
        ph = phase.at(i)
        cost = timing(ph, offset, ticks)
        require(cost.extra == extra and offset+cost.intrinsic == game.hold.WINDOW-4*ph.odd+end and
                edges[i] == [*game.masked_rtl(end, 0), cx.RETURN], "Invalid mask duration")
    require([row[0] for row in data["early"]] == [310, 312, 314, 337, 347, 357, 360, 363, 366],
            "Unexpected early commands")
    for i, offset, ticks, lines, debit in data["early"]:
        cost = timing(phase.at(i), offset, ticks)
        require((cost.lines, cost.debit) == (lines, debit), "Short-line debit")
    require(data["splits"] == [[0xB2CD, 0x02BE, -4, 4]] and
            data["worker"][0] == [586, 586, 0x01FD, 0xE6C5] and
            sum(b-a+1 for a, b, _, _ in data["worker"]) == 104, "Unexpected stack or worker")
    require(data["moves"] == {"02E54B": 32, "02E5F5": 14, "02E6CF": 32, "7E2326": 24960},
            "Different block moves")
    require(len(data["carries"]) == 22 and data["carries"][0] == [282, 2, 10, 12] and
            all(a+b == c and i in expected for i, a, b, c in data["carries"]), "Lost packing work")
    require(sum(v for _, v in data["commands"]) == 927 and
            sum(n*v for n, v in data["commands"]) == 7496 and
            data["total"] == {"components": 48369, "ticks": 6792400, "reads": 106409,
                              "nmi": 9718024, "dma": 6561766},
            "Different command work")
    require(sum(pair[0] for pair in data["transfers"].values()) == 2483 and
            sum(pair[1] for pair in data["transfers"].values()) == 812310, "Different DMA")
    window = data["window"]
    require([window[k] for k in ("first", "last", "displays")] == [497, 808, 312] and
            (window["clocks"], window["active"], window["halts"]) == (2310042, 837830, 69912) and
            [636, 225, 7466, 2972] in window["selected"], "Missing window work")
    require([636, 0x08C9DF, 0x0D18, 76504, 24, 24, 30] in data["indirect"],
            "Missing indirect indexed crossing")
    require(data["orderControl"] == [
        [151778, 2, 98, 167618, 0x8100, 108], [151814, 1, 99, 167610, 0x8103, 132],
    ], "Wrong indexed-idle control")


def render(data):
    verify(data)
    total, window = data["total"], data["window"]
    anchors = {v[0]: v for v in data["anchors"]}
    masks = "\n".join("| " + " | ".join(str(k) for k in row) + " |" for row in data["masked"])
    selected = "\n".join(f"| {i} | {a[5]} | {a[8]}, {a[9]} | {a[10]}, {a[11]} | "
                         f"${a[7]:04X} | {a[12]} | {a[13]}, {a[14]} |"
                         for i, a in anchors.items() if i in (103, 104, 105, 106, 114, 115, 116, 283, 284))
    return f"""# P04 • X2 Moth, reaching the capsule

On input **105** the CPU finishes the preceding sprite command.
It services the interrupt after restoring NMITIMEN and resumes
at $00:D2AA. X gets no new player visit. The first repeated
counter with unfinished actor work comes later, at **284**.
The remaining task then moves the camera three pixels while
X stays in place.

The [CPU model](../../../tools/parity/native_x2_moth_reaching.py)
runs from the archived start of *Moth Stage (reaching the
capsule)* and all 967 P1 inputs. It checks **{data["lowBytes"]:,}
bytes** across the 968 low-WRAM samples, including the initial
state. The [receipt](p04-moth-reaching.json) separates the 824
ordinary polls, 104 returns to interrupted tasks with an empty
post and 39 with an outstanding post. All 927 visits to $00:CEA4
agree with the measured increments of $09CB. None of the 40
repeats starts a player visit.

## First differences in XSharp

The movie review at `999a448e` first differs on camera, charge
clock, charge palette timer, image timer, logic counter, position
and RNG at 105. These fields all stay fixed on that input. Player
coordinates below use 1/256 pixel and camera coordinates use
integer pixels. Display numbers include sample zero at startup.

| Sample | $09CB | X, Y | Camera | RNG | Image timer | Charge, palette |
|---|---:|---|---|---|---:|---|
{selected}

The later paired clock in that revision accepts the prefix through
283 with holds at 105, 115 and 282. Its
`OnlyAnExplicitPrefixCanStopBeforeAnIncompleteActorUpdate` test
also confirms rejection at 284. This agrees with the first actor
continuation below. The old whole-scene comparison and the
prefix clock exercise different paths. The
[first missing controller fields at 449](p04-moth-wait.md)
need the capsule wait action as well.

## Establish the first vector

[Burner 797](p01-moth-slope.md) and reaching 0 share the full low
sample. The model reads the reaching save directly. Its V225 H0
counter is {data["origin"]:,} on an even field. PC $00:8102 and
MAR $00:8101 place the CPU in the first operand read of
`LDA $09CE`. A=$0100, X=$FF, Y=0, P=$36, D=0, DB=$06 and S=$02FF.
The two saved Linux 2.11 Waterbox return addresses at offsets
+$ED8 and +$F28 select the first half of that slow read. The
device divider confirms the phase with no outstanding advance.
Eight clocks for the opcode and four for the operand leave
20 clocks in the instruction. The first vector arrives 114 clocks
after H0 and stacks $00:8103.

Restore the event links, active load set $0C, other bookkeeping
and acknowledgment from the archive. Rebuild both map layers.
Check the bindings and relocated code against the saved copies.
Only after the final task does the test read the independent
low-WRAM samples. Neither the later PCs nor the hold indices
supply the timing calculation.

## Finish a masked command before vectoring

All CPU offsets below exclude 40 refresh clocks per line. At 104
the handler resumes the decoder at $00:B30B. The player runs
once. The [resident command](p01-moth-cx4.md) at $7E:2680
has ten page-selection reads and 118 command reads. The extra
126 retries at 78 clocks each place the return past V225.
The wrapper masks NMI at $7E:26A4, then restores $4200 at
$7E:26D1. Its masked interval leaves low WRAM intact.
$7E:26D4 starts 4,094 clocks into the next field, samples
at +4,130 and completes the RTL at +4,138. Native entry adds
94 clocks. The vector is at +4,232 usable clocks or +4,352
including refresh.

| Issuing input | Submissions | Parts | CX4 ticks | Entry | Retry clocks | RTL after H0 |
|---|---:|---:|---:|---:|---:|---:|
{masks}

At 105 the pending post blocks all channel-zero transfers.
At 115 the interrupted decoder instead resumes at $00:B2E1
after three transfers. It reaches $00:8125 without starting a
player pass. The two stationary observations require independent
tests for the post and the task's remaining work.

## Split tasks and the camera

* At 281, `INC` at $00:D397 is interrupted after two submissions.
  Resume at $00:D399, retain those two and add ten at 282.
  The [receipt](p04-moth-reaching.json) gives the two counts for
  all {len(data["carries"])} split lists. Their meter and packing
  intervals exclude the interrupt handler.
* At 283, the player and the foreground camera reach different
  points of the same pass. The branch at $08:D870 begins at +8,
  samples at +24 and ends at +30. The vector at +124 retains
  D=$0F58 for [actor $64](../native-code/x2/x2-actor-64.md).
  Return at $08:D875 with byte A and word indexes. The rest of
  the pass reaches $00:CF49 at 284. The same logic count spans
  176 changed bytes at $09D0..1E61. These include two RNG bytes,
  $0A01..02, four fixed-slot bytes, 167 effect bytes and $1E5D.
* The ten repeats with actor work are 284 through 300 on even
  inputs, plus 308. A rule that merely skips all work when the
  logic count repeats loses the tail on each of these inputs.
* Nine resumed commands enter before the end of V240. At 310 the
  page poll itself meets the short line. At 312 and 360 it falls
  during the busy command. The latter two debits are 12,272 and
  9,544 clocks. Shorten only the affected interval.
* At 373 a word PHY at $00:B2CD puts the high byte at $02BE four
  clocks before H0 and the low byte four clocks after H0. At 375
  another instruction, $00:817C, begins at +6 before the vector.
  The return PC for that interrupt is $00:817E.

## Window and transfer timing

Channels 7 and 6 become active at 497. The NMI selects the active
lists before the next task stages the following pair. Reuse the
[two-channel window requests](p04-catfish-climb.md) for
{window["displays"]} inputs through 808. The
{window["halts"]:,} HDMA halts cost {window["clocks"]:,} clocks,
including {window["active"]:,} before idle. Advance the CX4
status reads individually in these fields. At each line boundary
allow for the remainder of a four-clock read half or a six-clock
taken-branch idle before testing elapsed device ticks.

At 636, $08:C9DF reads through `(d),Y` with D=$0D18 and
16-bit A and indexes. The eight CPU steps cost
8, 8, 6, 8, 8, 6, 8 and 8 clocks. The unaligned direct page
adds the first idle before the two pointer reads. Indexing adds
the second idle after them. An HDMA request arrives 24 clocks
after the instruction begins, at usable offset 76,528. Putting
both idles first preserves the 60-clock CPU sum but changes this
halt from 30 to 32 clocks. In a separate timing control that
order moves command entry from 151,778 to 151,814, gives one
page read instead of two and changes the stacked PC at 637
from $00:8100 to $00:8103.

The [Linux callbacks](../../../tools/parity/linux_x2_moth_reaching.py)
place the load at V20 H270, absolute clock 2,740,310,848,
with D=$0D18 and P=$04. At 637 the $7E:2000 vector arrives
at clock 2,740,589,496 with $00:8100 stacked. The callback
times provide an independent check on the order of the idles.

Task three first restores S=$01FD and returns to $00:E6C5 at
586. The NMI and foreground block moves each take 52 clocks
per byte. Across the route, 2,483 DMA requests account for
812,310 bytes. The 927 commands use 7,496 submissions,
{total["components"]:,} component visits and {total["ticks"]:,}
CX4 ticks. The receipt stores counts, addresses and state
comparisons. It contains no transfer payloads.

## Reproduce

Run `python -m unittest test_x2_moth_reaching` in `tools/parity`.
Set `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_SCENE_DIR` to repeat
the private playback. For the optional [callback comparison](../../../tools/parity/native_x2_moth_reaching_sites.py),
also set `XSHARP_TEST_X2_REACH_PAIR` to the directory holding
the normal and paused-a logs. Each mode supplies 288,844
callbacks at 267 distinct sites, including the two expanded
status loops and the detailed scheduler wait on inputs 630–647.
Compare each PC, timestamp, beam position and CPU register
set. Check the interrupted PC and status, handler post and
pad at RTI. Compare each transfer by kind, length and clock.
The core replay uses the pinned game, save and input log.
Rendered output, desktop frame timing and a continuous managed
replay beyond the incomplete actor boundary remain separate.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--private", type=Path, help="Root of the verified scene recordings")
    parser.add_argument("--pair", type=Path, help="Optional pair of Linux callback streams")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.pair and not args.private:
        parser.error("--pair also needs --private")
    receipt, report = DEST.with_suffix(".json"), DEST.with_suffix(".md")
    data = evidence(moth.asm.load_game("X2"), args.private, args.pair) if args.private else json.loads(receipt.read_bytes())
    page = render(data)
    if args.write:
        if args.private:
            receipt.write_text(json.dumps(data, indent=2, sort_keys=True)+"\n", encoding="utf-8")
        report.write_text(page, encoding="utf-8")
    else:
        require(json.loads(receipt.read_bytes()) == data, "Different CPU evidence")
        require(report.read_text(encoding="utf-8") == page, "Stale report")
    print(f"Checked {data['lowBytes']:,} low-WRAM bytes in the X2 reaching receipt")


if __name__ == "__main__":
    main()
