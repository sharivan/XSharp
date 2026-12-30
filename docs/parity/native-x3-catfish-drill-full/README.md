# P04 • One continuous player and weapon run through Tornado Fang

The [managed control](../../../tools/parity/test_x3_catfish_managed_fang_full.py)
starts with an idle buster at sample 0. It advances X and the weapon pool
through all **2,035** inputs without replacing their state at a change of
weapon, an enemy encounter or a camera turn. The first remaining difference
in these fields is the firing timer at 784. XSharp reports 15 and the CPU
reports 16. The same difference recurs at 1820.

On the return trip, a charged drill first hits the reappearing Crablaster
at **1851**. Moving the drill before the body advances the hit to 1850.
The existing late pass in XSharp `999a448e` gives the correct result.

## What remained in agreement across the previous test windows

* X's displacement and two velocities agree in 16.16 units at every step.
  The eight charge and storage fields, health, Tornado Fang energy and
  occupied weapon count agree too. The left shoulder selects Tornado
  Fang at 134. The right shoulder restores the buster at 1949. Both
  shoulders together from 1950 and the remaining left hold at 1957
  preserve that selection.
* All 1,152 occupied ordinary drill records agree. They include all
  [three receiver contacts and their later visits](../native-x3-catfish-crablaster/README.md).
  The 484 charged records reproduce the [previously measured exceptions](../native-x3-catfish-drill-return/README.md)
  on 67 X coordinates, 12 Y coordinates, two images and 157 contact
  clock values. These counts overlap. All other fields in the charged
  comparison agree.
* Two [stage 05 placements](../native-placements/x3.md#stage-05) give
  three bodies. The control passes the preceding managed camera left
  edge to `CameraEventScanner.Step` and tests the ROM marker coordinates
  against the returned bands. The camera follows integer X minus 128,
  with its top at 1024. The recording satisfies that relation throughout.
  The third body is a new instance at the first marker.

| Marker | Camera entry | First initialized body | Last occupied | Native slot | Observations |
| --- | ---: | ---: | ---: | --- | ---: |
| $3C:E232, x=1952 | 1299 | 1300 | 1515 | $0D58 | 216 |
| $3C:E24A, x=2128 | 1364 | 1365 | 1538 | $0E18 | 174 |
| $3C:E232, x=1952 | 1732 | 1733 | 1868 | $0D98 | 136 |

Of the 526 initialized body records, the sole unequal field is the
earlier action code on the lethal hit at 1538. The same pending death
and next-step removal occur on both sides. All 543 initialized child
records agree across six sparks and one ring. $1398 is reused.

## Why the hit occurs at 1851

The [independent ROM control](../../../tools/parity/test_x3_crablaster_charged.py)
holds the camera fixed and prepares one body and a left-facing charged
drill. It starts at $00:D9CB with M=8, X=8, D=$0000 and DBR=$06, and
stops at $00:D9F7. $00:D9D5 dispatches the body. $07:B72D checks for a
hit before $00:D9D8 reads $1F35. With the late weapon pass enabled,
$00:D9E7 reaches $01:BE58 and $01:BEB4 to update the attached drill.

At Y=1169, the drill reaches this receiver through integer X=1979.
At 1980 it misses. Exchanging the two extreme fractional bytes on the
body and drill keeps that boundary. In the recording X moves left.

| Observation | Previous drill X | Updated drill X | Body HP after visit | Drill pause |
| ---: | ---: | ---: | ---: | ---: |
| 1849 | 1991 | 1982 | 12 | 0 |
| 1850 | 1982 | 1978 | 12 | 0 |
| 1851 | 1978 | 1975 | 6 | 16 |
| 1867 | 1926 | 1933 | 6 | 0 |
| 1868 | 1933 | 1929 | 0 | 0 |

The synthetic body receives the first hit on the visit after the new
coordinate reaches 1978. Sixteen more visits consume the pause. The next
one queues routine 04 at zero HP and the following visit frees the slot.
The ROM tests also cover the occupancy sign checks selected by $1F25
and $1F27. Clearing $1F35 skips the late weapon pass while preserving a
hit on the stored coordinate.

The managed test runs a second control through 1870 with the existing
charged weapon moved before the body. In that control the first hit,
pending death and removal occur at 1850, 1867 and 1868. All player,
weapon and child records still match the standard managed control.
Only the third body's live observations differ, from 1850 through 1868.

## Reproduction and limits

Use the [Crablaster setup](../native-x3-catfish-crablaster/README.md#reproduction-and-limits)
for `XSHARP_TEST_ROM_X3`, `XSHARP_TEST_X3_CAPTURES` and
`XSHARP_TEST_X3_CRAB_MANAGED`. The first test needs only the USA image.

```sh
cd tools/parity
python3 -B -m unittest test_x3_crablaster_charged
python3 -B -m unittest test_x3_catfish_managed_crablaster test_x3_catfish_managed_fang_full
```

The shared fixture loads the production player and actor classes in a
device-free test world. It uses a private enemy assembly with the original
logical collision and timing metadata, 34 empty frame entries and a
zero palette. The foreground has 1,080 cells queried at $04:BE53.
The test drives the selected controllers in the order of the game loop.
It does not execute the complete engine, rendering, sound or interrupt
timeline.

The locations and timing of other enemy families remain external. The
control supplies their projectile reservations and the fractions left in
the freed slots. It labels bodies in admission order and retains fractions
from the three vacant enemy rows before the corresponding marker scans.
Enemy slot allocation itself remains untested here. The [raw wall
controller field at 869](../native-x3-wall-posts/README.md#tornado-fang-at-869)
has its own comparison.
