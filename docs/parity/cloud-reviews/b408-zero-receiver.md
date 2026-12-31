# B408. Zero's ordinary impact and retreat use different HP tests in X2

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
| 00 | 32 | 00/0 | 1A | 2A | 00/VZ | 20 | 4 | 2/0A | 32 | 0/0 |
| 01 | 32 | 00/0 | 1A | 20 | 01/– | 9F | 8 | 2/00 | 31 | 1/59 |
| 0E | 32 | 00/0 | 1A | 20 | 01/– | 9E | 8 | 2/00 | 30 | 1/59 |
| 01 | 3 | 00/0 | 1A | 20 | 01/– | 82 | 8 | 2/00 | 2 | 1/59 |
| 01 | 2 | 00/0 | 1A | 20 | 01/– | 81 | 8 | 8/00 | 1 | 1/0 |
| 01 | 1 | 00/0 | 1A | – | FF/N | 80 | 6 | 8/00 | 1 | 1/0 |
| 0E | 3 | 00/0 | 1A | 20 | 01/– | 81 | 8 | 8/00 | 1 | 1/0 |
| 0E | 2 | 00/0 | 1A | – | FF/N | 80 | 6 | 8/00 | 1 | 1/0 |
| 0E | 1 | 00/0 | 1A | – | FF/N | 80 | 6 | 8/00 | 1 | 1/0 |
| 01 | 32 | 00/10 | 05 | 20 | 00/Z | A0 | 8 | 2/00 | 32 | 0/9 |
| 01 | 32 | 0A/10 | 00 | 2A | 00/VZ | 20 | 4 | 2/0A | 32 | 0/9 |

A separate control sets player HP to zero. It returns A = 0
and Z set, keeps the weapon in mode 2, leaves Zero at 32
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
| 1A | `06:F3D8` | `03A9` | `06:F74D` | `03774D` | `01` × 7, `02` × 2, `07` × 1, `10` × 1, `7F` × 1, `80` × 26 |
| 05 | `06:F3AE` | `008C` | `06:F430` | `037430` | `00` × 35, `01` × 1, `08` × 1, `80` × 1 |
| 00 | `06:F3A4` | `00B2` | `06:F456` | `037456` | `80` × 38 |

In 684 additional controls the CPU first admits an ID 01 launch.
At `$08:DA9B` the observer substitutes the weapon column at `$10E2`
for all 38 columns, three rows and starting HP 32, 17, 16, 3, 2 and 1.
This isolates the table and response after contact. It does not establish
that every weapon can reach the same contact geometry. The matrix has
390 requests for `$2A`, 266 for `$20` and 24 for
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
| `29:BD15` | `14BD15` | 8/8 | `JSL $08D79A` | Scan the player weapon pool from $10D8. |
| `08:DAB9` | `045AB9` | 16/16 | `LDA $F3A4,Y` | Fetch the row displacement with Y equal to twice the row. |
| `08:DAD4` | `045AD4` | 8/16 | `LDA $F3A4,Y` | Fetch the byte for the weapon column. |
| `08:DB9E` | `045B9E` | 8/16 | `JSL $00851E` | Special response $80 issues $2A. |
| `08:DAE9` | `045AE9` | 8/16 | `STZ $0004` | Value zero suppresses the result byte. Continue into the subtraction. |
| `08:DAF9` | `045AF9` | 8/16 | `JSL $00851E` | Columns $19/$1A on the direct path issue $34 first. |
| `08:DB02` | `045B02` | 8/16 | `SBC $F3A4,Y` | Subtract the cell from HP masked with $7F, with carry set. |
| `08:DB05` | `045B05` | 8/16 | `BMI $08:DB28` | Skip $20 if the result is negative. |
| `08:DB07` | `045B07` | 8/16 | `BEQ $08:DB28` | Also skip $20 on equality. |
| `08:DB0B` | `045B0B` | 8/16 | `LDA #$20` | Select the ordinary command for positive remaining HP. |
| `08:DB0D` | `045B0D` | 8/16 | `JSL $00851E` | Publish with the actor still in D. |
| `08:DB36` | `045B36` | 8/16 | `TSB $27` | Set bit 7 of HP after the direct response. |
| `29:BD19` | `14BD19` | 8/8 | `BVC $29:BD3A` | V set goes to guard before any Z test. |
| `29:BD3A` | `14BD3A` | 8/8 | `BEQ $29:BD4A` | If Z is set, bypass the damage latch and threshold. |
| `29:BD42` | `14BD42` | 8/8 | `CMP #$02` | Compare the low seven bits with two. |
| `29:BD44` | `14BD44` | 8/8 | `BMI $29:BD52` | Enter the retreat path for zero or one. |
| `29:BD5D` | `14BD5D` | 8/8 | `STA $27` | Force HP to one after the receiver has returned. |

## Engine handoff

At `12d90e3ea87b48a14846a9298e24379a6834dbf2` the body calls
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
