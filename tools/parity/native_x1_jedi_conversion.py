"""B353. Follow Jedi Sigma's defeat into the Wolf controller and compare compiled exit events."""
import argparse
from typing import NamedTuple

import annotated_routines as asm
import managed_x1_jedi_conversion as managed
from native_probe import M, X
from native_x1_factory_chute import address, check, fork, sites
from native_x1_jedi_guard import P, ROOT, W
from native_x1_jedi_slash import fingerprint
from native_x1_jedi_volley import guarded, step
from test_x1_boss_victory import _queue_reset
import test_x1_sigma_handoff as sigma


DEST = asm.ROOT / "docs/parity/cloud-reviews/b353-jedi-conversion.md"
T = 1285
EFFECTS = tuple(sigma.SMALL[i] for i in (0, 2, 3))
DIGEST = "a4f2b030d3d93a2eb557838c74e50ad15c303290a172ebdc9025d0912dfb5feb"


def host(build=None):
    expected = []
    for mode in ("direct", "sandbox", "campaign"):
        for hp in (16, 0):
            for d in range(605):
                count = min(max(0, d-60), 543)
                event = int(d >= 603)
                state = "Request" if event and hp else "None"
                recorded = d >= 603 and mode != "direct"
                expected.append(f"{mode} {hp} {d} DYING {d < 61} {61 <= d <= 602} {count} "
                                f"{event} {state} {recorded} False")
    check(fingerprint(expected) == DIGEST, "Review recorded host observations")
    if build:
        actual = managed.commands(build)
        check(actual == expected and fingerprint(actual) == DIGEST, "Unexpected compiled exit behavior")
    return expected


class Draws(list):
    def __init__(self, p):
        super().__init__()
        self.p = p
        self.draws = []

    def append(self, pc):
        super().append(pc)
        if pc == 0x849086:
            self.draws.append((self.p.d, self.p.word(0xBA6)))


def allocate(p, side, used):
    """Supply the projectile request at the allocation call for player action $42."""
    p.put(P+5, 168 + 40*side, 2)
    p.put(P+17, 64 if side < 0 else 0)
    p.put(P+53, 0)
    p.put(P+125, 0)
    sigma.select(p, P)
    p.run(0x81A10A, stop=sigma.FRONTIERS)
    check((p.pc, p.byte(W), p.byte(W+10), p.byte(P+53)) == (0x81A11C, 1, 4, 1), "No weapon slot")
    used.update(p.executed.keys())


def weapon_pass(p, u, used):
    _queue_reset(p, T+u)
    sigma.select(p, 0)
    p.run(0x80D230, stop=(0x80D240, *sigma.FRONTIERS), limit=16000)
    check(p.pc == 0x80D240 and p.s == 511, "Weapon pass")
    used.update(p.executed.keys())
    return 0x80D410 in p.trace


def scan(p, u, used, end=sigma.STOP):
    restricted = weapon_pass(p, u, used) if p.byte(W) else False
    p.trace = Draws(p) if u >= 1180 else []
    sigma._step(p, T+u, end=end)
    used.update(p.executed.keys())
    return restricted


def record(p):
    return tuple(p.byte(ROOT+i) for i in (1, 2, 3, 39, 51, 61))


class Launch(NamedTuple):
    initial: tuple
    weapon: tuple
    boss: tuple
    scans: int
    reflect: bool


def launches(saves, used):
    p = fork(saves[71])
    rows = {}
    for u in range(72, 131):
        if u >= 128:
            for side in (-1, 1):
                q = fork(p)
                allocate(q, side, used)
                scan(q, u, used)
                first = q.byte(W+1), q.byte(W+48), q.byte(ROOT+39), q.word(W+5)
                scan(q, u+1, used)
                rows[u, side] = Launch(first, (q.byte(W+1), q.byte(W+48), q.word(W+5)), record(q),
                                       q.trace.count(0x849B43), 0x849EE1 in q.trace)
        step(p, u)
    return rows


