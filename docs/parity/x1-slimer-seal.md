# Thunder Slimer during the room seal

A04 has two independent controls. The door owns player input. An airborne
bubble can still attach to X while its own parent is sealing the room.
`Player.CanBeCapturedBy` previously rejected the overlap as soon as it saw
`InputLocked`, so the parent release never left an attached child.

The exception is specific to a live Thunder Slimer bubble whose shooter
owns this seal. External input locks, another encounter and a scene lock
still block it. The serialized input bit keeps its original field position
and named snapshot identifier. Releasing the encounter restores player
control. The bubble continues to hold X until its own release.

## Controlled contact on USA X1 1.0

`test_x1_slimer_seal.py` uses the room setup from
`test_x1_slimer_anchor.py`, injects a pending airborne bubble into a free
hostile slot, and takes the initial Buster quota from $86:BAB8. These
visit numbers are local to this test.

| Visit | Bubble and player |
| --- | --- |
| 150 | The bubble enters $0E while X remains in $1E/$04. |
| 155–156 | A retained Y fraction of 0 or 255 enters $0C on 155. Fraction 127 waits one more visit. |
| 157 | Shot input spends six bubble ticks. The timer becomes 113 or 114. No Buster is reserved. |
| 164 | The body releases X after the bubble visit. |
| 165–166 | Jump and a right-facing shot reserve $1228. The next player visit enters fall. |
| 174–175 | The left-facing request uses $1268. Both records remain and the same bubble still owns X. |

`X1SlimerDoorCaptureTests.cs` exercises the overlap, the two subsequent
requests, adjacent locks and both values of the input bit on restore.
The managed fixture advances the seal transition directly after each
bubble update.

The CPU check separates the contact test ending at $84:9D07 from the
decision at $84:9D23. The player action and weapon suffix also run as
separate windows. No cartridge response was substituted. The initial
randomized launch, interrupts, background colors, rendering order and
a complete input route remain outside this result.

## Fourth bolt at the horizontal limit

The independent X1 USA 1.0 approach reserves three successive bolts
in $1428. Four rising bubbles use $1468 through $1528. The third bolt
is still live when the fourth takes $1568. The terminal dispatch of
the third precedes the fourth bolt's contact with X.

The fourth bolt reaches its third live rectangle at (3116,867).
The standing target at (3106,943) is exactly ten pixels to the left.
The usual half-open overlap omitted the four-point hit here, on the
opposite horizontal limit and at vertical offset +77. $84:9B03 checks
the prior visibility flag before $84:9C0E compares the integer centers.
The $86:C2E1 and $86:A552 rectangles include horizontal distances
through ten and vertical offsets from −13 through +77.

`test_x1_slimer_bolt_edges.py` varies visibility and both axes in 84
independent calls, stopping at contact before the player's response.
`X1SlimerLightningTests` checks the shared projectile addresses,
all four lifetimes and the damage request at the boundary. The target
records the request without advancing knockback. The control does
not establish the full input route or the final composition.
