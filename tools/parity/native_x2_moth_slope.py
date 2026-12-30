"""P01 and B94. Restore the slope-jumps recording and measure the gap to Pararoid."""

import argparse
from collections import Counter, defaultdict
from hashlib import sha1, sha256
import json
from pathlib import Path
from zipfile import ZipFile

from linux_movie_audit import require
import native_x2_moth_gameplay as game
from native_x3_poll_clock import CPU_HZ, CX4_HZ, RETRY, USABLE, reads, retirement

boot, cx, hold, moth = game.boot, game.cx, game.hold, game.moth
rx, WRAM = boot.rx, boot.modes.WRAM
BASE = game.DEST.parent
DEST = BASE / "p01-moth-slope"
LOW, LAST = 8192, 568
ROUTES = ("begin with neons", "begin with burner", "reaching the capsule", "capsule", "slope jumps")
REACH, CAPSULE, SLOPE = ROUTES[2:]
BODY, ENDS = 0x0D18, 0x10D8
FIXED = (0x0B08, 0x0B28, 0x0AE8)
MARKER = 2976


def references():
    rows = json.loads((BASE.parent / "x23-movies" / "movies.json").read_bytes())
    catalog = {}
    for name in ROUTES:
        row, = [r for r in rows if r["movie"] == f"Moth Stage ({name}).bk2" and r["game"] == "x2"]
        require(row["core"] == "BSNESv115+" and row["stage"] == 1, "Expected the X2 Moth set")
        catalog[name] = row
    require(catalog[SLOPE]["inputs"] == LAST, "Different slope duration")
    return catalog


def directory(root, row):
    return root / Path(row["movie"]).stem


def frames(root, row):
    """Open only the checked low-WRAM recording for this movie."""
    raw = (directory(root, row) / "scene-memory.bin").read_bytes()
    require(len(raw) == LOW*(1+row["inputs"]) and sha256(raw).hexdigest().upper() == row["scene_sha256"],
            "Different or truncated Moth recording")
    return tuple(memoryview(raw)[i:i+LOW] for i in range(0, len(raw), LOW))


def joins(left, right, start=0):
    """Report all matching sample pairs. Position alone does not suffice."""
    seen = defaultdict(list)
    for i, frame in enumerate(left):
        seen[frame[start:]].append(i)
    return [[i, j] for j, frame in enumerate(right) for i in seen.get(frame[start:], ())]


def word(data, addr):
    return data[addr] + 256*data[addr+1]


def positions(frame):
    return [word(frame, a) for a in (0x09DD, 0x09E0, 0x1E5D, 0x1E60)]


def survey(root):
    rows = references()
    seen = [frames(root, row) for row in rows.values()]
    spans = []
    for recording in seen:
        require(not any(f[s] and f[s+10] in (0x12, 0x14, 0x15)
                        for f in recording for s in range(BODY, ENDS, 64)),
                "An enemy slot is already using a Pararoid ID")
        greatest = max(word(f, 0x1E5D) for f in recording)
        spans.append([len(recording), greatest, *positions(recording[-1])])
    matches = [[i, j, joins(seen[i], seen[j]), joins(seen[i], seen[j], 0x09D8)]
               for i, j in ((0, 2), (1, 2), (2, 3), (3, 4))]
    return dict(spans=spans, joins=matches)


def pads(archive, length=LAST):
    with ZipFile(archive) as z:
        lines = z.read("Input Log.txt").decode("utf-8-sig").splitlines()
    require(lines[:2] == ["[Input]", cx.nmi.KEY] and lines[-1] == "[/Input]" and len(lines) == length+3,
            "Unexpected Moth input format")
    return tuple(map(cx.nmi.buttons, lines[2:-1]))


def timing(phase, offset, ticks):
    """Keep the divider remainder on the two scanline synchronizations."""
    require(type(offset) is int and not offset % 2 and offset+4*phase.odd >= 16*USABLE and ticks > 0,
            "Expected the resident command after V240")
    line, page = divmod(offset+4*phase.odd+396, USABLE)
    samples = reads(USABLE-page)
    trigger = page+126+(samples-1)*RETRY-USABLE
    require(90 <= trigger <= 166 and not trigger % 2, "Unexpected page-selection phase")
    boundary = phase.origin+1364*(line+1)-4*phase.odd
    lines, debit = retirement(trigger, ticks, origin=boundary)
    require(line+1+lines < 262+15, "Command crossed a second short-line opportunity")
    return cx.Cost(page, trigger, samples, reads(USABLE*lines-trigger), lines, debit)


