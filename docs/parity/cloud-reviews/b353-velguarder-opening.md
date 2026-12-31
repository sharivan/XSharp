# X1 B353 · Velguarder takes the first health bar

[Field request R206](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r206-x1-final-encounter-b353)
covers all three stage 12 encounters. This check connects the [parent $65](../native-code/x1/x1-actor-65.md)
to [Velguarder $26](../native-code/x1/x1-actor-26.md) from the sealed shaft through the first
weapon claim. **The first descent ends in a separate playable boss fight.** Sigma waits off screen
in phase 6, still occupying a regular slot. The child owns the first health bar, switches
its collision descriptor for the leap and selects the first damage reaction.

## Two allocations and two independent delays

The kind-3 row at `85:A576` / `02A576` places $65 at (128,176). The fixture starts at t50
with +$01/$02 = 2/6 and +$33 = 60 after the [shaft test](../../../tools/parity/test_x1_sigma_handoff.py)
reaches t49. It seeds this boundary independently with player state $3A, stage 12 foreground
changes 0 and 1 applied, X held at (128,176) with 16 HP, and the room flags in `room()`.
Each t sets the low byte of $0B9C and executes the regular then small scans from
`80:D267` / `005267` up to `80:D2A0` / `0052A0`. DB is $86. D identifies the current record.

* t109 allocates a small $3E record at $1928. The parent's +$0C and the helper's +$0C point to one
  another. At t110 the parent stores a separate regular $26 pointer at +$20. Starting positions
  are (208,−18) and (192,−1). The child counts its own sixteen visits before installing six
  contact damage, 32 HP and the `86:CD11` / `034D11` descriptor.
* The two Y values stay 17 pixels apart over runs of 12 through 1 downward steps, with a rewind
  between runs. At t199 the pair rests at Y=174/191. The t200 message sets $1F2C=$80.
  The first available acknowledgement at t201 sets +$33=14 and velocity $1000.
  Only Sigma rises, moving 16 pixels on each of t202–215 and ending at Y=−50.
* Both pools were also filled with inert $0100 headers. At t109 the small allocation failed
  and +$33 returned to 1. Freeing only `1CE8` for t110 allowed
  the helper to start. The regular attempts on t111 and t112 left +$20 zero. Freeing only
  `11E8` for t113 produced the dog with +$35 already at 15.

## The first vulnerable visit depends on two clocks

Held means additional complete visits with $1F2C still negative. The fixture clears the
request directly on the next visit. The numbers below count actor scans in this setup.

| Parent → child | Held | Countdown / init | Signal / sequence | $1F0E set | HP 1 / 32 | Phase 4 | First resolver |
|---|---:|---:|---:|---:|---:|---:|---:|
| `0E68` → `0EA8` | 0 | 110 / 125 | 215 / 215 | 296 | 297 / 359 | 361 | 362 |
| `0EA8` → `0E68` | 0 | 111 / 126 | 215 / 216 | 297 | 299 / 361 | 363 | 364 |
| `0E68` → `0EA8` | 1 | 110 / 125 | 216 / 216 | 297 | 299 / 361 | 363 | 364 |
| `0E68` → `0EA8` | 2 | 110 / 125 | 217 / 217 | 298 | 299 / 361 | 363 | 364 |

In the first row the parent clears the player action and the dog puts X in $1E in the same
scan. With the earlier child slot the signal arrives after its turn and X stays in action zero
until the next scan. The child tests +$0F before advancing its sequence. The terminal bit
appears at t295 and t296 copies the child's D to $1F0E, clears +$27 and selects step 4.
The first odd visit strictly after publication starts filling. Thirty-two writes give $81…$A0.
The **next odd visit** selects phase 4, clears the player action and leaves $A0 intact.
Only the following scan executes the attack. A one-scan delay can therefore cost two scans,
and a second delay can cost nothing more.

## First attack and adjacent controls

With X at (128,176) and no shot, the first action installs inner step 2, VX=$FA00,
upward VY=$0550 and descriptor `86:CD1B` / `034D1B` before the weapon resolver.
+$28 becomes $0A and the unconditional +$38 decrement changes zero to $FF.
The resolver leaves HP at $20 here.

The 26 one-visit forks use the native player-weapon dispatcher at `80:D439` / `005439`
on slot $1228. Hold the boss clock while the right-facing weapon reaches its stated age.
The launch anchor is (176+dx,188), the weapon origin (192+dx,185) and the dog (192,191).
For each selector the ready centered weapon sees no resolver on t361. On t362 the center and
both listed extremes hit and one pixel farther on each side misses. For $02 and $03 one fewer
weapon pass leaves +$30 at 2 and misses even at center. The reported bounds are horizontal
samples at this one Y. They do not specify a full collision envelope.

