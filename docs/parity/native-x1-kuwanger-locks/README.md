# B72 • Kuwanger camera region boundaries

The [X1 USA 1.0 check](../../../tools/parity/test_x1_kuwanger_locks.py)
runs the lock dispatcher on the 14 physical markers in the
[stage 07 placement list](../native-placements/x1.md#stage-07).
The [rectangle directory](../native-camera-locks/x1.md) is indexed
by region number. In the actual stream, region $01 precedes $00,
and $0B precedes both $0A and $07. The test reads the marker,
region ordinal, rectangle pointer and player bounds separately.

These are calls to the target CPU routines under the approved
USA 1.0 revision. The user movies around Iceless declare USA Rev 1.
No movie or save state is imported in these endpoint checks.

## Contacts and requests

| Region | Placement | Requested scroll limits in pixels |
|---|---:|---|
| $00 | 6 | Top 5120 |
| $01 | 1 | Right 0, bottom 5888 |
| $02 | 4 | Right 1024, bottom 5120 |
| $03 | 27 | Left 0, top 5120 |
| $04 | 29 | Left 1024, top 4352 |
| $05 | 24 | Right 1024, bottom 5120 |
| $06 | 26 | Right 1280, bottom 4352 |
| $07 | 65 | Top 0, left 1536 |
| $08 | 70 | Left 1280 |
| $09 | 71 | Left 1536 |
| $0A | 44 | Right 1536 |
| $0B | 40 | Right 1280 |
| $0C | 37 | Bottom 2560 |
| $0D | 42 | Bottom 0 |

These are limits for the viewport origin. Add 256 to a right
limit or 224 to a bottom limit when comparing a world-space box.
At the earlier tower entrance, region $07 starts at X 1536
although the marker X is 1552. At the later pair, X 1391 is outside
both $0B and $0A. The final fraction of X 1390 still belongs to $0B,
and X 1392 belongs to $0A. The same one-pixel gap occurs in Y at
1727 for $08 and $09.

The [ordinary pass](../native-code/x1/x1-camera-lock.md) starts
at $80:D3B1. On the first visit, $81:F6CA caches the pointer and
the comparison immediately runs. On eight further visits per marker,
the test places the player one subpixel before and exactly at each
of the four boundaries. The interval includes the left and top and
excludes the right and bottom. Each matching visit restores the
two-pixel step and writes exactly the listed words in order at
$81:F708 with 16-bit accumulator and indexes. Unselected words retain
distinct initial values. An outside visit preserves the step.

## Last visit and retirement

The 112 lifetime cases put the player at the marker and vary only
the supplied scroll. They deliberately separate the player from
the camera, including signed scroll inputs near the origin.
A right or bottom coordinate equal to the scroll minus 64 still
keeps the lock. Increasing the scroll one pixel retires it. A left
or top coordinate equal to the scroll plus 320 retires immediately.
The failed horizontal test leaves horizontal scratch words.
A surviving horizontal test replaces them with the vertical pair.

Even a retiring record issues its final commands first.
$81:F75D calls $82:8387 to clear the linked byte in $7E and
release the slot. The following byte remains intact. A separate
two-copy control uses an ordinary first slot and a signed-active
last slot. The restricted dispatcher at $80:D3D2 reaches only
the last record. The ordinary pass then applies both in slot order.

The controls begin after admission. They check neither camera
convergence nor the slot allocator. Use the approved X1 USA 1.0
image in `XSHARP_TEST_ROM_X1`.

```sh
python tools/parity/test_x1_kuwanger_locks.py
```
