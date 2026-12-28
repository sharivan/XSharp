# X2 graphics interrupt and sprite command timing

This optional clock covers the normal X2 USA graphics path on the
BSNESv115+ NTSC profile. It does not change engine pacing. The host supplies
the incoming CPU phase, the live queues, and the actor records prepared by
[$D42A](native-code/x2/x2-service-00d25a.md). The
[graphics scheduler](../physics-graphics-scheduler.md) describes the source
of the two interrupted jobs and the remaining whole-scene requirements.

## Which interrupt can run

The native post-main CPU callbacks show the interrupt-disable flag set
throughout both intervals, including every observed instruction inside the
slot-six copies. The shadow loaded at `$7E:269E` and `$7E:26CD` is `$B1`.
Although that shadow enables both timer bits, the H/V IRQ cannot vector
with I set. The incoming [NMI](native-code/x2/x2-interrupts.md) can.
The clock makes no claim about other IRQ configurations or clear-I paths.

In the [core's interrupt logic](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/cpu/irq.cpp), the two-clock delay
and four-clock hold expose NMI at H=6 on line 225. Sampling immediately
precedes the last bus or idle cycle. A transition arriving on the last
cycle waits for a later eligible instruction. When the sampled instruction
uses [a replaceable idle](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/processor/wdc65816/memory.cpp), a slow read
adds two clocks. A write to `$4200` changes the enable after its own sample.
Restoring the enable while the VBlank line is asserted can therefore
interrupt after the next RTL. The original driver acknowledges the line at
`$7E:2017` and restores the shadow at `$7E:22E9`.

[The decoder clock](../../XSharp.Gameplay.X2/X2GraphicsDecodeClock.cs)
charges each existing dispatcher step once, including source bank crossings,
the optional validation branch, the second poll for an eighth-token copy
and the final display clear. It checks the sum against the existing CPU
cost. Its physical clock additionally includes refresh, interrupt service,
DMA and the idle substitution. Call `Dispatch` at `$812B` and `Advance` until
`BetweenPasses`. With an object loader, call its ordinary `Visit` before
`Dispatch`. General and palette uploads come from that same loader queue.
Supply extra tile lengths and command status with `SetNextNmi`. A blocked
service leaves pending transfers alone. The API assumes that the host has
already handled earlier interrupt work at the incoming boundary. Nested
or overlapping display interrupts are outside this model.

| Source entry into slot six | Interrupted instruction | Handler entry | Handler elapsed | Next boundary | Remaining |
| ---: | --- | ---: | ---: | ---: | ---: |
| 4641981954 | `$B2DE` INY | 4642133994 | 17846 | 4642153812 | 32 |
| 4767405128 | `$B2DA` STA | 4767569484 | 17838 | 4767588902 | 0 |

The first post reaches another BIT and suspends the task. The second post
arrives inside the last copy and is discarded at `$8125`. The
[dispatcher regression](../../XSharp.Tests/X2GraphicsDecodeDispatcherTests.cs)
uses the native initial clock and resource as inputs. Its assertions cover
these handler entries, durations and outcomes without supplying a particular
interrupted instruction. [Synthetic tests](../../XSharp.Tests/X2GraphicsDecodeClockTests.cs)
move the transition across a final store and across the SEP before BIT.

## A display interrupt during record preparation

The [normal gameplay clock](../../XSharp.Gameplay.X2/X2NormalGameplayClock.cs)
keeps one interrupt line from `$00:CF4E` through the camera scan, HUD,
priority lists and command zero. The
[preparation clock](../../XSharp.Gameplay.X2/X2SpritePreparationClock.cs)
steps the six [priority queues](native-code/x2/x2-service-00d834.md),
the three empty fixed slots, the optional player and the call to `$7E:2680`.
Each queue has a 130-clock empty path. An occupied slot adds 280 loop
clocks and 1,716 clocks for [packing](native-code/x2/x2-service-00d25a.md).
An interrupt can land on a different instruction for the same total
record count. Pass `priorityCounts` in `$E8..ED` order, excluding the player.
Without these counts an edge during a nonempty three-queue scan remains
unsupported. A late edge on JSL survives into the command's opening BRL.

The Basic Movements scheduler probe on BSNESv115+ covered inputs
1993 through 2008. The first delayed display has these landmarks.

| Master clock | Observed operation |
| ---: | --- |
| 3300580622 | Fourth `$E9` slot, X = `$18D8`, enters `$D42A` at line 224 H=74. |
| 3300581912 | Display 2006 begins with `$09CE=FF` and `$09CC=68`. |
| 3300581918 | `$D484` TAY starts after 1,256 CPU clocks and one 40-clock refresh. |
| 3300582028 | NMI handler entry after a 16-clock TAY, vector and relocated jump. The stacked return address is `$00:D485`. |
| 3300587406 | RTI after the blocked handler, including 43 automatic port retries. |
| 3300587458 | The same slot resumes at `$D485`. The next 404 CPU clocks lead to RTS at `$D49B`. |
| 3300611908 | `$812B` clears `$09CE` before a new pass can use it. |

The display advances the NMI count once. The passes, player logic and
seed stay at 18, 104 and 7650. No transfer queue drains. The clock finishes
the interrupted pass, then `BeginDisplay` returns null once without another
clock advance or controller sample. The next pass and player dispatch
occur on display 2007. In the earlier control, the camera also crosses a
column on 1994 but the post is cleared before 1995. A camera crossing
alone cannot select a skipped update.

The [record tests](../../XSharp.Tests/X2SpritePreparationTests.cs) isolate
the interrupted instruction. Two uninterrupted Gap controls start at the
earlier `$D36D` boundary. Synthetic cases vary the absolute phase, queue
membership, player visibility and the JSL handoff.

### From the camera return through the ordinary small pool

[PrepareAfterCamera](../../XSharp.Gameplay.X2/X2SpriteCommandClock.cs)
begins at `$CF2F` after the [camera RTS](native-code/x2/x2-event-0d.md).
The caller supplies that CPU phase and the current low WRAM, including
`$E8..ED` lengths from earlier projectiles and enemies. Supply the
weather queue inputs described below. An active palette slot requires
bank 06 for its bounds. A camera crossing also needs bank 29.

The [ordinary sweep](../../XSharp.Gameplay.X2/X2SpritePreparationClock.SmallObjects.cs)
visits all 40 slots in order. The early particles share the later
particle handler and capacity check. A successful early submission can
fill `$E9` before a later particle runs. An active routine-four
[palette actor](native-code/x2/x2-pool-f653-33.md) before the weather
owner uses the [same bounds](../../XSharp.Gameplay.X2/X2PaletteUploadTask.cs)
as the upload task. Only a rejection on X or Y is supported here.
No palette data is needed on this path. The gate, metadata, subsequent
slots and queue limits are checked before any clocks are charged.

For the delayed pass, the shot is already in `$E9` at 3300442892,
line 123 H=108. The first particle is one pixel beyond the right
limit. The second initializes without submission. The player has
X=495, outside the palette selector's `[0,384)` interval. Its
27 instructions cost 740 intrinsic clocks. From `$CF2F` through
arrival at `$07:F6C9`, the 209 instructions take 6,038 clocks plus
five transfers costing 360 and five refreshes costing 200. The weather
handler starts at 3300449490.

Across the 15 complete Basic intervals, the
[post-camera tests](../../XSharp.Tests/X2SpriteSmallPoolTests.cs)
compare each predicted blocked NMI with the next display's independent
hold label. Only the pass preceding display 2006 has a blocked NMI
before command zero. Holding the actor state fixed and moving the same
CPU entrance 20 lines earlier puts command entry ahead of the edge.
An uninterrupted preparation alone leaves the later device and decoder
work unresolved. The six later hold labels lack post-camera CPU phases
in these scheduler captures.

### Outgoing weather fade and clear successor

[PrepareFromWeather](../../XSharp.Gameplay.X2/X2SpriteCommandClock.cs)
starts at `$07:F6C9` after the normal JSL. The
[handler](native-code/x2/x2-pool-f653-19.md) advances the seed once on
the ordinary outdoor path. Its [selection](../../XSharp.Gameplay.X2/X2WeatherSelection.cs)
must remain in the same low band. Timing uses the live logic counter,
player coordinates and mode, seed and small owner state in addition to
the inputs for the weather return below.

| Upper WRAM | When the handler needs it |
| --- | --- |
| `$7F:CDB0` word | Every supported visit needs a timer of 2 through 600 before decrement. A request at zero would take the queue editing path. |
| `$7F:CDA2` | Action two, saved phase six requires the busy gate set to one. The ring is skipped. |
| `$7F:CD90` indexed by `$7F:CDA0` | Phase zero loads the current head. Only a known zero successor is covered. This branch skips the busy gate. |

Before advancing the owner, pass the result of
[`WeatherSelectionController.QueueForVisit(lowRam)`](../../XSharp.Gameplay.X2/WeatherSelectionController.cs)
to either timing entry. The [low-band history](x2-sponge-weather.md)
requires an uninterrupted ordinary selector sequence without external
weather requests. A low-WRAM import needs a change of region before the
refresh word is known. The query checks the active slot, saved and working
phases, published weather, row controls and next logic counter. It takes
no RNG draw and consumes no queue work. Only the ordinary controller
update advances that history.

When the upper WRAM is available, the complete queue window can still be
read with [`X2WeatherQueueInput.FromUpperMemory`](../../XSharp.Gameplay.X2/X2WeatherHandler.cs).
The output reports the next timing controls, seed and return time. The
host retains the row payloads, descriptor publication and other actor
writes.

At `$F940` the prior transition count selects the path. A count of 12
clears the descriptor requests for the next NMI. Otherwise the count
increments every fourth logic update before the
[33 row pairs](native-code/x2/x2-service-07fe93.md) are written.
Every extra shift adds 114 clocks to **each** pair even when its sample
is already zero. The [header writer](native-code/x2/x2-shared-07fda2.md)
builds seven 32-line runs. Both helpers select the alternate page
together. All [instructions](../../XSharp.Gameplay.X2/X2SpritePreparationClock.Weather.cs)
share the existing published HDMA and interrupt clock through command
entry. The request clear does not cancel a published pair.

On the delayed pass the entry is 3300449490 at line 127 H=1250.
The logic counter is 104 and the attenuation count advances from 11 to
12. The 2,697 instructions consume 78,970 intrinsic clocks. Sixty-two
transfers add 4,088 clocks and 63 refreshes add 2,520, giving the
observed return at 3300535068. The following visit clears the requests.
Only the visit after that loads the clear-weather command.

[Tests](../../XSharp.Tests/X2WeatherHandlerTests.cs) compare both paths
across all 15 complete intervals. The preceding 64 wet and 39 dry visits
give a remaining budget of 562, a busy gate of one and a clear successor.
The [live controller test](../../XSharp.Tests/X2WeatherTimingIntegrationTests.cs)
reaches the delayed pass with 550, then 549 after the admitted update.
The held display takes no further visit. These upper bytes follow from
the queue writes. The capture independently verifies low-memory controls
only. Starting at the camera return still requires the preceding CPU
phase, actor state and queue lengths. Timing the queue edit itself,
other weather actions and a concurrent camera allocation remains
unsupported.

### From the weather return through the remaining small slots

[PrepareAfterWeather](../../XSharp.Gameplay.X2/X2SpriteCommandClock.cs)
starts at the RTS at `$00:F758` immediately after the
[weather handler](native-code/x2/x2-pool-f653-19.md) returns. The single
active routine-two weather owner identifies the current slot. Supply the
CPU clock and live low WRAM including the six `$E8..ED` counts at that
point. Earlier slots have already contributed to those counts. This
[remaining scan](../../XSharp.Gameplay.X2/X2SpritePreparationClock.Dust.cs)
uses the [ordinary loop](native-code/x2/x2-actor-beetron.md) through
`$D02C`. It predicts later submissions on a private copy, preserving
the caller's memory. The existing trigger, HUD, camera, HDMA and queue
checks apply to the whole interval.

A [departure particle](native-code/x2/x2-actor-croaker-hopper.md)
enters the small pool with ID and action `$10`, preset `$14`, attribute
`$34`, zero X velocity and upward velocity `$0100`. The
[shared handler](native-code/x2/x2-shared-03909e.md) consumes that
preset when initializing sheet `$17` animation zero. Its first visit
returns to `$F72F` without drawing. A prior negative marker retires it.
Otherwise it advances the [script](native-code/x2/x2-actor-barite-laser.md),
moves up one pixel preserving fractions, then enters
[`$D859`](native-code/x2/x2-service-00d834.md), even on the update
that loads the marker. Clipping uses the new Y. Only visible particles
with space in `$E9` increase the record count. The
[headless stage](../../XSharp.Gameplay.X2/X2NormalStageTasks.Effects.cs)
uses the [same transition](../../XSharp.Gameplay.X2/X2RisingDust.cs)
for existing particles, keeping stationary wall effects in `$EA`.

| Delayed pass | Master clock | Observation |
| --- | ---: | --- |
| `$F758` | 3300535068 | Line 190 H=896. The weather owner is `$1878`. One earlier record is in `$E9`. |
| `$03:EAC3` | 3300535604 | First moving particle at `$1898`. |
| `$D859` | 3300537658 | This particle has just loaded its terminal frame. |
| `$03:EAC3` | 3300548800 | After four entries, the new particle at `$1918` initializes. |
| `$F72F` | 3300550798 | The new particle returned without a fifth append. |
| `$CF3C` | 3300557554 | Inactive slots scanned, with five records now in `$E9`. |

The 794 instructions from `$F758` to `$CF3C` take 20,676 intrinsic
clocks. Seventeen transfers add 1,170 clocks and sixteen refreshes add
640. [Tests](../../XSharp.Tests/X2RisingDustTimingTests.cs) cover the
15 complete intervals and vary animation, visibility, cursor, saturation
and malformed state. This entry expects the return clock. The earlier
entry above can compute it for the reviewed weather visits. Creation
of new particles takes place before both entries.

### Empty trigger and auxiliary scans

[PrepareAfterSmallObjects](../../XSharp.Gameplay.X2/X2SpriteCommandClock.cs)
starts at `$CF3C` after the `$D02C` RTS. In the 15 complete Basic
intervals the live display post is `$FF`. Both ordinary pool gates are
clear. The [trigger scan](native-code/x2/x2-event-dispatch.md) checks
16 activation bytes in `$1D18..1E08`. The
[auxiliary scan](native-code/x2/x2-service-08b97c.md) checks three more
at `$0AE8`, `$0B08` and `$0B28`. Each header is zero. Only the first
byte activates a slot. A frame-end snapshot can already have `$09CE`
cleared, so use the live post recorded at the entry.

Both [empty loops](../../XSharp.Gameplay.X2/X2SpritePreparationClock.Pools.cs)
set a non-page-aligned direct page for every slot. The header read has
an extra six-clock idle. A taken iteration costs 194 clocks. The last
iteration in each pool saves six. Together the gate, the two scans and
PLD/PLP take 185 instructions and 4,104 intrinsic clocks. For the delayed
pass the initial clock is 3300557554 at line 207 H=194.

| Line | Instruction at halt | Halt H | CPU cycle | Synchronize | Bus | Resume | Extra clocks |
| ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 207 | `$D077` CMP | 1118 | 8 | 2 | 56 | 6 | 64 |
| 208 | `$D066` LDA | 1112 | 6 | 4 | 56 | 6 | 66 |
| 209 | `$CF85` TCD | 1116 | 8 | 4 | 56 | 4 | 64 |

These modeled transfers and three refreshes give the observed `$CF4E`
arrival at 3300561972. The same interrupt and HDMA state continue through
the rest of preparation. [Tests](../../XSharp.Tests/X2SpriteTriggerTests.cs)
vary the masks, final transfer and interrupt phase. This entry requires
empty trigger headers and ordinary pool gates. The
[armor path](x2-moth-interrupt-boundary.md) accepts class-zero auxiliary
slots and separates the costs of copying and submitting them.
Use the weather return entry above to include the
remaining small-object handlers.

### From the main return through the HUD

[PrepareFromMain](../../XSharp.Gameplay.X2/X2SpriteCommandClock.cs)
takes the clock at `$CF4E`, low WRAM and the six live priority lengths.
It returns the times at `$DC50`, `$D25A` and `$D36D` and advances the CPU to
`$7E:2680`. The [prefix](../../XSharp.Gameplay.X2/X2SpritePreparationClock.Hud.cs)
uses the two camera positions and [event directory](native-code/x2/x2-event-dispatch.md).
Supply bank 29 for a crossing. On input 1994, camera X went from 384
to 383. The [stage 02 directory](native-placements/x2.md) jumps from
column `$08` to `$0D`, so column `$0B` takes the empty lookup.

The [camera scan](../../XSharp.Gameplay.X2/X2CameraEventScan.cs) visits
each placement once per search. Without HDMA, the post-main clock steps
the instructions for height misses, occupied markers and the exit at the
first subsequent miss. Each initial miss adds 326 clocks. The first
occupied record adds 386 clocks through the end of a column, with 440 for
each subsequent occupied record. A final height miss adds 172 clocks.
The [allocation clock](../../XSharp.Gameplay.X2/X2SpritePreparationClock.Placement.cs)
also follows the free-marker path, including occupied header words, the
full pool return and publication. This covers the reviewed trigger,
Scriver and [placed life](x2-moth-interrupt-boundary.md#when-the-last-marker-is-free)
paths. Each new claim is visible on a subsequent strip.
The weather HDMA path still requires empty columns. Without HDMA, the
earlier entries can follow a populated column with a live item link.

At sample 483 of the Moth neons capture, `$013A=$9904` and `$0134=$DCD8`
place the active task in the vertical strip search. `$00=$0321` and
`$06=2` identify the ninth of ten columns. The stage 01 rows for this
search give seven initial misses and a linked item at `$FA34` followed
by one miss. [Tests](../../XSharp.Tests/X2CameraColumnInterruptTests.cs)
use synthetic interrupt phases around the height reads and marker test.
The capture does not establish the CPU phase at `$CF4E`. The
[posted task](x2-moth-interrupt-boundary.md) covers both armor copies
and the return to the scheduler. The linked item belongs to the tenth
column, after the interruption in the ninth. The earlier armed player
dispatch still requires a separate measurement.

The [pause check](native-code/x2/x2-pause-open.md) can reject at any
of its four gates without HDMA. Weather HDMA requires the rejection at
`$9F55`. The ordinary [HUD](native-code/x2/x2-shared-00d4bb.md)
uses selectors 0 and 4 and a zero word at `$1F1F`. The filled loop skips a
partial segment for an exact multiple of eight. The empty loop always
writes its last segment. The two Gap instruction logs include that extra
filled segment at 18 of 18. They give 10,038 HUD clocks over 441
instructions. At 16 of 16 the earlier branch gives 9,666 clocks over 423.

For the delayed Basic pass, PLP at `$CF4D` leaves the CPU at line 210 H=520.
Each interval includes the instruction calling the next routine.

| From | To | Intrinsic | Refresh | HDMA | Arrival |
| --- | --- | ---: | ---: | ---: | ---: |
| `$CF4E` at 3300561972 | `$DC50` | 88 | 40 | 0 | 3300562100 |
| `$DC50` | `$D25A` | 1,018 | 0 | 72 | 3300563190 |
| `$D25A` | `$D36D` | 9,666 | 320 | 530 | 3300573706 |

The transfers on lines 210 through 218 add 72, 72, 66, 64, 64, 72, 64,
64 and 64 clocks. With the mask clear the first list starts at
3300573104. [Prefix tests](../../XSharp.Tests/X2SpriteHudTests.cs)
check all 15 complete Basic intervals, both Gap controls, camera direction,
health clamping and the sampling point at `$D4AD`. Their stage directory
is synthetic. The caller still supplies the initial CPU phase and the
queue lengths before the display clears them.

### Weather HDMA during the queue scans

[PrepareLists](../../XSharp.Gameplay.X2/X2SpriteCommandClock.cs) starts
at the observed `$D36D` entry. Supply the six live queue lengths and
the low WRAM containing the [published weather channels](native-code/x2/x2-service-07fe93.md).
At `$7E:2316`, `$C4` supplies the active mask. The next request bytes at
`$08DF` and `$08E6` can already differ. On 2007 those requests are zero
while mask `$30` still selects both channels. On 2008 the mask is zero.
The pair uses indirect mode two and the two published tables at `$0916`
and `$0936`. Each has seven `$A0` runs of 32 repeated words followed by
zero. The pending tables at `$0966` and `$0986` are for a later publication.

The [bus calculation](../../XSharp.Gameplay.X2/X2SpriteHdma.cs) requests
HDMA at H=1104, allows one more CPU cycle to arm it, then uses the
following cycle's length for [resume alignment](../../XSharpShared/Engine/Parity/SnesDmaTiming.cs).
Each line spends eight clocks on startup, sixteen for two channel counters
and thirty-two for two words. A shared reload reads four more address
bytes. At the terminator the final channel reads only one address byte,
giving three extra bytes in total. The divider and halted CPU cycle
determine the remaining delay.

| Line | Halt H | CPU cycle | Synchronize | Bus | Resume | Extra clocks |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 219 | 1116 | 6 | 4 | 56 | 6 | 66 |
| 220 | 1114 | 8 | 2 | 56 | 6 | 64 |
| 221 | 1118 | 8 | 2 | 56 | 6 | 64 |
| 222 | 1116 | 8 | 8 | 56 | 8 | 72 |
| 223 | 1116 | 8 | 4 | 80 | 4 | 88 |

For the delayed pass, the observed entry is 3300573706 at line 218 H=1342.
The first 6,362 intrinsic clocks, 200 refresh clocks and 354 HDMA clocks
reach the fourth record at 3300580622. The blocked interrupt then returns
to the original list and the call to `$7E:2680` begins at 3300601424.
With the same inputs and an inactive mask, the handler starts 26 clocks
later and the command starts 356 clocks early.

The [HDMA tests](../../XSharp.Tests/X2SpriteHdmaTests.cs) check the end
of all 15 complete list intervals in this probe and the blocked service.
They also vary the table lengths and the phase of the preceding JSR.
The [source receipt](../../XSharp.Tests/Fixtures/X2/basic-weather-source.json)
identifies the matching scene memory. This component covers synchronized
indirect runs with both channels active or a zero mask. It assumes stable
descriptor layouts, the current field's setup and no simultaneous general DMA.
The caller owns timing before the chosen entry and after `$7E:2680`.
Normal gameplay admission and aggregate main work remain limited to the
no-HDMA profile. These checks do not predict the full scene from frame zero.

The private scheduler CSV has SHA-256
`603977EBA54E7548FDCCF22F764D6FFE40F50DE659D2E09AE08AD8F4E3F91FC8`.
The companion frame CSV has SHA-256
`D049965BB1892FB84EA3B8571DC6F0E4512E796F4711C6A94A2253F24E224872`.

## Measuring command zero

[The work calculation](../../XSharp.Gameplay.X2/X2Cx4SpriteWork.cs) follows
[page 00](native-cx4-programs/program.md#page-00). Supply the headerless
image, camera Y, the reserved OAM count at `$E4`, and ordered actor records.
For each record, group and frame select the two pointer tables. The calculation
reads only timing-relevant metadata. It counts accepted and rejected
components, mirror paths, every fourth high-table write, the 128-entry exit
and the loop clearing unused entries. No tile or sprite output is produced.

The [device's execution loop](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/processor/hg51b/hg51b.cpp) spends one
clock per instruction. Taken jumps add two and a taken skip adds one in the
[control operations](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/processor/hg51b/instructions.cpp). With the
[reviewed wait settings](native-cx4-programs/README.md), a
[ROM bus request](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/processor/hg51b/registers.cpp) starts with five clocks.
The increment and WAIT fetch consume two, leaving three more for that WAIT.
A program page miss costs 256 word waits. The residency of the previous
program page and that of page zero are separate host inputs. The
[page-select write and command write](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/coprocessor/hitachidsp/memory.cpp)
use different program-bank state.

[The sprite command clock](../../XSharp.Gameplay.X2/X2SpriteCommandClock.cs)
starts at `$7E:2680` with the device idle. It assumes the
[20 MHz oscillator](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/cartridge/load.cpp), the
[NTSC colorburst](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/emulator/emulator.hpp) times six, and the core's
[delayed synchronization profile](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/interface/configuration.hpp).
With [scanline synchronization](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/cpu/timing.cpp), the running bit
can first change on a line boundary. The first synchronization after a write
accounts for work since the preceding synchronization. The core debits a
whole CPU step before advancing the counter, so work on the device depends
on the step crossing each of the two line edges.

During a masked command wait the two status loops use the same 78-clock
iteration. Nine eight-clock reads split into 4 + 4, followed by a single
six-clock branch idle. The successful page read starts 126 clocks before
the command write. If the write is at horizontal clock H, the preceding
line crossed at phase `(126 - H) mod 78`. The first successful read strobe
is at H minus 90, between 0 and 76. This also applies after a cache miss.
For a later edge L lines away and E physical clocks from that first
edge, the command loop crosses it at `(E - 40L - H) mod 78`. E includes
the odd-field short line. The device receives E plus the last step's
remaining clocks minus the first step's remaining clocks. The intervening
refresh stalls affect only the CPU loop phase.

The model retains the six-clock uncertainty bound outside that uninterrupted
poll sequence. It always bounds the unknown device divider phase. If the
bounds disagree on the retirement line it raises `NotSupportedException`
and leaves the live clock at the device write. The status comparison uses
the [read strobe](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/cpu/memory.cpp) four clocks before LDA ends. Only
bit six is predicted. The ordinary case has the existing display post set,
so a deferred NMI uses blocked service and cannot admit a second pass.

| CPU origin at `$CF4E` | Records | Accepted | Device clocks | Page select H | Page reads | Command reads | Slot one |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 4641952254 | 3 | 13 | 2864 | 26 | 18 | 50 | 4641978550 |
| 4767381882 | 1 | 10 | 2407 | 990 | 6 | 33 | 4767401724 |

The [ROM-backed tests](../../XSharp.Tests/X2SpriteCommandClockTests.cs)
use actor register observations and assume resident pages in both windows.
The read counts are outputs. A resident page is consistent with the first
ready sample immediately after the next line in both cases. Cache history
and oscillator selection were not independently captured. Tests also cover
cache misses, the mask/restore interval and a read straddling a line.
[Component tests](../../XSharp.Tests/X2Cx4SpriteWorkTests.cs) use synthetic
metadata to cover clipping, flipping, grouping and early termination.

## Evidence limits

The USA image SHA-1 is `637079014421563283CDED6AEAA0604597B2E33C`.
The LF-normalized private post-main instruction log has SHA-256
`350ED88BA605DEEE029FED5EA406E755E8EDCA9AFBE6FC88A1E24B3B2129064A`.
The corresponding decoder log has SHA-256
`6B202C8037A47CED402683108A29764DA289662F59F57F75A2BDFE143A58677D`.
Source phases are independently observed in the
[task boundaries](gap-graphics-scheduler-boundaries.csv) and
[workload intervals](gap-graphics-workload-phases.csv). These component
checks do not establish initial actor selection, whole-movie timing,
physical hardware behavior or full scene parity.