| Selector | Weapon passes | Hit dx at both edges | Raw +$27 | Action / step | +$38 after hit |
|---|---:|---:|---|---|---:|
| `00` | 1 | -20 / +20 | `9F` | `00/02` | 23 |
| `01` | 1 | -25 / +25 | `9E` | `00/02` | 23 |
| `02` | 7 | -25 / +25 | `9D` | `0C/00` | 33 |
| `03` | 2 | -25 / +25 | `9D` | `0C/00` | 33 |

A claim publishes $1228 at $1F1E and the column at $1F1D. The surviving-hit path loads 24.
Columns $02 and $03 additionally latch +$3C, replace the action with $0C and load 34.
The decrement in the very same visit explains 23 and 33.

## Executed instructions

| SNES bus / headerless ROM | A / index bits | Instruction | Effect |
|---|---|---|---|
| `88:C447` / `044447` | 8/8 | `DEC $33` | Count the first post-seal visit immediately. |
| `88:C44F` / `04444F` | 8/16 | `BNE $88:C488` | Z clear means no free $20-byte record. Retry with +$33 restored to one. |
| `88:C45E` / `04445E` | 16/16 | `STA $000C,X` | TDC supplied the parent for the small helper's +$0C. |
| `88:C49C` / `04449C` | 8/16 | `BNE $88:C4CE` | The independent regular-slot failure leaves phase 4 step 0 intact. |
| `88:C4B4` / `0444B4` | 16/16 | `STX $20` | Retain the new $26 slot, separate from the helper. |
| `88:C4F4` / `0444F4` | 16/16 | `STA $0008,X` | Each rewind retains the child's 17-pixel offset. |
| `88:C532` / `044532` | 16/16 | `STA $0008,X` | Forward motion also couples the integer Y fields. |
| `88:C53E` / `04453E` | 8/8 | `BMI $88:C551` | Hold while the request byte is negative. |
| `88:C565` / `044565` | 8/8 | `STA $1F3F` | Signal only after the last upward move. |
| `82:C84A` / `01484A` | 8/8 | `DEC $35` | Sixteen becomes fifteen on the initial $26 dispatch. |
| `82:C89D` / `01489D` | 8/8 | `BEQ $82:C8B3` | A later slot can see the new signal during the same walk. |
| `82:C8B6` / `0148B6` | 8/8 | `BMI $82:C8BF` | Bit 7 of +$0F is tested before the next animation advance. |
| `82:C8C2` / `0148C2` | 16/8 | `STA $1F0E` | TDC names the dog as the source for the health bar. |
| `82:C8D8` / `0148D8` | 8/8 | `BCC $82:C907` | LSR exposes bit 0 of $0B9C in C. Skip even visits. |
| `82:C8E0` / `0148E0` | 8/8 | `BEQ $82:C8F0` | Z after masking to seven bits and comparing to 32 starts combat. |
| `82:C90E` / `01490E` | 8/8 | `JSR ($C9A6,X)` | Dispatch the action before any weapon check. |
| `82:CA46` / `014A46` | 16/8 | `STA $20` | Swap descriptor on the first leap. |
| `82:C923` / `014923` | 8/8 | `JSL $849B43` | Run the weapon resolver using the new descriptor. |
| `82:C985` / `014985` | 8/8 | `STA $02` | Qualifying reaction with +$3C clear takes priority over the leap. |
| `82:C99B` / `01499B` | 8/8 | `DEC $38` | Count the hit visit, even if the timer was just loaded. |

## Engine handoff and scope

At [8a7af9301](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/BaseEngine.cs#L5230), selector $65 creates
[JediSigma](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs#L394). That class uses a 14-step pre-introduction at 16 pixels per
step and an (80,−1) origin adjustment. Its next introduction requests its own health fill at
counter 78+32. The [Velguarder class](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Velguarder/Velguarder.cs) has an empty body. The inspected path
does not create the separate recipient demonstrated here. Preserve the parent across the
child's lifetime and keep the first bar on $26 until the defeat handoff. This comparison
checks source only. It makes no assertion about rendered positions or the host frame clock.

This is an X1 USA project-revision probe. No frame equivalence to a movie, X2 or X3 is
assumed. The text service's completion, player decisions, presentation, audio, interrupts and
other scheduler tasks are outside the measurement. The fixture resets request counters,
skips intermediate work with $1F19 and stubs the service at `80:87A2` / `0007A2`.
Later attacks, defeat and the next health bar require separate checks. No new ROM byte
coverage or complete behavioral parity is claimed.

With `XSHARP_TEST_ROM_X1` pointing to the private project image, run

```sh
python -B tools/parity/native_x1_velguarder_opening.py --check-host --write
python -B tools/parity/test_x1_velguarder_opening.py -v
```

Omit `--write` to compare the generated page. The optional source check needs the pinned Git object.
