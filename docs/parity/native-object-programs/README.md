# Object load sets, scatter transfers and palette programs

The [resource workers](../native-resource-streams/README.md) determine the extent of each staged output. This audit connects them to the two relative directories, six-byte requests and consumers. The [coverage report](../../reverse-engineering-coverage.md) counts the physical union of pointer words, records, terminators, transfer scripts, palette programs and their referenced value spans. No color or tile content is exported.

| Game | Stage slots | Selector visits | Distinct sets | Record visits | Scatter slots | Bounded palette slots |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | 36 | 143 | 131 | 484 | 169 | 255 |
| [X2](x2.md) | 15 | 170 | 145 | 510 | 169 | 256 |
| [X3](x3.md) | 18 | 271 | 186 | 429 | 224 | 256 |

## Directory bounds and reader differences

The first word is the displacement of the first stage table. Every following selector word is relative to the same origin. The first physical record bounds the second-level pointer region. Sort the stage table addresses to find their lengths. X2 places the table for stage 02 before 01. X1 reuses entire tables. The CPU does not enforce these bounds. They are inferred from the pointer layout and verified on every in-range selection.

`EnemyExtractor/SpriteExtractor.cs` uses the stage prefix from `RomImage.cs`. Its final profiled table extends across later selector arrays. With the full directory those extra selectors belong to other stage slots. Compare these counts when choosing a load set in the editor.

| Game | Last profiled stage | Extractor count | Full-directory count |
| --- | --- | ---: | ---: |
| X1 | `0C` | 16 | 5 |
| X2 | `0C` | 19 | 10 |
| X3 | `0E` | 22 | 12 |

The separate X2 reader `X2ObjectGraphicsMetadata` agrees on all 15 stage directories and the records selected by the 170 stage/set pairs. For those pairs `X2ObjectGraphicsTransferTask` also matches the ordered descriptor fields and per-batch charges with an empty queue after each suspension. This comparison does not model shared work that remains pending in an actual frame.

## Queue and palette contracts

A scatter script starts with zero for no work. Otherwise each row has a count and a destination byte. FF before a row requests a suspension. Bit seven of the destination ends the script. Its low seven bits add to the VRAM high byte. The queue descriptor holds control 80h, the word destination, 16 times the count in bytes, an advancing staging cursor and bank 7F. The charge is count shifted right once. The pre-row threshold is 20h on X1 and 40h on X2/X3. A threshold wait can be followed immediately by a marker wait. Only X2/X3 skip scatter for an exact destination word of 8000h. Higher destinations still enter the lookup.

The X2 and X3 scatter tables extend past the corresponding worker directories by four and three slots. Their script bytes and standalone queue behavior are recorded. They have no verified worker descriptor here. No staged input is inferred.

A palette selector is an even byte displacement into a table of near words in bank 86 or 06. Each program row has a word count byte, source word and starting color index. A zero byte ends the program and sets `00A1` even on an empty list. Source banks are 85, 05 and 0C respectively. Only the low byte of X contributes. Doubling it in M8 discards bit seven before adding twice the color index. Ordered stores land in the RAM buffer beginning at `0300`. Palette adjustment shifted right three and bit 5 are also combined with the destination page for the `7F:8300` cache. ID 0A is overwritten with 04 at list termination.

## Scope and reproduction

Run `python -B tools/parity/native_object_programs.py` for the structural check or add `--execute-all` for all stage/selector pairs, all bounded palette slots and standalone scatter slots. `--compare-managed` includes these and the temporary .NET 9 check against the real C# files. Add `--write` to refresh the reports. Stage new evidence before regenerating the global coverage report.

The CPU runs the original object task, scatter routine and palette program. Two hooks isolate its dependencies. The launch hook records the resource and sets busy. The suspension hook collects the descriptors, drains the queue and publishes a completed worker cursor after a configured number of visits. The worker itself has separate exhaustive probes. These isolated runs establish field layouts, ordering, boundaries and the possible excess or shortfall in queued bytes. They leave actual scheduler timing, DMA, display and whole-scene comparison open.
