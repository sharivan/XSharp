# Armored Armadillo in the LevelSandbox

The optional X1 module handles the mine and the first rematch in stage 11.
The [source review](../X1-ArmoredArmadillo.md) describes the isolated state
machine. The [room notes](../../encounters/X1-ArmoredArmadillo.md) record the
events and damage rules. The [Studio catalog](../../../../MegaEDXCore/Research/mmx1-armored-armadillo.json)
pins the corresponding spans to X1 USA v1.0.

## Findings from the local image

* The two six-byte records at $86:B58C and $86:B033 agree for graphics 5D.
  Graphics 5E has palette index 0120 in the mine and 01EE in the fortress.
  Assembly 62 uses the first resource for the body and armor pieces. Assembly
  63 uses the second for the ball, muzzle flash, projectiles and rocks.
  The two animation directories contain 23 and 7 selectors respectively.
* Selector 14 at $AF:CD95 holds pose 25 for 20 ticks starting at age 88.
  The final record also uses pose 25. Its marker at age 108 releases the
  eight shots at $83:B7D7. Comparing only the frame image misses the change.
  The old 100-tick assertion failed for all three allocation capacities
  when tested against the marker.
* A rolling wall hit calls $83:BB38 before the random choice at $83:B4C9.
  In diagonal flight the floor decision at $83:B520 comes first. A full rock
  burst consumes nine draws. The first controls the four variants and every
  available fragment uses two more for speed. Armor pieces use independent
  constants at $86:C9B0. The two pools use $1428 and $1928.
* The projectile must keep its launch velocity across the engine's spawn
  initialization. The shot and debris controllers restore those words after
  the base sprite resets motion.

Regenerate the two PNGs and C# tables with
`dotnet run --project EnemyExtractor -- --rom <image> --x1-armadillo-art --output <directory>`.
Run the source-backed tests with `XSHARP_TEST_ROM_X1` set to that local image.

## Packaged regressions

`tools/Test-Regressions.ps1` invokes `--armadillo` on 03 checkpoint 2 and
11 checkpoint 0. In 03 the test walks from the checkpoint. In 11 it places
X on the last approach to the actual door. Both fights run without a ROM.
Observed engine updates relative to the first admission tick follow.

| Transition | Relative update |
| --- | ---: |
| Ball visible | 59 |
| First floor impact | 94 |
| Landing | 127 |
| Full health in these runs | 275 |
| Control released | 285 |
| First roll | 331 |
| Volley on the uncurl branch | 458 |

The test restores the first roll to cover both ricochet and opening.
A player shot provokes guarding. A weapon probe supplies the guarded
buster column. The test counts the radial burst, then restores the volley
and compares 25 updates across a save with a moving projectile. A probe
supplies the Electric Spark column, checks the immunity period and five
departing armor pieces, then uses the lethal column. The rematch must
restore D-Rex and music 1C and unlock the right edge to 768.

These are deterministic engine checks. The tests do not establish
whole-movie parity, the optional Shotgun Ice skip, an actual player-fired
Electric Spark, the preceding fortress route, mixed effect pool saturation,
or pixel and audio output against the original. Sound requests are checked
with playback muted.
