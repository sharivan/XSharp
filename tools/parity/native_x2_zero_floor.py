"""B409. Follow the two X2 USA floor burst producers and all of their small-pool children."""
from collections import Counter
from dataclasses import dataclass, field

import annotated_routines as asm
from linux_movie_audit import require
from native_probe import Probe, Z
from native_x2_beetron_pieces import command, game
from native_x2_fragment_reads import draw
from test_x2_bank29_reunion import FIRST, SHOT, center_buster, fortress_scene, fortress_tick
from test_x2_slidame_contact import Watch, fork

DEST = asm.ROOT/"docs/parity/cloud-reviews/b409-zero-floor-bursts.md"
HOST = "12d90e3ea87b48a14846a9298e24379a6834dbf2"
HIT = {0: 1644, 7: 1819}
SMALL = range(0x1818, 0x1D18, 32)
RUBBLE = SMALL[0]
PARAMS = {FIRST: (-64, 38, 32, 20, 7), RUBBLE: (0, 0, 48, 16, 15)}
FRAMES = (5, 6, 6, 5, 5, 5, 7, 7, 7, 8, 8, 8, 9, 9, 9, 10, 10, 10, 11, 11, 13, 13)


@dataclass(frozen=True)
class Burst:
    tick: int
    source: int
    slot: int
    x: int
    y: int
    start: int
    end: int
    fractions: tuple


@dataclass
class Route:
    parts: int
    prior: bool
    calls: list = field(default_factory=list)
    bursts: list = field(default_factory=list)
    maps: list = field(default_factory=list)
    tremor: list = field(default_factory=list)
    clocks: dict = field(default_factory=dict)
    poses: dict = field(default_factory=dict)
    geometry: dict = field(default_factory=dict)
    steps: Counter = field(default_factory=Counter)


def track(p, route):
    """Read physical writes and register state before the instructions on the bounded path."""
    current = None
    hit = HIT[route.parts]
    t = hit

    def observe(pc):
        nonlocal current
        if pc in (0x2AA800, 0x2AA811):
            route.maps.append((t, p.a & 255))
        elif pc == 0x08DFB2:
            route.tremor.append((t, p.a & 255, p.x, p.y))
        elif pc == 0x08E10B:
            require(current is None and (p.db, p.m, p.ix) == (6, 8, 8), "Different region entry")
            d = p.d
            require(p.trace[-1] == (0x29C39C if d == FIRST else 0x02EA81), "Different caller")
            dx, dy, mx, my, mask = PARAMS[d]
            require((p.word(0), p.word(2), p.word(4), p.word(6), p.byte(8)) ==
                    (dx & 65535, dy, mx, my, mask), "Different region mask")
            origin = p.word(d+5), p.word(d+8)
            require(origin == ((3754, 442 if route.parts else 441) if d == FIRST else (3688, 437)),
                    "Different source location")
            if d == RUBBLE:
                require(p.word(d+10) == 0x063F and p.byte(d+0x1A) == 59-(t-hit), "Different auxiliary timer")
            clock = p.byte(0x09CC)
            require(clock == t & 255, "Global clock drift")
            seed = p.word(0x09D6)
            next_seed = draw(seed) if not clock & 15 else seed
            route.calls.append((t, d, clock, seed))
            if clock & mask:
                current = (d, seed, next_seed, None)
            else:
                a = draw(next_seed)
                b = draw(a)
                x = origin[0]+dx+(a & mx)
                y = origin[1]+dy+(b & my)
                slot = next(s for s in SMALL if not p.byte(s))
                frac = p.byte(slot+4), p.byte(slot+7)
                current = (d, seed, b, Burst(t, d, slot, x, y, seed, b, frac))
        elif current is not None:
            d, seed, expected, event = current
            if pc == 0x08CB42:
                route.steps[t, d] += 1
            elif pc == 0x08E161:
                require(event and (p.m, p.ix, p.word(0), p.word(2), p.word(4)) ==
                        (16, 8, event.x, event.y, 0x0508), "Different spawn request")
            elif pc == 0x08E0C7:
                require(event and (p.m, p.ix, p.x, p.p & Z) == (8, 16, event.slot, Z),
                        "Allocator did not choose the first free slot")
            elif pc == 0x08E0EE:
                require(event and p.m == p.ix == 16 and p.x == event.slot, "No successful commit")
                s = p.x
                require((p.byte(s), p.word(s+10), p.byte(s+22), p.byte(s+24), p.word(s+5), p.word(s+8)) ==
                        (1, 0x0502, 8, 0, event.x, event.y), "Different committed child")
                require((p.byte(s+4), p.byte(s+7)) == event.fractions, "Fractions changed")
                route.bursts.append(event)
            elif pc == 0x08E166:
                require((p.d, p.m, p.ix, p.word(0x09D6)) == (d, 8, 8, expected), "Different RNG exit")
                require(route.steps[t, d] == int(not t & 15)+2*int(event is not None), "Wrong number of draws")
                current = None

    p.trace = Watch(observe)
    for t in range(hit, hit+84):
        trace = fortress_tick(p, t, player=True)
        require(current is None and 0xEA07 not in trace, "Unexpected task boundary")
        if t == hit:
            require(0x29C325 in trace and p.byte(FIRST+0x27) == (255 if route.parts else 0),
                    "Different floor trigger")
        if t == hit+61:
            require(trace.index(0x29C36E) < trace.index(0x29C378) < trace.index(0x29C37B),
                    "Different final order")
        if t <= hit+61:
            aux = p.byte(RUBBLE+0x1A) if p.byte(RUBBLE) and p.word(RUBBLE+10) == 0x063F else None
            route.clocks[t] = p.byte(FIRST+0x33), aux
        yield t, p


