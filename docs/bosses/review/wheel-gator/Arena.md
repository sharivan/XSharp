# Wheel Gator room service

The USA X2 image reviewed here has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
Stage 08 places event $45 immediately before $3C, both at (3968,1384). Stage 12 repeats the pair at (896,1384).
The placement defines a 256 by 256 room with its origin 128 pixels left and 104 pixels above the events.

## Surface

* $01:E31D seeds the transition by copying 32 bytes from $2F:9FE0 into $6A00. The host pairs the dormant room with the boss when the last door opens. A second request at boss spawn reuses the actor. Its empty hitbox and disabled physical movement leave the door crossing to the door controller.
* $05:8639..865B dispatches event $45. After initialization, a nonzero $0A83 branches directly to the wave worker. Otherwise a new mapped button in $0A12 mask $30 writes 4 to $0A83 and bypasses only this worker invocation. Player correction still runs when $1F54 is clear. The XSharp adapter uses weapon switch edges and a local four-tick cooldown. The lifetime of the native player latch needs an input trace.
* The existing `WheelGatorControl.Arena` stores the circular 128-byte history sampled every two horizontal pixels. The body requests a pulse train once, consumed on the next service turn. The body, its projectiles, the support check and the visible oil read the same samples.
* $05:87AF..87E7 adds 208 to the sample modulo 256. It compares that unsigned value against the low byte of player Y plus 20. Strictly below this threshold, the surface writes its own height minus 16 to the low byte of Y, retaining subpixels, and sets ground bit 4 in $0A04. XSharp publishes a downward support contact for the following player update. Capture suppresses the correction.
* $00:D2C6 consumes the pending Cx4 update in $1F6C. The two indices in $1F6D/E feed command $0C through $7F80 and $7F83. Presentation currently draws contiguous heights using two colors from the stage 08 foreground palette (line 7, entries 10 and 11), clipped to the interior between the side walls. Matching Cx4 tile synthesis, dynamic palettes, mask priority and the exact first visible scanline still need visual comparison. The service stays still during the door crossing.

## Drill

$03:C0E1 edits one map 40 pixels ahead of the body at its current Y. The collision probe and the write use different offsets.
The row comes from Y minus the camera top minus 16, rounded down to a multiple of 16. At $06:D3EC the first 11 word pairs belong to stage 08. The next 11 belong to the rematch. The first word in each pair is for the left wall.

The stage 08 package uses ordinary solid ($3B) and door ($3D) maps on the sides. Left rows 4 and 5 produce solid replacements $32 and $34. The remaining replacements have nonlethal spike collision ($3E), as do all rematch replacements. The service restricts writes to intact side columns and valid rows. `SetMapLocal` updates the placed map and preserves an active geometry cover, recording the new underlay for restoration. The replacement data for stage 12 does not by itself enable that encounter.

## Verification

`X2WheelGatorArenaTests` checks both packages, protected cells and support thresholds across the pulse train. Set `XSHARP_TEST_ROM_X2` to check all 44 words against the reviewed image. These checks do not establish movie parity.
