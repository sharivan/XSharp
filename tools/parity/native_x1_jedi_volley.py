"""B353. Follow the first slash into the weighted action decision and live $2D volley."""
import argparse
from collections import Counter
from typing import NamedTuple

import annotated_routines as asm
import managed_x1_jedi_volley as managed
from native_probe import M, X, Probe
from native_x1_factory_chute import address, check, fork, sites
from native_x1_jedi_slash import NEXT, P, STAND, fingerprint, shot_pass, signed
from native_x1_velguarder_handoff import ENEMY, ROOT, fight
import test_x1_sigma_handoff as sigma


DEST = asm.ROOT / "docs/parity/cloud-reviews/b353-jedi-volley.md"
SEEDS = (0x02ED, *range(0x1200, 0x1210))
MARKERS = tuple(range(162, 211, 12))
DIGEST = "f1b18c18e8d555c6b5b635d4180aa6e7c3202fb3fe8b81207b01ff74c7a331ab"


def host(build=None):
    expected = ["idle SLASHING 240 IDLE 235 0"]
    for seed in SEEDS:
        value = seed & 15
        action = "ATTACKING" if value < 8 else "SHOOTING" if value < 12 else "SHOOTING_BEAM_SABER"
        held = 101 if action == "SHOOTING" else 0
        expected.append(f"guard {seed} {action} {seed} 0 {held} 0")
    check(fingerprint(expected) == DIGEST, "Revisit host decision baseline")
    if build:
        actual = managed.commands(build, SEEDS)
        check(actual == expected and fingerprint(actual) == DIGEST, "Compiled state divergence")
    return expected


def step(p, u):
    if any(p.byte(s) for s in ENEMY):
        check(shot_pass(p, 1285 + u) == NEXT, "Unexpected player response")
    sigma._step(p, 1285 + u)


def guarded(image, used):
    p = fight(image).before[1286]
    p.put(P + 5, 128, 2)
    p.put(P + 8, 176, 2)
    p.put(P + 17, 64)
    p.put(P + 32, STAND, 2)
    saves = {}
    for u in range(1, 131):
        step(p, u)
        used.update(p.executed.keys())
        if u in (69, 70, 71, 129, 130):
            saves[u] = fork(p)
        if 71 <= u <= 129:
            check((p.word(ROOT + 2), p.byte(ROOT + 51), p.trace.count(0x849B43)) == (0x108, 130-u, 2),
                  f"Guard probe count at {u}")
    check((p.byte(ROOT + 2), p.word(0xBA6), p.trace.count(0x849B43)) == (4, 0x8F5, 1), "Guard exit")
    return saves


class Decision(NamedTuple):
    x: int
    y: int
    seed: int
    bucket: int
    after: int
    action: int
    calls: int


def choices(saves, used):
    recovery, decisions = [], []
    for seed in SEEDS:
        p = fork(saves[69])
        p.put(0xBA6, seed, 2)
        step(p, 70)
        used.update(p.executed.keys())
        check(p.trace.count(0x849086) == 1, "Recovery draw")
        recovery.append((seed, p.word(0xBA6), p.byte(ROOT+2)))
        for x in (63, 64, 88, 89, 128, 247, 248):
            for y in (168, 169):
                p = fork(saves[129])
                p.put(0xBAD, x, 2)
                p.put(0xBB0, y, 2)
                p.put(0xBA6, seed, 2)
                step(p, 130)
                used.update(p.executed.keys())
                result = Decision(x, y, seed, p.byte(ROOT + 61), p.word(0xBA6),
                                  p.byte(ROOT + 2), p.trace.count(0x849086))
                check(p.word(ROOT + 5) == 168 and p.byte(ROOT + 3) == 0, "Moving decision")
                if x < 64:
                    check(result[3:] == (0, seed, 2, 0), "Forced action")
                else:
                    check(result.bucket == (2*int(abs(x-168) >= 80) + int(y <= 168)) and result.calls == 1,
                          "Position bucket or draw count")
                decisions.append(result)
    return recovery, decisions


class Shot(NamedTuple):
    birth: int
    parameter: int
    slot: int
    fx: int
    fy: int
    vx: int
    vy: int
    first: int
    release: int


class Volley(NamedTuple):
    facing: int
    capacity: int
    shots: list
    attempted: list
    active: list
    saves: dict
    final: Probe


