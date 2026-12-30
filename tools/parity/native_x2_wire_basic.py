"""P04 and B90. Follow Basic Movements through the double column crossing and first lost update."""

import argparse
from collections import Counter
import json
from pathlib import Path

from linux_movie_audit import require
from native_x3_poll_clock import Phase
import native_x2_moth_capsule as capsule
import native_x2_moth_full as full
import native_x2_wire_seed as wire

game, slope, moth, cx = wire.game, wire.slope, wire.moth, wire.reach.cx
DEST = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/p04-wire-basic"
BAND, EARLY, CROSS, HOLD, STOP = 1890, 1993, 2005, 2006, 2008
FRONT, BACK = 0x2800, 0xA600
OWNER, ORB = wire.OWNER, 0x0D98
WATCH = frozenset((0xB3A9, 0xB3B7, 0xB3C3, 0xB3CB, 0xDE07, 0xDEFC, 0xCF2C, 0xCF2F, 0xCF39,
                   0x01F1BB, 0xF7DA, 0x07F6C9, 0xF758, 0xCF3C, 0xD36D, 0x7E2680))
MATCH = {0x01F1BB: 0x1858, 0xF7DA: 0x1858, 0xF758: OWNER}
BANDS = frozenset((0x07F7A2, 0x07F7BD, 0x07FD92, 0x07F7E9, 0x07F802))


def requests(phase):
    """Set up two indirect channels. Both reload on the same visible lines."""
    first = 37*1324-4*phase.odd
    yield first+12+(phase.origin+first) % 8, 56
    for y in range(224):
        cost = 80 if y == 223 else 88 if y % 32 == 31 else 56
        yield first+1324*y+1064, cost


class WeatherScan(capsule.GigaScan):
    """Both mode-two channels send a two-byte word per line. Ignore the contents."""

    def __init__(self, p, phase, start, enabled):
        require(enabled == 0x30, "Unexpected channel mask")
        self.p, self.phase, self.at = p, phase, start
        self.window = True
        self.index = self.total = 0
        self.pending = False
        self.mode = self.channels = 2
        self.requests = list(requests(phase))


def queue(p):
    head = p.byte(0x7FCDA0)
    require(head < 16, "Unexpected queue head")
    return [p.word(wire.TIMER), p.byte(0x7FCDA2), p.byte(0x7FCD90+head)]


class BasicTrace(capsule.GigaTrace):
    moves = (*wire.reach.MOVES, 0x07F8C6, 0x07F8D2)

    @staticmethod
    def final_cycle(op, mode, cycles):
        # $00:811A reads a byte immediate with a final slow bus cycle.
        if (op, mode, cycles) == ("ADC", "m", 16):
            return 8, False
        return capsule.GigaTrace.final_cycle(op, mode, cycles)

    def append(self, pc):
        p = self.p
        if pc == full.RESTART and full.fresh_stack(p):
            p.replaced.append(p.display)
        if pc in BANDS and BAND <= p.display < BAND+4:
            p.selection.append([p.display, pc, p.d, p.word(0x09DD), p.byte(OWNER+16), p.a & 255,
                                p.x, p.word(wire.TIMER), p.byte(0x7FCDA0), p.byte(0x7FCDA1)])
        if self.edge is not None and EARLY <= p.display <= STOP and pc in WATCH and MATCH.get(pc, p.d) == p.d:
            phase = p.origin.at(p.display)
            usable = game.hold.WINDOW-4*phase.odd+self.elapsed-self.edge
            at = cx.stamp(phase, usable)
            stalls = p.scan.total if p.scan else 0
            p.steps.append([p.display, pc, at, usable-stalls, stalls, p.word(0x09D6), p.word(0xA6)])
            if pc == 0xB3C3:
                base, prev, now = (p.word(a) for a in (0x1FE8, 0x1FE4, 0x1FE0))
                y, old_y = (p.word(a) for a in (0x1FE2, 0x1FE6))
                require(base in (FRONT, BACK) and p.undo is None, "Unexpected camera layer")
                p.layers.append([p.display, base, prev, old_y, now, y])
                if p.display == CROSS and base in p.suppress:
                    # Keep live camera tracking intact. Alter only the
                    # previous comparison operand until the Y gate.
                    p.undo = prev
                    p.put(0x1FE4, now, 2)
            elif pc == 0xB3CB and p.undo is not None:
                p.put(0x1FE4, p.undo, 2)
                p.undo = None
            elif pc == 0xCF2F:
                p.callsites.append([p.display, p.byte(0x09DA), p.word(0x09DD), p.word(0x09D6),
                                    p.byte(0xE9), p.byte(0xEB), p.byte(0xEC), *queue(p),
                                    int(bool(p.byte(0xC4))), int(bool(p.byte(0x8DF))), p.byte(0x09CC)])
                if p.observe is not None:
                    p.observe(p, phase, at)
        super().append(pc)


