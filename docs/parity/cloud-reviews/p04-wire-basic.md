# P04 and B90 · Two camera columns precede the first Basic Movements hold

**Sample 2006 has no player update.** On 2005 the camera passes two
column boundaries together. The weather handler then takes 78,970 CPU
master clocks before accounting for HDMA and refresh. The following
command is still being assembled at the next interrupt. Suppressing
either column comparison in an otherwise identical run leaves time
for a player update on 2006.

The [CPU replay](../../../tools/parity/native_x2_wire_basic.py) starts
from the [archived scheduler and timer](p04-wire-weather.md). It runs
the first 2,008 controller inputs with the local USA image. Across
2,009 samples, all 16,457,728 low-memory bytes agree. The Linux movie
and low-memory hashes also match the independent Basic weather fixture
at `ec8ed7b1`. There are 2,007 admissions and command entries, with
1,865 player visits after the first 142 admissions. No later sample,
timer value or hold label determines the schedule.

## Is the first change caused by the orb?

The stage 02 marker at `$7E:FA2A` reserves body `$0D98` on 1889.
Make four copies after this visit. The first synthetic change clears
only the reservation status, leaving the marker occupied. The second
changes only the remembered region of owner `$1878` from 3 to 6.
The player reaches X=577 on 1890 in all four runs.

| Reservation | Prior region | Timer on 1890 | Light on 1891 | Submissions | Command entry |
| --- | ---: | ---: | ---: | ---: | ---: |
| Present | 3 | 600 | 0 | 3 | 144706 |
| Suppressed | 3 | 600 | 0 | 2 | 123056 |
| Present | 6 | 489 | 1 | 3 | 143454 |
| Suppressed | 6 | 489 | 1 | 2 | 121804 |

Entry is measured from the field origin in usable master clocks,
excluding refresh. The orb adds one submission and delays the command by
21,650 clocks. The four RNG results agree through 1893. With prior
region 3 the automatic selector at `$07:F7A2` sees timer 489 after the
decrement and reloads `$7F:CDB0` to 600. The owner queues action 2.
Prior region 6 removes the queue edit with either orb state. An
initialized orb retains 64 HP in every occupied sample of this test.

## The work before the command

The outgoing visit on 2005 starts the foreground comparison with
X=368→367, Y=784. The second comparison has X=184→183, Y=392.
Both change bit 3 of X. Each appends 136 bytes of queue space. The
controls replace the old X operand `$1FE4` with current X at `$00:B3C3`,
then restore it by `$00:B3CB` before the Y test. Camera movement and
both player inputs are unchanged.

| Omitted comparison | Foreground CPU | Second layer CPU | Earlier `$CF2F` in physical clocks | Player visits on 2006 | DMA bytes on 2006 |
| --- | ---: | ---: | ---: | ---: | ---: |
| None | 30596 | 30574 | 0 | 0 | 0 |
| Foreground | 1654 | 30574 | 31382 | 1 | 672 |
| Second layer | 30596 | 1632 | 31374 | 1 | 672 |
| Both | 1654 | 1632 | 62796 | 1 | 544 |

The intrinsic cost of one column is 28,942 master clocks. Bus stalls
depend on the arrival phase. Two columns also cross together on 1994,
when the weather work takes 67,328 intrinsic clocks. That visit finishes
within its display.

| 2005–2006 boundary | Absolute master clock |
| --- | ---: |
| After camera at `$00:CF2F`, line 123 H108 | 3300442892 |
| Small-object pass at `$00:CF39` | 3300442946 |
| Weather at `$07:F6C9`, timer 550 and RNG 2501 | 3300449490 |
| Return at `$00:F758`, RNG 7650 | 3300535068 |
| Command lists at `$00:D36D` | 3300573706 |
| Line 225 of sample 2006 | 3300581912 |
| Interrupt vector | 3300582028 |
| Command entry at `$7E:2680` | 3300601424 |

The 85,578 clocks inside weather include 4,088 for HDMA and 2,520
for 63 refreshes. The `TAY` at `$00:D484` starts at +6 on line 225,
accepts NMI at +14 and finishes the substituted bus read at +22.
The vector begins at +116. The saved PC is `$D485`. Four submissions
before the split and six after it produce one command. The next player
visit waits until 2007.

During 2006 there is no new write to `$420C`. Retain mask `$30` and
both indirect mode-two streams. Seven runs of 32 lines yield 225
requests including setup. The idle wait spends 15,026 clocks servicing
them. In the synthetic control that forgets the mask, only one low
byte differs on 2007, the return address at `$02FD`. It selects
`$8103` instead of `$8100`.

## What XSharp can already predict

The [compiled control](../../../tools/parity/test_x2_wire_basic.py)
passes the fifteen predicted `$CF2F` inputs from 1993 through 2008 to
`X2SpriteCommandClock.PrepareAfterCamera` at `ec8ed7b1`. It supplies
selected active state, the actual timer and queue flags, a controlled
selector-five rectangle and an empty placement list. On every visit
the pool entry, palette gate entry and return, weather entry and
return, next RNG, weather CPU work, list entry, NMI and command entry
agree. The independently predicted starts and callbacks also agree
with the pinned `X2SpriteSmallPoolTests` and `X2WeatherHandlerTests`.
The clock test begins after the column work. The CPU replay establishes
the incoming phase.

The historical one-step comparison in
`docs/parity/handoff-2026-12-27/metrics.csv` at that revision first
differs on position, camera, RNG, logic and image timer at 2006. Its
first 143 position samples are unavailable. In the native hold, X
stays at 126730 in 1/256 pixels, camera X at 367, RNG at 7650 and
logic at 104. Each column control advances to 126354, 365, 2886 and
105 on 2006, exactly the values reached naturally on 2007. The first
historical velocity and HP differences are later, at 2166 and 2825.
These controls isolate one scheduling decision. They leave the full
engine, later differences and displayed output open.

## Reproduce

Run `python tools/parity/test_x2_wire_basic.py` to check the public
[receipt](p04-wire-basic.json), including altered timing and state
controls. Set `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_SCENE_DIR` for
the private CPU replay. Set `XSHARP_TEST_DEC29_BUILD` to the local
.NET 9 build of `ec8ed7b1` with that source object available for the
historical and compiled comparisons. The runner checks the DLL and
portable PDB pairs and eleven source hashes. The expanded control inputs stay
in memory during the run.
