# Staged graphics stream boundaries

These are resource IDs for the staging worker. Upload lists can use subsets of the output and different destinations. The inventory records addresses, counts and source digests. No image or decoded payload is written. The [coverage audit](../../reverse-engineering-coverage.md) folds identical file offsets within a revision.

| Game | Entries | Streams | Directory | Flags and copy descriptors | Opaque input values | Total stream input | Staging output | Polls |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | 169 | 169 | 845 | 89,976 | 465,297 | 555,273 | 719,808 | 2,764 |
| [X2](x2.md) | 165 | 165 | 825 | 241,209 | 204,821 | 446,030 | 664,016 | 139,641 |
| [X3](x3.md) | 221 | 218 | 1,105 | 296,676 | 261,516 | 558,192 | 873,174 | 172,310 |

## What the bounds establish

Each five-byte descriptor is read at the displacement selected by the worker. A valid ID has a mapped source and nonzero output length. For each distinct stream, the flag grammar ends exactly where the next distinct pointer starts. The last stream stops by its own output count. The five bytes following each directory are all FF and are excluded. This is an observed boundary for these revisions. The worker itself has no sentinel or selector check here. The last three X3 IDs are aliases. Every bank crossing splits the source receipts at FFFF and resumes at 8000 in the next bank. No low-bank holes, gaps or trailing padding are credited.

The table separates interpreted control bytes and reference words from the literal and shared values that pass through the worker. The latter have verified boundaries and output positions. Identifying the drawing, palette, VRAM use, timing or scene associated with each value is a separate investigation. Output and poll totals assume one uninterrupted run per distinct input and add no bytes to ROM coverage.

## Worker contracts

- **X1** reads a size word and a pointer. Each group starts with one control byte and one shared value. For each of eight high bits in order, carry set consumes one more literal and carry clear uses the shared value. The poll comes after writing the group when the remaining group count before decrement is a multiple of 32. An end cursor of 8000 enters the guard loop.

- **X2 and X3** read a long pointer and a size word. A clear bit takes a literal. For a set bit, the high six bits of the first byte give length and its low two bits form the high distance bits with the following byte. A forward copy may reuse bytes already written by that copy. Valid streams have positive lengths, positive distances within preceding output, and no overrun. The audit rejects malformed input. These checks are not all present in the 65C816 loops. The native loops accept an end cursor of 8000.

- **Scheduling** starts before the first group on X2/X3. Nonfinal copies also poll before spending a control slot. A copy in slot eight followed by another group therefore produces two polls with identical X. Both final paths leave without an extra poll or control read. The task starts at D=0500 in the probe to check the reset to zero. DB=86 on X1 and 06 on X2/X3. The real status test sees no pending event. The worker stops at the tail jump to retirement.

## Managed comparison and open work

For these revisions the original CPU, `EnemyExtractor/GraphicsDecoder.cs` and `MegaEDXCore/MegaEDX/CompressionCore.cs` agree on output bytes for every ID. The X2 comparison additionally verifies `X2GraphicsDecodeCpuTask` on the exact compressed slice, including the ordered X positions at every checkpoint. The comparison builds the checked-out C# files in a temporary .NET 9 project, uses in-memory digests for the comparison and discards staging data.

When the final token is number eight, `CompressionCore.GFXRLE` prefetches another control byte before testing the output count. That inflates its reported length by one in 23 X2 entries and 22 X3 entries. The per-game tables identify them. Bounded readers and the workers stop at the last token. A caller advancing a stream by the returned length would skip one byte. Test a real caller before attributing any gameplay discrepancy to this count.

A clean worker run leaves open the scheduling latency after a pending interrupt, the set of callers reaching each ID, the transfer list and any consumer of partial output. No CPU cycle, screen or full-scene parity follows from these comparisons.

## Reproduction

Set the three `XSHARP_TEST_ROM_X1` through `XSHARP_TEST_ROM_X3` paths to the XSharp revisions. From XSharp run `python -B tools/parity/native_resource_streams.py` to verify the metadata, `--execute-all` for all 555 native jobs, or `--compare-managed` for those jobs plus the .NET 9 comparison. Add `--write` to regenerate after a successful check. Stage new source receipts before running `python -B tools/parity/native_review_queue.py --write`. The default test suite checks the full structural inventory and selected CPU paths. The exhaustive native and managed comparison is a separate command.
