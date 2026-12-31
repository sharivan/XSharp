# B353 · Rolling Shield from either palm to Wolf Sigma

Jump toward the head and fire the ordinary Rolling Shield on the fourth
or later visit. In this setup, **14 of 33 launch dates
hit by fall entry** and 13 more resolve later with X held still.
The first contact takes **2 HP**. Identical new contacts can damage the
owner every **60 owner visits**. The isolated compiled boss takes **8 HP**
and admits a second hit after **68** timer calls.

## Scope and clock

This follows [R206](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r206-x1-final-encounter-b353)
on X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. Inherit
the controlled defeat and worker acknowledgement from
[Jedi conversion](b353-jedi-conversion.md), then select the
[right-hand branch](b353-wolf-hand.md) by withholding $1F43 on u1193
only. At u1196 the $65 owner at $0E68 has 32 HP and action 2.
[Other attacks](b353-wolf-volleys.md) use the same active receiver.

Replace the earlier placeholder player with a standing 16 HP player at
$0BA8 facing inward. Set the ground bit, points and previous points
once, restore the normal button map from `86:EE20` / `036E20`, enable late
terrain, clear player holds and select equipment offset six with quota
one from `86:BABB` / `033ABB` and gauge $1F8B=$DC00. On two neutral
visits u1197–1198, X's terrain byte +$2B clears, +$2C becomes four
and the relevant palm's +$2C becomes one. Both positions stay supported.
The right starting point (198,84) matches the carried rider's endpoint
in the hand study. The left point (57,80) uses the other hand at (57,108).
Access from the floor to these starting positions remains open.

j0 = u1199. Hold jump with left ($8200) from $0EA8 or right ($8100)
from $0EE8. Add $4000 once at the indicated j. Each visit refreshes the
queue clock, maps input at `80:E559` / `006559`, copies prior position,
runs `81:8136` / `008136` up to `81:8167` / `008167`, then runs
`80:D230` / `005230` up to `80:D285` / `005285` for both weapon pools,
the owner, hands and late terrain. No position edits during these jumps.
The remaining player wrapper, camera, system work and rendering are
outside the probe. The calls use a no-op hook at `80:87A2` / `0007A2`.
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
| 0 | 06 | 198,84 | 0,1363 | 00/04 | — | — | 20 | 0 |
| 1 | 06 | 196,78 | -376,1299 | 00/00 | — | — | 20 | 0 |
| 7 | 06 | 187,53 | -376,915 | 00/00 | — | — | 20 | 0 |
| 8 | 06 | 186,50 | -376,851 | 00/00 | 161,42 | 2 | 20 | 0 |
| 12 | 06 | 180,39 | -376,595 | 00/00 | 161,42 | 2 | 20 | 0 |
| 13 | 06 | 178,37 | -376,531 | 00/00 | 161,42 | 0 | 20 | 0 |
| 14 | 06 | 177,35 | -376,467 | 00/00 | 157,42 | 0 | 20 | 0 |
| 15 | 06 | 175,34 | -376,403 | 00/00 | 153,42 | 1 | 9E | 59 |
| 16 | 06 | 174,34 | -376,339 | 08/00 | — | — | 1E | 58 |
| 17 | 08 | 174,34 | -376,339 | 00/00 | — | — | 1E | 57 |

Standing still with the same fire edge gives (174,81) at j15 and 32 HP.
Jumping without firing leaves $DC00 and no slot. Starting at $C000
also leaves no slot. Starting at $C100 gives the hit and ends at $C000.

## Launch window from each hand

The standing launch on j0 gives offsets (±16,−3). In the air at j8
they are (±25,−8). The first action eight ends the player pass on j17
from the right or j14 from the left. HP below is the low seven bits
then. For unresolved shots, the last column continues only weapon and
actor passes up to `80:D274` / `005274`, keeping X fixed until a hit
or j29. Early requests j0–2 miss through that cutoff on both sides.
A right j3 request reaches the exact lower edge at (152,65).

