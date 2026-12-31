# P04 · Tornado Fang attachment in Catfish

The [Crablaster handoff](p04-x3-crablaster-handoff.md) left a separate
[weapon comparison](../native-x3-catfish-drill-return/README.md) open.
On the Release host at `8f55bab6b`, the timer after launch was 15 at
784 and 1820. The original held value was 16. The isolated runs also
differed in 67 horizontal coordinates from 788 and 12 vertical ones from
854. At 869 the host returned drill image 14 with three contacts while
the recording had image 15 with four. By 1126 the counts were 203 and
206. Replacing the old mismatch lists with direct comparisons exposed
both the early discrepancy and the previously recorded ones.

## CPU evidence

[The CPU control](../../../tools/parity/test_x3_drill_wall.py) replays
784–1225 and 1820–1910 against the US X3 capture. Its scheduler verifies
each resulting low-WRAM sample. The [charged routine](../native-code/x3/x3-tornado-fang.md)
reads the last requested player image at `$01:BED4`, remaps 45 and 46
for the drill, and looks up the socket before terrain pushout. In 243
of 484 visits to `$01:BF62`, using the end position would change the
lookup. On 853 and 854 the player X coordinates at that point are 1626
and 1629. Both end at 1625.

All 482 sustained observations refresh the timer at `$01:BEF5`.
On the first one of each run, +50 was 15 before the write. Releasing
Shot on admission in two independent variants leaves 15 and age zero.
The slot requests removal on that update and clears on the next one.

The image 14 test at `$01:BFC4` samples eight pixels toward the tip
and sixteen up from the gun. All 206 live material returns at
`$01:BFDC` are `$3B`. Twelve debris requests follow. Both facings and
the signed subtraction boundaries `$32/$33` and `$B2/$B3` are checked
separately. These observations cover solid terrain. The secondary
`$01:BFFE` branch with an occupied target remains outside this control.

## Release checks

* [Two windows](../../../tools/parity/test_x3_catfish_managed_fang_release.py)
  compare all 533 samples and test both early-release variants. The
  first held timer is 16. The contact samples at 869, 1046 and 1126
  now read 4, 148 and 206.
* The [continuous host control](../../../tools/parity/test_x3_catfish_managed_fang_full.py)
  advances 2,035 inputs from state zero and checks 1,152 ordinary and
  484 charged records with the original player and receiver assertions.
* The independent packaged replay matches the 32 selected player,
  camera and RNG metrics over 2,036 states. Actor diagnostics still
  report differences in the ordinary motion field, drill debris
  priority, one same-layer pair at 1508 and other actors. These tests
  do not compare rendered frames.
* The separate Frost Shield replay retains its first divergence at
  734. Up to 733 the 12,927 comparable order pairs and 7,914 actor
  checks in the diagnostic control remain equal.
