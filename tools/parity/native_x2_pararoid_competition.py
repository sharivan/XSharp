"""B97. Test mixed weapon priorities and a real Giga Crush blast against the X2 S-38 assembly."""
import argparse
from collections import Counter
from functools import lru_cache
from itertools import product
from pathlib import Path
import re
import subprocess
from unittest.mock import patch

import annotated_routines as asm
from managed_clock_control import run_control
import test_x2_pararoid_receivers as room
from test_x2_pararoid_receivers import BODY, CENTER, LOW, SHOT, TOP, Watch, fork, point

PAGE = asm.ROOT / "docs/parity/cloud-reviews/b97-pararoid-competition.md"
ENGINE = "79557df3ad0057453b814c19d0a5fc44f185ef4f"
FOLDER = "XSharp.Enemies.X2/Enemies/Functional/"
BLAST = "XSharpShared/Engine/Players/X2/X2GigaCrushControl.cs"
SECOND = SHOT + 64
COLUMNS = range(38)
FIRST = 2554
POSITIONS = ((-4, -15), (-4, -16), (0, -16), (-4, 14), (-4, 13))


def require(value, message):
    if not value:
        raise ValueError(message)


def host(path):
    return subprocess.check_output(["git", "show", ENGINE + ":" + path], cwd=asm.ROOT).decode()


def check_host(image):
    contents = host(FOLDER + "X2CommonDamage.cs")
    match = re.search(r"ClassThree\s*=>\s*\[([\d,\s]+)\]", contents)
    require(match and bytes(map(int, re.findall(r"\d+", match[1]))) == asm.read(image, 0x06F4C8, 38),
            "Different class three damage row")
    require("OriginalControl.CanDamage ?" in host("XSharp/Engine/Entities/Weapons/X2GigaCrushWeapon.cs"),
            "Damage assignment changed")
    require("CanDamage => Alive && Initialized && (DamageFlags & 1) != 0" in host(BLAST),
            "Blast predicate changed")
    require("order = slot.Address" in host("XSharp/Engine/Entities/SnesObjectPoolController.X2Weapons.cs"),
            "Selection changed")


def snapshots(image):
    p = room.begin(image, 62)
    for n in range(room.START, FIRST):
        room.visit(p, n, room.approach(62, n))
    pellet = fork(p)
    room.visit(pellet, FIRST, room.FIRE)
    room.visit(p, FIRST, 0)
    for base in (p, pellet):
        require([point(base, s) for s in room.SCANS] == [(3022, 444)] * 4, "Unexpected attachment")
        require(base.byte(CENTER + 39) == 30, "Center not ready")
    require(not p.word(SHOT) and not p.byte(0x0A0D), "Expected a free slot")
    require(pellet.word(SHOT + 32) == 0xB5DA and pellet.byte(SHOT + 10) == 0, "Missing reference pellet")
    return p, pellet


def observe(p, n, *, scheduler=False):
    hits, scans, gates, handoff = [], [], [], []

    events = []

    def inspect(pc):
        if scheduler and n == FIRST + 1 and pc in (0x019C7A, 0x00D1C1, 0x08DAD4):
            events.append(pc)
        if pc == 0x08D79A:
            scans.append(p.d)
        elif pc == 0x08DAD4:
            hits.append((*room._debit(p), p.byte(p.x + 1), p.byte(p.x + 48)))
        elif pc == 0x08D7B6 and p.x == SHOT:
            gates.append((p.d, p.byte(SHOT + 48)))
        elif scheduler and pc == 0x00D1C1:
            handoff.append(bytes(p.byte(SHOT + j) for j in range(64)))

    with patch.object(p, "trace", Watch(inspect)):
        if scheduler:
            room.visit(p, n, 0)
        else:
            room._enemy_pass(p, n)
    if scheduler and n == FIRST + 1:
        require(events[:3] == [0x019C7A, 0x00D1C1, 0x08DAD4], "Unexpected first blast order")
    return hits, scans, gates, handoff


def impact(start, places):
    """Keep real pellet geometry in each slot. Change only the address, column and position."""
    p = fork(start)
    for k, (column, position) in enumerate(places):
        require(column in COLUMNS and k < 2, "Expected one or two known damage columns")
        slot = SHOT + k * 64
        if k:
            for j in range(64):
                p.put(slot + j, start.byte(SHOT + j))
        p.put(slot + 10, column)
        p.put(slot + 5, 3022 + position[0], 2)
        p.put(slot + 8, 444 + position[1], 2)
    hits, scans, _, _ = observe(p, FIRST + 1)
    controls = [(p.byte(SHOT + i * 64 + 1), p.byte(SHOT + i * 64 + 48)) for i in range(len(places))]
    return hits, scans, controls, p.byte(CENTER + 39)


