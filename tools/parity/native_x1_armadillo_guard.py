"""B306. Follow a real X1 Buster request through guard selection and the radial response."""
import argparse
from copy import deepcopy
from functools import lru_cache
import subprocess

import annotated_routines as asm
from test_x1_armadillo import SHOT, ready, reserve, room, state
from test_x1_boss_victory import B, P, W, _scan, weapon_visit
from test_x1_mandrill_ice import STOP

PAGE = asm.ROOT / "docs/parity/cloud-reviews/b306-armadillo-guard.md"
ENGINE = "79557df3ad0057453b814c19d0a5fc44f185ef4f"
REQUESTS = {0: "Pellet", 2: "First charge", 8: "Second charge", 4: "Arm wave"}
SLOTS = tuple(range(W, W + 512, 64))
FORKS = {335: "Roll", 425: "Wait", 456: "Volley"}
HOST = {
    "XSharp.Bosses.X1/Armadillo.cs": ("shot.Damage > 0", ">= 1 and <= 3 => Attack.Buster"),
    "XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs": (
        "if (Guarding && input.Weapon == ArmoredArmadilloWeapon.Buster)", "State = StateId.CounterStart"),
    "XSharp/Engine/Entities/Weapons/BusterWeapon.cs": (
        "PlayerWeaponKind.SemiCharged => 1", "PlayerWeaponKind.Charged => 3"),
    "XSharp/Engine/Entities/Weapons/X1ArmBusterWeapon.cs": (
        "NativeWeaponIndex => 2", "Damage = control.CanDamage ? BaseDamage : 0"),
    "XSharp/Engine/Entities/Weapons/X1ArmMuzzleWeapon.cs": (
        "NativeWeaponIndex => 29", "Damage = control.Alive ? 1 : 0"),
}


def require(condition, message):
    if not condition:
        raise ValueError(message)


def check_host():
    for path, fragments in HOST.items():
        source = subprocess.check_output(["git", "show", ENGINE + ":" + path], cwd=asm.ROOT).decode()
        require(all(part in source for part in fragments), "Check source " + path)


def forks(image, stage):
    current = room(image, stage)
    bodies = {}
    for n in range(1, max(FORKS) + 1):
        _scan(current, n, stop=STOP)
        require(current.pc in (0x80D50F, 0x80D538), "Incomplete entrance")
        if n in FORKS:
            require(state(current) == FORKS[n], "Wrong fork state")
            bodies[n] = deepcopy(current)
    return bodies


def player(p, dx, seed, exposed):
    # Fixed standing player. Preserve the actor, terrain, camera and weapon allocator.
    for off, value in ((17, 64 if dx < 0 else 0), (103, 3)):
        p.put(P + off, value)
    for off, value in ((5, p.word(B + 5) + dx), (8, p.word(B + 8)), (32, 0xA552), (51, 0)):
        p.put(P + off, value, 2)
    if exposed:
        p.put(B + 51, 1)
    p.put(0x0BA6, seed, 2)


def advance(p, tick, request=None):
    p.run(0x80D21C, stop=(0x80D21F,))
    if request is not None:
        require(request in REQUESTS and not any(p.byte(slot) for slot in SLOTS), "Bad request or occupied pool")
        p.put(P + 89, request)
        p.a, p.d = 0, P
        p.run(0x8193A8, limit=10000, stop=STOP)
        require(p.pc == 0x81942A and 0x8194D0 in p.trace and p.byte(W), "Request failed")
    weapon_visit(p, sweep=True, stop=STOP)
    require(p.pc == 0x80D40F, "Early weapon return")
    weapon_visit(p, trails=True, stop=STOP)
    require(p.pc == 0x80D46C, "Early trail return")
    _scan(p, tick, stop=STOP)
    require(p.pc == 0x80D50F and p.s == 0x1FF and p.d == B, "Boss scan failed")


def claims(p, tick):
    if 0x83BA82 not in p.trace:
        return []
    require(p.trace.index(0x83BA82) < p.trace.index(0x83BA9F), "Guard draw out of order")
    found = [a & 0xFFFF for a, v in p.writes if v == 1 and (a & 0xFFFF) - 44 in SLOTS]
    require(len(found) == 1, "Expected one newly claimed slot")
    base = found[0] - 44
    return [(tick, base, p.byte(base + 10), p.word(0xBA6) & 15)]


