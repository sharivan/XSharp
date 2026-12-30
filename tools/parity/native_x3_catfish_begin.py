"""P04. X3 USA Catfish opening. Use one measured receiver phase, never a list of task holds."""
import argparse
from collections import Counter
from hashlib import sha1
import json
from pathlib import Path

from linux_movie_audit import require
import native_x3_catfish_cpu as cpu
import native_x3_begin_clock as earlier
import linux_x3_catfish_phase as short
from native_x3_catfish_cpu import boot, capture, carry, clk, fp, live, origin, rx, scenes
from native_x3_catfish_opening import SAVED
from native_x2_moth_gameplay import elapsed

modes = boot.modes
DEST = live.DEST / "p04-catfish-begin"
SITES = frozenset(capture.BEGIN_SITES)
READ = (0x842A, 0x84AC, 0x8450, 0x8460)
CONTROL = frozenset((0x8422, 0x8431, 0x84A9, 0x8458, 0x84BB, *READ))
WATCH = frozenset((*earlier.SITES, *short.MARKS))


class Probe(cpu.TaskProbe):
    def _write(self, addr, value, bits):
        # No data port log or loopback. The CPU consumes only separately timed acknowledgements.
        if self._address(addr) not in (0x2140, 0x2141, 0x2142, 0x2143):
            super()._write(addr, value, bits)


def saved_jump(pc, mar, debt, stack):
    require((pc, mar, debt, len(stack)) == (0xB807, 0xB806, 2, rx.PAGE), "Expected suspended JMP")
    for offset, caller in ((0xEC8, 0x10E977), (0xEF8, 0x35681), (0xF28, 0x11EB17)):
        require(int.from_bytes(stack[offset:offset+8], "little") == rx.HOST+caller,
                "Expected the first half of a slow opcode fetch")
    left = 3*8-debt
    require(left-8 >= 6, "Too early for NMI")
    return left+94


