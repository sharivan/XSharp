# P02 / P04 · X3 Frost Shield small effects

ENG-20261231-01. The [earlier component run](p02-frost-piece-host.md)
identified missing owners before the fragments at visit 3166. A Release
build at `2d6fa8bd7` reproduced those differences on the same private
input. The original 2.11 recording and its initial WRAM were verified
before comparison.

| Differences across visits 13–5515 | Before | With owners |
|---|---:|---:|
| Slot and both coordinates at 1/256 pixel | 92 | 0 |
| Slot and integer coordinates | 83 | 0 |
| Set of occupied fragment slots | 67 | 0 |
| Number of fragments | 1 | 0 |

Crablaster now requests the X3 small explosion after its four shell
pieces. This leaves the native fractions in the reusable records after
2838, 3019 and 3140. The Y fraction of `$1978` at 3166 returns to
`$20`. The unarmored recoil marker requests a separate `$0B/00`
slot on the fourth update. It follows the integer position of X through
the release visit and retains its own fractions. X's damage atlas
already contains the image. This check addresses logical ownership.

## Reproduction

* The native CPU checks are `test_x3_frost_reuse`, `test_x3_frost_spark`,
  `test_x3_frost_explosions` and `test_x3_frost_spark_action` under
  `tools/parity`. All 20 passed with the local X3 USA inputs.
* Build the Release tests, set `XSHARP_TEST_X3_FROST_LIVE` to the
  absolute test output directory, and supply the private X3 ROM,
  captures and `XSHARP_TEST_X3_FROST_INITIAL_WRAM`. Run
  `python -B -m unittest -v test_x3_frost_live_pieces` in `tools/parity`.
  It verifies the compiled sources against the symbols, then exercises
  the existing Catfish control from pause without injecting slot claims.
  Three tests covered 5,503 fragment observations, 13 Crablaster
  explosions and both recoil sparks at 3187 and 3565.
* `X3FrostEffectOwnerTests.cs` covers pool exhaustion, the two slot
  lifetimes, fractions, recoil on the ground and in the air, the body
  upgrade and X2. The broader local Release selection passed 424 tests.
  It excludes the separate Tornado Fang capture and the long processor
  export.

## Unassisted replay remains open

`PackagedMovieTraceTests.RecordUnassistedLogicFromInitialState` and
`compare_movie_scene.py` processed all 5,515 inputs and 5,516 states of
Frost Shield independently of the component control. The first
differences in X position, camera, RNG, image timer and task counter
are at observation 734. The paired capture contains 21 holds.
At 733 the shoulder calculation accounts for 770 of the 8,824
master clocks in the [earlier balance](p02-frost-actions.md).
The current CPU export leaves 8,054 measured clocks. This comparison
does not certify audiovisual output or full demo parity.
