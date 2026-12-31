"""B343. Compare the actual pellet contact window of the green eye on both sides."""
import argparse
from collections import defaultdict
from hashlib import sha256
import os
from typing import NamedTuple

import annotated_routines as asm
import managed_x1_rangda_window as host
from native_x1_armadillo_guard import STOP, SLOTS, require, weapon_visit
from native_x1_factory_chute import fork, sites
from native_x1_torpedo_contacts import multiplier
from test_x1_fortress_victory import B, LEFT, P, RIGHT, W, _room, _scan

PAGE = asm.ROOT / "docs/parity/cloud-reviews/b343-rangda-window.md"
SIDES = {80: (0x1239, RIGHT, 184), 176: (0x1204, LEFT, 72)}
LAST_HP = (9, 11, 88, 90)
LAUNCHES = (8, 9, 10, 11, 12, 15, 16, 17, 88, 89, 90, 91, 92)
SITES = (
    (0x88AF70, 8, 8, "Use +$03 as the byte offset into the single-shot directory."),
    (0x88AF7F, 8, 8, "Move to step two on issue."),
    (0x88AF8F, 8, 8, "Select script 1 for the green eye."),
    (0x88B1CC, 8, 8, "Mark the chosen side busy via X = 0 or 1."),
    (0x88AF98, 8, 8, "Stay closed when bit 7 of +$0F is clear."),
    (0x88AFA0, 8, 8, "Clear bit 6 in +$33 and admit contact this visit."),
    (0x88AFA4, 8, 8, "Load the 15-visit delay into +$38."),
    (0x88AFA6, 8, 8, "Advance the opening script after testing the marker."),
    (0x88AE48, 8, 8, "Start each eye check with +$30 = 1."),
    (0x88AE4A, 8, 8, "Copy bit 6 from +$33 into V."),
    (0x88AE4C, 8, 8, "V set skips both contact passes."),
    (0x88AE4E, 8, 8, "Admit the player weapon pass."),
    (0x88AE50, 8, 8, "Resolve the pellet against the exposed eye."),
    (0x88AE54, 8, 8, "Z set skips damage handling."),
    (0x88AE56, 8, 8, "Positive damage result skips the lethal path."),
    (0x88AE5A, 8, 8, "A negative result sets the primary routine to four."),
    (0x88B137, 8, 8, "Publish $80 for the destroyed eye on its following visit."),
    (0x88B13A, 8, 8, "Retire the eye slot."),
    (0x88AB63, 8, 8, "The owner masks out bit 7 after combining both eye flags."),
    (0x88AB65, 8, 8, "Stay in Watching if any busy bit remains."),
    (0x88AB74, 8, 8, "Return to command selection with a round left."),
    (0x88AB37, 8, 16, "Write the reduced command to the left slot."),
    (0x88AB4F, 8, 16, "Also write the right slot even if it has retired."),
    (0x88AE6F, 8, 8, "Switch to receiver row 5."),
    (0x88AE73, 8, 8, "Load 60 into the recovery counter."),
    (0x88AE7D, 8, 8, "Consume the first tick during the hit visit."),
    (0x88AFB9, 8, 8, "Submit one unshifted shot after the 15 decrements."),
    (0x88B18C, 8, 16, "Write ID $26 into the hostile projectile slot."),
    (0x88AFBD, 8, 8, "Count down the 60-visit hold."),
    (0x88AFC7, 8, 8, "Restore contact suppression on the last decrement."),
    (0x88AFCB, 8, 8, "Select script $10 for closing."),
    (0x88AFD4, 8, 8, "The closing marker returns the command to zero."),
    (0x88AE9F, 8, 8, "Publish idle through the side index on the next visit."),
)
WIDTHS = {pc: (m, x) for pc, m, x, _ in SITES}


class Sample(NamedTuple):
    exposed: bool
    x: int
    hp: int
    total: int
    recovery: int


class Markers(NamedTuple):
    first: int
    shot: int
    last: int
    idle: int


class Trace(list):
    def __init__(self, cpu, eye, seen):
        super().__init__()
        self.cpu, self.eye, self.seen = cpu, eye, seen

    def append(self, pc):
        super().append(pc)
        owner = B if 0x88AB00 <= pc < 0x88AC00 else self.eye
        if pc in WIDTHS and self.cpu.d == owner:
            require((self.cpu.m, self.cpu.ix) == WIDTHS[pc], f"Width at {pc:06X}")
            self.seen.add(pc)


