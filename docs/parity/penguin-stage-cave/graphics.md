# X1 stage 08 object transfers

The two repeated logic updates on the cave approach belong to one
graphics request. A type-2 controller at (1968, 1417) switches object
groups from 1 to 2 as X reaches the line. Two different pages in
the new group finish after an interrupt.

## Source and observations

Addresses below refer to USA Rev 1, SHA-1
`C65216760BA99178100A10D98457CF11496C2097`. At $83:FE12 the
[resource crossing](../native-code/x1/x1-event-15.md) writes $1F08.
The call at $83:FE15 reaches $80:B071 in Rev 1 and $80:B087 in USA.
In the cave, slot $1D08 changes sides at local input 465. Its +$0C
link is $FA66, or $FA02 + 5 × 20. This identifies entry 20 in the
[stage event stream](../native-placements/README.md).

The [scheduler](../x1-intro/video-holds.md) runs the graphics queue as
task $10. At $80:B091 the stage and group resolve a list relative to
$86:ACEE. $80:B23C schedules decompression as task $60. Its descriptor
is at $86:F6F7 + 5 × key. Upload lists are relative to $86:F1B7.
Even an empty list consumes one upload visit.

At $80:B2C6 the decoder polls with 32 groups remaining before
decrement. The last 31 groups run without another check. An interrupt
during that interval can delay the next stage dispatch. On each
observed repeat $0B9E advances while $0B9C and $0BA8–1D07 stay fixed.
The task byte $90 changes from 3 to 0 and $F4 clears. The table shows
the previous $FA and the interrupted address at $02BD–02BF.

| Clip | Event | Group | Request through terminator | Repeat | Page | Groups left | Address |
| --- | ---: | ---: | ---: | ---: | --- | ---: | --- |
| Cave | 11 | 1 | 156–161 | None | | | |
| Cave | 20 | 2 | 465–487 | 469 | $92 | 16 | $80:B2AB |
| Cave | 20 | 2 | 465–487 | 472 | $3C | 15 | $80:B2C6 |
| Post-capsule | 40 | 3 | 68–84 | 76 | $02 | 14 | $80:B2C4 |
| Post-capsule | 57 | 4 | 531–553 | 549 | $8B | 12 | $80:B2BD |
| Ending | 74 | 5 | 70–84 | 72 | $81 | 5 | $80:B2B1 |
| Fight | 90 | 6 | 342–364 | 361 | $62 | 7 | $80:B2D9 |
| Penguin Stage | 11 | 1 | 903–908 | None | | | |
| Penguin Stage | 20 | 2 | 1221–1245 | 1234 | $4A | 1 | $80:B2C4 |
| Non stop ostrich | 40 | 3 | 69–86 | 79 | $02 | 31 | $80:B2C4 |
| Non stop ostrich | 57 | 4 | 526–553 | 528 | $5F | 6 | $80:B2DD |
| Non stop ostrich | 57 | 4 | 526–553 | 545 | $8B | 3 | $80:B2B5 |

The first four clips are included with the project. The last two
are independent local captures. The same event can interrupt different
pages, and the same page can finish on either side of the final poll.

The [task and source tests](../../../tools/parity/test_x1_penguin_graphics.py)
verify the placement links, selector changes, task states and return
addresses. The optional ROM test regenerates the six queues with the
[existing reader](../../../tools/parity/audit_x1_arrival_decode.py).

## Estimating the available slice

The model reuses the [highway budget](../x1-intro/highway-graphics.md)
and [decode costs](../x1-intro/arrival-decode.md). A quiet dispatch
offers 267,500 master clocks. Subtract 22,500 per changed foreground or
half-speed background row or column, 2,000 per player OBJ part, 20,000
when charging, 8,000 while falling, 5,000 for each page launch, and 256
per tile submitted on the previous queue visit.

The extra costs come from unfinished slices **outside** the final
31 groups. Count groups and literals consumed between samples using
$FA, then subtract that progress from the available slice. This
residual includes interrupt overhead, effects and partial groups.

* One Batton Bone and its accompanying work leave residuals of 32,412,
  26,312, 29,332 and 23,344 clocks at cave 465, 476, 479 and 480.
  Two bats in Penguin Stage leave 66,412, 60,832, 62,572, 67,092,
  61,424, 63,908 and 63,660 at 1221, 1224, 1227, 1232 and 1236–1238.
  For the dispatch budget use the upper observed per-bat cost across
  both routes, rounded to 34,000 clocks. A mean from one bat alone
  overestimates the time available on the two-bat crossing and misses
  the late $4A completion.
* Three offscreen Flammingles leave a mean residual of 25,283 clocks
  at post-capsule 531 and 534–540. The model charges 8,000 per body.
  It uses the same approximation for the three Igloo generators in
  the ending. Their individual cost has not been isolated.
* At Non stop ostrich 76 and 77 a one-part shot is still active at
  screen X 280 and 282. Residuals are 7,124 and 4,364 clocks. For a
  clipped lemon use the highway dispatch and part rejection terms,
  4,700 + 970, close to the measured mean of 5,744. Counting another
  1,800 for list setup on both updates puts the page below its last
  poll. Other shots use the full highway estimate.

