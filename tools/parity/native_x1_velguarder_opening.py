"""B353. Walk X1's linked entrance through Velguarder's first weapon check."""
import argparse
from typing import NamedTuple

import annotated_routines as asm
from managed_field_symbols import source_bytes
import native_layouts as layouts
from native_probe import M, X
from native_x1_factory_chute import address, check, fork, sites
from test_x1_bank81_effects import signed
from test_x1_bank82_successors import select
from test_x1_bank83_weapons import visit
import test_x1_sigma_handoff as sigma


DEST = asm.ROOT / "docs/parity/cloud-reviews/b353-velguarder-opening.md"
REVISION = "8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b"
ENGINE = "XSharp/Engine/BaseEngine.cs"
BOSSES = "XSharp/Engine/Entities/Enemies/Bosses/"
DOG = BOSSES + "Velguarder/Velguarder.cs"
JEDI = BOSSES + "Sigma/JediSigma.cs"
ROOT, CHILD = sigma.REGULAR[:2]
SMALL, W = sigma.S, sigma.W
READY = (1, 1, 7, 2)


def check_host():
    def read(path):
        return source_bytes(path, revision=REVISION).decode("utf-8-sig")

    engine, dog, jedi = map(read, (ENGINE, DOG, JEDI))
    check("0x65 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddJediSigma(origin)" in engine
          and "JediSigma entity = Entities.Create<JediSigma>" in engine, "Recheck selector $65")
    check(" ".join(dog.split()).endswith("public class Velguarder : Boss { }")
          and "Velguarder" not in jedi and "Velguarder" not in engine, "Recheck the dog assignment")
    for statement in ("State = JediSigmaState.PRE_INTRODUCING", "PRE_INTRODUCING_STEPS = 14",
                      "PRE_INTRODUCING_STEP = 16", "SIGMA_PRE_INTRODUCING_OFFSET_X = 80",
                      "Origin += (SIGMA_PRE_INTRODUCING_OFFSET_X, -1)", "State = JediSigmaState.INTRODUCING",
                      "FRAMES_TO_START_FILL_HP = 78 + 32", "StartHealthFilling()"):
        check(statement in jedi, f"Recheck JediSigma.cs at {statement}")


def room(image, owner=ROOT):
    """Fresh stage $0C foreground and a post-seal actor. No external workers run."""
    p = sigma.foreground(image, 12)
    event = sigma._event(image)
    p.put(0xB95, layouts.pointer_rows(image, layouts.GAMES["X1"])[12][3], 3)
    for off, value in ((0, 1), (1, 2), (2, 6), (5, event.x), (8, event.y), (10, event.selector),
                       (34, event.x), (36, event.y), (51, 60)):
        p.put(owner + off, value)
    for addr, value in ((0x1F19, 1), (0x1F49, 1), (0xBCF, 16), (0xBAD, 128), (0xBB0, 176),
                        (0xC32, 1), (0xBAA, 0x3A), (0x1F7A, 12)):
        p.put(addr, value)
    p.put(0xBA6, 0x1234, 2)
    for code in (0, 1):
        select(p, owner)
        p.a = code
        p.run(0x848000, limit=9000)
    check(sigma._map_cells(p) == (34, 35, 36, 37), "The shaft must be closed")
    return p


class Clock(NamedTuple):
    owner: int
    child: int
    held: int
    timer_start: int
    initialized: int
    signal: int
    sequence: int
    source: int
    first: int
    filled: int
    phase: int
    receive: int


