# X3 Tombort

Event 1F uses the X3 USA revision recorded by `x3/1f-tombort`
(`B226F7EC59283B05C1E276E2F433893F45027CAC`). Previously the actor held its
generic pose and could only produce a lob through the common fire helper.

- The body initializes at `$07:D83E`. The 96-update hover ends at `$07:DA41`
  with a facing reversal and one RNG decision. Flight begins on the next
  update. The placement table at `$06:C165` gives lengths 64, 48 and 32.
  The vertical branch at `$07:D9E2` complements the 8.8 velocity at halfway.
  This leaves a one-subpixel difference per return step.
- `$07:D9CB` checks the rise of the player shot count before integrating.
  `$07:DA1A` observes the last-pose flag before advancing the script.
  Assembly 47 at `$3F:98D0` uses selectors 1 and 9 for hover and travel,
  then 4 and 15 for opening and recovery. The three releases occur together.
- `$07:DAB8` requests projectile 0F from a muzzle 12 pixels behind and 12
  below the body. `$06:C16C` selects angles 21, 19, 17 facing left and 11,
  13, 15 facing right. `$05:CA55` doubles the vectors at `$06:E18E`.
  The ordinary branch at `$05:CAE7` tests terrain after movement.
  Selector 10 uses existing frame 15.

With original slots enabled, each request scans the same eight records at
`$02:D8DE`. Two free records admit the first two angles. Failure never defers
a shot to recovery. `$05:CA27` initializes without moving, `$05:CAE7` submits
the old position, and `$05:CADA` releases on the next pass after retirement.
`X3EnemyVolleySlotTests` checks zero through three available records, muzzle
fractions, motion, visibility and release.

`X3TombortReviewTests` checks placement, adjacent hover and reversal ticks,
position and stored velocity, script boundaries, both volley directions,
child frames, contact damage, movement, and rearming after a shot disappears.
The shared factory test provides the required player shot.

## Platform, shots and damage

- The camera event runs initialization before the first wait tick. The
  body needs two effect 1E records in the small effect pool. A failed
  second request also releases the first helper. The scripts referenced by
  `$06:C172` cycle through existing frames 20/21/22/23 and 1/2/3/18,
  two ticks each. The helpers preserve their own position fractions.
- `$07:D8E4` tests the draw window before `$04:BFAE` resolves solid
  contact with crush suppressed. The unmirrored center is (+2,+1)
  with radii (22,8). Only the rider receives the difference between
  integer positions at `$04:C07F`. The body does not apply ordinary
  contact damage. Its weapon scan follows the transfer.
- Projectile 0F uses the mirrored offset from `$06:D2B3`. It checks
  terrain after moving and calls `$04:CB31` only on clear flight.
  With original slots enabled a terrain hit requests a small explosion
  on the next dispatch. Leaving the draw window releases silently.
- Enemy 1F selects receiver 09 at `$06:E324`. The offset at
  `$06:E4B7` points from `$06:E4A5` to the 38 bytes at `$06:E725`.
  The damage extractor verifies that row. Nonlethal hits in columns
  0A and 13 detach the wings, emit up to four parts and reset velocity.
  Fall adds 64 subpixels per update. The body sets +2F, so its floor
  probe uses zero lookahead where ordinary shots use four pixels.
- Loose parts consume an angle draw only on successful allocation.
  Their five-bit launch delay wraps zero to 256 ticks. The subsequent
  drift lasts 96 ticks. The four shatter selectors at `$06:A71B` are FF,
  but each attempt still consumes an orientation draw. Defeat emits
  loose parts only if falling did not already shed them, then requests
  an explosion and a drop. Row 5 gives no item below 178, small ammo
  through 225 and large ammo above that. Weapon overrides use rows 7/8.

## Validation boundary

`X3TombortCombatTests` exercises wings, partial allocation, rider
transfer, contact order, debris, damage, delayed defeat and drop thresholds.
The engine counts live or spawning player weapons that block switching as an
adapter for `$0A0D`. Unrecognized placements use the longest flight.
The drop override tracks the attacker locally instead of emulating all
writes to shared `$1F2F`. Special terrain, simultaneous solid contacts,
pre-movement sprite submission and complete helper ordering need replay
validation. This review uses the existing sheet and static ROM evidence.
No whole-scene or pixel parity claim is made.
