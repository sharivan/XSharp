# B306 · One charged shot can push Armadillo several times

Both the medium and full Buster shots trigger all eight counter
projectiles in this [R159](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r159-armadillo-charged-shot-absorption-b306)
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
| 79 | Medium | 13 | 14 | 13, 14, 15, 16 | 122 | -4 | -16 |
| 79 | Full | 10 | 13 | 10, 11, 12, 13 | 119 | -4 | -16 |
| 80 | Medium | 13 | 14 | 13, 14, 15 | 122 | -4 | -12 |
| 80 | Full | 10 | 14 | 10, 11, 12, 13 | 119 | -4 | -16 |
| 81 | Medium | 13 | 15 | 13, 14, 15 | 122 | -4 | -12 |
| 81 | Full | 10 | 14 | 10, 11, 12 | 119 | -4 | -12 |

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
| Medium | 13 | 40 / 40 | 1 / 0 | 2 | 2 / 2 | 2 / 2 | 0 / 0 |
| Medium | 14 | 14 / 40 | 2 / 0 | 2 | 0 / 2 | 2 / 4 | 0 / 0 |
| Medium | 15 | 14 / 40 | 2 / 0 | 2 | 0 / 2 | 1 / 5 | -2 / -2 |
| Medium | 16 | 14 / 40 | 2 / 0 | 2 | 0 / 0 | 0 / 4 | -4 / -4 |
| Full | 10 | 32 / 32 | 1 / 0 | 4 | 2 / 2 | 2 / 2 | 0 / 0 |
| Full | 11 | 14 / 32 | 2 / 0 | 4 | 0 / 2 | 2 / 4 | 0 / 0 |
| Full | 12 | 14 / 32 | 2 / 0 | 4 | 0 / 2 | 1 / 5 | -2 / -2 |
| Full | 13 | 14 / 32 | 2 / 0 | 4 | 0 / 2 | 0 / 6 | -4 / -4 |
| Full | 14 | 14 / 32 | 2 / 0 | 4 | 0 / 0 | 0 / 5 | -4 / -6 |

The ROM uses the same `$1228` weapon slot throughout. The shared contact
handler writes routine 4, substep 0 and `+$30=1` immediately. It stores
the contact in `+$33/+$35`. On the next update the selected weapon handler
moves to that point, (14,−3) here, and increments `+$30` again. The boss
sets up Counter with `+$37=$80`. The following two visits each spend a
tick from `+$3C` and move two pixels. No second reflection replenishes it.

