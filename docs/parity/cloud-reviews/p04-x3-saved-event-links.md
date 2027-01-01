# X3 Catfish · Retained event links at startup

The CPU probe built the placement table from the image and inferred
live links from low WRAM. A pickup can outlive its slot. The matching
[save reader](../../../tools/parity/native_x3_catfish_cpu.py) now checks
the column offsets and every immutable byte of each placement against
the embedded state before restoring the five-byte records' status
bytes. A malformed length or a differing column or placement rejects
the restore before any owner is changed.

## Independent check

There are 514 bytes of offsets and 151 placements. In the two Heart
Tank saves the inferred statuses already agree. The climb and Tornado
Fang both have one additional set byte at $7E:FB2E, index 60, the Heart
Tank at (1752, 1464). Neither save has a corresponding live item slot.
The Heart Tank route also shows the slot being cleared at input 204
with the link still set.

The climb scans 3,864 columns, all west of that placement. Tornado
Fang scans 58, four in the same column but outside the vertical span.
The correction changes no scan decision on these routes.
The Tornado Fang replay also showed no reads or writes to the link
after startup. All 16,678,912 low-WRAM bytes over 2,035 inputs plus
the initial state matched, as did the published aggregate.

## Regenerate in a new private directory

Use the accepted US image and the same verified captures. Choose a
fresh XSHARP_TEST_X3_CLOCK directory. Keep the earlier exports for
comparison.

```sh
python tools/parity/x3_camera_work.py "$XSHARP_TEST_X3_CAPTURES" "$XSHARP_TEST_X3_CLOCK" HC NC AC
python tools/parity/x3_camera_work.py "$XSHARP_TEST_X3_CAPTURES" "$XSHARP_TEST_X3_CLOCK" AC --dialogue
python tools/parity/x3_staging_work.py "$XSHARP_TEST_X3_CAPTURES" "$XSHARP_TEST_X3_CLOCK"
python tools/parity/x3_staging_work.py "$XSHARP_TEST_X3_CAPTURES" "$XSHARP_TEST_X3_CLOCK" --scatter
```

| Export | Identical records | Only link 60 changes from 0 to 1 |
| --- | ---: | ---: |
| Heart Tank camera | 481 | 0 |
| Neons camera | 701 | 0 |
| Climb camera | 0 | 1,355 |
| Climb window | 307 | 0 |
| Staging | 33 | 9 |
| Scatter | 15 | 4 |

The comparison checks the decompressed lines byte for byte after
substituting just that flag in the decoded Links field on climb
records. Every timing, bus and low-memory field is unchanged. Three
export digests change. This check concerns the private CPU producer.
It does not establish full-stage parity.
