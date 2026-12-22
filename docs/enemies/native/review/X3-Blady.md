# X3 Blady, event 03

## Contact and deployment

The X3 USA image identified in `mmx3-weapon-scan.json` assigns receiver
06 and assembly 1C at $06:E298. $07:859A overrides the record with 16 HP
and contact 2. The normal, dash, semi-charged and fully charged Buster shots
deal 3, 5, 5 and 9 HP respectively. The extractor follows the word at
$06:E4B1 to $06:E5F5. Column 08 dispatches response 86 at $04:D00E
without a direct HP debit. The subsequent attachment is still open.

The active update runs movement and animation, checks the first eligible
weapon at $07:860B and on survival checks X at $07:861E. The previous
submission controls both passes. $07:8622 submits the new position with
the 32-pixel margin. A missed submission skips defeat effects and drops.
The mode 0A entry at $07:85F9 shares the drill countdown at $02:DDF6.

A surviving hit stores its weapon column with bit 7 set. $07:8675 arms
the blades only for 80 (column 00). A hit in the air stays armed until
landing. $07:865A sets +2F in flight and $07:866D clears it on landing.
This also suppresses the charged Triad field while airborne. Deployment
plays cue 44 and freezes the rolling timer. Script 02 raises the origin
ten pixels before switching to script 04 and accelerating from rest.

The two descriptors at $06:BC9E and $06:BCA8 supply separate contact
and terrain geometry. $04:CC5C reads the first four bytes. $04:C1E5
uses bytes 5 through 9 to probe the leading side. The compact shape
is 26 by 26 with a six-pixel inset. Extended blades have a 42 by 44
damage box and 44 by 44 terrain box with an eight-pixel inset. The
shared X3 terrain probe retains the subpixel remainder. Special surfaces
that need additional collider work remain unverified.

## Defeat

$07:8664 stops rolling after 480 movement updates or a side impact.
$07:86DC requests a small explosion, then $07:8717 emits selectors
6 and 9 for armed blades followed by 8,7,8,8 for either form. Only the
last two toggle the horizontal flip. $3F:8FD2 holds the existing poses
10 through 13. A weapon defeat also requests row 02, 07 or 08 according
to $06:BC26. The following dispatch frees the record.

`X3BladyReviewTests` exercises native Buster variants, first contact,
slot ordering, drill stun, the two terrain edges, fragment orientation,
submission bounds and weapon-dependent drops. The level smoke
`--blady` enters X3/03 placement 49 and fires a native basic shot in
both slot modes. This covers the controller and selected frames.
Whole-scene movie parity and final pixel composition remain open.

## Ground dust

Blady already had dedicated rolling and blade control. The missing transition
was the call to $07:8770 when deployment finishes at $07:86B4. The old body
switched to script 04 without creating the helper.

The supplied BladyDustHelper spans in docs/enemies/native/projectile-source.json
and Blady.animations.json identify helper 01, parent ownership and script 05.
$01:F2C6 checks the parent's airborne flag before copying integer X and Y+18.
$01:F2F4 checks the parent again during playback and returns to the waiting
state on the script marker. An active puff stays at its sampled position even
when the owner leaves the ground. The helper uses the existing X3 small-effect
pool when native slots are enabled and has no collision or damage path.

The active helper checks $02:D58A before processing the marker. It retires
outside the camera plus a 64-pixel margin. $02:D636 uses a 32-pixel margin for
drawing. BladyDustDistinguishesDrawFromRetirementBounds covers the edges of
both windows. The adapter uses the current viewport dimensions.

The two directions of BladyEmitsOneStationaryDustHelperOnlyWhenTheBladesFinishOpening
exercise the deployment boundary, frames 8 and 9, reuse after the marker, the
airborne gate, re-landing and owner removal. The original controller would
fail the single-helper assertion. Render ordering, offscreen service timing,
and pool saturation in a live scene remain unverified.