class Visit(NamedTuple):
    boss: tuple
    timer: int
    count: int
    events: int
    enabled: int
    request: int
    hands: tuple
    effects: tuple
    seed: int
    task: int
    draws: tuple
    refill: bool
    release: bool


def visit(p):
    return Visit(record(p), p.byte(0x7FE000), p.byte(0x7FE001), p.byte(0x1F08), p.byte(0x1F43),
                 p.word(0x1F40), tuple(p.byte(h+1) for h in sigma.HANDS),
                 tuple(p.byte(s+1) if p.byte(s) else 0 for s in EFFECTS), p.word(0xBA6), p.word(0x40),
                 tuple(getattr(p.trace, "draws", ())), 0x88CB75 in p.trace, 0x849FFE in p.trace)


class Study(NamedTuple):
    launches: dict
    visits: dict
    weapon: dict
    writes: list
    frontier: tuple
    used: set
    saves: dict
    controls: dict
    parity: tuple
    terminal: dict


def terminal_hp(start, used):
    """Independent final-dispatch controls for the stage gate, with all other state held fixed."""
    cases = {}
    for hp in (0, 16, 128, 144):
        p = fork(start)
        p.put(P+39, hp)
        scan(p, 635, used)
        check(0x84AA43 in p.trace and 0x84AA18 not in p.trace, "Unexpected player exit path")
        cases[hp] = (p.byte(ROOT+1), p.byte(0x1F10), p.byte(0x1F23), 0x849FFE in p.trace)
    return cases


def one_hand_clock(start, used):
    """Separate a skipped choice from a change in the number of active hand records."""
    controls = {}
    for hold in (0, 1, 2):
        p = fork(start)
        for u in range(1193, 1197):
            if u == 1193 and hold:
                p.put(0x1F43, 0)
            if u == 1193 + hold and hold:
                p.put(0x1F43, 1)
            scan(p, u, used)
            controls[hold, u] = visit(p)
    return controls


def refill_parity(start, used):
    rows = []
    for bias in (0, 1):
        p = fork(start)
        for u in (1088, 1089):
            # Change only the low clock used during this two-visit fork.
            scan(p, u+bias, used)
            rows.append((bias, u, p.byte(0xB9C), p.byte(ROOT+39), 0x88CB75 in p.trace))
    return tuple(rows)


def describe(image):
    used = set()
    saves = guarded(image, used)
    arms = launches(saves, used)
    p = fork(saves[129])
    allocate(p, -1, used)
    visits, weapon, checkpoints = {}, {}, {}
    for u in range(130, 1197):
        if u == 192:
            live = fork(p)
            scan(live, u, used, 0x849FBF)
            frontier = (live.pc, live.byte(P+39), live.word(W+5), live.byte(0x1F13), live.byte(0x1F15))
            check(0x84A758 in live.trace, "Unexpected live-player boundary")
            # Use an independent zero-low-HP case for the common defeat clock.
            p.put(P+39, 128)
            sigma._reserve(p, [s for s in sigma.SMALL if not p.word(s)])
        if u == 508:
            # Supply the worker acknowledgement only. Keep the two live messages.
            check(all(p.word(s) == 0x100 for s in EFFECTS), "Expected three reserved headers")
            p.put(0x40, 0, 2)
            sigma._zero_word_slots(p, EFFECTS)
        restricted = scan(p, u, used)
        check(p.byte(0x1F23) == 0 and p.byte(ROOT+10) == 0x65, "Unexpected player exit or owner change")
        check((0x80D51D in p.trace) == (133 <= u <= 192), "Unexpected regular pass mode")
        if u == 1196:
            check(p.trace.index(0x88CC88) < p.trace.index(0x88D0A7) and p.byte(0x1F42) == 29,
                  "Unexpected owner and effect order")
        if u == 505:
            writes = [(a & 65535, v) for a, v in p.writes if 0x40 <= (a & 65535) < 0x44]
            check(0x80B09C in p.trace and p.word(0x42) == 0xB0A7, "Missing task registration")
        if u <= 226:
            weapon[u] = (restricted, p.byte(W), p.byte(W+1), p.word(W+5), p.byte(P+53))
        if u in (131, 191, 504, 507, 508, 634, 635, 1087, 1179, 1192, 1195, 1196):
            checkpoints[u] = fork(p)
        visits[u] = visit(p)
    return Study(arms, visits, weapon, writes, frontier, used, checkpoints,
                 one_hand_clock(checkpoints[1192], used), refill_parity(checkpoints[1087], used),
                 terminal_hp(checkpoints[634], used))