class Basic(capsule.Capsule):
    map_stage = 2
    scan_type = WeatherScan

    def __init__(self, image, low, high, registers):
        super().__init__(image, low, high, registers)
        self.reset_log()
        self.trace = BasicTrace(self, None)

    def reset_log(self):
        self.undo = self.observe = None
        self.drop_mask = False
        self.suppress = ()
        self.replaced, self.selection, self.layers, self.steps, self.callsites = [], [], [], [], []

    def window(self, phase, start, target):
        """A resumed command can finish before HDMA setup on a field with a short line."""
        if phase.odd and start < 16*1324 and target == cx.RETURN and self.pc != moth.ADMIT:
            scan, self.scan = self.scan, None
            result = super().execute(phase, start, target)
            require(result[1] < scan.requests[0][0] and result[3], "Early command crossed HDMA setup")
            scan.at = result[1]
            self.scan = scan
            return result
        return super().window(phase, start, target)

    def transfers(self, phase, offset):
        changes = {a & 65535: v for a, v in self.writes if 0x064200 <= a < 0x064380}
        self.dma_ports.update(changes)
        ports = self.dma_ports
        self.enabled = ports.get(0x420C, 0)
        if self.enabled:
            for base, port, address in ((0x4350, 0x0D, 0x0916), (0x4340, 0x0F, 0x0936)):
                require([ports[base+i] for i in (0, 1, 2, 3, 4, 7)] == [0x42, port, address & 255, 9, 0, 0x7F],
                        "Unexpected scroll transfer")
                require([self.byte(address+3*i) for i in range(8)] == [0xA0]*7+[0], "Different row counts")
        if self.drop_mask and phase.display == HOLD:
            require(0x420C not in changes and self.enabled == 0x30, "Expected no new HDMA mask")
            self.enabled = 0
        return game.Game.transfers(self, phase, offset)


def state(row):
    low = row.low

    def value(address, width):
        return int.from_bytes(low[address:address+width], "little", signed=True)

    return [value(0x09DC, 3), value(0x09DF, 3), value(0x09F2, 2), value(0x09F4, 2),
            *slope.positions(low)[2:], slope.word(low, 0x09D6), low[0x09CB], low[0x09CC], low[0x09CE],
            low[OWNER+2], low[OWNER+3], low[0x1F53]]


def band(p, previous, pads, suppress, preselect):
    """Suppress only the first reservation or change only the remembered region."""
    require(previous.phase.display == BAND-1 and p.word(ORB) == 1 and p.word(ORB+10) == 0x20 and
            p.word(ORB+12) == 0xFA2A and p.byte(0x7EFA2A) == 1 and p.byte(OWNER+16) == 3 and
            p.word(wire.TIMER) == 490, "Different reservation or prior band")
    other = wire.fork(p)
    other.observe = None
    if suppress:
        other.put(ORB, 0)
    if preselect:
        other.put(OWNER+16, 6)
    records, fields = [], []
    for row in game.advance(other, previous.phase.at(BAND), *wire.after(previous), pads):
        require(row.command and not row.edge, "Unfinished band control")
        records.append([row.phase.display, *slope.positions(row.low)[:2], other.word(0x09D6),
                        other.byte(ORB), other.byte(ORB+1), other.byte(ORB+39), other.byte(0x7EFA2A),
                        *wire.climate_seed(other), other.byte(OWNER+2), other.byte(OWNER+3),
                        other.byte(0x7FCD91), row.command.count, row.command.entry])
        fields.append(row)
    return dict(suppress=suppress, preselect=preselect, visits=other.selection, rows=records), fields