The player can delay an upload even after decompression finishes.
At Non stop ostrich 546–549, $AF:A4BB requests $36, $37, $37 and $38.
Each cell submits 32 tiles. The first open visit at 550 accepts the
27 tiles of $8B. The post-dash request preserves the last image before
$AF:A4C9 reloads $36. The tests use native pointers and countdowns
independently of the engine's elapsed dash counter.

At cave 465, two scrolling columns and seven player parts leave
169,500 clocks after launch and the bat. Page $25 needs 192,940 to
reach the final poll. The next update finishes it. Without the bat
the slice reaches 203,500, causing a repeat on the wrong page.
At 468 and 471 the camera stays within its current eight-pixel
column. Estimated progress now lands inside the tail.

| Page | Final poll | Estimated progress at interruption | Full cost |
| --- | ---: | ---: | ---: |
| $92 | 196,140 | 218,500 | 258,504 |
| $3C | 186,420 | 210,500 | 246,064 |
| $02 | 569,076 | 609,702 | 631,360 |
| $8B | 156,492 | 194,116 | 217,416 |
| $81 | 291,180 | 345,808 | 351,224 |
| $4A, Penguin Stage | 263,252 | 320,600 | 325,576 |
| $02, Non stop ostrich | 569,076 | 570,372 | 631,360 |
| $5F, Non stop ostrich | 344,196 | 403,500 | 404,760 |
| $8B, Non stop ostrich | 156,492 | 210,116 | 217,416 |

The last two crossings include margins of only 1,296 and 1,260 clocks.
This predicts which dispatch is delayed in these recordings. It does
not reproduce the exact partially decoded group count.

The [workload regression](../../../XSharp.Tests/X1StageGraphicsTests.cs)
reads the camera, player pose and live slots for each dispatch. It
predicts a hold before reading the next sample, then compares the
page, busy flag and upload count. Production uses its own player,
camera and actors. No ROM or capture is required at runtime.

## Final door and group 6

In [Penguin Fight](../penguin-fight/README.md), slot $1D38 contains type
$15 with parameter $56 and link $FBC4. Event 90 lies at (7680,376).
X reaches the line at 188 while the door owns the crossing. Rev 1
$80:D28A reads $1F18 and selects $80:D3BC on a restricted pass. Its
BPL at $80:D3C6 skips activity $01. This is the same gate as USA 1.0
[$80:D2A0](../native-code/x1/x1-event-dispatch.md). The recorded side
stays $02 until the boss's $2E call returns. At 342 the type-2 pass
observes the new side, stores zero and requests group 6.

The first slice of page $61 has 996 of 1,016 groups remaining. The
20 consumed groups contain 112 literals, costing 40,560 clocks plus
the 5,000-clock launch. The scheduler rounds this first budget to
46,000 clocks. This estimate covers the observed late return. It does
not model the exact progress of an incomplete group. The next full
player wait dispatch reloads the 80-tick idle cell at $AF:A378 and
requests 32 tiles, even though its image number stays zero.

Page $61 finishes decoding at 351 and submits 64, 0, 64, 0, 64, 0
and 62 tiles. At 359 the 62 previous tiles cost 15,872 clocks and
the launch costs another 5,000. An eight-part charged player on a
stationary screen leaves 231,500 clocks per ordinary pass. The first
two slices therefore total 442,128 clocks. Page $62 needs 461,464,
but its last poll occurs at 399,500. The task cannot yield in this
interval. The retained count at 360 is seven groups. At 361 the
interrupted address is $80:B2D9, the counter clears, and the player,
actors, RNG and stage clock stay fixed. Uploads of 45 and 13 tiles
follow. The terminator runs at 364.

The managed door test keeps the charge and camera fixed and checks
the side latch, cue return, page keys, busy state, DMA totals, saved
transfer state and admission of each update. The separate Python
test validates the placement and gated crossing against WRAM. Both
pages use the ordinary decoder after the short first slice. Removing
the charge admits a different schedule.

## Reproduction and limits

Set `XSHARP_TEST_ROM_X1_REV1` to the matching local image to include
the descriptor and dash checks. Set `XSHARP_TEST_X1_CAPTURES` to the
root containing both alternate capture folders to include the local
Python and C# route tests. Run from the repository root.

```powershell
python -B tools/parity/test_x1_penguin_graphics.py -v
```

For an unassisted comparison, prepare the joined inputs and player as
in the [cave instructions](README.md) and use a separate empty folder.

```powershell
& $player "$OUT/join/inputs.bk2" "$OUT/join" XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel "$OUT/scheduled" --start-frame=158 --trace-actors --transfer-timing
```

The tool reports `transferTiming=true` and `nativeCadenceAssistance=false`.
The console setting is `sv_x1_transfer_timing 1` under strict X1 physics.
Groups 1–6 have measured stage-08 windows. Startup remains outside
this model. Different routes or actor populations can
move a page across a poll. Delays without an object queue, including
the ride armor repeats, need separate evidence.
