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
  projectile before decrementing its lifetime. $04:FC95 checks the moved
  box against X or his vehicle before the blink and lifetime dispatch.
  `X3VictoroidCombatTests` exercises both directions on the first movement
  and the last movement before removal.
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

## Body and destruction

* $02:E13F compares integer X positions and faces right on equality.
  $07:D4A9 submits at a 32-pixel margin and queues silent release outside
  64 pixels. The camera-column spawn update only initializes the actor.
  $06:C129 has two centered rectangles at Y minus 9. Their radii are
  (19,25) for X and the vehicle and (19,30) for weapons. $06:E31F gives
  30 HP, 8 contact damage and receiver 02. The weapon pass comes first.
* $07:D4F1 selects a 64-count defeat on a lethal hit. $07:D504 freezes
  the pose and submits every second tick from 64 to 32, every fourth
  from 31 to 16 and every eighth from 15 to 1. $04:D6FB still runs at
  zero. Every 16 global ticks the helper rolls cue 23 or 26, then masks
  two independent draws with 23 hex and offsets each axis by minus 16.
* At zero $06:BC26 selects row 4, 7 or 8 and $04:D5E5 rolls once.
  Row 4 at $06:B493 gives nothing below 128, small HP below 216 and
  large HP otherwise. The next update releases the body. XSharp selects
  the override from the lethal attack. Changes to shared $1F2F during
  the countdown are not modeled.

`X3VictoroidCombatTests` checks facing, contact boundaries, visibility,
the frozen frame, clock, cues, item thresholds and release. Terrain,
special weapon modes, native damage flash and complete movie parity remain
open. This review used static ROM evidence without a new live capture.