def branch(p, eye, seen):
    q = fork(p)
    # Each unsigned multiplier reader must use its own CPU.
    q.__dict__.pop("byte", None)
    multiplier(q)
    q.trace = Trace(q, eye, seen)
    return q


def pellet(p, fire):
    p.run(0x80D21C, stop=(0x80D21F,))
    if fire:
        require(not any(p.byte(slot) for slot in SLOTS), "Unexpected player weapon")
        p.put(P + 89, 0)
        p.a, p.d = 0, P
        p.run(0x8193A8, limit=10000, stop=STOP)
        require(p.pc == 0x81942A and 0x8194D0 in p.trace and p.byte(W), "Pellet request")
    weapon_visit(p, sweep=True, stop=STOP)
    require(p.pc == 0x80D40F, "Weapon sweep")
    weapon_visit(p, trails=True, stop=STOP)
    require(p.pc == 0x80D46C, "Trail sweep")
    if not p.byte(W):
        return -1
    require(p.word(W + 8) == 83 and p.byte(W + 10) == p.byte(W + 48) == 0, "Pellet lane or gate")
    return p.word(W + 5) - 5120


def attack(start, eye, launch, seen):
    q = branch(start, eye, seen)
    history = {}
    for j in range(launch, 34 if launch < 80 else 109):
        x = pellet(q, j == launch)
        _scan(q, j + 103)
        hit = 0x849E12 in q.trace
        if hit:
            require(q.word(0x1F1E) == W and q.byte(0x1F1D) == 0 and q.byte(W + 48) == 1, "Pellet contact")
            require(q.byte(eye + 40) == 5 and q.byte(eye + 60) == 59, "Missing recovery transition")
        sample = Sample(not q.byte(eye + 48), x, q.byte(eye + 39) & 127, q.byte(B + 39) & 127, q.byte(eye + 60))
        history[j] = sample
        if sample.hp == 9 and not hit:
            require(sample.total == 31 and sample.recovery == 58, "Missing room HP update")
            break
    return history


class Loss(NamedTuple):
    hit: int
    choose: int
    issue: int
    command: int
    repeats: int
    rng: int
    point: int
    gate: int


def final_hit(start, eye, launch, seen):
    q = branch(start, eye, seen)
    other = LEFT if eye == RIGHT else RIGHT
    status = 0x1F3F + int(eye == RIGHT)
    first = None
    for j in range(launch, 34 if launch < 80 else 109):
        pellet(q, j == launch)
        _scan(q, j + 103)
        if 0x849E12 in q.trace:
            require(q.word(0x1F1E) == W and q.byte(0x1F1D) == 0 and q.word(eye) == 0x401
                    and q.byte(eye + 39) == 128 and q.byte(status) == 1 and q.byte(B + 39) & 127 == 23,
                    "Lethal eye contact")
            first, point, gate = j, q.word(W + 51) - 5120, q.byte(W + 48)
        if first is None:
            require(q.byte(eye + 39) == 1, "Unexpected HP loss")
            continue
        if j > first:
            require(q.word(eye) == 0 and q.byte(status) == 128 and q.byte(B + 39) & 127 == 22,
                    "Retirement or gauge")
        if j == first + 1:
            require(q.word(B + 2) == 0x400 and 0x88B137 in q.trace, "Publication after owner")
        elif j == first + 2:
            require(q.word(B + 2) == 0x200 and 0x88AB74 in q.trace, "Expected next selection")
        elif j == first + 3:
            require(q.word(B + 2) == 0x400 and 0x88AB4F in q.trace and
                    q.byte(eye + 2) == q.byte(other + 2) and q.byte(other + 58) == q.byte(B + 58),
                    "Reduced command")
            return Loss(first, first + 2, j, q.byte(other + 2), q.byte(other + 58), q.word(0xBA6), point, gate)
    require(first is None, "Incomplete retirement")
    return None