def opening(image, owner=ROOT, held=0, *, observed=None, saves=None):
    """Record the first actual execution of each threshold, including scan order."""
    child = ROOT if owner == CHILD else CHILD
    p = room(image, owner)
    stamps, fill = {}, []
    for t in range(50, 370 + held):
        if t == 201 + held:
            check(p.byte(0x1F2C) == 128, "Missing text request before acknowledgement")
            p.put(0x1F2C, 0)
        sigma._step(p, t)
        if observed is not None:
            observed.update(p.executed.keys())
        if saves is not None and t in (108, 109, 110, 124, 125, 200, 215, 295, 296, 359, 360, 361):
            saves[t] = fork(p)
        if t >= 109:
            check((p.word(owner + 12), p.byte(SMALL + 10), p.word(SMALL + 12)) == (SMALL, 62, owner),
                  "Helper link changed")
        if t >= 110:
            check((p.word(owner + 32), p.byte(child + 10)) == (child, 38), "Wrong regular child")
        if 110 <= t <= 201 + held:
            check(p.word(child + 8) == (p.word(owner + 8) + 17) & 65535, "Detached during descent")
        if 200 <= t <= 200 + held:
            check((p.byte(0x1F2C), p.word(owner + 1), p.word(owner + 8), p.byte(child + 2)) ==
                  (128, 0x404, 174, 0), "Wait failed")
        if 201 + held <= t <= 215 + held:
            step = t - 201 - held
            check((signed(p.word(owner + 8)), p.byte(owner + 51), p.word(child + 8)) ==
                  (174 - 16 * step, 14 - step, 191), "Retreat moved the wrong actor")
        for pc in (0x82C84A, 0x82C84F, 0x88C565, 0x82C8A5, 0x82C8C2, 0x82C8F2, 0x82C923):
            if pc in p.trace:
                stamps.setdefault(pc, t)
        if 0x82C8E5 in p.trace:
            fill.append((t, p.byte(child + 39)))
        if 0x82C923 in p.trace:
            break
    check(len(fill) == 32 and fill == [(fill[0][0] + 2*i, 129 + i) for i in range(32)], "HP cadence")
    check(p.word(0x1F0E) == child and p.byte(0x1F3F) == 1 and p.byte(owner + 1) == 6, "Lost boss owner")
    check((p.word(child + 26), p.word(child + 28), p.word(child + 32), p.byte(child + 39),
           p.byte(child + 40), p.byte(child + 56)) == (0xFA00, 0x550, 0xCD1B, 32, 10, 255), "First move")
    return Clock(owner, child, held, stamps[0x82C84A], stamps[0x82C84F], stamps[0x88C565], stamps[0x82C8A5],
                 stamps[0x82C8C2], fill[0][0], fill[-1][0], stamps[0x82C8F2], stamps[0x82C923])


def capacity(start, observed):
    """Exhaust both pools. Free the last small slot and then the last regular one."""
    p = fork(start)
    sigma._reserve(p, sigma.SMALL)
    sigma._reserve(p, sigma.REGULAR[1:])
    rows = []
    for t in range(109, 114):
        if t == 110:
            sigma._zero_word_slots(p, sigma.SMALL[-1:])
        if t == 113:
            sigma._zero_word_slots(p, sigma.REGULAR[-1:])
        sigma._step(p, t)
        observed.update(p.executed.keys())
        rows.append((p.word(ROOT + 1), p.byte(ROOT + 51), p.word(ROOT + 12), p.word(ROOT + 32)))
    check((p.word(sigma.SMALL[-1] + 12), p.byte(sigma.REGULAR[-1] + 53)) == (ROOT, 15), "Last slots")
    return rows


def launch(p, selector, x, y, passes):
    """One frozen boss visit. Run the player weapon until the requested age."""
    check(1 <= passes <= READY[selector] and not p.word(W), "Unexpected weapon setup")
    for off, value in ((W, 1), (W + 10, selector), (0xBB9, 64), (0xBDD, 1)):
        p.put(off, value)
    p.put(0xBAD, x, 2)
    p.put(0xBB0, y, 2)
    for i in range(1, passes + 1):
        visit(p)
        check((p.word(W + 5), p.word(W + 8), p.byte(W + 48)) ==
              (x + 16, y - 3, 0 if i == READY[selector] else 2), "Wrong launch or gate")


class Hit(NamedTuple):
    t: int
    selector: int
    dx: int
    passes: int
    hit: bool
    hp: int
    action: int
    step: int
    timer: int


def contacts(saves, observed):
    rows = []
    for selector, ready in enumerate(READY):
        edge = 20 if not selector else 25
        tests = [(361, 0, ready), (362, 0, ready)]
        tests.extend((362, sign * dist, ready) for sign in (-1, 1) for dist in (edge, edge + 1))
        if ready > 1:
            tests.append((362, 0, ready - 1))
        for t, dx, passes in tests:
            p = fork(saves[t - 1])
            launch(p, selector, 176 + dx, 188, passes)
            sigma._step(p, t)
            observed.update(p.executed.keys())
            hit = 0x849E12 in p.trace
            check((0x82C923 in p.trace) == (t == 362), "Wrong weapon scan threshold")
            check(hit == (t == 362 and passes == ready and abs(dx) <= edge), "First available contact")
            if hit:
                check((p.word(0x1F1E), p.byte(0x1F1D), p.byte(W + 48)) == (W, selector, 1), "Claim")
            rows.append(Hit(t, selector, dx, passes, hit, p.byte(CHILD + 39), p.byte(CHILD + 2),
                            p.byte(CHILD + 3), p.byte(CHILD + 56)))
    return rows


def describe(image):
    saves, observed = {}, set()
    clocks = [opening(image, observed=observed, saves=saves), opening(image, CHILD), opening(image, held=1),
              opening(image, held=2)]
    blocked = capacity(saves[108], observed)
    hits = contacts(saves, observed)
    return clocks, blocked, hits, observed, saves


