"""B353. Measure the Jedi charge, short-range trigger and hostile $2C slash."""
import argparse
from hashlib import sha256
from typing import NamedTuple

import annotated_routines as asm
import managed_x1_jedi_slash as managed
from native_probe import C, M, X, Probe
from native_x1_factory_chute import address, check, fork, sites
from native_x1_velguarder_handoff import ENEMY, ROOT, fight
from test_x1_bank82_successors import select
from test_x1_bank83_weapons import signed
import test_x1_sigma_handoff as sigma


DEST = asm.ROOT / "docs/parity/cloud-reviews/b353-jedi-slash.md"
P, SHOT = 0xBA8, ENEMY[0]
STAND, DASH = 0xA552, 0xBB38
HIT, NEXT = 0x849D07, 0x80D25A


def cases():
    # Whole integer axes plus near and far corners for each facing.
    xs = (-44, -43, -5, -4, 0, 4, 5, 43, 44)
    ys = (-50, -49, -37, -36, 28, 29, 40, 41, 49, 50)
    for face in (-1, 1):
        points = {(i, 0) for i in range(-54, 55)}
        points.update((face * 24, i) for i in range(-54, 55))
        points.update((x, y) for x in xs for y in ys)
        for x, y in sorted(points):
            yield face, x, y


def expected_host(face, dx, dy):
    # Signed equality belongs to RIGHT in Entity.GetHorizontalDirection.
    slashing = (face == 1) == (dx >= 0) and abs(dx) < 44 and abs(dy) < 50
    name = "SLASHING" if slashing else "ATTACKING"
    return f"{face} {dx} {dy} {4 * face} {0 if slashing else 4 * face} {name}"


def fingerprint(lines):
    return sha256(("\n".join(lines) + "\n").encode()).hexdigest()


DIGEST = "f8f4cd7d9d3571d548d535bb13d17fe59fba20ac3ed5df55cb076fe4c6e93240"


def host(build=None):
    requests = list(cases())
    expected = [expected_host(*c) for c in requests]
    check(len(requests) == 614 and fingerprint(expected) == DIGEST, "Host baseline changed")
    if build:
        actual = managed.commands(build, requests)
        check(actual == expected and fingerprint(actual) == DIGEST, "Recheck compiled Jedi callback")
    return {case: row.endswith(" SLASHING") for case, row in zip(requests, expected, strict=True)}


def overlap(p, face, dx, dy, descriptor):
    """Isolate the exact carry result used by the charging action."""
    q = fork(p)
    q.put(ROOT + 17, 64 if face > 0 else 0)
    q.put(ROOT + 32, 0xD7A1, 2)
    q.put(P + 5, 128 + dx, 2)
    q.put(P + 8, 128 + dy, 2)
    q.put(P + 32, descriptor, 2)
    select(q, ROOT)
    q.p &= ~X
    q.x = P
    q.run(0x849C0E, stop=(HIT,), limit=500)
    check(q.pc == 0x849D06 and q.ix == 16 and q.m == 8, "Unexpected overlap return")
    return bool(q.p & C)


def grid(image, observed):
    p = Probe(image, db=0x86)
    p.put(ROOT + 5, 128, 2)
    p.put(ROOT + 8, 128, 2)
    matches = {}
    for desc, bottom in ((STAND, 40), (DASH, 28)):
        for case in cases():
            face, dx, dy = case
            ok = overlap(p, *case, desc)
            check(ok == (5 <= face*dx <= 43 and -36 <= dy <= bottom), "Charge boundary mismatch")
            matches[desc, case] = ok, observed[case]
    return matches


def shot_pass(p, tick):
    """Stop before any player hurt response. Keep the main walk on the closed gate."""
    select(p, 0)
    for addr in (0xA3, 0xA5, 0xA6, 0x1F25, 0xBD4, *range(0xE7, 0xEE)):
        p.put(addr, 0)
    p.put(0xB9C, tick)
    p.run(0x80D24D, stop=(NEXT, HIT, *sigma.FRONTIERS), limit=28000, hooks={0x8087A2: lambda q: None})
    check(p.pc in (HIT, NEXT), f"Unexpected projectile exit {p.pc:06X}")
    return p.pc


class Run(NamedTuple):
    face: int
    desc: int
    action: list
    work: list
    saves: dict
    used: set