def window(base, parts, prior, ready=None):
    route = Route(parts, prior)
    p = fork(base)
    if prior:
        p.put(0x7FCD91, 1)
    for t, p in track(p, route):
        active = []
        for ev in route.bursts:
            age = t-ev.tick
            s = ev.slot
            if age == len(FRAMES):
                require(not p.byte(s), "Expected release on the next visit")
            if not 0 <= age < len(FRAMES):
                continue
            require((p.byte(s), p.word(s+10), p.word(s+5), p.word(s+8), p.byte(s+0x17) & 127) ==
                    (1, 0x0502, ev.x, ev.y, FRAMES[age]), "Changed burst lifetime or pose")
            route.poses[ev.tick, s, age] = p.byte(s+0x17) & 127
            active.append(ev)
        if not active or ready is None:
            continue
        actors, items = command(p, ready)
        require((p.word(0x1E5D), p.word(0x1E60)) == (3584, 272), "Unexpected camera")
        for ev in active:
            group = [a for a in actors if a.owner == ev.slot]
            require(len(group) == 1 and (group[0].queue, group[0].group, group[0].attr) ==
                    (0, 8, 4), "Different child submission")
            pieces = [a.entry for a in items if a.owner == ev.slot]
            visible = sum(any(((e.y+j) & 255) < 224 for j in range(e.side)) for e in pieces)
            require(visible and all(0 <= e.x < 256 for e in pieces), "Outside the viewport")
            route.geometry[ev.tick, ev.slot, t-ev.tick] = len(pieces), visible
    return route


def controls(image, producer, clock, full=False):
    """Isolate the caller. Check every low nibble and a blocked pool with the same seed."""
    p = Probe(image, d=producer, db=6)
    p.put(0x09CC, clock)
    p.put(0x09D6, 0x9E1B, 2)
    p.put(producer, 1)
    p.put(producer+5, 3754 if producer == FIRST else 3688, 2)
    p.put(producer+8, 442 if producer == FIRST else 437, 2)
    if full:
        for s in SMALL:
            p.put(s, 1)
    if producer == FIRST:
        p.run(0x29C37B, stop={0x29C3A0}, limit=4000)
    else:
        p.run(0x02EA66, limit=4000)
    slot = next((s for s in SMALL if p.word(s+10) == 0x0502), None)
    return (p.trace.count(0x08CB42), p.trace.count(0x08E161), slot, p.word(0x09D6), p.m, p.ix)


def collect(image):
    result = {}
    ready = game.cx.Ready(image)
    for parts, hit in HIT.items():
        for t, p, trace, _ in fortress_scene(image, parts, hit-1, player_from=4):
            if t == 921 and not parts:
                center_buster(p, FIRST, 2)
                p.put(SHOT+10, 1)
        require(t == hit-1 and p.byte(FIRST+0x0F) & 64 and not p.byte(0x7FCD91), "No floor marker")
        result[parts, False] = window(p, parts, False, ready)
        result[parts, True] = window(p, parts, True)
    return result


