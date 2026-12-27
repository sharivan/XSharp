# X2 Raider Killer and Targeting Scanner

Stage 05 places Targeting Scanner at event 78 and Raider Killer at event
97. The original package selected neither controller in the X2 registry.
The two placement assertions in `X2RaiderKillerTests` failed at
`TryCreate` before either scene could start. The updated module admits
both through the same X2 camera scan and enemy pool as the adjacent
encounters. Linked actors have no independent camera placement.

## Ownership and timing

- The route in `x2-actor-3d.md` uses three gates, pursuit of a sampled
  point and increasing search radii after escape. On capture the scanner
  centers on X, brightens for 16 visits and holds for 60. Only the
  completed hold increments the stage byte at $1F59. The next 16 visits
  release X before the 18-visit departure delay. Each handoff requests
  the successor once. Failure to allocate it ends the chain.
- $03:C609 in `x2-pool-f59a-14.md` supplies the cardinal and diagonal
  pieces. Their 16 records at $1518 are independent of the 15 enemy
  records at $0D18. The last station can retire before the miniboss
  enters. The dispatcher keeps the count, resets it on a fresh scene
  and accepts 0 through 3 on an initial stage-matched import.
- $03:9EA3 in `x2-actor-33.md` saves the requested bounds, fixes the
  viewport at (5632, 1296) and waits for the camera to reach the room.
  The 30-visit delay precedes two materialization intervals of 40 and
  32 odd logic ticks. With no captures, the fight starts without a
  scanner. Each completed capture requests the $43 scanner transfer
  in `x2-actor-43.md`. A failed request has no acknowledgement to
  await. Introductory scans never count as player captures.
- $03:A15F chooses among cannon, jump, hovering split shot and linked
  wave using one random nibble and the capture count. The pose markers
  drive emission. $03:DF41 in `x2-pool-fa37-15.md` uses eight projectile
  records at $1318. The split requests each child separately. Hover
  pauses both jump axes. The linked shot charges, accelerates and tests
  its transformed distance from the room edge.
- The combat body starts at 32 HP with 4 contact damage. Its weapon
  receiver and contact box change with the action. Positive damage
  selects the secondary response row for 29 ticks. Defeat holds the
  camera for four 60-visit intervals, then opens the right boundary to
  $1B00. Abandoning the encounter restores the prior request. Neither
  path replaces a newer camera request.

## Presentation and evidence limits

The stage 05 set 02 object transfers, groups $3D and $74, and script
records at $2F:C4D9 and $2F:DA41 identify the body, projectiles and
scanner. `StageEffectResources.targets` verifies the supplied X2 source
and generates the three banks in the build output. The game reads the
embedded banks. The wave uses two 5 by 8 pages of two-bit background
tiles and live background colors 13 through 15. No new extracted artwork
or source image is committed.

The focused tests cover real package placements, camera admission,
capture, escape, partial allocation, count import and reset, attack
selection, shots, hit reactions, early exit, defeat, all object pivots
and pixels across five color rows, and both wave pages. The Sky Farmer
controls exercise the shared 32-direction aim table. These are
controller and resource checks. The introductory window and brightness
effects, sparks, debris, side collision correction, recycled-slot timing
and the complete live scene still require comparison. Windows replay is
needed for per-frame verification of X, the camera and all actors,
including those outside the draw window.
