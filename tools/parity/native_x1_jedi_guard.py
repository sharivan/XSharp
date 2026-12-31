"""B353. Resolve incoming X1 weapons against the Jedi guard and the body in one scan."""
import argparse
from typing import NamedTuple

import annotated_routines as asm
import managed_x1_jedi_guard as managed
from native_x1_jedi_slash import fingerprint
from test_x1_bank83_weapons import visit as sweep
from test_x1_boss_victory import _queue_reset
from native_probe import M, X
from native_x1_factory_chute import address, check, fork, sites
from native_x1_jedi_volley import ROOT, P, guarded, step
import test_x1_sigma_handoff as sigma


DEST = asm.ROOT / "docs/parity/cloud-reviews/b353-jedi-guard.md"
W = sigma.W


class Weapon(NamedTuple):
    name: str
    passes: int
    offset: int
    width: int
    yshift: int
    height: int
    damage: int


WEAPONS = {
    0: Weapon("Pellet", 1, 16, 4, 0, 4, 1),
    1: Weapon("Semi-charged", 1, 16, 9, 5, 9, 1),
    2: Weapon("Arm Buster", 7, 16, 9, 0, 9, 1),
    3: Weapon("Full charge", 2, 16, 9, 0, 11, 1),
    4: Weapon("Hadouken", 2, 25, 10, -1, 12, 32),
    12: Weapon("Electric Spark", 2, 16, 10, 0, 10, 2),
    21: Weapon("Charged Electric Spark", 2, 16, 16, 0, 16, 3),
}


class Claim(NamedTuple):
    slot: int
    selector: int
    row: int
    pointer: int


class Claims(list):
    def __init__(self, p):
        super().__init__()
        self.p, self.claims, self.checks = p, [], []

    def append(self, pc):
        super().append(pc)
        p = self.p
        if pc == 0x849B43:
            self.checks.append((p.byte(ROOT+40), p.word(ROOT+32)))
        if pc == 0x849E12:
            check((p.m, p.ix, p.d) == (16, 16, ROOT), "Claim context")
            self.claims.append(Claim(p.x, p.byte(p.x+10), p.byte(ROOT+40), p.word(ROOT+32)))


def dispatch(p, slot):
    p.d = slot
    p.p |= M | X
    p.x &= 255
    p.y &= 255
    p.put(0xA3, 0)
    p.put(0x1F25, 0)
    p.run(0x80D439, limit=16000)


def launch(p, column, dx, face=-1, slot=W, dy=0):
    """Choose the synthetic launch anchor, then restore the standing target."""
    w = WEAPONS[column]
    x, y = p.word(ROOT+5) + dx, p.word(ROOT+8) + dy
    check(not p.word(slot), "Trial overlap in the player pool")
    for a, value in ((slot, 1), (slot+10, column), (P+17, 64 if face < 0 else 0), (0xBDD, 1)):
        p.put(a, value)
    p.put(P+5, x + w.offset*face, 2)
    p.put(P+8, y + 3, 2)
    for _ in range(w.passes):
        dispatch(p, slot)
    box = 0x860000 | p.word(slot+32)
    check((p.word(slot+5), p.word(slot+8), p.byte(slot+48), p.byte(box), p.byte(box+2)) ==
          (x, y, 0, 0, w.width), "Unexpected weapon launch")
    check((p.byte(box+1), p.byte(box+3)) == (w.yshift & 255, w.height), "Vertical extent")
    p.put(P+5, 168 + 40*face, 2)
    p.put(P+8, 176, 2)


class Outcome(NamedTuple):
    claims: tuple
    checks: tuple
    hp: int
    timer: int
    phase: int
    weapons: tuple


def resolve(p, u, used):
    p.trace = Claims(p)
    sigma._step(p, 1285 + u)
    used.update(p.executed.keys())
    slots = tuple((p.byte(s+1), p.byte(s+48)) for s in range(W, W+512, 64) if p.byte(s))
    return Outcome(tuple(p.trace.claims), tuple(p.trace.checks), p.byte(ROOT+39), p.byte(ROOT+53),
                   p.byte(ROOT+1), slots)