def path(start, face, desc):
    p = fork(start)
    p.put(ROOT + 5, 208 if face < 0 else 48, 2)
    p.put(P + 5, 128, 2)
    p.put(P + 8, 176, 2)
    p.put(P + 17, 64 if face < 0 else 0)
    p.put(P + 32, desc, 2)
    action, work, saves, used = [], [], {}, set()
    check(p.byte(0xC32) == 1 and not p.byte(0xE18), "Unexpected contact gate")
    for u in range(1, 71):
        if p.byte(SHOT):
            check((p.word(SHOT + 5), p.word(SHOT + 8), p.word(SHOT + 12)) == (128 - 40*face, 175, ROOT),
                  "Origin or owner changed")
            control = fork(p)
            control.put(0xC32, 0)
            reaches = shot_pass(control, 1285 + u) == HIT
            if reaches:
                check(control.word(SHOT + 32) == 0xC3EF and control.trace.count(0x849B03) == 1,
                      "Wrong first rectangle")
            check(shot_pass(p, 1285 + u) == NEXT and p.s == 511, "Unbalanced projectile pass")
            used.update(p.executed.keys())
            if p.byte(SHOT):
                check(p.byte(SHOT + 38) == 14 and all(p.trace.count(pc) == 1
                      for pc in (0x888307, 0x888314, 0x888321, 0x88832E)), "Incomplete slash")
            work.append((u, p.byte(SHOT + 55), p.trace.count(0x849B03), 0x888337 in p.trace, reaches))
        sigma._step(p, 1285 + u)
        used.update(p.executed.keys())
        action.append((p.word(ROOT + 2), p.word(ROOT + 5), p.word(ROOT + 8), p.byte(ROOT + 51),
                       p.word(ROOT + 32), 0x88C7D1 in p.trace, 0x88C8BC in p.trace))
        if u in (17, 32, 33, 34, 35):
            saves[u] = fork(p)
        if u == 33:
            check((p.byte(SHOT), p.byte(SHOT + 1), p.byte(SHOT + 10), p.byte(SHOT + 17)) ==
                  (1, 0, 44, 64 if face > 0 else 0), "Birth record")
    return Run(face, desc, action, work, saves, used)


def controls(base):
    spare = []
    for cap in (0, 1, 8):
        p = fork(base.saves[32])
        sigma._reserve(p, ENEMY[:len(ENEMY)-cap])
        sigma._step(p, 1318)
        base.used.update(p.executed.keys())
        spare.append(tuple(s for s in ENEMY if p.byte(s)))
        if cap == 0:
            sigma._zero_word_slots(p, ENEMY)
            for u in range(34, 71):
                sigma._step(p, 1285 + u)
                check(0x88C8BC not in p.trace and not any(p.byte(s) for s in ENEMY), "Unexpected retry")
    owners, restricted = [], []
    for step in (33, 34, 35):
        for hp in (0, 1, 128, 129):
            p = fork(base.saves[step])
            p.put(ROOT + 39, hp)
            shot_pass(p, 1286 + step)
            base.used.update(p.executed.keys())
            owners.append((step, hp, p.byte(SHOT), p.trace.count(0x849B03)))
        p = fork(base.saves[step])
        old = p.byte(SHOT + 55)
        p.put(0x1F14, 1)
        shot_pass(p, 1286 + step)
        base.used.update(p.executed.keys())
        check(p.byte(SHOT + 55) == old and 0x8882C4 not in p.trace, "Restricted scan advanced the slash")
        display = 0x80D4D7 in p.trace
        p.put(0x1F14, 0)
        shot_pass(p, 1287 + step)
        restricted.append((step, old, display, p.byte(SHOT + 55)))
    return spare, owners, restricted


def describe(image, build=None):
    observed = host(build)
    matches = grid(image, observed)
    start = fight(image).before[1286]
    runs = [path(start, f, d) for f in (-1, 1) for d in (STAND, DASH)]
    return matches, runs, controls(runs[0])


