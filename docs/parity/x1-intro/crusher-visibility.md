# Crusher visibility on the X1 highway

USA Rev 1 clip 0, [first Bee Blader](frame-advance-first-bee.json),
has separate carrier and head submissions. WRAM sample numbers here
start at zero. The visual checks use the normal-speed captures, where
the corresponding image is displayed on the next update.

## Dispatch and collision

* `$82:969D` initializes the carrier. The call at `$82:96D8` reserves a
  type `$09` child. Neither has an image submitted on this update. On
  the next update `$82:85B4` initializes the head while `$82:9773` selects
  the carrier patrol script. The carrier first submits on that update.
  The head first submits one update later at `$82:85E2`.
* `$82:9710` tests carrier retirement through `$82:806E`. The live
  rectangle extends 64 pixels on every side. Inside this rectangle the
  carrier continues its routine even when hidden. After movement,
  `$82:9733` calls `$82:80B4`. This sets the draw flag at +$0E for an
  integer origin in `[-32, width + 32)` and `[-16, height + 16)`.
  Re-entry requires no new spawn.
* The head advances first. On detached descent `$82:86DC` reads the
  previous submission before gravity. The new submission uses the
  post-motion position and precedes the attached coordinate copy made
  later by the carrier. The two flags may therefore differ for identical
  final integer coordinates.
* Both active routines test visibility before `$84:9B43` scans weapon
  slots. A hidden part cannot consume a projectile. The player check
  at `$84:9B03` also reads +$0E. The engine applies the visibility
  guard to player contact in its existing touch pass. This does not
  establish exact first-contact timing at every camera boundary.
* The carrier explosion routine `$82:9928` sets routine 4 but returns
  through `$82:9733` for a last draw. `$82:9937` releases the record on
  its next dispatch. Head cleanup after a lethal hit has no such draw.

## Evidence

The previous uninterrupted transfer-clock replay had 87 draw-flag
differences across 902 carrier records. Ten were early submissions,
70 were outside the draw window, and seven were missing final
submissions. The 916 head records had 90 differences, including ten
allocations, ten initializations and 70 outside the draw window.
Offscreen differences along the left edge can be entirely clipped by
the display. The right edge and destruction examples below show why
correct timing also matters onscreen.

After the change, the uninterrupted replay matches all 902 carrier
records (822 drawn) across 628 samples and all 916 head records
(819 drawn) across 640 samples. The [automated comparison](../../../tools/parity/compare_x1_intro.py)
binds each display flag and submitted image to position, stored velocity
and initialized HP. A hidden slot's previous image is ignored. These
are draw decisions, so they do not certify the resulting pixels.

The [visual regression](../../../tools/parity/test_x1_intro_opening_pixels.py)
checks the seven rows below against the normal-speed recording. For
each row, position the existing Crusher atlas image using the
integer slot position minus the sample's camera position and the
frame origin in `Crusher.json`. Count opaque texels inside the
256×224 viewport and compare their RGB555 values at exactly these
coordinates in the indicated normal-speed PNG.

| WRAM | Slot | Image | Display | Matching opaque texels | Observation |
| ---: | --- | ---: | ---: | ---: | --- |
| 830 | $0EA8 | 4 | 831 | 0/197 | Carrier initialized, no draw |
| 831 | $0EA8 | 4 | 832 | 259/259 | First patrol draw |
| 896 | $0EA8 | 4 | 897 | 0/499 | Carrier initialized, no draw |
| 897 | $0EA8 | 4 | 898 | 566/566 | First patrol draw |
| 1048 | $0E68 | 4 | 1049 | 0/499 | Carrier initialized, no draw |
| 1049 | $0E68 | 4 | 1050 | 532/532 | First patrol draw |
| 867 | $0E68 | 7 | 868 | 745/748 | Final body draw during the explosion |

For initialization rows, image 4 is the early patrol pose incorrectly
shown by the old engine. Native image bytes are stale until script
selection. Whole-screen comparison with XSharp is still open.

## Overlap on update 867

The health pickup in slot `$1628` is centered at (182, 48). Its right
edge covers (188, 46), (188, 47) and (188, 48) of the Crusher at
(201, 48). The RGB555 components there are (3, 3, 3) instead of the
uncovered body's (5, 5, 5). Compositing the 124 opaque pickup pixels
after the 748 body pixels matches all 869 unique positions in sample
868. The continuous engine replay checks this submission order. The
[image test](../../../tools/parity/test_x1_intro_opening_pixels.py)
compares the two atlas projections with the normal-speed PNG.

## Pickup controller

In USA Rev 1, `$82:E34E` selects `$AF:AC9A` (large HP, image 2)
or `$AF:ACAD` (small HP, image 6). Initialization submits a sprite.
Launch at `$82:E3AC` does not. The rise, descent and settlement at
`$82:E407` retain the same image and countdown. In contrast, ammunition
runs its animation in the air after launch at `$81:DF21`.

On the following supported dispatch, `$82:E46E` selects `$AF:AC9F`
(images 3, 4, 5, 4) or `$AF:ACB2` (7, 8, 9, 8). The first call to
`$84:8EEA` immediately spends one of the two ticks. The first movie
shows the flight cell on update 1227 and the supported cells on
1228, 1229, 1231, 1233 and 1235. All 124 then 148 opaque pixels per
pose match their respective next video samples.

`$82:80B4` tests draw eligibility within −32..287 horizontally and
−16..239 vertically. The wider retirement test at `$82:806E` leaves
the slot alive beyond that area. On update 1361 the outgoing slot
retains its last pose and remaining tick. It is free on 1362.
The [comparison](../../../tools/parity/x1_health_drops.py) checks
pickup position, stored speed, collection, pose, draw crop and pivot.
The supplied movies exercise large HP. [Engine tests](../../../XSharp.Tests/X1RecoveryTimingTests.cs)
also cover small HP and the horizontal visibility boundaries.

[Engine regressions](../../../XSharp.Tests/CrusherVisibilityTests.cs)
exercise the first carrier and head submissions, the crossing at
−32/−33 pixels, re-entry, adjacent visible damage windows and final
carrier display.
