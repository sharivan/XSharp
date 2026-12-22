# X3 Notor Banger

The local X3 USA image matches the SHA-1 in the existing Notor Banger metadata.
The controller at `$07:884D` samples the signed integer X difference for facing
(`$02:E13F`, ties face right). On the final preparation tick, `$02:DA99` compares
the difference plus 64 to 128 as an unsigned word. The near range includes -64
and excludes +64. The previous absolute fixed-point comparison lost the left
edge and could classify fractional coordinates differently.

A shot event at `$07:8891..88AA` returns through the allocation helper. The
normal support check at `$07:89D4` resumes on the following update. Projectile
02 calls `$02:D58A` at `$04:EAE6` before applying gravity. Its camera-relative
window is [-64,320) by [-64,288). Outside that window it skips motion and
clears the slot through `$04:EB17` and `$02:D933` on the next update.

`X3NotorBangerReviewTests.cs` follows the real windup to the first shot,
checks both launch scripts, facing, muzzle, velocity and position, removes
support on the shot update and exercises both edges of each camera axis.
These are static-source and engine regressions. Stage-preservation behavior,
weapon-specific reactions, collision service order and live timing
remain outside this review.

## Smoke, allocation and impact

$07:88A1 queues sound 58 before either allocation. $07:8A3D requests a
small effect from $02:D859. Only success writes the muzzle table index
to +39. $07:89F9 independently requests projectile 02 from $02:D8DE and
uses that saved index even when smoke was refused. The managed actor
initializes it to zero on spawn. Retention of +39 across different body
occupants has not been verified. The stationary smoke uses the existing
assembly 17 frames. $02:F2CE checks the same terminal flag as the moving
trail but skips its displacement.

With original slots enabled, initialization leaves the shell hidden and
stationary for one dispatch. The 64-pixel lifetime check precedes gravity.
The 32-pixel submission check follows movement. Receiver 02 handles X3
weapons. $04:EB17 emits the explosion on the dispatch after impact and
releases the slot on the following dispatch. The new regressions exercise
both pools independently, retained coordinate fractions, smoke duration,
the two margins and the explosion cue. Original video alignment remains open.

The level importer converts bit zero into `JumpsAfterVolley`. The body
reads this option at the end of a volley. The legacy placement reader
recovers the setting from saved placement data without moving the body.