def geometry(saves, used):
    outcomes = {}
    for direction in (-1, 1):
        for column, weapon in WEAPONS.items():
            w = weapon.width
            for u, points in ((71, (-14-w, -13-w, 0, 7+w, 8+w, 19+w, 20+w)), (130, (0,))):
                for behind in points:
                    p = fork(saves[u-1])
                    launch(p, column, -direction*behind, direction)
                    out = resolve(p, u, used)
                    if u == 71 and -13-w <= behind <= 7+w:
                        check(out.claims == (Claim(W, column, 0, 0xD7A5),) and out.weapons[0] == (4, 1)
                              and out.hp == 32 and out.timer == 0, "Failed reflection")
                    elif u == 130 or 8+w <= behind <= 19+w:
                        check(out.claims == (Claim(W, column, 18, 0xD787),) and
                              out.hp == 160 - weapon.damage, "Body mismatch")
                    else:
                        check(not out.claims and out.hp == 32, "Unexpected edge hit")
                    outcomes[u, direction, column, behind] = out
    return outcomes


def vertical(start, used):
    rows = {}
    for column, weapon in WEAPONS.items():
        h = weapon.height
        for y in (-22-h, -21-h, -20-h, -19-h, 29+h, 30+h):
            p = fork(start)
            launch(p, column, 0, dy=y-weapon.yshift)
            out = resolve(p, 71, used)
            rows[column, y] = (tuple(c.row for c in out.claims), out.hp)
    return rows


def window(start, used):
    interventions = []
    p = fork(start)
    for u in range(70, 131):
        q = fork(p)
        launch(q, 0, 0)
        out = resolve(q, u, used)
        interventions.append((u, out.claims[0].row, out.hp, len(out.checks)))
        step(p, u)
    return interventions


def coexistence(start, used):
    rows = {}
    for setup in (((0, 0), (0, 0)), ((0, 0), (0, 12)), ((0, 12), (0, 0)),
                  ((0, 0), (21, 0)), ((21, 0), (0, 0)), ((0, 0), (4, 0)),
                  ((4, 0), (0, 0)), ((0, 0), (12, 0), (21, 0))):
        p = fork(start)
        for i, (column, dx) in enumerate(setup):
            launch(p, column, dx, slot=W+64*i)
        rows[setup] = resolve(p, 71, used)
    return rows


def turning(start, used):
    rows = {}
    for side in (-1, 1):
        for player in (167, 168, 169):
            p = fork(start)
            launch(p, 0, side * 24, side)
            p.put(0xBAD, player, 2)
            for u in range(71, 75):
                if u > 71:
                    dispatch(p, W)
                out = resolve(p, u, used)
                if out.claims:
                    rows[side, player] = u, p.word(W+5), p.byte(ROOT+17) & 64, out.claims[0].row, out.hp
                    break
    return rows


def cooldown(saves, used):
    p = fork(saves[129])
    launch(p, 0, 0)
    initial = resolve(p, 130, used)
    check((initial.timer, initial.hp) == (59, 159), "Expected a surviving hit")
    for a in range(W, W+64, 2):
        p.put(a, 0, 2)
    rows = []
    for u in range(131, 191):
        # Hold other groups fixed in the single-visit fork.
        q = fork(p)
        launch(q, 0, 0)
        out = resolve(q, u, used)
        rows.append((u, out.claims, out.hp, out.timer, out.weapons[0]))
        step(p, u)
    return rows


def player_hp(saves, used):
    rows = {}
    for u in (71, 130):
        for hp in (0, 1, 128, 129):
            p = fork(saves[u-1])
            p.put(0xBCF, hp)
            launch(p, 0, 0)
            rows[u, hp] = resolve(p, u, used)
    return rows


REQUESTS = {0: 0, 1: 2, 2: 4, 3: 8, 12: 0, 21: 4}


class Visit(NamedTuple):
    u: int
    claims: tuple
    hp: int
    x: int
    y: int
    routine: int
    gate: int
    checks: tuple