def inline_steps(p, i):
    result = {}
    for display, pc, *readings in p.steps:
        if i == display:
            require(pc not in result or pc in (0xB3C3, 0xB3CB), "Ambiguous timing point")
            result[pc] = readings
    return result


def layers(p, i):
    steps = inline_steps(p, i)
    results = []
    for display, base, *coords in p.layers:
        if i == display:
            a, b = (0xB3A9, 0xDE07) if base == FRONT else (0xB3B7, 0xDEFC)
            left, right = steps[a], steps[b]
            results.append([base, *coords, right[1]-left[1], right[4]-left[4]])
    return results


def columns(p, previous, pads, suppress=(), *, drop_mask=False):
    require(previous.phase.display == CROSS-1, "Expected the incoming double crossing")
    other = wire.fork(p)
    other.observe = None
    other.suppress, other.drop_mask = suppress, drop_mask
    rows = list(game.advance(other, previous.phase.at(CROSS), *wire.after(previous), pads))
    require(other.undo is None, "Unrestored previous coordinate")
    steps = inline_steps(other, CROSS)
    summaries = []
    for r in rows:
        count = sum(pc == moth.PLAYER for pc, *_ in r.schedule)
        summaries.append(dict(sample=r.phase.display, kind=r.kind, pc=r.pc, end=r.end,
                              edge=list(r.edge) if r.edge else [], player=state(r), calls=count,
                              dma=[len(r.strobes), sum(s[1] for s in r.strobes)],
                              command=r.command.entry if r.command else None))
    windows = [r for r in other.windows if CROSS <= r[0] <= HOLD+1]
    return dict(suppressed=list(suppress), drop_mask=drop_mask, layers=layers(other, CROSS),
                camera=steps[0xCF2F][0], weather=steps[0x07F6C9][0], lists=steps[0xD36D][0],
                rows=summaries, windows=windows), rows


def position(phase, at):
    """The post-camera controls start on a visible line past the previous short-line position."""
    passed, horizontal = divmod(at-phase.origin+4*phase.odd, 1364)
    require(37 <= passed < 262, "Expected a visible post-camera visit")
    return horizontal, passed-37


def windows(p, rows):
    """Join each natural weather handler to the command it actually produced."""
    states = {r.phase.display: r for r in rows}
    visits = []
    for i, action, x, seed, second, fourth, fifth, timer, busy, head, enabled, active, tick in p.callsites:
        step = inline_steps(p, i)
        phase = states[i].phase
        start = step[0xCF2F][0]
        h, line = position(phase, start)
        command = i if states[i].command else i+1
        before, after = step[0x07F6C9], step[0xF758]
        require(step[0xCF2F][3] == before[3] == seed, "RNG changed before weather selection")
        times = [step[a][0] for a in (0xCF39, 0x01F1BB, 0xF7DA, 0x07F6C9)]
        entry = inline_steps(p, command)[cx.ENTRY][0]
        visits.append(dict(sample=i, input=[i+1, start, h, line, action, x, seed, second, fourth, fifth,
                                          enabled, active], queue=[timer, busy, head], logic=tick,
                           checks=[*times, entry], returned=after[0], next_seed=after[3],
                           cpu=after[1]-before[1], hdma=after[2]-before[2], lists=step[0xD36D][0],
                           layers=layers(p, i), command_display=command))
    return visits


