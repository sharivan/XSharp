# X1 forest enemy placement regressions

The headless [integration tests](../../XSharp.Tests/X1ChameleonEnemyTests.cs) load the foreground from the shipped X1/02 package. Each case admits one of the original entities from the camera column immediately after testing the adjacent column. Both the ordinary Sandbox allocator and the original slot pool are covered. The art sequences run in memory. Enemy-to-player attacks from other placements do not participate.

## Axe Max

[The owner](native-code/x1/x1-actor-0b.md) checks the live upper child at `$81:D136..D13F`. [The projectile records](native-code/x1/x1-pool-f793-08.md) receive independent integer coordinates at `$81:D201..D219`. The owner stays at the event anchor. The first placement alone had its base exactly touching the solid floor.

| Event index | Original anchor | Base bottom | Next solid row | Result before the fix |
| --- | --- | --- | --- | --- |
| 5 | 440,666 | 672 | 672 | Base moved to Y=665, upper log never ready |
| 6 | 696,585 | 591 | 592 | First throw completed |
| 9 | 944,663 | 669 | 672 | First throw completed |

The first case failed in both slot modes. The camera admitted the actor, its animation advanced and its three projectile records were available. Once the logs had received Y=650 and 634, the stationary floor adjustment in `Sprite` moved the root and its parented children by one pixel. The independent logs kept their positions. The host readiness test then compared them with 649 and 633 indefinitely. The fix keeps the camera-placed root at its anchor during the stationary floor adjustment. The log, hurtbox, pool, timing and readiness rules stay in effect.

The regression checks all three projectile claims, both hurtboxes, the animation clock and the first throw at update 30 followed by release at update 66, relative to admission. The delayed projectile initialization introduced in `ce976fc0` makes it important to distinguish reservation from admission. The reproduction isolates the current cause and does not date the first affected revision.

## Crag Man

[Enemy $34](native-code/x1/x1-actor-crag-man.md) waits at an integer horizontal distance of 80. A distance of 79 arms the drop. The next dispatch adds 64 subpixels of downward speed before checking terrain at `$83:D90E..D91A`. The original combat and terrain records at `$86:D024` and `$86:D02E` agree on a 15-by-16 combat half-extent and a 14-by-16 terrain half-extent. Both are centered. The terrain inset is zero. These values were checked against X1 USA revision zero, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`.

| Event index | Original anchor | First air row | Floor row | Initial test result |
| --- | --- | --- | --- | --- |
| 25 | 1775,592 | 608 | 704 | Stayed at 592 |
| 26 | 2012,600 | 608 | 736 | Dropped |
| 28 | 2255,560 | 576 | 704 | Stayed at 560 |
| 29 | 2534,567 | 576 | 704 | Dropped |
| 30 | 2831,560 | 576 | 688 | Stayed at 560 |

The trigger and animation ran. The generic frame-derived lower probe still touched the ceiling at three placements. The existing X1 terrain service samples the floor at +16 on the first falling step. This reaches air at all five markers. The first flat contact corrects integer Y to the floor row minus 17 and preserves its fraction. A host-only overlap bypass still landed two pixels too low, which the strengthened test rejected. The regression also requires a single landing command $20, the upward rebound and the second landing. The post-contact support probe uses the grounded allowance from the native terrain service.

## Coverage

Run the managed suite with audio muted and a filter containing `X1Forest|AxeMax|CragMan`. The original placement checks failed in five of eleven cases before the fixes. The final placement suite has sixteen cases. Existing reload, aiming, projectile breakup and formation tests remain separate. Live Windows playback is still needed for simultaneous actor pressure, rendered frames, debris timing, unfolding poses, camera motion and full scene parity.
