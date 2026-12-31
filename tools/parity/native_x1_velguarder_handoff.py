"""B353. Carry native charged hits from Velguarder's full bar to the second boss."""
import argparse
from typing import NamedTuple

import annotated_routines as asm
from managed_field_symbols import source_bytes
from native_probe import M, X, Probe
from native_x1_factory_chute import address, check, fork, sites
import native_x1_velguarder_opening as intro
from native_x1_velguarder_opening import CHILD, ROOT, SMALL, W
import test_x1_sigma_handoff as sigma


DEST = asm.ROOT / "docs/parity/cloud-reviews/b353-velguarder-handoff.md"
BOSS = intro.BOSSES + "Boss.cs"
ENEMY = range(0x1428, 0x1628, 64)
FLAGS = (0xBD8, 0x1F0C, 0x1F13, 0x1F14, 0x1F17)
COOLDOWN = range(363, 397)
BEFORE = (*COOLDOWN, 702, 735, 770, 849, 850, 1080, 1081, 1285, 1286)


def check_host():
    intro.check_host()
    boss, jedi = (source_bytes(path, revision=intro.REVISION).decode("utf-8-sig") for path in (BOSS, intro.JEDI))
    for line in ("HealthFillingFrameCounter = 0", "if (HealthFillingFrameCounter % 2 == 0)",
                 "if (Health == MaxHealth)", "HealthFilling = false;", "OnHealthFilled();",
                 "OnHealthFilled() => OnStartBattle();", "Engine.Player.InputLocked = false;"):
        check(line in boss, f"Recheck Boss.cs at {line}")
    for line in ("FRAMES_TO_START_FILL_HP = 78 + 32", "CONTACT_DAMAGE = 10", "ATTACKING_SPEED = 1024 / 256.0",
                 "base.OnStartBattle();", "State = JediSigmaState.IDLE;", "if (firstAttack)"):
        check(line in jedi, f"Recheck JediSigma.cs at {line}")


def flags(p):
    return tuple(p.byte(addr) for addr in FLAGS)


def contact(p, t, child, selector=3):
    """Center an independent ready weapon six pixels above the pre-move dog."""
    x, y = p.word(child + 5), p.word(child + 8)
    intro.launch(p, selector, x - 16, y - 3, intro.READY[selector])
    sigma._step(p, t)
    lethal = 0x849E94 in p.trace
    check(0x849E12 in p.trace and (p.word(0x1F1E), p.byte(0x1F1D)) == (W, selector)
          and p.byte(W + 48) == int(not lethal) and (not lethal or p.byte(W + 1) == 6),
          f"Missing weapon claim at {t}")


class Damage(NamedTuple):
    t: int
    x: int
    y: int
    hp: int
    action: int
    timer: int


class Walk(NamedTuple):
    hits: list
    times: dict
    used: set
    before: dict
    result: Probe
    projectiles: list


def enemy_scan(p, t):
    """Advance live enemy shots once before the regular scan. No player controller."""
    intro.select(p, 0)
    for addr in (0xA3, 0xA5, 0xA6, 0x1F25, 0xBD4, *range(0xE7, 0xEE)):
        p.put(addr, 0)
    p.put(0xB9C, t)
    p.run(0x80D24D, stop=(0x80D25A, *sigma.FRONTIERS), limit=28000, hooks={0x8087A2: lambda q: None})
    check(p.pc == 0x80D25A and p.s == 511, f"Enemy shot scan at {t}")