def listing(image):
    for pc, m, x, note in (
        (0x29C321, 8, 8, "Copy marker bit 6 into V. V clear waits."),
        (0x29C325, 8, 8, "A nonzero previous change skips program 9 and subtype 6."),
        (0x29C336, 8, 8, "Try to reserve the auxiliary producer."),
        (0x29C33C, 8, 8, "Apply foreground program 11 on both paths."),
        (0x29C348, 8, 8, "Start a separate 60/6/1 tremor."),
        (0x29C352, 8, 8, "Start the main countdown at 60."),
        (0x29C358, 8, 8, "Decrement the main countdown before the branch."),
        (0x29C35A, 8, 8, "Zero still goes straight to the region call."),
        (0x29C36E, 8, 8, "On underflow apply program 13 at (3824,416)."),
        (0x29C378, 8, 8, "Request the last window before the last burst check."),
        (0x29C39C, 8, 8, "Run with D pointing at Zero."),
        (0x02EA5E, 8, 8, "Decrement the producer countdown, including the setup visit."),
        (0x02EA62, 8, 8, "On zero release the producer instead of sampling again."),
        (0x02EA81, 8, 8, "Tail-call with D pointing at the small slot."),
        (0x08E126, 8, 8, "Test the global clock against the caller's byte mask."),
        (0x08E131, 16, 8, "Mask the first position draw."),
        (0x08E148, 16, 8, "Mask a separate draw for Y."),
        (0x08E161, 16, 8, "Try a small allocation after both draws."),
        (0x08E0C7, 8, 16, "Z clear means no free slot. Skip all child stores."),
        (0x08E0EB, 16, 16, "Finish the integer coordinates without clearing fractions.")):
        ins = asm.decode(image, pc, m, x)
        yield (f"| `{asm.label(pc)}` | `{asm.offset(pc):06X}` | {m}/{x} | "
               f"`{ins.mnemonic} {ins.operand}` | {note} |")


