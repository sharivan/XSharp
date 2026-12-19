# X2 Pararoid R-5 motion review

The supplied X2 USA image matched the SHA-1 and all eight source spans in
[the prior source record](../pararoid-r5-source.json). Three decisions in the
existing controller differed from the routines.

* At $01:B566..B56A the processor tests the sign of the 16-bit horizontal
  difference. Switching accumulator width leaves that sign intact. The previous
  signed byte reversed the jump at distances such as +128 and -129 pixels.
* At $01:B845..B858 a landing restores the ordinary collision descriptor.
  $01:B7AB..B7BE reselects the centered terrain descriptor when animation flag
  $40 is consumed on every detached hop. Only the first hop had used it.
* At $01:B7D3..B7FC a wall overrides the change to descent unless the ceiling
  branch has fired. The transition to ordinary fall retains the interrupted
  substep until $01:B4E4..B4E6 clears both step fields on the next update.

`X2PararoidR5ReviewTests` exercises these decisions through spawn, ordinary
landing and player capture. The wall test uses a synthetic solid tile at the
apex. The existing capture covers two detached hops but does not record the
terrain descriptor. The added tests do not certify native collision probes,
weapon responses, player overlap, shared input masks or whole-stage parity.
