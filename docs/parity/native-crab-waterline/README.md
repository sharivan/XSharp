# X2 Bubble Crab waterline at entry and after a full cycle

[CPU controller](../native-code/x2/x2-pool-f653-1c.md) ·
[Reference implementation](../../../XSharp.Bosses.X2/Controllers/BubbleCrabWater.cs) ·
[Paired traces](comparison.json)

At `$04:D924` give the first small-effect slot type `$1C`, variant 4,
D=`$1818`, DBR=6 and camera Y 1024. The initializer stores 1264 in
the private position and arms the first row. It leaves `$1F40`
unchanged. The first motion visit compares the low byte of the shared
height minus camera Y with the target 112. On equality the signed
speed is already armed but the CPU holds without publishing Y.

| Initial shared Y | Relative low byte | First local Y CPU / C# | First shared Y CPU | Active wait CPU / C# |
| ---: | ---: | --- | ---: | --- |
| 0 | 0 | 1263 / 1263 | 1263 | 0 / 0 |
| 1135 | 111 | 1263 / 1263 | 1263 | 0 / 0 |
| 1136 | 112 | 1264 / 1263 | 1136 | 180 / 0 |
| 1137 | 113 | 1263 / 1263 | 1263 | 0 / 0 |
| 1392 | 112 | 1264 / 1263 | 1392 | 180 / 0 |

The two rows with relative byte 112 isolate an input that the managed
`Start` method does not accept. Heights 1135 and 1137 are adjacent
controls. The usual run begins with shared Y zero and measures
4,600 updates. It enters 18 holds. This
comparison finds 0 raw position differences
and 0 active wait differences after aligning the
field meanings below. A normal room entrance with either exceptional
starting value remains unconfirmed.

## Comparing the fields

- The [CPU data](native.csv) retain the full row counter and the wait
  value already loaded during motion. For comparison mask the counter
  to four bits, count the wait only in phase 2 and sign-extend the speed.
- The [managed data](managed.csv) are scenario, visit, raw Y, integer
  Y, index, wait, signed upward speed and retirement. Both raw positions
  use 1/256 pixel units. Check integer Y against the private position,
  separately from the shared input. A shared height is published only
  at `$04:DA2D`. The flag in the native CSV records that instruction.
- The long trial is `waterline--1`. The five short trials include
  initialization and three visits each. The first long-run hold starts
  at visit 129. Fractional values can survive a hold.
  This controller checks movement independently of the raster and the
  stage's BG3 color program.

Run `python -B tools/parity/native_crab_waterline.py` with the pinned
X2 ROM. Add `--compare-managed` to remeasure the implementation and
`--write` with that flag to replace the saved report.