def volley(start, used, face=-1, capacity=8, *, free_late=False):
    """Clone the selected action. Keep an independent object clock for each live record."""
    p = fork(start)
    x = 168 if face < 0 else 88
    p.put(ROOT+5, x, 2)
    sigma._reserve(p, ENEMY[capacity:])
    pending, shots, attempts, active, saves = {}, [], [], [], {}
    for u in range(131, 240):
        if free_late and u == 163:
            sigma._zero_word_slots(p, ENEMY[:1])
        if pending:
            check(shot_pass(p, 1285 + u) == NEXT and p.s == 511, "Projectile return")
            used.update(p.executed.keys())
            for s in list(pending):
                birth, param = pending[s][:2]
                age = u - birth
                if age == 1:
                    check((p.byte(s+38), p.byte(s+39), p.word(s+32)) == (8, 8, 0xC3EB), "Shot init")
                    pending[s].extend([signed(p.word(s+26)), signed(p.word(s+28))])
                if age < 4:
                    check((p.word(s+5), p.word(s+8), p.byte(s+15) >> 7) == (x, 155, int(age == 3)),
                          "Velocity applied before the fourth dispatch")
                if age == 4:
                    fx, fy, vx, vy = pending[s][2:]
                    check((p.word(s+5)*256 + p.byte(s+4), p.word(s+8)*256 + p.byte(s+7)) ==
                          (x*256+fx+vx, 155*256+fy-vy), f"First step {face} {param} {fx} {fy}")
                if not p.byte(s):
                    check(0x8883B9 in p.trace and 0x8283A3 in p.trace, "Unexpected release")
                    shots.append(Shot(birth, param, s, *pending.pop(s)[2:], birth + 4, u))
        before = {s: (p.byte(s+4), p.byte(s+7)) for s in ENEMY if not p.word(s)}
        sigma._step(p, 1285 + u)
        used.update(p.executed.keys())
        if 0x88C86E in p.trace:
            parameter = p.byte(ROOT+15)
            attempts.append((u, parameter))
            if 0x88C879 in p.trace:
                (new,) = [s for s in ENEMY if p.byte(s) and s not in pending]
                check((p.byte(new+1), p.byte(new+10), p.byte(new+11), p.word(new+12), p.byte(new+17),
                       p.word(new+5), p.word(new+8)) == (0, 45, parameter, ROOT, 64 if face > 0 else 0, x, 155),
                      "Wrong projectile on birth")
                check((p.byte(new+4), p.byte(new+7)) == before[new], "Spawn overwrote a fractional byte")
                pending[new] = [u, parameter, *before[new]]
        active.append((u, tuple(pending)))
        if u in (162, 174, 210, 231):
            saves[u] = fork(p)
        if u == 231:
            check(p.word(ROOT+2) == 8 and p.word(0xBA6) == 0x1A0F, "Recovery delayed")
    check(not pending and attempts == list(zip(MARKERS, range(1, 6))), "Volley did not terminate")
    return Volley(face, capacity, sorted(shots), attempts, active, saves, p)


def residual(start):
    """Counterfactual zero fractions in the already admitted first shot. No clock changes."""
    s = ENEMY[0]
    paths = []
    for reset in (False, True):
        p = fork(start)
        if reset:
            p.put(s+4, 0)
            p.put(s+7, 0)
        rows = []
        for u in range(163, 182):
            check(shot_pass(p, 1285 + u) == NEXT, "Unexpected contact")
            rows.append((u, p.word(s+5), p.word(s+8), p.byte(s+4), p.byte(s+7)))
            if not p.byte(s):
                break
        paths.append(rows)
    return paths


def describe(image):
    used = set()
    saves = guarded(image, used)
    recovery, decisions = choices(saves, used)
    runs = [volley(saves[130], used, face, cap) for face, cap in ((-1, 8), (1, 8), (-1, 2), (-1, 1), (-1, 0))]
    late = volley(saves[130], used, capacity=0, free_late=True)
    return saves, recovery, decisions, runs, late, used, residual(runs[0].saves[162])


SITES = (
    (0x88CEE1, 8, 8, "Advance the seed after the terminal marker."),
    (0x88CEEB, 8, 8, "Carry clear selects the short wait. The other ten nibbles select guard."),
    (0x88C900, 8, 8, "Count the first guard visit immediately."),
    (0x88C912, 8, 8, "Additional weapon scan on each guard visit before expiry."),
    (0x88CEFE, 16, 8, "Below absolute player X=64, force action 2 without drawing."),
    (0x88CF15, 16, 8, "Carry set for horizontal distance at least 80."),
    (0x88CF21, 16, 8, "Carry set for player Y at most 168."),
    (0x88CF33, 8, 8, "Draw once after forming the position bucket."),
    (0x88CF3A, 8, 8, "Subtract reverse-order weights. A borrow ends the search."),
    (0x88CF45, 8, 8, "Twice the remaining Y index selects action 0, 2 or 4."),
    (0x88C872, 8, 16, "Allocation failure consumes the positive marker."),
    (0x88C87E, 8, 16, "Copy the marker into the child's subtype."),
    (0x88C88C, 16, 16, "Copy integer X. +$04 survives."),
    (0x88C895, 16, 16, "Copy integer Y minus 20. +$07 survives."),
    (0x888380, 16, 8, "Read the horizontal word at index X, then multiply by four."),
    (0x888387, 16, 8, "Read the upward-positive vertical word."),
    (0x88839D, 8, 8, "Test the old marker sign before advancing."),
    (0x8883A7, 8, 8, "Integrate both axes before contact and visibility."),
    (0x8883B9, 8, 8, "Release the projectile on this offscreen path."),
    (0x8283A5, 16, 8, "The release clears the header without resetting either fractional byte."),
)


