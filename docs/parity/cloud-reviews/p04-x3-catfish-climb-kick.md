# X3 climb, Buster transfer and spark reflection

The [retained slot tests](p04-x3-catfish-climb-actor-slots.md)
stopped before the first wall kick with a full Buster. The next
admission test failed with no work for task 236. After accounting
for the shot, the spark at $1318 still had (-170,0) on the floor
where the recording kept (-170,-170) in engine coordinates.

## Full Buster

* $01:905F ticks group $9E. On an expired pose $01:8FF4 prepares
  the new transfer before the window test. The two packets have
  five and five tiles in poses 2 and 4, six and five in pose 3.
  The following post pays for them. $01:900E can suppress the
  contact after scheduling the transfer.
* $01:9105 searches the short pool before the particle pass.
  Each occupied record costs 174 master cycles. $01:87B8 reads
  its emitter three times and advances the RNG. $01:8821 keeps
  advancing the particles after their parent leaves the window.
  Clearing the trail count at $0A82 adds 370 cycles once the slot
  has retired. The active shot takes precedence while present.
* $04:B666 installs the compact rectangle $B418. Replacing it
  with $B404 in the capture survives the arm interruption, the
  slide and the wall kick. The next ordinary reset at $04:B653
  restores $B404. Collisions use the retained rectangle.
* The CX4 tests cover eleven more poses across 352 vertical
  positions, both directions and both vertical orientations.
  An animation loop for the capsule fragments also crosses a
  page and costs an additional twelve master cycles.

## Floor collision

$04:F606 sets both speed words independently to signed 170.
A zero input becomes positive. $04:F308 integrates X alone and
$04:F393 integrates Y alone. $C126 consults the vertical word
even when the integer height is unchanged. The terrain probe
now accepts this sign independently of the displacement.

$04:F50E probes again one pixel lower after correcting the
height. $04:F44E splits the spark and $04:F4B3 submits the copy
before debiting the parent. The later slot $1398 runs $04:F254
in the same sweep. It starts with 28 ticks as the parent reaches
27. The two following movement passes use opposite axes.
$04:F31B still debits the timer on retirement.

## Playback checks

The table gives the completed task, its CPU front in master
cycles, CX4 cost, list length, bytes transferred and following
held display. The two intervening tasks 240 and 243 advance,
with fronts of 226,658 and 219,380.

| Task | CPU | CX4 | Records | Bytes | Held |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 236 | 283572 | 9583 | 18 | 0 | 237 |
| 238 | 280090 | 8029 | 16 | 352 | 239 |
| 241 | 289470 | 7980 | 16 | 320 | 242 |
| 244 | 293038 | 6839 | 15 | 320 | 245 |
| 248 | 266260 | 7868 | 16 | 1088 | 249 |

The unassisted test checks 22 CPU fronts and the exact eight
holds including 155, 161 and 192. Across displays 1–249, the
241 live lists contain 2,077 records and 6,482 comparable pairs.
All agree. All 4,174 actor selections and 498 pending bits agree.

The full 1,364-state run agrees on position, health, RNG, charge
and task counters. A speed and sixteen camera samples differ
starting at 1,313. The first pose timer difference is at 921
and the first image difference at 1,000. The saved lists have
8,075 equal pairs, 36 inversions starting at 295 and 2,964
unavailable. Of 15,451 occupied records, 1,234 are still
unlinked. Neither these results nor the prefix checks establish
complete playback or pixel parity.

The focused C# run passed 45/45 and the wider controls passed
797/797. Both Python CPU suites passed 9/9. Separate unassisted
runs preserved the opening (1,355 camera and task states, 1,115
movement samples), neons (702 states) and Frost Shield (5,516
states). Saved order totals on all three agree with the prior
local build, including the earlier Earth Commander order issue
on the Frost baseline.
