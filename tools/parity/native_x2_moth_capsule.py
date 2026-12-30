"""P04. Restore the independent X2 Moth capsule recording and track its Giga Crush window."""

import argparse
from collections import Counter
from copy import copy
import json
from pathlib import Path

from linux_movie_audit import require
import native_x2_moth_reaching as reaching
from native_x3_poll_clock import REFRESH, USABLE

slope, game, cx = reaching.slope, reaching.game, reaching.cx
DEST = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/p04-moth-capsule"
LAST = 1468
ANCHORS = (1, 80, 81, 82, 544, 545, 603, 604, 702, 703, 704, 734, 735, 736, 737, 738, 739,
           *range(822, 835), 847, 848, 849, 939, 940, 941, 1101, 1261, 1269, 1318, 1342, LAST)
SELECTED = (736, 737, 738, 739, 740, 814, 815, *range(822, 835), 847, 848)
# Record player admission, the inner and outer radius stores, the restricted
# stage clock and the capsule controller on the same absolute timeline.
GIGA = frozenset((0x089E21, 0x089E44, 0x089E78, 0x089E7F, 0x08A074, 0x08A097, 0x08A0A4,
                  0x08A0AE, 0x08A0E8, 0x08A142, 0x08A1CC, 0x08A1E7, 0x08A1F6, 0x08A5D1))
STAGE = frozenset((0xD02D, 0x01F1BB, 0x08C933, 0x08C942, 0x08C985))
BODY = frozenset((0x299634, 0x29963D, 0x08B9BA, 0x08B9BC, 0x08C677, 0x08C6C7, 0x08C9C1))
RESUMES = frozenset((0xD44D, 0xD44F, 0xD12E, 0xD13F, 0x08A599, 0x08A59B, 0x08A4AA, 0x08A4AC,
                     0x08A58A, 0x08A58C, 0x08A3F6, 0x08A3F7))
SITES = GIGA | STAGE | BODY | RESUMES


def requests(phase, mode, channels, first=112):
    """Expand only the run lengths from the three reviewed mode-one setups."""
    require((mode, channels) in ((1, 1), (0x41, 1), (0x41, 2)), "Unexpected mode-one HDMA channels")
    indirect = mode == 0x41
    require(first == 112 or (not indirect and first == 113), "Unexpected first HDMA length")
    line0 = 37*USABLE-4*phase.odd
    yield line0+12+(phase.origin+line0) % 8, 8+channels*(24 if indirect else 8)
    for line in range(225):
        # With the repeat bit clear only the first line of each run transfers.
        cost = 8 + channels*(8 + 16*int(indirect or line in (0, first, first+112)))
        if indirect:
            if line in (111, 223):
                cost += channels*16
            if line == 224:
                # The last enabled channel sees a terminator and skips its second indirect read.
                cost += channels*16-8
        yield line0+USABLE*line+1104-REFRESH, cost


class GigaScan(reaching.WindowScan):
    def __init__(self, p, phase, start, enabled):
        self.p, self.phase, self.at = p, phase, start
        self.window = True
        self.index = self.total = 0
        self.pending = False
        self.mode = p.dma_ports[0x4370]
        self.channels = 2 if enabled == 192 else 1
        self.requests = list(requests(phase, self.mode, self.channels))

    def first_run(self):
        # The preparation step in VBlank can precede a release write at $08:A5D1.
        return self.p.byte(0x902) & 127

    def pay(self, step):
        if self.index == len(self.requests):
            return
        when, cost = self.requests[self.index]
        if self.at < when:
            return
        if not self.pending:
            if self.index == 0 and self.mode == 1:
                first = self.first_run()
                self.requests = list(requests(self.phase, self.mode, self.channels, first))
            self.pending = True
            return
        require(step in (6, 8), "Unexpected HDMA halt cycle")
        used = 8-cx.stamp(self.phase, self.at)%8+cost
        stall = used+step-used%step
        self.total += stall
        self.at += stall
        self.index += 1
        self.pending = False