def contact(initial, fork, request, *, seed=4, exposed=False, left=False):
    p = deepcopy(initial)
    player(p, -80 if left or fork == 335 else 80, seed, exposed)
    attempts = []
    for tick in range(30):
        advance(p, fork + tick + 1, request if tick == 0 else None)
        attempts.extend(claims(p, tick))
        if 0x849E12 not in p.trace:
            continue
        slot = p.word(0x1F1E)
        require(slot in SLOTS and 0x83B32A in p.trace, "Bad weapon contact")
        if 0x83B352 in p.trace:
            require(p.trace.index(0x849E12) < p.trace.index(0x83B352), "Counter before overlap")
        return p, dict(attempts=attempts, tick=tick, column=p.byte(0x1F1D), slot=slot,
                       dx=p.word(slot + 5) - p.word(B + 5), dy=p.word(slot + 8) - p.word(B + 8),
                       action=p.word(B + 2), protection=p.byte(B + 55), hp=p.byte(B + 39),
                       reflected=0x83B335 in p.trace, counter=0x83B352 in p.trace,
                       guard=p.byte(B + 59), push=p.byte(B + 60))
    raise ValueError(f"Missed first contact at fork {fork}, request {request}")


def follow(p, fork, tick):
    """Stop at the actual fan marker, including the whole weapon pool on every intervening visit."""
    extra = []
    start_x = p.word(B + 5)
    for n in range(tick + 1, tick + 130):
        # The allocation controls fork immediately before the observed marker.
        before = deepcopy(p) if n == tick + 109 else None
        advance(p, fork + n + 1)
        if n == tick + 1:
            require(p.word(B + 2) == 0x206 and p.byte(B + 55) == 128, "Missing setup")
        require(0x83B352 not in p.trace, "Unexpected counter restart")
        if 0x849E12 in p.trace:
            require(0x83B335 in p.trace and p.byte(B + 39) == 32, "Unshielded follow-up")
            extra.append((n, p.word(0x1F1E), p.byte(B + 60)))
        if 0x83B7D7 not in p.trace:
            continue
        require(before is not None and p.trace.count(0x828358) == 8, "Unexpected fan marker or capacity")
        require(p.word(B + 2) == 0x406 and p.byte(B + 52) == 30, "Missing recovery")
        return before, dict(marker=n, displacement=p.word(B + 5) - start_x, extra=extra)
    raise ValueError("No fan marker")


def capacities(before, tick):
    results = []
    for count in range(9):
        p = deepcopy(before)
        free = sorted((0, 3, 7, 5, 1, 2, 6, 4)[:count])
        reserve(p, SHOT, free, 8, 64)
        advance(p, tick)
        require(0x83B7D7 in p.trace and p.word(B + 2) == 0x406, "Missing recovery after pressure")
        out = []
        for index in free:
            base = SHOT + 64 * index
            require(p.byte(base) and p.byte(base + 10) == 4, "Missing counter shot")
            require(all(p.word(base + i) == p.word(B + i) for i in (5, 8)), "Wrong fan center")
            out.append(p.byte(base + 11))
        results.append((p.trace.count(0x828358), p.byte(B + 61), tuple(out)))
    return results


@lru_cache(maxsize=1)
def describe(image):
    table, timeline, pressure, controls = {}, {}, None, {}
    for stage in (3, 11):
        initial = forks(image, stage)
        for fork, body in initial.items():
            variants = [(4, False)] if fork == 335 else [(4, False), (3, False), (4, True)]
            for seed, exposed in variants:
                for request in REQUESTS:
                    p, row = contact(body, fork, request, seed=seed, exposed=exposed)
                    key = (stage, fork, seed, exposed, request)
                    table[key] = row
                    if row["counter"] and seed == 4 and stage == 3:
                        prior, result = follow(p, fork, row["tick"])
                        timeline[fork, request] = result
                        if (fork, request) == (425, 4):
                            pressure = capacities(prior, fork + result["marker"] + 1)
        for seed in (0x80, 0x1000):
            _, row = contact(initial[425], 425, 4, seed=seed)
            table[stage, 425, seed, False, 4] = row
    for left in (False, True):
        for request in REQUESTS:
            _, row = contact(ready(image, right=not left), 0, request, left=left)
            controls[left, request] = row
    return table, timeline, pressure, controls