SITES = (
    (0x88C447, 8, 8, "Count the first post-seal visit immediately."),
    (0x88C44F, 8, 16, "Z clear means no free $20-byte record. Retry with +$33 restored to one."),
    (0x88C45E, 16, 16, "TDC supplied the parent for the small helper's +$0C."),
    (0x88C49C, 8, 16, "The independent regular-slot failure leaves phase 4 step 0 intact."),
    (0x88C4B4, 16, 16, "Retain the new $26 slot, separate from the helper."),
    (0x88C4F4, 16, 16, "Each rewind retains the child's 17-pixel offset."),
    (0x88C532, 16, 16, "Forward motion also couples the integer Y fields."),
    (0x88C53E, 8, 8, "Hold while the request byte is negative."),
    (0x88C565, 8, 8, "Signal only after the last upward move."),
    (0x82C84A, 8, 8, "Sixteen becomes fifteen on the initial $26 dispatch."),
    (0x82C89D, 8, 8, "A later slot can see the new signal during the same walk."),
    (0x82C8B6, 8, 8, "Bit 7 of +$0F is tested before the next animation advance."),
    (0x82C8C2, 16, 8, "TDC names the dog as the source for the health bar."),
    (0x82C8D8, 8, 8, "LSR exposes bit 0 of $0B9C in C. Skip even visits."),
    (0x82C8E0, 8, 8, "Z after masking to seven bits and comparing to 32 starts combat."),
    (0x82C90E, 8, 8, "Dispatch the action before any weapon check."),
    (0x82CA46, 16, 8, "Swap descriptor on the first leap."),
    (0x82C923, 8, 8, "Run the weapon resolver using the new descriptor."),
    (0x82C985, 8, 8, "Qualifying reaction with +$3C clear takes priority over the leap."),
    (0x82C99B, 8, 8, "Count the hit visit, even if the timer was just loaded."),
)