def native(image):
    room = _room(image, 10)
    for t in range(102):
        _scan(room, t)
    traces, clocks, seen, losses = {}, {}, set(), {}
    for x, (seed, eye, home) in SIDES.items():
        p = branch(room, eye, seen)
        p.put(0xBA6, seed, 2)
        p.put(P + 17, 0x62 if x == 80 else 0x22)
        p.put(P + 103, 3)
        for offset, value in ((5, 5120 + x), (8, 86), (32, 0xA552), (51, 0)):
            p.put(P + offset, value, 2)
        last = branch(p, eye, seen)
        last.put(eye + 39, 1)
        _scan(last, 102)
        _scan(p, 102)
        flag = 0x1F3F + int(eye == RIGHT)
        gates, shots = [], []
        for j in range(135):
            if j in LAST_HP:
                losses[x, j] = final_hit(last, eye, j, seen)
            if j < max(LAST_HP):
                _scan(last, j + 103)
            if j in LAUNCHES:
                traces[x, j] = attack(p, eye, j, seen)
            _scan(p, 103 + j)
            require((p.word(eye + 5), p.word(eye + 8), p.word(eye + 32)) == (5120 + home, 83, 0xD537),
                    "Wrong stationary eye")
            require(p.byte(flag) == int(j < 134) and p.byte(eye + 2) == (2 if j < 133 else 0), "Eye status")
            require(bool(p.byte(eye + 48)) == bool(p.byte(eye + 51) & 64), "Contact flags")
            if not p.byte(eye + 48):
                gates.append(j)
            if 0x88AFB9 in p.trace:
                require(p.byte(0x1428) and p.byte(0x1432) == 38, "Missing enemy allocation")
                shots.append(j)
            if j in (27, 28, 104, 131, 132):
                require(bool(p.byte(eye + 15) & 128) == (j in (28, 132)), "Opening or closing marker")
        require(gates == list(range(29, 104)) and shots == [44], "Single-shot timing")
        clocks[x] = Markers(gates[0], shots[0], gates[-1], j)
    require(set(WIDTHS) == seen, "Missing instruction path")
    return traces, clocks, losses


def cases():
    for x, (seed, _, _) in SIDES.items():
        for launch in (-1, *LAUNCHES):
            for delay in (0, 2):
                yield x, seed, launch, delay


def last_cases():
    for x, (seed, _, _) in SIDES.items():
        for launch in LAST_HP:
            for delay in (0, 2):
                yield x, seed, launch, delay, 1


def parse_losses(lines):
    traces = defaultdict(list)
    for line in lines:
        fields = line.split()
        x, seed, launch, delay, hp0, j = map(int, fields[1:7])
        phase = fields[7]
        hp, total, marked, damage, busy, cmd, repeats, rng, point, gate, sx = map(int, fields[8:])
        key = x, launch, delay
        require(j == len(traces[key]) and hp0 == 1 and seed == SIDES[x][0], "Final HP setup")
        require(hp == 1 - damage and marked == damage, "Removal marker")
        traces[key].append((phase, total, marked, busy, cmd, repeats, rng, point, gate, sx))
    require(set(traces) == {(x, launch, delay) for x, _, launch, delay, _ in last_cases()}, "Final HP runs")
    results = {}
    for key, trace in traces.items():
        hit = next((j for j, r in enumerate(trace) if r[2]), None)
        if hit is None:
            require(all(row[:4] == ("Watching", 23, 0, 0) for row in trace), "Miss changed the room")
            results[key] = None
            continue
        require([row[:4] for row in trace[hit:]] == [
            ("Watching", 23, 1, 0), ("Choose", 22, 1, 0), ("Watching", 22, 1, 1), ("Watching", 22, 1, 1)],
            f"Unexpected retirement {key}")
        cmd, repeats, rng = trace[hit + 2][4:7]
        point, gate = trace[hit][7:9]
        results[key] = Loss(hit, hit + 1, hit + 2, cmd, repeats, rng, point, gate)
    return results


def parse(lines):
    traces, clocks, releases = defaultdict(dict), {}, {}
    for line in lines:
        row = line.split()
        x, seed, launch, delay, j = map(int, row[:5])
        expected, _, home = SIDES[x]
        key = x, launch, delay
        require(seed == expected and j == len(traces[key]), "Wrong seed or out-of-order observation")
        exposed, origin, hp = map(int, row[7:10])
        timer, pellet_x, y, power, damage, count, total, cooldown, rng = map(int, row[11:])
        require(row[5] == "Watching" and row[6] in ("GreenOpen", "Green", "Closed") and origin == home,
                "Unexpected receiver or pose")
        require((y, power) == ((-1, 0) if pellet_x == -1 else (83, 1)), "Wrong shot lane")
        require(rng == (0xBDB8 if x == 80 else 0xBA7E), "Draws after single issue")
        require(damage == 10 - hp and count == int(j >= 42 + delay), "Damage events or allocation")
        require(bool(exposed) == (27 + delay <= j < 102 + delay), "Host exposure")
        if j == 0:
            require(row[10] == "Opening" and timer == 27 + delay, "First countdown")
        if launch == -1 and count:
            releases.setdefault((x, delay), j)
        if row[10] == "Idle":
            require(launch == -1 and row[6] == "Closed", "Premature idle")
            exposed_at = [t for t, body in traces[key].items() if body.exposed]
            clocks[x, delay] = Markers(exposed_at[0], releases[x, delay], exposed_at[-1], j)
        traces[key][j] = Sample(bool(exposed), pellet_x, hp, total, cooldown)
    return dict(traces), clocks


