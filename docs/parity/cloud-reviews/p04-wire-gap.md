# P04 · Why Gap Jumps loses display 2185

The interrupt arrives **inside the last decoder group**. The NMI runs,
posts a fresh `$FF` to `$09CE` and returns to `$00:B2DD`. The task
finishes before another checkpoint can observe that post. The scheduler
clears it at `$00:8125` and waits. There is no `$00:8105` admission or
`$00:CEA4` player visit on 2185. Both return on 2186.

The [CPU replay](../../../tools/parity/native_x2_wire_gap.py) starts
with the [archived wait loop](p04-wire-weather.md) and consumes the
first 2,186 controller inputs. It compares all 17,915,904 low-memory
bytes including state zero. There are 2,144 ordinary waits and 42
interrupts that resume a task after the prior post cleared. Of those
42, only 2185 loses the player visit. The validator reads later memory
and clock fixtures after prediction. No display list controls admission.

## Two requests, two outcomes

Both requests reach the same [worker](../native-code/x2/x2-resource-worker.md).
Checkpoint numbers start at zero. Work counts CPU master clocks. Elapsed
includes refresh and interrupt service.

| Inputs | Checkpoint interrupted | Work | Elapsed | Destination bytes left at its end | Next checkpoint |
| --- | ---: | ---: | ---: | ---: | --- |
| 1833–1834 | 58 | 3058 | 21172 | 32 | 59 resumes through `$8156` |
| 2184–2185 | 63 | 3116 | 21180 | 0 | No further poll |

At 1834, the vector starts 118 physical clocks after V225. The saved
return is `$B2DF`. The next `$8186` tests the new post at +19958.
Admission follows at +20430, the player at +24622 and the last-slot
clear at +148276. The destination index is 320 both when the task
yields and when `$8156` resumes it. Only the post changes, from
255 to zero.

On 2184 a new producer start at `$8145` takes the fresh stack at
`$017F` and discards the old continuation. The last `$8184` begins
1,618 physical clocks before the next V225, or 1,578 CPU clocks after
removing one refresh. The following `BIT` reads zero. At +12 the
store at `$B2DA` starts. It accepts NMI at +42 and finishes at +50.
On 2185 the vector enters at +144, the terminal instruction at
`$B342` starts at +19562 and slot six retires at `$8157` at +19610.
The fresh post is still 255 on entry to `$8125` at +19870.

The two requests independently reproduce all 128 records in the
[decoder fixture](../../../XSharp.Tests/Fixtures/X2/graphics-decode-cpu-gap.csv)
and all 11,999 ordinary instruction intervals in the
[refresh fixture](../../../XSharp.Tests/Fixtures/X2/snes-ntsc-refresh-gap.csv.gz).
Their three continuous spans start at absolute clocks 4641982264,
4642282512 and 4767405438. The short intervals total 321,158 intrinsic
and 330,878 elapsed clocks. The difference accounts for 243 refreshes.
The long interruptions are included separately in the checkpoint totals.

## A two-clock control

Fork the CPU after display 2183. Keep every register, input, workload
and queue. Insert a synthetic delay once at `$D2AA`, after the command
has returned on 2184. The zero-delay fork agrees with the continuous
trajectory on low memory, interrupt decisions and each shared callback.
Times below are physical master clocks relative to V225 of 2185.

| Added CPU clocks | Last `$8184` | Instruction accepting NMI | Return | Player |
| ---: | ---: | --- | --- | --- |
| 0 | −1618 | `$B2DA` at +42 | `$B2DD` | Absent |
| 1566 | −12 | `$8186` at +34 | `$8189` | Absent |
| 1568 | −10 | `$8184` at +6 | `$8186` | +22708 |

The 22-clock `SEP` samples before its last six clocks. At −12 it
samples at +4, two clocks too soon. The following `BIT` sees zero
before NMI, and `BMI` uses that result after return. At −10 the
sample reaches +6. The interrupt runs first and `BIT` reads 255
at +18004. Slot six yields at +18362 through `$819D`, leaving the
post for the admission at +18516. The additional delay thus restores
a player visit in this controlled case.

## First XSharp difference

Positions and signed velocities use 1/256 pixel units. Positive
vertical velocity points upward. The following values belong to the
native trajectory and its single synthetic timing change.

| 2185 | X | Y | VX | VY | Camera X | RNG | Logic |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Recorded hold | 1380597 | 103898 | 885 | −768 | 5264 | 9873 | 102 |
| +1568 clocks | 1381482 | 104730 | 885 | −832 | 5268 | 22877 | 103 |

The controlled step reaches the position, velocity, camera and RNG
that the unmodified route reaches on 2186. Its motion delta is
(+885,+832,0,−64), exactly the first difference in the archived
[one-step-per-input comparison](../gap-jumps-native-controller-autonomous.json).
The [assisted comparison](../gap-jumps-graphics-load-set-cadence-diagnostic.json)
skips only 2185 and reports 4,187 exact motion samples. These are
historical XSharp runs. The control isolates the effect of one admission
and leaves the cause of the managed scheduling decision, other actors
and displayed output open.

## Reproduce

Run `python tools/parity/test_x2_wire_gap.py` for the public arithmetic,
fixture and [receipt](p04-wire-gap.json) checks. Set
`XSHARP_TEST_ROM_X2` and `XSHARP_TEST_SCENE_DIR` to replay the private
USA image and Gap Jumps recording. The replay retains instruction
timestamps in memory only for the comparison. The receipt contains
state and timing summaries.