def replay(image, root, end, *, observe=None):
    """Advance the unmodified task and fork only at idle returns."""
    require(STOP <= end <= wire.LENGTH[wire.BASIC], "Unexpected Basic Movements length")
    p, phase, pc, offset, pads = wire.begin(image, root, wire.BASIC, task=Basic)
    initial = game.low_wram(p)
    p.origin, p.observe = phase, observe
    rows = []
    for row in game.advance(p, phase, pc, offset, pads[:end]):
        rows.append(row)
        if row.phase.display == BAND-1:
            controls = [band(p, row, pads[BAND-1:BAND+3], skip, prior) for prior in (False, True)
                        for skip in (False, True)]
        if row.phase.display == CROSS-1:
            args = p, row, pads[CROSS-1:HOLD+1]
            tests = [columns(*args), columns(*args, drop_mask=True)]
            tests.extend(columns(*args, remove) for remove in ((FRONT,), (BACK,), (FRONT, BACK)))
    require(controls[0][1] == rows[BAND-1:BAND+3] and tests[0][1] == rows[CROSS-1:HOLD+1],
            "Unmodified controls differ from continuous trajectory")
    tests[1][0]["differences"] = [[k for k, (u, v) in enumerate(zip(a.low, c.low, strict=True)) if u != v]
                                  for a, c in zip(tests[0][1], tests[1][1], strict=True)]
    return p, initial, rows, [r for r, _ in controls], [r for r, _ in tests]


def summary(initial, rows, observed):
    require(initial == observed[0], "Initial sample")
    visits, kinds, edges, previous = Counter(), Counter(), [], initial
    for i, row in enumerate(rows, 1):
        require(row.phase.display == i and row.low == observed[i], f"Unexpected sample at {i}")
        events = Counter(pc for pc, *_ in row.schedule)
        require(events[moth.ADMIT] == (row.low[0x09CB]-previous[0x09CB]) % 256 and
                events[moth.VECTOR] == 1, f"Unexpected admission at {i}")
        if row.edge:
            require(i < len(rows), "Expected a complete continuation")
            next_ = rows[i]
            at, = [t for pc, t, *_ in next_.schedule if pc == moth.VECTOR]
            edges.append([i, *row.edge, next_.pc, at, next_.kind])
        visits.update(events)
        kinds[row.kind] += 1
        previous = row.low
    return dict(inputs=len(rows), bytes=(1+len(rows))*slope.LOW, kinds=dict(kinds), edges=edges,
                admissions=visits[moth.ADMIT], players=visits[moth.PLAYER], commands=visits[cx.ENTRY])


def evidence(image, root, *, observe=None):
    p, initial, rows, bands, tests = replay(image, root, STOP, observe=observe)
    ref = wire.reference(wire.BASIC)
    observed = slope.frames(root, ref)
    data = dict(reference=ref, playback=summary(initial, rows, observed), columns=tests, bands=bands,
                visits=windows(p, rows), carries=p.carries)
    verify(data)
    return data


def check_bands(data):
    live, missing, chosen, both = data["bands"]
    require([(r["suppress"], r["preselect"]) for r in data["bands"]] ==
            [(False, False), (True, False), (False, True), (True, True)], "Different reservation matrix")
    require(live["visits"] == missing["visits"] and not chosen["visits"] and not both["visits"] and
            [r[1] for r in live["visits"]] == [0x07F7A2, 0x07F7BD, 0x07FD92, 0x07F7E9, 0x07F802],
            "Different queue edits")
    for item in data["bands"]:
        rows = item["rows"]
        preselected = item["preselect"]
        require([row[0] for row in rows] == [1890, 1891, 1892, 1893] and
                [row[3] for row in rows] == [47181, 31214, 18595, 35848], "Different band control")
        require([row[8] for row in rows] == ([489, 488, 487, 486] if preselected else [600, 599, 598, 597]) and
                [row[14] for row in rows] == ([1]*4 if preselected else [1, 0, 0, 0]), "Unexpected application")
        for row in rows:
            require(row[4:8] == ([0, 0, 0, 1] if item["suppress"] else [1, 2, 64, 1]) and
                    row[9:11] == ([0, 0] if preselected else [1, 1]) and row[13] == 6 and
                    row[17] == (0 if preselected else 2), "Unexpected receiver or head")
    for original, removed in ((live, missing), (chosen, both)):
        for a, b in zip(original["rows"], removed["rows"], strict=True):
            require(a[:4] == b[:4] and a[7:18] == b[7:18] and a[18] == b[18]+1,
                    "Orb changed the automatic branch")
        require(original["rows"][0][-1]-removed["rows"][0][-1] == 21650, "Different dispatch cost")
    require([r["rows"][0][-1] for r in data["bands"]] == [144706, 123056, 143454, 121804],
            "Different command start")


