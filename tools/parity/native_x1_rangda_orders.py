"""B343. Follow the X1 fortress room, all six orders and two surviving-nose controls.

Keep the accepted placements and ordinary terrain. No private graphics or
controller recording is written. The two timing controls run to $1F23.
"""
import argparse
from collections import Counter
from functools import lru_cache
import subprocess

import annotated_routines as asm
import native_layouts as layouts
import native_x1_oam_order as oam
import test_x1_fortress_victory as room
from native_x1_oam_order import require
from native_probe import M
from native_x1_torpedo_contacts import multiplier
from test_x1_bank82_successors import select
from test_x1_cave_path import Passage
from test_x1_fortress_victory import B, W, LEFT, RIGHT, NOSE, SMALL, REGULAR

DEST = asm.ROOT / "docs/parity/cloud-reviews/b343-rangda-orders.md"
ENGINE = "79557df3ad0057453b814c19d0a5fc44f185ef4f"
SEEDS = dict(RLN=0x1239, LRN=0x1204, LNR=0x1200, RNL=0x122D, NLR=0x1210, NRL=0x120D)
TARGETS = dict(L=LEFT, R=RIGHT, N=NOSE)
REVEAL = {0: (0x112, 0x85CA40), 10: (0xB8, 0x85CA20), 18: (0xBA, 0x85CA00),
          26: (0xBC, 0x85C9E0), 34: (0xBE, 0x85C960)}
LOCKED = {(x, y): {4: 601, 11: 599}.get(x, 600)
          for y in range(1, 12) for x in (1, 2, 3, 4, 11, 12, 13, 14)}


def _copy(p, *, combat=False):
    q = Passage(p)
    # The unsigned multiplier helper captures one CPU. Never retain that
    # capture when reading a separate display list or running a branch.
    q.__dict__.pop("byte", None)
    if combat:
        multiplier(q)
    return q


def _start(image, graphics, seed, late=False):
    p = Passage(room._room(image, 10))
    multiplier(p)
    for s in (*SMALL, *REGULAR[6:]):
        p.put(s, 0, 2)
    p.put(0xBA6, seed, 2)
    p.put(0xBB9, 0x22)
    if not late:
        graphics.seed(p)
    return p


def _step(p, t, target=0):
    if target:
        room._launch(p, target, p.word(target + 5), p.word(target + 8), p.word(target + 32))
        p.put(0xBB9, 0x62)
    select(p, 0)
    p.put(0xB9C, t)
    for addr in (0xA3, 0xA5, 0xA6, 0x1F25, 0xBD4, *range(0xE7, 0xEE)):
        p.put(addr, 0)
    p.run(0x80D24D, stop=(0x80D2A0, 0x849FBF, 0x84A46D, 0x849D07),
          limit=48000, hooks={0x8087B0: lambda q: None})
    require(p.pc == 0x80D2A0 and p.s == 0x1FF and not p.frames, f"Unexpected boundary at {t}")
    if target:
        p.put(W, 0)


def _pack(p):
    q = _copy(p)
    select(q, 0)
    packed = oam.pack(q)
    oam.cross_check(q, packed)
    return packed


def _ink(p, graphics):
    packed = _pack(p)
    totals = []
    for owner in (RIGHT, LEFT, NOSE):
        points = {}
        for part in packed.parts(owner):
            for xy, color in graphics.sample(part):
                points.setdefault(xy, color)
        totals.append((len(packed.parts(owner)), len(points),
                       sum(v == 207 for v in points.values()),
                       sum(p.word(0x300 + 2 * v) != 0 for v in points.values())))
    require(totals[0] == totals[1], "Different closed eyes")
    return tuple(totals)


def _row(p, start):
    return bytes(p.byte(start + i) for i in range(32))


