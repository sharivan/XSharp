# Screen request directories and queue writes

This ledger extends the reviewed queue writers with a reproducible inventory of their input streams and opaque ROM source ranges. The [object set scripts](../native-object-programs/README.md) and [pose transfers](../native-pose-programs/README.md) have separate producers. No payload values, rendered graphics or DMA output are exported.

| Game | Inline selectors | Distinct packets | Direct selectors | Distinct commands | Control bytes | Inline values | Opaque source bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | 67 | 121 | 64 | 43 | 1,348 | 1,322 | 20,184 |
| [X2](x2.md) | 84 | 180 | 85 | 47 | 1,387 | 1,697 | 12,832 |
| [X3](x3.md) | 84 | 180 | 85 | 95 | 1,745 | 1,727 | 24,864 |

## Input and termination

The first pointer after each directory bounds its word slots. A pointer to the start of the next region is excluded. This is especially important on X1, where the final sixteen direct pointers lead to the Stage Select rectangle directory. Each stream is parsed from its own start. Shared suffixes must line up on a complete record or terminator. The bounds describe the data layout. No in-game selector guard or reachable path follows from them.

The inline worker receives the slot in the low seven bits of A. Bit seven substitutes zero words without changing packet lengths. A zero count terminates immediately. Each nonempty packet has a word count byte, a shared attribute, a destination word and one low byte per word. Starting at 0600h, the worker queues mode 80h, destination, doubled byte count and the expanded words. The end byte is 00A4h on X1 and 00A5h on X2 and X3.

The direct wrapper saves D, clears it, and uses X8 and an even byte displacement in Y. Each record supplies an even byte count, a VRAM word and a 24-bit source. The CPU reads a word to test bit zero, but an odd terminator owns only one byte. The next byte can be the first byte of another structure. A request ending exactly at 10000h needs one record. Strict bank overruns require the split path and do not occur in this directory set. The queue at 0500h holds eight-byte descriptors. The cursor is 00A3h or 00A4h. The wrapper restores D after publishing it.

The [X1 rectangle routine](../native-code/x1/x1-shared-808be4.md) uses twenty bounded slots. Its nineteen seven-byte headers contain width, height, VRAM word and source. Each row consumes twice the width in bytes and advances the VRAM destination by 32 words. Selectors 0Eh and 10h share a header. A valid header alone does not establish which selector a player can reach.

## Scope of the evidence

The first five numeric columns count the directory structures and control bytes, including all pointer slots. The two value columns separate inline bytes and external ROM inputs. A packet’s shared attribute counts as a value. External intervals are merged per image, including X1 rectangle inputs. WRAM and the Cx4 window never count as ROM input. The [global audit](../../reverse-engineering-coverage.md) unions overlapping studies.

The checked X1 and X2 capsule readers and X3 technique readers consume seven-byte transfer records for selected graphics. The native end condition is an odd low bit and a queue can wrap. Preserve these rules when comparing an exporter with the live producer. Check occupancy and the NMI drain independently before inferring a displayed result.

Run `python -B tools/parity/native_screen_transfers.py` with the three pinned images. Add `--execute-all` to compare every assigned selection at an empty cursor and both inline modes against CPU memory writes. Add `--write` to regenerate. The replay never executes DMA.
