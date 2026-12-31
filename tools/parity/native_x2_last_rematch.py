"""B405/B406. Join a final Ostrich rematch to Sigma and isolate the inherited logic tick and RNG seed."""
import argparse
from hashlib import sha256
import json
from typing import NamedTuple

import annotated_routines as asm
from native_probe import M, X, Probe
from native_x1_factory_chute import check, sites
import native_x2_rematch_camera as camera
import native_x2_sigma_departure as departure
import native_x2_sigma_hub as hub
import test_x2_crab_rematch as route


DEST = asm.ROOT / "docs/parity/cloud-reviews/b405-b406-last-rematch.md"
ORDER = (0x08F095, 0x08F099, 0x08F0A8, 0x08E2FA, 0x08E2FF, 0x08F0AC, 0x08F0AE, 0x009932)
SITES = (
    (0x08F095, 8, 8, "D=$0D18. Query the rematch condition as the Ostrich retires."),
    (0x08F099, 8, 8, "Z set selects a rematch return."),
    (0x08F0A8, 8, 8, "Enter the shared return routine before setting this boss's bit."),
    (0x08E2FA, 8, 8, "Select the hub checkpoint."),
    (0x08E2FF, 8, 8, "Signal a room transfer with bit seven."),
    (0x08F0AC, 8, 8, "Supply the Ostrich completion bit."),
    (0x08F0AE, 8, 8, "OR A into the rematch mask. Z set against the old mask means this bit was clear."),
    (0x009932, 8, 8, "D=0. Consume the negative signal by selecting stage phase $0E."),
    (0x2AEFCF, 8, 8, "D=$1518. Test the grounded bit at $0A03."),
    (0x2AEFD6, 8, 8, "Require all eight bits on the same visit as ground contact."),
    (0x2AEFDC, 8, 8, "Latch phase two before holding X and requesting the window."),
    (0x2AEFFA, 8, 8, "The next visit reads the running stage clock."),
    (0x08E126, 8, 8, "An even tick admits a point in this scene."),
    (0x08E161, 16, 8, "Pass the selected point to the small-slot service."),
    (0x2AEFF2, 8, 8, "After the window, publish a positive signal in place of the room-transfer path."),
    (0x2AEFF7, 8, 8, "Promote the stage variant while preserving checkpoint one."),
    (0x08B23F, 8, 8, "D=$09D8. Publish departure after the 21st rise step."),
)


class Case(NamedTuple):
    name: str
    clock: int
    seed: int
    run: hub.Run
    stats: hub.Stats


class Result(NamedTuple):
    hits: tuple
    stores: tuple
    cases: tuple
    player: list


def digest(run):
    rows = [run.rows[i] for i in range(len(run.rows))]
    return sha256(json.dumps(rows, separators=(",", ":")).encode("ascii")).hexdigest()


def observe(p, name, used, *, clock=None, seed=None):
    q = hub.copy_hub(p)
    if clock is not None:
        q.put(0x09CC, clock)
    if seed is not None:
        q.put(0x09D6, seed, 2)
    run = hub.run(q, "start", used)
    return Case(name, q.byte(0x09CC), q.word(0x09D6), run, hub.distribution(run))


