# B194 · Doppler IV secondary scroll and the padded map

ENG-20261229-15, R47, X3 USA. Two controls distinguish a misplaced strip
of map ID zero from a region receiving no background submission. No
screen or frame number accompanied the report. The checks use map IDs,
source rows and destination boxes, without drawing any pixels.

## CPU

`$00:BD0C` clears and expands both scene grids. Checkpoint 0 via
`$00:E552` supplies foreground (256,3584), background (0,512), secondary
mode `$0E` and offsets (−128,−3072). During the sampled movement,
`$00:E0C6 → $00:E1B6` produces `(floor(X/2)−128, Y−3072)`. The mode
halves only X. The samples use increments within the tracking limit.
A larger discontinuity can first pass through the separate step limiter.

The occupied 4×3 part of `$7E:EC00` has four copies of scene 0 on
the first row, scene 1 on the next and scene 2 on the last. All 1,012
remaining bytes in the 32×32 grid hold scene 0. `$00:BC85–BC9B` masks
both page coordinates to five bits. Background Y −512 therefore selects
row 30 and −256 selects row 31. Both resolve to scene 0. Wrapping the
address modulo three would incorrectly select scenes 1 and 2.

* Scene 0 has 256 cells with map ID zero.
* Scenes 1 and 2 have 45 and 118 distinct map IDs respectively. Both
  have exactly 64 zero cells, all in rows 12–15 of the 16×16 grid.
  At the starting camera the first such row begins at source Y 704,
  192 pixels below the published background origin. Map IDs alone do
  not establish the visible color of a composed pixel.

The controlled sweep advances X from 256 through 1792 by 16 at camera Y
3584, then decreases Y through 2560 by two. Enable `$1E98` and drain
the queue before each visit. The 609 samples produce 96 column updates
at `$00:B9AA` and 128 row updates at `$00:BAC8`. Each row update reads
18 map words and reserves 160 queue bytes. At X 1792 the last two
words use padded column 4. At Y 2688 and 2560 the source map rows
begin at `$7E:A700` and `$7E:A600`, with first VRAM destinations
`$5E00` and `$5C00` in word units. The sweep fixes the foreground
path independently of [the hatch test](b194-doppler-hatch.md).

## Compiled host comparison

The stage package has scroll field zero and no `env_background_follow`
or `env_background_scroll` entity. The `b278f85d` control calls
`BackgroundLayout.RenderGrid` with the package dimensions, the checkpoint
values, camera size 256×224, no shake and an empty scene implementation.
It records submitted boxes intersecting the left column. The world
offset is (0,−1). Consequently the first screen row in this comparison
samples the published source Y plus one.

| Camera Y at X 1792 | CPU origin Y | Undriven origin Y | Rows omitted with an injected HalfX source alone |
| ---: | ---: | ---: | ---: |
| 3584 | 512 | 512 | 0 |
| 3582 | 510 | 511 | 0 |
| 3456 | 384 | 448 | 0 |
| 3328 | 256 | 384 | 0 |
| 3072 | 0 | 256 | 0 |
| 3070 | −2 | 255 | 1 |
| 3008 | −64 | 224 | 63 |
| 2848 | −224 | 144 | 223 |
| 2846 | −226 | 143 | 224 |
| 2688 | −384 | 64 | 224 |
| 2560 | −512 | 0 | 224 |

* The undriven path submits all rows. Its first sampled origin
  difference is one pixel at Y 3582. After resolving the scene and
  source offsets, 511 samples differ. The endpoint at Y 2560 aliases
  to the same scene and local row despite a 512-pixel origin difference.
* The compiled `BackgroundFollow.Advance` in `HalfX` mode agrees with
  all 609 CPU positions. Supplying those positions alone to the renderer
  leaves 44,800 rows uncovered across 256 samples, including 144 fully
  uncovered left columns. This is an injected condition.
* A second control supplies `RepeatingSceneRow=0` only for negative
  secondary Y. All 609 left columns now match the expected source rows.
  That option also folds the horizontal page number. It works here
  because all four authored columns are equal and the sweep stays
  within their visible extent. This does not establish a general rule
  for other layouts.

The two injected sources isolate the effects of signed positions and
padded rows. Neither is asserted to have been active in the reported
playthrough. The control omits palettes, transparency, foreground cover,
transfers by stage actors and later changes to the scroll mode.

Run `python -B -m unittest -v test_x3_doppler_background` from
`tools/parity` with `XSHARP_TEST_ROM_X3`. Set
`XSHARP_TEST_X3_DOPPLER_B2_MANAGED` to the matching private .NET 9
`XSharp.Tests` output for the compiled check. The `b278f85d` projection
excluded `X3GravityWellLightTests.cs` for the missing `StepGravityPlatform`
symbol (CS0103). The engine sources were unchanged.
