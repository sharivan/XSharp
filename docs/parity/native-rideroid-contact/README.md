# Rideroid G boarding and the edge of a punch

This check pairs X2 USA CPU visits with `RideroidGMotion` and the standing-player box test called by `RideroidG`. Coordinates are integer pixels. Motion deltas use signed units of 1/256 pixel. The CSV files put the native values before the managed values.

## Armor claimed on the landing visit

At [the boarding branch](../native-code/x2/x2-actor-rideroid-g.md) compare the first landing at visit 94 for the player 32 pixels to the left and 96 for the player 32 to the right. With free armor both CPU paths select `$04` and subtract eight pixels. If X claims it on that visit, the pilot selects `$14` and keeps the last arc step. The landing poll calls `$00:D919`. Compare requested movement before the following terrain pass snaps integer Y. This is separate from the player's occupancy bit.

Of four [landing comparisons](landing.csv), 2 differ in visit, action, boarding decision or requested delta.

## Fist edges

The [fist helper](../native-code/x2/x2-shared-039d5c.md) tests both sides with centers 6, 35 or 37 pixels from the pilot. Relative to the pilot the player's origin must be within 21 of Y=5 and within 15, 15 or 19 of the horizontal center, including equality. The player begins with 16 HP and a hit leaves `$8C`. The C# fixture builds the same rectangles as the actor and asks `Box.IsOverlaping` with `Consts.HITBOX`. It measures contact eligibility before damage processing.

Across [534 locations](contact.csv) there are 478 native contacts and 430 positive box tests. 48 outcomes differ. Compare the two endpoints of each axis and the four corner contacts per facing and reach.

## Three motion visits

From (100,100) position X at (178,76) or (178,77). For each of two initial RNG words `$013E` and `$023B`, supply the wall bit and a new shot independently on visit two. A height difference of 24 forces the jump. At 23 a simultaneous shot and wall permit the extra random draw on the CPU while the wall alone forces forward motion. The measured C# Walk path sets forcedJump from height or wall without consulting shot. Compare action, both movement components and random call count, including the visits before the jump.

The [48 motion records](motion.csv) contain 2 differences. Random call counts differ on 2 visits, horizontal movement on 1. Check the two visit-three rows with wall and shot, Y=77. The CPU draws again. Seed 318 yields an even second word and a step of −376. Seed 571 gives an odd word and +376. A matching position can hide a different RNG state.

The test supplies the returned random words and terrain bits. Live collision scheduling, nonstanding boxes, image assembly and rendering remain outside this comparison.

## Reproduction

With the pinned X2 USA image configured, run `python -B tools/parity/native_rideroid_contact.py`. Add `--compare-managed` to run a fresh .NET fixture. Add `--write` to that command to replace the recorded comparison after review.