class GigaTrace(reaching.ReachingTrace):
    moves = reaching.MOVES + (
        0x089F01, 0x089F0D, 0x089FBA, 0x08A044, 0x08A050, 0x08A0F4, 0x08A100,
        0x08A3C3, 0x08A3D6, 0x08A463, 0x08A476,
    )

    @staticmethod
    def final_cycle(op, mode, cycles):
        if (op, mode, cycles) in (("INC", "d", 60), ("AND", "m", 16)):
            return 8, False
        return reaching.ReachingTrace.final_cycle(op, mode, cycles)


class Capsule(reaching.Reaching):
    scan_type = GigaScan

    def __init__(self, image, low, high, registers):
        super().__init__(image, low, high, registers)
        self.dma_ports = {}
        self.modes = Counter()
        self.reloads = []
        self.extra_sites = SITES
        self.trace = GigaTrace(self, None)

    def _write(self, addr, value, bits):
        if addr & 65535 == 0x0902 and self.trace and self.trace[-1] == 0x08A5D1:
            scan = self.scan
            require(bits == 8 and self._address(addr) == 0x7E0902 and scan and scan.mode == 1 and
                    scan.index == 0 and scan.at < scan.requests[0][0], "Reprogrammed after initialization")
            self.reloads.append([self.display, self.byte(0x902), value & 255, scan.at, scan.requests[0][0]])
        super()._write(addr, value, bits)

    def transfers(self, phase, offset):
        ports = self.dma_ports
        ports.update({a & 65535: v for a, v in self.writes if 0x064200 <= a < 0x064380})
        self.enabled = ports.get(0x420C, 0)
        if self.enabled:
            require(self.enabled in (128, 192), "Unexpected Giga Crush mask")
            mode = ports[0x4370]
            counts = [240, 240, 1, 0] if mode == 0x41 else [112, 112, 1, 0]
            for base, address, destination in ((0x4370, 0x902, 0x26), (0x4360, 0x90C, 0x28)):
                if base == 0x4360 and self.enabled != 192:
                    break
                require([ports[base+i] for i in range(5)] == [mode, destination, address & 255, address >> 8, 0],
                        "Unexpected table or mode")
                require([self.byte(address+3*i) for i in range(4)] == counts, "Unexpected descriptor lengths")
            self.modes[mode, self.enabled] += 1
        return game.Game.transfers(self, phase, offset)

    def end_scan(self, active=None):
        scan = self.scan
        require(scan.index == len(scan.requests) and not scan.pending, "Unfinished field")
        self.windows.append([scan.phase.display, scan.index, scan.total, scan.total if active is None else active])
        self.scan = self.status = None

    def window(self, phase, start, target):
        scan, tr = self.scan, self.trace
        require(scan.at == start, "Lost scan origin")
        edge = game.hold.WINDOW-4*phase.odd
        tr.edge = edge-start
        self.run(self.pc, stop=game.Until(tr, target), limit=100000)
        require(not tr.dma and start+tr.elapsed == scan.at, "Lost window timing")
        visits = [(pc, start+t, *regs) for pc, t, *regs in tr.visits]
        if tr.accepted:
            if target == cx.RETURN:
                table = {**self.old_table, **tr.start}
                self.old_table = {pc: table[pc]-tr.elapsed for pc in reaching.HISTORY if pc in table}
                self.old_count += tr.count(0xD42A)
            self.end_scan()
            return visits, scan.at, target, None
        require(self.pc == target and not tr.sample, "Unexpected window stop")
        if target == cx.RETURN:
            command = self.command(phase, start)
            if scan.at >= edge:
                require(start+tr.start[0x7E26A8] < edge <= start+tr.start[0x7E26CD], "Unexpected masked edge")
                tr.sample = game.low_wram(self)
                tr.poll = game.masked_rtl(scan.at, edge)
                tr.accepted = True
                self.end_scan()
            return visits, scan.at, game.ready.IDLE, command
        require(target == game.ready.IDLE and not self.byte(0x09CE), "Unexpected retained post")
        end, active = scan.at, scan.total
        pc, offset = scan.finish()
        now = end+scan.total-active
        require((pc-3, offset+94) == game.ready.interrupt(now-edge), "Unexpected idle timing")
        self.end_scan(active)
        return visits, now, None, None


