# P04 · Full X2 Wire Sponge runs from archived state

**Only one of the 52 interrupted fields in Gap Jumps costs a player visit.**
In Basic Movements all seven do. Five of those seven also defer the
CX4 command. The other two reach the command in the original field
and resume after the interrupt without a new player visit.

| Recording | Inputs | Low bytes checked | Task-zero visits | Player visits | Commands | Interruptions outside idle |
|---|---:|---:|---:|---:|---:|---:|
| Gap Jumps | 4,186 | 34,299,904 | 4,185 | 4,185 | 4,185 | 52 |
| Basic Movements | 6,842 | 56,057,856 | 6,835 | 6,693 | 6,835 | 7 |

The [CPU replay](../../../tools/parity/native_x2_wire_full.py) restores
the [two archived wait loops](p04-wire-weather.md), including the last
fetch half and clock debt. It uses the pinned X2 USA image, controller
words and saved state. The 8,192 low WRAM bytes of sample zero and each
subsequent sample agree with the independently recorded series. No later
position, hold index, phase, register or DMA value enters the prediction.
Absolute arrival clocks and inner instruction counts below are model
outputs. Low-memory agreement does not independently verify every clock.

## Gap Jumps

All 4,186 vectors transfer OAM. 4,134 arrive during idle and 52 during
task work with the previous post clear. On 51 of those 52 the resumed
decoder reaches $00:8186 between 22 and 3,798 usable clocks after RTI
completes. Slot six yields at $00:819D with S=$02B5 and $09CE=$FF.
The first $00:8186 to $00:8105 interval is 472 usable clocks in every
one of these 51 cases. The resumed work and player can share a field.

The exception remains [2185](p04-wire-gap.md). The fresh producer at
2184 replaces a suspended task. On 2185 the decoder returns without a
new checkpoint, task zero, player or command. The ten further non-idle
vectors after the earlier 2,186-input control all lead to player visits.
The last arrives on 2203. No additional skipped display is needed to
explain this native route.

## Basic Movements

The first 142 task-zero visits advance $09CB without the main player pass.
The seven later interrupted tasks still have $09CE=$FF at the boundary.
Their following vectors suppress transfers. On those seven displays
both $09CB and $09CC stay fixed. The [first column test](p04-wire-basic.md)
identifies why the first split occurs. Keep the input schedule running
across all seven splits.

The table names the instruction interrupted on field *i*. Start and
sample are usable clocks relative to the boundary. Return PC and vector
delay belong to *i+1*. The delay includes refresh and interrupt entry.
The last column locates the command associated with the admitted
work on *i*.

| Field i | Site | Start | Sample | Return PC | Vector delay | Command field |
|---:|---|---:|---:|---|---:|---:|
| 2005 | `$00D484` | +6 | +14 | `$00D485` | 116 | 2006 |
| 2566 | `$00D456` | -30 | +8 | `$00D459` | 110 | 2567 |
| 2576 | `$00D485` | -10 | +38 | `$00D487` | 140 | 2577 |
| 2586 | `$00D9DF` | -12 | +10 | `$00D9E1` | 112 | 2587 |
| 2605 | `$00811A` | +6 | +14 | `$00811C` | 116 | 2605 |
| 2818 | `$7E26D4` | +6788 | +6824 | `$00D2AA` | 7,126 | 2818 |
| 2844 | `$00D485` | -22 | +26 | `$00D487` | 128 | 2845 |

The [submission loop](../native-code/x2/x2-service-00d25a.md)
accounts for four interruptions. At 2586 a Y store at $00:D9DF runs
with D=$1898. All five of these reach the command on the resumed field.
At 2605 the [slot scan](../native-code/x2/x2-boot-scheduler.md)
already reached $00:811A. At 2818 the command runs through the boundary
with NMI masked. The interrupt becomes eligible at $7E:26D4. Its
completion at +6,832 usable clocks plus 94 clocks of vector entry and
five 40-clock refresh intervals gives +7,126. The stacked return is
$00:D2AA. Treating this as another interrupted submission would move
the command to the wrong field.

Scroll HDMA runs on 1892–2007, 2128–2263, 2390–2607 and 2716–2849.
Both channels remain active through 225 requests per field including
initialization. These 604 fields consume 9,049,880 clocks, of which
5,788,054 precede the return to idle or the interrupt. All seven splits
occur with the full field's HDMA cost charged to active work. Gap Jumps
has no such fields.

## Heart acquisition and the weather owner

The item at $1518 sets the seven gates on 3705. Position stays
(6559,210265) in 1/256 px through 3794. There are still 89 consecutive
player calls at $00:CEA4 on 3706–3794. The interval from $00:CE75
is 458 clocks there and 596 on the adjacent controls. Current and
maximum HP rise from 16 to 17 on 3789, then to 18 on 3793. The gate
clears on 3794 and motion resumes on 3795. This is the
[Heart Tank path](p01-moth-workers.md), distinct from ordinary health
refills.

As in [Moth](p01-moth-full.md), retain the seven CPU-owned HUD flags
through the intervening commands. Each $01:E52E loop on 3786–3793
reads them in descending order. The control checks all 56 addresses,
every $01:E533 toggle and the $01:E541 restoration on 3794. The
[short-slot gate](b90-wire-heart.md) omits the owner timer read on
those 89 restricted visits. Thus $07:F771 runs 6,746 times on Basic
Movements and 4,185 times on Gap Jumps. Neither recording has an
occupied type-three $1A Sole Solar slot in the predicted fields.
The [stem](b91-solar-attachments.md) and [rider](b92-solar-contact.md)
trials use separate controlled starts.

## Work totals and reproduction

| Recording | CX4 ticks | Extra polls | OBJ parts | DMA strobes | Bytes transferred |
|---|---:|---:|---:|---:|---:|
| Gap Jumps | 14,079,436 | 247,347 | 75,820 | 9,676 | 3,618,272 |
| Basic Movements | 20,933,327 | 377,521 | 102,416 | 13,758 | 5,977,168 |

Extra polls exclude the first page and command reads at each issue.
DMA sizes exclude HDMA. The [receipt](p04-wire-full.json) records counts
and all 59 boundary cases. Each edge row contains the field, instruction
address, start, sample, end, return PC, vector delay and direct page
at vector entry. The run does not check transferred contents or rendering.
Neither an assisted engine replay nor a new XSharp build is used here.

Run `python tools/parity/test_x2_wire_full.py` for the public checks.
Set `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_SCENE_DIR` to the local image and
verified scene directory, plus `XSHARP_TEST_WIRE_FULL=1` for the long CPU test.
Regenerate with the image configured and the scene directory as argument.

```sh
python tools/parity/native_x2_wire_full.py "$XSHARP_TEST_SCENE_DIR"
```