def _intro(image, graphics):
    p = _start(image, graphics, 0x1239)
    q = _start(image, graphics, 0x1239, late=True)
    # The last placement before the door asks for group 7 in either
    # direction. It stages the same body resource as group 8.
    event = room.placements.decode_directory(image, room.placements.DIRECTORIES["X1"])[10][2][74]
    require((event.kind, event.selector, event.parameter, event.x) == (2, 21, 119, 4896), "Load crossing")
    r = _start(image, oam.ObjResource(image, 10, 7, 0x8F), 0x1239)
    r.put(0x1D13, event.parameter)
    requested = []
    for pc in (0x83FE05, 0x83FE0C):
        select(r, 0x1D08)
        r.p &= ~M
        r.run(pc, hooks={0x80B087: lambda c: requested.append(c.byte(0x1F08))})
    require(requested == [7, 7] and r.byte(0x7F838F) == p.byte(0x7F838F) == 41 and
            (r.word(0x4E2), p.word(0x4E2)) == (0x7716, 0x7196), "Different initial slots")
    colors, ink = {}, {}
    for t in range(35):
        _step(p, t)
        _step(q, t)
        _step(r, t)
        require(r.byte(0x1F08) == 8 and not {0x80B087, 0x80B0A7}.intersection(r.trace)
                and all(_row(r, a) == _row(p, a) for a in range(0x480, 0x500, 32)), "Set 7 vs 8")
        if t == 0:
            require(p.byte(0x1F08) == 8, "Unexpected room set")
            graphics.seed(q)
        if t in REVEAL:
            selector, address = REVEAL[t]
            require(_row(p, 0x480) == asm.read(image, address, 32), "Component palette source")
            if t:
                require(_row(p, 0x360) == asm.read(image, 0x85F880 + (selector - 184) * 16, 32),
                        "Foreground palette source")
            colors[t] = (p.word(0x482), p.word(0x49E))
        if t >= 10:
            require(_row(p, 0x480) == _row(q, 0x480), "Load order did not converge")
        if t in (2, 3, 9, 10, 18, 26, 34):
            ink[t] = (_ink(p, graphics), _ink(q, graphics))
    return dict(colors=colors, ink=ink, crossing=event.address)


def _map(p):
    base = layouts.GAMES["X1"].map_base + 512 * p.byte(0x7EE800 + 20)
    return {(x, y): p.word(base + 2 * (x + 16 * y)) for x, y in LOCKED}


def _exposure(p, t, target):
    q = _copy(p, combat=True)
    _step(q, t, target)
    return p.byte(target + 48), q.byte(target + 48), 0x849E10 in q.trace


def _return(p, start):
    """Keep the nose alive after the same placement, cuts and launch."""
    changes, points, contacts = [], {}, []
    for t in range(start, start + 480):
        _step(p, t)
        if 0x88B32C in p.trace and p.byte(NOSE + 43) & 15:
            contacts.append((t, p.byte(NOSE + 43) & 15))
        for pc in (0x88B37B, 0x88B3D1, 0x88ABC6, 0x88ABC1, 0x88ABA9, 0x88AADD):
            if pc in p.trace:
                points[pc] = t
        if 0x88B678 in p.trace:
            current = _map(p)
            changed = sum(value == LOCKED[pos] for pos, value in current.items())
            remain = {x for (x, y), value in current.items() if value == LOCKED[x, y]}
            require(all(15 - x in remain for x in remain), "Half-restored pair")
            changes.append((t, changed))
        if 0x88AADD in points or 0x88ABA9 in points:
            return dict(changes=changes, points=points, contacts=contacts, final=_map(p))
    raise ValueError("No return after the live nose")