def duplicate(p):
    """Clone mutable CPU and scheduler state. Decoded ROM instructions may be shared."""
    other = copy(p)
    for key, value in vars(p).items():
        if isinstance(value, (list, dict)) and key not in ("trace", "_instructions"):
            setattr(other, key, copy(value))
    other.trace = GigaTrace(other, None)
    return other


def following(p, previous, pad):
    phase = previous.phase
    require(not previous.edge and p.pc == game.ready.IDLE and not p.calls, "Fork requires idle")
    pc, offset = game.ready.interrupt(previous.end-game.hold.WINDOW+4*phase.odd)
    row, = game.advance(p, phase.at(phase.display+1), pc, offset, (pad,))
    return row


def fork(p, before, pad):
    """Hold the initial run length from the NMI copy, changing only the HDMA schedule."""
    class AtCopy(GigaScan):
        def first_run(self):
            return 112

    require(before.phase.display == 847, "Expected the last wait before release")
    other = duplicate(p)
    other.scan_type = AtCopy
    row = following(other, before, pad)
    return row, other.windows[-1]


def release(actual, measured, alternative):
    """The control fork must reach exactly the same end-of-display low WRAM."""
    trial, charged = alternative
    require(actual.low == trial.low and measured[0] == charged[0] == 848 and
            measured[3] == charged[3] and actual.command == trial.command, "Changed more than the idle tail")

    def describe(row, window):
        edge = game.hold.WINDOW-4*row.phase.odd
        return [window[2], row.end, *game.ready.interrupt(row.end-edge)]

    return [describe(actual, measured), describe(trial, charged)]


def closed_cell(p, before, pad):
    """Reverse one foreground change in a private control and watch the comparison reads."""
    require(before.phase.display == 1125, "Expected the wait before reaching the ceiling")
    other = duplicate(p)
    address = 0x7E5DAE
    require(other.byte(address) != other.closed[address], "Expected the changed passage")
    other.put(address, other.closed[address])
    hits = []
    original = other.byte

    def read(bus):
        if bus in other.closed:
            hits.append([other.trace[-1], bus])
        return original(bus)

    other.byte = read
    return following(other, before, pad), hits


def passage(p, actual, control):
    trial, hits = control
    return dict(cells=sorted(p.closed), reads=hits,
                changed=sum(x != y for x, y in zip(actual.low, trial.low, strict=True)),
                cases=[[*slope.positions(row.low), row.end, *row.low[0xA01:0xA04]] for row in (actual, trial)])


def event(row, site, direct=None):
    entries = [game.elapsed(row.phase, clock) for pc, clock, _, _, _, _, d, _, _ in row.schedule
               if site == pc and (direct is None or direct == d)]
    require(len(entries) <= 1, f"Multiple visits to ${site:06X} on {row.phase.display}")
    return entries[0] if entries else None


def increment(row, elapsed):
    """The increment crosses refresh. BSNES reports the start of the final write cycle."""
    visits = [clock for pc, clock, _, x, _, _, d, _, _ in row.schedule
              if pc == 0x08A5D1 and x == 0x31 and d == 0x09D8]
    require(len(visits) == 1, "Expected one increment of the first HDMA descriptor")
    start, = visits
    before = game.elapsed(row.phase, start)
    require(before+52 == elapsed, "Wrong indexed byte increment")
    issue, done = (cx.stamp(row.phase, at) for at in (elapsed-8, elapsed))
    require(done-start == 52+REFRESH and done-issue == 8, "Unexpected refresh phase")
    return [before, start, issue, done]


