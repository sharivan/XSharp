# P04 · Catfish shaft actors

**All 8,056 occupied records have a unique match on displays 247–877.**
The [previous admission run](p04-x3-catfish-live-admission.md) first
lost a small explosion at 835. The first mismatched actor field was
already visible at 271, and the first inverted submission pair at 756.

## Mechanics and controls

* At 269 the arrival ends on image zero with a duration of `$FF`.
  Standing is requested at 270. At 271 the idle script loads the same
  image for 80 ticks. `$04:B9AD` sets its pending bit and `$04:8090`
  finds it in the transfer cache. `$01:8387` copies that bit into both
  equipment records. The new idle selection leaves it set through 275. The marker must have duration `$FF`.
  An ordinary idle frame with 80 ticks remaining does not rebind.
* The deployed life pickups choose list zero at `$01:D6D0`. The first
  placed pickup in `$1518` therefore precedes the debris in `$1858`.
  Head Gunner missiles choose four at `$04:F641`. Their rising exhaust
  chooses two at `$04:F795` and enters the late effect pass on creation.
  Each list uses the actor's physical slot within its dispatch group.
* A missile hitting terrain hides before the next dispatch retires it.
  `$04:F75B` then requests a small explosion. `$01:F336` assigns zero
  to the new effect. In the opening the effect occupies `$18F8` from
  835 through 856. A full effect pool still permits the single command
  request. A reused slot keeps its two subpixel fractions.
* The [CPU tests](../../../tools/parity/test_x3_catfish_shaft_actors.py)
  write selector eight into each destination before allocation. Each of the
  six allocations overwrites that value with its observed selector.

## Reproduction

Repeat the unassisted [opening export](p04-x3-catfish-buster-order.md).
Keep the movie and trace private. Set `XSHARP_TEST_X3_CATFISH_BEGIN_TRACE`
to the new trace. In `tools/parity`, run

```sh
python -B -m unittest test_x3_catfish_shaft_actors test_x3_catfish_buster_order test_x3_zero_buster
python -B test_x3_catfish_shaft_actors.py --trace
```

The [actor tests](../../../XSharp.Tests/X3CatfishShaftActorTests.cs) and
[opening test](../../../XSharp.Tests/X3CatfishStageTaskTests.cs) initially
gave five failures and one passing control. The earlier private export
also failed the actor count. Both CPU controls passed independently.
The Release checks now pass all 244 C# cases and all 12 Python tests,
including Buster, Zero, Tornado Fang and the earlier admission checks.

| Active CPU lists, 247–877 | Equal | Inverted | Unavailable |
| --- | ---: | ---: | ---: |
| Before | 18,000 | 559 | 0 |
| After | 18,726 | 0 | 0 |

There were 4,058 list entries on 630 tasks. Display 538 continued a
pending pack. All 1,262 follower pending bits agree and no comparable
actor field differs over this window. Some marker, priority and pending
drill fields remain unavailable.

## Remaining differences

The complete 1,355-state opening still diverges at 878. The game
advances during the native hold. The first Head Gunner attack timer
is 45 instead of 46 and the missile at `$1358` shows image 20 instead
of 19. The end-of-display comparison has 19,458 equal, zero inverted
and 5,352 unavailable pairs. Among 14,076 occupied records there are
13,440 unique matches, 538 unlinked and 98 selector mismatches. Another
534 claims point at empty records. Later mismatches include effects
emitted on different updates. Both Catfish runs remain open.


The 1,364-state climb retains its first motion difference at 155 and
the same 9,509 unique matches. During the divergent suffix, 25 previously
unlinked records now have a different effect selector. Claims on empty
slots rise from 3,276 to 3,339. The first end-of-display inversion in
the climb remains at 107.

On the first Frost clock, all 5,516 states retain the previous position,
velocity, health, camera, RNG and counter comparisons. The first position
difference is still 2,905. The adjacent run retains its 59,873 matches
and 61,597 equal end-of-display pairs.
