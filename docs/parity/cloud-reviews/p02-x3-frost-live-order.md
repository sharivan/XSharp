# P02. Frost Shield submissions before the packer

The end-of-display comparison can lose a list after the packer
clears its count. Using the remaining pointer bytes would include
obsolete entries. The supplementary test instead checks the six
counted lists at $03:8DAE from the independent CPU task projection.
It reads no actor cost estimates. This is an offline check with no
input to the scheduler.

## Reproduce

Use the US X3 source and the complete unassisted managed trace from
the recording's initial state. Set `XSHARP_TEST_ROM_X3`,
`XSHARP_TEST_MOVIES`, `XSHARP_TEST_X3_CAPTURES`,
`XSHARP_TEST_X3_FROST_TRACE` and `XSHARP_TEST_X3_CLOCK`. Under
the clock directory, `Frost Shield` contains the continuous,
continuation and terminal JSONL exports. Run from the repository root.

```sh
python -B tools/parity/test_x3_frost_live_order.py
python -B tools/parity/test_x3_frost_live_order.py --trace
```

The second command prints diagnostics including the first disagreement
even on a failing run. The comparator checks the recording and scene
digests, sample count and managed input timeline. A separate SHA-256
covers each 16-bit little-endian task number followed by each count byte
and exactly that many 16-bit pointers in list order. A conflict with an
active list, selector or task counter stops the comparison. A retained
display can reuse the previous task only where counters, live owners
and selectors persist. A retired object at $1418 on display 3137
remains in the prefix digest and supplies no live relation.

## Coverage

5,482 completed passes contribute 28,907 pointers. The 21 retained
displays add no pack. The first 13 samples precede the gameplay lists.
The end-of-display metric stays at 88,227 equal pairs and 35,202
unavailable. The supplementary comparison checks 34,194 additional
relations on fresh tasks and 998 on retained displays. It exposed
sixteen [detached trail inversions](p02-x3-frost-trail-order.md),
starting at 5025. After that fix the single-occurrence result is
123,419 equal, zero different and ten unavailable.

The charged parent at $10D8 is submitted twice on initialization.
$01:BB21 and $01:BBDB both run. $03:8F70 consumes both entries on
2760, 3508, 3819, 4573 and 5294. Ten pairs involving dash dust have
no unique parent occurrence. A separate check compares every possible
occurrence against the peer only when the intervals do not overlap.
All ten satisfy that weaker relation. This does not establish managed
submission multiplicity, per-piece OAM order, pixel or audio parity.
