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

## Mine cart momentum

X1 USA object 2B supplies an additional speed on sustained contact. At
`$88:982C` the cart compares current and previous contact flags. The first
top contact applies the vertical correction only. On continuing contact,
`$88:9832` writes the signed 8.8 horizontal speed to player `$0C21` and the
cart adds its resolved displacement to the rider. This distinction matters
on a reversal, where the wall limits travel before the next jump.

The jump and fall paths at `$81:8508` and `$81:85D6` call `$81:9D00` after
ordinary movement. It sign-extends player field `$79` and adds it directly to
the horizontal position. The player can steer against this speed without
losing it. The terrain contact path at `$84:994C` clears the field.
`Player.CarryWithMomentum` opts into this behavior. The player integrates
the extra displacement before collision resolution and keeps controller
velocity independent. The ordinary support path remains unchanged.

The device-free tests run production player input/vertical physics and sprite
transport for custom/X1/X2/X3 profiles, elevator-like upward motion and log-like
horizontal motion. All 15 original cases pass after the repair; nine failed
against the previous production source. The full 24-case support suite covers
pre-input carry, variable jump release and contact eligibility changes; 307
selected player/ladder/ride-armor/Axe Max regressions passed. No render/audio
device or ROM is needed to run the regression tests.

## Wire Sponge Probe8201U

In a controlled LevelSandbox trace X initially landed on the moving Probe8201U at update 5. Across 385 observations from that point, the earlier build lost grounded contact in 65 updates. The distance from X's feet to the support top ranged from 0.53125 pixels of penetration to a 3.0625-pixel gap. The solid-sprite collider now resolves downward contact against the actual fixed-point top and keeps it during close floor adjustment. The same trace reports zero separation and grounded contact for all 385 observations after the first landing.

For the original comparison, BizHawk played the USA X2 Basic Movements movie into Wire Sponge. X was repositioned near the platforms after the scene streamed in, then placed above a Probe8201U of the same type. From the first idle update, all 252 observations had a constant 40-pixel difference between the integer origin Y coordinates of the rider and the support. The original and XSharp captures used different instances of the same platform family. The trace comparison establishes the stable support behavior at the tested approach. The headless regression checks fractional motion while the platform rises and falls, with both update orders.
