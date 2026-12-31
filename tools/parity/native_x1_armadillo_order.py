"""B306. Pair a real X1 arm request with the first compiled threat and actual collision."""
import argparse
from collections import defaultdict
from hashlib import sha256
import os
from typing import NamedTuple

import annotated_routines as asm
import managed_x1_armadillo_order as host
import native_x1_armadillo_guard as guard
from native_x1_armadillo_clock import launch
from native_x1_factory_chute import sites

PAGE = asm.ROOT / "docs/parity/cloud-reviews/b306-armadillo-order.md"
CASES = ((80, 4), (80, 128), (80, 4096), (80, 3), (54, 4), (54, 3), (55, 4), (102, 4), (103, 4))
LABELS = ("W0", "M", "W4", "W2")
B = guard.B
check = guard.require


class Step(NamedTuple):
    shots: tuple
    claim: str
    roll: int
    first: str
    phase: str
    hp: int
    ticks: int


class Early(NamedTuple):
    pending: str
    hp: int
    events: str


def cases():
    for side in (1, -1):
        for dx, seed in CASES:
            for omit in range(1 + (dx == 54)):
                yield side * dx, seed, omit


class Slots(list):
    """At entry to the first actor, capture the weapon records before claims or contact."""
    def __init__(self, p):
        super().__init__()
        self.p = p
        self.shots = ()

    def append(self, pc):
        super().append(pc)
        if pc != 0x80D546:
            return
        p, records = self.p, []
        for i, base in enumerate(guard.SLOTS):
            if not p.byte(base):
                continue
            key = p.byte(base + 10), p.byte(base + 11)
            check(i < 4 and key == ((2, 0), (29, 0), (2, 4), (2, 2))[i], "Arm slot order")
            offset = p.byte(0x860000 | p.word(base + 32))
            if offset & 128:
                offset -= 256
            if p.byte(base + 17) & 64:
                offset = -offset
            records.append((LABELS[i], not p.byte(base + 48),
                            p.word(base + 5) + offset - p.word(B + 5), p.word(base + 8) - p.word(B + 8)))
        self.shots = tuple(records)


def native(image):
    result = {}
    for dx, seed, omit in cases():
        if omit:
            continue
        p = guard.ready(image, right=dx > 0)
        p.trace = Slots(p)
        guard.player(p, dx, seed, False)
        history = []
        for t in range(21):
            p.trace.shots = ()
            claims = launch(p, t + 1, 4 if t == 0 else None)
            shots = p.trace.shots
            check(shots and len(claims) <= 1, "Missing entry or repeated claim")
            claim = first = "-"
            if claims:
                (slot, x, y), = claims
                claim = LABELS[guard.SLOTS.index(slot)]
                check((claim, True, x, y) in shots and p.byte(slot + 44), "Wrong selected threat")
            if 0x849E12 in p.trace:
                first = LABELS[guard.SLOTS.index(p.word(0x1F1E))]
                check(p.byte(0x1F1D) == (29 if first == "M" else 2), "Contact column")
            phase = {0x204: "Wait", 0x404: "WaitGuard", 6: "CounterStart", 8: "HurtStart"}[p.word(B + 2)]
            hp_stores = [v for a, v in p.writes if a & 0xFFFF == B + 39]
            check(hp_stores == ([32, 31, 159] if phase == "HurtStart" else [32]), f"HP stores at {dx}, {seed}, {t}")
            history.append(Step(shots, claim, p.word(0xBA6) & 15, first, phase, p.byte(B + 39) & 127, p.byte(B + 59)))
            if first != "-":
                break
        check(history[-1].first != "-", "Missing first contact")
        result[dx, seed] = history
    return result


def parse(lines):
    managed, early = defaultdict(list), defaultdict(list)
    for row in lines:
        dx, seed, omit, t, detail, claim, roll, first, pending, hp, phase, after, ticks, final, events = row.split()
        key = int(dx), int(seed), int(omit)
        check(len(managed[key]) == int(t), "Host chronology")
        shots = []
        for record in detail.split(","):
            label, index, damage, x, y = record.split(".")
            check(int(index) == 4 + LABELS.index(label) and int(damage) in ((1,) if label == "M" else (0, 4)),
                  "Unexpected entity order or damage")
            shots.append((label, int(damage) > 0, int(x), int(y)))
        check(final == after, "Host HP did not settle")
        managed[key].append(Step(tuple(shots), claim, int(roll), first, phase, int(after), int(ticks)))
        early[key].append(Early(pending, int(hp), events))
    return dict(managed), dict(early)