def matrix(image, start):
    amounts = asm.read(image, 0x06F4C8, 38)
    isolated = {}
    for xy in POSITIONS:
        for column in COLUMNS:
            hits, scans, control, hp = impact(start, [(column, xy)])
            isolated[xy, column] = hits, scans, control[0], hp
    results = Counter()
    for a, b in product(COLUMNS, repeat=2):
        xy = POSITIONS[1]
        hits, scans, control, hp = impact(start, [(a, xy), (b, xy)])
        reuse = a in (4, 15)
        selected = a if reuse else b
        amount = amounts[selected]
        require(hits == [(TOP, SHOT, 0x06F456 + a, 128, 2, 0),
                         (CENTER, SHOT if reuse else SECOND, 0x06F4C8 + selected, amount,
                          4 if reuse else 2, 0)], f"Changed ownership for columns {a}, {b}")
        kind = "reflect" if amount == 128 else "lethal" if amount >= 30 else "survive"
        require(hp == (30 if kind == "reflect" else 128 + max(0, 30 - amount)), "Wrong center HP")
        require(scans == (room.SCANS[:-1] if kind == "lethal" else room.SCANS), "Wrong scan order")
        outcome = {"reflect": (4, 1), "lethal": (6, 0), "survive": (8, 1)}[kind]
        require(control == ([outcome, (2, 0)] if reuse else [(4, 1), outcome]), "Wrong weapon state")
        results[reuse, kind] += 1
    return isolated, results


def blast(base):
    """Start after deferred allocation. Replay the pre-enemy slot on a separate intact assembly."""
    p = fork(base)
    p.put(SHOT, 1)
    p.put(SHOT + 10, 15)
    p.put(0x0A0D, 1)
    rows = []
    for t in range(122):
        live, scans, _, handoff = observe(p, FIRST + 1 + t, scheduler=True)
        require(len(handoff) == 1, f"No unique enemy boundary at {t}")
        data, = handoff
        replica = fork(base)
        for i, value in enumerate(data):
            replica.put(SHOT + i, value)
        checks, order, gates, _ = observe(replica, FIRST + 1)
        rows.append(dict(age=t, active=data[0], action=data[1], gate=data[48], remaining=data[55],
                         pos=point(replica, SHOT), box=replica.word(SHOT + 32),
                         live=live, scans=scans, hp=p.byte(CENTER + 39),
                         fresh=checks, order=order, gates=gates, fresh_hp=replica.byte(CENTER + 39)))
    return rows


@lru_cache(maxsize=1)
def describe(image):
    fresh, pellet = snapshots(image)
    rows = blast(fresh)
    isolated, counts = matrix(image, pellet)
    verify_isolated(image, isolated)
    verify_blast(rows)
    require(counts == {(False, "survive"): 1008, (False, "lethal"): 324,
                       (True, "lethal"): 76, (False, "reflect"): 36}, "Changed pair census")
    return rows, isolated, counts, boundaries(pellet)


PROGRAM = r"""
using XSharp.Gameplay.X2;
var shot = new X2GigaCrushBlastControl();
shot.Allocate();
for(int age=0; age<122; age++)
{
    shot.Step(2816, 256, true);
    Console.WriteLine($"{age} {(shot.Alive ? 1 : 0)} {shot.Remaining} {shot.DamageFlags} {(shot.CanDamage ? 1 : 0)} {shot.Origin.X.Floor()} {shot.Origin.Y.Floor()} {X2GigaCrushBlastControl.CommonDamage}");
}
"""


def compiled(directory, rows):
    traces = [tuple(map(int, line.split())) for line in run_control(Path(directory), PROGRAM, [])]
    require(len(traces) == len(rows) == 122, "Incomplete comparison")
    mismatches = []
    for row, (age, active, timer, flags, enabled, x, y, damage) in zip(rows, traces, strict=True):
        require((age, active, timer, damage) == (row["age"], row["active"], row["remaining"], 48),
                f"Different blast state at {age}")
        if active:
            require((x, y, flags) == (*row["pos"], row["gate"]), f"Different geometry or flag at {age}")
        if enabled != bool(row["fresh"]):
            mismatches.append(age)
    return mismatches


