# X2 B207 | Sun to fog and back at the same Wire Sponge pedestal

**Sun adds a warm fixed color and shifts two backgrounds horizontally.
Fog adds a scrolling BG3 pattern while brightness is reduced.** In this
test the weather owner agrees with the managed transition on the applied
weather and every phase across 881 visits. Its fog row timer first differs on
visit 228. The managed display getter submits neither scene in this run.

The [R60 report](https://github.com/sharivan/XSharp/blob/ce0f310a6cdcdf87e155493f6df2f85840e8997f/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r60-sponge-sun-and-fog-b207)
uses the names sun and fog. Here they describe the measured warm color
and moving secondary pattern. The [results](b207-sponge-sun-fog.json)
use X2 USA SHA-1 `637079014421563283cded6aeaa0604597b2e33c`.
All visits, command codes, coordinates and counts below are decimal unless
marked with a dollar sign.

## One round trip

A controlled crossing admits the original stage $02 owner at marker 3
($29:DAE5, 128,944), then the pedestal at marker 8 ($29:DB0C, 720,848).
X stays at (695,854), foreground camera (592,736), BG2 X=296. The starting
random word is $0D37. The automatic selector chooses 2 in region 6 every
visit. X=577..1312 and Y < 1024 select this band. One prepared
ordinary Crystal Hunter request on visit 96 produces weapon 7 at $08:B711.
The actual weapon and receiver visits queue 10 before the small-slot visit.
The sequence changes from [0,2] to [0,2,4,10]. The refresh clock reads
599 after the hit visit. Its expiry on 695 appends 6 and 2 without a
second shot, a new owner or a camera change.

| Visit | Action / phase | $7F:CDA3 | $1F53 | Hold | $420C |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 0 / 4 | 0 | 1 | 19 | $00 |
| 20 | 0 / 0 | 0 | 1 | 0 | $00 |
| 21 | 2 / 2 | 2 | 0 | 20 | $30 |
| 69 | 2 / 4 | 2 | 0 | 19 | $30 |
| 96 | 2 / 6 | 2 | 0 | 0 | $30 |
| 141 | 0 / 0 | 2 | 0 | 0 | $00 |
| 142 | 4 / 2 | 4 | 1 | 60 | $00 |
| 165 | 4 / 4 | 4 | 1 | 59 | $00 |
| 225 | 4 / 0 | 4 | 1 | 0 | $00 |
| 226 | 10 / 2 | 10 | 2 | 20 | $20 |
| 256 | 10 / 4 | 10 | 2 | 19 | $20 |
| 695 | 10 / 6 | 10 | 2 | 0 | $20 |
| 726 | 6 / 0 | 10 | 2 | 0 | $00 |
| 727 | 6 / 4 | 6 | 1 | 59 | $00 |
| 787 | 6 / 6 | 6 | 1 | 0 | $00 |
| 809 | 0 / 0 | 6 | 1 | 0 | $00 |
| 810 | 2 / 2 | 2 | 0 | 20 | $30 |
| 857 | 2 / 4 | 2 | 0 | 19 | $30 |

Rows mark changes to action, phase, light or HDMA mask. The hold is the
remaining count after that visit. A zero timer alone cannot bypass a
transition. For example the fog result stays active for 500 HDMA visits
226..725. Its stable hold starts decrementing on 256. The hold stays at zero from 275 through
694 while the automatic refresh counts down. At 726 the row builder runs once more
after disabling the descriptor. The sub screen still selects BG3 with zero
palette contribution. At 727 the owner applies the return bridge.

On entry, bridge 4 steps INIDISP from 15 down to 9 every fourth logic
count, at 144..164. The reverse bridge 6 restores 10..15 at 788..808.
The first and second solar submissions span 21..140 and 810..880, the
latter cut off by this test. Their initial row divider is three, then five.
The 12-step fixed-color ramp runs on the low two bits of $09CC being zero.
The first reaches full strength on 68 and unlocks on 69.

## Where the scroll data goes

The [row service](../native-code/x2/x2-service-07fe93.md) builds 33 words
and a zero sentinel per page. Check the actual B-bus destination of each
channel. In this setup $1E9D is BG2 **X**. The second sun stream changes
$210F (BG2HOFS). A vertical change would require $2110. No active weather
channel in this run selects a vertical scroll port.

| Effect | Channel and destination | Published list | First page | Sample at line phase i |
| --- | --- | --- | --- | --- |
| Sun | 5 → $210D | $00:0916 | $7F:D044 | $1E5D + table $06:E9A9[i] |
| Sun | 4 → $210F | $00:0936 | $7F:D0CC | $1E9D + (table $06:E989[i] shifted right by +$1E) |
| Fog | 5 → $2111 | $00:0916 | $7F:D044 | low byte of floor($1E5D / 2) + slot byte +$05 + table $06:E969[i] |

Each active channel uses indirect mode $42. Seven headers $A0 repeat
the same 32-word group over 224 lines. The phase is (line + slot word
+$0C) modulo 32 before the timer update. Page one starts $44 bytes later.
The ordinary path copies staging $0952..09A1 to $0902..0951. It programs
HDMAEN and checks all channel addresses on every visit. The ROM source of
the publication at $7E:2314 is $08:8314, file $040314.

In the sun, 16 of 32 BG1 lines move by one pixel. The BG2 table contains
nine zeros, fourteen ones and nine twos before attenuation. The two-pixel
values appear at full strength only. Fixed RGB in five-bit units is
(k, k, floor(k/2)), where k=12 minus the remaining transition count.
TM/TS are $13/$00 and CGWSEL/CGADSUB are $00/$13. This adds up to (12,12,6)
to eligible main-screen color channels, with saturation.

## Fog source and timing

The [storm study](https://github.com/sharivan/XSharp/blob/ce0f310a6cdcdf87e155493f6df2f85840e8997f/docs/parity/cloud-reviews/x2-storm-rain.md)
uses the second map page for rain. Fog uses the first page. In the tested
setup BGMODE=$09, BG3SC=$0A, BG34NBA=0 and vertical scroll is zero.
TM/TS are $13/$04 and CGWSEL/CGADSUB are $02/$13. BG3 contributes to
eligible BG1, BG2 and OBJ palettes 4..7 on the main screen. Main OBJ
palettes 0..3 and the backdrop are ineligible. Brightness is 9.

| Stage list | Resource | Source and file offset | Output |
| --- | --- | --- | --- |
| $68 via $06:F9BB | $86 | $26:DD1C / $135D1C | 4096 bytes, map beginning at VRAM word $0800 |
| $6E via $06:F9CD | $2A | $1F:AB2B / $0FAB2B | 1024 bytes, characters beginning at VRAM word $0000 |

The stage call sites are observed with the queue and wait calls stubbed.
The two resource workers then run separately. All 1,024 cells of the
first map page use palette 2, priority high and character IDs below 48.
The orientation counts are 833 ordinary, 167 horizontal, 22 vertical and
two with both flips. Decode the 2bpp planes and sample visible lines
1..224. Horizontal wrap preserves the counts for each 256-pixel row.

| CGRAM index | Dots per 256 × 224 operand | Peak BGR555 |
| ---: | ---: | ---: |
| 9 | 8,940 | $3D8E |
| 10 | 7,857 | $354C |
| 11 | 40,547 | $312B |

Every sampled index is opaque. The fourth packed word has no corresponding
nonzero 2bpp index in this palette. The owner adds $20 to the fractional
position at +$04 before each build. The retained initial word $8000 gives
a one-pixel step every eight visits. The wave ranges from 0 to 20.
The divider at +$14 starts at three and reloads **three** at $07:FE8E.

On 226, 228, …, 256, then 696, 698, …, 726, $07:FDA2 packs the prior
component values at $0312..0319. Entry uses the limits at $06:E9C9.
The first and last rising samples are black and full intensity. The peak
words and the falling ramp are checked at every enabled visit. The
relocated palette service requests $0200 bytes from $0300 to $2122 on
all 32 packing visits. Other callers may request full palette transfers too.

## Instruction checkpoints

The [owner](../native-code/x2/x2-pool-f653-19.md), [packing service](../native-code/x2/x2-shared-07fda2.md)
and [NMI](../native-code/x2/x2-interrupts.md) supply the longer listings.
The CPU enters the ordinary scans M8/X8, DB=$06. D selects actor $0D18
during the weapon response and $1818 for the weather owner. The relocated
color service uses D=0 and M8/X16. Register widths below apply at entry
to each selected instruction.

```text
Bus     File     M  X  Instruction       Role
04:993D  02193D   8  8  JSL $07FD27       Append the translated request before owner dispatch.
07:F8AA  03F8AA   8  8  STA $00CA         Select the solar main-screen color targets.
07:FEC2  03FEC2  16 16  STA $7FD044,X     Write the unattenuated BG1 scroll.
07:FEE6  03FEE6  16 16  STA $7FD0CC,X     Write the attenuated BG2 scroll.
07:F9D8  03F9D8   8  8  DEC $00B4         Dim the bridge on qualified visits.
07:FC58  03FC58  16 16  STA $1A           Set +32/256 pixel drift.
07:FDCD  03FDCD  16  8  STA $0300,Y       Write one packed color before updating the channels.
07:FE76  03FE76  16 16  STA $7FD044,X     Store BG3 horizontal offset reduced to eight bits.
07:FE8E  03FE8E  16 16  STA $14           Reload three when DEC expires.
07:FD21  03FD21   8  8  STZ $08DF         Disable channel five before the final row builder.
07:FA65  03FA65   8  8  INC $00B4         Restore display brightness on the return bridge.
```

## Enemy and recording controls

Forking the same state for fresh Croaker admissions at marker 7 (656,884)
puts the actor in $0D58 and its ledger byte at $7E:FA25. $07:A65E reads
the previous light before $00:D008. The actor enters on 226 but the same
admission is vetoed on 227. It still fails on 726 and 727 and succeeds on
728. This tests nine separate admissions. It says nothing about removing
an enemy already alive when the weather changes.

The private [Basic Movements receipt](p04-wire-weather.md) independently
checks the sun shadows. Of 6,843 samples, 604 show action 2 and all satisfy the RGB
and page rules. 232 have full warmth. The four first active samples
1891, 2127, 2389, 2715 still have the previous mask. The four
exit samples 2007, 2263, 2607, 2849 still enable both channels.
On 597 published samples the live lists match the prior staging lists.
On 2006, 2567, 2577, 2587, 2606, 2819, 2845 the early clock repeats and
the old published lists survive. These are low WRAM observations. The
recording never requests fog. The table above names owner visits and the
corresponding ordinary publication requests, without counting held displays.

## Engine handoff

The .NET 9 run pins `ce0f310a6cdcdf87e155493f6df2f85840e8997f`, checks assembly
and portable symbols against five source documents and uses the actual
`X2WeatherSelection`, `WeatherSelectionController` and `X2WeatherTransition`
core with a request injected on visit 96. Applied weather, action, phase,
hold and refresh agree on every visit. The controller's `IX2StormDisplay`
getter yields no frames. It is gated by `MovesAir` for action 8.

* `X2WeatherCommands.cs` reloads five for both actions. At 228 the ROM
  reloads 3 and the host reloads 5. They disagree on 399 row timer observations.
* At 726 the host skips the final page toggle when its action changes to 6.
  The ROM toggles once after disabling the channel. The next phase resets
  it, so a visible difference from this toggle alone remains unproved.
* A separate projection changes **only** the fog divider to five after the
  first three visits. It changes 4,344,051 BG3 indices in 477 submissions.
  Differing color operands begin on 246 and total 4,275,724 over 464 submissions.
  The first changed indices at 232 still select identical colors. The largest
  difference is 12,323 color operands on visit 337.

For implementation, track both horizontal sun streams, the dimming bridges,
the fog accumulator and divider, the palette before each component change,
and the publication boundary. Keep the linked projectile wind tied to
action 8. The projection covers the secondary color operand before
main-screen addition and global brightness. No final composed image,
hardware DMA completion, input route or Windows frame timing is certified.

## Regeneration

In `tools/parity` run `python -B native_x2_sponge_sun_fog.py --verify`.
Add `--rom` to use `XSHARP_TEST_ROM_X2` and add
`--scene-dir "$XSHARP_TEST_SCENE_DIR"` to read the checked low-WRAM series.
Use `--rom --build "$XSHARP_TEST_X2_PIPE_BUILD"` with the trusted Release
net9.0 test directory for the revision above to repeat the managed comparison.
For a fresh record combine all three inputs with `--write` in place of
`--verify`. Run `python -B -m unittest -v test_x2_sponge_sun_fog` for
counterexamples and optional live checks. The report records counts and
hashes only. ROM graphics, playback data and private memory stay local.
