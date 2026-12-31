# P01 · X2 USA · Burner, the first fall after release

**On display 368, keep horizontal speed `$0475` and charge 19,388
master clocks for the player.** The ordinary movement planner gives
the same 19 checked fields and 19,320 clocks. The missing 68 are in
the idle charge call. They recur on every display through 400.

The [historical movie review](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/docs/parity/cloud-reviews/movie-followup.md)
flagged the player image at 341. The [current Burner path](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2AirborneBurnerTask.cs#L108-L225)
at `654638a98` agrees there. The player keeps frame `19` hex,
countdown 2 and script `A51D` on 341. The carried flame already has
its first frame. X switches to frame `36` hex on 342.

## What to carry past admission 179

The [entrance test](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Tests/X2TeleportPlayerTests.cs#L304-L326)
stops Burner at display 367. The following checks isolate movement and
selection with the same gameplay assembly. They leave the controller
and stage owners in the complete engine clock open.

* Begin from the prior native player on 340. Release and carry the flame
  through 367. All 27 early costs, 19 player fields per visit and flame
  handler costs match. The flame check also covers active and charged
  counts, lifetime, damage gate and submitted image.
* For 368–400 the default [normal dispatch](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.cs#L80-L161)
  accepts 18 visits on 368–376 and 386–394. All 18 return the expected
  player fields but undercount by 68. The other 15 have a shoulder held.
  Reimporting an isolated snapshot on 395–400 additionally loses the
  manual dash marker. Carrying the projected state preserves it.
* A separate diagnostic keeps the player returned by the preceding step.
  Route the shoulder bits to [Select and FireWork](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2SpawnDispatch.cs#L42-L131).
  For movement alone omit the shoulders and the Jump edge on 398,
  retaining Jump held. The existing planner then agrees on all 33
  movement records. Adding the measured substitutions below reproduces
  every early cost. This is an offline composition of separate helpers.
* On 401 Fire requests an ordinary Crystal Hunter from selection 02.
  Both the isolated and carried controls enter [BeginSecondArm](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.Arm.cs#L189-L217)
  and reject this input. The old branch tests the Fire edge during mode
  54 before checking the selected special weapon. Keep this as a
  separate case. The late terrain planner still agrees on all 61
  costs, integer positions and contact masks given native inputs.

## Substitutions for these 33 visits

For each projected player cost, replace the ordinary 740 with the
selector cost, include the selected weapon's FireWork, and replace 900
with 968 for the `$08:9602` call. The three selector costs come from
the unmodified helper with the real inventory and preceding selection.
The [teleport charge helper](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2TeleportPlayer.cs#L140-L153)
already recognizes 968 in idle phase zero.

| Display | Offset before → after | Selector | FireWork | Add to projection | Descriptors | Units | Player palette requests |
|---|---|---:|---:|---:|---:|---:|---:|
| 377 | `10 → 0C` | 21,094 | 46 | 20,468 | 2 | 32 | 2 |
| 378 | `0C → 0C` | 740 | 46 | 114 | 0 | 0 | 0 |
| 379 | `0C → 00` | 11,404 | 0 | 10,732 | 0 | 0 | 1 |
| 395 | `00 → 02` | 23,100 | 0 | 22,428 | 4 | 32 | 2 |
| Other visits | unchanged | 740 | 0 | 68 | 0 | 0 | 0 |

The recording owns inventory indices 1, 4, 6, 8 and 10. A first
shoulder press steps back from 8 through the missing index 7 to 6.
The second edge with both shoulders held resets the index to zero.
Holding the pair causes no further reset. The next forward edge selects
index 1. The normal actor allocation on 401 observes that choice.

An independent CPU fixture holds the motion and timer inputs fixed.
With no arm upgrade, selection zero costs 900 for `$BBD1` and the
Burner costs 758 because it takes charge cancellation. With the arm
upgrade, both cost 968. Clearing only the dash marker in the falling
fixture leaves the result unchanged. The +68 correction is limited to
the measured arm, idle phase, unblocked controls and empty shot count.

## ROM path

Offsets use the unheadered X2 USA LoROM. For player work D=`09D8`,
DB=06, A8 and X8 unless specified. The even value at `+33` is the
weapon selection. `+35` counts actions and `+7D` counts charged
projectiles. Their extended lifetime includes the last invisible pass.

| Bus | File | Observed instruction and consequence |
|---|---|---|
| `08:B6E7` | `0436E7` | `LDA $35 / CMP $67 / BCS $B6E2` rejects a full selection. On 341 the first free weapon header is `$10D8`, ID `17`. The high energy byte `$1FC9` changes from `5C` to `5A`. |
| `02:B04C` | `01304C` | With D=`10D8`, `LDX $01` indexes the state words at `B051`. The initial visit writes `DE` to player `+A3`. State 0A survives the invisible pass on 366 and releases both counts on 367. |
| `08:AD01` | `042D01` | `INC $03 / LDA #$FF / STA $1D` preserves the lower Y rate byte. `LDA #$18 / STA $52` seeds the dash. The first decrement leaves 23. Underflow after 25 steps still includes horizontal motion. |
| `08:BA79` | `043A79` | `LDA $5E / BIT #$04` finds no support on 366 and selects mode 56. Steering out on 367 reaches `$9E0E TSB $87` with mask 04 and returns to mode 08. VX and VY are zero, air speed `+5C` remains 1,141. |
| `08:98AB` | `0418AB` | `LDA #$02 / STA $03 / LDA #$04 / BIT $87 / BNE $98BA`. `TRB $87` consumes bit 2. Request animation 4F and skip `JSR $BE74`. The fall uses the retained rate until 393. |
| `08:9602` | `041602` | `JSR $BBD1` visits `$BDDF` and `$BE18`. With `+7D=0` and `$1FD0 & 2` set, `$BBE0 BNE $BBE6` skips the special selection cancellation. `LDX $58 / JMP ($BC0D,X)` selects `BC19`. `LDA #$40 / BIT $37 / BEQ $BC25` takes the idle return. |
| `08:946D` | `04146D` | `JSR $BECC` consults mapped edges in `+36..+3B`. `$BF56` handles a new special, `$BF38` the return to zero. `$BF7D LDA $33 / LSR A / TAX / LDA $AF56,X / STA $67` caches the selected action limit. |
| `08:9D04` | `041D04` | `LDX $03 / BNE $9D45` skips initialization on later visits. On 394 `STA $1D` replaces only the high byte, changing VY from `FA40` to `FF40`. Motion uses the new horizontal speed 885. |
| `08:9D51` | `041D51` | `LDA $3B / BIT #$40` recognizes Fire on 401. `LDA #$13 / JSR $B6E7` precedes the normal dash step. The projectile ID is 07. `+35` increments and `+7D` stays zero. |

See the annotated [dash](../native-code/x2/x2-air-dash.md),
[arm and weapon limits](../native-code/x2/x2-weapon-slots.md),
[carried flame](../native-code/x2/x2-pool-f90d-17.md) and
[first selection](p01-moth-switch.md) for the shared code.

## Display and admission numbers

All three columns are intrinsic CPU master clocks. Early spans
`$00:CEA4–CEA8`, pool spans `CEA8–CEBD`, late spans `CF1A–CF1E`.
The pool costs 2,462 when empty. One active weapon adds 400 plus
its handler. Intervening owners, DMA and refresh are separate.
The mode, integer positions, signed 1/256 pixel rates (positive Y up)
and image/countdown come from the early return. Image is hexadecimal.

| Display | Admission | Early | Pool | Late | Mode/step | X, Y | VX, VY | Image, ticks |
|---:|---:|---:|---:|---:|---|---|---|---|
| 341 | 153 | 30,094 | 9,664 | 23,960 | `06/02` | 400, 825 | 885, -45 | `19`, 2 |
| 342 | 154 | 18,382 | 5,310 | 23,960 | `5E/01` | 404, 825 | 1141, -45 | `36`, 1 |
| 365 | 177 | 11,486 | 13,930 | 23,960 | `5E/01` | 507, 825 | 1141, -45 | `38`, 2 |
| 366 | 178 | 10,678 | 12,470 | 23,960 | `56/00` | 511, 825 | 1141, -45 | `38`, 2 |
| 367 | 179 | 15,956 | 3,406 | 13,674 | `08/00` | 511, 825 | 0, 0 | `36`, 2 |
| 368 | 180 | 19,388 | 2,462 | 23,960 | `08/02` | 515, 825 | 1141, -64 | `1B`, 3 |
| 369 | 181 | 13,744 | 2,462 | 23,960 | `08/02` | 520, 825 | 1141, -128 | `1B`, 2 |
| 376 | 188 | 13,744 | 2,462 | 23,884 | `08/02` | 551, 836 | 1141, -576 | `1B`, 3 |
| 377 | 189 | 34,144 | 2,462 | 23,884 | `08/02` | 556, 838 | 1141, -640 | `1B`, 2 |
| 378 | 190 | 13,814 | 2,462 | 23,884 | `08/02` | 560, 841 | 1141, -704 | `1B`, 1 |
| 379 | 191 | 25,226 | 2,462 | 23,884 | `08/02` | 564, 844 | 1141, -768 | `1B`, 4 |
| 390 | 202 | 13,776 | 2,462 | 23,884 | `08/02` | 614, 894 | 1141, -1472 | `1B`, 1 |
| 393 | 205 | 13,776 | 2,462 | 23,884 | `08/02` | 627, 911 | 1141, -1472 | `1B`, 2 |
| 394 | 206 | 42,218 | 2,462 | 23,960 | `54/01` | 630, 911 | 885, -192 | `36`, 1 |
| 395 | 207 | 39,084 | 2,462 | 23,960 | `54/01` | 634, 911 | 885, -192 | `37`, 1 |
| 398 | 210 | 12,052 | 2,462 | 23,960 | `54/01` | 644, 911 | 885, -192 | `38`, 1 |
| 400 | 212 | 12,188 | 2,462 | 23,960 | `54/01` | 651, 911 | 885, -192 | `38`, 1 |
| 401 | 213 | 22,938 | 9,862 | 23,960 | `54/01` | 655, 911 | 885, -192 | `3B`, 2 |

## Evidence and reproduction

The [receipt](p01-burner-recovery.json) checks 213 native displays
from 189 through 401. All 8 KiB of low WRAM per display, 5,538 common
callbacks and DMA requests agree with the paired reference. The full
paired recording has 24,357 callbacks. Local CPU controls independently
repeat 61 player, weapon pool and late terrain calls from each preceding
observation and the mapped input. On 341 the isolated control clears the
known particle latch between pools. The integrated replay handles the
intervening owners. A matching animation index alone cannot certify
the composed image, or resolve the historical host's full movie result.

Rows store display, early/pool/late clocks, selector and charge clocks,
delta from the projected movement (null on 401), mode, step, raw X/Y,
signed VX/VY, air speed, weapon, counter, charge phase, fall flags,
dash timer, image, countdown, script, active and charged counts,
weapon occupancy, routine, ID and `+30`. Inactive slots retain stale
bytes. Selector tuples store selection, descriptor count, units and
palette requests. Synthetic controls store total, selector, tail to
`947B`, charge, selection, descriptor count, units, palette requests,
integer X/Y, counter and phase.

```sh
cd tools/parity
python -B native_x2_burner_recovery.py --verify
python -B -m unittest test_x2_burner_recovery
python -B native_x2_burner_recovery.py --verify --rom
python -B native_x2_burner_recovery.py --verify --private "$PAIRED" \
  --reference-dir "$LOW_SERIES" --build "$TRUSTED_BUILD"
```

Use the approved local `XSHARP_TEST_ROM_X2`, paired Moth observations,
independent scene-memory series and a trusted Release build with portable
symbols. The control checks 23 source documents at `654638a98`.
The measured gameplay and shared builds use a `ce0f310a6` base
assembly with the same two checked charge source files. Use `--write`
with the private arguments to regenerate. Keep images, builds,
recordings and raw memory outside version control.
