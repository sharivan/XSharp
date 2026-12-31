"""B353. Launch Rolling Shield from both hands through Wolf Sigma's live weapon check."""
import argparse
from typing import NamedTuple

import annotated_routines as asm
import managed_x1_wolf_damage as host
from native_probe import M, X
from native_x1_factory_chute import address, check, fork, position, sites
import native_x1_jedi_conversion as conversion
from native_x1_jedi_conversion import P, ROOT, T, W
import native_x1_wolf_hand as hand
from native_x1_wolf_hand import LEFT, RIGHT
import native_x1_wolf_volleys as volleys
from test_x1_bank81_successors import player_probe
from test_x1_bank82_successors import select
from test_x1_boss_victory import _queue_reset


DEST = asm.ROOT / "docs/parity/cloud-reviews/b353-wolf-damage.md"
SOURCE_ID = "f175d2f3aeae656dc801d81347620ef46d933f0cbb6dac284cac944b1b44da7b"
PLATFORMS = {"right": (RIGHT, 198, 84, 0x8200, 18), "left": (LEFT, 57, 80, 0x8100, 15)}
PLAYER_EXIT, OWNER, FLOOR_DONE = 0x818167, 0x80D267, 0x80D285
MOVE_END = (PLAYER_EXIT, 0x81816B, *hand.BOUNDARIES)
SCAN_END = (FLOOR_DONE, *hand.BOUNDARIES)


class Trace(list):
    def __init__(self, p):
        super().__init__()
        self.p = p
        self.claims = []
        self.checks = []

    def append(self, pc):
        super().append(pc)
        p = self.p
        if pc == 0x849B43 and p.d == ROOT:
            self.checks.append((p.word(ROOT+32), p.byte(ROOT+40)))
        if pc == 0x849E12 and p.d == ROOT:
            check(p.m == p.ix == 16 and p.x == W, "Unexpected player slot or widths")
            self.claims.append((p.x, p.byte(p.x+10), position(p, p.x), p.word(ROOT+32), p.byte(ROOT+40)))


class Visit(NamedTuple):
    player: tuple
    action: int
    terrain: int
    support: int
    speed: tuple
    energy: int
    slot: tuple
    phase: int
    gate: int
    hp: int
    timer: int
    claims: tuple


def input_phase(p, u, raw, used):
    _queue_reset(p, T+u)
    select(p, 0)
    p.put(0xA7, raw, 2)
    p.run(0x80E559)
    used.update(p.executed)
    p.put(P+0x22, p.word(P+5), 2)
    p.put(P+0x24, p.word(P+8), 2)
    select(p, P)
    p.run(0x818136, stop=MOVE_END, limit=11000, hooks={0x8087A2: lambda c: None})
    check((p.pc, p.s, p.db) == (PLAYER_EXIT, 511, 0x86), f"Unexpected player endpoint at {u}")
    used.update(p.executed)
    select(p, 0)


def scan(p, used, *, begin=0x80D230, end=FLOOR_DONE):
    t = p.trace = Trace(p)
    p.run(begin, stop=(end, *SCAN_END), limit=48000, hooks={0x8087A2: lambda c: None})
    used.update(p.executed)
    t.p = None
    p.trace = []
    check((p.pc, p.s, p.db) == (end, 511, 0x86), "Unexpected weapon or actor exit")
    return t


def step(p, u, raw, used):
    input_phase(p, u, raw, used)
    t = scan(p, used)
    check(t.checks and t.checks[0][0] == 0xD79D and p.byte(P+39) == 16, "Missing receiver or injured player")
    point = position(p, W) if p.byte(W) else ()
    if point:
        check(p.byte(W+10) == 9, "Wrong weapon")
    speed = (hand.signed(p.word(P+26)), hand.signed(p.word(P+28)))
    return Visit(position(p, P), p.byte(P+2), p.byte(P+43), p.byte(P+44), speed, p.word(0x1F8B), point,
                 p.byte(W+1), p.byte(W+48), p.byte(ROOT+39), p.byte(ROOT+53), tuple(t.claims))


