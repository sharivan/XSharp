# X2 Bar Waying

The supplied X2 revision `637079014421563283CDED6AEAA0604597B2E33C` and the event 1B entry in `conversion-progress.json` identify the common body and its linked extension. This review uses the existing atlas. The animation selector is 2B from $06:A381, independent of the art recipe's sheet number.

* $04:94C4..9583 dispatches the patrol and watch placements, copies orientation, loads 21 HP and contact damage 2, then runs a one-update initial decision followed by 16-update intervals. The high bit reverses the support offset. Only the deployment branch creates the linked tip. Unsupported map variants remain idle.
* $04:9584..964C tests the strict 112-pixel watch distance, integrates a one-pixel horizontal step and probes both supports at plus and minus 18. $04:9892..98C4 uses signed body-minus-player X. The random helper preserves carry, affecting rows in $06:C5A7.
* $04:964D..96FD uses the opening selector in $2F:B709. Its final pose first appears after 52 advances. On the next update a free slot permits a tip at vertical offset 48. Rejected allocation keeps the body on the last pose. Contact transfers and the body gains six HP after the tip locks.
* $04:9740..9831 advances the tip 3.5 pixels per update, then waits for the first pose of the six-pose cycle after terrain contact. $06:C541 changes the body rectangle at 28 and 60 pixels of extension. The engine flips local hitboxes with the sprite.

`X2BarWayingReviewTests` checks placement, RNG boundaries, delayed movement, both support directions, windup, allocation retry and latch timing. `X2BarWayingReviewLinksOneTipThenRetiresItWithItsOwner` covers actor creation, movement and removal together.

The adapter uses solid tiles for support and wall tests. Fine terrain correction, special slopes, tip damage routing, the SPC context for command 70, native slot ordering, weapon tables and drops are unresolved. Owner removal also retires its linked actor. Native 60-update destruction effects and exact gameplay parity remain unverified.