def admit(p, column, side, used, *, limit=False, charged_count=0):
    """Real request mapping with a controlled charge, quota, energy and free records."""
    spark = column in (12, 21)
    p.put(P+5, 168 + 40*side, 2)
    p.put(P+17, 64 if side < 0 else 0)
    p.put(P+51, 12 if spark else 0)
    p.put(P+53, 0)
    p.put(P+125, charged_count)
    p.put(P+103, asm.read(p.image, 0x86BABE if spark else 0x86BAB8, 1)[0])
    p.put(P+89, REQUESTS[column])
    p.put(0x1F91, 0xDC00, 2)
    p.put(0x1F0D, 0)
    for s in range(W, W+512, 64):
        check(not p.word(s), "Expected free weapon records")
        if limit and s != W:
            p.put(s, 1)
    sigma.select(p, P)
    p.a = 0
    p.run(0x8193A8, stop=sigma.FRONTIERS, limit=4500)
    used.update(p.executed.keys())
    check(p.pc == 0x81942A, "Weapon request boundary")
    if charged_count:
        check(not p.word(W) and p.word(0x1F91) == 0xDC00 and 0x8194B1 in p.trace, "Charged gate")
        return
    check((p.byte(W), p.byte(W+10), p.byte(P+53)) == (1, column, 1), "Unexpected weapon admission")
    check(p.word(0x1F91) == {12: 0xDB00, 21: 0xDA00}.get(column, 0xDC00), "Energy cost")
    if column == 2:
        check((0x819D54 in p.trace) != limit, "Expected separate muzzle allocation check")
        if not limit:
            check((p.byte(W+64), p.byte(W+74)) == (1, 29), "Missing muzzle")
    if limit:
        # Only the allocation saw the seven occupied records. Release before the first sweep.
        for s in range(W+64, W+512, 64):
            p.put(s, 0)


def flights(saves, used):
    runs = {}
    for column in (2, 21):
        admit(fork(saves[70]), column, -1, used, charged_count=1)
    for start in (71, 130):
        for side in (-1, 1):
            for column in REQUESTS:
                for limit in ((False, True) if column == 2 else (False,)):
                    p = fork(saves[start-1])
                    admit(p, column, side, used, limit=limit)
                    rows = []
                    for u in range(start, start+22):
                        _queue_reset(p, 1285+u)
                        sweep(p, sweep=True, stop=sigma.FRONTIERS)
                        used.update(p.executed.keys())
                        check(p.pc not in sigma.FRONTIERS, "Unexpected weapon frontier")
                        out = resolve(p, u, used)
                        if out.claims:
                            s = out.claims[0].slot
                            rows.append(Visit(u, out.claims, out.hp, p.word(s+5), p.word(s+8),
                                              p.byte(s+1), p.byte(s+48), out.checks))
                    runs[start, side, column, limit] = rows
    return runs


def tables(image):
    for pc, fields in ((0x86D7A5, (-3, 5, 10, 24)), (0x86D787, (6, 4, 13, 25))):
        check(asm.read(image, pc, 4) == bytes(v & 255 for v in fields), "Changed receiver")
    for row, pointer in ((0, 0x86EFB9), (5, 0x86EF9B), (18, 0x86F17B)):
        base = 0x86EF37
        check(base + int.from_bytes(asm.read(image, base+row*2, 2), "little") == pointer, "Response pointer")
        for column in (*WEAPONS, 29):
            damage = 1 if column == 29 else WEAPONS[column].damage
            expected = {0: 128, 5: 0, 18: damage}[row]
            check(asm.read(image, pointer+column, 1)[0] == expected, "Unexpected response byte")


class Study(NamedTuple):
    geometry: dict
    pairs: dict
    turning: dict
    cooldown: list
    hp: dict
    used: set
    vertical: dict
    window: list
    flights: dict


def describe(image):
    tables(image)
    used = set()
    saves = guarded(image, used)
    return Study(geometry(saves, used), coexistence(saves[70], used), turning(saves[70], used),
                 cooldown(saves, used), player_hp(saves, used), used, vertical(saves[70], used),
                 window(saves[69], used), flights(saves, used))


DIGEST = "13d5fb59f62a37e24429253dbdb0af98b943cb1533c18e55098c753808f74b46"


def host(build=None):
    damage = {
        0: (1, 1, 1), 1: (2, 1, 1), 2: (4, 4, 3), 3: (4, 1, 1),
        4: (32, 32, 32), 12: (6, 6, 6), 21: (3, 3, 3), 29: (1, 1, 1),
    }
    expected = [f"{state} {column} {base} {persistent} {receive}"
                for state in ("IDLE", "DEFENDING", "ATTACKING")
                for column, (base, persistent, receive) in damage.items()]
    check(fingerprint(expected) == DIGEST, "Revisit the compiled intake baseline")
    if build:
        actual = managed.commands(build)
        check(actual == expected and fingerprint(actual) == DIGEST, "Unexpected receiver results")
    return damage