The [XSharp receiver](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/Armadillo.cs#L260-L309) calls `weapon.Reflect()`
and clears the damage argument. Both [medium](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Weapons/BusterSemiCharged.cs#L261-L270)
and [full](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Weapons/BusterCharged.cs#L121-L130) switch to the exploding
state. The weapon's own `Damage` remains 2 or 4. Its slot retains zero
contact words and an open gate. [CanHit](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Weapons/Weapon.cs#L280-L287)
continues to allow hits while the boxes intersect. Every subsequent
[deflection](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs#L484-L496)
adds two ticks, even though only the first can start Counter.
[Push](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs#L465-L482) consumes
the extra ticks. [Fire](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/ArmadilloShot.cs#L28-L45) uses that moved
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
* In four other runs call [X1FullCharge.ReflectFrom](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Weapons/X1FullCharge.cs#L168-L193)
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
| `84:9EEE` / `021EEE` | 8/16 | `STA $0001,X` | Set shot routine to 4. X is $1228 on this path. |
| `84:9EF1` / `021EF1` | 8/16 | `STZ $0002,X` | Clear its substep. |
| `84:9EF7` / `021EF7` | 8/16 | `CMP #$1D` | Compare shot ID with the separate arm muzzle. |
| `84:9EFB` / `021EFB` | 8/16 | `INC $0030,X` | For each ID here, close the contact gate immediately. |
| `84:9ED3` / `021ED3` | 16/16 | `STA $0033,X` | Retain the horizontal contact word on return from the response. |
| `84:9ED9` / `021ED9` | 16/16 | `STA $0035,X` | Retain the vertical word. |
| `84:9EE1` / `021EE1` | 8/8 | `SEP #$40` | Signal reflection in V. |
| `83:B32E` / `01B32E` | 8/8 | `BVC $83:B35A` | V set takes the fallthrough. D now selects $0E68. |
| `83:B333` / `01B333` | 8/8 | `ADC #$02` | Add two to the old push budget after CLC. |
| `83:B335` / `01B335` | 8/8 | `STA $3C` | Save the byte on the boss. |
| `83:B33D` / `01B33D` | 8/8 | `LSR A` | Shift bit 0 of guard flags into carry. |
| `83:B33E` / `01B33E` | 8/8 | `BCS $83:B343` | Only a live guard proceeds to the weapon column checks. |
| `83:B354` / `01B354` | 8/8 | `STA $02` | Store state 6 on the accepted charge path. |
| `81:A39B` / `00A39B` | 16/16 | `LDA $33` | Medium response, D now selects $1228. Reload contact X. |
| `81:A39D` / `00A39D` | 16/16 | `STA $05` | Replace shot X. |
| `81:A3A1` / `00A3A1` | 16/16 | `STA $08` | Replace shot Y from +$35. |
| `81:A3A9` / `00A3A9` | 8/8 | `INC $30` | Advance the gate from 1 to 2. |
| `83:8D48` / `018D48` | 16/16 | `LDA $33` | Full response. Reload contact X. |
| `83:8D4A` / `018D4A` | 16/16 | `STA $05` | Replace shot X. |
| `83:8D4E` / `018D4E` | 16/16 | `STA $08` | Replace shot Y from +$35. |
| `83:8D56` / `018D56` | 8/8 | `INC $30` | Advance the same gate. |
| `83:B79C` / `01B79C` | 8/8 | `STA $37` | Counter setup writes $80 over the guard flags. |
| `83:B7A5` / `01B7A5` | 8/8 | `JSR $BAAA` | Counter continuation calls the push helper. |
| `83:BAAE` / `01BAAE` | 8/8 | `DEC $3C` | Spend a tick when the byte is nonzero. |
| `83:BAB3` / `01BAB3` | 8/8 | `ASL A` | Second shift moves facing bit 6 into carry. |
| `83:BAB6` / `01BAB6` | 16/8 | `LDA #$0002` | Select +2 with carry clear. |
| `83:BABB` / `01BABB` | 16/8 | `LDA #$FFFE` | Replace with −2 for carry set. |
| `83:BAC1` / `01BAC1` | 16/8 | `STA $05` | Commit the new boss X after CLC and ADC. |
| `83:B7D7` / `01B7D7` | 8/8 | `LDA #$08` | Start eight allocations at the pose marker. |
| `83:B7DB` / `01B7DB` | 8/8 | `JSL $828358` | First allocation. The seven loop calls use 8/16. |
| `83:B7EB` / `01B7EB` | 8/16 | `STA $000B,X` | Write the remaining count as the variant. |
| `83:B7F5` / `01B7F5` | 16/16 | `STA $0005,X` | Copy the boss X into the shot. |
| `83:B7FA` / `01B7FA` | 16/16 | `STA $0008,X` | Copy the boss Y into the shot. |
| `83:B801` / `01B801` | 8/16 | `BNE $83:B7DB` | Retry with wide indices until +$3D reaches zero. |

## Method and limits

X1 USA 1.0 SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. The 32 native runs
cover 2136 visits. Fork stage `03` at
visit 425 in Wait (5190,2717) or `0B` at 456 in Volley (326,669).
Center the camera on the boss. Keep a fixed player and seed `$0BA6`
with 4 or 3. Start from the firing request, run the player weapon and
trail sweeps, then the first boss. Read the shot before that actor
and check the eight allocated origins before projectile movement.

The [compiled fixture](../../../tools/parity/managed_x1_armadillo_rebound.py)
uses the trusted .NET 9 Release test directory at `ce0f310a6cdcdf87e155493f6df2f85840e8997f`.
It verifies the loaded assemblies against their portable PDBs and
34 source documents. Against `8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b` the
boss base adds an X3 property. Player.cs and PlayerGunOrigin.cs differ
elsewhere. The checks compare the actual firing methods, X1 gun anchor
and firing origin blocks in those two files. Other checked files match.

Set the equivalent controller phase and origin (128,112) in a fresh
headless engine per run. Use the strict X1 player and Buster profiles
and the [standing factories](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Player.cs#L3925-L3962) with
the [charged flag](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/PlayerX1BusterCharge.cs#L98-L112).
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

The 3588 compiled records, including twelve
intervention runs, have SHA-256 `456deaf763702e96f53ec013f631fff4fddc97c9f0a8402ee3e826f33ece2bc5`.
