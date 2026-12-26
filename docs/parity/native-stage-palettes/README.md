# Stage palette changes

The native handler copies only the rows named by the selected list. A package can instead replace the entire palette with a prepared snapshot. The table compares both outcomes from the same starting snapshot. Each case runs the event dispatcher against the approved USA image, with an explicit starting side and inventory.

| Game | Placed lines | Crossings checked | Matching | Differing | Differing entries |
| --- | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.json) | 31 | 78 | 67 | 11 | 201 |
| [X2](x2.json) | 58 | 116 | 98 | 18 | 761 |
| [X3](x3.json) | 49 | 98 | 86 | 12 | 218 |

**Every differing entry belongs to a row the native handler retained.** On rows the CPU actually writes, the final values agree with the corresponding package after projection to the map format. This isolates the effect of history. The initial palette is the snapshot for the opposite side of the line. A prior animation or a different approach can change the live starting state.

[Difference manifest](differences.json) · [Generator](../../../tools/parity/native_stage_palettes.py) · [Tests](../../../tools/parity/test_native_stage_palettes.py)

## Repeatable examples

For each case, arm the marker on the first side and move to the second coordinate on the listed axis. Keep the other player coordinate equal to the event position. These direct event-slot probes place the camera at the same position as the marker to retain it. Numbers in the table are decimal except addresses and case IDs.

