# X3 upward dash and its two short effects

Follow-up to [the horizontal dash](p04-x3-horizontal-air-spark.md).
The X3 upward controller tests the incoming bit-six marker at
`$04:8C6B` on both visits of the two-tick entry. Each visit starts
a separate `$0B/03` request. Clearing the marker for just the second
visit prevents only the second allocation. The first actor still
appears in list 2. A stop before the marker prevents either request.

Each spark latches facing at allocation. It keeps the pool fractions
and samples the final player integers once, so the two anchors can
be one pixel apart. The vertical branch at `$01:F5EE` returns from
installing sheet `$39`, selector zero, and immediately reaches the
action check at `$01:F613`. On action `$68` it advances the script
and submits on that same pass. The ten visible samples are the first
cell with one tick left, four full two-tick cells, then the marker
at `$3F:DDB3`. A different action or an existing marker removes the
owner before a new draw request.

| CPU route | First visits of the two effects | Slots |
|---|---|---|
| Catfish neons | 365, 366 | 1858, 1878 |
| Catfish neons | 423, 424 | 1918, 1938 |
| Catfish neons | 521, 522 | 1858, 1878 |
| Catfish neons | 579, 580 | 1858, 1878 |
| Catfish climb | 819, 820 | 1858, 1878 |
| Catfish climb | 877, 878 | 1858, 1878 |

## Regression coverage

* Three new C# cases found no effect before the change. The two
  stage and action controls passed. An independent component walk
  found four components on the first vertical pose, where the
  prior projection found none. The six poses add 8,448 exact
  comparisons across both axes and 352 vertical origins. The last
  pose extends to +51 or −59, outside the horizontal margin.
* `test_x3_upward_dash_spark` checks both markers, both pilots'
  shared allocation service through the adjacent
  `test_x3_movement_sparks` suite, all 120 CPU samples, and the
  unassisted trace in `XSHARP_TEST_X3_CATFISH_NEONS_TRACE`. The
  first comparison found none of the 80 neon records. All 80
  now match position, sheet, subtype, script, image, remaining
  time, draw request and object priority.
* The new actors add exactly 60 orbiter pairs. Two ten-visit
  effects overlap all three visible satellites. The previous
  339 pairs and all 60 new pairs agree. The 701 active passes
  have 3,104 equal pairs and no unresolved pairs or duplicates.
  The loaded state has one further equal pair. End-of-display
  lists have 2,645 equal, zero inverted and 460 unavailable.
* All 8,236 occupied actor records are linked across 702 states.
  Four pending-request differences remain on the two armor
  followers during the two arm shots. Climbing still loses the
  hold at 155. Its managed trajectory therefore cannot validate
  the later vertical effects.
* Managed checks passed 452/452 across movement, admission,
  Frost Shield, Tornado Fang and the arm controls. Python passed
  4/4 vertical, 11/11 adjacent movement and 5/5 orbiter checks.

The managed projection covers the short actor, physical slot,
script, submission and component work. The existing atlas has
no dedicated vertical spark artwork. Pixel rendering remains
open. This is a partial regression, without movie certification.
