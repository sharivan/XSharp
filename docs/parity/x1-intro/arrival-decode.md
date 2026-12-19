# X1 carrier arrival graphics queue

The USA Rev 1 carrier checks the horizontal alignment at $88:9614.
It writes 8 to $1F08 at $88:962A and calls $80:B071 to start task
$10 on the same tick. The next carrier step at $88:963C waits for
$0040 to clear. The main task runs before the queue, so the passenger
appears one update after the queue consumes its end marker.

At $80:B091 two lookups relative to $86:ACEE select the six-byte records
at $86:B6D9 for stage 0, group 8. The first byte is the descriptor key.
$80:B25B uses $86:F6F7 + 5 × key for the size and compressed source.
Each output group of eight bytes consumes a mask, one repeated value and
a literal per set bit. $80:B2C6 checks for a pending interrupt only when
the remaining group count **before** the decrement is divisible by 32.
The last poll therefore leaves 31 groups. If vblank arrives after that
poll but before completion, task $60 finishes without yielding to the
main task and the next video sample repeats the logic clock. See
[the scheduler analysis](video-holds.md).

| Key | Groups | Literals | Literals through last poll | Estimated decode ticks | DMA tiles by upload tick |
| --- | ---: | ---: | ---: | ---: | --- |
| $6F | 84 | 480 | 303 | 1 | 0 |
| $70 | 64 | 284 | 140 | 1 | 0 |
| $71 | 164 | 984 | 801 | 2 | 0 |
| $49 | 768 | 3398 | 3254 | 6 | 64, 0, 64, 0, 64 |
| $50 | 248 | 1154 | 1005 | 2 | 62 |
| $26 | 132 | 565 | 417 | 2 | 33 |
| $51 | 1056 | 5175 | 5019 | 8 | 0 |

The DMA script pointer is relative to $86:F1B7. $80:B18B waits when
$1F25 reaches 32 tiles, then $FF forces a further yield. Bit 7 of the
destination ends the list. Palette work uses a tick even for empty maps.

## Cost estimate and scope

The FastROM loop costs approximately 1,804 master clocks for a group
of repeated values (280 CPU cycles, 62 slower WRAM accesses), plus 40
for each literal (six more cycles and two more slow accesses). Add 328
for each poll without a yield. A tile sent on the preceding upload takes
32 × 8 clocks of DMA. Bank wrapping, final branches and task switches
are approximated. For this quiet arrival, observed changes of $FA during
full middle slices of $49 and $51 imply about 266,000–268,500 clocks
available for decoding. The model uses 267,500 per video tick, with
5,000 reserved once at launch in addition to the preceding DMA. Both
estimates are calibrated here. They cannot predict other actor loads.

For $26 the last poll costs 221,068 clocks including launch and 62 tiles
of DMA. Completion costs 282,912. The first boundary falls between the
two. Without that DMA the estimate would fit one tick. The trace shows
nine groups left at 198, an interrupt return address of $80:B2AB in the
decoder at 199 and $F8 advancing from $2980 to $2DA0. The queue runs for
34 video ticks including the end marker, with 33 logic advances. The
alignment update is tick zero and the passenger enters on tick 34.

## Verification

Run from the repository root with the X1 USA Rev 1 ROM (with or without
its 512-byte header) and the directory containing the seven Intro captures.

```powershell
python -B tools/parity/audit_x1_arrival_decode.py --rom $rom --capture (Join-Path $captures '6')
```

The audit builds the schedule solely from ROM data before reading the
capture. It finds the step 6 to 8 transition, then checks the descriptor,
queue, decoder, DMA count and both clocks on each video tick. The
BSNESv115+ recording starts the queue at 177, repeats the logic clock
at 199 and enters step 10 at 211. The test suite always checks the
published handoff CSV. Set `XSHARP_TEST_ROM_X1_REV1` and
`XSHARP_TEST_X1_INTRO_CAPTURES` to verify the original inputs too.

## Scope across the highway

`python -B tools/parity/audit_x1_arrival_decode.py --rom $rom --survey $captures`
finds all eight gameplay requests across the seven clips by observing task
$10 at $0040. Group 0 runs before the stage clock starts and is excluded.
The counts include the queue terminator. Sample indices refer to each clip.

| Clip | Group | Start | Observed video ticks | Quiet budget prediction | Observed tail holds | Predicted tail holds |
| --- | ---: | ---: | ---: | ---: | --- | --- |
| First Bee Blader | 1 | 480 | 19 | 14 | 494 | — |
| First Bee Blader | 2 | 786 | 11 | 10 | — | — |
| First Bee Blader | 3 | 1134 | 11 | 11 | — | — |
| First Bee Blader | 4 | 1876 | 23 | 21 | 1882 | — |
| Falling floor | 5 | 61 | 21 | 21 | — | — |
| Falling floor | 6 | 1050 | 23 | 18 | — | — |
| TAScar | 7 | 701 | 29 | 17 | 714, 726 | 715 |
| Vile | 8 | 177 | 34 | 34 | 199 | 199 |

TAScar also repeats the logic counter at 713 with a pending task,
before the decoder tail at 714. The same descriptor $30 finishes with
a tail hold in group 1 and without one in group 3. Knowing only the
descriptor and its compressed length cannot distinguish these cases.
The [highway scheduler](highway-graphics.md) estimates the budget left by
actor and display work for groups 1 through 6. Group 7 still needs the
cost of decoding through each intermediate poll.
