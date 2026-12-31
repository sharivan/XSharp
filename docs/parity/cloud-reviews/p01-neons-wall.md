# P01 · X2 USA · Neons, three wall kicks after the second arm shot

**Keep the old side contact for the jump test on 561.** X lands against
the right wall on 560. On the next visit he kicks directly out of the
fall with `+2B=01`. The earlier kick on 539 and the boosted one on 589
start from a slide. The three paths converge at `$08:BA47`.

These are isolated checks following the [manual dash](p01-neons-air-dash.md)
and the [hidden projectile hit](p01-neons-invisible-satellite.md). They
do not move the [continuous engine boundary](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/docs/parity/x2-moth-interrupt-boundary.md)
past the [Reploid on 515](p01-neons-reploid.md).

## Where the clock can reuse existing work

At `654638a98` the 74 calls from 530 to 603 have three distinct outcomes.

* [Late terrain](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2LatePlayerWorkPlanner.cs#L19-L56) agrees on
  **74/74** costs, X, Y and contacts given the native pre-terrain state.
  All wall snaps use integer X 825. Keep the subpixel byte.
* [Normal dispatch](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.cs#L101-L159) agrees on 530–535 and
  559–560. On 536 and 561 `SecondArmInFlight` is true but the retained
  side bit excludes `second`, routing the shot to the rising-jump guard.
  On the other rejected visits [FromInitialState](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2NormalGameplayClock.cs#L105-L138)
  leaves the arm and shot records at default. Held Fire then fails the
  normal button guard. A projection with Fire and both records removed
  accepts the movement on 73/74 visits. Its one refusal is 561.
* [Charging dispatch](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.Charge.cs#L15-L51) agrees on **30/30**
  costs and movement checks from 574 through 603, including the boosted kick.
  Its continuing-charge guard rejects the earlier visits. The independent
  [charge controller](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp/Engine/Players/SnesBusterChargeControl.cs#L146-L220)
  agrees on all 74 updates of seven fields when supplied the live `+7D`
  freeze gate. A slot freed during 562 can only affect this gate on 563.

Together the two unmodified dispatch entry points cover 38/74 calls
in isolation. Extend admission for the remaining **36** visits on
536–558 and 561–573. On 561, [airKick](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.cs#L101-L105) also
requires zero contacts. In a motion-only control, clearing `+2B`
admits that call with 22,152 clocks. Applying the two native charge
costs below gives 21,412. Changing the same bit on 536 removes the slide
and saves 356 clocks. A global contact clear would break that case.

## Charge costs inside the first dispatch

Each column includes its JSR and RTS. Replace the standard 740 and 900
clock contributions only when measuring from a movement-only projection.
The [normal arm path](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.cs#L277-L288) already uses the shorter
pair when admitted. Adding another adjustment there would double count it.

| Visits | `$08:946D → BECC` | `$08:9602 → BBD1` | Combined delta | Effect |
|---|---:|---:|---:|---|
| 530–562 | 286 | 614 | −740 | `+35` takes the early return. `+7D` holds `+57` at 9. |
| 563–572 | 740 | 1,080 | +180 | Counter advances from 10 to 19 in phase 02. |
| 573 | 740 | 2,346 | +1,446 | Counter 20 selects phase 04. Level and timer become 4, selector 0. |
| 574–603, no reload | 740 | 1,140 | +240 | Ordinary visible charge. |
| 577, 581, …, 601 | 740 | 6,642 | +5,742 | Reload with prior selector 0. |
| 579, 583, …, 603 | 740 | 6,640 | +5,740 | Reload with prior selector 2. |

The synthetic direct kick costs 21,412 with both gates. Clearing only
`+35` adds 454, clearing only `+7D` adds 466 and increments the counter.
These intentionally separated fields measure control flow. Their
combination in the movie follows the actual projectile pool.

## Assembly and data flow

All file offsets are hexadecimal for the unheadered X2 USA LoROM. The
player uses D=`09D8`, DB=06 and A8/X8 unless indicated. X8 and X16
also select Y width. Velocity is signed in 1/256 pixel units, positive Y
upward. A mode written via `$C664` resets the substate.

| SNES bus | File | Decoded path on the observed visits |
|---|---|---|
| `00:CEA4` | `004EA4` | `JSL $08:9428` returns at `CEA8`. `08:9436 LDA $2B / ORA $2C / STA $5E` combines the prior terrain and actor contacts. |
| `08:BEDC` | `043EDC` | `LDA $35 / BNE $BECB` skips selection. `08:BBD7 LDA $7D / BNE $BBD0` checks charged parts after the two palette calls. |
| `08:98DC` | `0418DC` | `LDA $5E / BIT #$04 / BEQ $98E8` reaches the edge check despite a side contact. `LDA $3B / BIT #$80 / BEQ $9938` takes the ordinary fall path if Jump was already held or absent. |
| `08:98FC` | `0418FC` | On 561 `JSL $08:D5B5` clears C for headroom. `JSL $08:D673` sets C on a wall. After the two spike tests, `BVC $9912` has a zero relative offset. V changes timing. `JMP $BA47` commits the kick. |
| `08:9938` | `041938` | `LDA $37 / AND #$03 / BIT $5E` tests direction against the old side. On 536 and 583 `LDA $2D / CMP #$36` allows `JSR $BA57`. Mode 12 still gets this visit's fall movement before the slide starts. |
| `08:9C09` | `041C09` | Slide Jump copies `+4E` to `+4F` and probes via `$D673`. With `+2C & 3` clear, `LDA $4E / EOR #$40 / TAY` supplies the direction. `$BA47` uses `TYA / EOR #$40 / STA $4F` for all three kicks. |
| `08:9A99` | `041A99` | Substate 02 starts `+4E=4`. `BIT #$80` on `+36` refreshes `+56` to 16 on 590. `JSR $C375` requests one flash. `DEC $4E / BMI $9AE4` counts down through zero. |
| `08:9AE4` | `041AE4` | Set substate 04 and `+4E=8`. `REP #$20` leaves X8. The default horizontal speed is `$0178`. A live `+56` and clear `+6C` set `+55=16` and choose `$0375`. `BIT $68` tests the direction via V. `EOR #$FFFF / INC A` negates for this right wall. `SEP #$20` restores A8. |
| `00:CF1A` | `004F1A` | `JSL $08:C314` returns at `CF1E`. With `+64=0`, `$CD5E` uses `REP #$30`, reads descriptor `+20=A153` and changes to D=0 with X=`09D8`. `LDA $2B,X / AND #$FF00 / STA $2B,X` clears just the terrain byte. |
| `08:CE4C` | `044E4C` | `LDA $05,X / SEC / SBC $22,X` compares integer X against the old position. A stationary integer skips the side sweep. For a right hit, A8/X16 `$CF8C LDA $0C / EOR #$FF / INC A` subtracts the one-based local column. `$CD8D` then resolves vertical contact. |

A jump edge alone cannot guarantee the kick. Synthetic fixtures with the
same remembered right contact but no supporting tile fall through the
failed wall search to the slide test. Type `36` rejects the slide too.
Using only actor contact `+2C=01` reproduces the side test on the no-jump
control. The measured geometry is dry and clear overhead.

## Transitions and costs

Costs in master clocks exclude refresh, DMA and intervening owners.
The early column spans `CEA4–CEA8`, late spans `CF1A–CF1E`. The mode
and signed velocities come from the early return. X and `+2B` show
both returns. Parts are `+7D` before and after weapon processing.
Y is the final integer coordinate.

| Display | Early | Late | Mode/step | X | Y | `+2B` | VX, VY | Parts | Charge |
|---:|---:|---:|---|---|---:|---|---|---|---:|
| 535 | 12,936 | 17,652 | `08/02` | 827 → 825 | 799 | 0 → 1 | 885, -576 | 2 → 2 | 9 |
| 536 | 13,292 | 21,042 | `12/00` | 829 → 825 | 802 | 1 → 1 | 885, -640 | 2 → 2 | 9 |
| 537 | 22,470 | 21,140 | `12/02` | 826 → 825 | 802 | 1 → 1 | 256, 0 | 2 → 2 | 9 |
| 538 | 15,390 | 21,140 | `12/02` | 826 → 825 | 802 | 1 → 1 | 256, 0 | 2 → 2 | 9 |
| 539 | 19,320 | 13,656 | `10/00` | 825 → 825 | 802 | 1 → 0 | 256, 0 | 2 → 2 | 9 |
| 540 | 18,050 | 13,656 | `10/02` | 825 → 825 | 802 | 0 → 0 | 256, 0 | 2 → 2 | 9 |
| 544 | 10,846 | 12,044 | `10/04` | 825 → 825 | 802 | 0 → 0 | -376, 1363 | 2 → 2 | 9 |
| 545 | 11,636 | 22,428 | `10/04` | 823 → 823 | 797 | 0 → 0 | -376, 1299 | 2 → 2 | 9 |
| 552 | 15,518 | 12,044 | `06/02` | 815 → 815 | 772 | 0 → 0 | -376, 915 | 1 → 1 | 9 |
| 560 | 12,936 | 17,652 | `08/02` | 826 → 825 | 759 | 0 → 1 | 376, -192 | 1 → 1 | 9 |
| 561 | 21,412 | 13,652 | `10/00` | 825 → 825 | 759 | 1 → 0 | 376, -192 | 1 → 1 | 9 |
| 562 | 18,032 | 13,652 | `10/02` | 825 → 825 | 759 | 0 → 0 | 376, -192 | 1 → 0 | 9 |
| 563 | 11,062 | 13,652 | `10/02` | 825 → 825 | 759 | 0 → 0 | 376, -192 | 0 → 0 | 10 |
| 566 | 11,766 | 12,044 | `10/04` | 825 → 825 | 759 | 0 → 0 | -376, 1363 | 0 → 0 | 13 |
| 573 | 13,822 | 22,428 | `10/04` | 815 → 815 | 729 | 0 → 0 | -376, 915 | 0 → 0 | 20 |
| 574 | 16,498 | 12,044 | `06/02` | 815 → 815 | 729 | 0 → 0 | -376, 915 | 0 → 0 | 21 |
| 582 | 14,362 | 16,054 | `06/02` | 827 → 825 | 709 | 0 → 1 | 376, 403 | 0 → 0 | 29 |
| 583 | 23,210 | 17,710 | `12/00` | 826 → 825 | 709 | 1 → 1 | 376, -64 | 0 → 0 | 30 |
| 587 | 25,810 | 17,732 | `12/02` | 826 → 825 | 709 | 1 → 1 | 256, 0 | 0 → 0 | 34 |
| 589 | 25,370 | 13,584 | `10/00` | 825 → 825 | 709 | 1 → 0 | 256, 0 | 0 → 0 | 36 |
| 590 | 19,150 | 13,656 | `10/02` | 825 → 825 | 709 | 0 → 0 | 256, 0 | 0 → 0 | 37 |
| 594 | 11,974 | 12,044 | `10/04` | 825 → 825 | 709 | 0 → 0 | -885, 1363 | 0 → 0 | 41 |
| 595 | 18,154 | 22,428 | `10/04` | 822 → 822 | 704 | 0 → 0 | -885, 1299 | 0 → 0 | 42 |
| 602 | 16,536 | 12,044 | `06/02` | 801 → 801 | 679 | 0 → 0 | -885, 915 | 0 → 0 | 49 |

Kick requests on 539, 561 and 589 each lead to four preparation
visits with `+4E` ending at 3, 2, 1 and 0. The three launch visits
are 544, 566 and 594. The first displacement occurs one visit later.
The slide on 537 starts with `+77=8` and immediately consumes one.
The second slide starts on 584. Dash on 587 sets `+56=10`. Its
refresh on 590 leaves 12 on 594, enabling the faster launch.

Each `$C375` request takes slot 2 at `$1858`, ID/subtype `10/0E`,
`+11=64` hex and X 839. The retained probe `+81=2` gives Y 786
on 540. Probe 0 gives Y 777 on 562 and 727 on 590. Flash agreement
refers to allocation and initial fields, before the small handler runs.

## Verification and limits

The [receipt](p01-neons-wall.json) checks 415 native observations
from 189 to 603 against the paired Neons reference, including 8 KiB
of low WRAM per display, 16,210 shared callbacks and the DMA requests.
The full recording has 31,396 callbacks. A second CPU run restarts
from each preceding native observation, supplies the recorded pad and
matches all 192 player bytes at both returns plus internal boundaries.
It explicitly models the two decrements between calls on 549 and 562.

The managed checks start each movement call from the preceding native
snapshot, with current masks, logic counter and seed. They compare
21 fields and any flash request on each accepted visit. The late
planner receives the native state after weapon processing. The charge
controller alone runs continuously from 529. These checks leave full
owner scheduling, rendering, later movement, other entrances and
other games open.

Rows contain display, early and late clocks, two charge costs, mode,
step, raw X/Y, signed VX/VY, both contacts, final side type and
integer X/Y, `+4E,+4F,+77,+81,+55,+56`, both charged counts and
`+57,+58,+5B,+5A,+82`. Synthetic cases store clocks, mode, step,
integer X/Y, `+4E,+4F,+77,+81,+57,+2B` and visits to `D673,BA57,BA47`.

```sh
cd tools/parity
python -B native_x2_neons_wall.py --verify
python -B -m unittest test_x2_neons_wall
python -B native_x2_neons_wall.py --verify --rom
python -B native_x2_neons_wall.py --verify --private "$PAIRED" \
  --reference-dir "$LOW_SERIES" --build "$TRUSTED_BUILD"
```

Use the approved local `XSHARP_TEST_ROM_X2`, paired Moth observations,
independent scene-memory series and a trusted Release build with portable
symbols. The check verifies 14 source documents at `654638a98`.
The measured build uses the gameplay and shared projects from that
revision with an existing `ce0f310a6` base assembly. The two checked
charge documents in that assembly are identical across these revisions.
Use `--write` with the private arguments to regenerate. Keep all raw
game data, recordings and builds outside Git.