def render(image, result):
    rows = []
    for parts in HIT:
        for ev in result[parts, False].bursts:
            fx, fy = ev.fractions
            rows.append(f"| {parts} | {ev.tick} | `{ev.source:04X}` | `{ev.slot:04X}` | "
                        f"{ev.x}, {ev.y} | `{fx:02X}/{fy:02X}` | `{ev.start:04X} → {ev.end:04X}` | "
                        f"{ev.tick+len(FRAMES)} |")
    schedule = " ".join(f"{k:02X}" for k in FRAMES)
    counts = []
    for parts, h in HIT.items():
        for prior in (False, True):
            r = result[parts, prior]
            counts.append(f"| {parts} | {int(prior)} | {h} | {len(r.calls)} | "
                          f"{sum(b.source == FIRST for b in r.bursts)} | {sum(b.source == RUBBLE for b in r.bursts)} "
                          f"| {sum(r.steps.values())} | {len(r.poses)} | `{r.bursts[-1].end:04X}` |")
    return f"""# B409. Two independent burst producers at the X2 floor opening

Zero continues to emit explosions **after** the floor marker.
A second, optional small actor covers a higher band. In both
controlled routes, Zero produces eight children and the small
actor produces four. With the prior-change flag set the eight
from Zero remain. The tremor starts on all four paths.

## Clocks and positions

Let H be the visit that sees bit 6 of Zero's `+$0F`. With
`$7F:CD91` clear, Zero applies foreground program 9 and requests
a `$3F/06` actor. In either case Zero applies program 11, decrements
`+$27`, requests a tremor with A/X/Y = 60/6/1 and loads `+$33`
with 60. The region checks use the global byte `$09CC`.
All offsets and coordinates in the next table are decimal.

| Owner | Visits to `$08:E10B` | Clock condition | Integer X | Integer Y |
|---|---|---|---|---|
| Zero, D = `$0D18` | H+1 through H+61 | `(clock & 7) == 0` | `Zero.X − 64 + (rX & 32)` | `Zero.Y + 38 + (rY & 20)` |
| Auxiliary, D = `$1818` here | H through H+58 | `(clock & 15) == 0` | `3688 + (rX & 48)` | `437 + (rY & 16)` |

Zero is at (3754,441) after the duel or (3754,442) with all
parts. The lower band's Y variation has values 0, 4, 16 or 20.
The upper producer decrements `+$1A` on creation and releases
on H+59 at zero. Zero's countdown reaches zero on H+60.
On H+61 it wraps to `$FF`. Program 13, then message request
`$14`, precede a final region check on that same visit.
For the all-parts fixture this last check succeeds on 1880.
The duel's last successful one is 1704, with its last check on 1705.

The 65C816 executes Zero first, then the small pool. On a common
clock boundary each caller consumes one extra draw before two
independent position draws. At clock residue 8 modulo 16 only
Zero samples the two positions. Masking makes this different from
drawing a uniform coordinate inside a rectangle. The first available
small slot is tested after sampling. Pool exhaustion preserves the
same random advance. All 16 low nibbles were checked separately
with room available and with the pool full.

## Controlled runs

Start with stage 5 event `$29:E704`, player active from visit 4
and the Start-held text fixture. The duel injects the
[2 → 1 contact](b408-zero-receiver.md) on 922. The all-parts route
requires no hit. Fork each route immediately before H, changing
only `$7F:CD91` to one in the control. This isolates the branch.
It does not replay an earlier strike. Visits and allocations
depend on the input clock, previous pool use and RNG state.
Draw counts cover the two region services only.

| Parts | Prior | H | Region calls | Zero children | Auxiliary children | Draws | Child updates | Last RNG |
|---|---|---:|---:|---:|---:|---:|---:|---|
{chr(10).join(counts)}

The following records are the runs with the prior-change flag
clear. Source, destination, fractions and RNG words are hex.
The allocator retains the two old fractions at `+$04/07`.
Each RNG pair is sampled on region entry and exit at `$09D6`.

| Parts | Visit | D | Slot | X, Y | Fractions | RNG | First free visit |
|---|---:|---|---|---|---|---|---:|
{chr(10).join(rows)}

All children have ID `$02`, subtype `$05` and group `$08`.
The small scan advances them on their allocation visit. In this
fixture all 24 remain active for 22 updates each. The low seven
bits of `+$17` on those visits are `{schedule}`.
Each route with the flag clear has 264 child submissions to
selector 0 and 1,092 child OBJ pieces. The CPU packer and resident
CX4 program agree on every piece. Each piece intersects the
256 × 224 viewport at camera (3584,272) even when the center
is below the last line. This comparison counts geometry only.
Opacity, the shaking display, background priority and full
XSharp output remain separate checks.

## Selected instructions

Offsets use the headerless X2 USA image. M/X are accumulator and
index widths in bits. DBR is `$06` at the region entries. Scratch
words `$0000/02` carry offsets then integer positions. Words
`$0004/06` carry masks before `$0004` becomes `$0508`.
Byte `$0008` selects the cadence. See the [marker and wall](../native-code/x2/x2-shared-29c2e4.md),
[auxiliary](../native-code/x2/x2-pool-f653-3f.md) and
[child](../native-code/x2/x2-pool-f653-02.md) records.

| SNES | ROM | M/X | Instruction | Effect |
|---|---|---|---|---|
{chr(10).join(listing(image))}

## Engine handoff

At `{HOST}`
`X2FinalZeroControl.cs` lines 347–366 set the marker results,
decrement the debris timer and open the right side on underflow.
`X2FinalZero.cs` lines 142–149 create `Rubble` on `ClearFloor`.
`X2FinalEffect.cs` lines 55 and 125–134 use the upper origin
and the modulo-16 mask. There is no corresponding per-visit
request from Zero in `Phase.Debris`. Check the lower band on
every debris visit, including the transition to farewell, with
the previous phase available to the caller. Keep the auxiliary
allocation conditional. Verify reservation order on visits 1824
and 1880 before comparing the two bands on screen. The subsequent
drop to Sigma is tracked separately under B275.

From `tools/parity` set `XSHARP_TEST_ROM_X2` to the private
headerless image. Run `python -B -m unittest test_x2_zero_floor`
or regenerate with `python -B native_x2_zero_floor.py --write`.
"""


def main():
    import argparse

    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    image = asm.load_game("X2")
    output = render(image, collect(image))
    if args.write:
        DEST.write_text(output, encoding="utf-8", newline="\n")
    elif output != DEST.read_text(encoding="utf-8"):
        raise SystemExit("Different Zero floor report")


if __name__ == "__main__":
    main()
