# Stage event streams

Read the 16 words from the directory in each USA image. Each word points into the same bank. The first stream follows the 32-byte directory. The next word bounds the preceding stream. The last slot ends at its terminator. Empty slots start with `FF`. No padding or bytes beyond the terminator are included in the hashes.

A list starts with an 8-bit column number. Consume seven-byte records until bit 15 of the position word is set. The next byte introduces another column or repeats the current column to end the list. In the three images every record satisfies `column = floor(x / 32)`. Preserve source order inside a column, even when multiple events share the same coordinates.

| Relative byte | Width | Interpretation |
| --- | --- | --- |
| +0 | 1 | Low two bits select the dispatch family. Bits 2–7 give the match field. |
| +1 | 2 | Y coordinate, unsigned little-endian. |
| +3 | 1 | Selector within the family. |
| +4 | 1 | Parameter consumed according to the selector. |
| +5 | 2 | X in bits 0–12. The three upper bits form the flags field. Bit 15 ends the column. |

The parameter is source metadata. For example, family `00` selector `0B` stores a single bit per Heart Tank. See the stage masks below. The former import path replaced all of them with `04` to pick an editor sprite. Twenty-one of the 24 masks differed. Sprite selection now leaves the original byte intact.

| Game | Stage 01 | 02 | 03 | 04 | 05 | 06 | 07 | 08 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| X1 | `80` | `08` | `02` | `10` | `04` | `40` | `20` | `01` |
| X2 | `01` | `80` | `40` | `02` | `08` | `10` | `04` | `20` |
| X3 | `01` | `02` | `04` | `08` | `10` | `20` | `40` | `80` |

## Directory and placement totals

| Game | Pointer array | Groups | Type 0 | Type 1 | Type 2 | Type 3 | Records |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | `85:82C2` | 840 | 87 | 62 | 417 | 581 | 1,147 |
| [X2](x2.md) | `29:D3D1` | 746 | 145 | 203 | 529 | 550 | 1,427 |
| [X3](x3.md) | `3C:CE4B` | 833 | 211 | 194 | 673 | 559 | 1,637 |

The import reads the same tables as `MegaEDXCore/MegaEDX/MMXCore.cs`. The independent decoder compares each field, including the index, with the 41 streams in the 40 Sandbox packages. Stage `0E` in X3 resides in `11.xlevel` under `events/vile-alive.json`. See the [type 2 slot index](../native-events/README.md) and [camera record tables](../native-camera-locks/README.md) for subsequent interpretation. Static placement does not imply that the associated actor is active.

## Look up a record, instruction or field

Run from XSharp with the [local image paths](../native-code/README.md) configured. The commands return JSON. Event numbers and stage arguments are zero-based. Use a `0x` prefix for hexadecimal indices. A CPU address is always hexadecimal.

```shell
python -B tools/parity/native_lookup.py X1 --event 0x0A 61
python -B tools/parity/native_lookup.py X1 --bus 81:F69B
python -B tools/parity/native_lookup.py X1 --dp 0x0B --review x1-camera-lock
```

For Sigma II the stage word at `85:82D6` selects `85:A067`. Record 61 at `85:A242` uses the word at `80:F5B0`. Its bridge at `80:F5F6` calls `81:F69B`. Record 62 uses the same coordinates and handler with a different region number. The event lookup checks every row in the package stream before following the pointer. An immediate return yields a bridge with a null long operand and target.

The bus lookup follows direct control transfers, verified pointers and instruction operands, including the reviewed code copied to WRAM. A direct-page lookup matches the literal operand of an unindexed, non-indirect access. The active direct page depends on the caller. Use the attached field descriptions in their own review context. Indexed and indirect accesses need further runtime information.

Configure the [local image paths](../native-code/README.md). Use `python -B tools/parity/native_placements.py --write` to regenerate these pages and [range hashes](ranges.json). Omit `--write` for a read-only check.
