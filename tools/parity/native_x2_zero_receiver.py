"""B408. X2 USA. Trace only CPU state and ring metadata from the duel's first receiver scan."""
from collections import Counter
from dataclasses import dataclass

import annotated_routines as asm
from linux_movie_audit import require
from native_probe import N, V, Z
from test_x2_bank29_reunion import FIRST, SHOT, center_buster, fortress_scene, fortress_tick
from test_x2_slidame_contact import Watch, fork

DEST = asm.ROOT/"docs/parity/cloud-reviews/b408-zero-receiver.md"
HOST = "12d90e3ea87b48a14846a9298e24379a6834dbf2"
ROWS = (26, 5, 0)
DIRECTORY = 0x06F3A4
HP = (32, 17, 16, 3, 2, 1)
LAUNCHES = (
    (0, 32, 0, 0), (1, 32, 0, 0), (14, 32, 0, 0),
    (1, 3, 0, 0), (1, 2, 0, 0), (1, 1, 0, 0),
    (14, 3, 0, 0), (14, 2, 0, 0), (14, 1, 0, 0),
    (1, 32, 10, 0), (1, 32, 10, 10),
)


def addr(image, row):
    return DIRECTORY + int.from_bytes(asm.read(image, DIRECTORY+2*row, 2), "little")


def cell(image, row, shot):
    return asm.read(image, addr(image, row)+shot, 1)[0]


@dataclass(frozen=True)
class Reply:
    row: int
    calls: tuple
    result: int
    flags: int
    raw: int
    shot_mode: int
    body_mode: int
    action: int
    hp: int
    latch: int
    clock: int
    cursor: int
    pairs: tuple


def receiver(base, shot, hp, flash, action, *, matrix=False, inhibit=False):
    """Launch in the player pool. A matrix run changes only the column after contact."""
    p = fork(base)

    center_buster(p, FIRST, hp)
    p.put(SHOT+10, 1 if matrix else shot)
    p.put(FIRST+0x35, flash)
    p.put(FIRST+2, action)
    if inhibit:
        p.put(0x09FF, 0)
    calls, scans, entry, seen = [], [], [], []

    def watch(pc):
        if pc == 0x29BCF7:
            entry.append(pc)
            p.put(0x09D3, 30)
        if pc == 0x08DA9B:
            require((p.x, p.d, p.db, p.m, p.ix) == (SHOT, FIRST, 6, 8, 16), "Different contact")
            seen.append(pc)
            if matrix:
                p.put(SHOT+10, shot)
        if pc == 0x851E:
            require((p.d, p.db, p.m, p.ix, p.x) == (FIRST, 6, 8, 16, SHOT), "Different request")
            calls.append((p.trace[-1], p.a & 255))
        if pc == 0x29BD19:
            require((p.d, p.m, p.ix) == (FIRST, 8, 8), "Different return widths")
            scans.append((p.byte(FIRST+0x28), tuple(calls), p.a & 255, p.p & (N | V | Z),
                          p.byte(FIRST+0x27), p.byte(SHOT+1)))
    p.trace = Watch(watch)
    trace = fortress_tick(p, 922, player=True)
    require(len(scans) == 1 and len(entry) == 1 and len(seen) == int(not inhibit), "Different scan count")
    require((0x29BD52 in trace) == (p.byte(FIRST+1) == 8), "Different retreat")
    pairs = tuple((p.byte(0x09A2+offset), p.byte(0x09A3+offset)) for offset in (30, 0)[:len(calls)])
    require(tuple(key for _, key in calls) == tuple(key for key, _ in pairs), f"Different ring publication {calls=} {pairs=} {p.byte(0x09D3)=}")
    require(p.byte(0x09D3) == (30+2*len(calls)) & 30, "Different ring cursor")
    return Reply(*scans[0], *(p.byte(FIRST+n) for n in (1, 2, 0x27, 0x3A, 0x35)), p.byte(0x09D3), pairs)


def expected(shot, hp, damage):
    if damage == 128:
        return ((0x08DB9E, 42),), 0, V | Z, hp, 4
    calls = ((0x08DAF9, 52),) if shot in (25, 26) else ()
    if damage >= hp:
        return calls, 255, N, 128, 6
    return (*calls, (0x08DB0D, 32)), int(bool(damage)), 0 if damage else Z, 128+hp-damage, 8


