"""B306. Check the weapon response after guard contact and the resulting firing position."""
import argparse
from collections import defaultdict
from hashlib import sha256
import os
from typing import NamedTuple

import annotated_routines as asm
import managed_x1_armadillo_rebound as host
import native_x1_armadillo_guard as guard
from native_x1_armadillo_clock import launch
from native_x1_factory_chute import fork, sites

PAGE = asm.ROOT / "docs/parity/cloud-reviews/b306-armadillo-rebound.md"
B, W = guard.B, guard.W
ROOMS = {425: (3, 5190, 2717), 456: (11, 326, 669)}
COLUMNS = {0: 0, 2: 1, 8: 3}
check = guard.require
SITES = (
    (0x849EEE, 8, 16, "Set shot routine to 4. X is $1228 on this path."),
    (0x849EF1, 8, 16, "Clear its substep."),
    (0x849EF7, 8, 16, "Compare shot ID with the separate arm muzzle."),
    (0x849EFB, 8, 16, "For each ID here, close the contact gate immediately."),
    (0x849ED3, 16, 16, "Retain the horizontal contact word on return from the response."),
    (0x849ED9, 16, 16, "Retain the vertical word."),
    (0x849EE1, 8, 8, "Signal reflection in V."),
    (0x83B32E, 8, 8, "V set takes the fallthrough. D now selects $0E68."),
    (0x83B333, 8, 8, "Add two to the old push budget after CLC."),
    (0x83B335, 8, 8, "Save the byte on the boss."),
    (0x83B33D, 8, 8, "Shift bit 0 of guard flags into carry."),
    (0x83B33E, 8, 8, "Only a live guard proceeds to the weapon column checks."),
    (0x83B354, 8, 8, "Store state 6 on the accepted charge path."),
    (0x81A39B, 16, 16, "Medium response, D now selects $1228. Reload contact X."),
    (0x81A39D, 16, 16, "Replace shot X."),
    (0x81A3A1, 16, 16, "Replace shot Y from +$35."),
    (0x81A3A9, 8, 8, "Advance the gate from 1 to 2."),
    (0x838D48, 16, 16, "Full response. Reload contact X."),
    (0x838D4A, 16, 16, "Replace shot X."),
    (0x838D4E, 16, 16, "Replace shot Y from +$35."),
    (0x838D56, 8, 8, "Advance the same gate."),
    (0x83B79C, 8, 8, "Counter setup writes $80 over the guard flags."),
    (0x83B7A5, 8, 8, "Counter continuation calls the push helper."),
    (0x83BAAE, 8, 8, "Spend a tick when the byte is nonzero."),
    (0x83BAB3, 8, 8, "Second shift moves facing bit 6 into carry."),
    (0x83BAB6, 16, 8, "Select +2 with carry clear."),
    (0x83BABB, 16, 8, "Replace with −2 for carry set."),
    (0x83BAC1, 16, 8, "Commit the new boss X after CLC and ADC."),
    (0x83B7D7, 8, 8, "Start eight allocations at the pose marker."),
    (0x83B7DB, 8, 8, "First allocation. The seven loop calls use 8/16."),
    (0x83B7EB, 8, 16, "Write the remaining count as the variant."),
    (0x83B7F5, 16, 16, "Copy the boss X into the shot."),
    (0x83B7FA, 16, 16, "Copy the boss Y into the shot."),
    (0x83B801, 8, 16, "Retry with wide indices until +$3D reaches zero."),
)
WIDTHS = {pc: (m, x) for pc, m, x, _ in SITES}


class Case(NamedTuple):
    dx: int
    seed: int
    request: int
    control: int
    start: int


class Record(NamedTuple):
    active: bool
    x: int
    y: int
    center: int
    gate: int


class Visit(NamedTuple):
    before: Record
    claimed: bool
    gain: int
    damage: int
    gate: int
    retained: tuple
    phase: str
    hp: int
    ticks: int
    body: int
    push: int
    fan: int


def cases():
    for start in ROOMS:
        for dx in (80, -80):
            for seed in (4, 3):
                for request in COLUMNS:
                    yield Case(dx, seed, request, 0, start)
                    if seed == 4 and request:
                        yield Case(dx, seed, request, 1, start)
                        if request == 8:
                            yield Case(dx, seed, request, 2, start)
    for dx in (79, -79, 81, -81):
        for request in (2, 8):
            yield Case(dx, 4, request, 0, 425)