def verify_isolated(image, isolated):
    amounts = asm.read(image, 0x06F4C8, 38)
    require(len(isolated) == 190, "Missing a position or a weapon column")
    for (xy, col), (hits, scans, control, hp) in isolated.items():
        reusable = col in (4, 15)
        contacts = {(0, -16): [BODY, TOP, CENTER] if reusable else [BODY],
                    (-4, -16): [TOP, CENTER] if reusable else [TOP],
                    (-4, -15): [CENTER], (-4, 13): [CENTER], (-4, 14): [LOW]}[xy]
        expected = []
        for index, slot in enumerate(contacts):
            row = 0x06F4C8 if slot == CENTER else 0x06F456
            expected.append((slot, SHOT, row + col, 128 if slot != CENTER else amounts[col],
                             4 if index else 2, 0))
        require(hits == expected, f"Different receivers for {col} at {xy}")
        damage = amounts[col] if CENTER in contacts else 128
        if damage == 128:
            after, state = 30, (4, int(not reusable))
        elif damage >= 30:
            after, state = 128, (6, 0)
        else:
            after, state = 158 - damage, (8, 1)
        require((hp, control) == (after, state), f"Changed result for {col} at {xy}")
        require(scans == (room.SCANS[:-1] if after == 128 else room.SCANS), "Changed feet scan")


def boundaries(base):
    result = []
    for xy in (POSITIONS[0], POSITIONS[-1]):
        for a, b in ((0, 2), (2, 0), (7, 2), (31, 4)):
            hits, scans, control, hp = impact(base, [(a, xy), (b, xy)])
            feet = a != 31 and xy == POSITIONS[-1]
            receivers = [(CENTER, SHOT)] + ([(LOW, SECOND)] if feet else [])
            require([(r[0], r[1]) for r in hits] == receivers, "Unexpected second hit")
            require(control[1] == ((4, 1) if feet else (2, 0)), "Unexpected second weapon state")
            require(scans == (room.SCANS[:-1] if a == 31 else room.SCANS), "Unexpected surviving part")
            result.append((xy, a, b, hits[0][3], hp, feet))
    return result


def verify_blast(rows):
    require(len(rows) == 122, "Missing blast updates")
    for age, row in enumerate(rows):
        expected = age < 120 and age % 2 == 0
        live = age == 0
        require((row["age"], row["active"], row["remaining"], row["gate"]) ==
                (age, int(age < 121), max(0, 120 - age), age % 2 if age < 120 else 10),
                f"Unexpected blast clock at {age}")
        require(row["action"] == (2 if age == 0 else 6 if age < 120 else 10 if age == 120 else 0),
                f"Unexpected blast command at {age}")
        require((row["pos"], row["box"]) == ((2944, 368), 0xB7CE), "Moved blast")
        require(row["fresh_hp"] == (128 if expected else 30), "Wrong fresh HP")
        require(row["hp"] == (128 if live else 0), "Wrong persistent HP")
        require(row["order"] == (room.SCANS[:-1] if expected else room.SCANS), "Changed fresh scan")
        require(row["gates"] == ([(s, row["gate"]) for s in row["order"]] if age < 121 else []),
                f"Gate reads differ at {age}: {row['gates']}")
        receivers = [(BODY, SHOT, 0x06F465, 128, row["action"], 0),
                     (TOP, SHOT, 0x06F465, 128, 4, 0),
                     (CENTER, SHOT, 0x06F4D7, 48, 4, 0)]
        require(row["live"] == (receivers if live else []), "Unexpected continuing lookup")
        require(row["fresh"] == (receivers if expected else []), "Unexpected isolated lookup")