def render(image, result):
    clocks, blocked, hits, observed, _ = result
    for pc, m, ix, _ in SITES:
        check((pc, (M if m == 8 else 0) | (X if ix == 8 else 0)) in observed, f"Unverified width at {pc:06X}")
    root = f"https://github.com/sharivan/XSharp/blob/{REVISION}"
    timing = "\n".join(f"| `{c.owner:04X}` → `{c.child:04X}` | {c.held} | {c.timer_start} / {c.initialized} | "
                       f"{c.signal} / {c.sequence} | {c.source} | {c.first} / {c.filled} | {c.phase} | {c.receive} |"
                       for c in clocks)
    weapons = []
    for selector in range(4):
        group = [h for h in hits if h.selector == selector and h.hit]
        left, center, right = sorted(group, key=lambda h: h.dx)
        weapons.append(f"| `{selector:02X}` | {center.passes} | {left.dx:+} / {right.dx:+} | "
                       f"`{center.hp:02X}` | `{center.action:02X}/{center.step:02X}` | {center.timer} |")
    return f"""# X1 B353 · Velguarder takes the first health bar

[Field request R206]({root}/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r206-x1-final-encounter-b353)
covers all three stage 12 encounters. This check connects the [parent $65](../native-code/x1/x1-actor-65.md)
to [Velguarder $26](../native-code/x1/x1-actor-26.md) from the sealed shaft through the first
weapon claim. **The first descent ends in a separate playable boss fight.** Sigma waits off screen
in phase 6, still occupying a regular slot. The child owns the first health bar, switches
its collision descriptor for the leap and selects the first damage reaction.

## Two allocations and two independent delays

The kind-3 row at {address(0x85A576)} places $65 at (128,176). The fixture starts at t50
with +$01/$02 = 2/6 and +$33 = 60 after the [shaft test](../../../tools/parity/test_x1_sigma_handoff.py)
reaches t49. It seeds this boundary independently with player state $3A, stage 12 foreground
changes 0 and 1 applied, X held at (128,176) with 16 HP, and the room flags in `room()`.
Each t sets the low byte of $0B9C and executes the regular then small scans from
{address(0x80D267)} up to {address(sigma.STOP)}. DB is $86. D identifies the current record.

* t109 allocates a small $3E record at $1928. The parent's +$0C and the helper's +$0C point to one
  another. At t110 the parent stores a separate regular $26 pointer at +$20. Starting positions
  are (208,−18) and (192,−1). The child counts its own sixteen visits before installing six
  contact damage, 32 HP and the {address(0x86CD11)} descriptor.
* The two Y values stay 17 pixels apart over runs of 12 through 1 downward steps, with a rewind
  between runs. At t199 the pair rests at Y=174/191. The t200 message sets $1F2C=$80.
  The first available acknowledgement at t201 sets +$33=14 and velocity $1000.
  Only Sigma rises, moving 16 pixels on each of t202–215 and ending at Y=−50.
* Both pools were also filled with inert $0100 headers. At t109 the small allocation failed
  and +$33 returned to {blocked[0][1]}. Freeing only `{blocked[1][2]:04X}` for t110 allowed
  the helper to start. The regular attempts on t111 and t112 left +$20 zero. Freeing only
  `{blocked[4][3]:04X}` for t113 produced the dog with +$35 already at 15.

## The first vulnerable visit depends on two clocks

Held means additional complete visits with $1F2C still negative. The fixture clears the
request directly on the next visit. The numbers below count actor scans in this setup.

| Parent → child | Held | Countdown / init | Signal / sequence | $1F0E set | HP 1 / 32 | Phase 4 | First resolver |
|---|---:|---:|---:|---:|---:|---:|---:|
{timing}

In the first row the parent clears the player action and the dog puts X in $1E in the same
scan. With the earlier child slot the signal arrives after its turn and X stays in action zero
until the next scan. The child tests +$0F before advancing its sequence. The terminal bit
appears at t295 and t296 copies the child's D to $1F0E, clears +$27 and selects step 4.
The first odd visit strictly after publication starts filling. Thirty-two writes give $81…$A0.
The **next odd visit** selects phase 4, clears the player action and leaves $A0 intact.
Only the following scan executes the attack. A one-scan delay can therefore cost two scans,
and a second delay can cost nothing more.

## First attack and adjacent controls

With X at (128,176) and no shot, the first action installs inner step 2, VX=$FA00,
upward VY=$0550 and descriptor {address(0x86CD1B)} before the weapon resolver.
+$28 becomes $0A and the unconditional +$38 decrement changes zero to $FF.
The resolver leaves HP at $20 here.

The {len(hits)} one-visit forks use the native player-weapon dispatcher at {address(0x80D439)}
on slot $1228. Hold the boss clock while the right-facing weapon reaches its stated age.
The launch anchor is (176+dx,188), the weapon origin (192+dx,185) and the dog (192,191).
For each selector the ready centered weapon sees no resolver on t361. On t362 the center and
both listed extremes hit and one pixel farther on each side misses. For $02 and $03 one fewer
weapon pass leaves +$30 at 2 and misses even at center. The reported bounds are horizontal
samples at this one Y. They do not specify a full collision envelope.

| Selector | Weapon passes | Hit dx at both edges | Raw +$27 | Action / step | +$38 after hit |
|---|---:|---:|---|---|---:|
{chr(10).join(weapons)}

A claim publishes $1228 at $1F1E and the column at $1F1D. The surviving-hit path loads 24.
Columns $02 and $03 additionally latch +$3C, replace the action with $0C and load 34.
The decrement in the very same visit explains 23 and 33.

## Executed instructions

| SNES bus / headerless ROM | A / index bits | Instruction | Effect |
|---|---|---|---|
{sites(image, SITES)}

## Engine handoff and scope

At [{REVISION[:9]}]({root}/XSharp/Engine/BaseEngine.cs#L5230), selector $65 creates
[JediSigma]({root}/{JEDI}#L394). That class uses a 14-step pre-introduction at 16 pixels per
step and an (80,−1) origin adjustment. Its next introduction requests its own health fill at
counter 78+32. The [Velguarder class]({root}/{DOG}) has an empty body. The inspected path
does not create the separate recipient demonstrated here. Preserve the parent across the
child's lifetime and keep the first bar on $26 until the defeat handoff. This comparison
checks source only. It makes no assertion about rendered positions or the host frame clock.

This is an X1 USA project-revision probe. No frame equivalence to a movie, X2 or X3 is
assumed. The text service's completion, player decisions, presentation, audio, interrupts and
other scheduler tasks are outside the measurement. The fixture resets request counters,
skips intermediate work with $1F19 and stubs the service at {address(0x8087A2)}.
Later attacks, defeat and the next health bar require separate checks. No new ROM byte
coverage or complete behavioral parity is claimed.

With `XSHARP_TEST_ROM_X1` pointing to the private project image, run

```sh
python -B tools/parity/native_x1_velguarder_opening.py --check-host --write
python -B tools/parity/test_x1_velguarder_opening.py -v
```

Omit `--write` to compare the generated page. The optional source check needs the pinned Git object.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check-host", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.check_host:
        check_host()
    image = asm.load_game("X1")
    report = render(image, describe(image))
    if args.write:
        DEST.write_text(report, encoding="utf-8", newline="\n")
    check(DEST.read_text(encoding="utf-8") == report, "Regenerate B353 opening with --write")


if __name__ == "__main__":
    main()