def collect(image, base=None):
    if base is None:
        for t, base, _, _ in fortress_scene(image, 0, 921, player_from=4):
            pass
        require(t == 921 and base.byte(FIRST+1) == 2, "Duel did not start")
    native = {key: receiver(base, *key) for key in LAUNCHES}
    inhibited = receiver(base, 1, 32, 0, 0, inhibit=True)
    result = {}
    for row, flash, action in ((26, 0, 0), (5, 10, 0), (0, 10, 10)):
        for shot in range(38):
            damage = cell(image, row, shot)
            for hp in HP:
                r = receiver(base, shot, hp, flash, action, matrix=True)
                require((r.row, r.calls, r.result, r.flags, r.raw, r.shot_mode) ==
                        (row, *expected(shot, hp, damage)), f"Unexpected result {row} {shot} {hp} {r}")
                result[row, shot, hp] = r
    return native, inhibited, result


def instructions(image):
    for pc, m, x, purpose in (
        (0x29BD15, 8, 8, "Scan the player weapon pool from $10D8."),
        (0x08DAB9, 16, 16, "Fetch the row displacement with Y equal to twice the row."),
        (0x08DAD4, 8, 16, "Fetch the byte for the weapon column."),
        (0x08DB9E, 8, 16, "Special response $80 issues $2A."),
        (0x08DAE9, 8, 16, "Value zero suppresses the result byte. Continue into the subtraction."),
        (0x08DAF9, 8, 16, "Columns $19/$1A on the direct path issue $34 first."),
        (0x08DB02, 8, 16, "Subtract the cell from HP masked with $7F, with carry set."),
        (0x08DB05, 8, 16, "Skip $20 if the result is negative."),
        (0x08DB07, 8, 16, "Also skip $20 on equality."),
        (0x08DB0B, 8, 16, "Select the ordinary command for positive remaining HP."),
        (0x08DB0D, 8, 16, "Publish with the actor still in D."),
        (0x08DB36, 8, 16, "Set bit 7 of HP after the direct response."),
        (0x29BD19, 8, 8, "V set goes to guard before any Z test."),
        (0x29BD3A, 8, 8, "If Z is set, bypass the damage latch and threshold."),
        (0x29BD42, 8, 8, "Compare the low seven bits with two."),
        (0x29BD44, 8, 8, "Enter the retreat path for zero or one."),
        (0x29BD5D, 8, 8, "Force HP to one after the receiver has returned.")):
        ins = asm.decode(image, pc, m, x)
        yield (f"| `{asm.label(pc)}` | `{asm.offset(pc):06X}` | {m}/{x} | "
               f"`{ins.mnemonic} {ins.operand}` | {purpose} |")