STEPS = (
    (0x019C93, 8, 8, "Open the first overlap test in the blast slot."),
    (0x019CB9, 8, 8, "Toggle bit zero before decrementing the timer."),
    (0x019CBB, 8, 8, "Store the new suppression byte."),
    (0x019CC5, 8, 8, "Replace the toggle by $0A on retirement."),
    (0x08D7B6, 8, 16, "Read the weapon gate with X holding the slot base."),
    (0x08D7B9, 8, 16, "Z clear skips the whole descriptor check."),
    (0x08DAB9, 16, 16, "Read the relative directory word for twice the receiver class."),
    (0x08DABD, 16, 16, "Add the zero-extended weapon ID with carry clear."),
    (0x08DAD4, 8, 16, "Read one cell in DBR $06. A negative response reflects here."),
    (0x08DB02, 8, 16, "C set on entry. N or Z set after subtraction takes the lethal path."),
    (0x08DB31, 8, 16, "Write action 6 to the lethal weapon."),
    (0x08DB8B, 8, 16, "Reflection leaves $04 available to other parts on equality."),
    (0x08DB8F, 8, 16, "The same exception applies to $0F."),
    (0x08DB93, 8, 16, "Other reflected shots get a nonzero gate."),
)


def listing(image):
    for addr, m, x, note in STEPS:
        op = asm.decode(image, addr, m, x)
        yield (f"| `{asm.label(addr)}` | `{asm.offset(addr):06X}` | {m}/{x} | "
               f"`{op.mnemonic} {op.operand}` | {note} |")