| hand | fire j | X's origin | shot origin | hit j through fall entry | contact X,Y | HP | later hit at fixed player |
|---|---:|---:|---:|---:|---:|---:|---:|
| right | 0 | 198,84 | 182,81 | — | — | 32 | — |
| right | 1 | 196,78 | 171,72 | — | — | 32 | — |
| right | 2 | 195,74 | 170,68 | — | — | 32 | — |
| right | 3 | 193,69 | 168,63 | 12 | 152,65 | 30 | — |
| right | 4 | 192,65 | 167,59 | 12 | 155,60 | 30 | — |
| right | 5 | 190,61 | 165,53 | 13 | 153,54 | 30 | — |
| right | 6 | 189,57 | 164,49 | 14 | 152,50 | 30 | — |
| right | 7 | 187,53 | 162,45 | 14 | 154,45 | 30 | — |
| right | 8 | 186,50 | 161,42 | 15 | 153,42 | 30 | — |
| right | 9 | 184,47 | 159,39 | 15 | 155,39 | 30 | — |
| right | 10 | 183,44 | 158,36 | 16 | 154,36 | 30 | — |
| right | 11 | 181,41 | 156,33 | 17 | 152,33 | 30 | — |
| right | 12 | 180,39 | 155,31 | 17 | 155,31 | 30 | — |
| right | 13 | 178,37 | 153,29 | — | — | 32 | 18 at 153,29 |
| right | 14 | 177,35 | 152,27 | — | — | 32 | 19 at 152,27 |
| right | 15 | 175,34 | 150,26 | — | — | 32 | 20 at 150,26 |
| right | 16 | 174,34 | 149,24 | — | — | 32 | 21 at 149,24 |
| right | 17 | 174,34 | 149,26 | — | — | 32 | 22 at 149,26 |
| left | 0 | 57,80 | 73,77 | — | — | 32 | — |
| left | 1 | 58,74 | 83,68 | — | — | 32 | — |
| left | 2 | 59,70 | 84,64 | — | — | 32 | — |
| left | 3 | 61,65 | 86,59 | 12 | 102,61 | 30 | — |
| left | 4 | 62,61 | 87,55 | 13 | 103,57 | 30 | — |
| left | 5 | 64,57 | 89,49 | 13 | 101,50 | 30 | — |
| left | 6 | 65,53 | 90,45 | 14 | 102,46 | 30 | — |
| left | 7 | 67,49 | 92,41 | — | — | 32 | 15 at 104,42 |
| left | 8 | 68,46 | 93,38 | — | — | 32 | 15 at 101,38 |
| left | 9 | 70,43 | 95,35 | — | — | 32 | 16 at 103,35 |
| left | 10 | 71,40 | 96,32 | — | — | 32 | 17 at 104,32 |
| left | 11 | 73,37 | 98,29 | — | — | 32 | 17 at 102,29 |
| left | 12 | 74,35 | 99,27 | — | — | 32 | 18 at 103,27 |
| left | 13 | 76,34 | 101,25 | — | — | 32 | 18 at 101,25 |
| left | 14 | 76,34 | 101,26 | — | — | 32 | 19 at 101,26 |

## Receiver and response

In a separate admission test, offer the same ready projectile once to
each independent owner visit, retaining the conversion's original
placeholder player. u1180 writes $10 and raw HP $A0 without a claim.
**u1181** is the first successful claim. Each offer through u1197 also
succeeds, including the attack selected on u1196. This is an eligibility
bound. It does not establish when X can issue a shot after the lock.