def settle(start, side, used):
    """Control only the starting player record, selected weapon, mapped buttons and ground state."""
    p, source = fork(start), player_probe(start.image)
    palm, x, y, _, _ = PLATFORMS[side]
    check(position(p, palm) == (x, y+28) and p.byte(ROOT+39) == 32, "Missing platform or health")
    for i in range(0x90):
        p.put(P+i, source.byte(P+i))
    for off, value in ((5, x), (8, y), (0x22, x), (0x24, y)):
        p.put(P+off, value, 2)
    facing = 64 if side == "left" else 0
    quota = asm.read(p.image, 0x86BABB, 1)[0]
    for off, value in ((0, 1), (0x2B, 4), (0x69, facing), (0x11, facing), (0x2F, 0), (0x33, 6), (0x67, quota)):
        p.put(P+off, value)
    for i, mask in enumerate(asm.read(p.image, 0x86EE20, 6)):
        p.put(0x7EFFC0+i, mask)
    for a in (0x1F0C, 0x1F0D, 0x1F19, 0xA0):
        p.put(a, 0)
    p.put(0xD3, 4)
    p.put(0x1F8B, 0xDC00, 2)
    p.put(0xA7, 0, 2)
    for u in (1197, 1198):
        row = step(p, u, 0, used)
        check((row.player, row.action, row.terrain, row.support, p.byte(palm+44))
              == ((x, y), 0, 0, 4, 1), "Hand did not supply standing support")
    return p


def jump(start, fire, used, *, pad, count, energy=0xDC00, follow=False):
    p = fork(start)
    p.put(0x1F8B, energy, 2)
    rows = []
    for j in range(count):
        check(p.byte(P+2) != 8, "Window extended beyond entry to fall")
        rows.append(step(p, 1199+j, pad | (0x4000 if fire == j else 0), used))
    late = None
    if follow and not any(r.claims for r in rows):
        # X remains at first fall entry. Only the remaining weapon and actor passes are admitted.
        for j in range(count, 30):
            check(p.byte(W), "Expected an unresolved shot through the observation cutoff")
            select(p, 0)
            _queue_reset(p, T+1199+j)
            t = scan(p, used, end=0x80D274)
            if t.claims:
                check(p.byte(ROOT+39) == 158, "Unexpected late damage")
                late = j, position(p, W)
                break
    return tuple(rows), late


def before_hit(start, used):
    """Repeat the right-hand j8 launch. Split the j15 sweep immediately before the regular boss walker."""
    p = fork(start)
    for j in range(15):
        step(p, 1199+j, 0x8200 | (0x4000 if j == 8 else 0), used)
    input_phase(p, 1214, 0x8200, used)
    scan(p, used, end=OWNER)
    check((p.byte(ROOT+39), p.byte(ROOT+53), position(p, ROOT), position(p, W),
           p.word(W+32), p.byte(W+48)) == (32, 0, (128, 62), (153, 42), 0xBF02, 0),
          "The original Rolling Shield failed to reach the claim boundary")
    return p


class Outcome(NamedTuple):
    claim: int
    hp: int
    hold: int
    phase: int
    action: int
    shot: int
    gate: int
    hands: tuple
    locks: tuple


def attempt(start, used, changes=()):
    p = fork(start)
    for addr, value in changes:
        p.put(addr, value, 2 if addr in (W+5, W+8) else 1)
    t = scan(p, used, begin=OWNER)
    locks = tuple(p.byte(a) for a in (0x1F3F, 0x1F40, 0x1F41, 0x1F42, 0x1F43, P+48, 0x1F0C))
    return Outcome(len(t.claims), p.byte(ROOT+39), p.byte(ROOT+53), p.byte(ROOT+1), p.byte(ROOT+2),
                   p.byte(W+1), p.byte(W+48), (p.byte(RIGHT+1), p.byte(LEFT+1)), locks)


