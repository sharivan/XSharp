# P02. Frost Shield slot reuse and attachment

The [firing and movement clocks](p02-x3-frost-presentation.md) leave
four measurable differences in the weapon pool. All 5,163 occupied
records have a matching owner and selector. The first discrepancies
are a stale timer at 1426, a final draw at 1928, speed at 2760 and an
attachment point at 3024.

## Vacant records

The stored arm shot assigns a history page at $01:C2D0. Its three
orbiters leave $BA00, $B900 and $B800 at +$39 in allocation order.
Slot release preserves the high byte. An ordinary ice shot in the same
record reads that byte at +$3A until its own flight controller writes
the timer. The first comparison at 1426 previously read 2 instead of
186. The regression exercises all three pages and the separate core.

A carried shield initializes its muzzle position without replacing
the two speed words left by the previous owner. The wet selector and
the detached child each write their own speeds. In the source probe,
seeding both words before a fall with the muzzle one pixel above the
surface keeps both words. At the surface the eleventh weapon visit
clears both. The managed control also varies the prior speed and
checks that attachment remains stationary in either case.

## Presentation

The muzzle lookup at $01:BD43 sees the outgoing image on a movement
request. A pending landing, walk or jump can already name the next
action. The shot uses the image still submitted by the player, while
contact and dash transitions retain their separate socket rules.
Breaking ordinary ice skips the draw immediately. Its slot stays live
until the following dispatch.

## Verification

Run `test_x3_arm_frost_residue` and `test_x3_frost_water` with the
US source. In Release, run `X3ArmOrbResidue`, `X3FrostShieldTests`,
`X3ChargedFrostShieldTests` and `X3StageTaskAdmissionTests`. Use
the unassisted trace procedure in the [task admission note](p02-x3-carried-task-admission.md)
to check the full weapon pool. Actor order, projectile ownership
and restored effects are independent checks. No movie is certified.