SITES = (
    (0x81A110, 8, 16, "D=$0BA8. Allocate the first free player shot at X."),
    (0x81A117, 8, 16, "Store ID $04 at X+$0A."),
    (0x80D233, 8, 8, "Test the mode byte before updating shots."),
    (0x80D41C, 8, 8, "Restricted scan. N clear for a positive header, so skip motion."),
    (0x88C6F5, 8, 8, "D=$0E68. Select phase $0C on a lethal result."),
    (0x88C6FB, 8, 8, "Increment the player hold. $1F0C follows."),
    (0x88CA36, 8, 8, "Run the shared defeat handler once per admitted scan."),
    (0x84A696, 8, 8, "Load $7F:E000 with 60."),
    (0x84A69A, 8, 8, "Raise the weapon restriction. The regular gate follows at $84:A6A0."),
    (0x84A6D4, 8, 8, "Z set after decrement advances in the same visit."),
    (0x84A756, 8, 8, "Z set for zero low player HP goes directly to effect setup."),
    (0x84A91B, 8, 8, "Here zero must already be present on entry."),
    (0x84A956, 8, 8, "First of two increments to +$03=$14."),
    (0x88CA4C, 8, 8, "Carry set for steps $14 and above permits the setup test."),
    (0x88CA58, 8, 8, "Set +$3D to one before issuing the task."),
    (0x80B09C, 16, 8, "D=0. Store X=$10 before registering A=$B0A7."),
    (0x88CA84, 16, 8, "Ask for the first small $43 effect."),
    (0x88CA97, 8, 16, "Set the negative latch before requesting the hands."),
    (0x88CAA8, 16, 16, "Ask for a regular $6B. Return with byte A and word X."),
    (0x84A966, 8, 8, "Unlike the preceding step, zero after decrement changes the strip now."),
    (0x84AA0B, 8, 8, "Stage $0C sets carry against $09, skipping the ordinary clear request."),
    (0x84AA43, 8, 8, "Stage equality skips the early player release."),
    (0x84AA5D, 8, 8, "Store 4 in $1F10."),
    (0x88CA3A, 8, 8, "N set on the terminal $80 return skips all remaining setup attempts."),
    (0x88CB68, 8, 8, "Carry clear skips the increment on even $0B9C ticks."),
    (0x88CBAE, 8, 8, "Allow idle hands to choose independent actions."),
    (0x88CBBB, 8, 8, "Release the player after the final refill and delay."),
    (0x88E5E3, 8, 8, "D is an idle $6B hand. Advance the shared generator."),
    (0x88E5ED, 8, 8, "After testing $3A, equality to $7F also starts action eight."),
    (0x88CC4A, 8, 8, "Parent first draw bit 0 clear selects the projectile path."),
    (0x88CC6A, 8, 8, "Third draw bit 7 clear selects the short volley."),
    (0x88D0A7, 8, 16, "The second $43 consumes one update in the same scan as the parent load."),
)