def _route(image, graphics, order, seed):
    p = _start(image, graphics, seed)
    original = _map(p)
    extended = order in ("RLN", "LNR")
    hits, debris, issues, expected, attempts = [], [], [], {}, []
    bypass, nose_command, gate, ending, live = None, None, None, None, None
    exposure, pieces, closers, transitions, activation = {}, {}, [], [], []
    for t in range(1300):
        if order == "LNR" and t in (131, 132, 133, 280, 281, 282):
            exposure[t] = _exposure(p, t, LEFT if t < 200 else NOSE)
        target = TARGETS[order[len(hits)]] if len(hits) < 3 else 0
        aim = (t >= 132 and target and p.byte(target) and p.byte(target + 10) in (0x5E, 0x5F)
               and not p.byte(target + 48) and p.byte(target + 2) and p.byte(target + 14))
        if aim and target == NOSE and extended:
            live = _copy(p, combat=True), t
        _step(p, t, target if aim else 0)
        if t == 2:
            require(tuple(p.word(B + i) for i in (51, 53, 55)) == (LEFT, RIGHT, NOSE), "Part links")
        if t == 101:
            require(p.byte(B + 39) == 160 and p.word(0x1F0E) == B, "Missing gauge")
        if 0x88AADD in p.trace:
            which, = [name for name, s in (("L", LEFT), ("R", RIGHT))
                      if p.byte(s) and p.byte(s + 10) == 94 and p.byte(s + 2)]
            issues.append((t, which, p.byte(TARGETS[which] + 2), p.byte(B + 58), p.trace.count(0x849086)))
        if 0x88B558 in p.trace:
            closers.append(t)
        if 0x88ABA9 in p.trace:
            nose_command = t
            require(_map(p) == LOCKED, "Unexpected columns at the nose command")
        if aim:
            require(p.byte(target + 1) == 4 and 0x849E10 in p.trace and p.byte(target + 39) == 128,
                    f"Receiver not lethal {order} {t}")
            expected[t+1] = target
            hits.append(t)
            debris.append((p.trace.count(0x88B1E8) + p.trace.count(0x88B424), 0x84A484 in p.trace,
                           p.trace.count(0x849086)))
        if t in expected:
            s = expected[t]
            flag = {LEFT: 0x1F3F, RIGHT: 0x1F40, NOSE: 0x1F41}[s]
            require(not p.byte(s) and p.byte(flag) == 128, "Missing retirement signal")
        require(0x88ABC6 not in p.trace and 0x88B678 not in p.trace, "Opening in a lethal route")
        if 0x88ABD1 in p.trace:
            bypass = t
            require(_map(p) == LOCKED and p.byte(B + 2) == p.byte(B + 3) == 0 and p.byte(0x1F41) == 128,
                    "Negative nose path")
        if 0x88AA71 in p.trace:
            gate = t
            require(_map(p) == LOCKED and room._spikes(p) == (4,) * 6, "Wrong terminal arena")
        if order == "LNR" and t in (133, 134, 281, 282, 283, 284, 285, 316, 317, 318, 319):
            packed = _pack(p)
            counts = Counter(p.byte(s + 10) for s in packed.consumed if s in SMALL)
            active = sum(bool(p.byte(s)) for s in SMALL)
            pieces[t] = (active, counts[43], counts[59], counts[2])
        if not extended and gate is not None:
            break
        if 0x84A4C6 in p.trace:
            activation.append(t)
            if 0x84A462 in p.trace:
                attempts.append((t, 0x84A484 in p.trace, p.trace.count(0x849086)))
        if gate is not None and any(pc in p.trace for pc in (0x88AA99, 0x88AABC, 0x88AC92, 0x88ACCF)):
            transitions.append(t)
        if p.byte(0x1F23):
            ending = t
            require(p.byte(0x1F7B) == 2 and p.byte(B) and _map(p) == LOCKED, "Handoff")
            break
    require(len(hits) == 3 and gate == hits[-1] + 2 and (ending is not None) == extended,
            f"Unfinished order {order}")
    require((bypass is None) == order.endswith("N"), "Unexpected reopening")
    require(len(closers) == 2 and nose_command == closers[-1] == closers[0] + 2, "Close and launch")
    if bypass:
        require(bypass == hits[order.index("N")] + 2 and any(t > bypass for t, *_ in issues), "No return")
    paired = None
    if live:
        paired = _return(*live)
        require(paired.pop("final") == (LOCKED if order == "RLN" else original), "Unexpected paired map")
    return dict(hits=hits, debris=debris, issues=issues, closers=closers, nose=nose_command,
                gate=gate, bypass=bypass, terminal=ending, exposure=exposure, pieces=pieces,
                attempts=attempts, transitions=transitions, paired=paired, activation=activation)


@lru_cache(maxsize=1)
def describe(image):
    graphics = oam.ObjResource(image, 10, 8, 0x8F)
    intro = _intro(image, graphics)
    return intro, {order: _route(image, graphics, order, seed) for order, seed in SEEDS.items()}


def check_host():
    """Check the linked implementation decisions without changing the working tree."""
    def source(path):
        return subprocess.check_output(["git", "show", f"{ENGINE}:{path}"], cwd=asm.ROOT, text=True)

    controller = source("XSharp.Bosses.X1/RangdaRoom.cs")
    wall = source("XSharp.Bosses.X1/RangdaWall.cs")
    part = source("XSharp.Bosses.X1/RangdaPart.cs")
    require("if (Busy(nose?.Target)) break;" in controller and "else Phase = Stage.Opening;" in controller and
            "&& !Active(right?.Target)) LaunchNose();" in controller and
            "pool.Pool.FreeCount < 2" in controller and "WriteColumn(room, column--, null)" in wall,
            "Recheck the wall branch")
    require("internal float RevealShade" in controller and "float tint = owner.Target.RevealShade" in part and
            "ticks = 255;" in controller and "if ((ticks & 3) == 0)" in controller and
            controller.split("case Stage.Explosions:")[1].split("case Stage.Flash:")[0].count("RNG.NextValue()") == 2,
            "Recheck the palette and scatter")