def check_columns(data):
    live, forgotten, front, back, neither = data["columns"]
    require([(r["suppressed"], r["drop_mask"]) for r in data["columns"]] ==
            [([], False), ([], True), ([FRONT], False), ([BACK], False), ([FRONT, BACK], False)],
            "Different layer controls")
    require([r["camera"] for r in data["columns"]] ==
            [3300442892, 3300442892, 3300411510, 3300411518, 3300380096], "Different camera returns")
    for control in data["columns"]:
        skipped = control["suppressed"]
        a = [1654, 0] if FRONT in skipped else [30596, 136]
        b = [1632, 0] if BACK in skipped else [30574, 136]
        require(control["layers"] == [[FRONT, 368, 784, 367, 784, *a], [BACK, 184, 392, 183, 392, *b]],
                "Different column work")
        rows = control["rows"]
        require([r["sample"] for r in rows] == [CROSS, HOLD, HOLD+1] and
                [r["calls"] for r in rows] == [1, int(bool(skipped)), 1], "Unexpected player cadence")
        require(rows[0]["player"][:9] == [126730, 241464, -376, 0, 367, 784, 7650, 18, 104] and
                rows[0]["player"][9] == (0 if skipped else 255), "Different outgoing player")
        if skipped:
            require(not rows[0]["edge"] and rows[1]["kind"] == "poll" and
                    rows[1]["player"] == live["rows"][2]["player"] and
                    rows[1]["dma"] == ([1, 544] if len(skipped) == 2 else [3, 672]), "Expected an extra step")
        else:
            require(rows[0]["edge"] == [0xD484, 6, 14, 22] and rows[1]["kind"] == "blocked" and
                    rows[1]["pc"] == 0xD485 and rows[1]["dma"] == [0, 0] and rows[1]["command"] == 18952 and
                    rows[1]["player"] == [126730, 241464, -376, 0, 367, 784, 7650, 18, 104, 0, 2, 6, 0] and
                    rows[2]["dma"] == [5, 800], "Different blocked command")
    require(live["rows"][2]["player"] == [126354, 241464, -376, 0, 365, 784, 2886, 19, 105, 0, 0, 0, 0] and
            (live["weather"], live["lists"]) == (3300449490, 3300573706), "Different post-camera state")
    require(live["windows"][:2] == [[CROSS, 225, 15066, 15066], [HOLD, 225, 15026, 0]] and
            forgotten["differences"] == [[], [], [0x02FD]] and
            [r["rows"][2]["pc"] for r in (live, forgotten)] == [0x8100, 0x8103] and
            live["rows"][1]["end"]-forgotten["rows"][1]["end"] == 15026, "Different retained HDMA")


def check_visits(data):
    visits = data["visits"]
    require([r["sample"] for r in visits] == [*range(EARLY, CROSS+1), HOLD+1, STOP], "Unexpected visit list")
    first = Phase(1, 2584063080, False)
    for j, visit in enumerate(visits):
        i = visit["sample"]
        v = visit["input"]
        a, b, c, d, e = visit["checks"]
        end = visit["returned"]
        require(v[0] == i+1 and v[2:4] == list(position(first.at(i), v[1])) and
                visit["logic"] == 92+j and visit["queue"] == [562-j, int(i < STOP), 0],
                "Different phase or queue")
        require(v[1]+54 == a < b < c < d < end < visit["lists"] < e and
                visit["command_display"] == i+int(i == CROSS), "Unordered handlers")
        require(visit["cpu"]+visit["hdma"]+40*[54, 54, 54, 53, 57, 56, 56, 56, 60, 60, 60, 59, 63, 2, 2][j]
                == end-d, "Different weather cost")
        require(first.at(visit["command_display"]).origin < e < first.at(visit["command_display"]+1).origin,
                "Unexpected command display")
        for layer, x, y, current, now, work, length in visit["layers"]:
            reload = (x ^ current) & 8
            require(layer in (FRONT, BACK) and y == now and
                    current == (v[5]-128)//(1 if layer == FRONT else 2) and
                    (work, length) == ((1654 if layer == FRONT else 1632)+28942*bool(reload),
                                       136*bool(reload)), "Different column trigger")
    require([r["sample"] for r in visits if r["layers"][0][6]] == [1994, 1999, 2005] and
            [r["sample"] for r in visits if r["layers"][1][6]] == [1994, 2005], "Different crossing sequence")
    cross = visits[12]
    require(cross["input"] == [2006, 3300442892, 108, 123, 4, 495, 2501, 1, 3, 1, 1, 1] and
            cross["checks"] == [3300442946, 3300448142, 3300448922, 3300449490, 3300601424] and
            (cross["returned"], cross["cpu"], cross["hdma"], cross["next_seed"], cross["lists"]) ==
            (3300535068, 78970, 4088, 7650, 3300573706) and cross["layers"] == data["columns"][0]["layers"],
            "Different outgoing weather pass")


