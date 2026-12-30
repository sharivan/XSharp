# B72 • Convergence inside every Kuwanger lock

The [package boundary check](../native-x1-kuwanger-policy/README.md)
separates contact from camera policy. This test follows the camera
for 80 visits after admitting each of the 14 regions. The player
starts at the placement marker plus 69/256 horizontally and 183/256
vertically. There is no player controller. The only possible player
movement would be a camera clip. None occurs.

## Native clock

The target is X1 USA 1.0. There are no Rev 1 observations or movie
inputs in this comparison. The incoming view and four effective
limits are controlled per region in
[`START`](../../../tools/parity/test_x1_kuwanger_convergence.py).
These are separate windows. They need not be consecutive positions
in gameplay.

* Initialize the ordinary focus band to X 128, Y 96–128. Run phase
  zero at $80:DDF1. The stores at $80:DE4A and $80:DE4F establish
  the two-pixel edge step and the eight-pixel follow cap. Confirm
  that the four request words equal the effective limits.
* Run phase two and the type-2 event pass at $80:D3B1 in that
  order. Omit the foreground transfer at $80:B5E6. Each region
  retains its cached pointer in the first event slot. Verify every
  command at $81:F708, including repeated writes to unchanged edges.
* Compare player position, current and previous scroll, published
  foreground origin, all four effective limits, all four requests
  and the contact count. The first contact is visit zero. A
  controlled stationary player can still be off center at entry.

For example, in region 7 the incoming X origin is 1408. The
camera approaches the player's center at eight pixels per visit
through 1416 and 1424. The new minimum then moves the view
two pixels per visit until it reaches 1536. This differs from
the [moving player route](../native-x1-kuwanger-entry/README.md)
because the position at contact is different.

## Event 26 opens to the right

The two loader policies use the same 14 markers and 14 triggers.
Admit only the tested trigger and let it visit the player before
`Camera.PostThink`. With an `X1RegionIndex`,
`CameraLockTrigger.ApplyLimits` calls `Camera.RecordX1RegionWindow`
to keep the incoming bounds for the follow pass.

Region 6, placement 26, starts at scroll (1024, 4392). Its request
changes maximum X from 1024 to 1280 and maximum Y from 5120 to 4352.
The indexed path matches the target. The ordinary loader updates
the active right edge on visit zero. Both apply the same requests.

| Visit | Y origin | Target X | Target maximum X | Ordinary X | Ordinary maximum X |
|---:|---:|---:|---:|---:|---:|
| 0 | 4384 | 1024 | 1024 | 1024 | 1026 |
| 1 | 4376 | 1024 | 1026 | 1026 | 1028 |
| 2 | 4368 | 1026 | 1028 | 1028 | 1030 |
| 3 | 4360 | 1028 | 1030 | 1030 | 1032 |
| 8 | 4352 | 1038 | 1040 | 1040 | 1280 |
| 9 | 4352 | 1040 | 1280 | 1040 | 1280 |

X leads by two pixels on visits 1 through 8. Previous X differs
on visits 2 through 9. The other 13 stationary cases have no
origin differences. Eleven of them have an effective limit
difference on the initial visit. The controls hold focus fixed
throughout, so matching scroll does not imply matching limits.

## Changing only the index

Both `999a448e642383ac27becbd99b747a622864db12` and
`ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7` give these results.
Four independent runs per region cover 4,480 managed updates
per build against 1,120 native visits. Counts below are differing
visits per policy across all regions. A change to any one of the 15
compared fields counts once in the last column.

| Loader | Index after admission | Current scroll | Effective limits | Any field |
|---|---|---:|---:|---:|
| Original object slots | Unchanged | 0 | 0 | 0 |
| Ordinary | Unchanged | 8 | 20 | 21 |
| Ordinary | Assign matching index | 0 | 0 | 0 |
| Original object slots | Clear index | 8 | 20 | 21 |

These interventions take place only inside the test process.
The test excludes camera shake, player motion, other actors and
competing event updates. It does not measure a displayed transition.

## Reproduction

Use the [region fixture prerequisites](../native-x1-kuwanger-policy/README.md#reproduction).
Run the optional checks with

```sh
python tools/parity/test_x1_kuwanger_convergence.py --replay
```

For the second build use its own output path and append `--dec29`.