def _sites(image):
    for pc, x, note in (
        (0x83FE15, 8, "Request the group written by either side of event 74."),
        (0x88A9AD, 16, "Palette program before the room selects object set 8."),
        (0x88A9B8, 8, "Set the selector to 8 without launching that task here."),
        (0x88AA09, 8, "Run the next paired foreground and component program."),
        (0x88AA71, 8, "Victory precedes the ordinary command and gauge calculation."),
        (0x88B1E8, 16, "Write one eye fragment ID at X."),
        (0x88B257, 8, "Scan immediately after clearing the exclusion byte."),
        (0x88B3EE, 16, "Tag a small follower with ID $3B."),
        (0x88B424, 16, "Install a nose fragment, one slot per success."),
        (0x88B3DC, 8, "Publish $80 before retiring the nose."),
        (0x88ABB5, 8, "Z clear sends the nose flag to its sign check."),
        (0x88ABCF, 8, "N clear here means positive and still busy."),
        (0x88ABD1, 8, "A negative flag goes back to eyes without allocating walls."),
        (0x88ABBF, 8, "A returned nose with surviving eyes requests opening."),
        (0x88ABC3, 8, "With both eyes gone, poll the old close signal again."),
        (0x88B678, 8, "Call a restoration program for a pair of columns."),
        (0x88AC3E, 8, "Tail-call scatter even on the last timer decrement."),
        (0x84A4CC, 8, "Mask the global clock before taking any draws."),
        (0x88ACCF, 8, "Signal the handoff while the controller is allocated."),
    ):
        item = asm.decode(image, pc, 8, x)
        op = f"{item.mnemonic} {item.operand}".strip()
        yield f"| {asm.label(pc)} | {asm.offset(pc):06X} | 8/{x} | {op} | {note} |"



def _seq(seq):
    return ", ".join(str(v) for v in seq)