def join(victory):
    """Use the unmodified post-battle WRAM. Replace only the instrumentation used in the camera study."""
    used = set(victory.executed)
    check((victory.research.enter[0], victory.research.room[0], victory.research.requests) ==
          ((2767, 0, 1, 191), (2767, 0, 8, 191), [5, 0, 0]), "Prior mask or math profile changed")
    check((victory.d, victory.s, victory.db, victory.m, victory.ix) == (0, 511, 6, 8, 8), "Wrong transfer entry")
    hits = tuple((i, hp) for i, hp, *_ in victory.research.hits)
    stores = tuple(tuple(rec) for rec in victory.markers if rec[1] in ORDER)
    check(tuple(pc for pc in victory.trace if pc in ORDER) == ORDER, "Unexpected battle release order")
    check(tuple(victory.byte(a) for a in (0x09FF, 0xD2, 0x1FB4, 0x1F36, 0x1FD9)) == (16, 14, 1, 128, 255),
          "Final rematch did not reach the completed mask")
    actual = hub.copy_hub(victory)
    actual.__class__ = Probe
    del actual.research
    erased, _, position, tick, _, _ = route.transfer(actual)
    check((erased, position, tick, actual.byte(0x1FD9)) == ((2767, 0, 1, 255), (512, 768, 384, 768), 108, 255),
          "The last pad did not transfer to the cleared hub")
    first = observe(actual, "Last fight", used)
    player, _, _ = departure.departure(first.run.saves[333], used)
    base = hub.approach(actual.image)
    tick, seed = base.byte(0x09CC), base.word(0x09D6)
    cases = (first, observe(actual, "Clock only", used, clock=tick),
             observe(actual, "Seed only", used, seed=seed),
             observe(actual, "Clock and seed", used, clock=tick, seed=seed),
             observe(base, "B405 reference", used))
    check(cases[-2].run.rows == cases[-1].run.rows, "Additional scene fields differ after matching clock and seed")
    for pc, m, ix, _ in SITES:
        flags = (M if m == 8 else 0) | (X if ix == 8 else 0)
        check((pc, flags) in used, f"Missing executed width {m}/{ix} at {pc:06X}")
    return Result(hits, stores, cases, player)


def describe(image):
    return join(camera.victory(image, prior_mask=0xBF))


def chart(cases):
    lines = []
    for c in cases:
        first = hub.timeline(c.run)[1]
        x, y = c.run.rows[first].point
        lines.append(f"| {c.name} | {c.clock} | {c.seed:04X} | {first} | {x},{y} | "
                     f"{c.stats.last} | {c.stats.shake} | {c.run.rows[398].camera[1]} |")
    return "\n".join(lines)


def population(cases):
    lines = []
    for c in cases:
        s = c.stats
        xmin, xmax, ymin, ymax = s.bounds
        boxes = " / ".join(map(str, s.boxes))
        lines.append(f"| {c.name} | {xmin}–{xmax} | {ymin}–{ymax} | {boxes} | "
                     f"{s.early[0]} / {s.early[1]} | {s.ordinary} | {s.retained} |")
    return "\n".join(lines)


