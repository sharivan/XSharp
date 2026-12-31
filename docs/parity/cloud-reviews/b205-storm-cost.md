# X2 B205 | Rain over the moving greenhouse platforms

In the fixed-camera control, the largest measured CPU cost is the two
full-size map color operations. The rain tile expansion and all six
platform actors are small by comparison. [R58](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r58-sponge-rain-and-moving-platforms-b205)
reports 24.83 ms per frame. The report gives no exact camera or stage
texture size. This experiment cannot attribute those 24.83 ms, identify
a Windows bottleneck or close B205. It also identifies one shared cost
with [CF-0 destruction, B202](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r55-cf-0-defeat-performance-b202).

## Why a clear candidate can still draw rain

X2 USA, SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. The [orb fixture](../native-weather/commands.md)
uses the second pedestal, item at (1456,864), and weapon source 2 on
visit 2. Run the small-pool dispatcher at `$00:D008` with owner `$1818`
on ordinary consecutive visits. On 119 place X at (2432,865) with
camera (2304,783) and keep both fixed. The managed control requests 10
directly on 2. The position change deliberately isolates the band switch.
It gives no elapsed travel time from the pedestal to the platform.

The ROM and managed owner agree on region, action-8 lifetime and both
active BG3 scroll bytes for every visit from 105 through 188. The native
ring `$7F:CD90` changes from `0,4,8,10` to `0,4,8,6,0` on 119.
The head stays on 8 until the outgoing program starts. The region selector
now proposes clear weather. Filtering by that proposal would skip real
work for 68 visits, including the peak. The submitted page below is the
managed transfer actor's result. No NMI or PPU timing is inferred.

| Visit | Region | BG3 X,Y | Page | Ramp | Display |
| ---: | ---: | --- | ---: | ---: | --- |
| 105 | 9 | — | — | — | Bridge ends |
| 106 | 9 | 1,175 | 0 | 0 | Initial image |
| 108 | 9 | 3,173 | 1 | 1 | First request |
| 119 | 12 | 142,162 | 4 | 6 | Clear candidate |
| 136 | 12 | 159,145 | 4 | 15 | Wet sample |
| 156 | 12 | 179,125 | 1 | 15 | Exit begins |
| 186 | 12 | 209,95 | 4 | 1 | Last active pass |
| 187 | 12 | — | — | — | Dry sample, `$1F53` still 3 |
| 188 | 12 | — | — | — | Bridge 6 |

## Native boundaries

Offsets are headerless. The excerpts identify the dispatch and operands
used by the control. The ROM's color hardware does the per-pixel addition.
The CPU probe executes the selection, weather state and resource workers.
It does not emulate a video device.

| Bus | Offset | Selected instructions | Consequence |
| --- | --- | --- | --- |
| `$07:FF03` | `$03FF03` | `REP #$20 / LDA $09E0 / CMP #$0400 / BPL` | A16, DB `$06`. Below the Y cutoff the region scan uses three-byte records. |
| `$07:FA81` | `$03FA81` | `LDA #$03 / STA $1F53 / LDA #$02 / STA $03 / STA $0B / STA $7FCDA2` | A8, DP is the owner. Enter rain and mark the transition busy. Later stores put `$02,$13` at `$00C9,$00CA`. |
| `$07:FB61` | `$03FB61` | `REP #$30 / LDA $1C / CLC / ADC $07 / STA $07` | A16 and I16. Step the vertical word by `$FF00` with carry cleared. The next store masks its high byte to `$00BF`. |
| `$07:FB72` | `$03FB72` | `LDA $1A / CLC / ADC $04 / STA $04 / LDA $1E5D / LSR / CLC / ADC $05` | Add one horizontal pixel and half camera X. Mask to eight bits for `$00BD`. |
| `$02:B816` | `$013816` | `LDA $0B / BNE / LDX $01 / BNE` | A8 and I8. Select the child or parent update before the anchor is consumed. |
| `$00:D228` | `$005228` | `REP #$31 / LDX $1F42 / BEQ / LDA $0012,X / ADC $1E5D / SEC / SBC $0005,X` | A16 and I16, carry cleared on entry. Publish the BG2 origin and clear the pending pointer. |
| `$07:9978` | `$039978` | `LDA #$80 / STA $00C8 / LDA #$10 / STA $00C9 / LDA #$37 / STA $00CA` | A8. CF-0 selects the second color window and includes the backdrop. |

The private worker follows `$06:F831` lists `$68` and `$6E`. All 1,024
BG3 map entries repeat a 4×4 cell block. The initial 256 bytes and the
four overlapping 256-byte slices at `$2B:CAA0` (offset `$15CAA0`,
stride 128) form 896 bytes. Page 4 has 54 opaque samples per 32×32
repeat, or 3,024 in 256×224. The independent pixel check applies the
one-scanline bias and saturates each five-bit channel. The other samples
use fixed light, zero here. See [the stage controls](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/x2-storm-rain.md)
for the pulse and interrupted transfers.

## Separating the work

The symbols belong to `ce0f310a6`. The tested source files in
`SOURCES` and the DX9 readback source match [`8a7af9301`](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/SnesColorComposition.cs)
byte for byte. The assemblies come from the earlier revision. The
fixture uses the production actors with a device-free engine, original
slots and muted sound. It holds the platform tick at 1 outside the motor
cue. After one step the parent is at (2432,895), the rider moves from
Y 866 to 865, and the five children are at 1407,1151,895,639,383.
All six are invisible. The held background follows (0,1280), row 5.

