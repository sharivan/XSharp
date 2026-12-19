# X2 Beetron ($22) flight review

Verified the four ranges in [the terrain receipt](../beetron-terrain-impact-source.json) and followed the related paths in the same supplied X2 revision (SHA-1 637079014421563283CDED6AEAA0604597B2E33C).

* $07:D190 sets vertical acceleration to 8/256. $07:D239 compares whole-pixel coordinates. A target to the left or at least eight rows away keeps vertical tracking active. $07:D62B applies acceleration, moves, limits the stored speed to three pixels and clears it on vertical contact. The engine uses positive Y downward.
* $07:D375 decrements the timer before motion. $00:D974 adds $18/256 and integrates position before the sweep at $07:D38A. Only the clear path limits stored speed to $400/256. The first over-limit step is $408/256 and subsequent clear steps are $418/256.
* On ordinary right-wall contact $07:D3BA reverses the incoming speed. $07:D426 checks for a negative speed before each $00:D93A update. This gives the rebound its duration, including a possible final positive fraction.

The previous adapter tracked at constant speed, clamped before moving, and rebounded at a fixed two pixels. X2BeetronReviewTests.cs covers tracking in both directions, vertical speed and contact, integer gate boundaries, the 119 moving charge updates, expiry and ordinary impacts before and after saturation.

The standalone adapter retains its range, windup, timeout recovery, engine terrain and damage, and approximate animation sequences. The linked actors, special $33 terrain branch, encounter effects, post-rebound animation waits and stage transitions are still outside this controller. No live comparison or complete parity claim.