class Trace(list):
    """Observe the first actor after the real player-weapon and trail sweeps."""
    def __init__(self, cpu, x, y):
        super().__init__()
        self.cpu = cpu
        self.x, self.y = x, y
        self.seen = set()
        self.before = None

    def append(self, pc):
        super().append(pc)
        if pc in WIDTHS:
            width = (8, 16) if pc == 0x83B7DB and pc in self.seen else WIDTHS[pc]
            check((self.cpu.m, self.cpu.ix) == width, f"Operand width at {pc:06X}")
            self.seen.add(pc)
        if pc != 0x80D546:
            return
        p = self.cpu
        check(not any(p.byte(b) for b in guard.SLOTS[1:]), "Extra player shots")
        if not p.byte(W):
            self.before = Record(False, 0, 0, 0, -1)
            return
        x, y = p.word(W + 5) - self.x, p.word(W + 8) - self.y
        gate, center = p.byte(W + 48), 0
        if not gate:
            shift = p.byte(0x860000 | p.word(W + 32))
            if shift & 128:
                shift -= 256
            center = x - shift if p.byte(W + 17) & 64 else x + shift
        self.before = Record(True, x, y, center, gate)


def native_case(start, case):
    p = fork(start)
    _, x, y = ROOMS[case.start]
    check((p.word(B + 5), p.word(B + 8)) == (x, y), "Wrong physical room")
    p.put(0x1E4D, x - 128, 2)
    p.put(0x1E50, y - 112, 2)
    guard.player(p, case.dx, case.seed, False)
    p.trace = Trace(p, x, y)
    history = []
    for t in range(130):
        budget = p.byte(B + 60)
        p.trace.before = None
        claim = launch(p, case.start + t + 1, case.request if t == 0 else None)
        before = p.trace.before
        check(before is not None and (not claim or claim == [(W, before.center - (p.word(B + 5) - x), before.y)]),
              "Wrong claim")
        hit = 0x849E12 in p.trace
        if hit:
            check((p.word(0x1F1E), p.byte(0x1F1D)) == (W, COLUMNS[case.request]), "Wrong weapon")
        gain = 2 * p.trace.count(0x83B335)
        check(p.byte(B + 60) == budget - p.trace.count(0x83BAAE) + gain, "Wrong push accounting")
        if gain:
            check(hit and 0x849EEE in p.trace and 0x849EFB in p.trace and p.word(W + 1) == 4
                  and 0x849EE1 in p.trace and 0x83B33E in p.trace,
                  "Missing reflection response")
        if 0x83B79C in p.trace:
            check(p.byte(B + 55) == 128 and not gain, "Guard flags during counter startup")
        check(p.word(B + 8) == y, "Unexpected vertical motion")
        phase = "HurtStart" if p.word(B + 2) == 8 else guard.state(p)
        retained = p.word(W + 51) - x, p.word(W + 53) - y
        fan = 0
        if 0x83B7D7 in p.trace:
            check(p.trace.count(0x83B7DB) == 8, "Incomplete radial loop")
            for i in range(8):
                shot = guard.SHOT + i * 64
                check((p.byte(shot), p.byte(shot + 10), p.byte(shot + 11),
                       p.word(shot + 5), p.word(shot + 8)) == (1, 4, 8 - i, p.word(B + 5), y),
                      "Wrong radial origin")
                fan += 1
        history.append(Visit(before, bool(claim), gain, int(phase == "HurtStart"),
                             p.byte(W + 48) if p.byte(W) else -1, retained, phase,
                             p.byte(B + 39) & 127, p.byte(B + 59), p.word(B + 5) - x, p.byte(B + 60), fan))
        if fan or phase == "HurtStart" or case.request == 0 and t == 12:
            break
    check(len(history) < 130, "Missed release")
    if case.seed == 4 and case.request:
        restoration = (0x81A39B, 0x81A39D, 0x81A3A9) if case.request == 2 else (0x838D48, 0x838D4A, 0x838D56)
        check(p.trace.seen.issuperset((*restoration, 0x83B79C, 0x83BAC1, 0x83B7F5, 0x83B7FA)),
              "Missing impact and launch")
    return history, p.trace.seen


def native(image):
    rows, seen = {}, set()
    for start, (stage, _, _) in ROOMS.items():
        checkpoint = guard.forks(image, stage)[start]
        for case in cases():
            if case.start == start and not case.control:
                rows[case], executed = native_case(checkpoint, case)
                seen.update(executed)
    check(seen == set(WIDTHS), "Missing decoded sites")
    return rows