def push_sample(low, sp, a, elapsed):
    """A 16-bit PHA or PHY writes high at +22 and low at +30. Writes at H0 have not committed yet."""
    require(1 <= sp < LOW and 0 <= a < 65536 and 22 < elapsed <= 30, "Outside the split word push")
    return low[:sp]+bytes([a >> 8])+low[sp+1:]


class SlopeTrace(game.TraceGame):
    def append(self, pc):
        if pc not in (0xB2EF, 0xB2CD) or self.edge is None or not 22 < self.edge-self.elapsed <= 30:
            return super().append(pc)
        before = self.elapsed
        super().append(pc)
        flag, value = (game.M, self.p.a) if pc == 0xB2EF else (game.X, self.p.y)
        require(not self.p.p & flag and self.elapsed-before == 30 and self.sample is not None,
                "Unexpected stack push at the interrupt edge")
        self.sample = push_sample(self.sample, self.p.s, value, self.edge-before)
        self.p.splits.append([pc, self.p.s, before+22-self.edge, self.elapsed-self.edge])


class Slope(game.Game):
    """Same scheduler and interrupt logic as the Moth entrance, with the active armor slots."""

    def __init__(self, image, low, high, registers):
        hold.MothTask.__init__(self, image, low)
        self._ram.update(high)
        self.saved = {}
        self.splits = []
        self.trace = SlopeTrace(self, None)
        self.a, self.x, self.y, self.p, self.d, self.db, self.s = registers

    def command(self, phase, start):
        tr = self.trace
        count = self.byte(0x6620)
        queued = sum(self.byte(0xE8+i) for i in range(6))
        fixed = sum(bool(self.byte(a) and self.byte(a+14)) for a in FIXED)
        visible = bool(self.byte(0x09E6))
        meters, first, entry = (tr.start[a] for a in (cx.LIST, cx.FIRST, cx.ENTRY))
        require(count == tr.count(0xD42A) == fixed+visible+queued and tr.elapsed-entry == 708,
                "Unexpected fixed or queued submission")
        parts, ticks = game.command_cost(self)
        cost = timing(phase, start+entry, ticks)
        return game.Command(phase.display, count, parts, ticks, first-meters, entry-first, start+entry, cost)