def fight(image, owner=ROOT):
    """Repeat with the earlier child too. End that control after the first parent release."""
    start = {}
    c = intro.opening(image, owner, saves=start)
    child, p = c.child, start[361]
    delta = c.receive - 362
    hits, times, used, before = [], {}, set(), {}
    previous, projectiles = (), []
    for t in range(362, 1287 if owner == ROOT else 851 + delta):
        if t in BEFORE and owner == ROOT:
            before[t] = fork(p)
        if previous:
            enemy_scan(p, t)
        if t == 770 + delta:
            # Keep all live records and occupy every remaining header, only in this branch.
            sigma._reserve(p, [s for s in sigma.SMALL if not p.word(s)])
        if t == 1080:
            check(p.word(sigma.SMALL[-1]) == 256, "The text control needs an inert header")
            sigma._zero_word_slots(p, sigma.SMALL[-1:])
        if t == 1081:
            check(p.byte(0x1F2C) == 128 and p.byte(sigma.SMALL[-1] + 10) == 42, "No second window")
            p.put(0x1F2C, 0)
        if t in range(c.receive, c.receive + 341, 34):
            check((p.byte(child + 39) & 127, p.byte(child + 56)) == (32 - 3*len(hits), 0), f"HP at {t}")
            contact(p, t, child)
            hits.append(Damage(t, p.word(child + 5), p.word(child + 8), p.byte(child + 39),
                               p.byte(child + 2), p.byte(child + 56)))
            # The weapon was claimed. Retire its isolated record before the next trial.
            for addr in range(W, W + 64, 2):
                p.put(addr, 0, 2)
        else:
            sigma._step(p, t)
        current = tuple(s for s in ENEMY if p.byte(s))
        if current != previous:
            check(all(p.byte(s + 10) == 41 for s in current), "Unrecognized enemy shot")
            projectiles.append((t, current))
            previous = current
        used.update(p.executed.keys())
        for pc in (0x82C938, 0x82D054, 0x82D0A4, 0x82D0DF, 0x88C585, 0x88C5AA, 0x88C5C6,
                   0x88C616, 0x88C63A, 0x88C661, 0x88C678, 0x88C684, 0x88C6A0, 0x88C6EB):
            if pc in p.trace:
                times.setdefault(pc, []).append(t)
        if 702 + delta <= t < 849 + delta:
            check(flags(p) == (1, 1) + (int(t < 735 + delta),) * 3, f"Unexpected gate at {t}")
        if 770 + delta <= t < 849 + delta:
            check((p.byte(child + 53), p.byte(child + 59)) == (849 + delta - t, 1), f"Landing at {t}")
        if 849 + delta <= t < 1081:
            check(not p.word(child) and flags(p) == (0,) * 5 and p.word(0x1F0E) == child,
                  f"Release loses the previous health source at {t}")
        if 1081 <= t <= 1285:
            check((p.word(0x1F0E), p.word(owner + 32)) == (owner, child), "Wrong pointer lifetime")
        if 1192 <= t <= 1285:
            check(p.byte(owner + 39) == (128 | min(32, (t - 1191) // 2)), "Unexpected Sigma HP")
    check(not previous, "Shots survived the first encounter")
    return Walk(hits, times, used, before, p, projectiles)


class Response(NamedTuple):
    t: int
    selector: int
    damage: int
    armed: bool
    reacted: bool
    remaining: int


def responses(main):
    rows = []
    for t in COOLDOWN:
        for selector in (0, 3):
            p = fork(main.before[t])
            previous = p.byte(CHILD + 39) & 127
            contact(p, t, CHILD, selector)
            main.used.update(p.executed.keys())
            rows.append(Response(t, selector, previous - (p.byte(CHILD + 39) & 127),
                                 0x82CFB8 in p.trace, 0x82C985 in p.trace, p.byte(CHILD + 56)))
    return rows


def last_hit(main):
    rows = []
    for hp in (0, 1, 128, 129):
        p = fork(main.before[702])
        p.put(0xBCF, hp)
        contact(p, 702, CHILD)
        main.used.update(p.executed.keys())
        check(0x82C934 in p.trace and p.byte(CHILD + 39) == 128, "Lethal hit missed its branch")
        rows.append((hp, p.word(CHILD + 1), p.byte(CHILD + 56), flags(p)))
    velocities = []
    for dx in (-1, 0, 1):
        p = fork(main.before[735])
        p.put(0xBAD, p.word(CHILD + 5) + dx, 2)
        sigma._step(p, 735)
        velocities.append((dx, intro.signed(p.word(CHILD + 26)), p.word(CHILD + 28), p.byte(CHILD + 30)))
        main.used.update(p.executed.keys())
    return rows, velocities


def landing(main):
    rows = []
    for cap in (0, 1, 15, 16, 17, 29):
        p = fork(main.before[770])
        free = [s for s in sigma.SMALL if not p.word(s)]
        check(len(free) == 29, "Opening helper and first window must both remain allocated")
        sigma._reserve(p, free[cap:])
        sigma._step(p, 770)
        main.used.update(p.executed.keys())
        check((p.word(CHILD + 5), p.word(CHILD + 8), p.byte(CHILD + 53), p.byte(CHILD + 59)) ==
              (207, 192, 79, 1), "Landing placement changed")
        params = tuple(p.byte(s+11) for s in free if p.byte(s) and p.byte(s+10) == 43)
        check(params == (0, 32) * (min(cap, 16) // 2) + ((0,) if cap in (1, 15) else ()), "Burst order")
        rows.append((cap, p.trace.count(0x82D15A), p.trace.count(0x82D161), len(params), p.word(0xBA6)))
        if cap == 29:
            sigma._step(p, 771)
            sigma._step(p, 772, end=0x84A46D)
    return rows


def dialogue(main):
    rows = []
    for free, delay in ((False, 0), (True, 0), (True, 1), (True, 2)):
        p = fork(main.before[1080])
        if free:
            sigma._zero_word_slots(p, sigma.SMALL[-1:])
        sigma._step(p, 1080)
        check(0x83F74A in p.trace and p.byte(0x1F2C) == 128 * free, "Wrong message gate")
        main.used.update(p.executed.keys())
        times = {}
        for t in range(1081, 1289):
            if free and t == 1081 + delay:
                p.put(0x1F2C, 0)
            sigma._step(p, t)
            for pc in (0x88C63A, 0x88C661, 0x88C678, 0x88C684, 0x88C6A0):
                if pc in p.trace:
                    times.setdefault(pc, t)
            if 0x88C6A0 in p.trace:
                break
        rows.append((free, delay, *(times[pc] for pc in (0x88C63A, 0x88C661, 0x88C678, 0x88C684, 0x88C6A0))))
    return rows


def describe(image):
    main = fight(image)
    earlier = fight(image, CHILD)
    return main, earlier, responses(main), last_hit(main), landing(main), dialogue(main)


SITES = (
    (0x82CD31, 8, 16, "Commit projectile ID $29 after a successful reservation."),
    (0x82CFB8, 8, 8, "Action $0A rearms the reaction before the weapon check."),
    (0x82C979, 8, 8, "A nonzero +$3C still suppresses a repeat."),
    (0x82C98F, 8, 8, "Load 34 when eligible, including a claim with zero HP loss."),
    (0x849E94, 8, 16, "Zero target HP on a lethal claim."),
    (0x849E9D, 8, 16, "X is the attacking weapon. Set its phase to 6."),
    (0x82C934, 8, 8, "Z tests X's low seven HP bits before dog defeat."),
    (0x82D04D, 8, 8, "Branch only with zero on entry."),
    (0x82D054, 8, 8, "Start clearing the three update gates."),
    (0x82D190, 16, 8, "Carry after player X minus child X selects negative VX, including equality."),
    (0x82D1D0, 16, 8, "Defeat uses upward VY $0480."),
    (0x82D0A2, 8, 8, "Z means no floor contact after masking bit 2."),
    (0x82D15A, 8, 16, "Stop the burst on the first failed allocation."),
    (0x82D0CF, 8, 8, "Landing counts immediately, even with no free effects."),
    (0x82D0DF, 8, 8, "Signal zero to the waiting parent."),
    (0x82D0E2, 8, 8, "Release the child's direct page."),
    (0x88C573, 8, 8, "Keep waiting while the shared latch remains nonzero."),
    (0x88C62F, 8, 8, "The second prompt holds only while N is set."),
    (0x88C63A, 16, 8, "TDC publishes the parent's own direct page."),
    (0x88C643, 8, 8, "Send phase 4 to the still-linked small helper."),
    (0x88C655, 8, 8, "The negative marker is tested after animation advances."),
    (0x88C66B, 8, 8, "Even ticks skip HP increments but still set bit 7."),
    (0x88C684, 8, 8, "The last increment arms 30 before unlocking."),
    (0x88C6A0, 8, 8, "Switch the parent to combat phase $0A."),
    (0x88C6E0, 16, 8, "Replace the obsolete child pointer with the collision descriptor."),
    (0x88C6EB, 8, 8, "Resolve player weapons against the second boss."),
)


def render(image, result):
    main, earlier, responses_, (lethal, velocities), capacities, windows = result
    for pc, m, ix, _ in SITES:
        check((pc, (M if m == 8 else 0) | (X if ix == 8 else 0)) in main.used, f"Unverified width at {pc:06X}")
    root = f"https://github.com/sharivan/XSharp/blob/{intro.REVISION}"
    damage = "\n".join(f"| {h.t} | {h.x},{h.y} | {h.hp & 127} | `{h.action:02X}` | {h.timer} |" for h in main.hits)
    branch = "\n".join(f"| `{hp:02X}` | `{state & 255:02X}/{state >> 8:02X}` | {timer} | "
                       f"{' '.join(str(value) for value in gates)} |" for hp, state, timer, gates in lethal)
    burst = "\n".join(f"| {available} | {attempts} | {born} | `{seed:04X}` |"
                      for available, attempts, born, _, seed in capacities)
    clocks = "\n".join(f"| {'yes' if success else 'no'} | {held} | {source} | {end} | {first} | {full} | {control} |"
                       for success, held, source, end, first, full, control in windows)
    return f"""# X1 B353 · Velguarder defeat and Sigma's second descent

[Request B353]({root}/docs/parity/cloud-reviews/field-reports-2026-12-27.md#L461)
asks for the handoffs inside Sigma IV. This continuation of [Velguarder's opening](b353-velguarder-opening.md)
takes the child from 32 HP to release. **Three events have different owners and deadlines.**
The child lets go of $1F3F at t849. Sigma replaces the health source at t1081 and releases
the player at t1285, 30 visits after the second bar reaches 32.

## Eleven independent hits without assigning enemy HP

Use the same regular and small-record scans and the same t counter as the opening.
On each listed visit, run two native passes of a fresh right-facing $03 weapon in $1228.
Place X at the dog's pre-move (x−16,y−3) so the weapon starts at (x,y−6).
Each position below is measured after the dog's action. Retire only the trial weapon
between claims. The player does not run a movement or charge controller. These placements
exercise the resolver in a real actor sequence without implying a legal input route.

| t | Dog X,Y | HP low seven bits | +$02 | +$38 |
|---:|---|---:|---|---:|
{damage}

The enemy-shot pass at {address(0x80D24D)} runs before each regular scan with an active
projectile. The interrupted attack leaves $29 records on t489, 491, 493, 495 and 497.
Their slots from $1428 to $1528 clear on t548, 550, 552, 554 and 556 respectively.
One more projectile reuses $1428 from t562 through t611. The two groups do not fill the
eight-shot pool. The fixture clears player contact between passes, so projectile damage to
X is outside this test.

### Why waiting for the reaction to end is insufficient

The {len(responses_)} additional contacts fork one scan at a time from t363 through t396.
Both ordinary $00 and charged $03 claim the slot at every sampled visit.

* t363–384 retain +$3C. A second $03 cannot restart action $0C.
* t385 is the first $0A update. It clears +$3C and $1F1D before checking weapons.
  From t385 through t395 the charged claim can restart $0C with +$38=33 while **HP remains 29**.
  On t395 an ordinary claim instead counts +$38 down to zero.
* At t396 +$38 is zero on entry. The ordinary control removes one HP and finishes with 23
  visits on the timer. The charged one removes three and finishes with 33.
  Testing only for a published weapon pointer or changed action would overcount damage.

## Defeat gates and motion

The final $03 connects against two HP at t702. The shared resolver writes target +$27=$80
and weapon +$01=6, leaving weapon +$30 at zero. Surviving claims had +$30=1.
The next branch tests **player** HP. Gate order below is $0BD8, $1F0C, $1F13, $1F14, $1F17.

| Raw $0BCF | Dog +$01/$02 | +$38 | Five gates |
|---|---|---:|---|
{branch}

The two zero-low-HP controls return to the hit reaction on this scan. They establish no
simultaneous-death outcome beyond it. In the main run the first two gates stay set through
t848. The other three clear at t735, one visit after +$35 counts from one to zero.
The launch uses upward VY={velocities[0][2]}/256 and acceleration {velocities[0][3]}/256.
With player X one pixel left of the dog, VX is +640/256. At equality and one pixel right
it is −640/256. The normal control lands at (207,192) on t770.

The landing sets +$3B=1 and counts +$35 from 80 to 79 immediately. The burst asks for
up to sixteen pool-local $2B records. The observed parameters alternate $00 and $20.
The RNG values below are post-scan words at $0BA6 from the fixed starting seed $1234.

| Free small records | Burst attempts | Allocated | RNG after landing |
|---:|---:|---:|---|
{burst}

The opening's $3E helper and $2A message record are retained. With all other slots free,
the independent run stops at {address(0x84A46D)} on t772. The longer run uses a separate
zero-capacity branch from t770, reserving all unoccupied small records with inert $0100
headers. This holds the burst and later effects out of the sequence. No omitted worker's
results are inferred. Release timing below applies to this controlled branch.

## The parent and child run in slot order

| Regular slots $65 → $26 | Lethal | Launch | Floor | Child released | Parent accepts |
|---|---:|---:|---:|---:|---:|
{chr(10).join(f"| `{a:04X}` → `{b:04X}` | " + " | ".join(str(w.times[pc][0]) for pc in (0x82C938, 0x82D054, 0x82D0A4, 0x82D0DF, 0x88C585)) + " |" for a, b, w in ((ROOT, CHILD, main), (CHILD, ROOT, earlier)))}

Each run starts from the matching opening order. The earlier child enters combat two scans
later but its parent sees the release **on the same scan**. In the first row the parent
has already run when the child clears $1F3F. The parent therefore waits until t850,
sets X to $3A and starts 120 visits. At t970 it starts 20 more. At t990 it resets Y to −18.
The next twelve descending runs and rewinds end with the second prompt at t1080.

## Replacing the health source

The main run frees one inert header before t1080, allowing a $2A request. Each held
visit keeps $1F2C negative until a synthetic acknowledgement. An exhausted pool skips
the request and still advances to step 6. Observe the different odd-clock alignments.

| $2A allocated | Held | Source changed | Terminal marker | First HP | Full | Player released |
|---|---:|---:|---:|---:|---:|---:|
{clocks}

In the main run $1F0E holds the old $0EA8 address after that record is released. At t1081
the parent publishes $0E68 and switches its $3E helper to phase 4. Its own +$20 still
contains $0EA8 through t1285. The first combat dispatch at t1286 replaces +$20 with
{address(0x86D787)} and uses receiver $12. Avoid treating a retained pointer as a live actor.

## Executed sites

See the complete [child](../native-code/x1/x1-actor-26.md) and
[parent](../native-code/x1/x1-actor-65.md) disassemblies for adjacent branches.

| SNES bus / headerless ROM | A / index bits | Instruction | Effect |
|---|---|---|---|
{sites(image, SITES)}

## XSharp comparison and limits

At [{intro.REVISION[:9]}]({root}/{intro.JEDI}#L427), JediSigma requests the fill at
counter 78+32. The measured native delay from t1081 to t1191 is also 110 visits.
The [host fill loop]({root}/{BOSS}#L370) advances on even local counter values and calls
`OnHealthFilled` on reaching maximum. Its [base battle entry]({root}/{BOSS}#L619)
unlocks input and [JediSigma]({root}/{intro.JEDI}#L618) selects idle. Keep a distinct
30-visit post-fill delay and preserve the odd global clock alignment. The native damage
field becomes ten on release, consistent with the host constant. This is a source
comparison only. No compiled host timing or full boss parity is established.

This X1 USA probe excludes input playback, text completion, presentation, audio and
other scheduler tasks. The separate capacity controls do not reconstruct a normal
effect schedule. Wolf Sigma and the second boss's later attacks remain separate work.
No new ROM bytes or X2/X3 behavior are credited.

With `XSHARP_TEST_ROM_X1` set to the private project image, regenerate and verify using

```sh
python -B tools/parity/native_x1_velguarder_handoff.py --check-host --write
python -B tools/parity/test_x1_velguarder_handoff.py -v
```

Omit `--write` to compare the report. The optional source check reads the pinned Git object.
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
    check(DEST.read_text(encoding="utf-8") == report, "Regenerate B353 handoff with --write")


if __name__ == "__main__":
    main()