def receiver(start, used):
    hp = {h: attempt(start, used, ((ROOT+39, h),)) for h in range(256)}
    columns = {c: attempt(start, used, ((W+10, c),)) for c in (0, 1, 2, 3, 4, 6, 9, 18)}
    gates = {key: attempt(start, used, (key,)) for key in ((ROOT+14, 0), (W+48, 1), (W+48, 2), (ROOT+53, 1))}
    points = {(i, 0) for i in range(-30, 31)} | {(0, i) for i in range(-29, 30)}
    points.update((x, y) for x in (-28, -27, 27, 28) for y in (-27, -26, 26, 27))
    boxes = {(x, y): attempt(start, used, ((W+5, x+128), (W+8, y+39))) for x, y in sorted(points)}
    return hp, columns, gates, boxes


class Retry(NamedTuple):
    hp: int
    hold: int
    row: int
    shot: int
    claim: bool
    flash: bool


def offer(p, start, u, used):
    for i in range(64):
        p.put(W+i, start.byte(W+i))
    select(p, 0)
    _queue_reset(p, T+u)
    return scan(p, used, begin=0x80D500, end=0x80D50F)


def retry(start, used):
    """Give one fresh identical projectile to the owner each visit. No claim about weapon cadence."""
    p = fork(start)
    rows = []
    for age in range(901):
        t = offer(p, start, 1214+age, used)
        rows.append(Retry(p.byte(ROOT+39), p.byte(ROOT+53), p.byte(ROOT+40), p.byte(W+1),
                          bool(t.claims), 0x88CC26 in t))
    check(tuple(p.byte(a) for a in (ROOT+1, ROOT+2, ROOT+39, 0x1F3F)) == (18, 0, 128, 128),
          "The sixteenth damage did not start defeat")
    return rows


def activation(before_release, start, used):
    p = fork(before_release)
    rows = {}
    for u in range(1180, 1198):
        q = fork(p)
        t = offer(q, start, u, used)
        rows[u] = (q.byte(ROOT+1), q.byte(ROOT+2), q.byte(ROOT+39), q.byte(ROOT+53), bool(t.claims))
        if u < 1197:
            conversion.scan(p, u, used)
    return rows


class Study(NamedTuple):
    flights: dict
    delayed: dict
    controls: dict
    hp: dict
    columns: dict
    gates: dict
    boxes: dict
    retries: list
    opening: dict


def measure(study, used):
    first = volleys.selected(study.saves[1192], 1, used)
    starts = {side: settle(first, side, used) for side in PLATFORMS}
    flights, delayed = {}, {}
    for side, (_, _, _, pad, count) in PLATFORMS.items():
        for j in range(count):
            flights[side, j], delayed[side, j] = jump(starts[side], j, used, pad=pad, count=count, follow=True)
    controls = {}
    for name, fire, pad, energy in (("Idle", 8, 0, 0xDC00), ("No shot", -1, 0x8200, 0xDC00),
                                    ("Empty", 8, 0x8200, 0xC000), ("Last unit", 8, 0x8200, 0xC100)):
        controls[name], _ = jump(starts["right"], fire, used, pad=pad, count=16, energy=energy)
    start = before_hit(starts["right"], used)
    return Study(flights, delayed, controls, *receiver(start, used), retry(start, used),
                 activation(study.saves[1179], start, used))


def describe(image):
    used = set()
    study = measure(conversion.describe(image), used)
    verify(used)
    return study


