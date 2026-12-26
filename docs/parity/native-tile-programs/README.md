# Dynamic background tile selectors

The [level package inventory](../native-layouts/README.md) identifies the layouts. This study follows later transfer lists, including the [object loader](../native-object-programs/README.md) and [resource worker](../native-resource-streams/README.md) that can supply staged data. The reports store pointers, counts and hashes. The [global audit](../../reverse-engineering-coverage.md) counts each physical byte once.

| Game | Stages | Selector pairs | Lists | Records | Control bytes | ROM input bytes | Earlier data needed |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | 13 | 16 | 12 | 7 | 139 | 41,376 | 2 |
| [X2](x2.md) | 13 | 17 | 11 | 3 | 103 | 7,968 | 0 |
| [X3](x3.md) | 15 | 33 | 15 | 13 | 237 | 13,640 | 10 |

## Pointer and queue contract

The first relative word bounds the array of stage offsets. Each stage table contains relative words using the same origin. Tables end at the next distinct table or the first physical list. The games trust the two low-byte selectors. Repeated pointers can share a list or a whole table. A zero length ends the job with no transfer. Each nonzero descriptor takes nine bytes.

| Offset | Bytes | Meaning |
| --- | ---: | --- |
| 0 | 2 | Transfer size in bytes, little endian |
| 2 | 2 | Starting VRAM destination in words |
| 4 | 3 | CPU source, low word followed by fixed bank |
| 7 | 2 | Palette table byte offset, requested after all chunks |

The scheduler enters with byte registers and DB set to the directory bank. REP sets M16 and X16. The worker sets D to zero, doubles both indices and reads its list. At or above the budget threshold the worker yields and retries. On admission it appends mode 80h, destination word, actual byte count and long source to the eight-byte queue at 0500h. Each chunk advances the source by 0400h bytes within the bank and the destination by 0200h words. SEP switches to M8 for the bank byte and cursor addition. The tests keep the high cursor byte zero.

After subtracting 0400h, carry selects a full block or the old short count. The subtraction result is stored even on borrow. The worker yields once per publication. On resumption a positive signed remainder continues, zero or a negative value finishes the descriptor. The worker calls the palette helper, restores X and advances by nine. X1 and X2 reach the retirement boundary with M16, X16, A zero and Z set. X3 clears a separate completion bit.

## Checkpoint comparison

`MegaEDXCore/MegaEDX/MMXCore.cs` reads all selectors through the requested one for a checkpoint. A native job dispatches one selector. The last column counts checkpoint selectors where earlier transfers occupy addresses outside the last selection. For X3 stage 00 selector 04 the earlier footprint is 12,280 bytes. This is a property of the address sets, independent of their contents.

The managed comparison compiles the checkout's `ReadTileSnapshot`, `LoadTiles` and `LoadX3StagedTiles` methods with the original LoROM conversion, primitive readers and `CompressionCore`. A fixture supplies the input stream, level, game and initially blank buffer. The independent projection uses queue headers read from CPU memory, runs the five X3 staging workers and rotates destination bytes by subtracting 2000h modulo 65536. Both cache and snapshot paths agree on all bounded pairs. Remaining checks include the actual sequence of events, interference from other tasks, mid-stage memory, NMI draining and visible output.

## Reproduce

Run `python -B tools/parity/native_tile_programs.py` with the pinned images. `--execute-all` checks every pair twice. The first pass starts below the threshold. The second stalls twice before the first nonempty publication and uses a wrapping cursor at F8h. The suspension hook drains a slot and releases the budget. The palette worker runs directly. `--compare-managed` adds the checkpoint comparison using .NET 9. `--write` refreshes these files.
