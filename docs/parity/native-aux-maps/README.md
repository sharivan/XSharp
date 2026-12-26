# Auxiliary map descriptors

The X1 camera reader accounts for **2,672 additional ROM bytes** beyond the [stage layout inventory](../native-layouts/README.md). Four descriptors depend on the armor test in the weapon demonstration. The other descriptors occur in the unmodified grids. Selector numbers, map IDs and addresses are hexadecimal. Coordinates, counts and lengths are decimal.

[Machine-readable checks and SHA-256 receipts](x1.json) · [Source](../../../tools/parity/native_aux_maps.py) · [Tests](../../../tools/parity/test_native_aux_maps.py)

## Additional source ranges

| SNES | Headerless file | Bytes | Records |
| --- | --- | ---: | ---: |
| 95:B230 | 0AB230 | 1344 | 168 |
| 98:FCC0 | 0C7CC0 | 448 | 56 |
| 99:E418 | 0CE418 | 800 | 100 |
| 99:E740 | 0CE740 | 80 | 10 |

ID $64 at $99:E738 has no reader in these runs. Its eight bytes stay outside the receipts. A repeated ID or mirror address earns no second credit. The collision pointer and unselected cells beyond the measured descriptors are outside this inventory.

## Weapon demonstration

In [the new-weapon scene](../native-code/x1/x1-shared-80abb0.md), $80:AC1E temporarily adds $1A to stage one. After the two layers load and $1F7A returns to one, $80:AC35 checks bit one of $1F99. The set path replaces two pairs of foreground map words. Both trials run the real $80:ACBA action and both camera passes with zero held input.

| Scene word | Visit | Foreground camera | ID clear → set | Descriptor clear → set |
| --- | ---: | --- | --- | --- |
| 7E:2556 | 76 | 176, 256 | 44 → 6A | 99:E638 → 99:E768 |
| 7E:255A | 78 | 208, 256 | 46 → 6B | 99:E648 → 99:E770 |
| 7E:2576 | 76 | 176, 256 | 4E → 68 | 99:E688 → 99:E758 |
| 7E:257A | 78 | 208, 256 | 50 → 69 | 99:E698 → 99:E760 |

Visit one starts in substate zero with D=$0E68. Both paths reach substate $0A on visit 82. Foreground columns start at camera X plus 256 while the background operation holds $1F27 nonzero. Ending that operation early would skip the observed reads. Each visit starts with an empty transfer queue. Calls to $80:D3F3, $80:D35B, $80:D2D3, $80:D450 and $80:D585 are isolated. The measured visits exclude scheduling waits.

## Selector callers and initial reads

At [the loader](../native-code/x1/x1-shared-80bad7.md), D is zero, DBR is $86 and both widths are eight bits. The trial uses stage one for the temporary selectors. The $0D input is synthetic. The sites for $23 and $24 are in [the opening scene](../native-code/x1/x1-shared-80a676.md). The first column names one representative per distinct nine-pointer row.

| Selector | Start | Layer | Map base | Placed IDs | Required columns | Initial camera | Initial distinct IDs |
| --- | --- | --- | --- | ---: | ---: | --- | ---: |
| 0D | 80:9E00 | FG | 98:E398 | 635 | 1 | — | — |
| 0D | 80:9E00 | BG | 98:8000 | 143 | 1 | — | — |
| 0E | 80:961E | FG | 98:FCC0 | 33 | 32 | 0, 0 | 1 |
| 0E | 80:961E | BG | 98:FCC0 | 24 | 32 | 0, 512 | 1 |
| 1B | 80:AC1E | FG | 99:E418 | 103 | 48 | 0, 0 | 1 |
| 1B | 80:AC1E | BG | 99:E418 | 22 | 48 | 0, 512 | 1 |
| 23 | 80:A6A4 | FG | 99:E418 | 63 | 32 | 256, 0 | 63 |
| 23 | 80:A6A4 | BG | 99:E418 | 22 | 48 | 0, 0 | 1 |
| 24 | 80:A895 | FG | 95:B230 | 168 | 224 | 0, 0 | 3 |
| 24 | 80:A895 | BG | 99:E418 | 22 | 48 | — | — |

For the initial preload, each [real layer builder](../native-code/x1/x1-service-80b58d.md) reads 16 descending rows of 18 cells. The grid outside the stored rectangle is initially zero. The fixture drains the transfer queue at $80:8100. $80:A8AA calls only the foreground builder for selector $24. The background pointer is installed, but that initial pass does not use it.

## Column checks

The required 514 column tests include one per layer for $0D because all its descriptors already belong to ordinary layouts. The extended mode checks all 1,536 columns across the ten layers, using the first placement of each distinct scene. These synthetic camera positions test the reader independently of normal scrolling limits.

The [camera gate](../native-code/x1/x1-service-80b5e6.md) at $80:DE15 or $80:DF0A enters with D=$1E48 or $1E88, M16/X8, DBR=$86 and previous X eight pixels greater than current X. Matching Y prevents a row update. The shared body resolves the scene via $7E:E800 or $7E:EC00, then a map word at $7E:2000 or $7E:A600 plus 512 × scene and the cell displacement. Multiplying by eight addresses the descriptor through $0B95 or $0B98. Loads at $80:B72B, $80:B735, $80:B741 and $80:B74B must read all eight bytes in order. The test also checks the two interleaved 64-byte payloads, destination words, cursor $0088 and restored widths and banks. No transfer to a display device is assumed.

## Managed pointer comparison

[MMXCore.LoadBackground](../../../MegaEDXCore/MegaEDX/MMXCore.cs) updates layout, scene and block pointers but retains the foreground pMaps. Both the [compatibility loader](../../../XSharp.RomCompatibility/MMXCoreLoader.cs) and [exporter](../../../ROMExporter/MegaEDX/MMXCoreLoader.cs) use that field. Compare the eight-byte records for IDs placed by both layers. Count every occurrence in the background grid, including repeated scenes. The first witness uses top-to-bottom, left-to-right order.

| Selector | Differing IDs / compared | BG-only IDs omitted | Differing positions / compared | First pixel origin | ID | Native → retained |
| --- | ---: | ---: | ---: | --- | --- | --- |
| 0D | 104 / 105 | 38 | 9275 / 26491 | 2560, 0 | 154 | 98:8AA0 → 98:EE38 |
| 24 | 21 / 22 | 0 | 215 / 1024 | 0, 256 | 001 | 99:E420 → 95:B238 |

This is a source-level comparison with native descriptor reads. A managed call to one of these raw rows and a visible background difference remain unverified.

## Scope across revisions

The comparison starts after ordinary stage and variant rows in the layout inventory. Exact nine-pointer aliases are grouped before expansion. The X2 header failures stay unresolved. X3 stages and variants already cover every distinct supported row. Only X1 gains byte receipts.

| Game | USA SHA-1 | Distinct auxiliary rows | Aliases | Rejected | Placed descriptors | Already credited |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| X1 | `449a00631208fbcc8d58209e66d0d488674b7fb1` | 5 | 19 | 0 | 1108 | 778 |
| X2 | `637079014421563283cded6aeaa0604597b2e33c` | 2 | 12 | 10 | 1140 | 1140 |
| X3 | `b226f7ec59283b05c1e276e2f433893f45027cac` | 0 | 20 | 0 | 0 | 0 |

The table counts descriptors before the separate four-cell substitution. These are ROM read receipts. They leave full scene timing and behavior parity open.

Run `python -B tools/parity/native_aux_maps.py` with the three approved images configured. Add `--execute-all` for every $0D column or `--write` to regenerate the reports.
