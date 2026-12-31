"""B405. Trace the Sigma message, burst ownership and stage exit through real X2 action and task scans."""
import argparse
from collections import Counter
from hashlib import sha256
from typing import NamedTuple

import annotated_routines as asm
from managed_field_symbols import source_bytes
import native_dialogue_programs as dialogue
import native_placements as placements
from native_probe import M, X, Probe
from native_x1_factory_chute import address, check, fork, position, sites
import test_x2_crab_rematch as route


DEST = asm.ROOT / "docs/parity/cloud-reviews/b405-sigma-hub.md"
REVISION = "12d90e3ea87b48a14846a9298e24379a6834dbf2"
GATE, MESSAGE = 0x1518, 0x1818
SMALL = range(MESSAGE, 0x1D18, 32)
STATUS = 0x99FB
MODES = {"start": 0x1000, "advance": 0x80, "page": 0}


def copy_hub(p):
    q = fork(p)
    q.keys, q.requests = [], []
    return q


def stack(image, slot):
    return int.from_bytes(asm.read(image, 0x068067 + 2*slot, 2), "little")


def approach(image):
    event = placements.decode_directory(image, placements.DIRECTORIES["X2"])[12][2][11]
    check((event.address, event.kind, event.selector, event.parameter, event.x, event.y)
          == (0x29FD82, 0, 14, 0, 512, 896), "Wrong stage-12 gate")
    p = route.select(image)
    route.start(p)
    for t in range(395):
        route.play(p, route.buttons(0, t))
    check((p.byte(0xD2), p.byte(0x1FB4)) == (14, 1), "First transporter did not reach the hub")
    p.put(0x1FD9, 255)
    _, _, world, tick, _, _ = route.transfer(p)
    check((world, tick, p.byte(0x1FD9), p.word(GATE+10), position(p, GATE), p.byte(GATE+1))
          == ((512, 768, 384, 768), 139, 255, 14, (512, 896), 0), "Hub transfer")
    return p


class ReaderLog(list):
    def __init__(self, p):
        super().__init__()
        self.p = p
        self.reads = []
        self.pulses = 0

    def append(self, pc):
        super().append(pc)
        if pc == 0xE821 and self.p.mode == "page":
            self.p.put(0xA0E, 0x80, 2)
            self.pulses += 1
        if pc == 0xE9B1:
            self.reads.append(self.p.word(0x68) + self.p.y)
            if self.p.mode == "page":
                self.p.put(0xA0E, 0, 2)


class Message(Probe):
    """Interleave the dialogue task after the stage pass using slot three's own SNES stack."""
    def __init__(self, owner, mode):
        super().__init__(owner.image, db=6)
        self._ram = owner._ram
        self.mode = mode
        self.trace = ReaderLog(self)
        self.frames = []
        self.visits = 0

    def _call_stack(self):
        return self.frames

    def admit(self, used):
        self.x = 0x30
        buttons = self.word(0xA0E)
        self.put(0xA0E, MODES[self.mode], 2)
        self.run(0x810A, stop={0x8118}, limit=4000)
        self.put(0xA0E, buttons, 2)
        used.update(self.executed.keys())
        self.visits += 1
        check(self.pc == 0x8118 and self.byte(0x60) in (0, 2), "Worker did not suspend or exit")


class Events(list):
    def __init__(self, p):
        super().__init__()
        self.p = p
        self.draws, self.releases = [], []
        self.slot = self.attempt = self.tick = None
        self.shake = False
        self.seed = None

    def append(self, pc):
        super().append(pc)
        p = self.p
        if pc == 0x2AEFFA:
            self.tick = p.byte(0x09CC)
        elif pc == 0x2AF003:
            self.shake = True
        elif pc == 0x08E10B and p.d == GATE:
            self.seed = p.word(0x09D6)
            check(tuple(p.word(i) for i in range(0, 10, 2)) == (0xFF80, 0xFF80, 255, 255, 1),
                  "Wrong displacement and cadence parameters")
        elif pc in (0x08E119, 0x08E131, 0x08E148) and p.d == GATE:
            self.draws.append(p.a & 255)
        elif pc == 0x08E161 and p.d == GATE:
            self.attempt = p.word(0), p.word(2)
        elif pc == 0x08E0C9 and p.d == GATE:
            self.slot = p.x
        elif pc == 0x01E6BA and p.d in SMALL:
            self.releases.append((p.d, p.byte(p.d+14), p.byte(p.d+15)))