Split the actual right j8 replay at `80:D267` / `005267` on j15 after
weapon movement. The active owner uses D=$0E68, DB=$86. Body (128,62)
with `86:D79D` / `03579D` (0,−23,10,9) puts the weapon target at
(128,39). The Rolling Shield uses `86:BF02` / `033F02` (0,0,17,17).
For 135 axis and corner probes, varying only the two
integer weapon coordinates, 111
are claimed. Both distances must fit the inclusive limits **27 by 26**,
including all four corners. The player contact path separately restores
`86:D793` / `035793` (0,−12,23,22). Zero owner +$0E and either one or
two in projectile +$30 prevent a claim. Owner +$35=1 still claims
the slot, choosing reflection with no HP debit.

The pointer at `86:EF5D` / `036F5D` selects row $13 at
`86:F199` / `037199` relative to `86:EF37` / `036F37`.
Cooldown selects row zero at `86:EFB9` / `036FB9`, whose
column nine reads $80. In the following comparison only $1228+$0A
changes. Only nine represents the physical launch above. See the
[handoff tests](../../../tools/parity/test_x1_sigma_handoff.py)
for other weapon controls.

| column decimal | response bus / ROM | byte hex | HP debit | projectile phase | cooldown |
|---:|---|---:|---:|---:|---:|
| 0 | `86:F199` / `037199` | 80 | 0 | 4 | 0 |
| 1 | `86:F19A` / `03719A` | 80 | 0 | 4 | 0 |
| 2 | `86:F19B` / `03719B` | 01 | 1 | 8 | 59 |
| 3 | `86:F19C` / `03719C` | 80 | 0 | 4 | 0 |
| 4 | `86:F19D` / `03719D` | 80 | 0 | 4 | 0 |
| 6 | `86:F19F` / `03719F` | 80 | 0 | 4 | 0 |
| 9 | `86:F1A2` / `0371A2` | 02 | 2 | 8 | 59 |
| 18 | `86:F1AB` / `0371AB` | 02 | 2 | 8 | 59 |

## HP arithmetic and lockout

Vary $0E68+$27 through all 256 byte values at that same split.
The high bit is removed before eligibility. Low HP zero skips the
claim. One and two both give raw $80, projectile phase six, boss
phase $12 with action zero and both hands in $0A by the end of the
actor pass. $1F3F becomes $80 and $1F40–43 clear. Both X's +$30 and
$1F0C increment from zero to one. Three through 127 yield bit seven
set over the remaining HP after subtracting two. Values above the
observed refill of 32 test arithmetic only.

For a cooldown stress test restore only the identical 64-byte weapon
record on each of 901 consecutive passes from
`80:D500` / `005500` to `80:D50F` / `00550F`. Skip player and hands.
Every offer connects. The first damaging visit sets 60 and immediately
decrements to 59. Age 59 uses row zero then reaches zero. Age 60
takes two again. The sixteenth accepted hit enters defeat at age 900.
This is a lower bound with continuous fresh supply. Actual firing
rate, hand avoidance and the rest of defeat remain separate questions.

| age | selected row hex | HP byte hex | low HP | remaining | projectile phase |
|---:|---:|---:|---:|---:|---:|
| 0 | 13 | 9E | 30 | 59 | 8 |
| 1 | 00 | 1E | 30 | 58 | 4 |
| 58 | 00 | 1E | 30 | 1 | 4 |
| 59 | 00 | 1E | 30 | 0 | 4 |
| 60 | 13 | 9C | 28 | 59 | 8 |
| 61 | 00 | 1C | 28 | 58 | 4 |
| 120 | 13 | 9A | 26 | 59 | 8 |
| 840 | 13 | 82 | 2 | 59 | 8 |
| 899 | 00 | 02 | 2 | 0 | 4 |
| 900 | 13 | 80 | 0 | 0 | 6 |

## Compiled XSharp comparison

At [`12d90e3ea`](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/Entities/Enemies/Bosses/Sigma/WolfSigma.cs) create an isolated live
WolfSigma with 32 HP and strict X1 buster profile. Read the persistent
damage query and call `Hurt` on each live weapon with its own base
damage. These controls bypass stage creation and geometric collision.
The [conversion study](b353-jedi-conversion.md) already found the
earlier host transition gap. The results measure the class that would
receive the hit if spawned. The portable PDB check covers
16 documents in this historical build.