def render(image, result):
    intro, cases = result
    root = f"https://github.com/sharivan/XSharp/blob/{ENGINE}"
    module = root + "/XSharp.Bosses.X1"
    orders, reveal, particles, ends = [], [], [], []
    for order, row in cases.items():
        commands = " ".join(f"{side}{action}×{count}" for t, side, action, count, draws in row["issues"])
        orders.append(f"| {order} | `${SEEDS[order]:04X}` | {commands} | {_seq(row['hits'])} | "
                      f"{row['nose']} | {row['bypass'] or '—'} | {_seq(n for n, _, _ in row['debris'])} | "
                      f"{row['gate']} |")
        if row["terminal"]:
            calls = row["activation"]
            requests = row["attempts"]
            pause, lock, cue, final = row["transitions"]
            ends.append(f"| {order} | {pause} | {lock} | {calls[0]}–{calls[-1]} | {len(requests)} | "
                        f"{sum(ok for _, ok, _ in requests)} | {sum(n for _, _, n in requests)} | {cue} | {final} |")
    for t, (first, last) in intro["colors"].items():
        selector, source = REVEAL[t]
        reveal.append(f"| {t} | `${selector:02X}` | {asm.label(source)} / {asm.offset(source):06X} | "
                      f"`${first:04X}` | `${last:04X}` |")
    for t, (live, debris, follower, burst) in cases["LNR"]["pieces"].items():
        particles.append(f"| {t} | {live} | {debris} | {follower} | {burst} |")
    return f"""# B343 · Rangda Bangda in all six destruction orders

**When the nose dies before the last eye, keep the walls closed.**
The room starts a fresh eye round. It requests opening only when a
live nose has returned to its socket and an eye remains. A surviving
nose with both eyes gone launches again from the closed room.

These X1 USA 1.0 checks answer [R196]({root}/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r196-full-rangda-bangda-encounter-review-b343).
They extend the [fortress tests](../../../tools/parity/test_x1_fortress_victory.py)
with unreserved pools, a projectile sweep, actual room choices, two
surviving-nose branches and paired defeat timings. They use SHA-1
`{asm.REVISIONS['X1']}`.

## Room and first images

t0 starts with the admitted stage 10 event 76, ID `$5D`, at (5344,128)
from `$85:A2B3`, file `$02A2B3`. The camera is (5120,0). Player X starts
at 5200. At t2 the room at `$0E68` links left, right and nose through
`+$33/35/37` to `$0EE8/$0EA8/$0F28`. Their initial HP is 10, 10 and 12.
The full gauge points to the room at t101. The first count draw is t102.
The room issues its first eye command on t103.

[Event 74](../native-code/x1/x1-event-15.md) at
`{asm.label(intro['crossing'])}`, file `{asm.offset(intro['crossing']):06X}`,
requests set 7 from both directions at X=4896. Sets 7 and 8 stage
the same body resource. Before t0 their OBJ row 7 differs, including
`$7716` versus `$7196` at index 1. On t0 the room writes palette
program `$0112` and selects set 8 without calling the loading task in
that pass. Both resident starting sets now give the same OBJ rows
4–7 through t34.

The paired program at `$88:AA09` updates foreground row 3 and OBJ row 4
on each of four visits. The foreground sources run from `$85:F880`
through `$85:F8E0` in 32-byte steps. The earlier `$0112` entry also
touches OBJ row 7. The table gives OBJ row 4 for both resident sets.

| t | Program | OBJ source bus / file | Index 1 | Index 15 |
| ---: | --- | --- | --- | --- |
{chr(10).join(reveal)}

With resource `$8F`, t2 has no submitted parts. The first closed pose
at t3 has six pieces per eye and eight for the nose. Each eye has
456 opaque positions, including 86 at index 15. The nose has 1,042,
including 422 at index 15. Those 594 positions across the three
objects retain `$1885` when all other used indices become black. The
t9 result is identical. A separate timing control installs set 8
**after** t0. It leaves all 1,954 opaque positions nonblack at t3
and t9. Both orders agree from t10 through t34. Capturing the loader
completion relative to t0 remains necessary for an exact first picture.
The [host shade]({module}/RangdaPart.cs#L130-L139) applies a single
factor to the complete sprite. Index 15 provides an independent check
of the [reveal]({module}/RangdaRoom.cs#L55-L66).

## Eye commands, timing and destruction

R and L mean the right and left sockets on screen. N is the nose.
The numbers after an eye are the command and the stored count. The
count does not necessarily equal the number of emitted projectiles.
The probe sets the seed once, leaves all subsequent choices to the CPU
and fires an ordinary centered pellet on the first visit after the
target's exclusion byte has cleared. Each target gets one HP before
the hit. The gate column records map command 2 removing the six spikes.

| Order | Seed | Eye commands | Fatal visits in order | Nose issued | Back to eyes after N dies | Fragment allocations | Gate |
| --- | --- | --- | --- | ---: | ---: | --- | ---: |
{chr(10).join(orders)}

The first eye issue spends three draws for pair, side and count.
A reduced issue spends two and writes both saved eye addresses. The
table records the active recipient. The [managed eye controls]({root}/XSharp.Tests/X1RangdaEyeTests.cs)
and [four forced commands]({root}/tools/parity/test_x1_fortress_victory.py#L252-L282)
already test the color choices. Here debris and surviving attacks can
consume random draws between commands. The seed alone does not predict
a later eye from the reduced table without that intervening work.

A stationary hit can land **one visit earlier** than the table's
conservative trigger. In independent LNR branches, a pellet on the
left eye misses at t131, then succeeds at either t132 or t133. The
nose rejects t280 and accepts t281 or t282. On t132 and t281 `+$30`
changes from one to zero before the receiver checks the pellet. Each
lethal hit leaves lifecycle four for the rest of that pass. The next
visit publishes `$80` to the corresponding byte in `$1F3F..41` and
releases the part. The room sees the last retirement one visit later.

## Wall and nose branches

The closure command `$03` runs twice, two visits apart. The shared
`$1F42` acknowledgement from the first wall starts the nose on the
second command visit, before both walls have retired. Columns 1–4
and 11–14 cover rows 1–11. The two inner columns use 601 and 599.
The other 66 cells use 600. Tests compare all 88 words, independently
of the six spikes in row 13.

* **LNR, lethal nose.** The left eye falls at t133. The room orders
  the nose at t202. At t282 the pellet lands, t283 publishes the
  negative nose flag and t284 takes `$88:ABD1`. The room resets
  `+$02/03` and issues R6 at t286. All 88 cells still match the closed
  state at the spike command and the t870 handoff.
* **LNR, same state before t282, no shot.** The nose records terrain
  contacts at {_seq(t for t, _ in cases["LNR"]["paired"]["contacts"])}.
  It enters the socket box on t492 and finishes its closing script on
  t577. Idle clears the signal on t578. Opening begins at t579.
  At t581/597/613/629 the closed-cell counts fall to 66/44/22/0.
  The other wall repeats each program one visit later. The original
  88 words are back before the next eye command at t648.
* **RLN, same state before t315, no shot.** Both eyes have retired.
  The nose reaches the box on t525 and finishes closing on t610.
  On t612 the room returns to the old close poll and on t613 it
  orders another launch. No reopening or fresh wall pair is required.

The [host room]({module}/RangdaRoom.cs#L165-L179) selects Opening whenever
an eye survives and the nose is no longer busy. The ROM separates
a retired nose from a returned one. The [host wall wait]({module}/RangdaRoom.cs#L230-L244)
also waits for both walls, and each [host restoration]({module}/RangdaWall.cs#L109-L138)
writes only one column. Compare the first visit of each pair in addition
to its final map. The [packaged test]({root}/tests/XSharp.LevelSmoke/RangdaSmoke.cs#L56-L94)
covers a live return and the restored map. A nose-first death with an
active eye is a separate regression case.

## Shared effects and terminal clock

The LNR run below keeps all 31 small slots available initially.
The first numeric column counts occupied records after the sweep.
The next columns count pointers consumed by the OAM writer. A pointer
can describe several pieces. The probe independently checks the
projected entries and their high table. These counts do not measure
final pixel visibility.

| t | Occupied | Fragments `$2B` | Nose follower `$3B` | Burst `$02` |
| ---: | ---: | ---: | ---: | ---: |
{chr(10).join(particles)}

The t282 impact creates 16 fragments and one burst. At t316 the
surviving fragments leave only 15 vacancies. The final eye fills those
slots and the centered burst gets none. These impact visits consume
48 and 45 random draws respectively. With NLR the third hit creates
only 11 fragments. Pool occupancy matters before the room starts its
own sequence.

| Order | Player `$18` | Player `$1E` | Scatter calls | Attempts | Allocated | RNG draws | Flash cue | `$1F23` |
| --- | ---: | ---: | --- | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(ends)}

Each 255-visit scatter tests the low two bits of `$0B9C`. In LNR the
attempts on t364, t368 and t372 find no slot. Each still consumes
three draws, one for the command and two for the coordinates.
The [host counter]({module}/RangdaRoom.cs#L181-L205) tests the remaining
duration from 255 through one. That gives 63 requests every time,
with two explicit coordinate draws before the [impact helper]({root}/XSharp/Engine/X1SmallEffectSlots.cs#L33-L39).
The ROM varies with global alignment. The room is still allocated when
the request and progression bytes become 1 and 2. Neither clock proves
when the next screen is presented.

## CPU boundaries and reproduction

D follows the current slot. DBR is `$86`. The room and regular pool
run in ascending address order after the hostile projectile sweep.
The small sweep follows in the same update. The multiplier control
returns the unsigned product of the last two operand writes. The
player and camera services remain gated. There is no full scheduler
RNG tick, no weapon travel between shots and no interrupt or device
simulation. On a successful small burst, the [separate suffix](../../../tools/parity/test_x1_cave_path.py) resumes at `$84:A484` after
stopping at the cartridge boundary. The omitted counter cannot be
consulted. The blocking command service is omitted.

| Bus | Headerless file | M/X bits | Instruction | Meaning |
| --- | --- | --- | --- | --- |
{chr(10).join(_sites(image))}

Follow the adjacent [room](../native-code/x1/x1-actor-5d.md),
[eye](../native-code/x1/x1-actor-5e.md), [nose](../native-code/x1/x1-actor-5f.md),
[wall](../native-code/x1/x1-rangda-bangda.md) and
[follower](../native-code/x1/x1-pool-f3cf-3b.md) notes for field layouts.
The pinned host comparison is source-level. Remaining checks include
a continuous-input clear, exact object-load timing, host update ordering,
debris rendering and the final HDMA image. These results apply to X1 only.

Run `python -B tools/parity/native_x1_rangda_orders.py --write` to
regenerate with the private image. Omit `--write` to compare, add
`--check-host` to inspect `{ENGINE[:9]}` when available locally and
run `python -B tools/parity/test_x1_rangda_orders.py` for regressions.
"""



if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--check-host", action="store_true")
    args = parser.parse_args()
    if args.check_host:
        check_host()
    rom = asm.load_game("X1")
    document = render(rom, describe(rom))
    if args.write:
        DEST.write_text(document, encoding="utf8", newline="\n")
    elif DEST.read_text(encoding="utf8") != document:
        raise SystemExit(f"Out of date: {DEST}")
    print("Checked six X1 Rangda orders, two nose returns and both handoffs.")
