# Camera lock tables and placements

The table contains a short pointer per stage. At the selected row a second array of words uses the source parameter as its index. Both words use the data bank selected by the handler. The two levels use absolute low words in that bank. Stages and selectors are hexadecimal. Coordinates, sizes and counts are decimal.

At offsets +0, +2, +4 and +6 each record holds the right, left, bottom and top edges as little-endian words. From +8, one-byte command IDs select writes in the order they occur. Zero ends the list. A nonzero ID selects `base + 4 × (ID − 1)`. The first word is a WRAM destination and the next word is the value. The reported table spans through the largest referenced ID, including any holes. A zero use count says only that no decoded rectangle selects it.

The coordinate tests admit left and top, excluding right and bottom. The event marker can lie outside that area. Preserve its coordinates even when editing the rectangle. Camera limit writes set origin coordinates. For a 256 by 224 viewport the exported maximum edges add 256 and 224 respectively. X2 and X3 store the four limit words 16 bytes above their X1 addresses.

A stage table ends at the next distinct table address or the first rectangle. Rectangle storage is contiguous up to the write table. The validator checks variable lengths, alignment and pointer boundaries independently of placement counts. A physical word can be shared between stages. Several words can name one record and a marker can recur. Each count below is taken at its own level of indirection.

| Game | Selector words | Rectangles | Empty | Markers | Distinct placed rectangles | Markers outside | Write pairs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | 165 | 163 | 0 | 165 | 163 | 3 | 70 |
| [X2](x2.md) | 310 | 301 | 0 | 312 | 300 | 18 | 126 |
| [X3](x3.md) | 455 | 397 | 14 | 405 | 373 | 205 | 144 |

## Distinct cases

- X1 stage `0B` selectors `0F` and `10` refer to the same rectangle as `0C/00`. Stage `0B` selector `09` also writes outside the camera structure.
- X2 stage `0C` has an empty pointer row. Stage `08` selector `2D` references the unplaced rectangle at `82:F846`. It spans X from 96 to 160 and Y from 672 to 704.
- X3 stage `0E` shares the `0B` selector row. The earliest rectangle belongs to stage `01`. Four bounds of `2000` and a zero terminator mark a row with no area or writes. There are 14 such rows and ten additional nonempty rectangles with no corresponding placement. Use of these rows outside the stage streams remains unverified.

The check compares all trigger rectangles in stream order and verifies the entry coordinates by adding `CameraEntryOffset` to the entity origin in all three games. The X1 stage `0A` placements at (4704, 144) illustrate why matching by position alone would lose a lock. The [source streams](../native-placements/README.md) keep both records. This verification does not simulate slot admission or retirement.

See the [event inventory](../native-events/README.md) for the package comparison. Set the [local ROM paths](../native-code/README.md). Run `python -B tools/parity/native_camera_locks.py --write` to update the reports and [range hashes](ranges.json), or omit `--write` to check them.
