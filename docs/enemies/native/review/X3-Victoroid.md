# Victoroid (X3, event 1E)

The supplied USA revision B226F7EC59283B05C1E276E2F433893F45027CAC and
the existing Victoroid sheet are the sources for this controller.

* $07:D41D..D4E9 starts the idle wait at 48 and faces the player before
  each action. $07:D576..D613 changes arms after a complete windup, hold,
  recoil and recovery. The normal actor waits 64 updates between attacks
  and the Customer waits 16. Only the single-update release marker creates
  a horizontal bullet. Script selection precedes the animation clock.
* $07:D6DC..D722 gives the grenade sequence to the Customer after a completed
  volley. The normal actor can interrupt the wait while a charged projectile
  is active. $07:D668..D6DB initializes an upward speed of 6.25 and gravity
  of 0.25. The charged ownership predicate mirrors PlayerArmBuster.cs.
* $07:D784..D7D9 reads the horizontal muzzles at $06:C143 and issues command
  2E after allocation. $04:FB81..FBE3 sets the velocity to 3 or 4 pixels per
  update and the lifetime to 96 or 80. $04:FC91 and $04:FD2F advance the
  projectile before decrementing its lifetime.
* Assembly 28 script table $3F:9336 controls the existing body poses.
  Customer selectors 15 through 23 (decimal) share the normal duration and
  event pattern. Script $19 alternates bullet frames 27 and 28 every two
  updates. The older projectile review established that the small grenade
  image existed, but the normal actor never selects the grenade action.

With original slots enabled, $07:D784 requests one record for each release
and omits the sound on failure. $04:FC22 bypasses the early submission and
lifetime checks for horizontal shots. $04:FD2F decrements after moving and
omits the zero pose. Counts 48 and above submit every update and 32 through
47 submit on even values. The bytes C5 10 compare against direct page +10.
$00:B26C sets bit $20 in the loaded attributes, so counts below 32 submit
every eighth update for the ordinary and mirrored poses. The next mode 4 pass
returns the record. `X3CarrierVictoroidSlotTests` checks both lifetimes and
the Customer blink sequence in both directions.

The focused integration cases check both facings, the first release boundary,
recovery, muzzle changes, bullet poses, velocity, lifetime and charged versus
normal shot gating. The Customer tests cover the additional sequence.
Shared engine adapters still handle terrain, death and weapon
damage. Native damage flash cadence, death
effects and full-scene timing have not been verified. No live capture or
runtime parity is claimed.
