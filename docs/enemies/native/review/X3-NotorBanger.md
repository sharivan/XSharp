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
muzzle effects, weapon interactions, collision service order and live timing
remain outside this review.

The level importer converts bit zero into `JumpsAfterVolley`. The body
reads this option at the end of a volley. The legacy placement reader
recovers the setting from saved placement data without moving the body.
