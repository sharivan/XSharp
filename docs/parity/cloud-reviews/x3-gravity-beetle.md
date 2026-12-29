# Gravity Beetle shots and the upper field

X3 USA, stage 03. See [actor $22](../native-code/x3/x3-gravity-beetle.md)
and [effect $23](../native-code/x3/x3-pool-f527-23.md). This is a local
graphics regression. Whole-movie parity remains open.

## Shot palette

Both exported PNGs encode pixel indices using the same reference row.
The game selects the display palette separately. At $13:F949 the $22
child changes the low bits of +$11 from $29 to $2B (also $69 to $6B
when mirrored). Both the ordinary orb and the rising core select OBJ 5,
at $0C:EAA8. The boss rotates colors in OBJ 4 at $0C:EA88. Changing
the reference palette before decoding the PNG would change its indices.
The engine now selects the independent row at draw time and keeps
the existing native animation images.

## Upper field

The black region is a window on BG1 and BG2. Clipping only one map,
or painting a black sprite above everything, fails at overlapping
objects. The two map passes now submit only the uncovered bands. The
backdrop shows through. OBJ, the core and the meters keep their normal
drawing order. The renderer translates the native viewport within a
larger display and projects inclusive edges before scaling.

$01:D175 initializes rows 0 through 88. $06:DA01 supplies the 27
insets from the outside toward the center. The first addition and
subtraction wrap in a byte. The following 80 updates saturate the
edges, then the field waits for the defeat signal before closing.
A left edge beyond the right edge means an empty window on that line.

## Reproduction and scope

- Run `test_x3_gravity_window.py` with `XSHARP_TEST_ROM_X3`. It executes
  the palette writer, initializer, expansion, poll and closing routines.
  The four SHA-256 values cover both edges on all 89 rows for 590
  submissions at X 171, 38, 232 and 128, Y 44.
- `X3GravityBeetlePresentationTests` checks those same streams on the
  managed side, native and enlarged viewports, and both real packaged
  art sources while changing the body's colors.
- An additional muted BSNES Mercury 094 accuracy run used the stage 03
  boss state, with low health forced for the field sample. The stage
  change retained intro graphics. Exclude those backgrounds from
  visual comparisons and use only the isolated records. In that
  experiment the small slot initialized at relative update 223. At
  275 the center row at (171,44) spanned 123 through 219. The first
  fully open display followed update 303. OBJ 5 agreed with the
  table in all 560 normal and 317 low-health samples. The analysis
  used consecutive window and palette records. The prepared state
  showed unrelated background corruption, so the surrounding scenery
  and full framebuffer were excluded from this comparison.

## Controller-only retest in BizHawk 2.11

The X3 USA BSNESv115+ route entered stage 03 from power-on with the pad.
It used checkpoint 02 after a lost life. The room and health changes came
from game inputs. The scrolling stage sky is present behind the boss.
The runs below use the raw 256×224 video. Normal speed with clock throttle
and muted frame advance agree on every input, every complete RGBA buffer
and WRAM, VRAM, CGRAM, OAM and APURAM. Both runs kept every frame.
The hashes use [the Tunnel Rhino format](tunnel-rhino/README.md).

| Frames | Controller | Domain digests | RGBA |
| --- | --- | --- | --- |
| 30751–31650 | `1261d34093b8861b7965477fa9633ebef8a2f2ae7b5a780e24a263c3d634f017` | `56d2f8f8808146d1a8b97ae79856805e95eaa459462265a64436bc5ec4fc97b0` | `eb4f55aff757a0406d28f18c714162f0cb1a4362a22764fe11b4e53042559b56` |
| 32401–32700 | `c035d03a1b0d8ce02556cd1f9375b420e896646e2fc6e9255f8bb6efd29572b7` | `e3f82b6e25a6838b9430cb2968243caf0180080d5b02a781cf28e86e00f2698f` | `b8227424847e6947651e50dcb357f272d19465896887cde6da2d2934c371584e` |
| 34651–34950 | `2488c7aafc0b6a354e7c39309e42b4a325952ddcd7f68cf2e1273c6b535c4b69` | `d5bf9913abba694aecbd0dfee3ee143de0076c4b517358188ebabf2809e16b63` | `519f2ed9e5b40aa96de3b5592262a630690f1008d53db13e1c4e53c5a2a84629` |

### Sprite order and colors

The boss submits to queue 6. Its +$11 alternates between OBJ palettes
4 and 0 independently of projectile +$11. A shot submits to queue 0
at priority 2 using palette 5. During frames 31640 and 31641, the large
orb at $1318 and the small orb at $1358 cover the same screen pixels.
Lower slot wins. Reversing the tie changes 13 and 2 pixel colors.
`X3GravityBeetleResolvesTheCrossingOrbsInNativeSlotOrder` failed when
the two actors used ordinary insertion order. It also checks reversed
creation order and the body's position.

`test_x3_beetle_projectile_layers.py` reads the existing atlas as
indices and composes the shots using the previous dispatch's center,
image, direction and shaken camera. It compares these pixels with the
native palette-5 list reconstructed from VRAM, CGRAM and OAM. Private
`XSHARP_TEST_BEETLE_ORBS` covers all twelve orb images, 346 displayed
records and 83,907 opaque pixels through growth, crossing and exit.
`XSHARP_TEST_BEETLE_FIELD` adds 52,210 ordinary orb pixels and
56,210 rising and anchored core pixels, including images 12 and 13.
The test checks composition given native positions. Movement has its
own control tests.

### Display during expansion

At 14 HP the boss selected phase 8. The field effect at $1878 began on
32599 at (143,44) in the viewport. Both the managed control and capture
hash the two edges for rows 0–88 over the initial publication and all
80 expansions. At full width, the center spans 67–219 inclusive.
The core and particles stay in front. Both backgrounds, including the
moving tower, disappear inside the window. The player and meters remain.

The display check covers seven complete frames. Five use the preceding
published edge table throughout. On 32625 and 32645 exactly 16 pixels
per image below the center already show the next published edges.
The test counts those separately and requires each to be black on an
advancing boundary. The engine submits a complete table per update.
It does not yet time writes within a scanline. The earlier prepared
backgrounds remain excluded. No complete movie is certified here.

### Defeat and the last six steps

The final charged hit on 34771 moves the $23 record from the full
width poll to the closing handler. The $22 core switches to retirement
on the next pass and releases on 34773. After 70 inward steps,
$3F:E28E restricts the object sweep at the start of the boss worker.
The $1F27 gate is $7F from 34842 through 34901 inclusive. $09CC still
advances, but the window stays put with center edges at 137 and 149.
The first step after the hold is on 34902. Video 34906 repeats $09CC
and its edge buffer. The window flags and small slot clear at 34908.

`XSHARP_TEST_BEETLE_CLOSE` checks the restricted sweep, the repeated
display, all 76 active edge tables and the final release. The managed
regression uses the boss's defeat schedule, including the 60 blocked
effect visits. This separate controller is an Entity and can still see
the after-camera pass while ordinary sprites are frozen.