SITES = (
    (0x8193C0, 8, 8, "D=$0BA8. Find a free weapon in the eight-slot pool."),
    (0x8194AD, 8, 16, "Higher requests require zero charged ownership."),
    (0x819D54, 8, 16, "Write the independent $1D muzzle selector on success."),
    (0x80D3F3, 8, 8, "Enter the player-weapon pass and widen A."),
    (0x88C6C8, 8, 8, "D=$0E68. Run action +$02 first, including its optional guard."),
    (0x88C900, 8, 8, "Count down +$33 before the guard. Zero goes to the decision."),
    (0x88C90C, 16, 8, "Install $D7A5 for this pass only."),
    (0x88C910, 8, 8, "Select row $00."),
    (0x88C912, 8, 8, "Probe incoming weapons with the forward rectangle."),
    (0x88C916, 8, 8, "V clear skips the reflection response. Either path returns to the body."),
    (0x88C6CB, 8, 8, "Default body row $12."),
    (0x88C6D1, 8, 8, "Substitute $05 when +$35 is nonzero."),
    (0x88C6DD, 16, 8, "Add the unsigned +$36 offset to the body base. Zero in the guard tests."),
    (0x88C6E9, 8, 8, "Z set for ($0BCF & $7F) = 0 bypasses only the body pass here."),
    (0x88C6EB, 8, 8, "Start the incoming scan again."),
    (0x849E12, 16, 16, "Save the matching slot in $1F1E. Log X here to retain both hits."),
    (0x849EE1, 8, 8, "Set V on the reflection path."),
    (0x849EF9, 8, 16, "ID $1D skips the ordinary reflected weapon gate increment."),
    (0x849EFB, 8, 16, "Advance the gate for the other tested reflections."),
    (0x849E8D, 8, 16, "ID $1D also skips this increment on a surviving hit."),
    (0x88C6EF, 8, 8, "Z set bypasses both hit reactions."),
    (0x88C6F1, 8, 8, "For nonzero results N clear selects survival and N set selects defeat."),
    (0x88C6F5, 8, 8, "Lethal result writes phase $0C."),
    (0x88C712, 8, 8, "Clear +$3D before the tail jump."),
    (0x88C71A, 8, 8, "A surviving hit loads +$35 with $3C."),
    (0x88C727, 8, 8, "The same visit already stores $3B."),
)


def admission_table(runs):
    rows = []
    for column, request in REQUESTS.items():
        for limit in ((False, True) if column == 2 else (False,)):
            name = WEAPONS[column].name + (" without muzzle" if limit else "")
            line = f"| {name} | `{request:02X}` |"
            for start in (71, 130):
                left, right = (runs[start, d, column, limit] for d in (-1, 1))
                check([(v.u, v.claims, v.hp, v.gate) for v in left] ==
                      [(v.u, v.claims, v.hp, v.gate) for v in right], "Mirrored claims")
                damage = next((v.u for v in left if (v.hp & 127) < 32), "—")
                delta = 32 - (left[-1].hp & 127)
                line += f" {left[0].u} | {damage} | {delta} |"
            rows.append(line)
    return "\n".join(rows)


def damage_table():
    rows = []
    for column, (base, persistent, receive) in host().items():
        if column == 29:
            name, native = "Arm muzzle", 1
        else:
            name, native = WEAPONS[column].name, WEAPONS[column].damage
        rows.append(f"| `{column:02X}` | {name} | {native} | {base} | {persistent} | {receive} |")
    return "\n".join(rows)