SITES = (
    (0x88CB8E, 8, 8, "D=$0E68. The refill handler writes phase $10 on u1180."),
    (0x88CBAA, 8, 8, "Clear the damage timer during admission."),
    (0x88CBAE, 8, 8, "Enable the hands before returning from the transition visit."),
    (0x80E55B, 16, 8, "D=0. Save the previous input word before mapping the supplied pad."),
    (0x81813E, 8, 8, "D=$0BA8. Combine prior terrain and actor support."),
    (0x818162, 8, 8, "Dispatch X through the routine offset from +$01."),
    (0x8194DC, 16, 16, "No energy with Z set. Return before claiming a slot."),
    (0x8194ED, 16, 16, "Commit the debit to the weapon gauge, X=$0006 here."),
    (0x819526, 8, 16, "The ordinary selector is half the equipment offset plus six."),
    (0x81952C, 8, 16, "Store selector nine in the player weapon at Y=$1228."),
    (0x80D23D, 8, 8, "Walk player weapons before regular actors."),
    (0x839387, 8, 8, "D=$1228. Tick Rolling Shield startup before opening the contact gate."),
    (0x80D271, 8, 8, "Enter the regular walker. The Wolf owner precedes both hands."),
    (0x88CBCA, 8, 8, "D=$0E68. Clear the boss gate for this active dispatch."),
    (0x88CBCE, 8, 8, "Execute the active attack before choosing a weapon response."),
    (0x88CBD6, 16, 8, "Write descriptor $D79D for the weapon receiver."),
    (0x88CBDC, 8, 8, "Read the remaining cooldown into X before decrementing."),
    (0x88CBE0, 8, 8, "Only while X is nonzero, substitute row zero for $13."),
    (0x88CBE4, 8, 8, "Test the player weapon pool with the selected row."),
    (0x849B47, 8, 16, "Mask health to seven bits. Z set skips the scan after writeback."),
    (0x849B53, 8, 16, "Zero display latch at +$0E skips the scan."),
    (0x849B62, 8, 16, "A nonzero weapon gate at +$30 skips this slot."),
    (0x849C52, 8, 16, "Add the two horizontal extents."),
    (0x849C5D, 8, 16, "Add the two vertical extents."),
    (0x849CBA, 16, 16, "C clear rejects excessive X separation before testing Y."),
    (0x849B68, 8, 16, "Both axes must return C set to claim."),
    (0x849E12, 16, 16, "Save the accepted weapon record address from X."),
    (0x849E25, 16, 16, "Read the relative damage-row offset at twice the receiver ID."),
    (0x849E29, 16, 16, "Add the zero-extended weapon column."),
    (0x849E40, 8, 16, "Read response through DB=$86. Negative selects the reflection path here."),
    (0x849E6E, 8, 16, "Subtract two for the exposed Rolling Shield hit."),
    (0x849E71, 8, 16, "N set handles overkill."),
    (0x849E73, 8, 16, "Z set handles exact exhaustion."),
    (0x849E94, 8, 16, "Clamp the lethal result to zero before setting bit seven."),
    (0x849E9D, 8, 16, "Write phase six to the lethal projectile."),
    (0x849EA2, 8, 16, "Set the HP flag for the accepted damage result."),
    (0x88CBE8, 8, 8, "Z set skips damage handling."),
    (0x88CBEA, 8, 8, "N clear on nonzero result selects the nonlethal timer."),
    (0x88CBEE, 8, 8, "Lethal result enters phase $12 and clears the action fields."),
    (0x88CBF6, 8, 8, "Set $1F3F to $80, then clear all four command bytes."),
    (0x88CC05, 8, 8, "Increment X's local hold and then the global input lock."),
    (0x88CC11, 8, 8, "Write 60 to +$35 after a nonlethal hit."),
    (0x88CC1E, 8, 8, "Decrement on this same visit. The first observed value is 59."),
    (0x88CC26, 8, 8, "Clear bits $0E of +$11 when the decremented value is divisible by four."),
    (0x88CC2D, 16, 8, "Restore $D793, the separate player-contact descriptor."),
    (0x80D27E, 8, 8, "Run the late player floor check after the actor scan."),
)


def verify(used):
    for pc, m, ix, _ in SITES:
        flags = (M if m == 8 else 0) | (X if ix == 8 else 0)
        check((pc, flags) in used, f"Missing executed width {m}/{ix} at {pc:06X}")