def instructions(image):
    yield "| Bus | File | A / index bits | Instruction | Check |"
    yield "| --- | --- | --- | --- | --- |"
    for bus, m, x, meaning in (
            (0x8193A8, 8, 8, "Start the pose-adjusted weapon request with D = $0BA8 and A = 0."),
            (0x8389AA, 8, 8, "Arm primary starts with +$30 = 2. It cannot claim the guard yet."),
            (0x83BA36, 8, 16, "Reject nonzero +$30 before reading the claim byte."),
            (0x83BA6C, 16, 16, "Compare the absolute horizontal difference, including the signed box offset."),
            (0x83BA7D, 16, 16, "Compare the vertical difference of origins. Equality fails both range checks."),
            (0x83BA82, 16, 16, "Claim the candidate at X before the draw. The low byte started at zero."),
            (0x83BAA3, 8, 8, "Carry clear after CMP #$04 leaves the claim in place."),
            (0x83B32A, 8, 8, "After the action, call weapon contact with D = $0E68."),
            (0x849E12, 16, 16, "The selected contact can be a different slot from the claimed one."),
            (0x83B32E, 8, 8, "V set takes reflection. V clear routes to Z and immunity checks."),
            (0x83B335, 8, 8, "Add two push steps on reflection. The following store leaves one guard tick."),
            (0x83B33E, 8, 8, "Carry after shifting +$37 tests bit zero. Bit seven alone is insufficient."),
            (0x83B343, 8, 8, "Test contact column 2, then 3, then 1."),
            (0x83B354, 8, 8, "Set action 6. STZ clears the substate."),
            (0x83B79C, 8, 8, "On the next visit replace the low guard bit with $80."),
            (0x83B7D5, 8, 8, "Return until +$0F is negative."),
            (0x83B7DB, 8, 8, "First hostile-slot request. Further iterations use 16-bit indices."),
            (0x83B7EB, 8, 16, "Populate the direction only on success."),
            (0x83B803, 8, 16, "Narrow the index registers on both exits to recovery.")):
        ins = asm.decode(image, bus, m, x)
        text = (ins.mnemonic + " " + ins.operand).strip()
        yield f"| `{asm.label(bus)}` | `{asm.offset(bus):06X}` | {m}/{x} | `{text}` | {meaning} |"


