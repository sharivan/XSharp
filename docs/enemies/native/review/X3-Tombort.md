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

The engine counts live or spawning player weapons that block switching as an
adapter for `$0A0D`. Unrecognized placements default to the longest flight.
The two linked visual helpers, death debris and weapon-specific falling death
are pending. Host collision, body lifetime and death handling
remain in use. Static review provides no replay or rendering validation.