def contact(trace):
    return next((j for j, sample in trace.items() if sample.hp < 10), None)


def verify(native_result, lines):
    native_rows, clocks, native_losses = native_result
    managed, markers = parse(line for line in lines if not line.startswith("L "))
    losses = parse_losses(line for line in lines if line.startswith("L "))
    require(set(managed) == {(x, launch, delay) for x, _, launch, delay in cases()}, "Incomplete host runs")
    require(set(native_rows) == {(x, launch) for x in SIDES for launch in LAUNCHES}, "Incomplete CPU runs")
    for x in SIDES:
        require(clocks[x] == Markers(29, 44, 103, 134) and markers[x, 0] == Markers(27, 42, 101, 130)
                and markers[x, 2] == Markers(29, 44, 103, 132), "Eye clocks")
        for launch in LAUNCHES:
            rom = native_rows[x, launch]
            actual = managed[x, launch, 0]
            delayed = managed[x, launch, 2]
            require(set(rom) == {j for j in delayed if j >= launch}, "Window length")
            for j, sample in rom.items():
                # The ROM consumes a cooldown tick on contact. The host starts on the next call.
                corrected = sample._replace(recovery=sample.recovery + int(sample.hp == 9))
                require(corrected == delayed[j], f"Controlled comparison at X={x} launch {launch} t{j}")
                if j == launch or j in actual and actual[j - 1].hp == rom[j - 1].hp == 10:
                    require(actual[j].x == sample.x, "Pellet motion before first contact")
            host_t = contact(actual)
            native_t = contact(rom)
            require(native_t == (max(29, launch + 13) if 11 <= launch <= 90 else None), "Native contact")
            require(host_t == (max(27, launch + 13) if 9 <= launch <= 88 else None), "Compiled contact")
            if host_t is not None:
                require(actual[host_t].total == 32 and actual[host_t + 1].total == 31, "Room HP publication")
    for key, native_loss in native_losses.items():
        real, delayed = losses[(*key, 0)], losses[(*key, 2)]
        require((real.hit if real else None) == contact(managed[(*key, 0)]), "Host last HP timing")
        require((delayed.hit if delayed else None) == contact(native_rows[key]), "Controlled last HP timing")
        require((native_loss.hit if native_loss else None) == contact(native_rows[key]), "ROM last HP timing")
        if native_loss:
            require(delayed == native_loss._replace(choose=native_loss.choose - 1, issue=native_loss.issue - 1),
                    f"Reduced command {key} {native_loss} {delayed}")
    return managed, markers, losses, sha256(("\n".join(lines) + "\n").encode("ascii")).hexdigest()


def when(trace):
    j = contact(trace)
    return "—" if j is None else str(j)


