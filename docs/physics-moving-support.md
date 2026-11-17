# Moving solid support and jump detachment

The shared sprite transport previously trusted `touchingSpritesUp` after player
input and physics had run, then called `TryMoveContactFloor()` after every carry.
That searched up to half a map cell (eight pixels). A rider that had already
launched could be moved back to the floor without changing its negative jump
velocity, then pulled back again on subsequent platform updates. Leaving the
edge could also retain stale horizontal/vertical transport.

Transport now rechecks rider eligibility and geometry against the support's
**pre-movement** top: alive, not removed/static/noclip, sprite collision enabled,
carrying enabled, nonascending, horizontal overlap and at most one pixel of
floor-probe separation. The realized displacement still goes through collision
resolution with the support ignored. It never inherits the platform's velocity
or searches for a replacement floor. Positive vertical speed and an accepted
jump remain the player's controller's responsibility.

The check lives in `Sprite`, so both core Axe Max logs and the optional X1
Kuwanger elevator use it, as do other solid sprites. Stationary terrain and
world-floor/ladder timing are unchanged.

[Source evidence](objects/x1-moving-support-source.json) pins the USA 1.0 ROM
and bounded helper bytes/hashes. Elevator $87:AF10 resolves overlapping feet;
$82:C70E adds the platform's position delta to X without writing jump velocity.
Log $81:B2B6..B331 separates overlap correction from supported X displacement.
These findings guide the host repair; they do not certify all moving object
collisions, native scheduler phase order, or frame-perfect trajectories.

The device-free tests run production player input/vertical physics and sprite
transport for custom/X1/X2/X3 profiles, elevator-like upward motion and log-like
horizontal motion. All 15 original cases pass after the repair; nine failed
against the previous production source. The full 24-case support suite covers
pre-input carry, variable jump release and contact eligibility changes; 307
selected player/ladder/ride-armor/Axe Max regressions passed. No render/audio
device or ROM is needed to run the regression tests.
