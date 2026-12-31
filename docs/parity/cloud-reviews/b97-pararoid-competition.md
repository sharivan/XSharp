# B97 · Pararoid S-38, competing hits in X2 USA

**Move both shots up one pixel and the winner changes.** At (−4, −15)
the armor takes the first slot. At (−4, −16) the upper guard gets
that slot first. For 36 of the 38 weapon IDs the center can now
take the second shot. For $04 and $0F it still takes the first one.

## Setup and limits

Start [event 62](../../../tools/parity/test_x2_pararoid_receivers.py)
on the X2 USA image `637079014421563283cded6aeaa0604597b2e33c`. Reuse the approach through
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

* **190 single shots.** At (−4,14) only the feet reflect.
  At (0,−16) the body reflects. Only IDs $04 and $0F then reach
  both upper and center. At (−4,−16) they reach upper and center.
  At (−4,−15) and (−4,13) the center is first. Column $07 reflects
  there too. Against 30 HP the nine lethal columns are `04`, `0F`, `12`, `13`, `1A`, `1F`, `20`, `22`, `25`.
* **1,444 ordered pairs at (−4,−16).** Upper sets the
  first weapon's action to 4. With suppression 1, the second slot
  reaches the center in 1,368 cases.
  Of these 1,008 leave it alive after damage,
  36 reflect again and 324 kill.
  For $04 (Shoryuken) and $0F (Giga Crush), the first slot stays
  eligible and deals 48 at the center in all 76 cases.
  The second shot remains at action 2, gate 0.

| Offset | IDs in slot order, hex | Center response | Raw HP, hex | Second reaches feet |
|---|---|---:|---|---|
| (-4, -15) | `00`, `02` | 3 | `9B` | No |
| (-4, -15) | `02`, `00` | 10 | `94` | No |
| (-4, -15) | `07`, `02` | Reflect | `1E` | No |
| (-4, -15) | `1F`, `04` | 30 | `80` | No |
| (-4, 13) | `00`, `02` | 3 | `9B` | Yes |
| (-4, 13) | `02`, `00` | 10 | `94` | Yes |
| (-4, 13) | `07`, `02` | Reflect | `1E` | Yes |
| (-4, 13) | `1F`, `04` | 30 | `80` | No |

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

The [compiled controller](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharpShared/Engine/Players/X2/X2GigaCrushControl.cs#L299-L333) agrees on active
status and time at all 122 ages, on origin and flags through age 120.
It admits the opposite 60 ages during the first 120 updates.
After cleanup native +$30 still holds $0A in an inactive record.
The [weapon](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Weapons/X2GigaCrushWeapon.cs#L50-L64)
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
| `01:9C93` | `009C93` | 8/8 | `STZ $30` | Open the first overlap test in the blast slot. |
| `01:9CB9` | `009CB9` | 8/8 | `EOR #$01` | Toggle bit zero before decrementing the timer. |
| `01:9CBB` | `009CBB` | 8/8 | `STA $30` | Store the new suppression byte. |
| `01:9CC5` | `009CC5` | 8/8 | `STA $30` | Replace the toggle by $0A on retirement. |
| `08:D7B6` | `0457B6` | 8/16 | `LDA $0030,X` | Read the weapon gate with X holding the slot base. |
| `08:D7B9` | `0457B9` | 8/16 | `BNE $08:D7C4` | Z clear skips the whole descriptor check. |
| `08:DAB9` | `045AB9` | 16/16 | `LDA $F3A4,Y` | Read the relative directory word for twice the receiver class. |
| `08:DABD` | `045ABD` | 16/16 | `ADC $0000` | Add the zero-extended weapon ID with carry clear. |
| `08:DAD4` | `045AD4` | 8/16 | `LDA $F3A4,Y` | Read one cell in DBR $06. A negative response reflects here. |
| `08:DB02` | `045B02` | 8/16 | `SBC $F3A4,Y` | C set on entry. N or Z set after subtraction takes the lethal path. |
| `08:DB31` | `045B31` | 8/16 | `STA $0001,X` | Write action 6 to the lethal weapon. |
| `08:DB8B` | `045B8B` | 8/16 | `CMP #$04` | Reflection leaves $04 available to other parts on equality. |
| `08:DB8F` | `045B8F` | 8/16 | `CMP #$0F` | The same exception applies to $0F. |
| `08:DB93` | `045B93` | 8/16 | `INC $0030,X` | Other reflected shots get a nonzero gate. |

## Implementation checks and reproduction

At `79557df3ad0057453b814c19d0a5fc44f185ef4f` the [damage row](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Enemies.X2/Enemies/Functional/X2CommonDamage.cs#L11-L26)
matches all 38 cells. Distinguish that from handling $80 or selecting
a target. Compare [part order](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Enemies.X2/Enemies/Functional/PararoidS38Components.cs#L147-L169),
[one hit per part](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs#L394-L397)
and [weapon order](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/SnesObjectPoolController.X2Weapons.cs#L13-L33).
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
