# P04 and B90 · Weather visits on the Wire Sponge recordings

**Basic Movements** passes the first pedestal four times. Every initialized
sample has 64 HP, damage timer zero and the same collision descriptor. The
automatic owner changes the applied weather eight times. **Gap Jumps** stays
in region 24 with no orb and no change of applied weather. Neither recording
establishes a weapon contact. See the [independent contact and queue
controls](../native-weather/commands.md) for that branch.

## Reading the owner and the pedestal

Use sample zero for the imported state. The low-memory comparison below uses
the checked Linux BSNESv115+ runs. The [recording catalog](linux-wram.json)
also has a historical low-memory reference for Gap Jumps. Basic Movements
has only the Linux series in this check. Each transition is identified by
its first sample after the corresponding controller input.

| Basic Movements samples occupied | Slot | New region 6 at X | Light 0 | Return to region 3 at X | Light 1 |
| --- | --- | --- | ---: | --- | ---: |
| 1889–1982 | `$0D98` | 1890 at 577 | 1891 | 1954 at 575 | 2008 |
| 2125–2244 | `$0D98` | 2126 at 578 | 2127 | 2215 at 576 | 2264 |
| 2387–2587 | `$0D98` | 2388 at 577 | 2389 | 2556 at 576 | 2608 |
| 2713–2843 | `$0D58` | 2714 at 578 | 2715 | 2799 at 576 | 2850 |

The type 3 ID `$20` actor points to marker 8 at `$7E:FA2A`, origin
(720,848). Each reservation has player (576,927), camera (448,784) and
mode zero. Old fields can survive until initialization. The four HP bytes
are 0, 64, 64 and 3, and the last feedback timer still reads 255. At the
next sample each record has mode 2 and descriptor `$C8B9`. These values
hold for all 542 initialized samples. The [placement control](../native-weather/admission.md)
tests a separate actor factory.

The ID `$19` owner stays in `$1878` in both recordings. Read the region
at offset 16, action at 2, phase at 3 and applied light at `$1F53`.
On the first return, action 2 and phase 6 persist across display 2006.
Action and phase both clear on 2007. Light 1 first appears on 2008.

## Which clock advances the transition

| Recording | Inputs | Changes of `$09CB` | Early visits without a change of `$09CC` | Repeated displays |
| --- | ---: | ---: | ---: | --- |
| Basic Movements | 6,842 | 6,835 | 142 | 2006, 2567, 2577, 2587, 2606, 2819, 2845 |
| Gap Jumps | 4,186 | 4,185 | 0 | 2185 |

In the [compiled control](../../../tools/parity/test_x2_wire_weather_managed.py)
at `ec8ed7b1`, import the steady low state with
`X2WeatherTransition.Restore`. Call `X2WeatherSelection.TrySelect` with
the final integer player position of each sample. All four low random
outcomes agree along both routes. Run `Advance` only on a change of
`$09CB`, passing the observed `$09CC`. All 11,028 comparisons agree on
region, candidate, applied light, action, phase, transition, hold, toggle
and row timer. The queue budget is unavailable from low memory until
the first region change. From that point the reported timing control
agrees with the independent arithmetic rule of reloading 600 on a region
change or expiry and decrementing once per visit elsewhere. Gap Jumps
never supplies this synchronization point.

In a second control, advance on every display and add one synthetic
logic tick for each missed visit. Basic Movements first leaves action 2
and phase 6 one sample early at 2006. Returns to light 1 now occur on
2007, 2263, 2603 and 2847. Applied light differs on ten displays. Gap
Jumps has no observable change in those fields. These are isolated
component calls with the recorded positions and counters. They do not
establish how the engine schedules those calls or draws a pedestal.

## A high-memory difference before the first crossing

The [CPU control](../../../tools/parity/native_x2_wire_seed.py) independently
executes the first eight inputs using the archived state and local X2 USA
image. The paused branch at `$00:8103` has PC `$8105` and memory address
`$8104` on both routes. The active stack return and remaining clock debt
distinguish the two halves of the displacement read. The first vector
arrives at +132 clocks with return `$8103` on Basic Movements and at +106
with return `$8100` on Gap Jumps. All 131,072 compared bytes agree.

Repeat from the same state after setting only the refresh word
`$7F:CDB0` to zero. The automatic visit now takes `$07:FD27` once,
keeps both queue indices unchanged and reloads 600. It ends the eighth
visit at 593. Both first commands reach `$7E:2680` 538 usable master
clocks later with the same DSP workload. The page and command status
reads account for the different net effects. Entry and end are measured
from the field boundary with refresh stalls removed.

| First visit | Imported timer | Entry before → after | Reads before → after | End before → after | First low difference |
| --- | ---: | --- | --- | --- | --- |
| Basic Movements | 579 | 46100 → 46638 | 16+16 → 9+16 | 51744 → 51736 | 6, `$02FD` |
| Gap Jumps | 171 | 114450 → 114988 | 5+51 → 15+51 | 121998 → 123316 | 2, `$02FD` |

The only changed low byte in these eight-input controls is the saved
return PC low byte. It differs at 6 on Basic Movements and 2–7 on Gap
Jumps. A stable light and matching actor state cannot establish which
clock phase should enter the next interrupt.

## Reproduce

Run `python tools/parity/test_x2_wire_seed.py` for the public guards.
Set `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_SCENE_DIR` to rerun the cold
starts and inspect the full low-memory series. Run
`python tools/parity/test_x2_wire_weather_managed.py` with the same
scene directory and `XSHARP_TEST_CLOCK_BUILD` pointing to the compiled
.NET 9 assemblies for the managed comparison. The [receipt](p04-wire-weather.json)
contains the clocks, addresses and state changes. It excludes recording
inputs, game data and transfer contents.