def render(image, native_result, observed):
    rom, clocks, native_losses = native_result
    managed, markers, losses, digest = observed
    root = "https://github.com/sharivan/XSharp/blob/" + host.REVISION
    eye = root + "/XSharp.Bosses.X1/RangdaPart.cs"
    owner = root + "/XSharp.Bosses.X1/RangdaRoom.cs"
    loss_table = []
    for x, side in ((80, "Right"), (176, "Left")):
        for launch in (11, 88, 90):
            original = native_losses[x, launch]
            controlled = losses[x, launch, 2]
            loss_table.append(f"| {side} | {launch} | {original.hit} | {original.point} | "
                              f"{original.choose} / {original.issue} | {controlled.choose} / {controlled.issue} | "
                              f"{original.command} × {original.repeats} | `{original.rng:04X}` |")
    table = []
    for launch in LAUNCHES:
        times = when(rom[80, launch]), when(managed[80, launch, 0]), when(managed[80, launch, 2])
        j = 29 if launch < 80 else 103
        positions = " / ".join(str(rom[x, launch][j].x) if j in rom[x, launch]
                               and rom[x, launch][j].x >= 0 else "—" for x in SIDES)
        table.append(f"| {launch} | {positions} | {' | '.join(times)} |")
    clock_table = []
    for label, m in (("ROM", clocks[80]), ("XSharp", markers[80, 0]), ("Opening +2", markers[80, 2])):
        clock_table.append(f"| {label} | {m.first} | {m.shot} | {m.last} | {m.idle} |")
    return f"""# B343 · Rangda’s green eye opens and closes two visits early in XSharp

Rangda Bangda's stationary green eye accepts shots for 75 visits in
both systems. In the compiled room and part controllers, **the whole
window starts and ends two visits early**. This changes damage in both
directions. The same result holds for each socket.

This [R196]({root}/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r196-full-rangda-bangda-encounter-review-b343)
check starts at the first green command. It keeps the
[approach and command draw](b343-rangda-gate.md) separate from the
[destruction orders](b343-rangda-orders.md). The existing
[eye tests]({root}/XSharp.Tests/X1RangdaEyeTests.cs) check colors, counts
and motion. The [smoke run]({root}/tests/XSharp.LevelSmoke/RangdaSmoke.cs#L45-L55)
starts its shot at an already exposed eye. This probe fires before the
opening and closing boundaries and lets the pellet travel to the eye.

## Eye clock

Count the room issuing command `$02` as t0. On that visit the room
runs before both eyes. The two eye clocks are independent of the
interval between the door and the command. Idle means the eye has
cleared its busy signal for the next room visit. Times are decimal.

| Run | First open | Hostile shot allocated | Last open | Idle |
| --- | ---: | ---: | ---: | ---: |
{chr(10).join(clock_table)}

* X1 sets step 2 at t0 and advances the opening script on later visits.
  At t28 the update sets bit 7 of `+$0F`. The test precedes the update,
  so the change takes effect on t29. The actor clears bit 6 of `+$33`,
  opens `+$30` and runs the weapon check immediately. The 15-visit
  delay ends with one projectile `$26` at `$1428` on t44.
* The 60th hold decrement at t104 closes the gate before checking for a
  hit. The closing marker appears on t132. The eye clears `+$02/03`
  at t133 and publishes idle through `$1F3F` or `$1F40` at t134.
* The [host room]({owner}#L155-L169) calls [Begin]({eye}#L97-L112)
  with a 28-tick opening. The [same visit]({eye}#L122-L154) already
  decrements it to 27. At zero the eye calls `Expose(true)` before
  the receiver scan. [Closing]({eye}#L218-L231) assigns 28 and goes
  straight to idle at zero.
* The diagnostic row adds two to the opening timer once, after t0.
  The contact window and the projectile allocation then agree. The
  idle signal is still two visits early. Check the closing marker and
  idle publication separately.

## Real pellet outcomes

Place X at room X 80 facing right or 176 facing left. Keep Y at 86.
The pellet starts at X 96 or 160, Y 83. The tested eye centers are
(184,83) and (72,83). Each pellet travels 13 visits to the near edge.
In the position column read right and left runs at t29 for early
launches or t103 for late launches. A dash indicates the projectile
is already gone or no hit occurred in the observed pass.

| Fire at t | ROM pellet X, R / L | ROM hit t | XSharp hit t | Opening +2 hit t |
| ---: | --- | ---: | ---: | ---: |
{chr(10).join(table)}

A t9 shot is already at X 199 or 56 at t27. XSharp accepts it. By
t29 it has crossed the eye and misses in X1. A t90 shot reaches X
168 or 87 at t103, the final vulnerable visit in X1. XSharp has
already closed. The arrival coordinates agree up to the first hit.
Check contact timing before changing the radius of the hitbox.

The [room total]({owner}#L113-L124) remains 32 on the visit that takes
the eye from 10 to 9. It becomes 31 on the next visit. The ROM writes
60 to `+$3C` and immediately decrements it to 59. XSharp
[sets the field]({eye}#L90-L95) to 60 after its decrement site.
The diagnostic matches all {sum(map(len, rom.values()))} sampled visits
for exposure, pellet X, component HP and gauge. The comparison also
checks the one-tick difference in the recovery field. It stops one
visit after a hit, before a second pellet could test recovery.

## Last HP and the surviving eye

Set only the selected eye to one HP before the draw. The combined
health becomes 23. The same t9 launch now kills the eye only in the
unmodified host. The t90 launch kills only in the ROM and the delayed
host. A t88 launch kills at t101 even with the unmodified host.
It isolates a **second timing difference** after a common hit.

With the opening control enabled, the hit, retained contact X, shot
gate 0, remaining health, next command and draw result match. The
table gives the visit when the room returns to selection, followed by
the visit that issues the surviving eye's command. The final column
is the committed RNG word in hexadecimal.

| Defeated | Fire t | Lethal hit t | Contact X | ROM select / issue | Opening +2 select / issue | Command × count | RNG |
| --- | ---: | ---: | ---: | --- | --- | --- | --- |
{chr(10).join(loss_table)}

On a lethal hit the ROM sets `+$01=4` on the eye. The side flag
remains 1. On the next visit the room publishes 22 HP but still reads
busy. The eye then publishes `$80` and retires. The owner can consume
the round two visits after the hit. It issues the reduced command on
the third visit, writing both saved addresses even though one slot is
empty. In the [compiled room]({owner}#L85-L88) the marked part is
already inactive on the visit after the hit. This correctly lowers HP
to 22 but also returns to selection one visit early. Compare the busy
signal and the HP sum independently.

## Executed sites

The room uses D = `$0E68`. Eye D is `$0EA8` for right and `$0EE8` for
left. The [command directory](../native-code/x1/x1-actor-5e.md) starts
at `88:AF73`, file `042F73`. Its five two-byte entries select setup,
opening, delay, hold and closing. The slot pointers are in
[room](../native-code/x1/x1-actor-5d.md) `+$33/35` for left and right.
Accumulator and index widths are checked at each listed site.

| Bus / headerless file | M/X bits | 65C816 | Observation |
| --- | --- | --- | --- |
{sites(image, SITES)}

## Reproduction and limits

X1 USA 1.0 SHA-1 `{asm.REVISIONS["X1"].lower()}`. Start from stage
`0A` placement 76 at `85:A2B3`, file `02A2B3`. The camera starts
at (5120,0). Use the [fortress fixture](../../../tools/parity/test_x1_fortress_victory.py)
through t101. Set the seed to `$1239` for right or `$1204` for left
before the count draw on t102. Use the t103 command as the common
time origin here. There is no extra global draw between those two
actor sweeps. On a firing visit submit request 0 through `81:93A8`,
then run the weapon and trail passes before the regular actor sweep.
The small-effect pool is occupied. The target is stationary, X is
held in the firing lane, body contact is excluded and enemy projectile
motion is outside this comparison.

The [compiled probe](../../../tools/parity/managed_x1_rangda_window.py)
uses the Release test directory at `{host.BUILD}`. It verifies portable
PDB identity and {len(host.SOURCES)} participating source hashes. Against
`{host.REVISION}` the selected firing and gun-origin blocks match
in the two changed player files. The boss base adds an X3 property.
The other checked documents are identical.

That build lacks enemy art required by PackagedStage. The headless
fixture calls the real `RangdaRoom.Admit` and starts at Choose with the
same seed. Empty frames and a mock channel replace graphics and sound.
It calls [ShootLemon]({root}/XSharp/Engine/Entities/Player.cs#L3932-L3941),
advances the weapon, then runs [DispatchRemainingActors]({root}/XSharp/Engine/X1TransferTiming.cs#L319-L354)
in room, right, left, nose order. Both sides allocate the pellet in
`$1228`. Marked actors leave the dispatch list. The probe observes the
room's response without simulating the full stage, input, rendering,
factory cleanup or debris. The two-visit adjustment is diagnostic.
Other eye attacks and the nose need independent checks. This evidence
is specific to X1.

Set `XSHARP_TEST_ROM_X1` and `XSHARP_TEST_RANGDA_BUILD` to the private
image and trusted .NET 9 test directory. The {len(managed) + len(losses)}
host runs have SHA-256 `{digest}` over the emitted text.

```sh
python -B tools/parity/native_x1_rangda_window.py --write
python -B tools/parity/test_x1_rangda_window.py -v
```
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--build", default=os.environ.get("XSHARP_TEST_RANGDA_BUILD"))
    args = parser.parse_args()
    if not args.build:
        parser.error("Specify --build with the trusted Release test directory")
    image = asm.load_game("X1")
    runs = native(image)
    result = verify(runs, host.commands(args.build, [*cases(), *last_cases()]))
    page = render(image, runs, result)
    if args.write:
        PAGE.write_text(page, encoding="utf-8", newline="\n")
    require(PAGE.read_text(encoding="utf-8") == page, "Regenerate B343 contact windows with --write")


if __name__ == "__main__":
    main()