class Weapon(NamedTuple):
    overlap: bool
    damage: int
    after: int


def parse(lines):
    observed, shots = defaultdict(list), defaultdict(list)
    for line in lines:
        fields = line.split()
        case = Case(*map(int, fields[:5]))
        t, column, live, x, y, center, potency, gate, claim, overlap, gain, damage, after, post, rx, ry = map(
            int, fields[5:21])
        check(t == len(observed[case]) and column == COLUMNS[case.request], "Wrong sequence or column")
        before = Record(True, x, y, center if gate == 0 else 0, gate) if live else Record(False, 0, 0, 0, -1)
        observed[case].append(Visit(before, bool(claim), gain, damage, post, (rx - 128, ry - 112),
                                    fields[21], *map(int, fields[22:])))
        shots[case].append(Weapon(bool(overlap), potency, after))
    return dict(observed), dict(shots)


def gains(rows):
    return [i for i, row in enumerate(rows) if row.gain]


def removed(rows):
    return next((i for i, row in enumerate(rows) if not row.before.active), None)


def verify(native_rows, lines):
    managed, weapons = parse(lines)
    check(set(managed) == set(cases()) and set(native_rows) == {c for c in cases() if not c.control},
          "Incomplete traces")
    for case, rows in managed.items():
        native_trace = native_rows[case._replace(control=0)]
        shots = weapons[case]
        contact = {0: 9, 2: 13, 8: 10}[case.request]
        side = 1 if case.dx > 0 else -1
        check([i for i, r in enumerate(rows) if r.claimed] == [int(case.request == 8)], "Threat time")
        for t, (rom, host_row) in enumerate(zip(native_trace, rows, strict=True)):
            check((rom.claimed, rom.damage, rom.phase, rom.hp, rom.ticks, rom.fan) ==
                  (host_row.claimed, host_row.damage, host_row.phase, host_row.hp, host_row.ticks, host_row.fan),
                  f"Controller mismatch {case} at t{t}")
            if t <= contact or case.control == 2:
                check(rom.before == host_row.before, f"Weapon motion mismatch {case} at t{t}")
            if case.control or not case.request or case.seed == 3:
                check((rom.body, rom.push, rom.gain) == (host_row.body, host_row.push, host_row.gain),
                      f"Body mismatch {case} at t{t}")
        first, other = native_trace[contact], rows[contact]
        check(first.gate == 1 and first.retained[1] == -3 and shots[contact].overlap, "Contact point")
        if case.seed == 3:
            check(first == other and first.phase == "HurtStart" and first.hp == 31 and first.damage == 1
                  and not gains(rows) and len(rows) == contact + 1 and shots[contact].after == 0, "Failed guard")
            continue
        check(gains(native_trace) == [contact] and first.gain == 2 and first.hp == 32, "Native reflection")
        following = native_trace[contact + 1]
        check(following.gate == 2 and following.before.gate == 2, "Response update")
        if case.control == 2:
            check(other.gate == 1 and other.retained == first.retained and removed(native_trace) == removed(rows),
                  "Full charge impact control")
        else:
            check(other.gate == 0 and other.retained == (-128, -112), "Unexpected retained contact")
        if case.request == 0:
            check(shots[contact].after == 0 and gains(rows) == [contact] and rows[contact + 1].gate == 1
                  and rows[-1].body == -2 * side and rows[-1].fan == 0, "Pellet response")
            continue
        check((following.before.x, following.before.y) == first.retained and
              [r.push for r in native_trace[contact:contact + 4]] == [2, 2, 1, 0], "Native contact reload")
        check(removed(native_trace) == contact + 15 and removed(rows) == contact + (15 if case.control == 2 else 7),
              "Weapon release time")
        count = 1
        if not case.control:
            count = 3 + int(abs(case.dx) < {2: 80, 8: 81}[case.request])
        check(gains(rows) == list(range(contact, contact + count)), "Reflection count")
        if case.control:
            check(shots[contact].after == 0, "Missing intervention")
        else:
            power = {2: 2, 8: 4}[case.request]
            check(all(s == Weapon(True, power, power)
                      for s in shots[contact:contact + count + 1]), "Repeated damage and pre-move overlap")
        check(len(rows) == contact + 110 and rows[-1].fan == 8 and rows[-1].body == -4 * side * count
              and native_trace[-1].body == -4 * side, "Radial origin")
    return managed, weapons, sha256(("\n".join(lines) + "\n").encode("ascii")).hexdigest()


