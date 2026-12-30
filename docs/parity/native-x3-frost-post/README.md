# P02 • X3 Frost Shield CPU work across a held post

At observation 733, task zero needs **324,832 intrinsic CPU master clocks**
from $00:9987 to the first command-zero status read. The controlled corridor
in `docs/parity/x3-frost-shield-boundary.md` at XSharp `999a448e` needs
303,292. The largest single correction is **13,076 clocks of meter work**.
The remaining 8,464 clocks precede the event scan. These costs exclude busy
polls, refresh, DMA and the previous NMI. The interrupt position is a separate
input to the [CPU test](../../../tools/parity/test_x3_frost_post.py).

## Why the earlier corridor underestimated the work

The corridor control at that revision starts with the word $0202 at $1F22.
The [registered scene](../x23-movies/movies.json) has $0000 there throughout
observations 90–996. Across all 5,516 samples the word is $0000 on 5,207,
$0400 on 222 and $0600 on 87. The setup difference belongs to that particular
test. The branch for selector zero already exists in `X3MeterClock.cs`.

The [common wrapper](../native-code/x3/x3-shared-00dd55.md) enters at
$00:DD59, saves flags in bank $03 and uses 16-bit indexes. With 21 of 22 HP
and weapon state $0E, 89 units and $1F64 equal to one, all four controls
leave word $00E4 equal to 16 and $00E6 equal to four. They leave the selectors,
HP and ammunition unchanged. The two JSR costs include their returns.
The other 278 clocks include the wrapper, setup and reservation.

| $1F22 word | $03:8DA5 HP | $03:8DA8 weapon | Through entry to $03:8DAE | CPU byte stores to $06:6000–6203 |
| --- | ---: | ---: | ---: | ---: |
| $0000 | 8,046 | 6,002 | 14,326 | 130 |
| $0002 | 632 | 6,002 | 6,912 | 50 |
| $0200 | 8,046 | 340 | 8,664 | 80 |
| $0202 | 632 | 340 | 1,250 | 0 |

The [selector controls](../../../tools/parity/test_x3_frost_meters.py) run with just the reviewed USA image. The next
comparison uses a single prior observation at 718. It carries the machine
state forward across the two column crossings with the same pad word, $4100.

| Intrinsic clocks or count | 722 | 733 |
| --- | ---: | ---: |
| Handler including vector and RTI | 8,200 | 7,538 |
| Incoming DMA bytes | 640 | 544 |
| Resume through entry to $00:9987 | 584 | 562 |
| $00:9987 to $00:9C54 | 253,544 | 278,306 |
| $00:9C54 to $00:DD59 | 1,140 | 2,282 |
| $00:DD59 to $03:8DAE | 14,326 | 14,326 |
| $03:8DAE to $03:8DEC | 29,334 | 29,334 |
| $03:8DEC to $7E:26E5 | 584 | 584 |
| Submitted records | 14 | 14 |
| Components examined by command zero | 54 | 63 |
| CX4 device cycles | 7,948 | 8,899 |

The 1,920 bytes issued at **735** consist of 544, 96, two transfers of
512 and four of 64. The handler at 733 issues only 544. Charging the later
transfers to the earlier handler would misplace the delay.

## Which actors account for the change between crossings

The following calls account for the entire 24,762-clock change in the
$00:9987–9C54 interval. The tests also check four unchanged groups, including
64,756 clocks in the camera block from $00:DA0D to $00:DA16.

| Caller | Visit | 722 | 733 | Change |
| --- | --- | ---: | ---: | ---: |
| $00:D98B | Player | 20,522 | 30,158 | +9,636 |
| $00:D9A1 | Player weapons | 54,386 | 55,042 | +656 |
| $00:D9BB | Hostile shots | 14,886 | 12,658 | −2,228 |
| $00:D9C8 | Items | 7,748 | 21,908 | +14,160 |
| $00:D9D5 | Enemy bodies | 20,014 | 22,464 | +2,450 |
| $00:DA20 | Effects | 38,814 | 38,902 | +88 |

The [HP item](../native-code/x3/x3-shared-01d6cc.md) in $1518 enters
$01:D6CC at 722. At 733 its active dispatch through $01:D709 moves Y
from 1,151 to 1,150 and changes word +$1C from $0106 to $00CF.
In separate controls starting at 732, clearing the active bytes of the
two $33 effects at $1818 and $1838 saves 2,340 clocks. Clearing the
offscreen $0D18 platform saves 4,446. Clearing all three saves 6,786.
The RNG word $37E0, camera X of 1,760, 14 submissions, 63 components and
8,899 device cycles survive all three changes. The earlier corridor already
includes the platform. These removals measure sensitivity, so one cannot
attribute the entire 8,464-clock residual to these three slots.

## Consecutive observations

The [probe](../../../tools/parity/native_x3_frost_post.py) begins each
span with one 8 KiB low-WRAM sample. It reconstructs the stage 05 foreground,
background, directory, active placement markers, controller table, relocated
routines and preceding strip descriptors from the reviewed image and the
prior state. Stage 05 task zero supplies the metadata pair for key $11,
also present in task five. The probe only retains CPU bookkeeping and
aggregate work. It uses DBR $06, aligned direct page on scheduler entry,
a zero second controller, ready device ports and no active HDMA channels.
It executes each original handler and task, carrying the return stack,
pad histories, RNG, timers and actors into the next observation.

| Initial | Checked observations | Interrupt control and outcome |
| ---: | --- | --- |
| 718 | 719–735 | After command zero, the NMI at $03:8DF0 holds 734. The [shot](../x23-movies/projectiles.csv) advances 491552 → 492592 → 492592 → 493632 at 732–735. |
| 784 | 785–790 | $03:8FDF interrupts the list with X=$10D8 and S=$0131 before vectoring. The hold at 788 precedes a different $03:8DF0 hold at 790. |
| 824 | 825–830 | The task is saved at 827. Reaching $00:8131 after the acknowledgement allows 828 to advance. |
| 2907 | 2908–2913 | At $00:817F before acknowledgement, 2911 holds. The [shield timer](../x23-movies/charged-shield.csv) reads 255, 254, 254, 253. |
| 4008 | 4009–4014 | A second $00:817F hold gives 222, 221, 221, 220. The pad changes from $0180 to $0100 during the inhibited transfer path. |

The 41 comparisons cover every byte of low WRAM on each observation.
The [work table](work.csv) contains 35 complete uninterrupted paths to
the first command poll. It omits the remaining parts of split calls and
the observations with no new task. Its `pc` column supplies the interrupted
scheduler location in hexadecimal. The handler, resume, prefix, events,
meters and lists columns use intrinsic CPU master clocks. The transfers and
payload columns count requests and bytes, while device uses CX4 cycles.
The probe does not predict beam position, cache residency or busy-read
counts. Agreement under the specified interrupts does not prove that a
managed scheduler chooses those interrupts or establish parity from frame zero.

Set `XSHARP_TEST_ROM_X3` to the pinned USA image. To include the consecutive
checks, set `XSHARP_TEST_X3_CAPTURES` to the private capture parent containing
`Frost Shield/scene-memory.bin`. Its hash is verified before comparison.

```sh
cd tools/parity
python3 -B -m unittest -v test_x3_frost_meters test_x3_frost_post
```