def verify(data):
    require(data["reference"] == wire.reference(wire.BASIC), "Wrong recording")
    require(data["playback"] == dict(inputs=2008, bytes=16457728, kinds=dict(poll=2007, blocked=1),
                                     edges=[[CROSS, 0xD484, 6, 14, 22, 0xD485, 3300582028, "blocked"]],
                                     admissions=2007, players=1865, commands=2007) and
            data["carries"] == [[HOLD, 4, 6, 10]], "Different admission or command count")
    check_bands(data)
    check_columns(data)
    check_visits(data)


def render(data):
    verify(data)
    return """# P04 and B90 · Two camera columns precede the first Basic Movements hold

**Sample 2006 has no player update.** On 2005 the camera passes two
column boundaries together. The weather handler then takes 78,970 CPU
master clocks before accounting for HDMA and refresh. The following
command is still being assembled at the next interrupt. Suppressing
either column comparison in an otherwise identical run leaves time
for a player update on 2006.

The [CPU replay](../../../tools/parity/native_x2_wire_basic.py) starts
from the [archived scheduler and timer](p04-wire-weather.md). It runs
the first 2,008 controller inputs with the local USA image. Across
2,009 samples, all 16,457,728 low-memory bytes agree. The Linux movie
and low-memory hashes also match the independent Basic weather fixture
at `ec8ed7b1`. There are 2,007 admissions and command entries, with
1,865 player visits after the first 142 admissions. No later sample,
timer value or hold label determines the schedule.

## Is the first change caused by the orb?

The stage 02 marker at `$7E:FA2A` reserves body `$0D98` on 1889.
Make four copies after this visit. The first synthetic change clears
only the reservation status, leaving the marker occupied. The second
changes only the remembered region of owner `$1878` from 3 to 6.
The player reaches X=577 on 1890 in all four runs.

| Reservation | Prior region | Timer on 1890 | Light on 1891 | Submissions | Command entry |
| --- | ---: | ---: | ---: | ---: | ---: |
| Present | 3 | 600 | 0 | 3 | 144706 |
| Suppressed | 3 | 600 | 0 | 2 | 123056 |
| Present | 6 | 489 | 1 | 3 | 143454 |
| Suppressed | 6 | 489 | 1 | 2 | 121804 |

Entry is measured from the field origin in usable master clocks,
excluding refresh. The orb adds one submission and delays the command by
21,650 clocks. The four RNG results agree through 1893. With prior
region 3 the automatic selector at `$07:F7A2` sees timer 489 after the
decrement and reloads `$7F:CDB0` to 600. The owner queues action 2.
Prior region 6 removes the queue edit with either orb state. An
initialized orb retains 64 HP in every occupied sample of this test.

## The work before the command

The outgoing visit on 2005 starts the foreground comparison with
X=368→367, Y=784. The second comparison has X=184→183, Y=392.
Both change bit 3 of X. Each appends 136 bytes of queue space. The
controls replace the old X operand `$1FE4` with current X at `$00:B3C3`,
then restore it by `$00:B3CB` before the Y test. Camera movement and
both player inputs are unchanged.

| Omitted comparison | Foreground CPU | Second layer CPU | Earlier `$CF2F` in physical clocks | Player visits on 2006 | DMA bytes on 2006 |
| --- | ---: | ---: | ---: | ---: | ---: |
| None | 30596 | 30574 | 0 | 0 | 0 |
| Foreground | 1654 | 30574 | 31382 | 1 | 672 |
| Second layer | 30596 | 1632 | 31374 | 1 | 672 |
| Both | 1654 | 1632 | 62796 | 1 | 544 |

The intrinsic cost of one column is 28,942 master clocks. Bus stalls
depend on the arrival phase. Two columns also cross together on 1994,
when the weather work takes 67,328 intrinsic clocks. That visit finishes
within its display.

| 2005–2006 boundary | Absolute master clock |
| --- | ---: |
| After camera at `$00:CF2F`, line 123 H108 | 3300442892 |
| Small-object pass at `$00:CF39` | 3300442946 |
| Weather at `$07:F6C9`, timer 550 and RNG 2501 | 3300449490 |
| Return at `$00:F758`, RNG 7650 | 3300535068 |
| Command lists at `$00:D36D` | 3300573706 |
| Line 225 of sample 2006 | 3300581912 |
| Interrupt vector | 3300582028 |
| Command entry at `$7E:2680` | 3300601424 |

The 85,578 clocks inside weather include 4,088 for HDMA and 2,520
for 63 refreshes. The `TAY` at `$00:D484` starts at +6 on line 225,
accepts NMI at +14 and finishes the substituted bus read at +22.
The vector begins at +116. The saved PC is `$D485`. Four submissions
before the split and six after it produce one command. The next player
visit waits until 2007.

During 2006 there is no new write to `$420C`. Retain mask `$30` and
both indirect mode-two streams. Seven runs of 32 lines yield 225
requests including setup. The idle wait spends 15,026 clocks servicing
them. In the synthetic control that forgets the mask, only one low
byte differs on 2007, the return address at `$02FD`. It selects
`$8103` instead of `$8100`.

## What XSharp can already predict

The [compiled control](../../../tools/parity/test_x2_wire_basic.py)
passes the fifteen predicted `$CF2F` inputs from 1993 through 2008 to
`X2SpriteCommandClock.PrepareAfterCamera` at `ec8ed7b1`. It supplies
selected active state, the actual timer and queue flags, a controlled
selector-five rectangle and an empty placement list. On every visit
the pool entry, palette gate entry and return, weather entry and
return, next RNG, weather CPU work, list entry, NMI and command entry
agree. The independently predicted starts and callbacks also agree
with the pinned `X2SpriteSmallPoolTests` and `X2WeatherHandlerTests`.
The clock test begins after the column work. The CPU replay establishes
the incoming phase.

The historical one-step comparison in
`docs/parity/handoff-2026-12-27/metrics.csv` at that revision first
differs on position, camera, RNG, logic and image timer at 2006. Its
first 143 position samples are unavailable. In the native hold, X
stays at 126730 in 1/256 pixels, camera X at 367, RNG at 7650 and
logic at 104. Each column control advances to 126354, 365, 2886 and
105 on 2006, exactly the values reached naturally on 2007. The first
historical velocity and HP differences are later, at 2166 and 2825.
These controls isolate one scheduling decision. They leave the full
engine, later differences and displayed output open.

## Reproduce

Run `python tools/parity/test_x2_wire_basic.py` to check the public
[receipt](p04-wire-basic.json), including altered timing and state
controls. Set `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_SCENE_DIR` for
the private CPU replay. Set `XSHARP_TEST_DEC29_BUILD` to the local
.NET 9 build of `ec8ed7b1` with that source object available for the
historical and compiled comparisons. The runner checks the DLL and
portable PDB pairs and eleven source hashes. The expanded control inputs stay
in memory during the run.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("scenes", type=Path)
    args = parser.parse_args()
    data = evidence(moth.asm.load_game("X2"), args.scenes)
    DEST.with_suffix(".json").write_text(json.dumps(data, indent=2)+"\n", encoding="utf-8")
    DEST.with_suffix(".md").write_text(render(data), encoding="utf-8")


if __name__ == "__main__":
    main()