| Case | Event | Position | Crossing | Palette | First differing WRAM word | Differing entries |
| --- | --- | --- | --- | --- | --- | ---: |
| X1-06-004-R0 | 85:94F4 | 416, 800 | X 416 → 415 | 4 → 0 | 7E:0344 | 27 |
| X1-06-004-F0 | 85:94F4 | 416, 800 | X 415 → 416 | 0 → 4 | 7E:0344 | 27 |
| X1-06-004-R1 | 85:94F4 | 416, 800 | X 416 → 415 | 4 → 0 | 7E:03C2 | 15 |
| X1-06-004-F1 | 85:94F4 | 416, 800 | X 415 → 416 | 0 → 4 | 7E:03C2 | 15 |
| X1-06-033-R0 | 85:95D5 | 2816, 624 | X 2816 → 2815 | 1 → 4 | 7E:0344 | 27 |
| X1-06-033-F0 | 85:95D5 | 2816, 624 | X 2815 → 2816 | 4 → 1 | 7E:03C2 | 15 |
| X1-06-033-R1 | 85:95D5 | 2816, 624 | X 2816 → 2815 | 1 → 4 | 7E:03C2 | 15 |
| X1-06-033-F1 | 85:95D5 | 2816, 624 | X 2815 → 2816 | 4 → 1 | 7E:03C2 | 15 |
| X1-09-044-R0 | 85:9E3C | 2432, 1376 | X 2432 → 2431 | 4 → 1 | 7E:0382 | 15 |
| X1-09-044-F0 | 85:9E3C | 2432, 1376 | X 2431 → 2432 | 1 → 4 | 7E:0382 | 15 |
| X1-09-050-R0 | 85:9E6B | 3088, 1376 | X 3088 → 3087 | 2 → 4 | 7E:0382 | 15 |
| X2-03-013-R0 | 29:DE65 | 400, 960 | Y 960 → 959 | 9 → 8 | 7E:0382 | 29 |
| X2-03-022-R0 | 29:DEA7 | 480, 768 | Y 768 → 767 | 8 → 1 | 7E:0312 | 21 |
| X2-03-022-F0 | 29:DEA7 | 480, 768 | Y 767 → 768 | 1 → 8 | 7E:0312 | 80 |
| X2-03-024-R0 | 29:DEB7 | 544, 640 | Y 640 → 639 | 1 → 7 | 7E:0312 | 80 |
| X2-03-024-F0 | 29:DEB7 | 544, 640 | Y 639 → 640 | 7 → 1 | 7E:0312 | 21 |
| X2-03-028-R0 | 29:DED5 | 608, 512 | Y 512 → 511 | 7 → 0 | 7E:0312 | 51 |
| X2-03-028-F0 | 29:DED5 | 608, 512 | Y 511 → 512 | 0 → 7 | 7E:0312 | 81 |
| X2-03-044-R0 | 29:DF4B | 896, 1536 | Y 1536 → 1535 | 4 → 9 | 7E:0312 | 51 |
| X2-03-044-F0 | 29:DF4B | 896, 1536 | Y 1535 → 1536 | 9 → 4 | 7E:0312 | 51 |
| X2-03-059-R0 | 29:DFBC | 1152, 1536 | Y 1536 → 1535 | 4 → 9 | 7E:0312 | 51 |
| X2-03-059-F0 | 29:DFBC | 1152, 1536 | Y 1535 → 1536 | 9 → 4 | 7E:0312 | 51 |
| X2-03-070-R0 | 29:E00E | 1408, 1536 | Y 1536 → 1535 | 4 → 9 | 7E:0312 | 51 |
| X2-03-070-F0 | 29:E00E | 1408, 1536 | Y 1535 → 1536 | 9 → 4 | 7E:0312 | 51 |
| X2-03-088-R0 | 29:E095 | 2048, 1408 | X 2048 → 2047 | 2 → 4 | 7E:03C2 | 15 |
| X2-03-089-R0 | 29:E09C | 2048, 1664 | X 2048 → 2047 | 2 → 4 | 7E:03C2 | 15 |
| X2-05-049-R0 | 29:E713 | 3712, 512 | Y 512 → 511 | 4 → 0 | 7E:038E | 18 |
| X2-05-049-F0 | 29:E713 | 3712, 512 | Y 511 → 512 | 0 → 4 | 7E:038E | 18 |
| X2-05-051-R0 | 29:E721 | 3712, 2048 | Y 2048 → 2047 | 5 → 4 | 7E:0322 | 26 |
| X3-00-091-R0 | 3C:D118 | 6672, 320 | X 6672 → 6671 | 7 → 6 | 7E:0302 | 3 |
| X3-01-039-R0 | 3C:D284 | 2688, 1408 | X 2688 → 2687 | 1 → 0 | 7E:03A2 | 15 |
| X3-01-046-R0 | 3C:D2BA | 2944, 1408 | X 2944 → 2943 | 2 → 1 | 7E:0382 | 30 |
| X3-01-078-R0 | 3C:D3AB | 5376, 1408 | X 5376 → 5375 | 5 → 4 | 7E:0322 | 30 |
| X3-01-093-R0 | 3C:D41C | 6192, 1296 | X 6192 → 6191 | 7 → 6 | 7E:0382 | 54 |
| X3-03-073-F0 | 3C:DAE2 | 4480, 1504 | Y 1503 → 1504 | 4 → 3 | 7E:03C2 | 5 |
| X3-04-089-R0 | 3C:DF27 | 4096, 1408 | X 4096 → 4095 | 3 → 2 | 7E:036E | 7 |
| X3-06-097-R0 | 3C:E79B | 5120, 2688 | X 5120 → 5119 | 3 → 2 | 7E:0322 | 15 |
| X3-06-100-R0 | 3C:E7B2 | 5248, 2560 | Y 2560 → 2559 | 3 → 2 | 7E:0322 | 15 |
| X3-06-110-R0 | 3C:E7FF | 5664, 2688 | X 5664 → 5663 | 4 → 3 | 7E:0362 | 15 |
| X3-07-104-R0 | 3C:EB8F | 4736, 1408 | X 4736 → 4735 | 1 → 3 | 7E:0382 | 15 |
| X3-07-131-R0 | 3C:EC58 | 5760, 384 | X 5760 → 5759 | 4 → 1 | 7E:03A2 | 14 |

Case IDs contain the game, hexadecimal stage, decimal placement index, direction F (forward) or R (reverse), and inventory 0 (ordinary) or 1 (alternate). For X1 stage $04 the alternate requires Shotgun Ice. Stage $06 uses Storm Tornado. Only X1 tries both inventory settings. The paired control runs X2 stage $02 (Wire Sponge) and X3 stage $05 (Volt Catfish) show no difference on any of their tested marker crossings.

For **X1-06-004-F0**, the player crosses X=416 at Y=800. The marker at $85:94F4 selects four after zero. Without Storm Tornado, both selectors point to $86:A38D. Its sole transfer updates row seven. Package selector four also differs in retained entries beginning at $7E:0344. Verify the actual approach and animation phase before treating a snapshot difference as a screen defect.

## ROM evidence

