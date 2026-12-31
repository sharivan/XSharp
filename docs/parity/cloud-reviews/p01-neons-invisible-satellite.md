# P01 · X2 USA · Neons, a hidden satellite breaks the support

**The second charged shot can hit after it disappears.** The right
satellite stops moving at (942, 814) on display 522. It breaks the
Hanged Reploid's support on 530 while its weapon slot is still active.
The hit restarts a 30-visit trail timer and delays slot retirement
from 554 to 562. The eight-point body survives. This explains the
next weapon difference after [the air dash](p01-neons-air-dash.md).

## Update to the player comparison

The earlier dash result applies to `8a7af9301`. At `654638a98`
the [newer integrated check](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/docs/parity/x2-moth-interrupt-boundary.md#disk-boy-raises-the-shield-during-the-landing-exit)
reaches 514. The 515 landing marker belongs to the older body at `$0D98`.
The contact here involves a later spawn at `$0D58`.

Repeating the [planner](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.cs#L116-L161)
on individual imported states with clear terrain gives the native
mode, substate, X/Y and intrinsic clocks for 509–524 and 527–529.
On 509 it reads nine tiles and charges 41,410 clocks. On 525 the
air dash guard still rejects the input before reading a tile. The
timer starts at zero and the CPU moves once more. On 526 the general
controls guard rejects `56/00` before the steered recovery. These are
independent calls. The intervening actor and weapon tasks still need
to agree before the integrated route can reach these displays.

## Which layer needs work

* At `654638a98` the [low-level controller](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharpShared/Engine/Players/X2/X2ArmBusterControl.cs#L28-L34)
  already lets an invisible satellite in routine `0A` deal damage.
  From the core launch at (729, 795), feed the native pre-scroll
  camera and the two blocked visits, then explicitly call `Hit(true)`
  after the weapon update on 530. The [trail logic](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharpShared/Engine/Players/X2/X2ArmBusterControl.cs#L175-L229)
  reproduces all **243 selected slot vectors** across 81 displays,
  including inactive slots. The [contact helper](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharpShared/Engine/Players/X2/X2BusterControl.cs#L126-L140)
  agrees on (934, 814). This test supplies the lethal notification.
* The [airborne task](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2AirborneBusterTask.cs#L144-L157)
  requires visible routine 2, state 0. On this route the first
  incompatible weapon state appears on 517, when
  the other satellite leaves visibility. In two direct calls to
  [`X2ContactBox.WeaponScan`](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2ContactBox.cs#L32-L61)
  on 530, real submission flags give `Expected the ordered first charged arm shot.`
  Forcing both flags true gives `Contact requires an impact handler.`
* Keep the occupied slots in address order through trail retirement.
  Submit graphics separately. Process geometry when the target is
  enabled and the weapon mask is zero. Notify the matching satellite
  after that pass. Use ten damage for this weapon and target type.
  [The earlier charged contact](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/docs/parity/x2-moth-interrupt-boundary.md#charged-release-and-two-lethal-contacts-30-december)
  uses eight damage on a different projectile.

## What reaches the receiver

The arm release on 483 allocates core `$10D8`, variant 2 at `$1118`
and variant 1 at `$1158`. Displays 484 and 491 are blocked. The first
satellite reaches X 925 with camera X 637 on 517. The core loses
visibility on 519 and retires on 521. The last satellite reaches
X 942 with camera X 654 on 522. Both satellites hit the exclusive
right cutoff X − camera X = 288. The camera keeps advancing, so the
stationary coordinates can later be inside the screen. The drain
routine keeps the visibility byte clear.

Slot `$0D58` receives event ID `11` on 527. Display 529 supplies the
visibility used on 530. With DBR `06` and D `0D58`, `$00:D211` clears
bit 7 of `+0E`, leaving `01`. The weapon scan uses the remaining value.
The support center is (929, 814) with half-size (6, 15). Both satellites
have half-size (8, 8). The first is at (925, 784), outside vertically
by seven pixels. The second has horizontal distance 13, within the
inclusive 14. Its overlap depth is 6 + 8 − 13 + 1 = 2. Subtracting
half from the receiver's right edge gives X 934. The deeper vertical
overlap selects the weapon's Y.

Selected instructions follow, using unheadered LoROM offsets. Values
with a dollar sign or in code spans are hexadecimal unless labeled.

| SNES | ROM | Operation and evidence |
|---|---|---|
| `01:BE9A` | `00BE9A` | `REP #$30 / LDA $0F / AND #$007F / TAX`. `LDA $38 / CLC / ADC $C308,X / STA $05` moves X from 928 to 929 before checking contacts. |
| `01:BEE4` | `00BEE4` | `LDA #$01 / STA $27 / LDA #$00 / JSR $C298`. Horizontal separation 119 reaches the one-point support scan. |
| `01:C298` | `00C298` | `REP #$30 / AND #$00FF / TAX / LDA $C2D8,X / STA $20`. Bank 06 words at `C2D8` and `C2DE` select `C2E0` for support and `C2FE` for body. `SEP #$20` restores A8, X/Y stay 16-bit. |
| `01:C2A5` | `00C2A5` | `JSL $08:D79A`. Health, receiver mask and previous visibility gate the search. `LDX #$10D8` starts nine slots of 64 bytes. `LDA $0000,X` and `LDA $0030,X` test occupancy and mask. The hidden `BA51` satellite qualifies. |
| `08:D7BB` | `0457BB` | `JSL $08:D865 / BCC` continues after the first miss. On carry set `JMP $DA9B`. The [overlap helper](../native-code/x2/x2-service-08d865.md) runs a third time for the contact point. |
| `08:DAB2` | `045AB2` | Type byte `+28 = 02` indexes `$06:F3A8`. Word `00FE` plus weapon ID `1D` gives `011B`. `LDA $F3A4,Y` reads `0A` from `$06:F4BF`. |
| `08:DB02` | `045B02` | `SBC $F3A4,Y / BMI $DB28`. One minus ten leaves `F7`. `STZ $27` clears health, `LDA #$06 / STA $0001,X` posts the lethal routine and `TSB $27` sets the hit bit. |
| `08:DB5D` | `045B5D` | `JSL $08:E191` [computes impact](../native-code/x2/x2-shared-08e191.md). `REP #$20` and `STA $0033,X / STA $0035,X` copy the two words to `$118B/$118D`. |
| `01:BF1F` | `00BF1F` | The nonzero result selects action 04 and clears step. On 531 `$BF71` loads `C2FE`, `$C2AC` clears linked slot `$1858` and `+36`, then `$BF81` restores health 8 and step 02. |
| `2A:C2FA` | `1542FA` | With D `1158` and 8-bit A/X/Y, `LDX $01 / JMP ($C2FF,X)` selects `C399` for routine 06 and `C402` for 0A. |
| `2A:C399` | `154399` | On 531 `LDA #$02 / STA $01 / STZ $30` resumes. `LDA $0E` sees zero and immediately replaces routine with 0A and step with 00. No decrement. |
| `2A:C402` | `154402` | On 532 `INC $02 / LDA #$1E / STA $38`. With DBR temporarily 7F and A16, `LDY $3D / LDA #$FFFF / STA ($39),Y` marks `$7F:B858`. Later visits add 8 to byte `+3D` then `DEC $38`. |

## Timing and controls

All visit numbers are displays. The table uses hexadecimal for modes,
descriptor, HP, routine and cursor. Counts and clocks are decimal.
Weapons covers `$00:CEA8..CEBD`. Search is the nested `$01:C2A5..C2A9`
interval of the subsequent enemy pass, with zero for no call. Both
use intrinsic master clocks. The [receipt](p01-neons-invisible-satellite.json)
includes the complete 527–563 sequence. Each row records display,
both costs, receiver occupancy, action, step, X, Y, descriptor and HP,
then weapon routine, step, timer, cursor and active count. Each
`marks` entry records PC, clocks since `01:C2A5` and register X.
The synthetic case vectors record cost, overlap calls, receiver HP,
both routines, mask and impact X/Y. The drain vectors record display,
cost, both occupancies, routine, step, timer, cursor and both counts.

| Display | +02/03 | Y | +20 | +27 | $1158 +01/02 | Timer | Cursor | Parts | Weapons | Search |
|---:|---|---:|---|---|---|---:|---|---:|---:|---:|
| 528 | 00/00 | 848 | C2F4 | 01 | 0A/01 | 26 | 48 | 2 | 4,266 | 0 |
| 529 | 02/00 | 848 | C2F4 | 01 | 0A/01 | 25 | 50 | 2 | 4,266 | 0 |
| 530 | 04/00 | 848 | C2E0 | 80 | 06/01 | 24 | 58 | 2 | 4,266 | 13,278 |
| 531 | 04/02 | 848 | C2FE | 08 | 0A/00 | 24 | 58 | 2 | 4,256 | 8,416 |
| 532 | 04/02 | 848 | C2FE | 08 | 0A/01 | 30 | 58 | 2 | 4,448 | 8,416 |
| 533 | 04/02 | 849 | C2FE | 08 | 0A/01 | 29 | 60 | 2 | 4,266 | 8,416 |
| 548 | 04/02 | 886 | C2FE | 08 | 0A/01 | 14 | D8 | 2 | 4,266 | 8,416 |
| 549 | 04/02 | 891 | C2FE | 08 | 0A/01 | 13 | E0 | 1 | 4,580 | 5,328 |
| 554 | 04/02 | 917 | C2FE | 08 | 0A/01 | 8 | 08 | 1 | 3,364 | 5,328 |
| 555 | 04/02 | 923 | C2FE | 08 | 0A/01 | 7 | 10 | 1 | 3,364 | 356 |
| 557 | 04/04 | 927 | C2FE | 08 | 0A/01 | 5 | 20 | 1 | 3,364 | 356 |
| 561 | 04/04 | 927 | C2FE | 08 | 0A/01 | 1 | 40 | 1 | 3,364 | 356 |
| 562 | 04/04 | 927 | C2FE | 08 | 00/00 | 0 | 48 | 0 | 3,678 | 356 |
| 563 | 04/04 | 927 | C2FE | 08 | 00/00 | 0 | 48 | 0 | 2,462 | 356 |

* Removing the first satellite takes 3,106 clocks off the 13,278-clock
  hit. When both overlap, the lower slot takes the notification.
  Changing only satellite visibility to `81` leaves the original result
  intact. A nonzero mask on the second satellite prevents the hit.
  Hiding the receiver cuts search to 356.
* Synthetic support health 9, 10 and 11 yields overkill, exact depletion
  and a surviving point. The last case returns `81` and posts routine 08
  with mask 01. The axis tests still hit at X 943 or Y 837 and miss one
  pixel farther out. These are controlled changes to private RAM.
* With the hit removed, the remaining timer is 24 after 530, hence
  retirement on 554. With the hit, the timer restarts on 532 and
  expires on 562. The other slot always retires on 549. The isolated
  weapon pass reproduces the full replay's 33 costs and both counters
  `+35/+7D` on every visit from 531 through 563.

## Reproduction and scope

Start the [complete route](p01-moth-full.md) at the private recording's
initial state and retain the task clocks and high WRAM. From 189 through
563, all 375 low WRAM samples of 8,192 bytes, DMA requests and
13,966 ordinary callback records agree. The paired collection has
31,396 callbacks including weapon hooks over the longer recording.
The 42 player and weapon costs in the preceding dash report also agree
with this full replay. The managed comparison checks both assemblies,
their symbols and fourteen distinct source documents at `654638a98`.
The Release .NET 9 build uses the base XSharp reference from `ce0f310a6`.
Each live vector compares occupancy, routine, step, raw X/Y, signed VX/VY,
visibility, mask, pattern index, timer and cursor. An empty slot compares
only occupancy. Rendering, live engine scheduling and other games remain
outside this comparison.

Run `python -B tools/parity/native_x2_neons_impact.py --verify` offline
or append `--rom` for the synthetic cases with `XSHARP_TEST_ROM_X2`.
Run `python -B -m unittest discover -s tools/parity -p test_x2_neons_impact.py`.
To replay the recording, append `--private PATH --reference-dir PATH --build PATH`
with the same private captures as [the dash control](p01-neons-air-dash.md)
and the newer gameplay build at `654638a98`.
Switch `--verify` to `--write` for regeneration. Keep all recordings,
states, assemblies and memory dumps outside Git.