def render(image, study):
    for pc, m, ix, _ in SITES:
        flags = (M if m == 8 else 0) | (X if ix == 8 else 0)
        check((pc, flags) in study.used, f"Unobserved width at {pc:06X}")
    source = f"https://github.com/sharivan/XSharp/blob/{managed.slash.REVISION}/XSharp/Engine/Entities"
    charged = study.flights[71, -1, 21, False]
    muzzle = study.flights[71, -1, 2, False][0]
    reflected = sum(v.claims[0].row == 0 for v in charged)
    return f"""# X1 B353 · Jedi Sigma's two weapon scans

On the [linked stage 12 clock](b353-jedi-volley.md), **a guard can reflect a weapon
and Sigma can still lose HP on the same visit**. With X standing 40 pixels away,
the upgraded shot requests a separate muzzle. That muzzle hits both rectangles
at u{muzzle.u}. Without its allocation the three waves only reflect. A charged
Electric Spark reaches the body a different way, after {reflected} consecutive
reflection responses. Both results hold from the left and the right.

## From firing request to first damage

Start u1 on t1286. Branch at u71 or u130, retaining the stage terrain, actor
`$65` and preceding [slash](b353-jedi-slash.md). Sigma is at (168,175). Hold X
at (128,176) or (208,176), facing him. Run the [request mapper](../native-code/x1/x1-buster-charge.md)
at {address(0x8193A8)} with the listed +$59, a ready weapon and zero owners
after the earlier synthetic shots. Set +$33 to $00 for Buster or $0C for Spark.
The Spark energy word at $1F91 drops from $DC00 to $DB00 or $DA00. A separate
+$7D=1 control rejects both higher requests ($02 and $15 outputs) before allocation.

For each of {len(study.flights)} runs, execute the eight-slot player-weapon sweep before
the regular actors on 22 successive visits. The first claim can be a reflection.
The dash marks no damage within that interval. Each pair of directions agrees on
contact time, slot, row, HP and exclusion gate.

| Launch | +$59 | u71 first claim | First loss | HP lost | u130 first claim | First loss | HP lost |
|---|---:|---:|---:|---:|---:|---:|---:|
{admission_table(study.flights)}

* The $02 launch adds $1D in $1268. At u71 the scan logs $1268 twice. A
  reflection normally raises the shot's +$30 exclusion gate. $1D skips that
  increment, then also skips it on survival. It ends in routine $08 with +$30=0.
  At u72 and u73 the same record still matches both rectangles, with row $05
  on the body. At u78, u81 and u84 the $02 waves only match the guard.
  When the other seven slots are occupied during allocation alone, the second
  allocation fails. Releasing those slots before the first sweep preserves all
  three waves. They do zero damage here and one point total from a u130 launch.
* For $15, slot $1228 repeatedly returns to the active routine on the next sweep.
  Responses at u72…87 leave +$01=4 and +$30=1. The last such X positions are
  {charged[-2].x} from the left and {study.flights[71, 1, 21, False][-2].x} from the right.
  At u{charged[-1].u} the centers reach {charged[-1].x} and
  {study.flights[71, 1, 21, False][-1].x}, 24 pixels behind Sigma. Both rectangle
  checks still run. Only the body claims the weapon, for three points.
  Ordinary $0C starts a split after its u73 reflection. Two later records
  reflect at u81 and u82.
* The $1D and $15 cases argue against blanket immunity during guard. Preserve the
  two ordered scans, slot identity and each weapon's own contact gate. Logging
  only the last value of $1F1E loses the first claim.

## Isolating the rectangles

In {len(study.window)} independent center-pellet controls u70 and u130 use the body
alone. Only u71…129 reach the guard. The action decrements +$33 from 60 on its
first visit and exits on zero before probing. With player HP $00 or $80 a guard
still reflects but the body call is skipped. $01 and $81 allow both calls.

The row selector lives at +$28 and the bank $86 descriptor pointer at +$20.
Read each descriptor as signed X and Y offsets then unsigned half-width and
half-height. In the left-facing reference, the guard at {address(0x86D7A5)}
is (−3,+5,10,24). The body at {address(0x86D787)} is (+6,+4,13,25).
Mirror X with facing. Measure b in pixels behind Sigma, positive toward his back,
and y downward from his origin to the center of the weapon box. For weapon
half-extents w,h the inclusive ranges on this pose are

| Pass | b | y |
|---|---:|---:|
| Guard | −13−w … 7+w | −19−h … 29+h |
| Body | −7−w … 19+w | −21−h … 29+h |

The {len(study.geometry)} horizontal and {len(study.vertical)} vertical controls use
individual $00…04, $0C and $15 launches from {address(0x80D439)}. Hold launch
age fixed per weapon and restore X before the boss pass. At center height, a
single gated projectile reaches only the body at b=8+w through 19+w. At b=0,
two additional rows at y=−21−h and −20−h hit above the guard. Use the current
weapon descriptor for moving shots, as it can change after the selected age.

Six further forks move X to 167, 168 or 169 after setting up the projectile.
At equality Sigma faces right like the 169 case. The pellet from x144 then hits
the body at x148 on u72. With X at 167 it reflects at x152 on u73. The pellet
from x192 hits at x187 with X at 167 and reflects at x183 otherwise.

## Distinguish slot order from the damage timer

Eight synthetic coexistence controls place shots in adjacent slots. With a
center pellet first and a centered charged Spark second, the pellet reflects and
the Spark costs three HP. Swap slots and only the pellet's one point lands. If
the first pellet is 12 pixels behind and the second is centered, the guard takes
the second and the body can still take the first. With three centered weapons
($00,$0C,$15), the third ends untouched at +$01=2 and +$30=0. A second-slot
Hadouken gives raw HP $80 and phase $0C. The opposite order gives $9F and
phase $0A. These mixed slots are receiver tests only.

After a surviving pellet hit at u130, +$35 reads 59. Remove that spent projectile
and fork a fresh center pellet before each following visit. All u131…189 probes
claim row $05 and end the pellet in routine 8 with +$30=1. The low seven HP bits
stay 31. Even u189 uses row $05 before clearing +$35. At u190 row $12 returns
and HP drops to 30. Bit 7 is a transient status marker.

## Damage rows and the compiled receiver

Read the little-endian word at {address(0x86EF37)} plus twice the row number,
then add it to that base. In the eight columns below row $00 at {address(0x86EFB9)}
gives $80 for reflection. Row $05 at {address(0x86EF9B)} gives zero. Row $12
at {address(0x86F17B)} gives the exposed amounts.

| ID | Weapon | ROM exposed | Host base | Persistent lookup | Accepted callback |
|---|---|---:|---:|---:|---:|
{damage_table()}

The strict headless host creates each weapon anew in IDLE, DEFENDING and
ATTACKING. All 24 [Boss.OnTakeDamage]({source}/Enemies/Bosses/Boss.cs#L293)
calls accept the hit with the amounts shown, before health subtraction.
[OnDefending]({source}/Enemies/Bosses/Sigma/JediSigma.cs#L498) changes the
attack choice on timeout. This callback test sees no guard-dependent rejection.
For $02, the charged Buster fallback in Boss.cs gives 3 on intake while
[ResolvePersistentWeaponDamage]({source}/Enemies/Enemy.cs#L532) gives 4. The
ROM body takes 1. For $0C both compiled paths give 6 against 2 in the ROM.
Keep these amounts separate from the problem of which shot reaches the body.

The host fixture uses empty poses and a stubbed service channel. It disables
automatic touching and calls the receiver directly. It measures neither a live
weapon trajectory nor final managed HP. The ROM launch cases exercise mapping
and sweeps with supplied charge and position. They exclude player movement,
controller timing, graphics, audio, other scheduler passes and full-fight parity.
This is X1 USA only. No X2 or X3 equivalent is assumed.

## Executed instructions

Addresses are SNES bus and headerless LoROM offset. DB=$86. Widths give
accumulator and index bits at entry. X holds the slot address when logging a
claim. D remains the receiver on that path.

| Bus / offset | A / X,Y | Decoded instruction | Meaning here |
|---|---|---|---|
{sites(image, SITES)}

## Reproduction

The .NET 9 Release build is `{managed.slash.BUILD}` with {len(managed.SOURCES)}
portable PDB documents checked. Compare the relevant sources to
`{managed.slash.REVISION}`. Player.cs is only a fixture holder and the
unrelated X3 palette property in Boss.cs is excluded as in the slash study.
The 24 observations have SHA-256 `{DIGEST}`.

Set `XSHARP_TEST_ROM_X1` to the private project image and `XSHARP_TEST_JEDI_BUILD`
to the trusted test output with symbols. Run

```sh
python -B tools/parity/native_x1_jedi_guard.py --build "$XSHARP_TEST_JEDI_BUILD" --write
python -B tools/parity/test_x1_jedi_guard.py -v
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
    check(DEST.read_text(encoding="utf-8") == page, "Regenerate B353 Jedi guard with --write")


if __name__ == "__main__":
    main()
