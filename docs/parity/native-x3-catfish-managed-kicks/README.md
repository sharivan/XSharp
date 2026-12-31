# P04 • XSharp wall controllers across the six Catfish recordings

The [managed test](../../../tools/parity/test_x3_catfish_managed_kicks.py)
runs the current XSharp player on local wall fixtures with the private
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

## The slide image and the following impulse

At revision `999a448e`, 56 visits still reported `WALL_SLIDE` and
12 reported `FALL` at ages one or two. The current controller reports
`WALL_JUMP` for all 451 active visits. The test checks that label
directly, including a second kick on Neons 58. It also checks the facing
bit and the saved wall byte on every active and held observation.

The physical wall, outgoing image and saved direction can differ.

* At Climb 319 and Tornado Fang 869, $04:89B2 and $04:89BA keep the
  outgoing slide turned away from the wall. $04:A786 retains the wall
  direction. $04:8858 restores it one visit later. The stage 05 and
  stage 0A probes in [the request test](../../../tools/parity/test_x3_wall_requests.py)
  enter slide at $12/00. They compare jump edges after zero, four,
  five, six, eight, ten, eleven and twelve visits on opposite walls. The first flipped
  image is the sixth slide visit.
* At Heart Tank 264 the [second stock debit](../native-x3-catfish-managed-arm/README.md)
  leaves $40 in +$4F. The old arm image still faces left. The kick
  and the shot turn right on 265. Restoring the physical contact at
  that point used to reverse the following impulse as well. The
  corrected kick retains the right-facing pose and travels left,
  including both ledge contacts at 271 and 272.

The launch speed appears on visit six. Displacement begins on visit seven.

## Firing on the jump edge

The two wall probes also issue Jump and Shot on the same update. They
run the original dispatch from $00:D957 and check that $04:89B2
precedes $04:A786 and that the weapon reads the result at $01:8BA0.
The kick request advances the slide cell once. A continuing slide
still derives its direction from the stored wall, while the kick
request already carries the outgoing facing.

| Completed slide visits before Jump | Image | Direction | Horizontal distance | Vertical offset |
| --- | ---: | --- | ---: | ---: |
| 0, 4 | 44 | Toward the wall | 23 | −7 |
| 5, 6, 8, 10 | 45 | Away | 20 | −4 |
| 11, 12 | 46 | Away | 18 | −2 |

The 32 trials cover both walls and the ordinary Buster and Tornado
Fang. Coordinates are relative to the launch origin before the later
position correction. Both projectiles retain the facing in +$11.
The signed horizontal speeds have magnitudes $0400 and $0200.
The [managed boundary cases](../../../XSharp.Tests/X3WeaponLaunchTests.cs)
also check the incoming slot fractions. The held Frost Shield has its
own [tracking test](../../../XSharp.Tests/FrostShieldIntegrationTests.cs).
A launch out of free fall remains a separate case.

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
absolute directory of a trusted .NET 9 test build of the current sources
containing `XSharp.Tests.dll`, `XSharp.dll`, `XSharpShared.dll` and their
dependencies. The helper uses the installed .NET 9 SDK in a temporary
directory. It does not edit the engine or write to the build.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_managed_kicks test_x3_wall_requests
```
