# X3 arm shots with consecutive one-tick requests

The two airborne shots in [the neon route](p04-x3-upward-dash-sparks.md)
left four differences in the pending bit on the arms and legs.
At the instant of emission the animation moves between adjacent
one-tick cells with identical images. Comparing the image and
countdown alone loses the transition.

## Instruction checks

| Route | Display | Previous entry | Next entry | Image |
|---|---|---|---|---|
| Catfish neons | 388 | CD92 | CD95 | 93 |
| Catfish neons | 537 | CDBD | CDC0 | 97 |
| Catfish climb | 107 | CD92 | CD95 | 93 |
| Catfish climb | 214, 834 | CDBD | CDC0 | 97 |
| Frost Shield | 1127 | CDE5 | CDE8 | 84 |

In all six cases, the arm driver reaches `$04:B9AD` and posts
the image again. The transfer gate at `$04:8090` finds the same
cached image. The request stays pending on the player. Both
visits to `$01:836B` copy it to the followers at `$0AE8` and
`$0B28`.

* Changing only the old countdown from one to two suppresses
  the request. The old entry remains current with one tick.
* Changing only the cached image at `$0A7C` runs `$04:BCA2`.
  The script advances just as it did before. The transferred
  request is clear on the player and both followers.

The native arm control now reports admission to a script cell
when the remaining duration equals that entry's full duration.
Only the active X3 control can request this rebind. The original
follower transfer checks still apply. There is no new saved timer.

## Checks and limits

* All six grounded and airborne selector paths have a managed
  emission test. The following cell and its ordinary countdown
  serve as controls, along with cancellation and the X2 arm.
  The combined managed run passed 452/452 cases.
* `test_x3_arm_repeat_pose` passed the instruction test and failed
  all three unassisted checks before the change. All four passed
  afterwards. Set `XSHARP_TEST_X3_CATFISH_NEONS_TRACE`,
  `XSHARP_TEST_X3_CATFISH_CLIMB_TRACE` and
  `XSHARP_TEST_X3_FROST_TRACE` for the three private traces.
* Neons has 1,404 equal follower requests across 702 states.
  All 8,236 occupied actor records link. Across the reported
  fields there are 44,492 equal comparisons, zero differences
  and 3,244 unavailable. The end lists retain 2,645 equal pairs
  and 460 unavailable pairs.
* The climb agrees at the first emission. It still misses the
  hold at 155. The next follower difference is at 163, after the
  movement divergence. The two later emissions have CPU checks
  only on this build.
* Frost Shield gains the two requests at 1127, for 11,028 equal
  requests. Four differences remain starting at 3215 during
  the subsequent locomotion and recovery transitions.

These checks cover request timing. Pixel output and the unresolved
fields remain outside the comparison. No movie is certified here.
