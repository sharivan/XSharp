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

These captures contain one pass per crossing. The
[task and source tests](../../../tools/parity/test_x1_penguin_graphics.py)
verify the placement links, selector changes, task states and return
addresses. The optional ROM test regenerates the five queues with the
[existing reader](../../../tools/parity/audit_x1_arrival_decode.py).

## Estimating the available slice

The model reuses the [highway budget](../x1-intro/highway-graphics.md)
and [decode costs](../x1-intro/arrival-decode.md). A quiet dispatch
offers 267,500 master clocks. Subtract 22,500 per changed foreground or
half-speed background row or column, 2,000 per player OBJ part, 20,000
when charging, 8,000 while falling, 5,000 for each page launch, and 256
per tile submitted on the previous queue visit. The normal shot uses
the existing highway controller and sprite submission estimate.

The extra costs come from unfinished slices **outside** the final
31 groups. Count groups and literals consumed between samples using
$FA, then subtract that progress from the available slice. This
residual includes interrupt overhead, effects and partial groups.

* One Batton Bone and its accompanying work leave residuals of 32,412,
  26,312, 29,332 and 23,344 clocks at cave 465, 476, 479 and 480.
  The model charges 27,000 clocks per active Batton Bone.
* Three offscreen Flammingles leave a mean residual of 25,283 clocks
  at post-capsule 531 and 534–540. The model charges 8,000 per body.
  It uses the same approximation for the three Igloo generators in
  the ending. Their individual cost has not been isolated.

At cave 465, two scrolling columns and seven player parts leave
176,500 clocks after launch and the bat. Page $25 needs 192,940 to
reach the final poll. The next update finishes it. Without the bat
the slice reaches 203,500, causing a repeat on the wrong page.
At 468 and 471 the camera stays within its current eight-pixel
column. Estimated progress now lands inside the tail.

| Page | Final poll | Estimated progress at interruption | Full cost |
| --- | ---: | ---: | ---: |
| $92 | 196,140 | 225,500 | 258,504 |
| $3C | 186,420 | 217,500 | 246,064 |
| $02 | 569,076 | 604,302 | 631,360 |
| $8B | 156,492 | 194,116 | 217,416 |
| $81 | 291,180 | 345,808 | 351,224 |

The [workload regression](../../../XSharp.Tests/X1StageGraphicsTests.cs)
reads the camera, player pose and live slots for each dispatch. It
predicts a hold before reading the next sample, then compares the
page, busy flag and upload count. Production uses its own player,
camera and actors. No ROM or capture is required at runtime.

## Reproduction and limits

Set `XSHARP_TEST_ROM_X1_REV1` to the matching local image to include
the descriptor check. Run from the repository root.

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
Only groups 1–5 have measured stage-08 windows. Startup and group 6
remain outside this model. Different routes or actor populations can
move a page across a poll. Delays without an object queue, including
the ride armor repeats, need separate evidence.