def pointers(image, used):
    pairs = ((0x88C3B7, (0x0A, 0x0C, 0x0E, 0x10)), (0x84A672, (0, 2, 4, 16, 18, 20, 22)))
    rows = []
    for directory, offsets in pairs:
        for i in offsets:
            pointer = directory+i
            target = (directory & 0xFF0000) | int.from_bytes(asm.read(image, pointer, 2), "little")
            check((target, M | X) in used, "Unvisited state target")
            rows.append(f"| +`{1 if directory == 0x88C3B7 else 3:02X}` = `{i:02X}` "
                        f"| {address(pointer)} | {address(target)} |")
    return "\n".join(rows)


def draw_table(study):
    rows = []
    for hold in range(3):
        row = study.controls[hold, 1196]
        when = next(u for u in range(1193, 1197) if study.controls[hold, u].hands[1] == 8)
        calls = [(d, seed) for d, seed in row.draws if d == ROOT]
        inputs = " → ".join(f"{seed:04X}" for d, seed in calls)
        rows.append(f"| {hold} | {when} | `{inputs}` | `{row.boss[1]:02X}` "
                    f"| `{row.request:04X}` | {row.boss[4]} |")
    return "\n".join(rows)


def clock_table(visits):
    rows = []
    for u in (192, 312, 322, 384, 474, 475, 504, 505, 508, 545, 605, 634, 635, 636, 734, 793,
              1034, 1087, 1088, 1150, 1180, 1193, 1196):
        v = visits[u]
        phase, action, sub, hp, timer, latch = v.boss
        effects = "/".join(f"{a:02X}" for a in v.effects)
        rows.append(f"| {u-131} | {u} | `{phase:02X}/{action:02X}/{sub:02X}` | {v.timer}/{v.count} "
                    f"| `{latch:02X}` | {timer} | `{hp:02X}` | `{effects}` |")
    return "\n".join(rows)


