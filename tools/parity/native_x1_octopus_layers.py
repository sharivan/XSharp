"""B344. Replay the cartridge's submitted effect slots through the compiled sprite lists."""
import argparse
from hashlib import sha256
import os
from typing import NamedTuple

import annotated_routines as asm
import managed_x1_octopus_layers as host
import native_x1_sigma3_defeat as native
from native_x1_factory_chute import sites
from native_x1_sigma3_defeat import B, SLOTS, require

PAGE = asm.ROOT / "docs/parity/cloud-reviews/b344-octopus-layers.md"
STAGES = (1, 11)


class Lists(NamedTuple):
    smoke: tuple
    bursts: tuple
    body: bool

    def back_to_front(self):
        return (("B",) if self.body else ()) + ("X",) + tuple(
            f"{kind}{slot}" for kind, slots in (("E", self.bursts), ("S", self.smoke))
            for slot in reversed(slots)
        )


def switched(source, age):
    """Toggle the live player plane between two pairs. Existing slots retain their original bits."""
    for first in (2, 3):
        p = native.Passage(source)
        for u in range(64, 69):
            bits = first if u == 64 else 5 - first
            p.put(0xBB9, (p.byte(0xBB9) & 0xCF) | bits << 4)
            native._advance(p, age, u)
            require((p.byte(B + 17) & 0x30, p.byte(B + 18)) == (0x20, 4), "Body followed the player")
            for i in range(4 if u == 68 else 2):
                slot = SLOTS[i]
                actual = ((p.byte(slot + 17) >> 4) & 3, p.byte(slot + 18))
                require(actual == (first if i < 2 else 5 - first, 0 if i & 1 else 255),
                        "Effect plane must follow the player only on creation")


def timeline(image, stage):
    # The optional water calculation is downstream of OBJ ordering.
    p, _, _, _ = native._room(image, 1, stage)
    age = native._opening(p, 1)
    p = native.Passage(p)
    native._strike(p, 1, age, 0, True)
    records = []
    for u in range(396):
        if u == 64:
            switched(p, age)
        native._advance(p, age, u)
        submitted = u < 374
        require(native._queued(p, 3) == ((B,) if submitted else ()), "Body list")
        if submitted:
            require((p.byte(B + 10), (p.byte(B + 17) >> 4) & 3, p.byte(B + 18)) == (7, 2, 4), "Body selector")
        lists = []
        for queue, actor, selector in ((0, 9, 255), (1, 2, 0)):
            slots = native._queued(p, queue)
            require(tuple(sorted(set(slots))) == slots, "Effect sweep order")
            for addr in slots:
                require(addr in SLOTS and (p.byte(addr + 10), (p.byte(addr + 17) >> 4) & 3, p.byte(addr + 18))
                        == (actor, 3 if stage == 1 else 2, selector), "Effect selector")
            lists.append(tuple(SLOTS.index(addr) for addr in slots))
        smoke, bursts = lists
        require(not set(smoke) & set(bursts), "Two users of one effect record")
        if p.effect:
            owner, addr = p.effect
            require(owner == B and SLOTS.index(addr) in bursts, "Birth missing from the queue")
        if u in (64, 87, 88, 100, 373, 374, 394):
            _, packed = native._pack(p)
            for queue in (0, 1, 3):
                require(packed.queues[queue] == native._queued(p, queue), "Unexpected packed order")
            if u == 394:
                require(len(bursts) == 1 and not p.byte(SLOTS[bursts[0]]), "Terminal submission")
        records.append(Lists(smoke, bursts, submitted))
    return records


class Measurement(NamedTuple):
    first: dict
    toggles: dict
    trace: dict
    orders: dict
    digest: str


class Counts(NamedTuple):
    changes: int
    burst_behind: int
    smoke_behind: int
    all_correct: int