def collect(p, initial, rows, memory):
    """Register the actor, command and stage clocks only after the CPU run is complete."""
    data = reaching.record(p, initial, rows, memory, last=LAST, checkpoints=ANCHORS, selected=SELECTED)
    # Group the 1,212 indirect indexed instruction boundaries by CPU site.
    by_pc = {}
    for _, pc, _, _, _, _, cost in data["indirect"]:
        row = by_pc.setdefault(pc, [pc, 0, 0, 0])
        row[1] += 1
        row[2] += int(bool(cost))
        row[3] += cost
    data["indirect"] = [by_pc[k] for k in sorted(by_pc)]
    entries = Counter()
    table, scripts, active, radius, stage = [], [], [], [], []
    previous = initial
    for row in rows:
        i, f = row.phase.display, row.low
        entries.update(f"{pc:06X}" for pc, *_ in row.schedule if pc in SITES)
        if previous[0x1F63]:
            require(previous[0x1F63] == 0x14 and
                    row.pad == tuple(slope.word(previous, a) for a in (0xA8, 0xAA, 0xAC)), "Lost program input")
            scripts.append(i)
        if 704 <= i <= 940:
            if event(row, 0x089E21, 0x09D8) is not None:
                active.append(i)
            if event(row, 0x08A097, 0x09D8) is not None:
                radius.append(i)
        if 735 <= i <= 847:
            tick = event(row, 0x08C933, 0x1818)
            if tick is not None:
                stage.append(i)
            require((tick is None) == (f[0x182B] == previous[0x182B]), "Unexpected type 1 timer")
        if 735 <= i <= 740 or 822 <= i <= 834 or i in (847, 848, 849, 939, 940):
            vector = event(row, reaching.moth.VECTOR)
            command = row.command
            table.append([i, row.pc, vector, event(row, 0xCEA4), event(row, 0x089E21, 0x09D8),
                          event(row, 0x08A097, 0x09D8), event(row, 0x08A0A4, 0x09D8), event(row, 0xCEA8),
                          event(row, 0x08C933, 0x1818), event(row, 0x08C942, 0x1818),
                          command.entry if command else None, row.end, f[0x09CB], f[0x09DB],
                          f[0x0A26], f[0x0A71], f[0x09EB], f[0x182B]])
        previous = f
    require(scripts == list(range(scripts[0], scripts[-1]+1)), "Disjoint script ownership")
    data.update(modes=[[mode, mask, n] for (mode, mask), n in sorted(p.modes.items())],
                scripts=[scripts[0], scripts[-1], len(scripts)], controllers=dict(entries), table=table,
                skipPlayer=sorted(set(range(704, 941))-set(active)), radius=radius,
                skipStage=sorted(set(range(735, 848))-set(stage)), reloads=p.reloads,
                increment=increment(rows[847], p.reloads[0][3]))
    return data


def evidence(image, root, pair=None):
    """Predict first. Low-WRAM from the recording is used only for the independent comparison."""
    p, phase, pc, offset, controls = slope.begin(image, root, slope.CAPSULE, task=Capsule)
    initial = game.low_wram(p)
    rows = []
    for row in game.advance(p, phase, pc, offset, controls):
        rows.append(row)
        if row.phase.display == 847:
            alternative = fork(p, row, controls[847])
        if row.phase.display == 1125:
            control = closed_cell(p, row, controls[1125])
    data = collect(p, initial, rows, slope.frames(root, slope.references()[slope.CAPSULE]))
    data["release"] = release(rows[847], p.windows[-1], alternative)
    data["passage"] = passage(p, rows[1125], control)
    if pair is not None:
        import linux_x2_moth_capsule as live
        import native_x2_moth_reaching_sites as sites
        count = sum(data["sites"].values())+sum(data["controllers"].values())
        sites.compare(rows, pair, transfers=live.transfers, end=LAST, expected=count)
    return data