def restore(image, data):
    require(sha1(image).hexdigest() == fp.asm.REVISIONS["X3"], "Wrong X3 revision")
    cpu_addr, base, smp = rx.CPU, origin.WRAM, rx.SMP
    wanted = {n//rx.PAGE for n in (rx.COUNTER, cpu_addr, smp, base+0xFFFE, modes.RECEIVER+0x1CE)}
    wanted.update(range(base//rx.PAGE, (base+scenes.SIZE-1)//rx.PAGE+1))
    pages = rx.pages(data, wanted)

    def field(address, length=1, signed=False):
        i, j = divmod(address, rx.PAGE)
        require(j+length <= rx.PAGE, "Split state field")
        return int.from_bytes(pages[i][j:j+length], "little", signed=signed)

    initial = field(rx.COUNTER, 8)
    phase = boot.moth.vblank_phase(1, initial)
    seed = rx.Seed(initial, 1, 0, 0, field(cpu_addr+0x48, 8), field(smp+0x20, 8), field(smp+0x28, 8, True))
    require(initial == phase.origin and (seed.cpu_rate, seed.receiver_rate) == (clk.CPU_HZ, 2050560),
            "Unexpected initial clocks")
    pc, mar = field(cpu_addr+8, 3), field(cpu_addr+0x28, 3)
    offset = saved_jump(pc, mar, seed.debt, rx.cpu_page(data))
    rx.device_phase(data, initial, 4-seed.debt)
    flags = [field(cpu_addr+25+i) for i in range(8)]
    require(not field(cpu_addr+33) and max(flags) == 1, "Expected native CPU status")
    low = bytes(field(base+i) for i in range(scenes.SIZE))
    p = Probe(image, low, returns=SAVED)
    p.a, p.x, p.y, p.s, p.d = (field(cpu_addr+n, 2) for n in (12, 14, 16, 20, 22))
    p.db, p.p = field(cpu_addr+24), sum(bit << i for i, bit in enumerate(flags))
    require(boot.state(p) == (0x350, 0xCC9, 0xB4E9, 0x24, 0, 0x7F, 0x2BE) and
            p.byte(0xA0) == 96 and not p.byte(0x09CE), "Unexpected decoder stack or pending post")
    p.put(0x7EFFFE, field(base+0xFFFE))
    boot.check_high(data, {a: p.byte(a) for begin, n in ((0x7E2000, 0x622), (0x7E26A0, 0x55), (0x7FD000, 2))
                           for a in range(begin, begin+n)})
    require((field(smp+8, 2), field(smp+13), field(modes.RECEIVER+0x1CE, 2)) == (0x46D, 0xCD, 0x2FC)
            and field(modes.RECEIVER+0xC3) == 0 and field(smp+0x7C, 4) == 0x01000100 and
            field(smp+0x85) == 0xBB and field(smp+0x86) == p.byte(0x7EFFFE) == 2, "Different receiver state")
    stage, level, count, out, line, enable, target = (field(smp+0x8C+i) for i in range(7))
    require(stage < 128 and level == line < 2 and count < target == 64 and enable and not out,
            "Unexpected timer-zero phase")
    start = modes.Start(seed, (), (target-count)*256-level*128-stage, target*256)
    p.run(mar, stop=(0xB779,), limit=1)
    require(p.pc == 0xB779 and p.low() == low, "Different decoder jump")
    return p, phase, offset, (pc, mar, seed.debt), start, field(smp+0x84)


def epoch(seed):
    return seed.clock-seed.debt*seed.receiver_rate


class Timing:
    """Handshake control only. Clock units are CPU master clocks times the receiver rate."""
    def __init__(self, start, first_tick):
        self.start = start
        self.c = start.seed.cpu_rate
        self.s = start.seed.receiver_rate
        self.ready = epoch(start.seed)+first_tick*self.c
        self.device = rx.Receiver(start.seed, self.ready+14*self.c, 0)
        self.new = True

    def change(self, write, primary):
        self.ready, self.device.at, empty, retry = modes.mode_clock(self.start, self.device.at, write, primary)
        self.new = True
        return empty, retry

    def header(self, write, terminal):
        if self.new:
            require(not terminal, "Empty first header")
            self.device.at = modes.first_header(self.device.at, write, self.c)
            self.new = False
        else:
            self.device.submit(write//self.s)
            self.device.respond(terminal)
            if not terminal:
                self.device.at += 20*self.c
        self.ready = self.device.at
        self.first = True

    def send(self, write):
        if self.first:
            read, _ = modes.first_sample(self.device.at+15*self.c, write, 16*self.c)
            self.device.at, self.device.y = read+49*self.c, 0
            self.first = False
        else:
            self.device.submit(write//self.s)
            self.device.respond()
        self.ready = self.device.at


class Control(Timing):
    def __init__(self, start, first_tick, echo):
        super().__init__(start, first_tick)
        self.echo = echo
        self.times = []
        self.requests, self.counts = [], Counter()
        self.mode = None
        self.terminal = False

    def visit(self, pc, p, scan):
        def at(distance):
            return (origin.task_stamp(scan.phase, scan.at+distance)-self.start.seed.origin)*self.s

        self.counts[pc] += 1
        if pc == 0x8422:
            mode = p.a & 255
            require(mode in (0xF9, 0xFA), "Unexpected mode")
            if self.mode is None:
                write = at(30)
                idle, retry = self.change(write, mode == 0xFA) if self.requests else (None, None)
                self.requests.append([mode, scan.phase.display, idle, retry, 0, (self.ready-write)//self.s])
                self.mode = mode
            require(mode == self.mode, "Mode changed during a retry")
            self.requests[-1][4] += 1
            self.token = 0xAA
        elif pc == 0x8431:
            self.mode = None
        elif pc == 0x84A9:
            self.terminal = not p.x
            self.header(at(30), self.terminal)
            self.token = p.a & 255
        elif pc == 0x8458:
            self.send(at(30))
            self.token = p.a & 255
        elif pc in READ:
            require(p.a & 255 == self.token, "Unexpected compare token")
            if rx.acknowledged(at(26), self.ready):
                self.echo = self.token
            p.put(0x2140, self.echo)
            # The high byte of the ready word is already visible before the new high write.
            p.put(0x2141, 0xBB)
        elif pc == 0x84BB:
            require(self.terminal and p.byte(0x7EFFFE) == 1, "Expected the final latch")
            p.put(0x2142, p.byte(0x7EFFFE))


class Drive(carry.Drive):
    def append(self, pc):
        if pc in WATCH:
            self.p.control.times.append((pc, origin.task_stamp(self.scan.phase, self.scan.at)))
        if pc in CONTROL:
            self.p.control.visit(pc, self.p, self.scan)
        if pc == 0x04DA79:
            require(not self.p.a & 128 and not self.masked, "Expected disable")
            self.masked = True
        super().append(pc)
        if pc == 0x04DA70:
            require(self.p.a & 128 and self.masked, "Expected re-enable")
            self.masked = False


def replay(image, archive, first_tick, last=None):
    data = rx.read_verified_state(archive, scenes.SCENES[scenes.BEGIN][2])
    p, phase, offset, saved, start, echo = restore(image, data)
    p.control = Control(start, first_tick, echo)
    pads = origin.inputs(archive, scene=scenes.BEGIN)
    low, pc, pending, steps = p.low(), p.pc, [], []
    for i, pad in enumerate(pads[:last], 1):
        step, pending = carry.advance(p, phase.at(i), pc, offset, pad, pending, sites=SITES, driver=Drive)
        steps.append(step)
        pc, offset = step.display.following
    require(last is not None or (not pending and pc in carry.IDLE), "Unexpected terminal work")
    return low, saved, steps, p.control


def brackets(rows, origin_time):
    """Select only adjacent failed/successful tests and the first header and word strobes."""
    out, previous = [], -1
    for success, test, write in ((0x8431, 0x842A, None), (0x84B1, 0x84AC, 0x84A9), (0x8455, 0x8450, 0x8458)):
        i = next((j for j, (pc, _) in enumerate(rows) if pc == success), -1)
        require(i > previous+2 and rows[i-2][0] == rows[i-1][0] == test, "Missing adjacent comparisons")
        if write is not None:
            require(rows[previous+1][0] == write, "Missing first write")
            out.append(rows[previous+1][1]-origin_time)
        out.extend(rows[j][1]-origin_time for j in (i-2, i-1))
        previous = i
    return out


def calibrate(start, phase, offsets):
    """Fit exactly one initial acknowledgement, before the second word is written."""
    seed, c, s = start.seed, start.seed.cpu_rate, start.seed.receiver_rate
    require(len(offsets) == 8 and all(a < b for a, b in zip(offsets, offsets[1:])),
            "Missing or unordered timing brackets")

    def time(offset, extra):
        pos = elapsed(phase, phase.origin+offset)+extra
        return (origin.task_stamp(phase, pos)-seed.origin)*s

    # At equality, the CPU still reads the old value. Each range includes its lower endpoint.
    lo, hi = [(time(delta, 26)-epoch(seed)+c-1)//c for delta in offsets[:2]]
    require(0 < hi-lo <= 32, "Unreviewed first-mode bracket")
    candidates = {n: Timing(start, n) for n in range(lo, hi)}
    sizes = [len(candidates)]
    for index in (2, 5):
        write = time(offsets[index], 30)
        before, after = [time(delta, 26) for delta in offsets[index+1:index+3]]
        for clock in candidates.values():
            if index == 2:
                clock.header(write, False)
            else:
                clock.send(write)
        candidates = {n: clock for n, clock in candidates.items() if before <= clock.ready < after}
        sizes.append(len(candidates))
    require(len(candidates) == 1, "First receiver phase is ambiguous or inconsistent")
    return dict(bounds=[lo, hi], sizes=sizes, tick=next(iter(candidates)), offsets=list(offsets))


def calibration(start, path):
    phase = clk.Phase(1, start.seed.origin, False).at(38)
    return calibrate(start, phase, brackets(short.paired(path), phase.origin))


def compare_clocks(steps, control, phase_path, counts_path):
    """Compare PC and time without using comparison counts, device data or registers as input."""
    start = steps[37].display.phase.origin
    first = steps[38].display.phase.origin
    end = steps[74].display.phase.origin
    heads = [(pc, t) for pc, t in control.times if start <= t < first and pc in short.MARKS]
    require(short.paired(phase_path) == heads, "Different transfer timing at the first request")
    detail = [(pc, t) for pc, t in control.times if first <= t < end and pc in earlier.SITES]
    detail.extend((r[0], r[1]) for s in steps[38:74] for r in s.display.rows
                  if r[0] in (earlier.VECTOR, earlier.RTI))
    groups = []
    for pc, t in sorted(detail, key=lambda row: row[1]):
        if not groups or groups[-1][0] != pc:
            groups.append([pc, t, 1, t])
        else:
            groups[-1][1] = t
            groups[-1][2] += 1
    for mode in live.MODES:
        require(groups == earlier.groups(counts_path/"xc3count"/mode/"counts.csv"), "Different grouped waits")
    return [len(heads), len(groups), len(detail)]


def blank_switches(steps):
    """The extra HDMA clear follows the masked CPU write and the long return."""
    for step in steps:
        phase = step.display.phase
        for site, tick, *regs in step.display.rows:
            if site == 0x04DA79:
                require(regs[3] & 0x30 == 0x30 and regs[5] == 6 and regs[0] & 255 < 2, "Unexpected blank")
                pos = elapsed(phase, tick)+30+44+24
                yield phase.display, 0x87DE, 0, origin.task_stamp(phase, pos)


def compare(prediction, pair, root):
    switches = list(blank_switches(prediction[2]))
    require(len(switches) == 1, "Expected one task-side HDMA clear")
    return cpu.compare(*prediction[:3], pair, root, "BC", task_switches=switches)


def covered(data):
    """Combine only whole-interval checks. Never sum the shorter or detailed overlapping captures."""
    keys = ("p02-frost-complete", "p04-catfish-heart", "p04-catfish-climb", "p04-catfish-neons",
            "p04-tornado-full")
    routes = [data]+[json.loads((live.DEST/(key+".json")).read_bytes()) for key in keys]
    counts = Counter()
    for row in routes:
        n = row.get("inputs", row.get("last"))
        require(row["game"] == "X3 USA" and row["lowBytes"] == (n+1)*scenes.SIZE and
                row["sites"]["7E2000"] == n, "Incomplete route in aggregate")
        counts.update(inputs=n, lowBytes=row["lowBytes"], callbacks=row["callbacks"],
                      dispatches=row["sites"]["008108"], player=row["sites"]["009C54"],
                      images=row.get("images", row.get("checkpoints")))
    return dict(counts)


def describe(prediction, fit, clocks, ports):
    from native_x3_catfish_routes import POOLS
    low, saved, steps, ctrl = prediction
    point = carry.point
    phases = [s.display for s in steps]
    gaps = []
    pools = [0]*len(POOLS)
    previous = low
    for i, step in enumerate(steps, 1):
        d = step.display
        sites = Counter(row[0] for row in d.rows)
        moves = tuple((d.low[k]-previous[k]) % 256 for k in (0x9CB, 0x9CC))
        require(moves == (int(not step.posted), int(i >= 240 and not step.posted)) ==
                (sites[0x8108], sites[0x9C54]), f"Unexpected scheduler or logic at {i}")
        require(sites[0xDD59] == int(i >= 75 and not step.posted) and
                sites[0x812E] == int(i == len(steps) or not steps[i].posted), f"Unexpected gate release at {i}")
        if 38 <= i <= 74:
            for j, (base, end, stride) in enumerate(POOLS):
                pools[j] += sum(bool(d.low[pos]) for pos in range(base, end, stride))
        if step.posted:
            if not gaps or gaps[-1][1] != i-1:
                gaps.append([i, i])
            gaps[-1][1] = i
        previous = d.low
    rows = [(d.phase.display, r[0], r[1]-d.phase.origin) for d in phases for r in d.rows]
    visits = Counter(point(pc) for i, pc, t in rows)
    dma = Counter(point(t[0]) for s in steps for t in s.transfers)
    vectors = Counter(point(d.vector) for d in phases)
    decisions = [carry.decision(a, b) for a, b in zip(steps, steps[1:])
                 if a.acceptance and (b.display.phase.display in (16, 28, 39, 70, 74) or b.display.phase.display > 74)]
    require([i for i, pc, _ in rows if pc == 0x8131] ==
            [i+(i == 832) for i, pc, _ in rows if pc == 0x812E], "Changed scheduler continuation")
    monitors = (0x04DA79, 0x04DA70, 0x04DA73, 0x8431, 0x84B3, 0x84BB)
    boundary = [[i, point(pc), t] for i, pc, t in rows if pc in monitors]
    next_pc, offset = phases[-1].following
    result = dict(schema=1, case="P04", game="X3 USA", route="BC", inputs=len(steps),
                  origin=phases[0].phase.origin, initial=[point(saved[0]), point(saved[1]), saved[2]],
                  first=[point(phases[0].vector), rows[0][2]], following=[point(next_pc), offset],
                  fit=fit, initialClock=ctrl.start.seed.clock, firstPulse=ctrl.start.first_pulse,
                  requests=ctrl.requests, counters={point(k): v for k, v in sorted(ctrl.counts.items())},
                  detail=clocks, entries=boundary, callbacks=len(rows), sites=dict(sorted(visits.items())),
                  vectors=dict(sorted(vectors.items())), transfers=dma.total(), strobeSites=dict(sorted(dma.items())),
                  dmaBytes=sum(sum(d.sizes) for d in phases), ports=ports, pending=gaps,
                  suspend=[i for i, pc, _ in rows if pc == 0x819E], checks=decisions,
                  lowBytes=len(low)*(len(steps)+1), images=len(capture.screens("BC")), middlePools=pools)
    result["allSix"] = covered(result)
    return result


def evidence(pair, root, phase_path, counts_path):
    image = fp.asm.load_game("X3")
    archive = root/scenes.BEGIN/"source.bk2"
    start = restore(image, rx.read_verified_state(archive, scenes.SCENES[scenes.BEGIN][2]))[4]
    fit = calibration(start, phase_path)
    prediction = replay(image, archive, fit["tick"])
    detail = compare_clocks(prediction[2], prediction[3], phase_path, counts_path)
    return describe(prediction, fit, detail, compare(prediction, pair, root))


def verify(data):
    require((data["schema"], data["case"], data["game"], data["route"], data["inputs"]) ==
            (1, "P04", "X3 USA", "BC", 1354), "Unexpected route or length")
    require(data["initial"] == ["00B807", "00B806", 2] and data["first"] == ["00B779", 116] and
            data["following"] == ["008106", 122] and data["origin"] == 4028536452 and data["initialClock"] == 1185881384 and
            data["firstPulse"] == 13945, "Different CPU fetch, timer or seed")
    seed = rx.Seed(data["origin"], 1, 0, 0, clk.CPU_HZ, 2050560, data["initialClock"])
    start = modes.Start(seed, (), data["firstPulse"], 64*256)
    base = clk.Phase(1, seed.origin, False)
    fit = data["fit"]
    require(fit == calibrate(start, base.at(38), fit["offsets"]) and fit["tick"] == 1284051 and
            fit["bounds"] == [1284035, 1284060] and fit["sizes"] == [25, 3, 1], "Changed first acknowledgement")
    require(data["requests"] == [[249, 38, None, None, 924, 207278], [249, 44, 3, 0, 387, 86553],
                                 [249, 50, 3, 0, 387, 86581], [249, 68, 3, 0, 387, 86562],
                                 [250, 69, 3, 0, 316, 86624]], "Changed waits or receiver schedule")
    require(data["counters"] == {"008422": 2401, "00842A": 2401, "008431": 5, "008450": 163080,
                                 "008458": 13144, "008460": 178, "0084A9": 17, "0084AC": 363, "0084BB": 5}
            and data["detail"] == [2940, 52147, 202447], "Changed control totals")
    require(data["entries"][:3] == [[27, "04DA79", 352740], [28, "04DA70", 26842], [28, "04DA73", 26872]]
            and data["entries"][3:] == [row for ready, a, done, b in
              ((38, 227134, 44, 55812), (44, 146136, 50, 190488), (50, 280812, 68, 114714),
               (68, 205038, 69, 308402), (70, 41534, 74, 54992))
              for row in ([ready, "008431", a], [done, "0084B3", b], [done, "0084BB", b+78])],
            "Different write, ready, or return boundary")
    late = (538, 878, 881, 884, 887, 891, 895)
    require(data["pending"] == [[28, 28], [39, 74]]+[[i, i] for i in late] and
            data["suspend"] == [1, 2, 5, 8, 9, 10, 15, 16, 17, 22], "Different post or worker admission")
    expected = dict.fromkeys(origin.NMI, 1354)
    expected.update(dict.fromkeys((0x8108, 0x812E, 0x8131), 1310))
    expected.update(dict.fromkeys((0xDD59, 0x038DAE, 0x038DEC, 0x038DF0, 0x7E26C8, 0x7E26F4), 1273))
    expected.update({0x8148: 7, 0x8159: 1356, 0x817F: 1346, 0x8189: 1616, 0x819E: 10, 0x81A0: 10,
                     0x8415: 2401, 0x8431: 5, 0x84B3: 5, 0x84BB: 5, 0x9987: 1282, 0x998C: 1283,
                     0x9C54: 1108, 0xB1FC: 1, 0xB730: 4, 0xB816: 5, 0x04DA70: 1, 0x04DA73: 1, 0x04DA79: 1})
    require(data["sites"] == {carry.point(pc): n for pc, n in expected.items()} and
            data["callbacks"] == sum(expected.values()) == 27431, "Different callback count")
    require(data["strobeSites"] == {"7E2076": 1310, "7E2096": 376, "7E20B9": 8, "7E2270": 583,
                                   "7E249A": 1232} and (data["dmaBytes"], data["transfers"], data["ports"]) ==
            (1197920, 3509, 13148), "Changed DMA lengths or HDMA writes")
    require(data["lowBytes"] == 1355*scenes.SIZE and data["images"] == len(capture.screens("BC")) == 44 and
            data["middlePools"] == [0, 0, 0, 0, 0, 0, 0, 74, 0], "Changed observation scope")
    checks = data["checks"]
    require([w["display"] for w in checks] == [16, 28, 39, 70, 74, 538, 833, *late[1:]],
            "Wrong interruption order")
    for w in checks:
        i = w["display"]
        _, left, right = w["sample"]
        pc, begin, test, finish = w["interrupt"]
        require(left < 0 <= right and begin < test < finish and test >= 6 and
                origin.stamp(base.at(i), finish+94) == base.at(i).origin+w["entry"] and
                w["entry"] < w["returnTime"] and w["atH0"] == 255*(i != 16) and
                w["atVector"] == 255*(i not in (16, 833)) and w["player"] == int(i == 833) and
                bool(w["transferBytes"]) == (i in (16, 833)), "Invalid post or sampling interval")
    require(checks[0]["interrupt"] == ["008189", 2, 26, 34] and checks[1]["sample"] == ["008807", -8, 8]
            and checks[1]["interrupt"] == ["04DA73", 26072, 26108, 26116] and
            checks[1]["entry"] == 27010 and checks[1]["waits"] == 0 and
            checks[6]["interrupt"] == ["00812E", -16, 8, 16] and checks[6]["transferBytes"] == 1344,
            "Lost a masked or late acknowledgement")
    from native_x3_catfish_tasks import INTERRUPTS
    from native_x3_catfish_opening import OPENING
    expected_returns = Counter(carry.point(v.pc) for v in OPENING.values())
    expected_returns.update(carry.point(v.pc) for v in INTERRUPTS[scenes.BEGIN].values())
    expected_returns.update({"008103": 560, "008106": 739, "008131": 1, "008427": 1,
                             "008450": 12, "008453": 22, "008455": 1})
    require(data["vectors"] == dict(expected_returns) and expected_returns.total() == 1354,
            "Changed interrupt targets")
    for w in checks:
        i = w["display"]
        if i in INTERRUPTS[scenes.BEGIN]:
            v = INTERRUPTS[scenes.BEGIN][i]
            require([w["saved"], w["status"]] == [carry.point(v.pc), v.status], "Different active return")
    require(data["allSix"] == covered(data) == dict(inputs=11449, lowBytes=93839360, callbacks=206409,
                                                    dispatches=11376, player=11162, images=227),
            "Different six-route totals")


def render(data):
    verify(data)
    checks = data["checks"]
    table = "\n".join(f"| {w['display']} | {w['sample'][0]} | {w['interrupt'][0]} | {w['interrupt'][2]} | "
                      f"{w['saved']} | {w['status']:02X} | {w['entry']:,} | {w['waits']} | {w['player']} |"
                      for w in checks)
    requests = "\n".join(f"| {start} | ${mode:02X} | {delay:,} | {count} | {a[0]} +{a[2]:,} | {b[0]} +{b[2]:,} |"
                         for row, a, b in zip(data["requests"], data["entries"][3::3], data["entries"][5::3],
                                              strict=True)
                         for mode, start, _, _, count, delay in [row])
    return f"""# P04 · X3 USA · Catfish Begin from an interrupted decoder

**1,354 inputs, 1,310 scheduler passes, 1,108 player calls.** The
[earlier two ranges](../native-x3-catfish-complete/README.md) meet
without reloading observation 74. The CPU now reproduces all 8,192
low-WRAM bytes at each of the 37 intermediate observations. This
adds 303,104 byte comparisons and 74 occupied effect records. The
only external timing parameter is the first device acknowledgement,
calibrated on input 38. See the exact scope below.

## Restore the running task

At the saved V225 H0, the CPU counter is 4,028,536,452. The Waterbox
thread is two master clocks into the slow fetch of `JMP $B779` at
$00:B806, ROM $003806. PC has advanced to $B807 and MAR still holds
$B806. Verify the pinned thread stack and both independent device
clock phases. D=0, DBR=$7F, S=$02BE, A=$0350, X=$0CC9, Y=$B4E9,
P=$24, M8/X16. Of 24 clocks, 22 remain. The test before the final
read is at +14. Stack $B779 and P. The vector reaches $7E:2000 at
+116 with S=$02BA. Restarting the fetch shifts the clock by two.

The [decoder](../native-code/x3/x3-resource-worker.md) owns descriptor
$60. Validate the four saved returns on the [other stack](../native-x3-catfish-opening/README.md).
The worker yields via $819E at 1, 2, 5, 8, 9, 10, 15, 16, 17 and
22. These interrupts all allow a new scheduler pass. At 16 the BIT
at $8189 finishes reading the old zero before the vector writes $FF.
RTI resumes at BMI with the saved flags. The next test can see the post.

## Blank before enabling the display

The earlier memory match before the fourth push at $87F2 was one
compatible stop. The CPU clock places the sampling boundary inside
$8807, before that fourth push. The third counter value, 2, remains
at $0137. The clock resolves the ambiguity between writes. Use the
[blanking routine](../native-code/x3/x3-shared-0087d7.md) with
byte A and indexes. The file offsets in bank $04 are $025A79
and $025A70. In bank zero subtract $8000.

```asm
04:DA79  STA $4200    ; input 27, write bit 0 of the shadow, disable NMI
04:DA7C  RTL          ; return to the blanking task
00:87DB  STZ $420C    ; one HDMA control outside the regular vector
                      ; run the two VRAM passes, eight words per countdown
00:8807  LDX #$07     ; fetch starts 8 clocks before H0 of 28
                      ; the remaining writes finish under the mask
04:DA70  STA $4200    ; +26,842 including refresh, set bit 7
04:DA73  RTL          ; first accept, effective test +26,108 before refresh
00:8823  RTS          ; saved continuation, executed after RTI
```

The extra $420C strobe is 98 clocks after the first STA starts.
At 28 allow 26,116 CPU clocks through RTL, 94 to enter, and 20
refresh periods of 40. The vector arrives at +27,010. Automatic pad
read is already complete. The pending post blocks transfer, and
the interrupted task clears it. A new pass starts on 29.

## Derive the waits from one measured response

The [CPU control path](../native-code/x3/x3-shared-00850f.md) starts
with the retained byte at $2142 matching $7E:FFFE. The previous high
echo at $2141 is already $BB. Use D=0, DBR=$06 and word indexes.
The accumulator alternates between bytes and words.

```asm
8415  LDA $02        ; byte mode, compare $F9 then $FA
8422  STA $2140      ; request, low write at +30
8425  REP #$20
8427  LDA #$BBAA
842A  CMP $2140      ; low read at +26, high at +32
842D  SEP #$20       ; preserve Z
842F  BNE $8415      ; 218 clocks per failed $F9, 250 for $FA
8431  LDA #$CC       ; start the header path
                      ; $10..12 pointer, Y offset, X word count
84A9  STA $2140      ; low token, overflow holds nonzero count
84AC  CMP $2140
84AF  BNE $84AC      ; 52 clocks on inequality
84B1  BVS $8435      ; nonempty, prime without a previous-byte poll
                      ; later iterations use $8450, last uses $8460
84B3  SEP #$30       ; empty, truncate indexes
84B5  LDA #$01
84B7  STA $7EFFFE    ; expected value for the next request
84BB  RTS
```

The pointer rolls over at each 32 KiB bank boundary. The control tests
use lengths, flags and clocks. No payload is logged. The saved device
is in its ordinary loop at $046D. Work before the first mode change
is still unresolved. The [short capture](../../../tools/parity/linux_x3_catfish_phase.py)
records only execution addresses and master clocks. Use the last
failure and first success of the three tests below. All positions
are opcode times relative to H0 of 38, including refresh.

| Test | Write | Failure | Success | Possible first response ticks |
| --- | ---: | ---: | ---: | ---: |
| $842A | repeated | 226,802 | 227,060 | 25 |
| $84AC | 227,812 | 228,558 | 228,610 | 3 |
| $8450 | 228,842 | 229,372 | 229,424 | 1 |

Remove refresh before adding the bus offset, then restore stalls.
Let C=21,477,272 and S=2,050,560. Express a CPU strobe as elapsed
master clocks from the archive times S. The device publishes at
`1,185,881,384 − 2S + nC`. At equality the CPU still reads the previous
value. Thus the first comparison pair admits 1,284,035 through
1,284,059 inclusive. The high publication follows 14 ticks later.
The first header samples after seven more ticks, repeats every 20,
then responds 73 ticks later. For the first word use 15, 16 and 49.
The header leaves 1,284,051–1,284,053. The word leaves **1,284,051**.
Advancing the last success by two clocks excludes every candidate.
Delaying it by 14 leaves more than one.
This is a fit using eight opcode times. Do not use it as an initial
constant in the engine or count these timing points as an independent
prediction.

After that use the [X2 mode clock](p01-moth-modes.md) with timer
zero initially 13,945 ticks from the pulse, recurring every 16,384.
There are three empty loops and zero split-read retries on each of
the four later requests. For ordinary words take the first poll at
or after the write, starting seven ticks after the previous echo at
intervals of 16. Allow 65 ticks, four extra on the low counter wrap.
A terminal header costs 129 instead of 65. A subsequent nonterminal
header adds 20. The CPU handler can interrupt any poll. The device
clock keeps advancing.

| Start | Mode | First write to low response, floor | Tests | $8431 | $84BB |
| ---: | --- | ---: | ---: | --- | --- |
{requests}

The fifth request passes through vector 70 between the width change
and the immediate load. Across the five requests there are 2,401
mode comparisons, 363 header checks, 13,144 word strobes, 163,080
ordinary comparisons and 178 final comparisons. The 2,940 time
observations on 38 include the calibration. On 39–74 the
[earlier grouped trace](../native-x3-catfish-wait/README.md) now
serves only as a check. All 52,147 groups agree on site, count, first
and last clock, covering 202,447 visits. The final return runs on 74,
acknowledging the pass started on 38. The first $DD59 call is on 75.
The first $9C54 is on 240.

## Sample before choosing the next player call

Selected boundaries include every live gameplay interruption. H0 PC
crosses the sampling boundary. Test excludes refresh. Entry includes
it. P is hexadecimal. Waits count failed automatic pad tests.

| Input | H0 PC | Accept PC | Test | Return | P | Entry | Waits | Player |
| ---: | --- | --- | ---: | --- | --- | ---: | ---: | ---: |
{table}

At **833** the sample following input 832 still has $09CE=$FF.
The $812E clear straddles H0, from −16 to +16. Its test at +8
accepts NMI. The vector sees zero, transfers 1,344 bytes and posts
fresh work. $8131 occurs twice on 833, first with the new $FF, then
after a fresh dispatch and clear. Counting that continuation as a
second input would double the player update. Holding X because of
the sampled $FF would lose it. The seven live holds are 538, 878,
881, 884, 887, 891 and 895. At 878 the CX4 mask defers the vector
until +11,188. No new player update runs on any of the seven.

## Scope of the comparison

The [receipt](p04-catfish-begin.json) checks {data["callbacks"]:,} CPU
events, {data["transfers"]:,} DMA starts carrying {data["dmaBytes"]:,} bytes,
{data["ports"]:,} observed transfer and control writes and
{data["lowBytes"]:,} low-WRAM byte comparisons including the origin.
The paired muted BizHawk 2.11 BSNESv115+ runs agree on {data["images"]}
image checkpoints. Each produced one Waterbox hash warning and two
X11 BadMatch warnings.

Together with [Frost Shield](p02-frost-complete.md), [Heart Tank](p04-catfish-heart.md),
[Neons](p04-catfish-neons.md), [the climb](p04-catfish-climb.md) and
[Tornado Fang](p04-tornado-full.md), this covers all 11,449 transitions
and six initial samples. There are 93,839,360 low-WRAM byte comparisons,
206,409 main CPU events, 11,376 dispatches, 11,162 player visits and
227 image checkpoints. The totals exclude overlapping detailed
captures. Five paths run from the private archive alone with the
accepted X3 ROM. Begin requires the one fitted phase. Images compare
two emulator modes. Independent startup timing, unobserved memory,
managed behavior and Windows pixels remain open.

## Reproduction

Use Python 3.14 and Pillow. Keep all captures, recordings, firmware,
images and emulator files private. The reference root must hold the
original Begin archive and prior low-WRAM stream. Set
`XSHARP_TEST_X3_BEGIN_CLOCKS` to the parent of the two prior
`xc3count` runs. See [the grouped observer](../native-x3-catfish-wait/README.md#reproducing-the-checks).

```sh
for mode in normal paused-a
do
  python -B tools/parity/linux_x3_catfish_full.py --key BC --mode "$mode" \\
    --base "$XSHARP_TEST_X3_CATFISH_END" --movie "$BEGIN_MOVIE" \\
    --emulator "$BIZHAWK" --image "$XSHARP_TEST_ROM_X3" --firmware "$CX4"
  python -B tools/parity/linux_x3_catfish_phase.py --mode "$mode" \\
    --base "$XSHARP_TEST_X3_BEGIN_PHASE" --movie "$BEGIN_MOVIE" \\
    --emulator "$BIZHAWK" --image "$XSHARP_TEST_ROM_X3" --firmware "$CX4"
done
python -B tools/parity/native_x3_catfish_begin.py --write \\
  --pair "$XSHARP_TEST_X3_CATFISH_END" --reference-dir "$XSHARP_TEST_X3_CAPTURES" \\
  --phase "$XSHARP_TEST_X3_BEGIN_PHASE" --counts "$XSHARP_TEST_X3_BEGIN_CLOCKS"
python -B tools/parity/test_x3_catfish_begin.py
```

Without arguments the generator checks the aggregate files offline.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("pair", "reference-dir", "phase", "counts"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    paths = args.pair, args.reference_dir, args.phase, args.counts
    if any(paths) or args.write:
        require(all(paths), "Supply all four private roots")
        data = evidence(*paths)
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    page = render(data)
    for suffix, content in ((".md", page), (".json", json.dumps(data, indent=2)+"\n")):
        path = DEST.with_suffix(suffix)
        if args.write:
            path.write_text(content, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == content, f"Stale {path.name}")
    print("Verified P04 Catfish Begin with one calibrated response.")


if __name__ == "__main__":
    main()
