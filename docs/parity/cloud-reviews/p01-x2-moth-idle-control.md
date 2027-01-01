# P01 X2 · Re-entering idle control

The [horizontal comparison](p01-x2-moth-horizontal.md) exposed two ways
for +$5C to keep another controller's magnitude during ordinary idle.

* At the end of the [Moth capsule celebration](p04-moth-capsule.md),
  $08:B613 posts idle on 603. Its last pose retains the entering dash
  magnitude of 885. The following idle dispatch at $08:96C0 loads 376.
  The high-level player had retained 885 through 621. All 18 mismatches
  are gone. The 934 aligned positions agree before the first position
  difference at 934.
* A rejected step from idle tried pre-walk speed 256 against the wall.
  Both directions now keep 376 without changing ground velocity. This
  resolved 19 differences in Gator Capsule starting at 1791. Its 7,253
  active magnitudes and 7,244 available terrain contacts agree.

The Neons, Burner and Slope Jumps diagnostic traces remain byte identical
across all 2,285 positions.

## Presentation on Neons 484

The [camera interrupt](p01-x2-moth-life.md) holds logic counter 182.
The second airborne arm action retains script $A3D4, image $61, one tick
and cached image $61 with a pending request. The arm supplies the
presentation while FALL remains the underlying movement state.

The command begun on 483 finishes on 484 without an upload. The paired
native OAM, VRAM, CGRAM and RGB24 results at 484 equal 483. At 485 the
next image is $62 with 12 ticks. OAM, VRAM and RGB24 change and CGRAM
stays fixed. The [Mode 1 projection](../x2-moth-interrupt-boundary.md#neons-display-from-the-saved-state-through-the-final-input)
and these controller observations show no difference at 484.

The packaged scene comparison observes the selected pose and ordering.
An additional pass through TickAndRender, X2StageRaster and SnesPassCapture
reads the high-level 256 × 224 color surface in memory. The paired native
screens and the high-level surface both repeat 483 on 484. Their actual
RGB24 values differ at 21,926 pixels on each display. The first pixel
is (64, 0), native $528473 versus managed $5A8C7B. This comparison uses
the same input and display numbers. The active gap is therefore the
packaged presentation. This result does not exercise the Windows driver.
The separate experimental animation observer requires an initialized
idle slot and is unavailable on this entrance.
