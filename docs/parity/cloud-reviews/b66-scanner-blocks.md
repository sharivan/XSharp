# B66 · Falling blocks and scanner capture in X2 stage 05

The scanner changes which falling blocks get a turn **inside the
current enemy scan**. Freezing everything at the start of the next
tick would advance the blocks once too often on entry and once too
late on release. The stage also needs the [independent owner at
event 59](b66-scanner-admission.md). The first alarm increments
that owner's speed tier 215 updates before it samples a column.

## Reference run

The [test](../../../tools/parity/test_x2_scanner_blocks.py) follows
1,655 updates on X2 USA. Update 0 is the first pad sample after Ready
at checkpoint 1. The [route](../../../tools/parity/test_x2_scanner_route.py)
supplies an initial 16 HP, seed `$634B` and raw input. It continues to
advance the stage across the resource job at 363–374. These are
scheduler visits in a CPU probe. The test does not time video output,
play a movie or compare rendered pixels.

| Visit | Observation after the update unless specified |
|---|---|
| 0 | The type 0/$15 owner in D=$1518 initializes both 38-byte arrays and enters mode 2. |
| 186, 227, 259, 260 | Four [spotlight](../native-code/x2/x2-actor-blecker-spotlight.md) increments take $1F57 through 1, 2, 3, 4. |
| 187, 228, 260, 261 | The owner sees each change one pass later. Its tier +$2F reaches 4. |
| 315, 356, 388, 389 | All four recoveries clear $1F57. Only the first changes its value. The tier stays at 4. |
| 384 | The [scanner](../native-code/x2/x2-actor-3d.md) takes $0D18. X is at (4096,1727), camera (3968,1536). |
| 402 | Player X goes from 4119 to 4123. The [owner](../native-code/x2/x2-pool-f59a-15.md) enters the sampling interval with camera X still 3991. |
| 403 | First [block](../native-code/x2/x2-actor-41.md) at (4240,1472). It finishes initialization and movement at (4240,1484). |
| 407–411 | Two more at 4272 and 4304 on 407, then 4208 on 408, 4336 on 410 and 4368 on 411. |
| 420, 694, 955 | The three scanners pass their respective player thresholds. |
| 435–436 | At (4240,1676) the first block enters substate 4. HP drops from 15 to 14 on 435. The column unlocks on 436. |
| 448 | Two landings. Four children remain on the owner's counter while six slots and six occupancy bytes are still live. |
| 510–619 | The first lock interrupts the two scans at different times. See below. |
| 953 | The second scanner gives up. The capture tally stays at one. |
| 1216 | Player X reaches 5337, past the $14D8 exit. The owner clears and four remaining children request explosions. All occupancy bytes clear. |
| 1445, 1555 | The last scanner acquires and then increments the tally to two after the block field has closed. |

## Selection and placement

The following are selected instructions. The two width columns are
accumulator and index widths in bits. In the headerless image bank $03
addresses here have file offsets `$010000 + address`, for example
`$03:E938` is `$01E938`. The two bank $29 instructions are at
`$1499FF` and `$149A9B`. The random service is at `$044B42`.

```asm
29:99FF   8   8   INC $1F57       ; Each alarm contributes one.
29:9A9B   8   8   STZ $1F57       ; Each recovery clears all contributions.
03:E95E   8   8   CMP $1F         ; Compare a nonzero sample with the previous one.
03:E960   8   8   BEQ $03:E96C    ; Z=1 skips the step.
03:E962   8   8   INC $2F         ; A later check undoes 4 -> 5.
03:E971  16   8   CMP #$1018      ; BMI uses N for the lower boundary.
03:E979  16   8   CMP #$14D8      ; N remains set through SEP for in-range X.
03:E988   8   8   JSL $08CB42     ; Retry duplicates before checking capacity.
03:E98C   8   8   AND #$0F        ; Store six unique picks at +$27..+$2C.
03:E9A8   8   8   JSR $E9B3       ; Budget = 6 - outstanding count at +$26.
03:EA34   8  16   STA $000A,X     ; D is the owner. X points to a new $41.
03:EA39   8  16   STA $0036,X     ; Copy its tier from the owner.
03:EA3C   8  16   INC $26         ; Only success advances the candidate index.
03:CD98  16   8   STA $1C         ; Child D. Signed 8.8 speed from $06:D53B.
```

