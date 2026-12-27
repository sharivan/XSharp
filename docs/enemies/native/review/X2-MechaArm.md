# X2 Mecha Arm, event 05

## Held player

The grip previously left the incoming walking frame active. The claw posts
$96 to +$A3 after the player visit. On the next dispatch, $08:A726 selects
action $16 and script $6D. The stream at $2F:A528 displays $33 for eight
updates, then repeats $34. The claw owns displacement until release. The
normal release starts fall with zero velocity. Forced removal clears the
pending pose as well. `test_x2_held_actions.py` checks the original script
and `X2CapturePoseTests` exercises the player on both approach directions.

## Anchor, links and claw

Static review of the supplied USA revision `637079014421563283CDED6AEAA0604597B2E33C` and packet `x2/05-mecha-arm`.

- $07:8AAE..8C58 sets the drop point 80 pixels to the right for a zero placement byte and left otherwise. The anchor allocates five effect-04 links and an object-07 claw with its own variant cleared. The anchor sends six cumulative signed 8.8 steering commands, clamped to three angular steps per segment.
- $01:E728..E811 staggers the links by ordinal and updates each angle every third tick. $06:E755 and $06:C069 supply the signed link and tip offsets. The visible claw sits 12 pixels below its joint. $2F:A6E4 drives the open, closing and held poses; link frames start at assembly index 5.
- $07:8C59..8FA6 separates acquisition (absolute integer deltas below 48 on both axes) from the $06:C0E9 contact box and $08:D865 overlap. $07:8D69 requests sound $73 on a successful grip. The 50-tick hold suspends steering. $07:8DAA queues release within 24 pixels of the destination, then $07:8DE1 places the player eight pixels below the claw and releases with zero speed. The spawned claw uses the harmless release branch and the reflecting weapon response at $06:F456.
- The existing art provides all required assembly frames. The integration keeps the anchor and six poses in a single multi-animation sprite and starts with the links extended. The engine owns capture, player restoration, offscreen cleanup and ordinary destruction. No moving projectile appears in this path.

`X2MechaArmReviewTests.cs` exercises placement translation, the delayed search, adjacent range limits, grip animation and sound, both carry directions, recentering, input ownership and removal. The previous generic actor could only idle. These tests are proposed controller regressions, without a live trace. Native pool ordering, the initial assembly transient, object-13 alternative targets, hit-specific effects and the sequential link teardown remain unverified or unimplemented.
