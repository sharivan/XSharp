# P04 · X3 opening wall kicks

**The seven missed posts in the opening agree.** The complete recording
has 1,355 matching camera, RNG, task and logic observations and 1,115
matching joint movement observations. The first 240 displays have no
comparable player. This covers the opening's timing and movement.
The startup, actor and presentation gaps below keep it open.

## Work performed before each post

The [first hold](p04-x3-catfish-live-admission.md) exercised a diagonal
scroll. Later, a wall jump carries X away from a vertical surface while
Right stays held. Through the impulse countdown, `$04:8837` retains the
negative horizontal velocity. After the last impulse the normal jump
steering resumes. The camera crosses one vertical boundary on each
affected task.

* A placed large life pickup keeps its clock on support. Its atlas steps
  advance every visit while the script visits each cell twice. At the
  loop marker the relative word incurs the additional `$04:B95F` work.
* A reinforced Head Gunner missile moves and probes terrain with the
  incoming velocity. `$04:D308` starts steering on its tenth move. The
  existing integer direction selector supplies the signs, axis swap and
  loop count. The vertical axis and sign reversals take distinct paths.
* Every fifth move searches for exhaust in the small effect pool. The
  successful claim precedes the late walk. The new puff rises immediately
  using its inherited fractions. At the bottom of the shaft the lower
  gun remains resident after its drawing window closes. This removes
  one player comparison and one submitted record.
* The CPU pass uses the same page and command synchronization as the
  [carried shield](p02-x3-carried-task-admission.md). No recorded vectors,
  target totals or display indices feed the scheduler.

| Completed display | CPU master cycles before events | Records | Minimum device cycles | Next post |
| ---: | ---: | ---: | ---: | --- |
| 537 | 277,240 | 12 | 8,977 | hold |
| 832 | 261,124 | 13 | 9,245 | advance |
| 877 | 278,772 | 11 | 8,277 | hold |
| 880 | 275,596 | 11 | 8,277 | hold |
| 883 | 280,356 | 12 | 8,412 | hold |
| 886 | 279,026 | 12 | 8,247 | hold |
| 890 | 287,692 | 13 | 8,911 | hold |
| 894 | 278,396 | 13 | 7,658 | hold |

The earlier opening run produced only the first hold. Its next mismatch
in motion and both counters was 878. Unassisted playback now preserves
each tested post, including the 833 advance. The CPU projection matches
the eight measured fronts. The device column gives the conservative work
for the supported component extents.

## Reproduction

Repeat the [private opening export](p04-x3-catfish-shaft-actors.md).
Set `XSHARP_TEST_X3_CATFISH_BEGIN_TRACE` to the new trace. Run the
[stage](../../../XSharp.Tests/X3CatfishStageTaskTests.cs) and
[steering](../../../XSharp.Tests/X3GunnerFlightClockTests.cs) tests in
Release with the adjacent Frost Shield controls. In `tools/parity`, run

```sh
python -B -m unittest test_x3_catfish_actor_work test_x3_catfish_shaft_actors test_x3_catfish_buster_order test_x3_zero_buster
```

After arrival, the independent CPU supplies 6,231 list entries across
1,101 active tasks. It resolves all 27,288 same-plane pairs, with no
inversions and no duplicated address. All 13,470 occupied records on
247–1,354 have unique matches. All 2,216 follower pending bits agree.
The end-of-display comparison alone has 21,702 matching and 5,903
unavailable pairs.

## Outstanding observations

Before display 247 there are 164 unlinked records and 66 claims on empty
slots. The earlier player fields remain unavailable. At 1,015 the first
drill fragment has Y 2,144 instead of 2,141. Six debris allocations
account for 90 position differences. The climb remains a separate run.