class Row(NamedTuple):
    tick: int
    phase: int
    mask: int
    window: tuple
    task: int
    worker: int
    reads: int
    shake: bool
    seed: int | None
    draws: tuple
    point: tuple
    slot: int
    releases: tuple
    live: tuple
    camera: tuple
    exit: tuple


class Run(NamedTuple):
    rows: dict
    saves: dict
    pulses: int


def scene_pass(p, used):
    route.drain(p)
    p.put(0xA8, 0, 2)
    p.put(0xA0, 0)
    events = p.trace = Events(p)
    route.run(p, stop=(STATUS,))
    used.update(p.executed.keys())
    p.trace = []
    events.p = None
    return events


def step(p, worker, used):
    events = scene_pass(p, used)
    if p.byte(0x60):
        worker.admit(used)
    phase = p.byte(GATE+1)
    live = tuple((s, p.byte(s+14)) for s in SMALL if p.byte(s) and p.byte(s+10) == 2)
    window = (tuple(p.byte(MESSAGE+i) for i in (1, 2, 26, 27))
              if p.byte(MESSAGE) and p.byte(MESSAGE+10) == 42 else ())
    if phase and events.tick is not None:
        even = events.tick % 2 == 0
        check(events.tick == p.byte(0x09CC) and events.shake == (events.tick % 64 == 0), "Wrong gate clock")
        check(len(events.draws) == 2*even + (events.tick % 16 == 0), "Wrong number of local draws")
        check(bool(events.slot) == even and bool(events.attempt) == even, "Lost or unsolicited allocation")
        if even:
            s = events.slot
            check(events.attempt == (384+events.draws[-2], 768+events.draws[-1]) == position(p, s),
                  "Wrong masked displacement")
            check((p.word(s), p.word(s+10), p.byte(s+22)) == (0x101, 0x502, 8), "Wrong newborn")
            check(events.index(0x08E0C9) < events.index(0x01E693), "Missing same-visit update")
    return Row(p.byte(0x09CC), phase, p.byte(0x1F3F), window, p.byte(0x60), worker.visits,
               len(worker.trace.reads), events.shake, events.seed, tuple(events.draws), events.attempt or (),
               events.slot or 0, tuple(events.releases), live, route.world(p)[2:],
               (p.byte(0xD2), p.byte(0x1F36), p.byte(0x1FAE), p.byte(0x1FB4)))


def run(base, mode, used):
    p = copy_hub(base)
    p.s = stack(p.image, 0)
    p.put(0x66, stack(p.image, 3), 2)
    worker = Message(p, mode)
    rows, saves = {}, {}
    for t in range(1300):
        if mode == "start" and t in (24, 25, 26, 52, 117, 332, 333, 334, 335, 337, 369, 377, 398):
            saves[t] = copy_hub(p)
        rows[t] = step(p, worker, used)
        if p.pc == STATUS:
            break
    check(p.pc == STATUS and not worker.frames and not p.byte(0x60), "Missing status frontier")
    profile = dialogue.PROFILES["X2"]
    pointers = dialogue.directory(p.image, profile)
    a, b = pointers[48:50]
    check(worker.trace.reads == list(range(a & 65535, b & 65535)) and b-a == 244,
          "Wrong message extent or actual fetch order")
    worker.trace.p = None
    return Run(rows, saves, worker.trace.pulses)


class Trial(NamedTuple):
    slot: int
    draws: tuple
    point: tuple
    seed: int
    shake: bool


def isolated(start, used, tick, *, free=39, dx=0, dy=0):
    """Hold one message. Reserve the last records only for this isolated gate visit."""
    p = copy_hub(start)
    p.d = GATE
    p.put(0x09CC, tick)
    p.put(GATE+5, p.word(GATE+5)+dx, 2)
    p.put(GATE+8, p.word(GATE+8)+dy, 2)
    for s in SMALL[1+free:]:
        p.put(s, 0x0100, 2)
    e = p.trace = Events(p)
    p.run(0x2AEFC1)
    used.update(p.executed.keys())
    check(p.byte(GATE+1) == 2 and p.byte(0x1F3F) == 128, "Control lost the active window")
    if e.slot:
        check(position(p, e.slot) == e.attempt, "Control allocated the wrong position")
    e.p = None
    return Trial(e.slot or 0, tuple(e.draws), e.attempt or (), p.word(0x09D6), e.shake)


