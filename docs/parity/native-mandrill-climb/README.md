# X1 Spark Mandrill on the ceiling

A stationary boss on the ceiling still checks the next column. The first probe with X=7632 and player X=7576 is (7604,815) on visit 524. With a target to the right at X=7656 the changing pose reaches the wall on visit 539, sixteen visits before the first scheduled stride. The original actor releases there.

## Release and landing visits

The table gives the first visit in the drop state, the corrected X on that visit in pixels and the first landing. A dash in the first position difference column means the coordinates agreed throughout the measured window.

| Case | Native drop, X, land | Managed drop, X, land | First position difference | Different visits |
|---|---|---|---:|---:|
| climb_room_live | 587, 7576, 614 | 587, 7576, 614 | – | 64 / 197 |
| climb_room_fields | 587, 7576, 614 | 587, 7576, 614 | – | 64 / 197 |
| climb_room_bias | 587, 7576, 614 | 587, 7576, 614 | – | 64 / 197 |
| climb_room_both | 587, 7576, 614 | 587, 7576, 614 | – | 0 / 197 |
| climb_right_live | 539, 7631, 566 | 555, 7645, 590 | 539 | 71 / 165 |
| climb_right_fields | 539, 7631, 566 | 555, 7660, 556 | 539 | 71 / 165 |
| climb_right_bias | 539, 7631, 566 | 547, 7631, 574 | 539 | 60 / 165 |
| climb_right_both | 539, 7631, 566 | 539, 7631, 566 | – | 0 / 165 |
| climb_left_live | 547, 7481, 574 | 555, 7458, 582 | 547 | 71 / 165 |
| climb_left_fields | 547, 7481, 574 | 555, 7452, 556 | 547 | 71 / 165 |
| climb_left_bias | 547, 7481, 574 | 555, 7458, 582 | 547 | 71 / 165 |
| climb_left_both | 547, 7481, 574 | 547, 7481, 574 | – | 0 / 165 |

## Two inputs to the side test

The [climb handlers](../native-code/x1/x1-shared-889f37.md) test the old marker for bit 7 before advancing pose 8. A set bit moves the boss 28 pixels. The updated low nibble then selects a temporary record through $88:9FBF. A nibble of 0 selects $86:CFBD. The terrain helper loads the horizontal offset at record +5 and the adjacent geometry at +6..9. The different pointer installed at $88:9DA1 is for the later weapon check.

| New nibble | Temporary base in $86 | First terrain field | X, Y, half-width, half-height, inset |
|---:|---|---|---|
| 0 | $CFBD | $CFC2 | −16, −27, 12, 15, 0 |
| 1 | $CFC2 | $CFC7 | −16, −23, 12, 15, 0 |
| 2 | $CFC7 | $CFCC | −20, −27, 12, 15, 0 |
| 3 | $CFCC | $CFD1 | −29, −28, 12, 15, 0 |

The saved X word at +$22 also changes. $88:9FC7 adds one for left and $88:9FCB subtracts one for right. This produces a side delta of ±1 when stationary or ±29 on a stride. The room case performs 64 consecutive traverse sweeps, including visits 555 and 587 when the old marker is $83. The second stride reaches equality facing left, which starts the drop. Equality facing right preserves the grip.

## Managed controls

In the measured 3f93d11e build, MandrillContact.Collider reads shapes at the base, and Mandrill.IMandrillFrame.Sweep passes the old origin without the adjustment. X1EnemyTerrain.Horizontal skips its side probes when X is unchanged. The right case then samples the wall in the floor pass instead. At visits 547–549 its third point is (7664,830), (7664,815) and (7664,799). On 550 its first probe at (7652,783) hits the top row. Those corrections raise integer Y from 842 to 779. The delayed drop starts at 555 and lands at 590.

The live rows use the production collider and previous position. The fields control supplies only the observed shapes. During vertical descent it passes the row starting at $CFBD, where only +0..3 of that row were read in this fall. The bias control adjusts only saved X during traversal. The combined control applies the two changes together. These are substitutions at the service boundary with no engine edits. In the fields-only wall controls, floor corrections during the grip produce an artificial high landing at visit 556. In the combined control the 3f93d11e controller agrees across all 527 visits including probe order.

## Reproduction and limits

The native run uses the stage 06 event and foreground, fixed camera and player, damage gated by $0C32 and RNG word 1 immediately before the choice on visit 429. Room uses the initial boss X=7632 and target X=7576. Right changes only target X to 7656. Left repositions the actor to X=7472 and the target to X=7456. All 323 cells used for the bounded material function are checked through $84:90A0. These are isolated actor visits. Player travel, interrupts from weapons, drawing and the complete frame scheduler remain outside the comparison.

The .NET 9 fixture enters Climb at the matching post-choice position and uses SparkMandrillControl.Advance through IMandrillFrame. The fixture supplies the prior pose, samples the checked map cells, advances the production animation and calls MandrillContact.Resolve. It supplies no incoming hits. The traces end at 626 for room and 594 for both wall cases, before a new action can be chosen.

CSV columns follow the native.csv header. X and Y are subpixels with 256 per pixel, positive right and down. Upward velocity is positive up. Before and after are the two markers inside traversal, marker is the final pose flag. Previous X and the ordered probe pairs are integer pixels. The samples column counts valid pairs. Unused pairs are zero. Shake is the requested duration on the emitting visit.

Set XSHARP_TEST_ROM_X1 to the pinned private image. Only the managed replay needs .NET 9.

~~~sh
python -B tools/parity/native_mandrill_climb.py
python -B tools/parity/native_mandrill_climb.py --compare-managed
python -B -m unittest discover -s tools/parity -p 'test*mandrill*climb.py'
~~~