All file offsets use headerless images. The three JSON files list the measured selectors, placement and checkpoint addresses, programs, ordered sources, destinations and SHA-256 receipts. Aliased selector words and shared source rows count once per game. Other inventories may already cover some of these bytes.

| Game | USA SHA-1 | Root | Stage words | Selector words | Lists | Directory bytes | List bytes | Source bytes |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](../native-code/x1/x1-service-80b4f3.md) | `449a00631208fbcc8d58209e66d0d488674b7fb1` | 86:A260 | 13 | 56 | 50 | 138 | 616 | 4000 |
| [X2](../native-code/x2/x2-dynamic-trigger.md) | `637079014421563283cded6aeaa0604597b2e33c` | 06:9DD1 | 13 | 62 | 62 | 150 | 748 | 4448 |
| [X3](../native-code/x3/x3-shared-00b67a.md) | `b226f7ec59283b05c1e276e2f433893f45027cac` | 06:A172 | 15 | 60 | 60 | 150 | 648 | 4224 |

Each type 2 ID $17 or $1A uses the player’s X or Y. Admission on equality establishes the nonnegative side. A coordinate one unit less than the marker selects the high parameter nibble. Staying there does nothing. Returning to equality selects the low nibble. The probes use the full ordinary event scans and verify the effective data reads, including the overlap of consecutive word loads in each three-byte transfer entry.

| Game | Event scan | Checkpoint selection | Palette JSR | Requests from checkpoints | All requests | 32-byte copies | Package bindings |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| X1 | 80:D3B1 | 80:9DB4 to 80:9DD0 exclusive | 80:9E72 | 50 | 128 | 433 | 610 |
| X2 | 00:D05E | 00:9D6E to 00:9D95 exclusive | 00:9F2A | 63 | 180 | 563 | 587 |
| X3 | 00:DB5D | 00:A1D0 to 00:A201 exclusive | 00:A2E6 | 53 | 151 | 454 | 634 |

Checkpoint trials run the [record lookup](../native-checkpoints/README.md), then resume at the stage palette JSR after intervening resource waits. X2 also has a selector five witness for [CF-0](../native-code/x2/x2-shared-07a3c4.md). Execute $07:935D to before $07:9362 and resume at $07:9377 with stage zero. This isolates the separate resource request.

The service works with D zero and M16/X16. It adds two offsets to the same directory base. X1 adds ten to the selector byte displacement when the applicable inventory word has bit 14 set. X2 and X3 unconditionally skip the adjacent adjustment. Source banks are $85, $05 and $0C. After each copy DBR returns to $86, $06 or $06 respectively. An entry with source $FFFF ends the list. The service increments the word at $00A1 even for an empty list or unchanged selector. Downstream consumers may inspect its two bytes separately.

X2 stage $0B selector two writes row two twice. The last write wins. X3 stage $04 checkpoint selector seven and stage $05 selector one both use $06:A1D4. No measured path selects the words at $06:A1D8, $06:A204 or $06:A20C. The final word is $FFFF and was never followed as an offset.

## Package comparison and limits

[MMXCore.LoadPaletteDynamic](../../../MegaEDXCore/MegaEDX/MMXCore.cs) processes selectors from zero through the requested index. [The exporter](../../../ROMExporter/MegaEDX/MMXCoreLoader.cs) builds the X1 alternate using a five-word displacement. [ChangeDynamicPropertyTrigger](../../../XSharp/Engine/Entities/Triggers/ChangeDynamicPropertyTrigger.cs) assigns the requested value. [SetPackageResources](../../../XSharp/Engine/BaseEngine.cs) can skip an unchanged state. [SelectGraphics](../../../XSharp/Engine/IO/JsonLevelLoader.cs) binds the selected layer pair. The comparison uses committed package snapshots and native instructions. It does not run the managed dispatcher or display pipeline.

Every object and background combination for a given package selector and inventory has the same lower 128 palette entries on both layers. The manifest chooses the lowest common object and background pair for each transition. To reproduce the digest, encode the 128 packed ToRgba values as little-endian unsigned 32-bit integers and compute SHA-256. Each row’s index zero is projected to transparent zero. This omits the hardware backdrop, bit 15, animation overlays and sprite palettes. No color data is emitted.

The API `transition_cases(game, image)` also returns matching controls. The command `python -B tools/parity/native_stage_palettes.py` checks all three games. Use `--write` to regenerate the reports with the same local images and level packages.