def verify(data):
    """Check field numbering, handoffs and the alternate timing and collision controls."""
    require((data["origin"], data["lowBytes"]) == (2892112572, 12034048), "Different archive or duration")
    require(data["kinds"] == {"poll": 1383, "retained": 68, "blocked": 17}, "Different interrupt counts")
    common = data["sites"]
    require(sum(common.values()) == 40642 and common["7E2000"] == common["7E2042"] == LAST and
            all(common[pc] == 1451 for pc in ("008105", "00CEA4", "00CEA8", "00CF49", "00D25A",
                                               "00D36D", "7E2680", "00D2AA", "00812B")),
            "Unexpected number of controller or command visits")
    controllers = data["controllers"]
    require(set(controllers) == {f"{pc:06X}" for pc in SITES} and
            sum(controllers.values()) == 72627 and
            controllers["089E21"] == 230 and controllers["00D02D"] == 106 and
            all(controllers[k] == 5 for k in ("08A074", "08A097", "08A0A4", "08A0AE")) and
            controllers["08B9BA"] == controllers["08B9BC"] == 7 and
            controllers["08C933"] == 1625 and controllers["08C942"] == 138 and
            controllers["299634"] == 60 and controllers["29963D"] == controllers["08A5D1"] == 1 and
            controllers["00D44D"] == controllers["00D44F"] == 11662 and
            all(controllers[f"{a:06X}"] == controllers[f"{b:06X}"] for a, b in (
                (0xD12E, 0xD13F), (0x08A599, 0x08A59B), (0x08A4AA, 0x08A4AC),
                (0x08A58A, 0x08A58C), (0x08A3F6, 0x08A3F7))),
            "Changed controlled instruction counts")
    holds = [737, 739, 824, 826, 828, 830, 832, 1269, 1274, 1277, 1280, 1284, 1290, 1294, 1303, 1307, 1318]
    require(data["holds"] == holds and data["skipPlayer"] == holds[:7] and
            data["skipStage"] == [737, 739, 823, 825, 827, 829, 831] and
            data["scripts"] == [82, 848, 767], "Different actor clocks")
    require(data["partial"] == [
        [824, 0, 0, 0, 0, 0, 0, 1, 0, 0], [826, 2, 7, 30, 0, 0, 0, 2, 0, 0],
        [828, 2, 9, 50, 0, 0, 0, 1, 0, 0], [830, 2, 11, 55, 0, 0, 0, 1, 0, 0],
        [832, 2, 7, 46, 0, 0, 0, 1, 0, 0]], "Changed actor continuation")
    anchors = {row[0]: row[1:] for row in data["anchors"]}
    require(tuple(anchors) == ANCHORS and anchors[1][:2] == [0x8100, 120] and
            anchors[603][11] == 32 and anchors[604][11] == 79 and
            anchors[848][:2] == [0x8100, 110] and anchors[849][:2] == [0x8103, 122], "Changed anchor fields")
    edges = {i: row for i, *row in data["edges"]}
    require(len(edges) == len(data["edges"]) == 85 and
            all(t-1 in edges for t in holds) and
            edges[736] == [0xD44D, -10, 12, 20, 0xD44F] and
            edges[823] == [0xD12E, 12, 28, 34, 0xD13F] and
            edges[825] == [0x08A599, -2, 50, 58, 0x08A59B] and
            edges[827] == [0x08A4AA, 12, 56, 64, 0x08A4AC] and
            edges[829] == [0x08A58A, 2, 10, 18, 0x08A58C] and
            edges[831] == [0x08A3F6, 6, 14, 22, 0x08A3F7] and
            edges[1295] == [0xB2B5, 10, 18, 26, 0xB2B7] and
            edges[1306] == [0x01805A, -26, 12, 20, 0x01805D] and
            data["preVector"] == [[1279, 0x8186, 8]], "Different instruction at V225")
    for _, begin, test, end, _ in edges.values():
        require(begin < test and test >= 6 and end-test in (6, 8), "Invalid interrupt sample")
    require([i for i, *_ in data["masked"]] == [738, 1276, 1289, 1293, 1302, 1317] and
            data["masked"][0] == [738, 9, 118, 13877, 343922, 15522, 13412] and
            all(edges[i] == [0x7E26D4, end-44, end-8, end, 0xD2AA] for i, *_, end in data["masked"]),
            "Missing masked return")
    require(data["early"] == [[737, 10896, 6247, 5, 6820], [1269, 12264, 11710, 10, 13638],
                               [1280, 19240, 11214, 9, 12274], [1284, 7624, 12621, 10, 13638]] and
            data["carries"] == [[737, 3, 2, 5], [1269, 17, 3, 20], [1274, 0, 21, 21],
                                [1280, 16, 6, 22], [1284, 24, 0, 24]], "Wrong submission carry")
    require(data["modes"] == [[1, 128, 15], [65, 128, 79], [65, 192, 19]] and
            data["moves"]["7E2326"] == 80*106 and sum(data["moves"].values()) == 9171, "Wrong HDMA copies")
    require(len(data["indirect"]) == 15 and
            [sum(item[k] for item in data["indirect"]) for k in (1, 2, 3)] == [1212, 957, 43920],
            "Different indirect indexed service")
    window = data["window"]
    require((window["first"], window["last"], window["displays"], window["halts"],
             window["clocks"], window["active"]) == (736, 848, 113, 25538, 1109596, 575468)
            and tuple(r[0] for r in window["selected"]) == SELECTED and
            all(k == 226 and 0 <= active <= total for _, k, total, active in window["selected"]),
            "Wrong HDMA service")
    require(data["increment"] == [29656, 3194832112, 3194832196, 3194832204], "Unexpected increment phase")
    require(data["reloads"] == [[848, 112, 113, 29708, 48996]] and
            data["release"] == [[6154, 208424, 0x8103, 122], [6172, 208442, 0x8100, 108]],
            "Wrong first HDMA run")
    passage = data["passage"]
    require(passage["cells"] == [0x7E5D2C+32*i+j for i in range(5) for j in (0, 2)] and
            passage["reads"] == [[0x08CBB5, 0x7E5DAE]] and passage["changed"] == 30 and
            [r[:5] for r in passage["cases"]] == [[1401, 1008, 1280, 912, 151072],
                                                   [1401, 1010, 1280, 914, 127270]], "Different passage")
    commands, transfers = data["commands"], data["transfers"]
    require(sum(n for _, n in commands) == 1451 and sum(k*n for k, n in commands) == 11662 and
            sum(n for n, _ in transfers.values()) == 2978 and sum(b for _, b in transfers.values()) == 1241344 and
            data["total"] == {"components": 70550, "dma": 10006940, "nmi": 11987628,
                              "reads": 160036, "ticks": 10060005}, "Different transfer counts")
    table = {a[0]: a for a in data["table"]}
    require(tuple(table) == (*range(735, 741), *range(822, 835), 847, 848, 849, 939, 940),
            "Missing dispatch samples")
    require(data["radius"] == [823, 826, 828, 830, 832] and
            [table[i][5:9] for i in data["radius"]] == [
                [328640, 328768, 333638, None], [25614, 25742, 31054, 63108],
                [77300, 77428, 87578, 126088], [132036, 132228, 143076, 185498],
                [181900, 182038, 188580, 235772]] and
            table[824][1:11] == [0xD13F, 128, None, None, None, None, None, 19126, None, 64322] and
            table[825][3:8] == [20696, 28800, None, None, None] and
            table[826][9] == 63384, "Changed player and stage event order")


