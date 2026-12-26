# Armor masks from inventory to pause-menu lookup

The [measurements](masks.json) cover 16 low nibbles in each profile through two session paths. The input columns use the existing capture recipe. The output columns are observations from the original managed methods. This measures the menu index before rendering.

| Profile | WRAM | Named part mismatches | Equipment index changes | Legacy index changes |
| --- | --- | ---: | ---: | ---: |
| X1 | `$1F99` | 0 | 12 | 12 |
| X2 | `$1FD0` | 0 | 12 | 12 |
| X3 | `$1FD1` | 0 | 12 | 12 |

## Reading the table

`BizHawkStart.DecodeArmor` receives the low nibble with the chip argument zero. The four named part flags appear in the order helmet, arms, body, legs. The comparison reconstructs the nibble using weights 1, 2, 4 and 8. The numeric `ArmorParts` enum is printed separately. The test assigns `ArmorEquipment` to the decoded loadout, then assigns `Armor` to its parts, which clears the loadout. Each case invokes `BaseEngine.GetNativePauseView` on the same device-free level-test fixture. The table shows hexadecimal indexes.

The [X2 control study](../native-code/x2/x2-shared-00c4ec.md) isolated the conversion. The [award routine](../native-code/x2/x2-shared-00a896.md) exercises the native piece order. See also the [X1 inventory flag check](../native-code/x1/x1-shared-80a1ca.md) and the [X3 inventory fields](../native-code/x3/x3-shared-0384b1.md).

`capture_pause_menu.armor_probe` uses the same number for the WRAM assignment and capture name. `tools/PauseMenuExtractor/Program.cs` keeps the mask in the package key. `SnesMenuPackage.ArmorObjects` reads that key directly. X1 and X3 pass the view index to this function. X2 precomputes projections and selects `ArmorMask × 8 + visibleParts`. An index mismatch alone cannot prove that any two displayed images differ.

## X1

| Native | Helmet | Arms | Body | Legs | Enum | Equipment | Legacy |
| --- | ---: | ---: | ---: | ---: | --- | --- | --- |
| 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |
| 1 | 1 | 0 | 0 | 0 | 1 | 8 | 8 |
| 2 | 0 | 1 | 0 | 0 | 4 | 4 | 4 |
| 3 | 1 | 1 | 0 | 0 | 5 | C | C |
| 4 | 0 | 0 | 1 | 0 | 2 | 2 | 2 |
| 5 | 1 | 0 | 1 | 0 | 3 | A | A |
| 6 | 0 | 1 | 1 | 0 | 6 | 6 | 6 |
| 7 | 1 | 1 | 1 | 0 | 7 | E | E |
| 8 | 0 | 0 | 0 | 1 | 8 | 1 | 1 |
| 9 | 1 | 0 | 0 | 1 | 9 | 9 | 9 |
| A | 0 | 1 | 0 | 1 | C | 5 | 5 |
| B | 1 | 1 | 0 | 1 | D | D | D |
| C | 0 | 0 | 1 | 1 | A | 3 | 3 |
| D | 1 | 0 | 1 | 1 | B | B | B |
| E | 0 | 1 | 1 | 1 | E | 7 | 7 |
| F | 1 | 1 | 1 | 1 | F | F | F |

## X2

| Native | Helmet | Arms | Body | Legs | Enum | Equipment | Legacy |
| --- | ---: | ---: | ---: | ---: | --- | --- | --- |
| 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |
| 1 | 1 | 0 | 0 | 0 | 1 | 8 | 8 |
| 2 | 0 | 1 | 0 | 0 | 4 | 4 | 4 |
| 3 | 1 | 1 | 0 | 0 | 5 | C | C |
| 4 | 0 | 0 | 1 | 0 | 2 | 2 | 2 |
| 5 | 1 | 0 | 1 | 0 | 3 | A | A |
| 6 | 0 | 1 | 1 | 0 | 6 | 6 | 6 |
| 7 | 1 | 1 | 1 | 0 | 7 | E | E |
| 8 | 0 | 0 | 0 | 1 | 8 | 1 | 1 |
| 9 | 1 | 0 | 0 | 1 | 9 | 9 | 9 |
| A | 0 | 1 | 0 | 1 | C | 5 | 5 |
| B | 1 | 1 | 0 | 1 | D | D | D |
| C | 0 | 0 | 1 | 1 | A | 3 | 3 |
| D | 1 | 0 | 1 | 1 | B | B | B |
| E | 0 | 1 | 1 | 1 | E | 7 | 7 |
| F | 1 | 1 | 1 | 1 | F | F | F |

## X3

| Native | Helmet | Arms | Body | Legs | Enum | Equipment | Legacy |
| --- | ---: | ---: | ---: | ---: | --- | --- | --- |
| 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |
| 1 | 1 | 0 | 0 | 0 | 1 | 8 | 8 |
| 2 | 0 | 1 | 0 | 0 | 4 | 4 | 4 |
| 3 | 1 | 1 | 0 | 0 | 5 | C | C |
| 4 | 0 | 0 | 1 | 0 | 2 | 2 | 2 |
| 5 | 1 | 0 | 1 | 0 | 3 | A | A |
| 6 | 0 | 1 | 1 | 0 | 6 | 6 | 6 |
| 7 | 1 | 1 | 1 | 0 | 7 | E | E |
| 8 | 0 | 0 | 0 | 1 | 8 | 1 | 1 |
| 9 | 1 | 0 | 0 | 1 | 9 | 9 | 9 |
| A | 0 | 1 | 0 | 1 | C | 5 | 5 |
| B | 1 | 1 | 0 | 1 | D | D | D |
| C | 0 | 0 | 1 | 1 | A | 3 | 3 |
| D | 1 | 0 | 1 | 1 | B | B | B |
| E | 0 | 1 | 1 | 1 | E | 7 | 7 |
| F | 1 | 1 | 1 | 1 | F | F | F |

## Verification

Run `python -B tools/parity/native_pause_armor.py` to validate the observations and mask naming contract. Add `--compare-managed` to measure the current code with .NET 9 and the existing test packages. The temporary project excludes graphics, ROMs and other assets. No new capture or gameplay scene is required. Use `--compare-managed --write` after reviewing a change. A correction should preserve part decoding and compare the menu index for every subset. Tests that supply `ArmorMask` to the raster directly skip the inventory-to-view conversion.