def render(image, result):
    saves, recovery, decisions, runs, late, used, counterfactual = result
    for pc, m, ix, _ in SITES:
        check((pc, (M if m == 8 else 0) | (X if ix == 8 else 0)) in used, f"Unverified width {pc:06X}")
    revision = managed.slash.REVISION
    root = f"https://github.com/sharivan/XSharp/blob/{revision}/XSharp/Engine"
    jedi = root + "/Entities/Enemies/Bosses/Sigma/JediSigma.cs"
    weights = []
    for bucket in range(4):
        counts = Counter(d.action for d in decisions if d.x in (88, 89) and d.bucket == bucket
                         and d.seed != SEEDS[0])
        weights.append(f"| {bucket} | {'≥80' if bucket & 2 else '<80'} | {'≤168' if bucket & 1 else '>168'} | "
                       f"{counts[0]} | {counts[2]} | {counts[4]} |")
    shots = []
    for h, r in zip(runs[0].shots, runs[1].shots, strict=True):
        shots.append(f"| {h.parameter} | {h.birth} | `{h.slot:04X}` | {h.fx},{h.fy} | {r.fx},{r.fy} | "
                     f"{h.vx} / {r.vx} | {h.vy} | {h.first} | {h.release} / {r.release} |")
    pressure = []
    for run in (*runs[2:], late):
        slots = "0, open one at u163" if run is late else str(run.capacity)
        pressure.append(f"| {slots} | " + (", ".join(str(h.parameter) for h in run.shots) or "none") + " |")
    first, reset = counterfactual
    drift = next((a, b) for a, b in zip(first, reset) if a[1:3] != b[1:3])
    normal, zero = drift
    return f"""# X1 B353 · Guard selection and the first Jedi volley

[The first cut](b353-jedi-slash.md) leads to two different decisions in this stage 12
walk. **The ROM chooses a recovery at u70 and chooses the next attack at u130.** In
the compiled control, the slash ends in idle. The following 240 state updates stay
there with `lastState=SLASHING`. The two decisions and the five projectile requests
are separate implementation targets.

## Linked clock

Keep the same u counter, standing target at (128,176), Sigma at (168,175) after the
charge, player contact gate $0C32=1 and the controlled small-pool history from
[Velguarder's defeat](b353-velguarder-handoff.md). The seed is specific to this setup.

| u | Native result | RNG word $0BA6 after the visit |
|---:|---|---|
| 69 | Slash still active | `{saves[69].word(0xBA6):04X}` |
| 70 | Terminal marker selects guard $08 | `{saves[70].word(0xBA6):04X}` |
| 71 | Load 60 and decrement to {saves[71].byte(ROOT+51)} | `{saves[71].word(0xBA6):04X}` |
| 129 | Last additional guard probe, one visit left | `{saves[129].word(0xBA6):04X}` |
| 130 | Select firing action $04 | `{saves[130].word(0xBA6):04X}` |
| 131 | Face X and start sequence nine | `08F5` |
| 162–210 | Five marker opportunities | `08F5` |
| 231 | Back to guard, last shot still live | `1A0F` |
| 239 | Last shot released | `1A0F` |

At u71–129, the resolver runs twice per visit. The guard first tests descriptor
{address(0x86D7A5)} with response zero. The common body path tests again after the
action. At u130 the guard dispatch goes directly to the decision and only the common
scan remains. No incoming player weapon is assumed here.

## Position and draw controls

The {len(recovery)} recovery forks include the observed seed $02ED as an independent
input and seeds $1200–120F. In the latter group the next low nibble covers all 16
values. Nibbles 0–5 select wait $0E and 6–15 select guard $08. The {len(decisions)} guard-expiry
forks use the same inputs with player X 63, 64, 88, 89, 128, 247 and 248 and Y 168
or 169. At X=63 the code forces action $02 without a draw. X=64 enters the ordinary
weighted path. The gate uses the player's absolute coordinate.

The low nibble of the **advanced** seed selects a reverse subtraction from
{address(0x86D7A9)}. Each row below counts one complete set of 16 nibbles
with X at 88 or 89, immediately across the distance boundary.

| Bucket | Absolute separation | Player Y | $00 approach | $02 wall route | $04 volley |
|---:|---|---|---:|---:|---:|
{chr(10).join(weights)}

## Live $2D slots

The [producer](../native-code/x1/x1-actor-65.md) stamps integer coordinates
(168,155). A mirrored control enters the selected action at X=88 and faces right.
The [child](../native-code/x1/x1-pool-f793-2d.md) checks parent HP at +$27, starts
with contact amount 8 and uses {address(0x86C3EB)}. Marker m selects index
18+m facing left or 14−m facing right in the pair table at {address(0x86EE37)}.
The signed velocities below are in 1/256 pixels. Subtract VY from Y to move down.

| m | Birth u | Slot | Left fx,fy | Right fx,fy | VX left / right | VY | First move u | Release u left / right |
|---:|---:|---|---|---|---|---:|---:|---|
{chr(10).join(shots)}

Each child starts on the next projectile pass. Its third update sets the sign
marker, then its fourth starts motion. The final shot remains active across recovery.
In both directions the first two records suffice for this schedule.

The fractional bytes +$04 and +$07 are inherited from the free record. Every launch
checks them immediately before and after admission. To isolate their effect, fork the
first shot after u162 and change only those two bytes to zero. At **u{normal[0]}** the
normal integer center is ({normal[1]},{normal[2]}) while the zeroed control is
({zero[1]},{zero[2]}). This is the first integer difference. A fresh managed object
with the correct velocity and the same integer origin can therefore be a pixel off.

| Available slots at entry | Admitted markers |
|---|---|
{chr(10).join(pressure)}

All six trials, including both directions at full capacity, consume markers 1 through 5
on the same visits. Reopening one slot at u163 misses the first request. The producer
waits for marker 2. Inert $0100 headers occupy reserved slots. Each release here follows
the display check with the contact response blocked. The separate forced stop for player
damage is outside this measurement.

## Compiled XSharp control

Use the same compiled strict X1 fixture as the first slash. Explicitly enter idle with
`firstAttack=true` and place the player 40 pixels forward and one below. Advance
[Entity.CompleteThink]({root}/Entities/Entity.cs#L1137) with the registered state
handlers. This runs the actual state clock with no physics or drawing.

* Entry goes through attack and slash. After the 45 slash callbacks at local counters
  0–44, [OnIdle]({jedi}#L443) sees a prior state of SLASHING. Another 240 calls
  keep IDLE. The seed stays $00EB and no RNG advancement event fires.
* Separately enter [DEFENDING]({jedi}#L498) with each of the 17 seeds. Counters 0–6
  hold and counter 7 decides. With $02ED the result is SHOOTING_BEAM_SABER.
  With $1200–120F the counts are eight ATTACKING, four SHOOTING and four
  SHOOTING_BEAM_SABER. [NextValue(16)]({root}/RNG.cs#L57) reads the current
  remainder. The committed seed remains unchanged in all 17 controls.
* Each of the four SHOOTING entries stays there for 101 further state calls with zero
  [JediSigmaShot]({root}/Entities/Enemies/Bosses/Sigma/JediSigmaShot.cs) instances.
  [OnShooting]({jedi}#L559) has no body logic at the compared revision.

For the engine, keep the recovery draw separate from the position-dependent decision,
retain the guard probe until its expiry, and consume each shot marker exactly once
even if the enemy pool is full. Preserve the lifetime of already emitted projectiles
across the parent's next decision.

## Executed sites

| SNES bus / headerless ROM | A / index bits | Instruction | Effect |
|---|---|---|---|
{sites(image, SITES)}

## Scope and replay

X1 USA only. The exercise does not include full scheduler RNG traffic, player input,
graphics, audio, or a complete managed fight. The .NET 9 Release observations use
`{managed.slash.BUILD}` and {len(managed.SOURCES)} checked portable PDB documents.
Relevant code is compared to `{revision}` with the same player-holder
and unrelated Boss.cs X3 property limitations as the first slash. The 18 host result
lines have SHA-256 `{DIGEST}`.

Set `XSHARP_TEST_ROM_X1` to the private project image and `XSHARP_TEST_JEDI_BUILD`
to the trusted test output with symbols. Regenerate and verify with

```sh
python -B tools/parity/native_x1_jedi_volley.py --build "$XSHARP_TEST_JEDI_BUILD" --write
python -B tools/parity/test_x1_jedi_volley.py -v
```

Omit `--build` to use the digest-checked recorded outcomes. Omit `--write` to check the page.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--build")
    args = parser.parse_args()
    host(args.build)
    image = asm.load_game("X1")
    page = render(image, describe(image))
    if args.write:
        DEST.write_text(page, encoding="utf-8", newline="\n")
    check(DEST.read_text(encoding="utf-8") == page, "Regenerate B353 Jedi volley with --write")


if __name__ == "__main__":
    main()