def render(image, study):
    for pc, m, ix, _ in SITES:
        flags = (M if m == 8 else 0) | (X if ix == 8 else 0)
        check((pc, flags) in study.used, f"Unobserved width at {pc:06X}")
    tree = f"https://github.com/sharivan/XSharp/blob/{managed.slash.REVISION}"
    engine = tree + "/XSharp/Engine"
    bosses = engine + "/Entities/Enemies/Bosses"
    rows = host()
    return f"""# X1 B353 · Jedi defeat to Wolf formation

**The compiled stage 12 control signals victory after Jedi Sigma.** At d603 the
sandbox has armed a refill and the campaign has recorded the supplied level as
complete. The living player has received a victory request in all three host
modes. At that relative time the separate native formation control is still
assembling the next body in the same actor slot.

For [R206]({tree}/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r206-x1-final-encounter-b353),
reserve the manager's completion event for the terminal encounter. Keep the
first defeat, conversion, refill and final-form decision on separate clocks.
The ROM's surviving-player trace ends at d61 at a cartridge-service boundary.
The subsequent native timings below use a different, explicit test condition.

## The compiled signal

Use a strict X1 player, stage 12, original object slots and an empty pose fixture.
Call `Die()` at d0 on the active Jedi instance with HP already set to zero.
Run `HandleScreenEffects` on each following tick and call the boss's `OnThink`
only when sprites are unfrozen. All 31 small-effect slots stay occupied to
isolate the event. Use a fresh player and boss pair for each condition.
The sandbox and campaign use a synthetic level definition whose package is
never opened. The direct control has no manager.

| Tick after defeat | Frozen | Exploding | Counter after tick | Defeat events |
|---:|---|---|---:|---:|
| 0…60 | Yes | No | 0 | 0 |
| 61 | No | Yes | 1 | 0 |
| 374 | No | Yes | 314 | 0 |
| 504 | No | Yes | 444 | 0 |
| 602 | No | Yes | 542 | 0 |
| 603…604 | No | No | 543 | 1 |

| Handler | Player HP 16 at d603 | Player HP 0 at d603 | Manager change at either HP |
|---|---|---|---|
| Direct | Request | None | No manager |
| LevelTestGameManager | Request | None | `RefillAfterVictory` becomes true |
| CampaignGameManager | Request | None | `CompletedStages` gains `stage-12` |

[JediSigma.OnDying]({bosses}/Sigma/JediSigma.cs#L625) selects DYING. The
[generic threshold]({bosses}/Boss.cs#L610) is 542 because `UseX1DefeatSequence`
is false even with strict player physics. [OnThink]({bosses}/Boss.cs#L398)
tests before incrementing. [FinishExplosion]({bosses}/Boss.cs#L590) publishes
the event wired by [AddJediSigma]({engine}/BaseEngine.cs#L6437).
[The manager]({engine}/Games/GameManager.cs#L394) records completion before
[the player checks HP]({engine}/Entities/PlayerX1Victory.cs#L134). The owner
remains the same Jedi entity with no pending removal in all {len(rows):,} samples.
These are callback and in-memory manager observations. Player updates, physical
damage delivery, real package scripts and actual scene departure are outside the test.

## From the first guard to the shared defeat handler

Use the [guard clock](b353-jedi-guard.md), with u1 at t1286. In six forks, request
[$04](../native-code/x1/x1-pool-f6a5-04.md) at {address(0x81A10A)} with X at
(128,176) or (208,176). The command input itself is supplied. Clear the previous
synthetic shots' player ownership first. The first sweep leaves slot $1228 at
+$01=2 and +$30=2. The first eligible centers are (153,173) and (183,173).

| Allocation u | First eligible u | Receiver calls | Weapon +$01 / +$30 after contact | Sigma phase / raw HP |
|---:|---:|---:|---|---|
| 128 | 129 | 2 | `04/01` | `0A/20` |
| 129 | 130 | 1 | `06/00` | `0C/80` |
| 130 | 131 | 1 | `06/00` | `0C/80` |

Use the last left-origin case below. **d0 is the lethal contact at u131.**
It writes phase $0C, zeros +$02,+$03,+$3D and increments $0BD8 and $1F0C.
The shot resumes at x157 on d1 before the boss raises $1F13 and $1F15. Both
weapon and regular scans use restricted mode on d2…61. The projectile stays
at x157. The live-player case ($0BCF=$10) stops before {address(0x849FBF)}
on d61. At that point both restrictions have already cleared.

## Independent formation control

Fork the pre-d61 state, set $0BCF=$80 and reserve the remaining free small
record with an inert $0100 header. The low-seven-bit HP test now takes the
documented [zero-HP setup](../native-code/x1/x1-shared-84a76d.md). No value
is supplied for the cartridge service. The shot reaches x161 on d62 and the
slot and player count clear on d95. This branch measures actor scheduling with
the player stationary. It does not establish a simultaneous-death outcome.

At d374 ($03=$14), the parent advances $1F08 from 1 to 2. The inherited task
word at $0040 already read $0101. The observed writes prove a new request
despite the same final status. $0040 receives $10, $0042…43 receive $A7,$B0,
then $0040…41 receive $01,$01. At d377 supply the worker acknowledgement
by clearing $0040…41 and release three reserved headers. Keep both existing
$2A records. The first $43 occupies $1928, with the two $6B hands at $0EA8
and $0EE8. All three reach step 2 before the scan ends. The parent moves to
(128,62), with +$3D=$80 preventing another allocation attempt.

The fields below give the parent's +$01/+02/+03, $7F:E000/E001, +$3D, +$33,
+$27 and the three $43 steps in $1928, $1968 and $1988. Offsets, latch, HP
and effect steps are hexadecimal. The clocks and counters are decimal.

| d | u | Parent | Shared counters | Latch | Hold | HP | Effects |
|---:|---:|---|---|---|---:|---|---|
{clock_table(study.visits)}

* Step $12 sees zero only on entry. Reaching zero on u474 leaves 31 changes
  pending until u475. Step $14 instead acts as soon as its 40-count timer
  reaches zero, then repeats every two visits. The last 30 visits end on u635.
* At u635 [the stage gate](../native-code/x1/x1-boss-victory.md) writes
  $1F10=4 and leaves $1F23=0. Independent one-visit forks with player HP
  $00,$10,$80,$90 all skip the ordinary exit and the early release helper.
  The later helper call occurs on u1180 after the refill.
* The [previous local clock](../../../tools/parity/test_x1_sigma_handoff.py)
  begins at its own t0 with +$03=$12 and one change left. That boundary maps
  to u505 here. The three participating $43 records are nonadjacent. The same
  32 odd-tick increments run from u1088…1150 because $0B9C is the low byte of
  1285+u. Adding one to that byte in a two-visit fork delays the first point
  until u1089. The 30-visit hold starts when the final point is added.

## Hand activity changes the first decision

The [parent](../native-code/x1/x1-actor-65.md) enables the [hands](../native-code/x1/x1-actor-6b.md)
on u1180. Both consume the shared generator that same scan, from $28B3
through $7A2D to $6E9B. On u1193 the right hand advances $A2DD to $E8C5.
The left hand reaches $BA7F, selecting action eight on low byte $7F. Only
the right hand continues the idle draws on u1194 and u1195.

To isolate order, fork immediately before u1193, hold $1F43 at zero for zero,
one or two visits and restore it before the next scan. No RNG value is injected.
The following words are the inputs to successive parent draws during u1196.

| Visits suppressed | Left action 8 starts | Parent input words | Action | $1F40…41 | +$33 |
|---:|---:|---|---|---|---:|
{draw_table(study)}

The unchanged route takes action four and loads 30 into both +$33 and $1F42.
The [second $43](../native-code/x1/x1-pool-f3cf-43.md) consumes one update
in that same sweep. The scan ends at +$33=30 and $1F42=29. The other cases
choose the right-hand command or the long volley. The generator trajectory
depends on the earlier effect capacity and the admitted passes.

## Tables and executed instructions

The two bank-local directories start at {address(0x88C3B7)} for +$01 and
{address(0x84A672)} for +$03. Each field is an even byte offset into a little-endian
word table. All listed targets execute with byte accumulator and indexes.

| Field and value | Pointer bus / offset | Entry bus / offset |
|---|---|---|
{pointers(image, study.used)}

Addresses give SNES bus and headerless offset. DB is $86 in the actor fixture.
Widths give accumulator and index bits at the instruction.

| Bus / offset | A / X,Y | Decoded instruction | Meaning here |
|---|---|---|---|
{sites(image, SITES)}

## Reproduction and scope

X1 USA 1.0 only. The test uses no assets, demo, save, output media or full
scheduler. The command interface is stubbed. Timings are admitted visits and
exclude external worker time. The compiled .NET 9 Release fixture uses
`{managed.slash.BUILD}` and {len(managed.SOURCES)} checked portable PDB documents.
The relevant files are compared with `{managed.slash.REVISION}`. Player.cs
comparison is limited to physics capture, movement stop and firing cleanup,
excluding the changed X2/X3 door condition. Boss.cs excludes the unrelated X3
palette property. The recorded host lines have SHA-256 `{DIGEST}`.

With `XSHARP_TEST_ROM_X1` set to the private project image and
`XSHARP_TEST_JEDI_BUILD` set to trusted test output with symbols, run

```sh
python -B tools/parity/native_x1_jedi_conversion.py --build "$XSHARP_TEST_JEDI_BUILD" --write
python -B tools/parity/test_x1_jedi_conversion.py -v
```

Omit `--build` for the digest-checked host results. Omit `--write` to check this page.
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
    check(DEST.read_text(encoding="utf-8") == page, "Regenerate the Jedi conversion page with --write")


if __name__ == "__main__":
    main()