def controls(saves, used):
    # Sample every tick low byte at identical entry state and repeat two
    # boundary attempts with altered origin and capacity.
    clocks = {t: isolated(saves[26], used, t) for t in range(256)}
    pressure = {(t, n): isolated(saves[26], used, t, free=n) for t in (62, 64) for n in (0, 1)}
    offset = isolated(saves[26], used, 62, dx=17, dy=-9)
    # Preserve the stage pass and vary only the incoming low clock at floor contact.
    neighbors = []
    for delta in (-1, 0, 1):
        p = copy_hub(saves[24])
        p.put(0x09CC, p.byte(0x09CC)+delta)
        worker = Message(p, "start")
        neighbors.append([step(p, worker, used) for _ in range(3)])
    return clocks, pressure, offset, neighbors


SOURCES = {
    "XSharp/Engine/Entities/Objects/X2RematchExit.cs":
        "0f7a4b3d20e8a2369cdbc11fe9e0eea907062f6ab606625829827c752bd94f68",
    "XSharp.Tests/X2RematchExitTests.cs":
        "2d61a5d9507b3c3e3c2d72a51f037d5255be445cb234b9c6cf0d7013fe7006aa",
    "tools/parity/test_x2_rematch_clear.py":
        "b6fc7ed4eb5b9162281f6accfa892c1e297030989b19eb0b334f82c977170ac3",
}


def check_host():
    for name, digest in SOURCES.items():
        check(sha256(source_bytes(name, revision=REVISION)).hexdigest() == digest,
              f"Unexpected pinned source {name}")


SITES = (
    (0x2AEFC3, 8, 8, "D=$1518. Index the gate by its byte phase in X."),
    (0x2AEFDE, 8, 8, "Hold the player after admission."),
    (0x2AEFE4, 8, 8, "Request message $30 and return without the burst service."),
    (0x2AEFEC, 8, 8, "N set while the window is busy. Jump directly to the effect block."),
    (0x2AEFF2, 8, 8, "Publish positive completion after the busy bit clears."),
    (0x2AEFF7, 8, 8, "Set variant four. Fall through to the same effect block."),
    (0x2AEFFA, 8, 8, "Phase four enters here on all subsequent gate visits."),
    (0x2AF003, 8, 8, "Every 64 counts request the independent camera effect."),
    (0x2AF00C, 16, 8, "Write −128 to horizontal scratch. Vertical scratch gets the same offset."),
    (0x2AF018, 16, 8, "Store the full low-byte X mask. Y also uses $00FF."),
    (0x2AF024, 16, 8, "Use mask one for the burst clock."),
    (0x2AF029, 8, 8, "Transfer to the common effect producer."),
    (0x08E113, 8, 8, "Z clear skips one extra random draw."),
    (0x08E126, 8, 8, "BIT on $09CC against the supplied mask. Z set admits even ticks."),
    (0x08E12D, 16, 8, "Read the horizontal draw."),
    (0x08E13E, 16, 8, "Add the masked value to gate X minus 128."),
    (0x08E144, 16, 8, "Read the independent vertical draw."),
    (0x08E155, 16, 8, "Add the masked value to gate Y minus 128."),
    (0x08E161, 16, 8, "D remains the gate. Request family eight, selector five."),
    (0x00DA9C, 16, 16, "Test the two-byte header in ascending order."),
    (0x08E0C7, 8, 16, "Z clear leaves the attempt without a record."),
    (0x08E0C9, 8, 16, "X holds the free small slot. Activate its low byte."),
    (0x08E0EB, 16, 16, "Write integer Y in the allocated record."),
    (0x01E693, 8, 8, "D is the newborn. Initialize in this same stage visit."),
    (0x00D86D, 16, 8, "Subtract the current camera Y from the record's Y."),
    (0x00D877, 16, 8, "C clear admits Y differences from −16 through 239."),
    (0x00D87B, 8, 8, "Clear the display latch on a miss."),
    (0x01E6AC, 8, 8, "Z set skips further ticks when prior visibility was zero."),
    (0x01E6B4, 8, 8, "N set on the advanced marker retires the effect."),
    (0x02E62C, 8, 8, "D=$1818. Register the message task after opening."),
    (0x00EA2E, 16, 8, "X=$30, A=$E6B3. Install the slot-three task."),
    (0x008114, 8, 8, "Predecrement the task delay before resuming it."),
    (0x00E9B1, 8, 8, "D=0, DB=$27. Read the next program byte."),
    (0x00815B, 8, 8, "Retire the worker when its program ends."),
    (0x02E63F, 8, 8, "After observing $0060 clear, select closing."),
    (0x02E66E, 8, 8, "Drop bit seven of $1F3F before releasing the message record."),
    (0x00993A, 8, 8, "Stage phase eight begins on positive completion."),
    (0x08B23F, 8, 8, "D=$09D8. The player writes $FF after rising beyond the margin."),
)


