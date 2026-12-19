# X3 WallShock (event 32 hex)

The supplied X3 USA control receipt in `docs/enemies/native/direct-control-source.json` covers $05:BB14..BBE5. The dispatch at $05:BB08 selects initialization, active control or removal.

- $05:BB66 selects the initial velocity once via $04:D308 and the $06:B42C integer octant mapping. Codes 8 through 23 select downward travel. Testing only the sign of the vertical difference lost shallow slopes and the coincident case. The first update stores the velocity, and the next integrates it.
- $05:BBAF checks both player distances ($09DD and $09E0) against 336 pixels. Camera visibility uses a separate call at $05:BB46. The negative vertical difference retains the unusual low-twelve-bit XOR at $05:BBD0.
- A failed range check at $05:BB5D selects removal without moving or advancing the script. The next dispatch reaches $05:BBE1 even if the player moved back.

`X3WallShockReviewTests.cs` exercises both sides of the 1/8 aim boundaries, coincident positions, the velocity latch, player and camera separation, signed distance thresholds, animation and delayed removal. The previous controller used a sign test and removed immediately from camera coordinates. When no player exists, the adapter uses coincident coordinates and keeps the prior upward default. The reviewed path contains no projectile allocation. Collision scheduling, rendering and live scene parity remain unverified.
