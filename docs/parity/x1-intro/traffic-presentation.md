# Intro traffic exhaust and armor dust

## Reference

The X1 USA Rev 1 routine for damaged highway cars (`$82:F5C8`) requests
small effect `$09/80` every eight logic updates. It chooses two offsets before
moving the car. Damaged armor requests the same effect at `$83:D80D` with
a random drift direction. Position and velocity were already checked.
The previous shared smoke animation could restart while the particle was
still drifting and its submission did not follow the native camera window.

`$81:F001` initializes sprite `$17`, chooses the low seven bits of the variant
as the script selector and calls `$84:8EEA` even on the first dispatch.
Both `$09/80` and `$09/00` select `$AF:AE40`. Ages are zero-based since
initialization and only count dispatched updates.

| Age | Image | Atlas cell | Cursor | Timer on entry | Flags |
| --- | --- | --- | --- | --- | --- |
| 0–4 | 3 | 0 | $AE40 | 5 | 0 |
| 5–9 | 4 | 1 | $AE43 | 5 | 0 |
| 10–14 | 5 | 2 | $AE46 | 5 | 0 |
| 15–17 | 6 | 3 | $AE49 | 3 | 0 |
| 18–20 | 7 | 4 | $AE4C | 3 | 0 |
| 21–22 | 31 | 5 | $AE4F | 2 | 0 |
| 23 onward | 31 | 5 | $AE52 | 2 | $80 |

The final relative branch repeats just the last two-tick entry. Stationary
dust expires on the first terminal timer value of one (`$81:F051`).
Drifting smoke keeps the terminal image until its signed speed crosses
zero (`$81:F06B`). Only leftward drift sets the mirror bit. `$82:80B4`
tests the integer position relative to the camera with a 32-pixel margin
on X and a 16-pixel margin on Y, excluding the upper bounds. A hidden
puff still owns the slot and continues to move. Armor smoke releases its
slot during the earlier controller sweep and refreshes draw eligibility
after scrolling. Frame 1675 of the Vile clip exposes the distinction.
The camera moves from X = 7203 to 7205, making the puff at 7491 visible.

`X1ExpandingSmoke` uses the six existing `TombotDust/Expand` cells.
The final image contains six opaque pixels. The animation holds it until
the speed or timer condition ends the effect. `$09/01` is a different
sequence (`$AF:AE57`) already checked by the lemon impact audit.

## Armor arrival

In the Vile clip, frame 320 dispatches `$83:D65E` to allocate a jump
overlay via `$83:CD18` (`$2C/0C`). It retains the free slot's old position
on its first hidden tick. `$83:F9F4` then follows the armor's integer
coordinates, preserving both fractional bytes. It displays image 34
on frames 321 and 322.

On frame 377, `$83:D681` calls `$83:CD41` before the two independent
dust allocations at `$83:CD6C`. The stationary `$10/0B` landing overlay
occupies slot 1 through frame 397. The two puffs therefore occupy slots 2
and 3 through frame 400. `$82:EDA5` and the jump routine both initialize
without drawing. Assemblies `$4A` and `$4F` share the `$AF:C2CE` table.
XSharp reads selectors 11 and 12 from the existing armor animation data
and displays images 29 through 34 from the existing Ride Armor atlas.
Image 34 has identical dimensions, pivot and ARGB pixels on both sheets.
Writing the two puffs' origins before reserving their slots preserves
the original fractional bytes. Defining those positions as spawn parameters
instead caused the post-spawn reset to discard the fractions, affecting
later smoke that reused those slots.

## Automated comparison

The seven Intro movies provide the following samples in the 31 small
slots starting at `$1928`. A pending allocation during the music upload
still contains the prior owner's animation bytes.

| Movie | Effect | Active | Pending | Draw flag set |
| --- | --- | ---: | ---: | ---: |
| First Bee Blader | $09/80 | 324 | 0 | 264 |
| Vile | $09/80 | 1,810 | 16 | 1,609 |
| Vile | $09/00 | 280 | 16 | 264 |
| Vile | $2C/0C | 3 | 0 | 2 |
| Vile | $10/0B | 21 | 0 | 20 |
| Total | | 2,438 | 32 | 2,159 |

`tools/parity/x1_traffic_presentation.py` checks each active slot, type,
initialization and fixed-point position. For initialized records it also
compares draw eligibility, pose, timer, script cursor, flags and actual
atlas cell, plus the smoke mirror bit or the overlay kind. The continuous
transfer-timed run matched all 2,438 records across 9,342 samples, with
no unexpected allocations. The check covers controller state and frame
selection. Final pixel composition and the
cars' chassis artwork require separate visual verification.
