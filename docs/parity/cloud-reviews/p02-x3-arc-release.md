# P02 · Arc projection after streamed retirement

The [CPU return study](../native-x3-frost-arc-return/README.md)
established that the last projection occurs before the owner check.
A direct damage test in XSharp covered that branch, but the camera can
retire and reset the owner while its arcs are still waiting for that visit.

| Observation | Independent Release replay at `8a0f7d0f5` | US X3 |
| --- | --- | --- |
| 395 | Pair allocated at `$1358`, `$13D8` | Same |
| 396 | Owner retired and returned to its placement | Retired record keeps its position |
| 397 | Both arcs use the placement, fractions `$01/$D0` | Both use the last motion point, `$6C/$E9` |
| 398–720 | Vacancies keep the misplaced fractions | Vacancies keep `$6C/$E9` |
| 721–722 | `$1358` starts 107 and 25 subpixels behind | New pair inherits the old point |
| 723 | First projection from the new owner | Same |

For a dead streamed owner retired offscreen the assignment back to
the placement saved its prior position in `LastOrigin`. Use this point
in the final projection. The existing velocity, direction carry,
collision, display and release tests keep their original order.

Run `test_x3_frost_arc_return` from `tools/parity` for the US CPU
controls. In Release, `X3FrostArcReleaseTests` advances the packaged
game from the movie start and compares both records through 733.
Positions come from the live owner. Vacancies are compared only on
the two fraction bytes. The synthetic `EarthCommanderArcRetainsTheRetiredPositionAcrossAPlacementReset`
cases exercise both horizontal carry outcomes with no movie.

In the resulting unassisted trace all 7,914 occupied slot observations
on 13–733 agree on presence and, where exposed, world coordinates.
This count excludes camera markers, whose records store different fields.
The [marker check](p02-x3-camera-markers.md) treats them separately.
The first tracked player X change remains on 734. The slot comparison
does not cover enemy poses, sprite queue order or the timing of the post.