def restore(image, data, route=SLOPE, *, task=Slope):
    """Read the initial CPU, clocks, low WRAM and active event and slot bookkeeping."""
    require(sha1(image).hexdigest() == moth.asm.REVISIONS["X2"], "Unexpected X2 revision")
    require(route in (REACH, CAPSULE, SLOPE), "Unreviewed Moth archive entry")
    operand, final_read = route == REACH, route == CAPSULE
    spans = ((0, LOW), (0xFA00, 0xFE00), (0xFFFE, 0xFFFF), (0x18000, 0x18400), (0x1D000, 0x1D002))
    if final_read:
        # The archive already contains the opened route to the capsule.
        # Compare the foreground against the ROM reconstruction first.
        spans += ((0x2800, 0x9C00),)
    wanted = {addr//rx.PAGE for addr in (rx.CPU, rx.COUNTER, rx.SMP)}
    for a, b in spans:
        wanted.update(range((WRAM+a)//rx.PAGE, (WRAM+b-1)//rx.PAGE+1))
    pages = rx.pages(data, wanted)

    def take(address, size):
        first, start = divmod(address, rx.PAGE)
        last = (address+size-1)//rx.PAGE
        return b"".join(pages[i] for i in range(first, last+1))[start:start+size]

    def field(address, size=1, signed=False):
        return int.from_bytes(take(address, size), "little", signed=signed)

    c = rx.CPU
    origin = field(rx.COUNTER, 8)
    phase = moth.vblank_phase(1, origin)
    clock = rx.Seed(origin, 1, 0, 0, field(c+0x48, 8), field(rx.SMP+0x20, 8), field(rx.SMP+0x28, 8, True))
    require(phase.origin == origin and phase.odd == (route == SLOPE) and (clock.cpu_rate, clock.receiver_rate) == (21477272, 2050560),
            "Different VBlank position or clock rates")
    expected = (0x8103, 0x0609CE) if final_read else (0x8101+operand, 0x8100+operand)
    require((field(c+8, 3), field(c+0x28, 3)) == expected, "Expected the suspended LDA read")
    flags = take(c+25, 8)
    status = sum(bit << i for i, bit in enumerate(flags))
    registers = (field(c+12, 2), field(c+14, 2), field(c+16, 2), status, field(c+22, 2), field(c+24), field(c+20, 2))
    require(max(flags) == 1 and not field(c+33) and registers == (0x100, 255, 0, 0x36, 0, 6, 0x2FF),
            "Expected the waiting CPU in native mode")
    low = take(WRAM, LOW)
    high = {0x7E0000+a+i: b for a, end in spans[1:] for i, b in enumerate(take(WRAM+a, end-a))}
    if final_read:
        foreground = {a: high.pop(a) for a in range(0x7E2800, 0x7E9C00)}
    p = task(image, low, high, registers)
    if final_read:
        p.closed = {a: p.byte(a) for a, value in foreground.items() if value != p.byte(a)}
        require(sorted(p.closed) == [0x7E5D2C + 32*j + x for j in range(5) for x in (0, 2)],
                "Different set of mutable foreground cells")
        p._ram.update(foreground)
    # Check the input map, NMI handler and wrapper against the independent copies.
    boot.check_high(data, {a: p.byte(a) for base, size in ((0x7EFFC0, 6), (0x7E2000, 0x5DE), (0x7E2680, 0x55))
                           for a in range(base, base+size)})
    require(not p.byte(0x09CE) and p.byte(0x1F18) == {REACH: 12, CAPSULE: 13, SLOPE: 3}[route],
            "Unexpected pending post or load selector")
    page = rx.cpu_page(data)
    if operand or final_read:
        require(clock.debt == 4 and int.from_bytes(page[0xED8:0xEE0], "little") == rx.HOST+0x10E977 and
                int.from_bytes(page[0xF28:0xF30], "little") == rx.HOST+0x11EB17,
                "Expected the first half of the suspended read")
        done = (24 if final_read else 8) + clock.debt
        rx.device_phase(data, origin, 0)
    else:
        done = rx.trailing_fetch(page, clock.debt)
        rx.device_phase(data, origin, 8-done)
    # LDA $09CE takes 32 clocks. Its last sample occurs at +24.
    if final_read:
        # The interrupt sample preceded this last read. Loading a zero
        # post makes BEQ take the branch before native entry.
        require(done == 28 and p.p & 2, "Unexpected progress in the last LDA cycle")
        return p, phase, game.ready.IDLE, 32-done+22+94
    require(done in ((12,) if operand else (6, 8)) and 24-done >= 6, "Unexpected progress before the interrupt sample")
    return p, phase, game.ready.BRANCH, 32-done+94


def begin(image, root, route=SLOPE, *, task=Slope):
    row = references()[route]
    archive = directory(root, row) / "recording.bk2"
    data = rx.read_verified_state(archive, row["movie_sha256"])
    return (*restore(image, data, route, task=task), pads(archive, row["inputs"]))


def record(p, initial, rows, observed):
    """Compare every low byte after advancing. Observations never supply later execution state."""
    require(len(observed) == LAST+1 and initial == observed[0], "Unexpected initial WRAM")
    kinds, transfers, commands, meters, totals = (Counter() for _ in range(5))
    edges, marginal, samples = [], [], []
    origin = None
    for i, row in enumerate(rows, 1):
        phase = row.phase
        require(phase.display == i and i <= LAST, "Missing or repeated display")
        if i == 1:
            origin = phase.origin
        require(row.low == observed[i], f"Low WRAM mismatch on display {i}")
        require(row.schedule[0][0] == moth.VECTOR, "Wrong vector site")
        require(sum(site == 0xCEA4 for site, *_ in row.schedule) == 1, "Expected one admitted player visit")
        if i == 323:
            require(row.pc == word(row.low, 0x2FD) == 0x8103, "Wrong PC after the marginal command")
        offset = row.schedule[0][1]-phase.origin
        kinds[row.kind] += 1
        for key, size, _ in row.strobes:
            transfers[key] += 1
            totals["bytes"] += size
        totals["service"] += row.service
        totals["dma"] += row.dma
        totals["callbacks"] += len(row.schedule)
        if row.edge:
            edges.append([i, *row.edge])
        c = row.command
        if c:
            commands[c.count] += 1
            meters[c.meters] += 1
            totals["submissions"] += c.count
            totals["components"] += c.parts
            totals["ticks"] += c.ticks
            totals["retries"] += c.cost.extra//RETRY
            totals["packing"] += c.lists
            if c.cost.debit*CX4_HZ//CPU_HZ == c.ticks:
                marginal.append([i, phase.origin, c.entry, c.ticks, c.cost.trigger, c.cost.lines, c.cost.debit])
        if i in (1, 322, 351, 352, 427, 428, 444, 459, LAST) or row.kind != "poll":
            samples.append([i, row.pc, offset, row.low[0x40], row.low[0x90], row.low[0x1F38],
                            c.count if c else None, c.lists if c else None, row.end])
    require(sum(kinds.values()) == LAST, "Incomplete slope traversal")
    return dict(origin=origin, lowBytes=LOW*(LAST+1), kinds=dict(kinds), transfers=dict(transfers),
                commands=[list(item) for item in sorted(commands.items())],
                meters=[list(item) for item in sorted(meters.items())],
                totals=dict(totals), edges=edges, marginal=marginal, samples=samples, splits=p.splits.copy())


def evidence(image, root):
    p, phase, pc, offset, controls = begin(image, root)
    initial = game.low_wram(p)
    observed = frames(root, references()[SLOPE])
    rows = game.advance(p, phase, pc, offset, controls)
    return dict(survey=survey(root), playback=record(p, initial, rows, observed))


# Display before the vector, sampled instruction, continuation and clocks to the final cycle.
# An accepted implied operation replaces its idle with a read, also eight clocks here.
ACCEPTED = (
    (428, 0xB334, 0xB2A7, 16), (429, 0xB2A7, 0xB2A9, 30), (430, 0xB28B, 0xB28E, 32),
    (433, 0xB2DA, 0xB2DD, 30), (434, 0xB2F4, 0xB2F5, 8), (435, 0xB332, 0xB334, 8),
    (436, 0xB330, 0xB332, 30), (437, 0xB2DA, 0xB2DD, 30), (438, 0xB2D5, 0xB2D7, 16),
    (439, 0xB2F0, 0xB2F1, 8), (440, 0xB2D7, 0xB2DA, 30), (441, 0xB29B, 0xB29D, 40),
    (442, 0xB2F7, 0xB2FB, 40), (449, 0xB30B, 0x8184, 38), (450, 0xB32B, 0xB32D, 8),
    (451, 0xB2E1, 0xB2D7, 16), (452, 0xB2F1, 0xB2F2, 8), (453, 0xB2B3, 0xB2B5, 40),
    (454, 0xB2DE, 0xB2DF, 8),
)


def verify(data):
    spans = data["survey"]["spans"]
    expected = [[797, 0]]
    require([a[0] for a in spans] == [r["inputs"]+1 for r in references().values()] and
            all(a[1]+256 < MARKER for a in spans) and spans[-1] == [569, 2700, 2828, 431, 2700, 256] and
            data["survey"]["joins"] == [[0, 2, [], []], [1, 2, expected, expected],
                                         [2, 3, [], []], [3, 4, [], []]], "Unexpected movie joins")
    item = data["playback"]
    require(item["origin"] == 3502136336 and item["lowBytes"] == LOW*(LAST+1), "Changed capture bounds")
    require(item["kinds"] == {"retained": len(ACCEPTED), "poll": LAST-len(ACCEPTED)} and
            len(item["edges"]) == len(ACCEPTED), "Missing or additional post")
    phase = moth.vblank_phase(1, item["origin"])
    require([r[0] for r in item["marginal"]] == [322, 351, 352], "Changed marginal polls")
    for i, origin, entry, ticks, trigger, lines, debit in item["marginal"]:
        control = phase.at(i)
        cost = timing(control, entry, ticks)
        require(control.origin == origin and (cost.trigger, cost.lines, cost.debit) == (trigger, lines, debit)
                and debit*CX4_HZ//CPU_HZ == ticks, "Unexpected divider result")
    selected = {a[0]: a for a in item["samples"]}
    require(selected[1][1:3] == [0x8103, 120] and selected[1][6:8] == [4, 8718], "Changed first arrival")
    for (i, pc, next_pc, delta), (index, at, start, sampled, end) in zip(ACCEPTED, item["edges"], strict=True):
        require((i, pc) == (index, at) and sampled-start == delta and sampled >= 6 and not sampled % 2
                and end-sampled == (6 if pc in (0xB2D5, 0xB2E1) else 8)
                and selected[i+1][1:3] == [next_pc, 94+end], "Wrong retained interrupt or resume")
    require(item["splits"] == [[0xB2EF, 0x2BE, -2, 6]] and
            selected[440][1:3] == [0xB2F1, 116], "Unexpected partial stack word")
    counts = item["commands"]
    require(sum(n for _, n in counts) == sum(n for _, n in item["meters"]) == LAST and
            sum(c*n for c, n in counts) == item["totals"]["submissions"] and
            item["transfers"]["oam"] == LAST, "Command or transfer totals changed")


def render(data):
    verify(data)
    item = data["playback"]
    survey = data["survey"]
    sums = item["totals"]
    headings = "\n".join(f"| {name} | {n} | {greatest} | {x}, {y} | {cx}, {cy} |"
                         for name, (n, greatest, x, y, cx, cy) in zip(ROUTES, survey["spans"], strict=True))
    samples = {row[0]: row for row in item["samples"]}
    shifts = "\n".join(f"| {i} | `{pc:04X}` | {before} | {poll} | {end} | "
                       f"`{samples[i+1][1]:04X}` | {samples[i+1][2]} |"
                       for i, pc, before, poll, end in item["edges"])
    costs = "\n".join(f"| {i} | {origin:,} | {offset:,} | {ticks:,} | {h} | {lines} | {debit:,} |"
                      for i, origin, offset, ticks, h, lines, debit in item["marginal"])
    return f"""# P01 to B94 • The last recorded Morph Moth approach

The closest recording stops **20 pixels before the camera admits
the first Pararoid**. The [entrance study](p01-moth-gameplay.md)
ends on a different part of the stage. The five archive segments
do not establish a continuous route from the Neons entrance to the
miniboss. The slope jumps movie provides a separate starting point.

## What the recordings cover

| Moth Stage movie | Samples | Max camera X | Last player X, Y | Last camera X, Y |
|---|---:|---:|---:|---:|
{headings}

The [survey](../../../tools/parity/native_x2_moth_slope.py) checks
all {sum(row[0] for row in survey["spans"]):,} samples against the
[recording digests](../x23-movies/movies.json). Across the 15 enemy
slots starting at `$0D18`, no active slot uses ID `$12`, `$14` or
`$15`. The weapon slot at `$10D8` belongs to a different pool.
Testing both beginnings against reaching the capsule, then the
next two pairs in stage order, yields exactly one shared low-WRAM
sample. Burner 797 equals reaching 0. Restricting the comparison
to `$09D8..1FFF` gives the same result.

The [first placement](../native-placements/x2.md) is stage 01 record 62 at `$29:D7FB`, position
(2976, 352). [Rightward admission](../native-code/x2/x2-event-12.md)
checks a change of aligned 32-pixel column at `$00:DC77`, then
adds 256 to the new camera X. Camera X=2700 is still in the
column beginning at 2688. The next column begins at 2720. At
camera Y=256 the band starts at 224 and includes the marker.

## Independent playback through input 568

The [regression](../../../tools/parity/test_x2_moth_slope.py)
matches all **{item["lowBytes"]:,} low-WRAM bytes**, including
the initial sample. The 568 inputs produce {sums["submissions"]:,}
CX4 submissions and {sums["components"]:,} component visits.
The CPU model predicts {sums["retries"]:,} additional status
reads. There are {sum(item["transfers"].values()):,} DMA strobes
carrying {sums["bytes"]:,} bytes. The counts and clocks in the
[receipt](p01-moth-slope.json) are model outputs. This movie has
an independent low-WRAM stream. It supplies no independent beam
or strobe observations.

* Verify the movie before opening its Waterbox state. Use the
  [register layout](p01-moth-boot.md) and read the saved CPU,
  clocks, low WRAM, event links, load bookkeeping at
  `$7F:8000..83FF`, scratch comparison word and acknowledgment.
  Reconstruct the two layers, controller masks and CPU helpers.
  Verify the masks, interrupt handler and command wrapper against
  the archive. The load selector begins at three.
* The saved counter is {item["origin"]:,}, V225 H0 on an odd field.
  The CPU has fetched the opcode of `LDA $09CE` at `$00:8100`.
  Saved PC is `$8101` and the last bus address is `$8100`.
  The two active CPU stack returns at offsets `+$EC8` and
  `+$F28` identify the trailing half of this slow read.
  The [clock debt](p01-moth-receiver.md) is two. Six clocks have
  elapsed. The remaining 26 and the 94-clock vector entry put the
  first interrupt at H120 with return PC `$8103`.
* Follow the [ordinary scheduler](p01-moth-gameplay.md). Before
  controller input 1 the probe has no later register, stack or
  queue state. The first packing pass includes all three eligible
  fixed slots and the player, so `$D36D` to `$7E:2680` takes
  8,718 clocks. Each subsequent pass checks the three activation
  and visibility tests, player visibility and six priority queues.
  Only the predicted state continues from one display to the next.

## A fractional tick changes the next stacked PC

The Hitachi device rate is 20,000,000 Hz. Its signed clock at host
offset `$5AD978` is 4,091,808. The four-clock group is already
charged to this device at the save. Adding (origin + 2) times the
device rate gives zero modulo 21,477,272. Count available ticks as
the difference of the cumulative **ceiling** at two synchronization
times, using the [whole-step endpoints](p02-frost-clock.md).
Equality to the work count still requires another line.

| Display | V225 origin | Command entry | Work ticks | Trigger H | Lines | Master clocks |
|---:|---:|---:|---:|---:|---:|---:|
{costs}

On 322, the endpoints 3,617,066,334 and 3,617,075,880 provide
8,890 ticks. Dropping the incoming fractional progress leaves
8,889. Moving only this divider interval two master clocks later
also gives 8,889. The arithmetic control would wait an eighth line,
requiring 135 command reads instead of 118. The extra 1,326 clocks
would select `$8100` at H110 for 323. Playback selects `$8103`
at H112, consistent with the stacked PC at `$02FD`.

The [compiled control](../../../tools/parity/test_x2_moth_slope_managed.py)
runs `Cx4DeviceTiming.Completion` at these three writes in XSharp
`999a448e`. The absolute line and horizontal position agree. At
each measured tick count it throws `NotSupportedException` asking
for the exact coprocessor phase. Reducing or increasing the work
by one tick gives agreement in all six neighboring controls.
This isolates the device wait after a successful page read. The
compiled control supplies the measured work and does not run the
rest of the stage.

## The unfinished background task

The load selector changes to four on 428. Nineteen interrupts
continue the [resource worker](../native-code/x2/x2-resource-worker.md)
with the next post retained. The CPU has already passed the main
post clear. Every display still admits a player visit. The table
uses the display executing before V225, signed clocks relative to
the next V225 H0 and the upcoming interrupt's return PC and H.
PCs are in bank zero.

| Display | Instruction | Start | Sample | End | Return PC | Vector H |
|---:|---|---:|---:|---:|---|---:|
{shifts}

On 439 the 16-bit `PHA` at `$B2EF` crosses the boundary.
It begins at H−24, pushes the high byte at H−2 and the low byte
at H+6. The H0 sample must include the new high byte at `$02BE`
while preserving the earlier byte at `$02BD`. The CPU completes
both writes. The following `TXA` accepts the interrupt and its
idle becomes a read. The vector on 440 arrives at H116 and
continues at `$B2F1`.

Run `python3 -B tools/parity/native_x2_moth_slope.py` to check this
page and receipt. Use Python 3.14, the approved X2 USA image in
`XSHARP_TEST_ROM_X2` and `--reference-dir ROOT` for the original
five directories. Add `--write` to regenerate both files. Keep
the movie states, RAM samples, ROM and transfer contents private.
The model assumes the ready peripheral and resident device pages
used in the earlier study. No new recordings or rendered output
are required.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--reference-dir", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.reference_dir:
        data = evidence(moth.asm.load_game("X2"), args.reference_dir)
    else:
        require(not args.write, "A private reference directory is required to regenerate")
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    page = render(data)
    for suffix, text in ((".json", json.dumps(data, indent=2)+"\n"), (".md", page)):
        path = DEST.with_suffix(suffix)
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == text, f"Stale {path.name}")
    print("Checked the five X2 Moth recordings and all 569 slope-jump samples.")


if __name__ == "__main__":
    main()