def pointer(image, row):
    return 0x86EF37 + int.from_bytes(asm.read(image, 0x86EF37+2*row, 2), "little")


def responses(image, results):
    lines = []
    for c, r in results.items():
        cell = pointer(image, 19)+c
        value = asm.read(image, cell, 1)[0]
        lines.append(f"| {c} | {address(cell)} | {value:02X} | {32-(r.hp & 127)} | {r.shot} | {r.hold} |")
    return "\n".join(lines)


def launches(flights, delayed):
    lines = []
    for (side, j), rows in flights.items():
        shot = rows[j]
        contact = next((i for i, row in enumerate(rows) if row.claims), None)
        point = "—" if contact is None else ",".join(map(str, rows[contact].slot))
        claim = "—" if contact is None else str(contact)
        later = delayed[side, j]
        extra = f"{later[0]} at {later[1][0]},{later[1][1]}" if later else "—"
        lines.append(f"| {side} | {j} | {shot.player[0]},{shot.player[1]} | {shot.slot[0]},{shot.slot[1]} | "
                     f"{claim} | {point} | {rows[-1].hp & 127} | {extra} |")
    return "\n".join(lines)


def timing(rows):
    lines = []
    for j in (0, 1, 7, 8, 12, 13, 14, 15, 16, 17):
        row = rows[j]
        point = ",".join(map(str, row.slot)) if row.slot else "—"
        gate = str(row.gate) if row.slot else "—"
        lines.append(f"| {j} | {row.action:02X} | {row.player[0]},{row.player[1]} | "
                     f"{row.speed[0]},{row.speed[1]} | {row.terrain:02X}/{row.support:02X} | {point} | "
                     f"{gate} | {row.hp:02X} | {row.timer} |")
    return "\n".join(lines)


def interval(rows):
    return "\n".join(f"| {i} | {r.row:02X} | {r.hp:02X} | {r.hp & 127} | {r.hold} | {r.shot} |"
                     for i, r in enumerate(rows) if i in (0, 1, 58, 59, 60, 61, 120, 840, 899, 900))


def comparison(columns):
    return "\n".join(f"| {c} | {32-(columns[c].hp & 127)} | {a} | {b} | {d} | {32-d} |"
                     for c, (a, b, d) in host.PROFILES.items())