SITES = (
    (0x88C765, 16, 8, "Carry follows the facing bit. The two velocity choices are ±$0400."),
    (0x88C787, 8, 8, "Store the biased distance divided by four."),
    (0x88C79C, 8, 8, "A negative marker enables movement for the next update."),
    (0x88C7AD, 8, 8, "Zero remaining ends the run before any overlap test."),
    (0x88C7B4, 16, 8, "Use the terrain descriptor first."),
    (0x88C7CA, 16, 16, "Install the separate short-range descriptor."),
    (0x88C7D1, 8, 16, "X=$0BA8, D is the boss. Call the shared overlap routine."),
    (0x849CAB, 16, 16, "Carry includes equality at the summed horizontal extent."),
    (0x849CF2, 16, 16, "The vertical test also includes equality."),
    (0x88C7D7, 8, 8, "Carry clear leaves the charge active."),
    (0x88C7DB, 8, 8, "Carry set selects action 6 with step 0."),
    (0x88C8AD, 8, 8, "The first slash update selects displacement 8 for the parent body."),
    (0x88C8B7, 8, 8, "After the zero check, a positive marker requests the projectile."),
    (0x88C8C0, 8, 16, "Z clear skips the creation writes."),
    (0x88C8DE, 16, 16, "Write the parent D into child +$0C."),
    (0x8882CA, 8, 8, "Low seven owner HP bits control lifetime."),
    (0x8882F6, 8, 8, "Setup counts down from 20 immediately."),
    (0x888307, 8, 8, "Try the first of four rectangles."),
    (0x88832E, 8, 8, "The fourth attempt precedes display selection."),
    (0x888335, 8, 8, "Carry clear skips even counts."),
    (0x80D4D7, 8, 8, "The restricted pass may resubmit without calling the child."),
)