def compare(data, lines):
    stream = iter(lines)
    first, toggles, trace, orders = {}, {}, {}, {}

    def take(*values):
        tokens = next(stream, "").split()
        prefix = list(map(str, (stage, *values)))
        require(tokens[:len(prefix)] == prefix, f"Expected {prefix}, observed {tokens}")
        return tuple(tokens[len(prefix):])

    for stage, timeline in data.items():
        upper = int(stage == 1)
        first[stage] = take("F", upper, 0, 0, upper, -1, 255, 0)
        toggles[stage] = tuple(map(int, take("G")))
        require(toggles[stage] == (1 - upper, 0, upper, 0, 1 - upper), "Unexpected layer after switching X")
        for mode in host.MODES:
            for u, visit in enumerate(timeline):
                observed = take(mode, "T", u)
                expected = visit.back_to_front()
                require(sorted(observed) == sorted(expected), "Missing visit members")
                if mode == "C":
                    require(observed == expected, "Combined control failed")
                trace[stage, mode, u] = observed
            for i, admission in enumerate(host.ORDERS):
                result = take(mode, "P", i)
                require(sorted(result) == sorted(admission), "Missing insertion members")
                if mode == "C":
                    require(result == timeline[64].back_to_front(), "Combined admission control failed")
                orders[stage, mode, admission] = result
        require(trace[stage, "N", 64] == first[stage], "Isolated list differs from first activation")
    require(next(stream, None) is None, "Unexpected host records")
    return Measurement(first, toggles, trace, orders, sha256(("\n".join(lines) + "\n").encode()).hexdigest())


def counts(data, measured, stage, mode):
    order = [measured.orders[stage, mode, key] for key in host.ORDERS]
    expected = data[stage][64].back_to_front()
    return Counts(sum(measured.trace[stage, mode, u] != visit.back_to_front()
                      for u, visit in enumerate(data[stage])),
                  sum(row.index("B") > row.index("E1") for row in order),
                  sum(row.index("B") > row.index("S0") for row in order),
                  order.count(expected))


def failures(data, measured, stage, mode):
    """Visits with at least one submitted burst ordered behind the body."""
    result = []
    for u, visit in enumerate(data[stage]):
        if visit.body and visit.bursts:
            row = measured.trace[stage, mode, u]
            if any(row.index("B") > row.index(f"E{i}") for i in visit.bursts):
                result.append(u)
    return result


