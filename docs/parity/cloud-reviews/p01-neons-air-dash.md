# P01 · X2 USA · Neons, dash while the second arm shot is active

**Display 509 accepts a physical Dash press during the fall.** X moves
885 subpixels immediately. All three shot parts remain live on entry. The
first retires during the weapon scan on 521. Two outlast the dash. The
dispatch after timer zero still moves X, for **17 steps** in all. Steering consumes the first recovery visit on 526. Falling resumes
at dash speed on 527. The next enemy contact on 530 is outside this test.

## Where XSharp stops

The [previous report](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/x2-moth-interrupt-boundary.md#falling-while-the-second-arm-shot-is-still-active)
reaches 508. At the same boundary the
[planner](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.cs#L115-L154) in
`8a7af9301` accepts the retained shot in 508 and charges 12,936
master clocks. On 509 it sees `SecondArmInFlight`. Pressing Dash
invalidates `second` and does not satisfy `dashTap`. The generic
`shooting` guard then throws `Expected a single X2 dash shot during a rising jump.` before reading terrain.
Remove just that Dash press and both the planner and the CPU give
`08/02`, raw X/Y 189316/202503 and 12,936 clocks.

The later imports help bound the repair. [The importer](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Gameplay.X2/X2NormalGameplayClock.cs#L126-L140)
only keeps the airborne shot under specific gates. The
[second-shot predicate](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.cs#L29-L33)
requires `Active7E == 0`. The CPU sets bit 6 of that same byte during
the physical dash. Independent imports on 510–525 lose the predicate
and hit the air dash guard. The held button alone violates that guard,
and timer zero on entry to 525 also matters. Recovery and falling
imports on 526–529 reach the generic controls guard. All 21 exceptions
precede tile reads.

For implementation, track action bit 6 and live charged parts independently.
Preserve the manual hold and cancellation checks, the last step at timer zero,
and the move from `56/00` to `08/00`. Keep weapon retirement downstream of
the player pass. An extra direction edge is unnecessary here. Leave the
existing double-tap and stored-first-shot cases as separate controls.

## ROM path

The addresses below use LoROM offsets without a copier header. The
`$00:CEA4` call at `$004EA4` enters `$08:9428` at `$041428` with DB
`06`. It saves status and direct page, sets 8-bit A/X/Y and DP `$09D8`
and restores DP and status before returning to `$00:CEA8`. Player offsets
below are hexadecimal. The read-only test starts at 508 in `08/02` with
descriptor `B045`, velocity `+376/−557`, held `C100` and armor `6B`.
The only new press on 509 is `0080`. Fire and Right stay held, Jump is
released on 510. These are selected instructions on the observed path.

| SNES | ROM | Decoded operation and effect |
|---|---|---|
| `08:BB8D` | `043B8D` | `LDA $1F36 / BNE` skips on lock. `LDA $3A / BIT #$80 / BEQ` checks the physical edge. |
| `08:BBAA` | `043BAA` | With `+2C` nonnegative, `JSL $08:D673` probes both sides of `B045` at X ±14, Y +8, −1, −18. The clear path costs 16,592. `JSR $BB49` rejects ground dispatch for mode 08. |
| `08:BB65` | `043B65` | `LDA $1FD0 / BIT #$08` checks the boots. Modes 06 and 08 reach `REP #$20 / LDA $5C / CMP #$0375 / SEP #$20 / BEQ`. Equality prevents another air dash. |
| `08:BB84` | `043B84` | `JSL $08:D60C / BCS` checks the leading face, X +7 here, Y +8 then −10. With A8 and X16, `AND #$3F / CMP #$33` returns carry set on obstruction. The clear path costs 5,530. |
| `08:BBC9` | `043BC9` | `LDA #$40 / TSB $7E / JMP $BA6B`. `$C664` writes mode 54 and clears substate. |
| `08:962F` | `04162F` | `LDX $02 / JMP ($9634,X)` uses byte offsets. Pointers `$9688` and `$968A` select `$9D04` and `$9DD2`. |
| `08:9D08` | `041D08` | `INC $03 / LDA #$FF / STA $1D / STZ $75` writes the high velocity byte only. `FDD3` becomes `FFD3`, a dormant −45 while Y is fixed. |
| `08:9D21` | `041D21` | Load `10` into `+55` and `+52`. `REP #$20 / LDA #$0375 / STA $5C / BIT $68` preserves the unsigned speed and uses V for heading. `+1A` receives signed speed. Words `+20/+31` receive `B045/9609`. `SEP #$20` restores A8. |
| `08:C2ED` | `0442ED` | `BIT $7E / BVS $C2FC` selects physical hold. Opposite direction in `+37` or losing bit 7 in `+36` cancels before motion. |
| `08:9D70` | `041D70` | `JSR $C610` calls `$00:D9E3` for X. `DEC $52 / BMI $9D6D` uses N after movement. With ground clear `$BA79` selects mode 56 on underflow. |
| `08:9D77` | `041D77` | `BIT $0F / BVC` skips a small actor. Bit 6 from 511 selects `LDA #$02 / JSR $C232` on 512, reserving `$1858` with ID `0B` and parameter 02. |
| `08:9DD8` | `041DD8` | `REP #$20 / LDA #$A153 / STA $20 / STZ $1A / STZ $1C / SEP #$20` clears both velocities. `+5C` remains 885. `+4E` starts at 8. |
| `08:9E06` | `041E06` | `DEC $4E` leaves 7. `LDA $37 / BIT #$03 / BNE $9E0A` takes the steering exit. `LDA #$04 / TSB $87 / JMP $BA25` enters fall. |

## Measured visits

Positions are raw, with 256 units per pixel. Velocity Y is positive up.
The byte columns show hexadecimal values, except for the part count
`+35 = +7D` at the end of the sample. That count is still 3 at player
exit on 521. Player clocks include the 62-clock JSL. Elapsed adds the
40-clock refresh intervals between `CEA4` and `CEA8`. The separate weapon
column counts intrinsic work from `CEA8` to `CEBD` in this projection.
Reset all six priority counts `$E8..ED` between visits. The prior
observations show the drained queues. Carrying stale actors across
visits can saturate `$EC` on 520 and 521. At [`$00:D8EF`](../native-code/x2/x2-service-00d834.md)
that suppresses insertion into `$0800` and removes 172 clocks per call.

| Display | +02/03 | X | Y | VX | VY | +52 | +87 | Parts | Player | Elapsed | Weapons |
|---:|---|---:|---:|---:|---:|---|---|---:|---:|---:|---:|
| 509 | 54/01 | 189825 | 201882 | 885 | -45 | 0F | 00 | 3 | 41,410 | 42,650 | 18,268 |
| 510 | 54/01 | 190710 | 201882 | 885 | -45 | 0E | 00 | 3 | 15,916 | 16,396 | 14,804 |
| 511 | 54/01 | 191595 | 201882 | 885 | -45 | 0D | 00 | 3 | 11,818 | 12,178 | 18,192 |
| 512 | 54/01 | 192480 | 201882 | 885 | -45 | 0C | 00 | 3 | 16,948 | 17,468 | 18,192 |
| 513 | 54/01 | 193365 | 201882 | 885 | -45 | 0B | 00 | 3 | 11,244 | 11,604 | 14,934 |
| 514 | 54/01 | 194250 | 201882 | 885 | -45 | 0A | 00 | 3 | 11,926 | 12,286 | 18,192 |
| 515 | 54/01 | 195135 | 201882 | 885 | -45 | 09 | 00 | 3 | 11,244 | 11,564 | 18,300 |
| 516 | 54/01 | 196020 | 201882 | 885 | -45 | 08 | 00 | 3 | 11,926 | 12,286 | 14,804 |
| 517 | 54/01 | 196905 | 201882 | 885 | -45 | 07 | 00 | 3 | 11,244 | 11,564 | 17,644 |
| 518 | 54/01 | 197790 | 201882 | 885 | -45 | 06 | 00 | 3 | 11,926 | 12,286 | 14,588 |
| 519 | 54/01 | 198675 | 201882 | 885 | -45 | 05 | 00 | 3 | 11,244 | 11,564 | 10,920 |
| 520 | 54/01 | 199560 | 201882 | 885 | -45 | 04 | 00 | 3 | 11,926 | 12,286 | 8,544 |
| 521 | 54/01 | 200445 | 201882 | 885 | -45 | 03 | 00 | 2 | 11,244 | 11,604 | 7,210 |
| 522 | 54/01 | 201330 | 201882 | 885 | -45 | 02 | 00 | 2 | 11,926 | 12,286 | 5,628 |
| 523 | 54/01 | 202215 | 201882 | 885 | -45 | 01 | 00 | 2 | 11,244 | 11,564 | 4,180 |
| 524 | 54/01 | 203100 | 201882 | 885 | -45 | 00 | 00 | 2 | 11,926 | 12,286 | 4,448 |
| 525 | 56/00 | 203985 | 201882 | 885 | -45 | FF | 00 | 2 | 10,964 | 11,324 | 4,266 |
| 526 | 08/00 | 203985 | 201882 | 0 | 0 | FF | 04 | 2 | 15,980 | 16,460 | 4,266 |
| 527 | 08/02 | 204870 | 201946 | 885 | -64 | FF | 00 | 2 | 18,716 | 19,316 | 4,266 |
| 528 | 08/02 | 205755 | 202074 | 885 | -128 | FF | 00 | 2 | 12,936 | 13,296 | 4,266 |
| 529 | 08/02 | 206640 | 202266 | 885 | -192 | FF | 00 | 2 | 12,936 | 13,336 | 4,266 |

On 509 the player clock partitions at `08:947B`, `08:960B` and
`08:947E` into 5,512 + 1,584 + 28,456 + 5,858. The
[receipt](p01-neons-air-dash.json) gives offsets from `CEA4`, including
both probe spans. Its `atExit` and `after` vectors contain mode, substate,
X, Y, VX, VY, descriptor, timer, `+7E`, `+35`, `+7D`, `+87` and `+4E`.

## Controls and limits

* Two private runs agree on 31,396 callbacks for the full
  recording. For the selected visits, take `$7E:2000` and `$00:CE75` as
  timing anchors. Account for the 596-clock preamble, refresh phase and
  odd short scanline. All 105 predicted stamps at `CEA4`, `08:9428`,
  `08:946D`, `08:9470` and `CEA8` match.
* Only the native projection is continuous. Start from low WRAM after
  508 and stage 01 geometry, reset queues, update pad words and execute
  `CE75..CEBD` and `CF10..CF26`, endpoints excluded. Follow integer X
  minus 128 after the weapon pass with camera Y fixed at 682. All 192
  bytes at `$09D8`, all 192 at `$10D8` and both camera words match at
  every visit. Freezing the camera retires slot zero at 517. The omitted
  enemy and small actor scans, full level timing and rendering remain
  separate work. This evidence does not extend to X1 or X3.
* The 36 synthetic calls cross both headings, one to three occupied
  parts and initial VY −557, −256, −1, 0, 1 and 511. All preserve the
  low byte. Clear right and left cost 41,410 and 41,552. Missing boots,
  speed already 885 or material `3B` at either leading point reject entry.
  The same material at X +14, Y +8 still accepts after a shorter wide
  probe. Holding without steering consumes eight recovery visits. Releasing
  Dash or reversing on visit two cancels with timer 15.
* The managed controls import each prior sample afresh, using a clear
  terrain callback. The Release .NET 9 gameplay and shared sources are
  from `8a7af9301`, with a base XSharp reference from `ce0f310a6`.
  Replay checks the gameplay assembly against its portable symbols and
  eight source documents. This isolates the clock planner. No full engine
  run or graphics comparison is implied.

## Reproduction

Run `python -B tools/parity/native_x2_neons_dash.py --verify` offline.
With the project's approved `XSHARP_TEST_ROM_X2` append `--rom` for the
synthetic controls. Run `python -B -m unittest discover -s tools/parity -p test_x2_neons_dash.py`.
For a full replay append `--private PATH --reference-dir PATH --build PATH`
with the [Moth captures](p01-moth-workers.md) parent containing `MN`,
the independent scene directory parent and the trusted managed build.
Keep all three private. Use `--write` in place of `--verify` to regenerate.