def executed(used):
    for pc, m, ix, _ in SITES:
        flags = (M if m == 8 else 0) | (X if ix == 8 else 0)
        check((pc, flags) in used, f"Missing executed width {m}/{ix} at {pc:06X}")


def describe(image):
    base = approach(image)
    used = set()
    runs = {m: run(base, m, used) for m in MODES}
    adjacent = controls(runs["start"].saves, used)
    executed(used)
    return runs, adjacent


def timeline(run):
    rows = run.rows

    def first(condition):
        return next(t for t, v in rows.items() if condition(v))

    return (first(lambda v: v.window), first(lambda v: v.slot), first(lambda v: v.task),
            first(lambda v: v.worker and not v.task), first(lambda v: v.window and v.window[:2] == (1, 4)),
            first(lambda v: v.window and v.window[:2] == (1, 6)), first(lambda v: v.phase == 4), max(rows))


class Stats(NamedTuple):
    total: int
    last: int
    shake: int
    early: tuple
    ordinary: int
    retained: int
    bounds: tuple
    boxes: tuple
    phases: tuple


def distribution(run):
    _, _, worker, closed, _, _, positive, _ = timeline(run)
    births = {t: r.point for t, r in run.rows.items() if r.slot}
    counts = Counter((x >= 512, y >= 896) for x, y in births.values())
    xs, ys = zip(*births.values())
    live, ages = {}, Counter()
    groups = Counter()
    for t, row in run.rows.items():
        if row.slot:
            check(row.slot not in live, "Reallocated a live burst")
            live[row.slot] = t
            groups[(t >= worker) + (t > closed) + (t >= positive)] += 1
        for slot, visibility, marker in row.releases:
            age = t - live.pop(slot)
            ages[age, bool(visibility), bool(marker & 128)] += 1
        check(set(live) == {s for s, _ in row.live}, "Unexpected simultaneous effect")
        for slot, latch in row.live:
            x, y = births[live[slot]]
            accepted = -32 <= x-row.camera[0] < 288 and -16 <= y-row.camera[1] < 240
            check(latch == (0x81 if accepted else 0), "Wrong burst visibility")
    check(set(ages) <= {(1, False, False), (2, False, False), (22, True, True)}, f"Unexpected lifetimes {ages}")
    return Stats(len(births), max(births), sum(r.shake for r in run.rows.values()),
                 (ages[1, False, False], ages[2, False, False]), ages[22, True, True], len(live),
                 (min(xs), max(xs), min(ys), max(ys)),
                 tuple(counts[x, y] for y in (False, True) for x in (False, True)),
                 tuple(groups[i] for i in range(4)))


def clock(runs):
    lines = []
    for mode in MODES:
        case = runs[mode]
        values = " | ".join(map(str, timeline(case)))
        lines.append(f"| {mode} | {values} | {case.rows[max(case.rows)].worker} |")
    return "\n".join(lines)


def counts(runs):
    lines = []
    for mode in MODES:
        d = distribution(runs[mode])
        chunks = " / ".join(map(str, d.phases))
        lines.append(f"| {mode} | {d.total} | {chunks} | {d.last} | {d.shake} | {d.early} | {d.ordinary} "
                     f"| {d.retained} |")
    return "\n".join(lines)


def spread(runs):
    lines = []
    for mode in MODES:
        d = distribution(runs[mode])
        left, right, top, bottom = d.bounds
        boxes = " | ".join(map(str, d.boxes))
        lines.append(f"| {mode} | {left}–{right} | {top}–{bottom} | {boxes} |")
    return "\n".join(lines)


def samples(rows):
    lines = []
    for t in (26, 28, 30, 32, 36, 52, 116, 118, 282, 284, 332, 334, 398):
        v = rows[t]
        draws = ", ".join(map(str, v.draws))
        lines.append(f"| {t} | {v.tick} | ${v.seed:04X} | {draws} | {v.point} | ${v.slot:04X} | "
                     f"{v.camera} |")
    return "\n".join(lines)