| column | native debit | host base | persistent query | host debit | host HP |
|---:|---:|---:|---:|---:|---:|
| 9 | 2 | 8 | 8 | 8 | 24 |
| 18 | 2 | 6 | 6 | 6 | 26 |
| 2 | 1 | 4 | 4 | 3 | 29 |
| 0 | 0 | 1 | 0 | 0 | 32 |

Nine and 18 are ordinary and charged
[Rolling Shield](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/Entities/Weapons/X1RollingShieldWeapon.cs#L27).
Two is an arm buster routed through the
[legacy fallback](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L313). Zero is a reflected pellet.
For each damaging weapon, call
[AdvanceInvincibility](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/Entities/Sprite.cs#L2196) once per step.
New shots at 1, 59, 60, 61 and 67 cannot reduce HP. At 68 another
debit succeeds and at 69 a fresh shot again fails. This matches the
[default boss duration](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L121). The comparison sets acceptance
targets for damage and timer order. It does not measure a full host
frame or imply the same receiver in X2 or X3.

## Selected executed instructions

| bus / ROM | A / X,Y bits | decoded instruction | observed role |
|---|---:|---|---|
| `88:CB8E` / `044B8E` | 8/8 | `STA $01` | D=$0E68. The refill handler writes phase $10 on u1180. |
| `88:CBAA` / `044BAA` | 8/8 | `STZ $35` | Clear the damage timer during admission. |
| `88:CBAE` / `044BAE` | 8/8 | `INC $1F43` | Enable the hands before returning from the transition visit. |
| `80:E55B` / `00655B` | 16/8 | `LDA $0BDE` | D=0. Save the previous input word before mapping the supplied pad. |
| `81:813E` / `00813E` | 8/8 | `ORA $2C` | D=$0BA8. Combine prior terrain and actor support. |
| `81:8162` / `008162` | 8/8 | `JSR ($819A,X)` | Dispatch X through the routine offset from +$01. |
| `81:94DC` / `0094DC` | 16/16 | `BEQ $81:9533` | No energy with Z set. Return before claiming a slot. |
| `81:94ED` / `0094ED` | 16/16 | `STA $1F85,X` | Commit the debit to the weapon gauge, X=$0006 here. |
| `81:9526` / `009526` | 8/16 | `ADC #$06` | The ordinary selector is half the equipment offset plus six. |
| `81:952C` / `00952C` | 8/16 | `STA $000A,Y` | Store selector nine in the player weapon at Y=$1228. |
| `80:D23D` / `00523D` | 8/8 | `JSR $D3F3` | Walk player weapons before regular actors. |
| `83:9387` / `019387` | 8/8 | `LDX $03` | D=$1228. Tick Rolling Shield startup before opening the contact gate. |
| `80:D271` / `005271` | 8/8 | `JSR $D500` | Enter the regular walker. The Wolf owner precedes both hands. |
| `88:CBCA` / `044BCA` | 8/8 | `STZ $30` | D=$0E68. Clear the boss gate for this active dispatch. |
| `88:CBCE` / `044BCE` | 8/8 | `JSR ($CC39,X)` | Execute the active attack before choosing a weapon response. |
| `88:CBD6` / `044BD6` | 16/8 | `STA $20` | Write descriptor $D79D for the weapon receiver. |
| `88:CBDC` / `044BDC` | 8/8 | `LDX $35` | Read the remaining cooldown into X before decrementing. |
| `88:CBE0` / `044BE0` | 8/8 | `LDA #$00` | Only while X is nonzero, substitute row zero for $13. |
| `88:CBE4` / `044BE4` | 8/8 | `JSL $849B43` | Test the player weapon pool with the selected row. |
| `84:9B47` / `021B47` | 8/16 | `AND #$7F` | Mask health to seven bits. Z set skips the scan after writeback. |
| `84:9B53` / `021B53` | 8/16 | `BEQ $84:9B79` | Zero display latch at +$0E skips the scan. |
| `84:9B62` / `021B62` | 8/16 | `BNE $84:9B6D` | A nonzero weapon gate at +$30 skips this slot. |
| `84:9C52` / `021C52` | 8/16 | `ADC $0002,Y` | Add the two horizontal extents. |
| `84:9C5D` / `021C5D` | 8/16 | `ADC $0003,Y` | Add the two vertical extents. |
| `84:9CBA` / `021CBA` | 16/16 | `BCC $84:9D01` | C clear rejects excessive X separation before testing Y. |
| `84:9B68` / `021B68` | 8/16 | `BCC $84:9B6D` | Both axes must return C set to claim. |
| `84:9E12` / `021E12` | 16/16 | `STX $1F1E` | Save the accepted weapon record address from X. |
| `84:9E25` / `021E25` | 16/16 | `LDA $EF37,Y` | Read the relative damage-row offset at twice the receiver ID. |
| `84:9E29` / `021E29` | 16/16 | `ADC $0000` | Add the zero-extended weapon column. |
| `84:9E40` / `021E40` | 8/16 | `LDA $EF37,Y` | Read response through DB=$86. Negative selects the reflection path here. |
| `84:9E6E` / `021E6E` | 8/16 | `SBC $EF37,Y` | Subtract two for the exposed Rolling Shield hit. |
| `84:9E71` / `021E71` | 8/16 | `BMI $84:9E94` | N set handles overkill. |
| `84:9E73` / `021E73` | 8/16 | `BEQ $84:9E94` | Z set handles exact exhaustion. |
| `84:9E94` / `021E94` | 8/16 | `STZ $27` | Clamp the lethal result to zero before setting bit seven. |
| `84:9E9D` / `021E9D` | 8/16 | `STA $0001,X` | Write phase six to the lethal projectile. |
| `84:9EA2` / `021EA2` | 8/16 | `TSB $27` | Set the HP flag for the accepted damage result. |
| `88:CBE8` / `044BE8` | 8/8 | `BEQ $88:CC19` | Z set skips damage handling. |
| `88:CBEA` / `044BEA` | 8/8 | `BPL $88:CC0F` | N clear on nonzero result selects the nonlethal timer. |
| `88:CBEE` / `044BEE` | 8/8 | `STA $01` | Lethal result enters phase $12 and clears the action fields. |
| `88:CBF6` / `044BF6` | 8/8 | `STA $1F3F` | Set $1F3F to $80, then clear all four command bytes. |
| `88:CC05` / `044C05` | 8/8 | `INC $0BD8` | Increment X's local hold and then the global input lock. |
| `88:CC11` / `044C11` | 8/8 | `STA $35` | Write 60 to +$35 after a nonlethal hit. |
| `88:CC1E` / `044C1E` | 8/8 | `STA $35` | Decrement on this same visit. The first observed value is 59. |
| `88:CC26` / `044C26` | 8/8 | `TRB $11` | Clear bits $0E of +$11 when the decremented value is divisible by four. |
| `88:CC2D` / `044C2D` | 16/8 | `STA $20` | Restore $D793, the separate player-contact descriptor. |
| `80:D27E` / `00527E` | 8/8 | `JSL $819D5D` | Run the late player floor check after the actor scan. |

## Reproduction

```sh
python -B tools/parity/native_x1_wolf_damage.py --write
python -B tools/parity/test_x1_wolf_damage.py -v
```

Set `XSHARP_TEST_ROM_X1` to the approved private image and keep the
historical Git object available. Omit `--write` to check the page.
For the compiled test set `XSHARP_TEST_WOLF_DAMAGE_BUILD` to the
trusted .NET 9 XSharp.Tests output directory with portable symbols.
