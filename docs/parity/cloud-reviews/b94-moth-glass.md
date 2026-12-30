# B94 and B164 · The central glass, palette clock and parasite visibility

**At `b278f85d` the intact map changes at the correct phase in the
controlled stage.** A second action on that same visit stops the
native glass palette program. The corresponding isolated host
program stays alive and changes color one visit later. Check these
separately before changing the map IDs.

## Packaged follow-up

At [`e81b5074`](x2-pararoid-floor.md#checkpoint-counters-and-tube-effects)
the room now allocates seven glass fragments before retiring the
small palette program. The paired control here and the later entry
have different colors on the last intact update. The stage test keeps
each last row through the handoff, with eight extra movement-free
updates on its second approach. A separate READY timer difference
remains under investigation. The observations below are pinned to
the earlier build.

## First changed picture

Use the [four private primary views](b164-pararoid-display.md).
The recording ends at input 568. A synthetic command on +284 is
at 852. Its picture is at 853. The wall covers X=96–159 and
Y=79–110 on screen. At effective scroll (2816,257) that is
X=2912–2975 and Y=336–367 in the stage.

| Visit | Following picture | Foreground maps | BG1 opaque points | Points using colors 71–77 | Of those, BG1 wins |
|---:|---:|---|---:|---:|---:|
| +283 | 852 | Original | 1,536 | 1,366 | 1,252 |
| +284 | 853 | Broken | 458 | 356 | 350 |
| +285 | 854 | Broken | 458 | 356 | 322 |

The [map worker](../native-code/x2/x2-shared-01c87a.md) edits eight
16×16 maps. These comprise 32 8×8 cells. Row starts in VRAM, in
**bytes**, are `$AA98`, `$AAD8`, `$AB18` and `$AB58`.
Only the middle six words of each row change. The rest of the
BG1 map at `$A000..AFFF` stays the same across that transfer.
The observed rectangle keeps the initial words for all 218 samples
from +66 through +283, then keeps the replacement words for the
444 samples through +727.

Across the break, 1,403 composite colors change, 1,401 with
backgrounds alone, 365 with OBJ alone and 365 with BG1 disabled.
These counts refer to the 2,048 screen positions in the table.
Several layers can change at the same point. They cannot be added
or subtracted to estimate a missing sprite. The [area test](../../../tools/parity/test_x2_moth_glass.py)
checks every point in all four views on all three visits. The
stage package's indexed pixels, transparency and cell priority
agree with the two native map states. The color comparison uses
the display's live CGRAM.

## Why a correct map can still animate

In [the running palette program](../native-palette-cycles/README.md)
the ID and subtype bytes at `$1858+$0A` are `$33/$1E`. Frame
durations are eight active visits. Frames 0 and 1 use cursors
`$8112` and `$8115` in bank 05. Both write seven colors starting
at color 71. All 662 samples match WRAM `$038E..039B` and the
following CGRAM bytes `$008E..009B`. Frame 0 occurs 555 times
and frame 1 occurs 107 times.

| Visit | Occupancy word at 1858 | Timer +13 hex | Cursor +14 hex | Visible program frame |
|---:|---|---:|---|---:|
| +276 | 0481 | 1 | 8115 | 1 |
| +277 | 0481 | 8 | 8112 | 0 |
| +283 | 0481 | 2 | 8112 | 0 |
| +284 | 0000 | 2 | 8112 | 0 |
| +285 | 0000 | 2 | 8112 | 0 |

On +284 the [cleanup at `$01:CA3A`](../native-code/x2/x2-shared-01ca3a.md)
clears the occupancy word before this small-object pass can
decrement the timer. The caller at `$01:C8B1` runs after the
map edit. D still identifies the parasite. The comparison uses
16-bit A and X. At `$01:CA5A` both header bytes clear together.
The residual ID, subtype and timer persist through +404.
The same slot becomes ID `$2B` on +405. Testing the residual
selector alone would incorrectly keep the first program alive.
The next call, `$01:CA6B`, writes at `$03E0..03FF`. That range
does not overlap the seven glass colors.

## Compiled controls

The [test](../../../tools/parity/test_x2_moth_glass_managed.py)
runs the stage 01 marker 62 actor in a device-free terrain fixture
at [`b278f85d`](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs#L237-L294).
It places X at (2890,432) and the camera at (2816,256). It uses
both actor slot policies. Visit 1 is waiting, 2 assembles,
220 rises, 242 falls, 279 settles and 339 hands off. Add 64 for
the native step. Every integer parasite origin agrees across
339 visits in each of 22 runs. Three controls per slot policy
use the original map and eight substitute one custom cell each.

* **Map identity.** On visit 220, `BreakTube` replaces 243,19,20,246
  and 243,21,22,246 with 23–30 in row order. A single unexpected
  map in any of the eight positions prevents the entire replacement.
  The two neighboring checks retain map 257. Reset restores the
  original rectangle. Restoring captured changes brings back the
  replacement or the one custom cell.
* **Color clock.** Supply the packaged `animations/palette-1E.json`
  at its stage position and restore frame 0 with two ticks just
  before visit 220. Step it after the actor. The controller stays
  live at 220 with one tick left. It switches to frame 1 at 221
  (+285) and returns at 229. Retiring it at 220 keeps the original
  frame and timer. Omitting the controller altogether leaves the
  map and motion unchanged. At +285 replacing the retained seven
  colors with frame 1 would change **322 visible points** with
  the native geometry fixed. Check the actual stage scheduler and
  palette before attributing such a difference to Windows output.
* **Visibility.** `Sprite.Visible` remains true during all 30
  [omitted requests](b164-pararoid-stacking.md), first at host
  visit 280 and native +344. In the live WRAM at `$0D26` bit
  seven clears on each of those visits. The two predicates agree
  on the other 309. This checks the actor flag. A later renderer
  can still suppress a draw.

The second deployment bypasses this opening in the CPU fixture.
A second-room playback, whole-stage clock order and Windows
framebuffer comparison remain open.

## Repeat

From `tools/parity` set `XSHARP_TEST_PARAROID_DISPLAY` to the
primary trial root and `XSHARP_TEST_B2_BUILD` to the .NET 9 test
output with matching portable symbols. The optional
`XSHARP_TEST_X2_MOTH_LEVEL` overrides the default location of
`XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel` under the
build checkout. The test compares its digest to the pinned
Git object. Run `python -B -m unittest -v test_x2_moth_glass test_x2_moth_glass_managed`.
The private host projection excludes `X3GravityWellLightTests.cs`
because the unrelated lighting fixture cannot resolve
`StepGravityPlatform` (CS0103). It changes no runtime source.