def render(image, result):
    matches, runs, (slots, _, restricted) = result
    primary = runs[0]
    for pc, m, ix, _ in SITES:
        check((pc, (M if m == 8 else 0) | (X if ix == 8 else 0)) in primary.used, f"Unverified width {pc:06X}")
    root = f"https://github.com/sharivan/XSharp/blob/{managed.REVISION}/XSharp/Engine/Entities/Enemies/Bosses/Sigma"
    rows = []
    for desc in (STAND, DASH):
        group = [value for (descriptor, _), value in matches.items() if descriptor == desc]
        counts = [group.count(pair) for pair in ((True, True), (False, False), (True, False), (False, True))]
        rows.append(f"| {address(0x860000 | desc)} | " + " | ".join(map(str, counts)) + " |")
    ticks = []
    for u in (1, 17, 18, 26, 27, 28, 33, 70):
        state, x, y, left, box, overlap_, attempt = primary.action[u-1]
        ticks.append(f"| {u} | `{state & 255:02X}/{state >> 8:02X}` | {x},{y} | {left} | `{box:04X}` | "
                     f"{'yes' if overlap_ else 'no'} | {'yes' if attempt else 'no'} |")
    touches = sum(r[2] for r in primary.work)
    return f"""# X1 B353 · When Jedi Sigma slashes

The [second descent](b353-velguarder-handoff.md) ends at t1285. Start u1 on t1286 with
the same stage 12 terrain and first combat state. This probe follows the [parent $65](../native-code/x1/x1-actor-65.md)
through its first horizontal approach and the [hostile $2C child](../native-code/x1/x1-pool-f793-2c.md)
until the next decision. **The charge trigger, the body and the damaging slash use separate
rectangles.** The compiled host accepts player positions outside the native trigger.

## Trigger geometry

Let dx and dy be X's integer origin minus Sigma's after the movement and terrain test.
Positive Y is down. The decision at {address(0x88C7D1)} uses {address(0x86D7A1)},
a box centered 24 pixels forward and one down, with half-extents 13 and 24.
The shared test adds the target's half-extents and includes equality.

| Target | Forward distance | dy | Target Y offset | Target half-extents |
|---|---:|---:|---:|---:|
| Standing | 5…43 | −36…40 | −1 | 6,14 |
| Dash | 5…43 | −36…28 | +5 | 6,8 |

[OnAttacking]({root}/JediSigma.cs#L525) tests direction and the full width and height of
`SLASH_HITBOX`. Its integer criterion permits forward distances 1…43 and dy from −49
to 49. Equal X selects right and is also accepted while facing right. For example, at
24 pixels forward and 29 below, the host slashes and a native dash misses. At four
pixels forward and equal Y both native targets miss. At 44 pixels forward all miss.

The compiled callback ran on 614 distinct facing and origin combinations. For each facing,
sweep both integer axes from −54 through 54, centered at dy=0 and at 24 pixels forward,
then sample the corners around all four edges. Reuse those same decisions for the two
native target descriptors. The host test consumes origins only. The table counts selected
boundary cases and is unsuitable for estimating gameplay frequency.

| Native target bus / ROM | Both slash | Both miss | Native only | Host only |
|---|---:|---:|---:|---:|
{chr(10).join(rows)}

## Linked movement and emission

Hold X at (128,176) and run the parent starting at (208,174) facing left. The mirrored
control moves Sigma's initial X to 48 and faces right. Both targets use both directions.
All four walks have the same phase changes and request timing.

| u | Action / step | Left run X,Y | +$33 | Body +$20 | Trigger checked | $2C requested |
|---:|---|---|---:|---|---|---|
{chr(10).join(ticks)}

The first charge sets VX to ±4 pixels per movement call. A 48-pixel bias beyond the player
puts 32 in +$33. The marker at u17 enables motion. Each moving visit checks terrain with
{address(0x86D77D)}. At u27 the remaining distance is 40 pixels, inside the trigger.
The action changes immediately. The ordinary weapon test in this visit still uses
{address(0x86D78B)}. Only u28 switches it to {address(0x86D78F)}. The host entry
speed is also ±4. On acceptance the compiled callback sets velocity to zero. Its slash
callback remains active at local counter 43 and returns to idle at 44. These callback
counter checks do not synchronize a complete host walk to the ROM.

## Child lifetime and contact admission

* The positive marker at u33 reserves `{slots[2][0]:04X}` and links +$0C to $0E68.
  The projectile scan has already run. If only the last record is free, the same marker
  reserves `{slots[1][0]:04X}`. A full eight-record pool loses this launch. Freeing all
  eight at u34 yields no retry through u70.
* At u34 the child starts with 20, counts to 19 and installs contact amount 14. It makes
  four calls per surviving pass, {touches} in total. The descriptors begin at
  {address(0x86C3EF)} and continue every four bytes through $C3FB. There are
  {sum(r[3] for r in primary.work)} display attempts on u34, 36, …, 52. At u53 it releases
  before the next contact call.
* The main walk keeps $0C32=1 with the alternate record empty. In independent copies,
  clear $0C32 for a single pass and stop before the player response at {address(HIT)}.
  The first scan at u34 has no previous display status. Every probe u35–52 reaches
  the response boundary on the first rectangle, including scans that skip display.
  This establishes eligibility only. These calls do not imply repeated damage.
* At each of u34–36 the owner HP controls $00 and $80 release immediately. $01 and $81
  retain all four calls. A restricted pass with $1F14=1 instead freezes the positive
  live record. Inserting it after u33, 34 or 35 gives the following observations.

| Insert after u | Count held | Resubmit | Count on ordinary resume |
|---:|---:|---|---:|
{chr(10).join(f"| {u} | {old} | {'yes' if display else 'no'} | {new} |" for u, old, display, new in restricted)}

The existing [JediSigmaSlash class]({root}/JediSigmaSlash.cs#L26) references
`SHOT_DAMAGE` (8) and `SHOT_HITBOX`. The inspected [slash callbacks]({root}/JediSigma.cs#L548)
stop movement and test the counter. Keep the charge trigger independent of that child
class. The native amount of 14 belongs to the emitted $2C record. It precedes any armor,
player invulnerability or response rules.

## Executed instructions

| SNES bus / headerless ROM | A / index bits | Instruction | Effect |
|---|---|---|---|
{sites(image, SITES)}

## Reproduction and scope

The compiled control uses a private .NET 9 Release build from `{managed.BUILD}`.
It checks assembly identities and {len(managed.SOURCES)} portable PDB documents. The participating sources
were compared at `{managed.REVISION}`, excluding changed player code used
only as a position holder and disregarding an unrelated X3 property added to Boss.cs.
`BaseEngine.AddJediSigma` creates the actor in the strict X1 test fixture. Empty poses
allow state registration without graphics. Invoke the compiled callbacks with fixed
origins and no movement solver. The 614 output lines have SHA-256 `{DIGEST}`.

With `XSHARP_TEST_ROM_X1` set to the private X1 project image, run

```sh
python -B tools/parity/native_x1_jedi_slash.py --build "$XSHARP_TEST_JEDI_BUILD" --write
python -B tools/parity/test_x1_jedi_slash.py -v
```

`XSHARP_TEST_JEDI_BUILD` points to the trusted test output with portable symbols.
Without `--build` the generator uses the digest-checked callback results reconstructed
from the stated predicate. Omit `--write` to verify the page. No pictures, playback,
complete frame equivalence or X2/X3 behavior are inferred. Later shot patterns and
weapon damage to the second form require separate controls.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--build")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    image = asm.load_game("X1")
    report = render(image, describe(image, args.build))
    if args.write:
        DEST.write_text(report, encoding="utf-8", newline="\n")
    check(DEST.read_text(encoding="utf-8") == report, "Regenerate B353 Jedi slash with --write")


if __name__ == "__main__":
    main()
