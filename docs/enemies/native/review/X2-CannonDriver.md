# X2 Cannon Driver heavy projectile receivers

The existing controller already handles active placements 1 and 2. This review
covers their heavy projectile (01). The introductory placement stays idle.

## Evidence

The local X2 image matches the revision in [the source review](../cannon-driver-source.json).
At $02:D671 the projectile runs weapon reception before player contact. The
$08:D79A scan advances past ineligible and non-overlapping weapons, then jumps
at $08:D7C1 to $08:DA9B for the first overlap. A reflected normal shot returns
zero through $08:DB7D and the receiver exit. This permits the subsequent player
check, without another weapon scan. Continuing after a reflection let a second
weapon destroy the projectile in the same pass.

Lethal damage clears the remaining HP and sets the pending-hit flag. On the
following update $08:D79A removes that flag before $08:D752 checks HP. Zero HP
excludes player contact even though the explosion still sets the contact damage
field to 2 at $02:D700..D739. The existing adapter had allowed a shot destroyed by a
weapon to damage the player during its explosion. A terrain impact preserves
HP and can still make contact.

In [the existing actor capture](../captures/cannon-driver-actors.csv), slot 4888
has HP 128 at 19348 and 0 at 19349 as the explosion advances from step 0 to 1.
[Helper returns](../captures/cannon-driver-heavy-services.csv) show accepted
weapon damage followed by a zero player response on the next update. The
capture does not establish overlap with the player or two simultaneous shots.

## Regression scope

The X2CannonDriverHeavy cases in X2CannonDriverReviewTests.cs exercise reflected
and non-overlapping first shots, a subsequent pass, and the weapon and terrain
paths into the deferred blast. They supply prior visibility and terrain, call
the actor's receivers, and count player damage requests without playing a hurt
animation. They do not establish slot order relative to other engine systems,
whole-stage timing, introductory scene support or rendering parity.