def render(image, data, measured):
    require(data[1] == data[11], "Differences between room queues")
    url = f"https://github.com/sharivan/XSharp/blob/{host.REVISION}"
    report = url + "/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r197-launch-octopus-rematch-explosion-priority-b344"
    engine = url + "/XSharp/Engine"
    entities = engine + "/Entities"
    samples = []
    controls = []
    for stage in STAGES:
        for u in (64, 87, 88, 100, 373, 374, 394, 395):
            target = " ".join(data[stage][u].back_to_front())
            order = " ".join(measured.trace[stage, "N", u])
            samples.append(f"| {stage} | {u} | `{target}` | `{order}` |")
        for mode in host.MODES:
            delta, burst, smoke, correct = counts(data, measured, stage, mode)
            controls.append(f"| {stage} | {mode} | {delta} | {burst} | {smoke} | {correct} |")
    triggers = ((0x81C46A, 8, 8, "Store selector $04 on the body."),
                (0x81C9F0, 8, 8, "C set from the phase comparison hides the body from u374."),
                (0x81EFF9, 8, 8, "Read the live player attribute at smoke initialization."),
                (0x81EFFC, 8, 8, "Keep the priority pair before OR with $04."),
                (0x81F008, 8, 8, "Select queue $FF for smoke."),
                (0x81EE90, 8, 8, "Keep the same priority bits for the burst."),
                (0x81EE96, 8, 8, "Select queue $00 for the burst."),
                (0x8280E1, 8, 8, "Read the submitter's +$12."),
                (0x8280E3, 8, 8, "N clear uses X directly. N set maps $FF to $0A."),
                (0x80D598, 8, 16, "Consume counts $E7–$E9, including smoke and burst."),
                (0x80D59E, 8, 16, "Visit X after the three fixed armor records."),
                (0x80D5A1, 8, 16, "Start the later group at $EA, including the boss."))
    return f"""# B344 · Launch Octopus, smoke and burst insertion

**The Sigma III first scatter places the burst in front of the body
in this controlled order.** The same layer can reverse them if the
boss enters after an effect. Of 24 possible insertion orders with one
player, body, burst and smoke, 16 place the burst behind Octopus.
These are sensitivity tests. Their count gives no probability for a
real fight. [R197]({report}) still needs the live order at the reported frame.

The [native overlap study](b344-sigma3-defeat.md) found a burst
winning at (164,139) on u373 before water composition. Here the
cartridge contributes every submitted slot from u0 (the lethal
pellet) through u395. The managed control separates the initial
allocation, list ordering and player plane. No GPU pixels, alpha
blending or high BG2 layer are sampled.

## First two pairs on the compiled path

X is present first. An Octopus at slot `$0E68` follows. The fixture
uses the [default player layer]({engine}/IO/SpriteLayers.cs#L46-L51)
for each stage, strict physics, original slots, empty frame geometry,
an empty small pool and no package overrides. It calls
[AdvanceX1Explosions]({entities}/Enemies/Bosses/Boss.cs#L529-L567)
at effect tick 3 (u64, global counter 480). Both new effects run
[CompleteEntitySpawn]({engine}/BaseEngine.cs#L2168-L2227). The
compiled body has no released queue. Smoke reports `$FF` and the
burst reports `$00`.

**B** denotes the body, **X** a player order marker, **S** smoke
and **E** a burst. Numbers are zero-based small slots, with address
`$1928 + slot × $20`. Lists read from back to front. The native
player marker reserves its position between queue groups without
asserting a player pixel. The fixture uses a live X for that marker.

| Stage | X host layer | Native smoke / burst priority | Host smoke / burst layer | First host order |
| ---: | ---: | ---: | ---: | --- |
| 1 | 1 | 3 / 3 | 0 / 1 | `{" ".join(measured.first[1])}` |
| 11 | 0 | 2 / 2 | 0 / 0 | `{" ".join(measured.first[11])}` |

The cartridge always gives the boss priority 2. Both new effects
sample bits 4–5 of `$0BB9` **once at creation**. Changing these
bits after u64 leaves slots 0 and 1 unchanged. Slots 2 and 3 take
the new pair at u68. Both directions are checked in both rooms.
In a separate host control the first effects remain alive, X changes
layer, and effect tick 7 creates the next pair.

| Host stage | X after change | First smoke / burst | Second smoke / burst |
| ---: | ---: | ---: | ---: |
| 1 | {measured.toggles[1][0]} | {measured.toggles[1][1]} / {measured.toggles[1][2]} | {measured.toggles[1][3]} / {measured.toggles[1][4]} |
| 11 | {measured.toggles[11][0]} | {measured.toggles[11][1]} / {measured.toggles[11][2]} | {measured.toggles[11][3]} / {measured.toggles[11][4]} |

[Small explosions]({entities}/Effects/X1SmallExplosionEffect.cs#L55-L70)
follow X at spawn. [Boss smoke]({entities}/Effects/X1BossSmoke.cs)
remains on layer 0. This explains the mixed planes in stage 1.
The stage 11 default already puts all four on the same plane.

## Persistent render lists

The native caller starts the regular room sweep at t1 and takes the
fatal pellet at t416. The late branch retains the previous study's
zero-player-HP control from u61. Slot membership comes from the
submitted lists, including the inactive terminal burst at u394.
The managed comparison supplies those memberships to
[the compiled insert and remove methods]({engine}/BaseEngine.cs#L6490-L6510).
Each member stays in its list until its last submitted visit.
A newly occupied slot creates a fresh ordering participant of the
matching type. This isolates list behavior from host particle
lifetimes, camera clipping and automatic actor admission.

| Stage | u | Native order with X marker | Host with X inserted first |
| ---: | ---: | --- | --- |
{chr(10).join(samples)}

The first burst in slot 1 leaves the list at u87. Smoke reuses it
at u88. At u100 the burst in slot 7 correctly sorts ahead of the
older bursts in higher slots. In both rooms the burst stays ahead
of the boss on all 310 visits with both submitted. Stage 11 places
the unclassified body ahead of X. Stage 1 puts the smoke behind X
and the bursts on all 220 visits with smoke.

## Independent controls for queue and plane

The host [queue switch]({entities}/Sprite.X1ObjectOrder.cs#L77-L96)
classifies Chill Penguin as `$04`. Octopus reaches the null case.
[The insertion rule]({entities}/Sprite.cs#L146-L184) skips unclassified
peers. [World rendering]({engine}/SnesColorComposition.cs#L211-L225)
iterates the list forward within a plane. Four controls use those
same methods. Each repeats the persistent trace and then starts
24 fresh lists for the permutations of `X B S0 E1`.

| Mode | Body used for ordering | Smoke layer |
| --- | --- | --- |
| N | Octopus | Observed |
| Q | Chill Penguin at the same slot | Observed |
| L | Octopus | X at birth |
| C | Chill Penguin at the same slot | X at birth |

| Stage | Mode | Changed visits / 396 | Burst behind B / 24 | Smoke behind B / 24 | Entire order correct / 24 |
| ---: | --- | ---: | ---: | ---: | ---: |
{chr(10).join(controls)}

In stage 11 the input `X S0 B E1` yields
`{" ".join(measured.orders[11, "N", ("X", "S0", "B", "E1")])}`.
The earlier smoke pulls the new burst behind the unclassified body.
The same input with control Q yields
`{" ".join(measured.orders[11, "Q", ("X", "S0", "B", "E1")])}`.
These controls isolate two independent effects. Verify the actual
Octopus insertion time, any reinsertions, player layer, existing
effect slots and list indices immediately before drawing. Compare
water composition separately if the live burst already sorts in front.

## Source and reproduction

X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`.
D selects the active body or effect during setup. At display
dispatch the writer uses DBR `$8D` with 16-bit indices. Queue
pointer arrays `$0920`, `$0960` and `$09E0` use 16-bit slot addresses.
Priority bits at `+$11` and the queue byte at `+$12` have separate
roles. This experiment makes no claim for X2 or X3.

| Bus / headerless offset | A / index bits | Instruction | Effect |
| --- | --- | --- | --- |
{sites(image, triggers)}

The .NET 9 Release test build is `{host.BUILD}`.
The control verifies assembly identifiers and {len(host.SOURCES)} source documents
through portable symbols. It compares the relevant source with
`{host.REVISION}` using the player clock and physics capture
fragments and allowing the later X3 palette property on the base boss.
The SHA-256 of 3364 LF-terminated host rows is
`{measured.digest}`.

Set `XSHARP_TEST_ROM_X1` to the [private image](../native-code/README.md)
and `XSHARP_TEST_OCTOPUS_BUILD` to the trusted build output directory.

```sh
python -B tools/parity/native_x1_octopus_layers.py --write
python -B tools/parity/test_x1_octopus_layers.py -v
```
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--build", default=os.environ.get("XSHARP_TEST_OCTOPUS_BUILD"))
    args = parser.parse_args()
    if not args.build:
        parser.error("Specify --build with the trusted .NET test directory")
    image = asm.load_game("X1")
    data = {stage: timeline(image, stage) for stage in STAGES}
    measured = compare(data, host.commands(args.build, data))
    page = render(image, data, measured)
    if args.write:
        PAGE.write_text(page, encoding="utf-8", newline="\n")
    require(PAGE.read_text(encoding="utf-8") == page, "Regenerate B344 with --write")


if __name__ == "__main__":
    main()