The owner samples on 707 passes. 5,050 calls yield 4,242 accepted
nibbles and 808 retries. The sampler runs even when all six children
are outstanding. Skipping those draws will change later positions.

- The first pass draws from seed 35655 and ends at 11444. The
  accepted values are 8, 13, 14, 2, 15 and 4. All six attempts
  reuse index zero because the first value is outside the field.
- With `left = ((cameraX + 32 * pick) & $FFE0) - 128`, admit grid
  positions 4160 through 5312 inclusive. Center the result at
  `left + 16` and use `(cameraY - 64) & $FFE0` for initial Y.
  On 403 pick 12 at camera (3995,1536) yields (4240,1472).
- The first slot $0D58 carries parent +$33=$1518, tier +$36=4 and
  velocity +$1C=$FA00. The vertical integrator subtracts this signed
  value, moving six pixels down per step. The spawn visit steps twice.
- The run contains 108 activations, 3,990 child dispatches and 108
  unlocks. The 87 height increments at $03:CE7A survive the owner
  exit in $7F:CD90..CDB5. The adjacent $7F:CDB6..CDDB locks do not.
  Keep the locks, heights and outstanding count separate.
- The child calls $03:CF10 418 times. A request can return early
  when the source is zero. The first actual copy on 448 reads
  word 275 at $7E:9974 and writes it at $7E:8174. $03:CF26 and
  $03:CF40 use D=0, M16/X16 and indexed map base $7E:2800. Source
  lookup adds 512 to Y. The CPU test checks the value at each store.

## The first capture and the interrupted scans

The scan order here is owner $1518, scanner $0D18, then the later
type 3 slots. At 510 the scanner acquires the player. At 511 it sets
all eight gate bytes $1F25..$1F2C to $7F. The enemy gate is the third
byte. On 602 the capture becomes visible in $1F59. The scanner clears
the gates on 618.

```asm
03:C48D   8   8   STA $1F27       ; The owner already ran on 511.
03:C52B   8   8   STA $1F59       ; Count this capture on expiry.
03:C552   8   8   STZ $1F27       ; Subsequent slots can run on 618.
03:CE46   8   8   JSL $08E0F0     ; Block overlaps the living player.
03:CF5F   8   8   STA $7FCDB6,X   ; Release its column on the next visit.
```

The owner misses 512–618. The later blocks miss 511–617. In the
reused slot $0D58 the block at (4272,1616) advances to Y=1622 and
requests an explosion on 618. Its release path runs on 619.

A control resumes from the end of 617 and restores just $1F27 to
$7F at $03:C555 until the current scan ends. The same explosion
and release now occur on 619 and 620 at the same coordinates.
Player and camera coordinates, tally, HP and random word still
match through 620. This isolates the release ordering.

## Controls for the local engine

From the end of 400, clear one byte in a separate copy of RAM and
replay the same 252 inputs. The last column lists the first different
player X, player Y and random word, in order.

| Cleared byte | Player at 652 | Captures | HP | Height sum | Live blocks | First differences |
|---|---|---:|---:|---:|---:|---|
| None | (4364,1654) | 1 | 14 | 13 | 6 | Reference |
| Owner $1518 | (4557,1685) | 0 | 15 | 0 | 0 | 436, 436, 402 |
| Owner tier $1547 | (4529,1685) | 0 | 13 | 6 | 6 | 436, 436, 512 |
| Scanner $0D18 | (4409,1693) | 0 | 13 | 32 | 6 | 450, 501, 512 |

A late owner initialized at tier zero can still fill all six slots
and miss the reference capture. Compare the alarm history before
tuning scanner speed. These counterfactuals are specific to the
route. Continuous XSharp playback, sprite submissions and the match
to the reported screenshot remain open.

## Reproduction

`python tools/parity/test_x2_scanner_blocks.py` checks the sampler and
grid boundaries offline. Set `XSHARP_TEST_ROM_X2` to the private
headerless X2 USA image and add `--replay` to run the full route and
all four interventions. No save, picture or recording is required.
