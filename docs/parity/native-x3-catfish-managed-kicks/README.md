# P04 • XSharp wall controllers across the six Catfish recordings

The [managed test](../../../tools/parity/test_x3_catfish_managed_kicks.py)
runs the XSharp `999a448e` player on local wall fixtures with the private
P1 input and the measured logic schedule. All 35 requests agree on
horizontal and vertical displacement and on both components of
`Player.ControllerVelocity` over 451 active visits. Eight more comparisons
retain the previous result on a held clock. The test uses exact 16.16 values,
including sign reversal for the native positive-up speed.

| Recording | Requests | Active visits | Held observations |
| --- | ---: | ---: | ---: |
| Begin | 11 | 143 | 4 |
| Climb | 14 | 182 | 4 |
| Heart Tank | 2 | 26 | 0 |
| Neons to Heart Tank | 7 | 87 | 0 |
| Frost Shield | 0 | 0 | 0 |
| Tornado Fang | 1 | 13 | 0 |

## The first reported differences

At Neons 49, Heart Tank 209 and Tornado Fang 869 the
[native task](../native-x3-wall-posts/README.md) writes action $10.
XSharp's `Player.WallJumpAge` is already 1. Its `Player.State` still
says `WALL_SLIDE`. On the next visit the age reaches 2 and the state
label remains unchanged. It becomes `WALL_JUMP` on the third visit.
The launch speed appears on visit six. Displacement begins on visit seven.

Across the 451 visits there are 56 `WALL_SLIDE`, 12 `FALL` and 383
`WALL_JUMP` labels. All 68 differences are at ages one or two. Neons
58 starts a second kick after nine visits of the preceding kick. It
already has the `WALL_JUMP` label, so its age reset adds no label
difference. The test excludes active arm, air dash and acquisition
owners before applying the age rule in `compare_movie_scene.controller_fields`.
That rule identifies the active controller throughout. Altering gravity
would disturb the measured positions.

## How the local test is prepared

There are 34 independent starts. The Neons pair stays in one run.
For an ordinary start the ROM probe reads the wall side at $04:CA52.
It samples ten cells in that column via $04:BE53. The no-display
`LadderGapPhysicsTests` fixture receives those material codes, the
within-cell height, both position fractions, incoming speed and P1.
For an existing slide the warmup count comes from the remaining hold
at +$77. The first slide visit has no warmup. For the four continuing
falls, +$5C supplies the retained air speed. At Begin 711 this is
885 subpixels. Assuming 376 produces five wrong velocities before
launch even with stationary positions.

Two arm interruptions use `PrepareX3InterruptedArm`. Climb 458 needs
the two preceding visits for the handoff through $12/00 to $08/00.
A new fall clears both speeds on the jump edge. Heart Tank 264 needs
the second shot on the prior visit and a wall on the left, with no
saved side. A mirrored wall initially gave the same launch but missed
the two-pixel correction at 271. The local control uses the left
material column and the prior position fractions.

On the other 33 requests the test also measures the managed flash
height on age two. It agrees with the native index 29 times at +18,
three at 0 and once at −16. The [effect tests](../native-x3-catfish-wall-effects/README.md)
cover slot ownership and retirement separately.

This control does not instantiate the full level. The stage clock, local
entrances and input are supplied. Camera motion, other actors, actual
weapon lifetimes and the source of holds remain outside the comparison.
The motion agreement uses local displacement from each start. It cannot
establish the route to that position or the world position of a rendered
effect.

## Reproduce

Use `XSHARP_TEST_ROM_X3` for X3 USA and `XSHARP_TEST_X3_CAPTURES` for
the private scene directory. Set `XSHARP_TEST_X3_WALL_MANAGED` to the
absolute directory of a trusted .NET 9 test build of XSharp `999a448e`
containing `XSharp.Tests.dll`, `XSharp.dll`, `XSharpShared.dll` and their
dependencies. The helper uses the installed .NET 9 SDK in a temporary
directory. It does not edit the engine or write to the build.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_managed_kicks
```