def render(image):
    rows, isolated, counts, edges = describe(image)
    for source, target in ((0x06F3A4, 0xB2), (0x06F3AA, 0x124), (0x08DB79, 0xDB7D)):
        require(int.from_bytes(asm.read(image, source, 2), "little") == target, "Changed directory")
    url = f"https://github.com/sharivan/XSharp/blob/{ENGINE}/"
    table = "\n".join(listing(image))
    results = "\n".join(
        f"| {xy} | `{a:02X}`, `{b:02X}` | {'Reflect' if amount == 128 else amount} "
        f"| `{hp:02X}` | {'Yes' if feet else 'No'} |" for xy, a, b, amount, hp, feet in edges)
    lethal = ", ".join(f"`{i:02X}`" for i in COLUMNS if isolated[POSITIONS[0], i][-1] == 128)
    return f"""# B97 · Pararoid S-38, competing hits in X2 USA

**Move both shots up one pixel and the winner changes.** At (−4, −15)
the armor takes the first slot. At (−4, −16) the upper guard gets
that slot first. For 36 of the 38 weapon IDs the center can now
take the second shot. For $04 and $0F it still takes the first one.

## Setup and limits

Start [event 62](../../../tools/parity/test_x2_pararoid_receivers.py)
on the X2 USA image `{asm.REVISIONS["X2"]}`. Reuse the approach through
2553. Fire once at 2554 or leave the pad neutral for the blast.
The four parts share (3022,444). In the pellet branch use the actual
$B5DA descriptor, set the integer point relative to that anchor
and vary +$0A from $00 to $25. For pairs, copy the 64-byte record
from $10D8 to $1118 before setting the second ID and point.
Run only the enemy pass at $00:D1C1 on 2555 in each fresh copy.

These are controlled response columns with one geometry. A given pair
need not be obtainable from the pad. For real launches see the
[ordinary shots](b96-moth-finish.md) and the [second room's chain](b167-chain-assembly.md).
Only X2 has this encounter. No X1 or X3 path is inferred.

## Slot and part order

Each receiver takes the first eligible weapon, in ascending address order.
D visits body $0D18, upper $0D98, center $0E58 and feet $0F18.
A lethal center result removes the feet scan in the same update.
At $08:DAD4, X is the weapon base, Y is the combined displacement and
DBR is $06. The weapon carries action +$01, integer X and Y at
+$05 and +$08, ID +$0A, descriptor word +$20 and suppression +$30.
The actor carries HP +$27 and class +$28. Use bits 0–6 of HP for life.

* **{len(isolated)} single shots.** At (−4,14) only the feet reflect.
  At (0,−16) the body reflects. Only IDs $04 and $0F then reach
  both upper and center. At (−4,−16) they reach upper and center.
  At (−4,−15) and (−4,13) the center is first. Column $07 reflects
  there too. Against 30 HP the nine lethal columns are {lethal}.
* **{sum(counts.values()):,} ordered pairs at (−4,−16).** Upper sets the
  first weapon's action to 4. With suppression 1, the second slot
  reaches the center in {sum(n for (r, _), n in counts.items() if not r):,} cases.
  Of these {counts[False, "survive"]:,} leave it alive after damage,
  {counts[False, "reflect"]} reflect again and {counts[False, "lethal"]} kill.
  For $04 (Shoryuken) and $0F (Giga Crush), the first slot stays
  eligible and deals 48 at the center in all {counts[True, "lethal"]} cases.
  The second shot remains at action 2, gate 0.

| Offset | IDs in slot order, hex | Center response | Raw HP, hex | Second reaches feet |
|---|---|---:|---|---|
{results}

The $1F test deals exactly 30. Action 6 records the lethal response.
Ordinary surviving damage writes 8 and suppresses the shot. At
(−4,13) the second slot can reach the feet even when the first
was reflected by the center.

## Giga Crush with its own geometry

In the neutral branch seed only the deferred allocation at $10D8
(active 1, ID $0F, $0A0D count 1). Run 122 full scheduler passes
from $00:CE73. Age zero is the **initialization** call. The camera
(2816,256) produces (2944,368) and descriptor $B7CE. In the same
pass body and upper reflect, then the center takes 48. Later calls
in this run never repeat the lookup against an intact center.

To test each gate independently, take the pre-enemy slot at $00:D1C1
on every pass and try it on a fresh copy of the same intact assembly.
Each accepted age reproduces all three lookups. Blocked ages do none.

| Age | Remaining +$37 | Gate +$30 | Fresh native contact | Managed CanDamage |
|---|---:|---|---|---|
| 0 | 120 | $00 | Yes | No |
| 1, 3, …, 119 | 119 down to 1 | $01 | No | Yes |
| 2, 4, …, 118 | 118 down to 2 | $00 | Yes | No |
| 120 | 0 | $0A | No | No |
| 121 | 0 | Inactive | No | No |

The [compiled controller]({url}{BLAST}#L299-L333) agrees on active
status and time at all 122 ages, on origin and flags through age 120.
It admits the opposite {sum(bool(r["fresh"]) for r in rows)} ages during the first 120 updates.
After cleanup native +$30 still holds $0A in an inactive record.
The [weapon]({url}XSharp/Engine/Entities/Weapons/X2GigaCrushWeapon.cs#L50-L64)
uses CanDamage to set damage before testing overlap. Compare the first
Step and first enemy scan in the packaged scene before changing their
relative order. The control starts at allocation and excludes the player
activation sequence, the live engine scheduler and rendering.

## Registers and directory

$06:F3A4 (file $0373A4) holds relative words. Class 0 uses $00B2
to reach $06:F456. Class 3 uses $0124 at $06:F3AA to reach $06:F4C8.
$80 selects reflection via the word at $08:DB79 pointing to $08:DB7D.
The decoded sites below extend the [blast notes](../native-code/x2/x2-pool-f90d-0f.md)
and [armor notes](../native-code/x2/x2-shared-0489e9.md).

| SNES | File offset | A / index bits | Instruction | Role |
|---|---|---|---|---|
{table}

## Implementation checks and reproduction

At `{ENGINE}` the [damage row]({url}{FOLDER}X2CommonDamage.cs#L11-L26)
matches all 38 cells. Distinguish that from handling $80 or selecting
a target. Compare [part order]({url}{FOLDER}PararoidS38Components.cs#L147-L169),
[one hit per part]({url}{FOLDER}PararoidS38.cs#L394-L397)
and [weapon order]({url}XSharp/Engine/Entities/SnesObjectPoolController.X2Weapons.cs#L13-L33).
The Giga Crush comparison used the existing .NET 9 build with the same
controller source. The mixed-column matrix runs on the original CPU only.

Run in `tools/parity` with the pinned private image. The optional
assembly directory contains XSharp.dll and XSharpShared.dll.
The source check needs the cited Git object.

```sh
python -B native_x2_pararoid_competition.py --write
python -B native_x2_pararoid_competition.py --check-host --assemblies "$XSHARP_TEST_B97_ASSEMBLIES"
python -B -m unittest test_x2_pararoid_competition
```
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--check-host", action="store_true")
    parser.add_argument("--assemblies", type=Path)
    args = parser.parse_args()
    image = asm.load_game("X2")
    if args.check_host:
        check_host(image)
    page = render(image)
    if args.assemblies:
        require(compiled(args.assemblies, describe(image)[0]) == list(range(120)),
                "Changed Giga Crush comparison. Review the controller revision.")
    if args.write:
        PAGE.write_text(page, encoding="utf-8", newline="\n")
    else:
        require(PAGE.read_text(encoding="utf-8") == page, "Regenerate the B97 page")
    print("B97 checked 190 isolated columns, 1,444 ordered pairs, 8 controls and 122 blast updates.")


if __name__ == "__main__":
    main()