The dry and wet grid calls reach a counting `Scene.RenderLayer` sink six
times per priority for each grid. This measures traversal and submission
to the sink. Actual scene drawing, tessellation, X's own physics and the
device remain outside the clock. Grid placeholders are separate from the
next experiment's package-derived color buffers.

| Operation | Median thread µs | Managed bytes per call |
| --- | ---: | ---: |
| Empty call with the same clock | 0.211 | 0 |
| Parent, five contacts and follow | 11.275 | 800 |
| Dry BG2, both priorities | 1.641 | 0 |
| Wet BG2, both priorities | 1.649 | 0 |
| Dry FG, both priorities | 0.829 | 0 |
| Wet FG, both priorities | 1.203 | 0 |
| Dry ConfigureX2WorldColor | 1.798 | 128 |
| Wet ConfigureX2WorldColor | 10.454 | 96 |
| Build the secondary image alone | 8.409 | 0 |

Wet selection already includes building BG3. Do not add the two rows.
Each pair of grid calls covers both priorities. The 256×224 map sample
uses stage 02 default tiles and palettes, no animation or actor art.
The world offset (0,−1) maps screen row zero to foreground row 784
and resident BG2 row 1281. The lower BG2, lower terrain, upper BG2
and upper terrain contribute 0, 40,960, 4,944 and 16,384 nontransparent
source samples before overlap. Drawing upper BG2 over lower terrain
leaves 40,960 nontransparent lower samples.

The wet sample uses the real owner and `X2StormRain.Build`. The CF-0
control applies `ConfigureX2Flash` to **the same** map buffers plus an
opaque black backdrop. It assumes a center of 128 and the ninth growth
step with latched radius 64, inclusive window 64…192 and level 18.
This isolates the operator shared with B202. It does not measure a CF-0
battle, explosion count, transition duration or departure.

| Scale | Rain lower ms | Rain upper ms | Rain sum ms | CF-0 maps ms | CF-0 backdrop ms | CF-0 sum ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 1× | 1.259 | 0.475 | 1.733 | 1.484 | 0.968 | 2.452 |
| 2× | 4.101 | 1.729 | 5.830 | 5.430 | 4.250 | 9.680 |
| 4× | 15.044 | 6.913 | 21.957 | 20.056 | 11.640 | 31.697 |

These are separate `SnesWindowColorFrame.Apply` medians and sums of
medians. The dry path has zero such map transforms. The largest median
allocation among these 15 transforms was 0 bytes. Each output
matches the independent scalar result at all three nearest-neighbor
scales, including repeated rows and the transparent areas. Preallocated
source restoration is outside the timer. Thread CPU uses Linux
`CLOCK_THREAD_CPUTIME_ID` with three warm-up batches and 15 measured
batches. Each batch uses three calls for a color pass, 64 for the
platform group and 128 for the remaining operations. Clock overhead
is included. Host timings vary. No test treats these values as targets.

## What to instrument on Windows

Rain selects secondary BG3 via `$2130/$2131 = $02/$13`. BG1, BG2
and OBJ palettes 4–7 use the addition. The backdrop and palettes 0–3
bypass it. CF-0 uses `$10/$37`, adding inside window two.
Both configurations miss `FixedWhiteAddition`. With all map layers
enabled and no separating rear object, `RenderLowerWorld` finishes one
combined lower pass. `RenderStageColor` adds one upper pass. Each
`FinishSnesPass` reads a full surface into managed memory and uploads
one transformed surface. CF-0 additionally uploads the backdrop without
reading it. The optional logical-size blend path is separate.

| Scale | Wet, two maps, bytes | CF-0 with backdrop, bytes | Each extra math pass, bytes |
| --- | ---: | ---: | ---: |
| 1× | 917,504 | 1,146,880 | 458,752 |
| 2× | 3,670,016 | 4,587,520 | 1,835,008 |
| 4× | 14,680,064 | 18,350,080 | 7,340,032 |

These are `Marshal.Copy` payloads only, assuming four bytes per pixel.
They exclude the device transfer to system memory and all wait time.
With rear objects and interleaved maps, the lower path can split into
three. Each contiguous group of eligible OBJ palettes 4–7 within a plane
adds a pass. An ineligible visible sprite breaks the group. Hidden
platform actors contribute zero OBJ passes. The counts for the actual
reported frame remain unknown.

Log the active weather frame, camera, target dimensions, lower split,
OBJ runs, and time for `GetRenderTargetData`, both locks, row copies,
`Apply`, final draw and present. Compare wet and dry at the same pose.
Any replacement must preserve palette exclusions, transparent secondary
fallback, five-bit saturation, row scaling and the window edges. This
control covers X2 only. X3’s uniform white shortcut requires a different
register combination.

## Reproduction

Run `python -B tools/parity/native_x2_storm_cost.py --verify` for the
[receipt](b205-storm-cost.json) and `python -B -m unittest discover -s tools/parity -p test_x2_storm_cost.py`
for the controls. With the approved `XSHARP_TEST_ROM_X2`, both commits
and the trusted Release .NET 9 build available, append `--build PATH`
to replay. Set `DOTNET_TieredCompilation=0` and append `--measure` on
Linux x64 for fresh CPU samples. Replace `--verify` by `--write` with
both arguments to record a new benchmark. Only aggregate data and
digests leave the control.