def render(image):
    table, timeline, pressure, controls = describe(image)
    source = f"https://github.com/sharivan/XSharp/blob/{ENGINE}/"
    lines = []
    for request, name in REQUESTS.items():
        row = table[3, 425, 4, False, request]
        tick, slot, column, _ = row["attempts"][0]
        marker = timeline.get((425, request), {}).get("marker", "—")
        lines.append(f"| {name} | `{request:02X}` | {tick} | `{slot:04X}/{column:02X}` | "
                     f"{row['tick']} | `{row['slot']:04X}/{row['column']:02X}` | "
                     f"{row['dx']},{row['dy']} | {marker} |")
    retry = []
    for seed in (4, 0x80, 0x1000, 3):
        row = table[3, 425, seed, False, 4]
        events = ", ".join(f"`{t}/{a:04X}/{roll}`" for t, a, _, roll in row["attempts"])
        result = "Counter" if row["counter"] else "Damage"
        retry.append(f"| `{seed:04X}` | {events} | {result} |")
    return f"""# B306 · Why a reflected Buster may never start Armadillo's counter

X1 USA 1.0, SHA-1 `{asm.REVISIONS['X1']}`. The ordinary pellet can
trigger a guard, reflect and push the boss **without starting a counter**.
All three charged requests start the radial response when guard bit 0
survives until contact. The roll's bit 7 by itself only reflects.
With the arm upgrade the slot that triggers guard can disappear before
the main wave reaches the boss.

## From the request to the shot

Use the [stage 03 and 0B fixtures](../native-armadillo-visits/README.md)
with the original events 118 and 7. Fork after visit 425 (waiting)
or 456 (volley). The camera and terrain come from the fixture. Put
a stationary player 80 pixels to the right at the boss's integer Y,
facing left, with equipment zero, box $A552 and quota 3. Keep the
existing no-body-contact control. Set $0BA6 to $0004. Start t0 with
a [Buster request](../native-code/x1/x1-buster-charge.md) in player
+$59. Do not insert a synthetic weapon, response row or contact flag.
Run the shot reset, firing helper on t0, ordinary weapon and trail
loops, then the first boss slot each time. Timing starts at the
request, excluding the button hold that creates it.

| Request | +$59 | First claim t | Claim slot/ID | Contact t | Contact slot/ID | Relative X,Y | Fan t |
| --- | --- | ---: | --- | ---: | --- | --- | ---: |
{chr(10).join(lines)}

Relative X,Y are the selected weapon origin minus the boss origin
at contact. Slot numbers and IDs are hexadecimal. The timings and
relative contact fields agree in both rooms and both actions. The
fan column follows the stage 03 boss through the actual marker for both
actions. In the separate centered wait control, putting X on the left
changes the pellet offset from {controls[False, 0]['dx']} to {controls[True, 0]['dx']}.
All three charged horizontal offsets reverse sign exactly.

## Four chances on one arm request

[The primary wave](../native-code/x1/x1-pool-f6a5-02.md) has +$30 = 2
on admission. Its optional muzzle $1D at $1268 can be claimed first.
The guard routine checks eight $40-byte records from $1228 to $13E8.
It requires activity, +$30 and +$2C both zero, horizontal magnitude
below 80 and vertical magnitude below 36. It claims one eligible
record before testing the low nibble. A failed roll spends that
candidate. Another eligible part can be claimed on a later visit.

| $0BA6 before t0 | Attempts, t / slot / low nibble | First contact at t13 |
| --- | --- | --- |
{chr(10).join(retry)}

On the $1000 path the fourth slot wins the guard decision at t8.
The first hit still selects the primary at $1228. With $0003 every
attempt fails and the ordinary hit leaves HP $9F (31 with the
pending flag). With the armor-loss byte +$33 set before the request
the wait and volley paths skip all claims and reach the same HP on
each of the four requests. This byte-only control omits the preceding
shock and armor-shedding sequence. In the rolling control forked
after visit 335, put X on the left and direct each shot right.
All four contacts reflect while +$37 = $80. None starts a counter.

## From the first overlap to the fan

The [reflection path](../native-code/x1/x1-armored-armadillo.md)
leaves +$3B = 1 and adds two to +$3C. When a charged shot selects
action 6, the next boss visit enters substate 2. The attack marker
arrives **109 visits after the first overlap** on the six measured
stage 03 paths. Neither secondary arm hit restarts it. The $12E8
wave at t17 and $12A8 wave at t20 each restore two push steps.
The resulting boss displacement by the fan is {timeline[425, 4]['displacement']}
pixels instead of {timeline[425, 2]['displacement']} for the first charge.
Check slot $1F1E only on a fresh hit store. Its previous value can
remain through unrelated visits.

For the wait arm path, fork just before the fan and supply zero
through eight free hostile slots at $1428 + $40 × index. Allocation
uses the lowest free slot. With three spaces, directions
{', '.join(map(str, pressure[3][2]))} are followed by a failed fourth request,
leaving +$3D = {pressure[3][1]}. Even a full pool enters substate 4 with
a recovery count of 30. See [the shot vectors](../native-code/x1/x1-shared-83b7b0.md)
for the first move after allocation.

## Instruction checks

Offsets are headerless. DBR is $86 in these controls. The caller
selects D for the player, projectile or boss. The complete action
and HP branches are in [the weapon path](../native-code/x1/x1-shared-83b3c7.md).

{chr(10).join(instructions(image))}

## What to inspect on the host

The [weapon mapper]({source}XSharp/Engine/Entities/Weapons/BusterWeapon.cs#L225-L230)
and [arm weapon]({source}XSharp/Engine/Entities/Weapons/X1ArmBusterWeapon.cs#L54)
supply 1, 3 and 2. [Classify]({source}XSharp.Bosses.X1/Armadillo.cs#L283-L291)
accepts all three. The [counter test]({source}XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs#L484-L496)
also requires active guard. At the first missed response log
[the chosen threat]({source}XSharp.Bosses.X1/Armadillo.cs#L249-L259)
and the actual colliding weapon separately. In particular, compare
the [muzzle]({source}XSharp/Engine/Entities/Weapons/X1ArmMuzzleWeapon.cs#L90-L97)
with the [main wave]({source}XSharp/Engine/Entities/Weapons/X1ArmBusterWeapon.cs#L135-L142)
at t0 and t6. The source filter checks positive damage. The
observations do not establish the live entity order or a failing
managed build.

The [tests](../../../tools/parity/test_x1_armadillo_guard.py) cover
{len(table)} room cases, {len(controls)} centered controls, {len(timeline)} counter paths
and {len(pressure)} capacities. No normal-play movie or complete scene is
claimed. X2 and X3 do not use this X1 actor. From the repository root
set `XSHARP_TEST_ROM_X1` to the private image. The optional host check
reads the pinned Git revision.

```sh
python -B tools/parity/native_x1_armadillo_guard.py --write --check-host
python -B tools/parity/test_x1_armadillo_guard.py -v
```
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--check-host", action="store_true")
    args = parser.parse_args()
    if args.check_host:
        check_host()
    document = render(asm.load_game("X1"))
    if args.write:
        PAGE.write_text(document, encoding="utf-8", newline="\n")
    require(PAGE.read_text(encoding="utf-8") == document, "Stale B306 review")
    print("Checked", PAGE.name)


if __name__ == "__main__":
    main()
