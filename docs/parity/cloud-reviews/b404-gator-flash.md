# X2 B404 · The oil draws with the unmodified foreground palette

**Check the palette argument of the oil overlay first.** The ordinary
defeat effect already changes the displayed foreground correctly in the
tested build. The oil uses the base object on all 521 samples. Its three
opaque entries differ from the displayed palette at counts 2 through 519
in each of two level packages. Passing the displayed object to the same
draw in the fixture removes all 518 differences per stage.

## From Gator to the palette task

The [body](../native-code/x2/x2-actor-3c.md) in the X2 USA rematch is
actor $3C at D = $0D58. Its +1 and +2 bytes select state 4 and action 0
on entry to defeat. With A and indexes eight bits, the first shared call
in the live trace has P = $36 and HP zero. See the
[defeat controller](../native-code/x2/x2-boss-damage.md) and the
[annotated palette task](../native-code/x2/x2-shared-0093a8.md).
Offsets below exclude a copier header.

| SNES | ROM | Instruction | Effect |
|---|---|---|---|
| 03:BFBE | 01BFBE | `JSL $2ABFCB` | Enter the shared sequence with the body direct page. |
| 2A:BFCD | 153FCD | `STA $1F4F` | Write $7F every call. |
| 2A:C01D | 15401D | `JSL $0081AC` | Request task slot $20. |
| 00:93A8 | 0013A8 | `STZ $0058` | Reset the palette status on execution. |
| 00:93AB | 0013AB | `REP #$30` | Use 16-bit A and indexes for two block copies. |
| 00:93E1 | 0013E1 | `JSR $9545` | A8, indexes 16. Add $0400 from $00 to each BG word with saturation. |
| 00:94AC | 0014AC | `JSR $951D` | Restore the saved words before each final addition. |

The CPU control starts at $00:93A8 with D zero, DB $06, A8, X8 and
$1F72 zero throughout. It preserves the native walks over $0300–03FF
and $0480–04FF, their saved copies at $7F:A400 and $7F:A500, and both
groups of three pulses. Only the waits at $816B and $815F are counted
externally. There are 23,168 visits to $954F. At $00:8118 the stack is
$01FF, D and DB are unchanged, P is $30, $0058 is $FF and $A1 is one.

Oil indices 1, 2 and 3 refer to $0302, $0304 and $0306 in the first
range. Each RGB555 component saturates at 31. Blue rises once per two
counts, green starts from count 92 and red from 184. White overrides
the ramp for two counts at each of 70, 80, 90, 162, 172 and 182.
The restoration adds 520 minus the count to each saved component
from 489 through 520. All three words match the separate arithmetic
check throughout both CPU runs, including the final restored sample.

## Draw argument on the field build

The [.NET 9 control](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp.Tests/X2GatorOilTests.cs) uses the
same graphics fixture and Gator arena as the package test. It checks
16 source documents against the portable symbols of
`12d90e3ea87b48a14846a9298e24379a6834dbf2`, reads the original packages from that revision and enables
SNES color composition. Both trials use that fixture's arena. The
stage-12 trial replaces the graphics inputs with the rematch package.
Neither trial simulates an entire managed fight.

| Package | Base words in decimal | Displayed at count 2 | Draw with base | Draw with substitution |
|---|---|---|---:|---:|
| 12 | 8, 1062, 1063 | 1032, 2086, 2087 | 518 differences | 0 |
| 08 | 11, 1065, 1066 | 1035, 2089, 2090 | 518 differences | 0 |

Set the exploding counter to the count plus one. Run
[the lighting pass](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/HighwayLighting.cs#L265-L289)
before each overlay. The [tile calculation](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/Graphics/X2DefeatPalette.cs#L25-L47)
matches all three words. The [oil call](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/X2GatorOil.cs#L57)
supplies `ForegroundPalette` even when `RenderForegroundPalette` is
different. The second call temporarily substitutes only that reference,
checks equality of every other argument and restores the object in a
`finally` block. Both draws must have exactly one sprite call. The
modified argument is a diagnostic control. Final Direct3D output,
other lighting combinations and whole-fight timing remain untested.

## Rematch display control

BizHawk 2.11 on Linux with BSNESv115+, Xvfb, muted sound and the
project X2 USA image runs a controlled stage-12 route. Set the stage
and progression at $00:979A on counter 1148. Replace the upper-right
pad's selector 8 with 9 once at $2A:F0E0. At the first active Gator
visit ($00:98F6), lower HP from 32 to one. Resume the private state
at counter 2575 with repeated jump and shot inputs. No ROM bytes change.

Two runs through counter 3420, continuous and individually stepped,
agree on all 845 RGB images, five memory-domain hashes per display
and the selected CPU events. A third replay with BG3 hidden preserves
all those memory and event records. All changed pixels lie within
X16–239, Y176–223 and use one of the three measured CGRAM values in
the ordinary image. When two values coincide the pixel alone cannot
distinguish them. Each run logged two X11 BadMatch messages and zero
Waterbox hash mismatches.

The second word changes in low WRAM on display 2657 and in CGRAM on
2659. The three displayed values first turn white at 2761–2762,
2773–2774 and 2785–2787, again at 2891–2892, 2903–2904 and 2915–2916,
then stay white from 2997 through 3293. The base triple returns at
3354. **695 of 845 displays** differ from the starting colors.
Collapsing adjacent duplicate triples yields the same 131 runs as
the independent 521-sample clock. This comparison preserves order
and does not establish equal display durations.

## Palette transfer timing

The [interrupt gate](../native-code/x2/x2-interrupts.md) at $7E:2303
(ROM $08:8303, offset $040303) combines $09CE with $09D0 in A8. If
either byte is set, the transfer calls are skipped. Otherwise the
[upload helper](../native-code/x2/x2-service-7e2043.md) checks $A1
at $7E:2079 with A8 and X16. The full path selects $0300, length
$0200, and writes one to $420B at $7E:2093. Check CGRAM at the common
tail $7E:232B and the next recorded display.

A separate replay reproduces all four memory and event logs. Across
844 adjacent display pairs, 169 full requests reach the DMA start
and 130 change the three sampled entries. The delay from the first
changed low WRAM sample to the changed CGRAM sample is one display
five times, two displays 112 times and three displays 13 times.
At 2758 and 2759 the pending byte is $FF. The full request is
already set on the second skipped pass. The 2760 interrupt submits
the transfer, producing the first white triple on display 2761.
The 2762 interrupt accepts restoration immediately. In all 845
images the BG3 control changes at least one pixel. There are
2,157,795 differences in total, counting ambiguous colors once.

## Reproduction

From `tools/parity` run `python -B native_x2_gator_flash.py --write`
to regenerate this note and `python -B -m unittest test_x2_gator_flash`
to check it. Set `XSHARP_TEST_ROM_X2` for the two CPU walks and
`XSHARP_TEST_B404_BUILD` to the pinned Release output of XSharp.Tests
for the compiled draw test. Keep private captures outside both projects.
For the [Linux replay](../../../tools/parity/linux_x2_gator_flash.py),
run `python -B linux_x2_gator_flash.py PRIVATE --emulator EMU --rom ROM --cx4 CX4`
with a new directory outside Git, the Linux EmuHawk executable
and private inputs. Recheck that directory with the same command
and no options, or set `XSHARP_TEST_B404_RUN` for the tests.
The oil experiment is specific to X2.
