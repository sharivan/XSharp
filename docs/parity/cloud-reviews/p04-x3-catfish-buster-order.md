# P04 · Catfish opening after the Tornado Fang order correction

**Open at `6bee67060`.** The [CPU controls](../../../tools/parity/test_x3_catfish_buster_order.py)
and trace diagnostic isolate the next inversion. This change leaves
the engine untouched.

## Repeat the measurement

Use the US X3 ROM and the existing private capture, movie and package
paths. Set `XSHARP_TRACE_MOVIE` to the absolute path of
`Catfish Stage (begin).bk2`, set `XSHARP_TRACE_OUTPUT` to a new absolute
private `.jsonl.gz` path and run the Release test
`PackagedMovieTraceTests.RecordUnassistedLogicFromInitialState`.
The export uses the original allocator. Supply no timing assistance.
In `tools/parity` with `XSHARP_TEST_ROM_X3`, `XSHARP_TEST_MOVIES` and
`XSHARP_TEST_X3_CAPTURES` set, run

```sh
export XSHARP_TEST_X3_CATFISH_BEGIN_TRACE="$XSHARP_TRACE_OUTPUT"
python -B -m unittest test_x3_catfish_buster_order test_x3_zero_buster
python -B test_x3_catfish_buster_order.py --trace
```

Six CPU tests passed. The separate diagnostic checks the full movie
identity against 1,355 recorded states. The original CPU replays
247–537 from the previous low-WRAM state and captures 2,031 entries
before OBJ packing. No list contains a duplicate. The 10,701 mapped
same-plane pairs split into 10,159 matches and 542 inversions.

* At 319, queue zero contains the half charge `$10D8` (ID 1) followed
  by the dash shot `$1118` (ID 6). The package puts the latter in
  front. Looking at end-of-task counters alone loses this tie.
* At 335, dash dust `$1878` follows both shots in that queue. Spark
  `$1898` is in queue two. Its inversion with the half charge is the
  first visible to the end-of-task comparison.
* At 350–356 the same spark slot carries effect `$09/01`, sheet `$17`,
  selector `$FF`, ahead of queue zero. Its visible cells last 4/2/1
  visits. The comparator still lacks `X3WeaponImpact`. Check `Impact`
  cell indices and the removal marker at 357 separately.

## Next tests

Exercise `NativeX3Buster` with both allocators and reuse of the lower
shot slot. Select the X3 profile before loading the package. Check the
two imported profiles and retain B447. The request path `$04:A407`
clears the queue even for a released second stock. During the active
arm action `$04:9CAD` sets selector four for both X and Zero. In
`PlayerArmBuster.cs` the recorded follow-up flag currently applies only
to Zero. Preserve the serialized name. Rerun the live diagnostic after
adjusting queue selection and submission order. Check the impact as
a separate extension of the measured set.

Player position first differs at 538. The X3 CPU
[interruption](p04-catfish-interrupts.md) resumes at `$03:8F9C`.
The independent engine advances an extra dispatch there. Use 833 as
a negative control when connecting the timing model. The ordering
measurement stops before the interrupted visit.
