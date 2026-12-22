# X3 Iwan de Voux

The X3 roster selects Iwan's resources for event `$29` outside levels 1 and 2.
Both names resolve to `x3/29-ice-de-voux`, entry `$07:E9EF` in the revision
identified by SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
The shared dispatch has no stage check in the reviewed body paths.

- `$07:EA01` selects the immediate fall at `$07:EA5E` via placement bit 7.
  The factory converts this to `StartFalling`.
- `$07:EB17` calls `$07:ED38` for an absolute integer X distance below
  128. The next 29 updates toggle bit 1 of Y. Update 30 restores Y and
  enters the falling state. The first motion update adds 0.25 px downward.
- The direct fall begins at 4 px/update downward. The strict comparison at
  `$07:EB60` precedes acceleration at `$02:D7C2`, allowing 4.125 px on
  the first update. The next update clamps the speed to 4.

`X3IwanDeVouxReviewTests.cs` exercises stage 6 creation, both sides of
the trigger, shake timing and both initial falls. The former generic idle
path remained stationary for both placements. The shared [shell and shard tests](X3-IceDeVoux.md#original-projectile-slots)
also exercise Iwan's hanging shell, shake ordering, animation cycle and
release after owner removal. [The shared contact and destruction paths](X3-IceDeVoux.md#contact-order-and-destruction)
also apply to Iwan. The combined actor test checks all 52 shell updates
and the exposed and rebuilding poses with Iwan's stage resources.
The [ceiling and impact effects](X3-IceDeVoux.md#ceiling-and-impact-pieces)
use that same sheet. The effect tests exercise Iwan's full hanging sequence
and successive ordinary rebounds.
These are controller regressions. Animation timing, dependent actor lifetimes and complete
stage parity have no capture-based verification here.
