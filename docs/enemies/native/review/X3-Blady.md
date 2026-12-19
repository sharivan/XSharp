# X3 Blady ground dust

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
pool saturation in a live scene, weapon tables and death debris remain unverified.