def verify(native_rows, lines):
    managed, early = parse(lines)
    check(set(managed) == set(cases()), "Missing comparison")
    for key, history in managed.items():
        dx, seed, omit = key
        for t, (cpu, actor) in enumerate(zip(native_rows[dx, seed], history, strict=True)):
            # Newly allocated XSharp children complete their spawn after this actor.
            if t == 5:
                check(cpu.shots[2:] == (("W4", False, cpu.shots[0][2], -3),
                                        ("W2", False, cpu.shots[0][2], -3)), "Initial child state")
                cpu = cpu._replace(shots=cpu.shots[:2])
            check(cpu == actor, f"Mismatch {key} t{t} {cpu} vs {actor}")
            if abs(dx) == 54 and not omit:
                expected = Early("Other", 31, "M")
            else:
                expected = Early("None", 32, actor.first if actor.phase == "HurtStart" else "-")
            check(early[key][t] == expected, f"Unexpected callback at {key} t{t} {early[key][t]}")
    return managed, early, sha256(("\n".join(lines) + "\n").encode("ascii")).hexdigest()


def render(image, native_rows, observed):
    managed, early, digest = observed
    root = f"https://github.com/sharivan/XSharp/blob/{host.REVISION}"
    weapons = root + "/XSharp/Engine/Entities/Weapons"
    boss = root + "/XSharp.Bosses.X1/Armadillo.cs"
    cases_table, controls = [], []
    for dx, seed in CASES:
        path = managed[dx, seed, 0]
        claims = ", ".join(f"{t}/{r.claim}/{r.roll}" for t, r in enumerate(path) if r.claim != "-")
        last = path[-1]
        cases_table.append(f"| {dx} | `{seed:04X}` | {claims} | {len(path)-1}/{last.first} | "
                           f"{last.phase} | {last.ticks} | {last.hp} |")
    for seed in (4, 3):
        for omit in (0, 1):
            result, = managed[54, seed, omit]
            before, = early[54, seed, omit]
            controls.append(f"| {seed} | {'omitted' if omit else 'called'} | {before.pending} | "
                            f"{before.hp} | {before.events} | {result.phase} | {result.hp} |")
    decoded = sites(image, (
        (0x8193A8, 8, 8, "D=$0BA8. Service the player request."),
        (0x83BA36, 8, 16, "D=$0E68. Nonzero weapon +$30 skips this slot."),
        (0x83BA6C, 16, 16, "Compare absolute horizontal distance to 80. Carry set rejects equality."),
        (0x83BA7D, 16, 16, "The vertical limit is 36, also exclusive."),
        (0x83BA82, 16, 16, "X identifies the claim. The low byte of +$2C was zero."),
        (0x83BAA3, 8, 8, "Carry clear after CMP #$04 leaves the claim spent."),
        (0x83B32A, 8, 8, "Enter the separate contact pass after guard selection."),
        (0x849B49, 8, 16, "Clear the previous damage marker at boss +$27."),
        (0x849E12, 16, 16, "Save the actual colliding record from X."),
        (0x849E35, 8, 16, "Publish its weapon column."),
        (0x83B32E, 8, 8, "V set on return takes reflection."),
        (0x83B339, 8, 8, "Guard duration becomes one on reflection."),
        (0x83B343, 8, 8, "The guard bit reached the counter test. Read the contact column."),
        (0x83B348, 8, 8, "Z set for $02. The muzzle $1D misses this and the $03/$01 tests."),
        (0x83B354, 8, 8, "Select action $06 for the next dispatch."),
    ))
    return f"""# B306 · Which arm part reaches Armadillo first

At 80 pixels the compiled X1 module and the ROM agree. **The muzzle
triggers the first guard attempt. The central wave touches the boss at
t13.** At 54 pixels the muzzle itself touches at t0. It can be reflected
without starting a counter. Moving one pixel farther away switches
first contact to the central wave at t9.

The host has an additional effect at 54 pixels. With a successful
guard roll the muzzle reports damage before the boss thinks. Sprite
HP falls from 32 to 31 and returns to 32 in that same visit. X1 writes
only 32 to the boss HP byte on this reflected contact.

This extends the [native guard study](b306-armadillo-guard.md) and
[clock comparison](b306-armadillo-clock.md). Here the compiled
[factory]({root}/XSharp/Engine/PlayerX1ArmBuster.cs#L17-L44) creates
the weapons. The compiled [OnThink]({boss}#L130-L163) chooses the
threat and calls the collision pass. Neither the chosen weapon nor
the contact column is supplied to the controller.

## Matching claims and first contacts

Each distance below was tested on both sides. X1 USA 1.0 SHA-1
`{asm.REVISIONS["X1"].lower()}`. Hold the boss at (128,112) at the entry
to Wait with delay 30, armored and at 32 HP. Keep X stationary at
the same Y facing the boss. Run a standing arm request `$04` at t0
with no other player weapons. Use the centered control from the guard
study. Distances, times and rolls are decimal. Seeds are hexadecimal.

| Distance | RNG seed | Claims t/part/low nibble | First hit t/part | State after contact | Guard ticks | HP |
| ---: | --- | --- | --- | --- | ---: | ---: |
{chr(10).join(cases_table)}

* M denotes muzzle `$1D` in slot `$1268`. W0, W4 and W2 denote the three
  `$02` waves in `$1228`, `$12A8` and `$12E8`, with variants 0, 4 and 2.
  In this clean host allocation entity indices 4, 5, 6 and 7 are W0,
  M, W4 and W2. This mapping is specific to the fixture.
* At 80 pixels to the right, t0 places W0 at (64,−3) with damage
  disabled and M at (57,0) with positive damage. Coordinates are
  signed hitbox-center X and origin Y relative to the boss. At t5 the
  native child slots are initialized with `+$30=2`. XSharp completes
  their spawn after the actor pass. At t6 all three waves become
  eligible at (64,−3). The muzzle is then at (97,0). It leaves the
  active set at t11. W0 reaches (22,−20) at t13.
* At distances 102 and 103, M's initial horizontal offsets are 79 and
  80. Only 79 qualifies. At 103 the first claim moves to W0 at t8.
  Negative distances reverse the X signs. A failed roll consumes its
  reference. The probe verifies the claimed entity and the RNG advance
  event, including draws that return the same seed value.
* Across {sum(map(len, native_rows.values()))} paired visits the comparison
  checks live order, positive damage versus native eligibility, signed
  coordinates, first claims, low nibbles, contact, controller state,
  guard ticks and settled HP. It allows only the stated t5 difference
  for the two disabled children. At the first eligible wave overlap
  the compiled receiver consumes the wave's damage.

## Why an HP event can precede guard

Use the [strict X1 timing]({root}/XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs#L13)
where the [weapon pass]({root}/XSharp/Engine/BaseEngine.cs#L2392-L2416)
runs PostThink before remaining actors. On t0
[the muzzle]({weapons}/X1ArmMuzzleWeapon.cs#L98-L106) calls
[ContactEnemies]({weapons}/X1ArmMuzzleWeapon.cs#L79-L89).
At 54 pixels this reaches the registered boss. Its
[damage handler]({boss}#L323-L329) records an Other attack. The later
[receiver pass]({boss}#L261-L273) sees this pending attack and skips a
second scan. The guard test can still succeed. The
[health synchronization]({boss}#L172-L173) then restores sprite HP.

| Roll | Muzzle PostThink | Pending before boss | Sprite HP before boss | Damage event attacker during t0 | State after boss | Final HP |
| ---: | --- | --- | ---: | --- | --- | ---: |
{chr(10).join(controls)}

The omission control skips only this one newborn muzzle PostThink.
The player is stationary. The compiled
[receiver]({root}/XSharp/Engine/Entities/Enemies/Enemy.cs#L665-L678)
then resolves the same overlapping muzzle through the boss's own
weapon pass. Roll 4 now has no damage event. Roll 3 still produces
one muzzle event and ends at 31 HP. On the ROM the raw HP writes
on damage are `20 → 1F → 9F` in hex, with bit 7 marking damage.
The guard path writes `20` alone.

For engine triage, log both the early damage notification and HP after
OnThink. Check whether a receiver owning its collision pass should defer
the muzzle callback to that pass. Keep the first contact, claim and
controller result separate. These tests do not show a missed counter
at 80 pixels or establish which conditions occurred in the field.

## Executed sites

| SNES bus / headerless file | M/X bits | 65C816 | Observation |
| --- | --- | --- | --- |
{decoded}

## Build, method and limits

The [compiled probe](../../../tools/parity/managed_x1_armadillo_order.py)
uses the trusted Release test directory from `{host.BUILD}`.
It checks each participating assembly against its portable PDB and
{len(host.SOURCES)} source hashes. A comparison with `{host.REVISION}`
finds one source change in this list, the addition of the X3-only
`PausesX3PaletteCycles` property in Boss.cs. All other checked documents
match byte for byte.

A headless test engine supplies the player and the arm factory, with
empty animation frames and a mock sound channel. The harness invokes
weapon spawn, PreThink, DoFrame and PostThink, then the actual boss
OnThink, followed by late child initialization. It observes the first
CanHit in entity order and verifies the corresponding damage, reflection
or pending event. It does not run a complete stage, the full frame
scheduler, player input, reused slots, rendering or a movie. The X1
weapon and boss results do not imply behavior for X2 or X3.

Set `XSHARP_TEST_ROM_X1` and `XSHARP_TEST_ARMADILLO_BUILD` to the
private image and trusted test directory. The latter requires .NET 9,
the local test assemblies and their portable PDBs.

```sh
python -B tools/parity/native_x1_armadillo_order.py --write
python -B tools/parity/test_x1_armadillo_order.py -v
```

The {sum(map(len, managed.values()))} managed rows, including four omission
controls, have SHA-256 `{digest}`.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--build", default=os.environ.get("XSHARP_TEST_ARMADILLO_BUILD"))
    args = parser.parse_args()
    if not args.build:
        parser.error("Specify --build with the trusted Release test directory")
    image = asm.load_game("X1")
    rows = native(image)
    result = verify(rows, host.commands(args.build, cases()))
    page = render(image, rows, result)
    if args.write:
        PAGE.write_text(page, encoding="utf-8", newline="\n")
    check(PAGE.read_text(encoding="utf-8") == page, "Regenerate B306 weapon order with --write")


if __name__ == "__main__":
    main()