def render(image, native_rows, observed):
    managed, shots, digest = observed
    root = f"https://github.com/sharivan/XSharp/blob/{host.REVISION}"
    boss = f"{root}/XSharp.Bosses.X1"
    entities = f"{root}/XSharp/Engine/Entities"
    weapons = entities + "/Weapons"
    table, per_visit = [], []
    for distance in (79, 80, 81):
        for request, name in ((2, "Medium"), (8, "Full")):
            key = Case(distance, 4, request, 0, 425)
            rom, actor = native_rows[key], managed[key]
            t, = gains(rom)
            table.append(f"| {distance} | {name} | {t} | {rom[t].retained[0]} | "
                         f"{', '.join(map(str, gains(actor)))} | {len(actor) - 1} | "
                         f"{rom[-1].body} | {actor[-1].body} |")
            if distance == 80:
                for i in range(t, gains(actor)[-1] + 2):
                    a, b = rom[i], actor[i]
                    per_visit.append(f"| {name} | {i} | {a.before.x} / {b.before.x} | "
                                     f"{a.gate} / {b.gate} | {shots[key][i].after} | {a.gain} / {b.gain} | "
                                     f"{a.push} / {b.push} | {a.body} / {b.body} |")
    return f"""# B306 · One charged shot can push Armadillo several times

Both the medium and full Buster shots trigger all eight counter
projectiles in this [R159]({root}/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r159-armadillo-charged-shot-absorption-b306)
control. At 80 pixels the ROM moves the boss **4 pixels** away from X.
The compiled XSharp boss moves **12 pixels on medium and 16 on full**.
The same shot can add another pair of recoil ticks on every overlap.
That shifts the entire fan without changing the release visit.

This follows the [guard](b306-armadillo-guard.md),
[pose clock](b306-armadillo-clock.md) and [arm upgrade](b306-armadillo-order.md)
studies. Here X has **no arm upgrade**. The check runs the weapon through
reflection and follows the actual projectile allocations.

## First contact through launch

At t0 request `$02` for medium or `$08` for full. Place X to the right,
facing the boss at the same height. Positions are signed pixel offsets
from the initial boss origin. Visits and positions are decimal.
The retained X is the ROM contact word, distinct from the shot origin.
The last two columns give the launch X of every projectile.

| Distance | Shot | First hit t | Retained X | XSharp recoil additions at t | Fan t | ROM X | XSharp X |
| ---: | --- | ---: | ---: | --- | ---: | ---: | ---: |
{chr(10).join(table)}

Changing sides reverses the signs. The 80 pixel rows repeat in the
rematch. At 80, the medium shot claims the guard at t0. The full shot
has `+$30=2` at t0 and first qualifies at t1. Both hit on the same
visit in the ROM and XSharp. In both the fan starts 109 visits later.
The boss stays at 32 HP.

### Why the displacement changes

Pair entries are ROM / XSharp. The shot X precedes the actor.
Gate, damage, recoil budget and body X follow it. Each row starts
with a positive XSharp `CanHit` check *before* the boss moves.
The last row per charge shows why that check alone overcounts contacts.
The actual receiver tests after movement. Gain counts new ticks after
allowing for any tick spent in the same visit.

| Shot | t | Shot X | Gate | XSharp damage | Gain | Budget | Body X |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(per_visit)}

The ROM uses the same `$1228` weapon slot throughout. The shared contact
handler writes routine 4, substep 0 and `+$30=1` immediately. It stores
the contact in `+$33/+$35`. On the next update the selected weapon handler
moves to that point, (14,−3) here, and increments `+$30` again. The boss
sets up Counter with `+$37=$80`. The following two visits each spend a
tick from `+$3C` and move two pixels. No second reflection replenishes it.

The [XSharp receiver]({boss}/Armadillo.cs#L260-L309) calls `weapon.Reflect()`
and clears the damage argument. Both [medium]({weapons}/BusterSemiCharged.cs#L261-L270)
and [full]({weapons}/BusterCharged.cs#L121-L130) switch to the exploding
state. The weapon's own `Damage` remains 2 or 4. Its slot retains zero
contact words and an open gate. [CanHit]({weapons}/Weapon.cs#L280-L287)
continues to allow hits while the boxes intersect. Every subsequent
[deflection]({boss}/Controllers/ArmoredArmadilloControl.cs#L484-L496)
adds two ticks, even though only the first can start Counter.
[Push]({boss}/Controllers/ArmoredArmadilloControl.cs#L465-L482) consumes
the extra ticks. [Fire]({boss}/ArmadilloShot.cs#L28-L45) uses that moved
origin for all eight slots.

## Controls at 80 pixels

* With seed 3 the same three requests, including pellet `$00`, produce
  one real damage event and 31 HP. Both sides agree on `HurtStart`,
  contact coordinates and gate 1. These runs stop on that visit.
* With seed 4 the pellet reflects at t9, clears its damage and does
  not start Counter. Through t12 the body moves two pixels in both.
  XSharp's gate is 0 on contact and 1 on the next visit, one step
  behind the ROM. The pellet test ends at t12.
* In eight diagnostic runs set `Damage` to zero only after the first
  medium or full deflection. One recoil addition remains. All body
  positions and launch coordinates then agree. Contact words still
  stay zero and the weapon disappears seven visits after contact,
  eight visits earlier than on the ROM.
* In four other runs call [X1FullCharge.ReflectFrom]({weapons}/X1FullCharge.cs#L168-L193)
  after the normal full reflection. Gate, contact words, motion,
  availability and recoil then agree through release, including the
  first absent visit t25. This extra invocation tests the existing
  response in isolation. A production path would need to select a
  single response. This control does not establish a medium equivalent.

For triage, check that one reflected shot becomes immediately ineligible,
then verify the retained contact and the first free slot visit separately.
The field report's missing attack was not reproduced in these guarded
runs. The positional discrepancy alone does not establish its cause.

## Executed instructions

The harness checks operand widths while executing the paths. M/X give
accumulator and index widths in bits. The allocator returns wide indices.

| SNES bus / headerless file | M/X | 65C816 | Observation |
| --- | --- | --- | --- |
{sites(image, SITES)}

## Method and limits

X1 USA 1.0 SHA-1 `{asm.REVISIONS["X1"].lower()}`. The 32 native runs
cover {sum(map(len, native_rows.values()))} visits. Fork stage `03` at
visit 425 in Wait (5190,2717) or `0B` at 456 in Volley (326,669).
Center the camera on the boss. Keep a fixed player and seed `$0BA6`
with 4 or 3. Start from the firing request, run the player weapon and
trail sweeps, then the first boss. Read the shot before that actor
and check the eight allocated origins before projectile movement.

The [compiled fixture](../../../tools/parity/managed_x1_armadillo_rebound.py)
uses the trusted .NET 9 Release test directory at `{host.BUILD}`.
It verifies the loaded assemblies against their portable PDBs and
{len(host.SOURCES)} source documents. Against `{host.REVISION}` the
boss base adds an X3 property. Player.cs and PlayerGunOrigin.cs differ
elsewhere. The checks compare the actual firing methods, X1 gun anchor
and firing origin blocks in those two files. Other checked files match.

Set the equivalent controller phase and origin (128,112) in a fresh
headless engine per run. Use the strict X1 player and Buster profiles
and the [standing factories]({entities}/Player.cs#L3925-L3962) with
the [charged flag]({entities}/PlayerX1BusterCharge.cs#L98-L112).
Invoke weapon spawn, PreThink, DoFrame and PostThink, then Armadillo
OnThink. Check one owned slot and observe guard claims and HP changes.
The fixture uses empty frames and a mock sound channel. It omits button
hold, the full scheduler, moving terrain contacts, preoccupied slots,
rendering, audio output and movie replay. No conclusion extends to X2
or X3. These diagnostics leave the engine unchanged.

Set `XSHARP_TEST_ROM_X1` to the private image and
`XSHARP_TEST_ARMADILLO_BUILD` to the trusted test directory.

```sh
python -B tools/parity/native_x1_armadillo_rebound.py --write
python -B tools/parity/test_x1_armadillo_rebound.py -v
```

The {sum(map(len, managed.values()))} compiled records, including twelve
intervention runs, have SHA-256 `{digest}`.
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
    observed = verify(rows, host.commands(args.build, cases()))
    page = render(image, rows, observed)
    if args.write:
        PAGE.write_text(page, encoding="utf-8", newline="\n")
    check(PAGE.read_text(encoding="utf-8") == page, "Regenerate B306 recoil with --write")


if __name__ == "__main__":
    main()
