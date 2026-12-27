# X2 Rideroid G

The local X2 USA source for packet `x2/2f-rabbit-ride-armor` matches revision
`637079014421563283CDED6AEAA0604597B2E33C` in the existing art manifest.
Static review used the supplied game data and the earlier projectile review.

* `$03:9790..9838` distinguishes a three-HP pilot, an armor-only placement and a
  pre-mounted 48-HP opponent. The latter starts 16 pixels higher. Boarding
  through `$03:9935..99C4` instead lifts the pilot eight pixels on landing.
* `$03:98DB..9934` starts the 60-update countdown for horizontal offsets
  from −96 through +95. Damage can start boarding sooner. A claimed armor
  switches the pilot to `$03:9BD6..9C3B`. Script 30 signals the shot for one
  update. Its final marker starts the 60-update pause. The previously
  reviewed projectile 21 keeps its independent art and movement.
* `$03:99C5..9BD5` and `$03:9C3C..9C9A` separate walking, jumping, falling,
  recovery and a 64-update dash. The walk tests distance after moving.
  `$03:9D5C` selects temporary fist boxes from `$06:CDA8`. The fist deals
  four damage and restores body contact damage to three. Hitboxes use
  `$06:CD94` and `$06:CD9E`. The death routine at `$03:9C9B` initializes
  one or thirty updates of delay before the final explosion.
* The assembly selector at `$06:A3A9` leads to table `$2F:D1E0`. The existing
  X2 cursor handles markers and duration changes for the reviewed selectors.
  All frames reference the supplied sheet.

## Scope and checks

The host supplies terrain contacts and player weapon allocation pulses.
The optional X2 objects module handles standalone armor. An unmounted pilot
checks its singleton slot before creating a Rabbit, re-reads the body position
at takeoff and consumes it on an unclaimed landing. An existing vehicle at
placement time starts the enemy already mounted. A player claim during the
wait or jump leaves the pilot on foot with the shared bullet. The authored
`ArmorOccupied` override remains available for isolated encounters.

`RabbitRideArmorIntegrationTests.cs` covers placement from either side, queued
slot ownership, the mounted fallback, live takeoff direction and transfer.
See [Rabbit controls](../../../parity/x2-rabbit-ride-armor.md) for the player
vehicle. Exact terrain corrections, enemy knockback, drops, debris and
death flashes remain open.

With original slots enabled, the X2 enemy module reserves one of fifteen
records at camera admission, including for a neutral marker. The initializer
releases the neutral record even when the singleton is busy. A failed
allocation leaves the placement unclaimed until a later camera crossing.
Directly authored vehicle coordinates do not request a marker, and an
object-only host can still place the vehicle without the enemy module.

The [slot probes](../../../../tools/parity/test_x2_bank03_rabbit_slots.py)
feed stage-eight event pointers through `$00:DD34` with controlled WRAM
occupancy. The ascending pass at `$00:D1C1` lets an earlier pilot see pending
later records. Only the last pilot can initialize if no matching live slot
remains. A neutral marker before the pilot can make it start mounted. One
after it suppresses the pending pilot. The [camera tests](../../../../XSharp.Tests/X2RabbitCameraSlotTests.cs)
also reverse the engine entity indices to check this ordering. These
controlled encounters establish no whole-scene movie result.

The [pilot lifecycle tests](../../../../XSharp.Tests/X2RabbitPilotLifecycleTests.cs)
load the stage-eight pilot at (592, 1871) against its supplied foreground.
The detecting visit arms the timer. Sixty more visits select Board and the
next visit starts the jump. The tests also cover a cancelled marker, a
replacement vehicle, READY admission and an exhausted enemy projectile pool.
The player vehicle is checked before the pilot. The pilot's active camera
window extends 64 pixels beyond each screen edge. The [vehicle retention
check](../../../parity/native-code/x2/x2-shared-038ab1.md) extends 128.
The [weapon eligibility check](../../../parity/native-code/x2/x2-service-00d834.md)
uses the narrower camera-relative window −32 through 287 horizontally
and −16 through 239 vertically. A pilot outside this window can still run
his timer and occupy an enemy slot without consuming the player's shot.
Retiring the pilot leaves his vehicle active. The opposite case keeps the
pilot's claim decision independent of the vehicle's active byte.

The singleton keeps its vertical fraction between uses. The type-three
marker and the shared projectile each retain both fractions in their own
records. A nonzero imported singleton header reserves its record for the
lifetime of the imported pool. Reconstructing the motion of an already
occupied vehicle from an arbitrary mid-stage state remains open.

The [contact and action tests](../../../../XSharp.Tests/X2RideroidGPilotTests.cs)
exercise the same 534 integer contact points as the [source probes](../../../../tools/parity/test_x2_bank03_rideroid.py).
They also cover the landing-visit claim and both random outcomes when a shot
and wall coincide. A target at least 24 pixels higher forces a forward jump
before the shot test. Otherwise a shot permits the direction draw even at a wall.
The [earlier comparison](../../../parity/native-rideroid-contact/README.md)
records its original measurements independently of these regressions.

Mounted nonlethal hits select row 5 for the next five receiver checks.
Column 4 deals eight damage and column 29 deals one during that interval.
Column 7 reflects in both rows. Other numeric columns in row 5 acknowledge
the weapon without refreshing the timer. Setting `XSHARP_TEST_ROM_X2` to
the pinned local image enables the independent check of all 38 columns
in both rows.

The [fist impact probes](../../../../tools/parity/test_x2_rabbit_impact.py)
run the player weapon and receiver routines independently of the gameplay
host. A surviving numeric response at `$08:DB23` inhibits the fist for the
remaining receivers on that visit, even when the damage value is zero.
Lethal contact at `$08:DB31` permits another receiver to test the same fist.
The next live update at `$01:A90A` clears the inhibit. Releasing the slot
retains phase two after no contact, six after depletion or eight after a
surviving hit. The [host tests](../../../../XSharp.Tests/X2RabbitPunchImpactTests.cs)
reverse entity creation order while keeping the pilot in the lower native
slot and check both exact exhaustion and excess damage.

`X2RideroidGReview` covers both ends of the approach interval, early boarding,
marker-based shots, pause wraparound, post-movement thresholds, fist timing,
jump resumption, ceiling and landing transitions, death delays and factory
allocation. The existing `RideroidEmitsTheSharedBullet` regression covers
both muzzle directions and child animation.
