# X2 · Sole Solar camera departure

The [camera and drop controls](../../../tools/parity/test_x2_solar_descent.py)
separate an ordinary departure from the [lethal descent](x2-sole-solar-descent.md).
At the charging pose, moving the camera one pixel past the left limit used
to remove the actor immediately. Its two attachments disappeared early and
the recovery roll was missing. At the adjacent inside position its live
reservation did not contribute to controller order.

The [managed controls](../../../XSharp.Tests/X2SoleSolarRangeTests.cs) admit
the plant through the camera scanner and advance both actor passes. An
original enemy slot now determines order through the same reservation
lookup used by Croaker Hopper. Without a reservation, or with automatic
retirement disabled, the placement policy stays with its existing owner.

* The actor origin can be from −64 through 319 pixels across and from −64
  through 287 down relative to the camera. Crossing any of those edges
  selects routine 4 with health unchanged, contact off and both links
  still allocated. Moving back inside cannot cancel the departure.
* On the next visit, the path beginning at `$07:B2A8` releases both links
  and calls `$08:DFF5` once at the current height. The actor still owns
  its enemy slot at the draw. There is no descent, debris or explosion.
  Row three gives nothing at 219, small ammunition at 220 through 243
  and large ammunition at 244 through 255. A full item bank still spends
  the draw. The normal control advances the seed from `$0D37` to `$275E`.
* A linked placement becomes available after release. Remaining still
  does not recreate it. Crossing its band again reserves the first free
  enemy slot and restores its original height and contact response.
  A copy without the placement link stays retired.

The [movie reader](x2-sole-solar-trace.md) exposes the pending routine.
The camera tests cover discrete placements and the current-height drop.
They do not establish a continuous movie match or a rendered frame.