def gate_table(image):
    lines = []
    for i in (0, 2, 4):
        pointer = 0x2AEFC6 + i
        body = 0x2A0000 | int.from_bytes(asm.read(image, pointer, 2), "little")
        lines.append(f"| {i} | {address(pointer)} | {address(body)} |")
    return "\n".join(lines)


def render(image, result):
    runs, (clocks, pressure, offset, neighbors) = result
    tree = f"https://github.com/sharivan/XSharp/blob/{REVISION}"
    first = [next(t for t, row in enumerate(rows, 24) if row.slot) for rows in neighbors]
    near, extra = clocks[62], clocks[64]
    return f"""# B405 · X2 Sigma dialogue and explosions in the rematch hub

**Start the burst clock on the next event visit after requesting dialogue.**
The first actual burst uses the next even logic tick. Keep that same clock
through the end of the text, the closing window and the player's departure.
The three measured input schedules all produce **46 bursts before the text
task starts** and **33 from positive completion through the last scene scan**.
The number during the task depends on how quickly the player advances it.

This extends the [gate tests]({tree}/tools/parity/test_x2_rematch_clear.py) and
[earlier all-clear review]({tree}/docs/parity/cloud-reviews/x2-rematch-clear.md).
Those already test the eight-bit mask, floor gate, failed request and a
supplied clear of the busy flag. Here the native message task releases the
window through its own termination and the small actor's closing sequence.

## Entry and time base

Use X2 USA `{asm.REVISIONS["X2"]}`. The
[existing stage route](../../../tools/parity/test_x2_crab_rematch.py) makes
the two map confirmation decisions, enters stage 12, and reaches transporter
one on its visit 394. Supply the completed mask $1FD9=$FF immediately before
the transfer. The visit numbers below start at **t0**, the first gameplay
pass after the transfer returns with X at (512,768), camera (384,768),
$09CC=139 and checkpoint one. The eight earlier boss fights are outside
this fixture. The gate is the type zero ID $0E event at
{address(0x29FD82)}, row 11, parameter zero. Its stage slot at $1518
contains the center (512,896).

Release all stage buttons. Dispatch the message worker separately after
each stage visit using the register file and stack of slot three. The two
stack tops $013F and $01FF come from entries zero and three of
{address(0x068067)}. The CPU follows the real scheduling, suspensions,
stack returns and ordered reads of all 244 bytes selected through
{address(0x27D860)}. Only while the worker runs, use these input controls.

* `start` presents $1000 to the text routine.
* `advance` presents $0080 there.
* `page` presents zero except for a single $0080 acknowledgement at each
  of the {runs["page"].pulses} page polls.

These are separate controls of text speed. They do not test physical
button latching or the pause menu. The stage fixture drains presentation
queues and supplies loader completion. Rendering and interrupt timing
remain unmeasured. No text, glyph, sound or recording is exported.

## Request, message and departure clocks

| Worker input | Request | First burst | Worker starts | Worker ends | Close selected | Busy clear | Positive exit | Last stage scan | Worker visits |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
{clock(runs)}

The gate changes +$01 from zero to two at t24, with $09CC=164. It returns
immediately even though that tick is even. On t25 the common block runs
on tick 165. On t26 tick 166 admits the first allocation. Incrementing or
decrementing the clock **before t24**, with the same landing and mask,
puts the first allocation at t{first[0]}, t{first[1]} and t{first[2]}
for −1, unchanged and +1 respectively. None of these branches allocates
a burst on the request visit.

The message in $1818 reaches its ordinary active state at t28. At t117
the unchanged (88,48) extents allow registration in $0060. The worker
finishes after 165, 320 or 934 suspension intervals, consistent with
[the message timing analysis](../native-dialogue-programs/README.md).
The following small pass selects closing. After 49 further visits the
extents reach (39,0) and $1F3F bit seven clears. The gate has already run
on that visit. On the next one it writes $1F36=1, sets $1FAE=4 and leaves
$1FB4=1. The message record retires later in that same pass. A burst
can reuse $1818 on the following eligible visit.

## Geometry and shared slots

The origin is the event's integer center, independent of player and camera.
At {address(0x2AF007)} the gate supplies signed X and Y offsets −128 and
masks $00FF, $00FF and $0001. The last mask tests the clock. On an even
tick the final two calls to {address(0x08CB42)} contribute one low byte
each. Thus X spans 384–639 and Y spans 768–1023. Every sixteenth tick
there is a preceding random draw. Every 64th tick a separate camera
request also occurs. The game still advances its other random consumers.

| Worker input | Observed X | Observed Y | x<512, y<896 | x≥512, y<896 | x<512, y≥896 | x≥512, y≥896 |
|---|---|---|---:|---:|---:|---:|
{spread(runs)}

These are observed counts on one inherited random stream, with no
assumption of independent uniform samples. In this next table the four
counts partition births before worker registration, during the worker
including its last scan, after it until positive exit, and from positive
exit through the last scan. Early releases are grouped by age one and
age two. Age zero denotes the creation visit.

| Worker input | Total bursts | Four intervals | Last birth | Camera requests | Early (1,2) | Age 22 releases | Still live |
|---|---:|---|---:|---:|---|---:|---:|
{counts(runs)}

A successful request initializes a type one ID $02 with +$16=8 and +$0B=5
in the first available $20-byte record of the 40-slot pool. The small
pass initializes it on that visit. The [existing effect listing](../native-code/x2/x2-pool-f653-02.md)
describes its animation. The burst can set +$0E=$81 for 22 visits before
releasing on the negative marker. If the visibility test writes zero,
the next visit releases it earlier. The vertical acceptance interval is
camera Y minus 16 through camera Y plus 239. The effect at (413,769)
in the `start` run is inside at t84 with camera Y=784, outside on t85
with camera Y=787 and free at t86. The interval is checked on every live
record in all three runs. A visibility latch alone cannot certify a
rendered pixel.

### Selected start-mode births

The seed column is $09D6 at the shared producer's entry. Draws are
the low bytes in call order. The first pair is already different from
the later isolated controls because the stage has advanced the stream.

| t | $09CC | Seed | Draws | Position | Slot | Camera |
|---:|---:|---|---|---|---|---|
{samples(runs["start"].rows)}

### Adjacent controls at the same gate

Fork the active gate before the rest of the t26 stage update. With only
the message occupying a small slot, vary $09CC across all 256 byte values.
Exactly {sum(bool(r.slot) for r in clocks.values())} allocate,
{sum(len(r.draws) == 3 for r in clocks.values())} have three draws and
{sum(r.shake for r in clocks.values())} request a camera effect. Tick 62
draws {near.draws} and produces {near.point}. Tick 63 draws nothing.
Tick 64 draws {extra.draws} and produces {extra.point}. Moving only the
event center by (+17,−9) moves the tick-62 result to {offset.point}.

For both ticks 62 and 64 reserve the last 39 records by putting $0100
in their first words. The complete pool rejects allocation after the
same draws, leaving $09D6 at ${pressure[62, 0].seed:04X} and
${pressure[64, 0].seed:04X}. Opening only $1838 restores the respective
positions with exactly the same final random states.

## Directories and executed instructions

The phase is a byte offset into a little-endian table in program bank
$2A. Address pairs give bus address and headerless ROM offset.

| Gate +$01 | Pointer | Target |
|---:|---|---|
{gate_table(image)}

Each instruction is checked against its executed A and index widths.

| Bus / file | A / X,Y bits | Instruction | Effect |
|---|---|---|---|
{sites(image, SITES)}

## Engine handoff

At `{REVISION[:9]}`, [X2RematchExit]({tree}/XSharp/Engine/Entities/Objects/X2RematchExit.cs)
returns during printing and after reaching Complete. Its body has no
matching burst producer. The [host tests]({tree}/XSharp.Tests/X2RematchExitTests.cs)
already exercise request, completion and slot release. Future comparisons
should include the event center, the absolute low clock, draw order and
the continued phase-four visits. A controller stopped on window close
would miss the final allocation interval entirely.

The final sample ends before the stage status read at {address(STATUS)}
after X has published $FF. Eleven records are still live in each trial.
Their later cleanup, campaign selection and victory handling require
separate checks. This is native CPU evidence and a pinned source
comparison. No other host explosion producer, hardware output or
equivalent X1/X3 event has been tested here.

```sh
python -B tools/parity/native_x2_sigma_hub.py --write
python -B tools/parity/test_x2_sigma_hub.py -v
```

Set `XSHARP_TEST_ROM_X2` to the private approved image. Keep the source
revision available locally. Omit `--write` to check the committed page.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    check_host()
    image = asm.load_game("X2")
    page = render(image, describe(image))
    if args.write:
        DEST.write_text(page, encoding="utf-8", newline="\n")
    check(DEST.read_text(encoding="utf-8") == page, "Regenerate the Sigma hub page with --write")


if __name__ == "__main__":
    main()