def render(data):
    verify(data)
    table = {r[0]: r for r in data["table"]}

    def sequence(i):
        cells = [str(v) if v is not None else "—" for v in table[i][3:9]]
        return f"| {i} | " + " | ".join(cells) + " |"

    periods = "\n".join(sequence(i) for i in range(823, 833))
    return f"""# P04 • X2 Moth, full capsule recording

**An interrupted player update and an interrupted stage
update need different completion times.** On sample 824 the
CPU finishes a stage timer after Giga Crush has already
advanced. On 826 it finishes both the player and stage work
that remained at the previous interrupt. This explains the
[paired clock's first rejection](p04-moth-giga.md).

The [CPU replay](../../../tools/parity/native_x2_moth_capsule.py)
starts from the independent *Moth Stage (capsule)* save.
The only subsequent inputs are its 1,468 recorded P1 samples.
All **{data["lowBytes"]:,} low-WRAM bytes** agree, including the
initial sample. The [receipt](p04-moth-capsule.json) separates
1,383 interrupts in the wait loop from 68 with unfinished
tasks but a clear post and 17 with a pending post. Every one
of the 1,451 player entries at $00:CEA4 agrees with an
increment of $09CB. Each of the 17 repeated counters
corresponds here to an interrupt with no transfers.

## Restore the waiting CPU and the stage

The archive begins on the even field at V225 H0 and absolute
clock {data["origin"]:,}. PC $00:8103 and MAR $06:09CE
place the CPU on the final read of the wait loop's load.
The Linux 2.11 Waterbox returns at +$ED8 and +$F28 select
its first half. The receiver and CX4 divider checks agree.
Four clocks remain in that read. Its interrupt sample has
already passed. A zero post takes the 22-clock branch
and native entry adds 94, placing the first vector at +120
with $00:8100 stacked. Subsequent timings here are offsets
from V225 H0 with the line refresh clocks removed.

The restored object set is $0D. Ten foreground cells have
changed since the original stage load. They occupy two
adjacent columns in five rows at $7E:5D2C and $7E:5D2E,
with 32 bytes between rows. At 1126 a probe through
$08:CBB5 reaches $7E:5DAE. In a separate one-input control,
revert just that cell to its original low byte while keeping
the same CPU and input. Thirty low-WRAM bytes then differ.

| 1126 | Player X, Y | Camera X, Y | End offset |
|---|---|---|---:|
| Archived passage | 1401, 1008 | 1280, 912 | 151,072 |
| One restored obstruction | 1401, 1010 | 1280, 914 | 127,270 |

## Scripted input and release

The [capsule acquisition](p04-moth-exit.md) switches $1F63
to $14 during 81. The interrupt at 81 has already read
the physical pad. On the 767 interrupts from 82 through 848
the handler preserves $A8, $AA and $AC for the script.
The compiled paired clock counts both transitions into
and out of ownership. Through 823 its 743 scripted inputs
therefore include the switch at 81, while 742 NMIs have
skipped the physical pad.

The exit pose clears the action at 603. The first idle
visit at 604 selects 80 ticks and consumes one. A scripted
shot at 702 reaches the player on 703. Action $58 begins
on 704 and the restricted scan starts on 735.

The next two holds have different causes.

* At 736, $00:D44D crosses the boundary. The handler at 737
  resumes at $00:D44F. Three prior submissions and two
  remaining submissions feed the command at 10,896. Its
  status reads start before the first HDMA request.
* At 738, nine submissions produce 118 component visits and
  13,877 CX4 ticks. The command at 343,922 sees 15,522 retry
  clocks. The wrapper masks NMI until the return at $7E:26D4.
  The RTL completes at +13,412. The vector at 739 arrives at
  +13,506 and leaves $00:D2AA on the stack.

## Resolve the five partial updates

The table gives predicted instruction starts. The radius
stores are $08:A097 and $08:A0A4. The stage timer is
$08:C933 with D=$1818. The dash means the instruction
is absent on that display.

| Sample | $CEA4 | $08:9E21 | Outer store | Inner store | $CEA8 | Stage timer |
|---|---:|---:|---:|---:|---:|---:|
{periods}

On 823, both stores and the return to $00:CEA8 occur before
the next boundary. The small-object scan still has work.
$00:D12E starts 12 clocks into the next field, samples at
+28 and completes at +34. The handler enters at +128 with
$00:D13F stacked. It resumes that scan on 824, then reaches
the type 1 timer at 19,126. Only $182B changes within
$09D0–1E61.

On 825, the word increment at $08:A599 starts two clocks
before V225. With D=$09D8 and 16-bit registers its final
write samples at +50 and completes at +58. The vector at
826 resumes at $08:A59B. The outer and inner radii then
reach 76 and 64. $08:C942 advances the stage cursor at
63,384. Similar interruptions at $08:A4AA, $08:A58A and
$08:A3F6 leave the next radius changes for 828, 830 and
832. These offsets follow from the CPU run without supplying
the observed completion boundaries used by the earlier
managed control.

In the receipt, each `table` row starts with the sample,
stacked PC and vector offset. The six columns above follow,
then $08:C942, command entry and end offset. The last six
values are bytes $09CB, $09DB, $0A26, $0A71, $09EB and
$182B. The `indirect` rows give the CPU site, number of
indirect indexed instructions reaching an HDMA request,
number that paid a halt and total clocks lost to those
halts.

## Sample the HDMA length at initialization

The player prepares window descriptors and the NMI copies
them into the active area. One indirect channel serves
736–814, two serve 815–833 and one direct channel serves
834–848. There are 113 fields with 226 halts each. The
25,538 halts cost 1,109,596 clocks including 575,468 before
the idle loop.

Each channel uses mode 1. The first request occurs near
H12 of line zero. Active requests occur near H1104 on
lines 0–224. The indirect channels transfer on every active
line. They fetch a new pointer after 112 lines and again
after 224. At termination the last enabled channel
omits its second pointer read. The direct channel transfers
only on the first line of each run.

On 848 the NMI copies a first length of 112 to $0902.
The [byte increment at $08:A5D1](../native-code/x2/x2-shared-08a59f.md)
with X=$31 finishes with 113 at 29,708, **before the setup
request at 48,996**. This moves the second direct transfer
from line 112 to 113. The third would now begin beyond line
224. In absolute clocks the instruction starts at
3,194,832,112. The 52 CPU clocks cross a 40-clock refresh.
The last write begins eight clocks before the instruction
ends. Its callback therefore arrives at 3,194,832,196,
84 clocks after the opcode fetch.

The alternate schedule fixes the length at the
earlier NMI copy. Both controls reach the same command,
pre-idle timing and low-WRAM sample at 848.

| Length source | HDMA clocks | End offset | Next PC | Next vector |
|---|---:|---:|---|---:|
| At initialization | 6,154 | 208,424 | $00:8103 | +122 |
| At copy | 6,172 | 208,442 | $00:8100 | +108 |

Only the first schedule agrees with the stacked low byte at
$02FD on 849. This is a timing check on the CPU's window
control. No pixel comparison follows from it.

## Continue past the demonstration

The action ends on 940. Later object-set transitions lead
to ten more repeated logic counts between 1269 and 1318.
All ten retain $09D0–1E61. Four interrupted submission
lists resume, five commands defer NMI through the masked
return and one interruption leaves $01:805D stacked after
the word store at $01:805A. All 1,451 commands across the
recording use 11,662 submissions, 70,550 components and
10,060,005 CX4 ticks. The 2,978 transfer strobes account
for 1,241,344 bytes.

## Compare both Linux replays

After prediction, the [private callback check](../../../tools/parity/native_x2_moth_reaching_sites.py)
compares the CPU against two independent BSNESv115+ runs.
Each contains **113,269 callbacks at 60 distinct sites**.
The 40,642 common callbacks and 72,627 controller and
interrupt callbacks agree in order, absolute clock, beam
position and A, X, Y, P, D, DB and S. The vector checks also
cover the stacked PC, status and pending post. At RTI the
three input words agree. All 2,978 transfer strobes agree
in type, size and clock. The 849 vector arrives at absolute
clock 3,195,159,062 with $00:8103 stacked.

Run `python -m unittest test_x2_moth_capsule` in
`tools/parity`. Set `XSHARP_TEST_ROM_X2` and
`XSHARP_TEST_SCENE_DIR` for the private CPU replay. Add
`XSHARP_TEST_X2_CAPSULE_PAIR` pointing to the folder with
`normal` and `paused-a` for both callback comparisons.
The receipt keeps counts, addresses, clocks and
comparisons. The complete managed world replay and
desktop presentation remain separate checks.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--private", type=Path, help="Root of the pinned scene recordings")
    parser.add_argument("--pair", type=Path, help="Optional normal and paused-a callback recordings")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    receipt, report = DEST.with_suffix(".json"), DEST.with_suffix(".md")
    if args.pair and not args.private:
        parser.error("--pair requires --private")
    data = (evidence(reaching.moth.asm.load_game("X2"), args.private, args.pair)
            if args.private else json.loads(receipt.read_bytes()))
    page = render(data)
    if args.write:
        if args.private:
            receipt.write_text(json.dumps(data, indent=2, sort_keys=True)+"\n", encoding="utf-8")
        report.write_text(page, encoding="utf-8")
    else:
        require(json.loads(receipt.read_bytes()) == data, "Different playback evidence")
        require(report.read_text(encoding="utf-8") == page, "Stale report")
    print(f"Checked {data['lowBytes']:,} low-WRAM bytes in the X2 capsule receipt")


if __name__ == "__main__":
    main()
