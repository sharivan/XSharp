# X3 WallShock (event 32 hex)

The supplied X3 USA control receipt in `docs/enemies/native/direct-control-source.json` covers $05:BB14..BBE5. The dispatch at $05:BB08 selects initialization, active control or removal.

- $05:BB66 selects the initial velocity once via $04:D308 and the $06:B42C integer octant mapping. Codes 8 through 23 select downward travel. Testing only the sign of the vertical difference lost shallow slopes and the coincident case. The first update stores the velocity, and the next integrates it.
- $05:BBAF checks both player distances ($09DD and $09E0) against 336 pixels. Camera visibility uses a separate call at $05:BB46. The negative vertical difference retains the unusual low-twelve-bit XOR at $05:BBD0.
- A failed range check at $05:BB5D selects removal without moving or advancing the script. The next dispatch reaches $05:BBE1 even if the player moved back.

`X3WallShockReviewTests.cs` exercises both sides of the 1/8 aim boundaries, coincident positions, the velocity latch, player and camera separation, signed distance thresholds, animation and delayed removal. The previous controller used a sign test and removed immediately from camera coordinates. When no player exists, the adapter uses coincident coordinates and keeps the prior upward default. The reviewed path contains no projectile allocation. The tests below cover the subsequent contact review.

## Visibility, contact and retirement

- $05:BB14 initializes a streamed placement without drawing or contacting the player. $02:E15C reads the five bytes at $06:E383 for event 32. Assembly 80 uses $3F:A0EA, seven two-tick frames (0, 4, 1, 4, 2, 4, 3) with a relative loop. Reversing before movement at $05:BB8A leaves the script running.
- $05:BB46 first calls $02:D636 on the pre-motion origin. The draw flag is set inside the horizontal interval [-32,288) and vertical interval [-32,256) relative to the foreground scroll. While out of view, the patrol continues as long as the player range test passes.
- $04:CB31 uses that flag after the motion call and before the animation tick. $04:CC5C accepts shared edges at integer origins. $06:C536 gives radii 12 and 11 centered at (0,-1), with contact damage two from the event. The weapon half is empty and the dispatch omits $04:CB74. The controller ignores shots and suppresses the earlier automatic damage pass.
- $04:CB31 selects the occupied vehicle when X is riding. $04:CE8F..CEDB applies the hit to the armor and sets a 121-tick guard. Wall Shock opts into an explicit player collision pass. Both the default player damage callback and the Chimera body sweep defer to this pass. Punch handling stays independent.
- $05:BBE1 calls $02:D917 to clear the linked placement and release the record. The adapter marks this as proximity retirement, allowing the placement system to distinguish it from a combat kill.

The focused tests check both exact contact edges and one pixel outside, movement into contact, disabled contacts, crossing the camera margin and returning, and every frame and velocity through both first patrol reversals. A mounted regression checks the shared horizontal edge, a one-pixel change in camera visibility, 32 to 30 armor HP, the 121-tick guard and no rider damage. Rendered output, simultaneous attackers and whole-stage parity still need live comparison.
