# Stage layouts, scene definitions and map references

The two native layers use a scene directory with a fixed 32-byte pitch and separate definition buffers. This audit traces source records and compares the original IDs to the exported metadata. It does not render a frame or establish scene parity. Read the [placement tables](../native-placements/README.md) separately for event streams. A layout selector is not necessarily the event-stage ID.

## Structural byte coverage

Only the records reached by the documented arithmetic receive spans. Adjacent records of one kind are combined, never across gaps. The audit rejects overlaps between these types. The [global coverage table](../../reverse-engineering-coverage.md) deduplicates them against earlier evidence. Raw selectors outside the stage packages may share a complete row, just one layer, or layout data without a material table.

| Game | Directory | Layout | Scenes | Blocks | Maps | Material | Bytes | Expansions |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | 1,007 | 1,144 | 99,968 | 63,032 | 68,608 | 6,756 | 240,515 | 32 |
| [X2](x2.md) | 1,007 | 1,534 | 106,496 | 63,608 | 61,240 | 5,517 | 239,402 | 26 |
| [X3](x3.md) | 1,007 | 1,706 | 130,816 | 162,112 | 82,664 | 7,424 | 385,729 | 31 |

## CPU and data contract

1. The loader uses a three-byte directory index and nine consecutive pointer arrays. The first four point to the foreground layout, scenes, blocks and maps. The fifth locates foreground material bytes. Four more supply the background. The layer expansion uses direct-page pointers `10`, `18` and `20` with a 16-bit selector of zero or two.
2. Width, height and scene count precede a sequence of control and value pairs. Bit 7 repeats the value. Otherwise each emitted ID increments the byte. The lower seven bits count the writes. Control `FF` ends the stream without a value. Reject a zero-length run because a native decrement can underflow where the managed loop would skip its body. The accepted inputs all fit their stated dimensions.
3. The routine decodes at `7E:F000`, redirects `10` there and places each packed row at `7E:E800` or `7E:EC00` with a 32-byte stride. A 128-byte scene has 8×8 words indexing eight-byte blocks. Four words per block in TL, TR, BL, BR order become a 16×16 grid of map IDs. The foreground starts at `7E:2000` in X1 and `7E:2800` in X2/X3. Background starts at `7E:A600`. Exit M and X are 16 bits. D, DB and S are preserved.
4. A map in the managed cache indexes four little-endian tile descriptors by `ID × 8`. Bits 0–9 select the tile, 10–12 the palette, 13 priority, 14 horizontal reflection and 15 vertical reflection. Foreground ID is also a byte offset from the material base. The expansion routine itself stops at the map words. A structurally valid descriptor or material lookup does not establish gameplay access.

## What the export preserves

The comparison opens `XSharp.LevelSandbox/Assets/Levels` packages in memory, checks the revision and walks the package-specific scene and block IDs. It checks map attributes, stable tile ID translations and foreground collision bytes. `ROMExporter/LevelWriter.cs` deduplicates tiles by contents, so several native tile IDs can share one package ID. No image or pixel comparison is involved.

| Game | Packages | Positions | Equal map IDs | Out-of-cache words exported as −1 | Variant directories |
| --- | ---: | ---: | ---: | ---: | ---: |
| X1 | 13 | 820,736 | 820,632 | 104 | 3 |
| X2 | 13 | 1,073,920 | 1,073,918 | 2 | 0 |
| X3 | 14 | 1,057,536 | 1,057,536 | 0 | 6 |

### Differences for the engine team

- `ROMExporter/MegaEDX/MMXCoreLoader.cs` and `XSharp.RomCompatibility/MMXCoreLoader.cs` both guard `LoadMap` with a 1,024-entry cache. The [forest in X1](x1.md) retains 104 larger words in the native WRAM definitions and in the original directory inside `layouts/variants.json`. The normal package block references are −1 there. For example `96:8018` supplies `9FB6` at `7E:2400` for grid coordinates (4608, 0) in pixels.
- In [X2 stage 09](x2.md) the two omitted words are `04FE` and `0BFE`. The [terrain probe](../native-code/x2/x2-service-08cb60.md) adds the word to the base without narrowing it. The resulting addresses `17:000D` and `17:070D` fall outside the LoROM window. Trace subsequent changes and actual consumers before deciding what either exception means for collisions or rendering.
- X1 and X2 choose different map bases for the two layers at raw rows `0D` and `24`. X3 has matching bases throughout. `MegaEDXCore/MegaEDX/MMXCore.cs` in `LoadBackground` retains the foreground map base. The ordinary packages are unaffected by this selector difference. X3 alternate foregrounds at `0E`, `0F` and `10` match the extra variant records for decimal stages 2, 3 and 11.
- X2 row `0E` reuses row `05` except for the material pointer. Applying its value `17:87FC` would address 386 bytes already used by stage `04` blocks. The raw row therefore receives no material credit. X2 rows `1B..24` have unsupported headers in both layers. Preserve their pointers as evidence without treating them as valid stages. A valid raw decode also leaves actual reachability open.

## Reproduce

Use the three local `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3` paths. `python -B tools/parity/native_layouts.py` validates every report and package. Use `--execute-all` to execute each distinct expansion in private memory and verify every output byte, scratch pointer and destination extent. The probe starts at the expansion subroutine with pointers supplied by the fixture. No calls inside it are hooked. The caller’s variants, later edits, draw order and live movement remain separate checks.

To regenerate, run `python -B tools/parity/native_layouts.py --write --execute-all`. Stage the new receipts before running `python -B tools/parity/native_review_queue.py --write`. See [stage variants](../../levels/native-stage-variants.md) for the route-specific conditions.