def render(image, result):
    launches, inhibited, matrix = result
    rows = []
    for (shot, hp, flash, action), r in launches.items():
        commands = ", ".join(f"{value:02X}" for _, value in r.calls) or "–"
        flags = "".join(name for mask, name in ((N, "N"), (V, "V"), (Z, "Z")) if mask & r.flags) or "–"
        rows.append(f"| {shot:02X} | {hp} | {action:02X}/{flash} | {r.row:02X} | {commands} | "
                    f"{r.result:02X}/{flags} | {r.raw:02X} | {r.shot_mode} | {r.body_mode}/{r.action:02X} | "
                    f"{r.hp & 127} | {r.latch}/{r.clock} |")
    details = []
    for row in ROWS:
        base = addr(image, row)
        counts = Counter(cell(image, row, k) for k in range(38))
        cells = ", ".join(f"`{code:02X}` × {n}" for code, n in sorted(counts.items()))
        details.append(f"| {row:02X} | `{asm.label(DIRECTORY+row*2)}` | `{base-DIRECTORY:04X}` "
                       f"| `{asm.label(base)}` | `{asm.offset(base):06X}` | {cells} |")
    counts = Counter(key for value in matrix.values() for _, key in value.calls)
    return f"""# B408. Zero's ordinary impact and retreat use different HP tests in X2

The common receiver issues `$20` when the subtraction leaves
**positive** HP, including one. Zero then retreats when the masked
result is **below two**. The same retreat with one HP displayed
therefore has two possible histories. A 2 → 1 hit issues `$20`.
An exact 2 → 0 hit does not. Reflection uses `$2A`. Even a zero
table value can issue `$20` with unchanged HP during recovery.

## Controlled first duel scan

Use the no-parts route through visit 921 and the first weapon slot
on visit 922. The existing fortress probe supplies the stage 5 room,
Start-held text worker and player from visit 4. Each launch starts
from a fresh copy with a controlled HP value and centered shot.
The last two set the old recovery count to ten. The last also
sets action `$0A`. These cases use the weapon's own launch and
collision check. No response, command or return flag is stubbed.

The table gives weapon, action, row, command, A and raw HP in hex.
Other numbers are decimal. N/V/Z show only the set flags in that
subset, sampled at `$29:BD19` before the actor's next test.
The last column gives the post-scan damage latch and countdown.
The body and shot modes are the bytes at their respective `+$01`.

| ID | HP in | Action/count in | Row | Command | A/flags | Raw +27 | Shot | Body/action | HP out | +3A/+35 |
|---|---:|---|---|---|---|---|---:|---|---:|---|
{chr(10).join(rows)}

A separate control sets player HP to zero. It returns A = {inhibited.result}
and Z set, keeps the weapon in mode {inhibited.shot_mode}, leaves Zero at 32
and issues no command. Compare this with row 05 on the recovery visit.
That scan also returns zero with Z set but stores `$A0`, sends the
weapon to mode 8 and publishes `$20`. It decrements the old timer
without setting `+$3A`. A fresh nonterminal hit loads 60, then
`$29:C59F` consumes the first step immediately.

## Response matrix and queue control

The [actor](../native-code/x2/x2-shared-29bcf7.md) runs with
D = `$0D18` and DBR = `$06`. The post-action selector at `+$02`
has priority over the previous countdown at `+$35`. Defend chooses
row 00. A running timer otherwise chooses 05. The default is 1A.
The result is stored at `+$28`. The directory contains little-endian
displacements relative to `$06:F3A4`. The column is a byte index.

| Row | Pointer | Displacement | Data | ROM | Cell counts |
|---|---|---|---|---|---|
{chr(10).join(details)}

In {len(matrix)} additional controls the CPU first admits an ID 01 launch.
At `$08:DA9B` the observer substitutes the weapon column at `$10E2`
for all 38 columns, three rows and starting HP 32, 17, 16, 3, 2 and 1.
This isolates the table and response after contact. It does not establish
that every weapon can reach the same contact geometry. The matrix has
{counts[42]} requests for `$2A`, {counts[32]} for `$20` and {counts[52]} for
`$34`. The last command can precede `$20` for IDs `$19/$1A` on
a direct response, or occur alone on depletion. No case issues `$21`
from the observed receiver.

The observer resets the [ring](../native-code/x2/x2-service-00851e.md)
write cursor `$09D3` to `$1E` on entry to `$29:BCF7`. The first
pair goes to `$09C0/$09C1` and wraps the cursor to zero. A second
pair goes to `$09A2/$09A3`. The second byte is `$0C` for this
geometry. The tests check the stored entries at the end of the scan.
This is a CPU measurement of numeric metadata only.

## Selected instructions

Offsets are for headerless X2 USA. M/X are register widths in bits.

| SNES | ROM | M/X | Instruction | Effect |
|---|---|---|---|---|
{chr(10).join(instructions(image))}

## Engine handoff

At `{HOST}` the body calls
`ScanWeapons` in `X2FinalZero.cs` line 181.
`X2HunterBody.cs` lines 154–167 return if health did not fall,
otherwise request `$21` after applying the loss. The default
`PlayNativeDamageSound` override in the same class returns true.
The blocked path at line 145 reaches `NotifyBlockedWeapon` with zero.
`X2FinalZeroControl.Combat.cs` lines 30–48 already clamp health to
one for the departure. The clamped number cannot distinguish the
two outcomes above. Preserve the signed result before clamping, the
table response, the guard flag and the order of the two possible
requests when checking the implementation. Verify any shared change
separately for the other Hunter classes. This comparison uses source
and covers only Zero's X2 receiver.

From `tools/parity` set `XSHARP_TEST_ROM_X2` to the private
headerless image. Run `python -B -m unittest test_x2_zero_receiver`
or regenerate with `python -B native_x2_zero_receiver.py --write`.
"""


def main():
    import argparse

    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    image = asm.load_game("X2")
    output = render(image, collect(image))
    if args.write:
        DEST.write_text(output, encoding="utf-8", newline="\n")
    elif output != DEST.read_text(encoding="utf-8"):
        raise SystemExit("Different Zero receiver report")


if __name__ == "__main__":
    main()