def render(image, result):
    hits, _, cases, player = result
    first = cases[0]
    times = ", ".join(f"{t}→{hp}" for t, hp in hits)
    fingerprints = "\n".join(f"| {c.name} | `{digest(c.run)}` |" for c in cases)
    return f"""# X2 B405–406 · The final Ostrich fight changes the hub effect clock

**Carry the running logic tick and random state through the transfer.**
After an actual last fight, the first burst is one visit earlier than in
the [B405 reference](b405-sigma-hub.md). The hub schedules five shake
requests instead of six and the first point moves from (518,958) to
(486,1021). Both paths still issue 187 bursts, start the message task
on visit 117 and finish the observed stage scan on visit 398.

Replacing only the incoming logic tick restores the original schedule.
It leaves different positions. Replacing the incoming random word as
well reproduces every recorded field on all 399 reference visits. These
two inputs are sufficient for this measured pair of histories. The tests
do not establish that every other route is independent of other state.

## Last victory and return

Use the project X2 USA image and the [B400–401 camera route](b400-b401-rematch-camera.md).
Immediately before transferring from the entrance into the hub for the
first time, give $1FD9 the seven earlier clear bits $BF. This leaves
Overdrive Ostrich available. Both the hub and the arena transfer retain
$BF. The seven earlier fights are outside the fixture. This replaces
B405's direct supply of $FF with the actual last fight and return.

Room visit indices reset at each new room. The player enters the
Ostrich battle with 16 health against 32. Movement, equipment and fire
inputs yield these eleven damage observations, written as arena visit
and remaining enemy health.

{times}.

X keeps 16 health. As in B400–401, the projectile bridge supplies five
integer division results and the separate defeat-task status schedule is
fed back at its measured visits. On arena visit 2270, D=$0D18 and DB=$06
at all three observed writes. The boss first selects checkpoint one,
then publishes $80 at $1F36. Only then does the bit-set instruction
append $40 to $BF. The stage chooses phase $0E with the new $FF mask in
place. The transfer starts with D=0, S=$01FF, DB=$06 and 8-bit A/X/Y.
No subsequent mask, stage, position, checkpoint or player action is
supplied to the principal run.

At hub release X is at (512,768), camera (384,768), with checkpoint one
and the full mask intact. Define **t0** as the first gameplay pass here.
Use the B405 Start schedule and the same slot-three message worker. The
stage itself receives no pad input. The window request still occurs at
t24, now on logic tick {first.run.rows[24].tick}. The next pass sees
tick {first.run.rows[25].tick}. Its two displacement draws are
{first.run.rows[25].draws[0]} and {first.run.rows[25].draws[1]}, measured from
the lower coordinate bounds (384,768). Tick parity explains the immediate
allocation. The grant never emits a burst during the requesting visit.

## Clock and random-state controls

The three middle rows fork the same **post-battle** arrival before t0.
Substitute the reference byte at $09CC, the reference little-endian
word at $09D6 or both. The last row reruns the independent B405 route.
First and last refer to birth visits, not the lifetime of a visible effect.

| arrival | $09CC decimal | $09D6 hex | first | first world X,Y | last | shakes | camera Y after t398 |
|---|---:|---:|---:|---|---:|---:|---:|
{chart(cases)}

- With incoming 108, shake requests occur at t83, 147, 211, 275 and 339.
  With 139 they occur at t52, 116, 180, 244, 308 and 372.
- In every run, 46 births precede the text worker, 83 occur while it
  runs, 25 occur during the window close and 33 from positive completion
  through the last stage pass.
- Relative to (512,896), ties count rightward and downward. Quadrants
  below use upper left, upper right, lower left, lower right. Early
  releases at ages one and two follow a missed visibility check. A
  normal release has age 22. Live slots are counted at the cutoff.

| arrival | X bounds | Y bounds | quadrants | early 1 / 2 | normal | live |
|---|---|---|---|---|---:|---:|
{population(cases)}

## The player clock is stable

All five runs agree on the gate phase, busy byte, window state, task
state, worker visits, program fetch count and the stage exit tuple on
every visit. The worker releases at t282, the window finishes at t332
and the stage promotes variant four at t333. On the **last fight** path,
the additional [B406 player replay](b406-sigma-departure.md) again sees
a delay of {player[3].wait}, no celebration request and no pose. The
rise moves 21 times. At t398 the room timer is {player[-1].room},
Y is {player[-1].height // 256}+{player[-1].height % 256}/256 and $1F36=$FF.
Checkpoint one remains unchanged. This is a CPU fixture with the same
loader waits, queue stubs, message scheduling and final stop boundary as
B405. It does not cover the next campaign load, rendering or hardware
frame counts.

For an engine comparison, record both inherited values at the **release**
of the final transporter. A replay that seeds the point generator
correctly but restarts the effect clock can still get both the shake
schedule and the positions wrong. The first burst on t25 is a useful
counterexample to a fixed two-visit delay after the window request.
These controls make no new assertion about the compiled renderer.

## Executed instructions

The offsets refer to the headerless image. The selected sites require
the stated widths in the trace. The earlier B405 and B406 pages contain
the two dispatch tables, the message slot and the remaining player gates.

| bus / ROM | A / X,Y bits | decoded instruction | observed role |
|---|---|---|---|
{sites(image, SITES)}

## Reproduction

Use the private approved image in `XSHARP_TEST_ROM_X2`. The longer test
runs the final arena and five complete hub schedules. The SHA-256 values
cover the ordered B405 observation rows encoded as compact ASCII JSON.
Every row has the 16 fields declared in
[`native_x2_sigma_hub.Row`](../../../tools/parity/native_x2_sigma_hub.py).
The observations exclude ROM bytes, graphical assets and savestates.

| arrival | observation digest |
|---|---|
{fingerprints}

```sh
python tools/parity/native_x2_last_rematch.py --write
python -m unittest tools/parity/test_x2_last_rematch.py -v
```
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    image = asm.load_game("X2")
    page = render(image, describe(image))
    if args.write:
        DEST.write_text(page, encoding="utf-8", newline="\n")
    check(DEST.read_text(encoding="utf-8") == page, "Regenerate the last-rematch report with --write")


if __name__ == "__main__":
    main()