def render(image, study):
    tree = f"https://github.com/sharivan/XSharp/blob/{host.REVISION}"
    entities = tree + "/XSharp/Engine/Entities"
    boss = entities + "/Enemies/Bosses/Boss.cs"
    direct = sum(any(r.claims for r in path) for path in study.flights.values())
    extra = sum(v is not None for v in study.delayed.values())
    return f"""# B353 · Rolling Shield from either palm to Wolf Sigma

Jump toward the head and fire the ordinary Rolling Shield on the fourth
or later visit. In this setup, **{direct} of {len(study.flights)} launch dates
hit by fall entry** and {extra} more resolve later with X held still.
The first contact takes **2 HP**. Identical new contacts can damage the
owner every **60 owner visits**. The isolated compiled boss takes **8 HP**
and admits a second hit after **68** timer calls.

## Scope and clock

This follows [R206]({tree}/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r206-x1-final-encounter-b353)
on X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. Inherit
the controlled defeat and worker acknowledgement from
[Jedi conversion](b353-jedi-conversion.md), then select the
[right-hand branch](b353-wolf-hand.md) by withholding $1F43 on u1193
only. At u1196 the $65 owner at $0E68 has 32 HP and action 2.
[Other attacks](b353-wolf-volleys.md) use the same active receiver.

Replace the earlier placeholder player with a standing 16 HP player at
$0BA8 facing inward. Set the ground bit, points and previous points
once, restore the normal button map from {address(0x86EE20)}, enable late
terrain, clear player holds and select equipment offset six with quota
one from {address(0x86BABB)} and gauge $1F8B=$DC00. On two neutral
visits u1197–1198, X's terrain byte +$2B clears, +$2C becomes four
and the relevant palm's +$2C becomes one. Both positions stay supported.
The right starting point (198,84) matches the carried rider's endpoint
in the hand study. The left point (57,80) uses the other hand at (57,108).
Access from the floor to these starting positions remains open.

j0 = u1199. Hold jump with left ($8200) from $0EA8 or right ($8100)
from $0EE8. Add $4000 once at the indicated j. Each visit refreshes the
queue clock, maps input at {address(0x80E559)}, copies prior position,
runs {address(0x818136)} up to {address(PLAYER_EXIT)}, then runs
{address(0x80D230)} up to {address(FLOOR_DONE)} for both weapon pools,
the owner, hands and late terrain. No position edits during these jumps.
The remaining player wrapper, camera, system work and rendering are
outside the probe. The calls use a no-op hook at {address(0x8087A2)}.
These are bounded CPU visits, without a full game scheduler.

## One right launch, j8

Speeds use signed units of 1/256 pixel. Positive stored Y points upward.
The initial 1363 decreases by 64 each ascent step. The ordinary weapon
takes $1F8B from $DC00 to $DB00. Record $1228, selector nine, keeps
its inhibit byte at two for five visits. The first clear visit still
shows (161,42). The following step to (157,42) misses. The next step to
(153,42) connects. The slot releases on j16 as the ceiling bit appears.

| j | X action hex | X,Y | stored X,Y speeds | terrain / support hex | shot X,Y | shot +30 | Wolf HP hex | Wolf +35 |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|
{timing(study.flights["right", 8])}

Standing still with the same fire edge gives (174,81) at j15 and 32 HP.
Jumping without firing leaves $DC00 and no slot. Starting at $C000
also leaves no slot. Starting at $C100 gives the hit and ends at $C000.

## Launch window from each hand

The standing launch on j0 gives offsets (±16,−3). In the air at j8
they are (±25,−8). The first action eight ends the player pass on j17
from the right or j14 from the left. HP below is the low seven bits
then. For unresolved shots, the last column continues only weapon and
actor passes up to {address(0x80D274)}, keeping X fixed until a hit
or j29. Early requests j0–2 miss through that cutoff on both sides.
A right j3 request reaches the exact lower edge at (152,65).

| hand | fire j | X's origin | shot origin | hit j through fall entry | contact X,Y | HP | later hit at fixed player |
|---|---:|---:|---:|---:|---:|---:|---:|
{launches(study.flights, study.delayed)}

## Receiver and response

In a separate admission test, offer the same ready projectile once to
each independent owner visit, retaining the conversion's original
placeholder player. u1180 writes $10 and raw HP $A0 without a claim.
**u1181** is the first successful claim. Each offer through u1197 also
succeeds, including the attack selected on u1196. This is an eligibility
bound. It does not establish when X can issue a shot after the lock.

Split the actual right j8 replay at {address(OWNER)} on j15 after
weapon movement. The active owner uses D=$0E68, DB=$86. Body (128,62)
with {address(0x86D79D)} (0,−23,10,9) puts the weapon target at
(128,39). The Rolling Shield uses {address(0x86BF02)} (0,0,17,17).
For {len(study.boxes)} axis and corner probes, varying only the two
integer weapon coordinates, {sum(r.claim for r in study.boxes.values())}
are claimed. Both distances must fit the inclusive limits **27 by 26**,
including all four corners. The player contact path separately restores
{address(0x86D793)} (0,−12,23,22). Zero owner +$0E and either one or
two in projectile +$30 prevent a claim. Owner +$35=1 still claims
the slot, choosing reflection with no HP debit.

The pointer at {address(0x86EF37+2*19)} selects row $13 at
{address(pointer(image, 19))} relative to {address(0x86EF37)}.
Cooldown selects row zero at {address(pointer(image, 0))}, whose
column nine reads $80. In the following comparison only $1228+$0A
changes. Only nine represents the physical launch above. See the
[handoff tests](../../../tools/parity/test_x1_sigma_handoff.py)
for other weapon controls.

| column decimal | response bus / ROM | byte hex | HP debit | projectile phase | cooldown |
|---:|---|---:|---:|---:|---:|
{responses(image, study.columns)}

## HP arithmetic and lockout

Vary $0E68+$27 through all {len(study.hp)} byte values at that same split.
The high bit is removed before eligibility. Low HP zero skips the
claim. One and two both give raw $80, projectile phase six, boss
phase $12 with action zero and both hands in $0A by the end of the
actor pass. $1F3F becomes $80 and $1F40–43 clear. Both X's +$30 and
$1F0C increment from zero to one. Three through 127 yield bit seven
set over the remaining HP after subtracting two. Values above the
observed refill of 32 test arithmetic only.

For a cooldown stress test restore only the identical 64-byte weapon
record on each of {len(study.retries)} consecutive passes from
{address(0x80D500)} to {address(0x80D50F)}. Skip player and hands.
Every offer connects. The first damaging visit sets 60 and immediately
decrements to 59. Age 59 uses row zero then reaches zero. Age 60
takes two again. The sixteenth accepted hit enters defeat at age 900.
This is a lower bound with continuous fresh supply. Actual firing
rate, hand avoidance and the rest of defeat remain separate questions.

| age | selected row hex | HP byte hex | low HP | remaining | projectile phase |
|---:|---:|---:|---:|---:|---:|
{interval(study.retries)}

## Compiled XSharp comparison

At [`{host.REVISION[:9]}`]({tree}/{host.BOSS}) create an isolated live
WolfSigma with 32 HP and strict X1 buster profile. Read the persistent
damage query and call `Hurt` on each live weapon with its own base
damage. These controls bypass stage creation and geometric collision.
The [conversion study](b353-jedi-conversion.md) already found the
earlier host transition gap. The results measure the class that would
receive the hit if spawned. The portable PDB check covers
{len(host.SOURCES)} documents in this historical build.

| column | native debit | host base | persistent query | host debit | host HP |
|---:|---:|---:|---:|---:|---:|
{comparison(study.columns)}

Nine and 18 are ordinary and charged
[Rolling Shield]({entities}/Weapons/X1RollingShieldWeapon.cs#L27).
Two is an arm buster routed through the
[legacy fallback]({boss}#L313). Zero is a reflected pellet.
For each damaging weapon, call
[AdvanceInvincibility]({entities}/Sprite.cs#L2196) once per step.
New shots at 1, 59, 60, 61 and 67 cannot reduce HP. At 68 another
debit succeeds and at 69 a fresh shot again fails. This matches the
[default boss duration]({boss}#L121). The comparison sets acceptance
targets for damage and timer order. It does not measure a full host
frame or imply the same receiver in X2 or X3.

## Selected executed instructions

| bus / ROM | A / X,Y bits | decoded instruction | observed role |
|---|---:|---|---|
{sites(image, SITES)}

## Reproduction

```sh
python -B tools/parity/native_x1_wolf_damage.py --write
python -B tools/parity/test_x1_wolf_damage.py -v
```

Set `XSHARP_TEST_ROM_X1` to the approved private image and keep the
historical Git object available. Omit `--write` to check the page.
For the compiled test set `XSHARP_TEST_WOLF_DAMAGE_BUILD` to the
trusted .NET 9 XSharp.Tests output directory with portable symbols.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    check(host.fingerprint() == SOURCE_ID, "Unexpected host sources")
    image = asm.load_game("X1")
    page = render(image, describe(image))
    if args.write:
        DEST.write_text(page, encoding="utf-8", newline="\n")
    check(DEST.read_text(encoding="utf-8") == page, "Regenerate the Wolf Sigma damage page with --write")


if __name__ == "__main__":
    main()
