# X1 stage 01 four-column cycle

The four map origins sit **32 pixels above the lower edges** of the undisplaced contact regions. At age 240 the controller writes eight map words, even though none of those writes needs an immediate screen transfer in the fixed-camera replay. Using the contact edges as the origins moves every destination two map rows later.

[Measured states, package checks and address receipts](x1.json) · [Controller and pool dispatch](../native-code/x1/x1-pool-f3cf-16.md) · [Linked child](../native-code/x1/x1-pool-f3cf-1b.md) · [Map consumer](../native-code/x1/x1-service-848000.md)

## Map origin regression

The loop reads center X from $86:DE13 in four-byte steps and map Y from $86:DE23 in two-byte steps. It uses indices 3, 2, 1, 0. At $81:F505 the JSL to $84:8011 retains $002C and $002E. The table compares the first WRAM destination per $0B request with the alternative that uses center Y plus half-height. The actual reads and full ordered writes agree only with the map Y column below.

| Index | Center | Half-height | Map Y | First byte written | Using lower edge |
| ---: | --- | ---: | ---: | --- | --- |
| 3 | (5712, 568) | 120 | 656 | `7E:6D28` | `7E:6D68` |
| 2 | (5296, 560) | 112 | 640 | `7E:6914` | `7E:6954` |
| 1 | (5072, 576) | 128 | 672 | `7E:6758` | `7E:6798` |
| 0 | (4592, 584) | 136 | 688 | `7E:637C` | `7E:63BC` |

The later $84:8000 calls clear the offsets. The test uses the [stage map projection and queue model](../native-map-programs/README.md) for every command and compares the result with the writes from the original CPU. The separate $80:BA09 consumer checks the source, length, mode and VRAM address at each $420B request. It leaves the PPU and transfer timing unmodeled.

| Age | Selectors in order | Map words | Inline queue bytes | DMA starts |
| ---: | --- | ---: | ---: | ---: |
| 240 | 0B 0B 0B 0B | 8 | 0 | 0 |
| 300 | 10 11 12 13 | 116 | 256 | 8 |
| 555 | 0C 0D 0E 0F | 116 | 256 | 8 |

## Reproduction

Use the X1 USA image with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. Load stage 01 through $80:BAD7. The fixture supplies an empty pool and copies event 35 from $85:86BD (file $0286BD) at $80:DD6E with M8/X16, DBR $85, D zero and X=$1928. That writes the activation marker $7E:FAB1. At age 240 the quota replaces the low byte of the slot's +$0C marker pointer. The marker in WRAM stays set throughout.

Set DBR $86, camera (4444,432), player and previous X at 4444, player Y at 512, descriptor $A552, HP 1, seed $1234 and counter $0B9C to the low byte of the age. Issue 559 ordinary pool scans at $80:D35B. The scan sets M8/X8 before each occupied slot, calls $81:F483 (file $00F483) for ID $16 and returns at $80:D37F with D=$1CE8. Age zero includes initialization. This isolated schedule leaves out player movement, other object families, NMI and scheduler skips.

## Delay, palette and contact order

Outside X in [4444,6144) or Y in [0,848), the initialized controller returns at $81:F49D with M16/X8. Inside the window HP zero freezes the clock. Exact HP $80 executes a descending copy of 16 words from $85:D8E0 into $03A0, increments $A1 and returns at $81:F4C1 with M8/X8. HP $81 follows the ordinary route. On an admitted visit $81:F4CC ticks the palette before phase work. Phase 4 also calls $81:F550 before testing expiry.

| Age | Phase after | Remaining | Ticks | Clock | Cursor | Sources written to $03A0 in order |
| ---: | ---: | ---: | ---: | ---: | --- | --- |
| 0 | 0 | 240 | 0 | 6 | 8148 | 85:D920 |
| 239 | 0 | 1 | 1 | 1 | 8148 | none |
| 240 | 2 | 60 | 1 | 4 | 813E | 85:D940, 85:D8E0 |
| 299 | 2 | 1 | 1 | 1 | 813E | none |
| 300 | 4 | 255 | 1 | 6 | 8148 | 85:D900, 85:D920 |
| 301 | 4 | 254 | 2 | 4 | 8148 | none |
| 302 | 4 | 253 | 2 | 2 | 8148 | none |
| 303 | 4 | 252 | 2 | 6 | 814B | 85:D940 |
| 554 | 4 | 1 | 2 | 2 | 8148 | none |
| 555 | 0 | 240 | 2 | 6 | 814B | 85:D940 |
| 556 | 0 | 239 | 1 | 5 | 814B | none |

The replay includes 813 ticks and 143 publications. At ages 240 and 300 the outgoing program writes once before the incoming initialization overwrites it. The test compares all 32 bytes per publication in memory. The $81:F54C control call runs at ages 304 through 544 in steps of 16. At age 555 expiry clears only the low byte at $0BC4. A separate test supplies $FE20 and obtains $FE00.

With the player outside all four columns, 254 active visits issue 1016 contact checks. $84:9C4E and $84:9C59 read byte extents, while $84:9C80 reads the offset word with M16/X16. The 16-byte contact table at $86:DE03 is accounted for separately from the 24 bytes of indexed centers and origins in the controller note.

The isolated active fixtures cover 96 edge cases at zero displacement. With $86:A552, column zero accepts player X 4570 through 4614 and Y 435 through 735 inclusive. Changing to $86:BB38 lowers the maximum Y to 723. A four-pixel strip at each vertical edge marks contact without lifting. A deeper overlap decrements Y by one. The first hit sets $0BE4 and $0BD7 to 1 and 8, clears negative stored vertical speed, preserves positive speed and halves the wrapped 16-bit sum of X and $0BCA. Displacement moves both the collision center and the child origin. It leaves the table of map origins unchanged.

## Allocation and child lifetime

For each candidate the parent offers the child before checking contact. Only a nonempty quota and relative center inside X [−64,320), Y [−64,288) consume the delay. With camera (4992,432) two columns qualify. An initial delay of 1 spawns at (5282,573) and ends at 14. A delay of 2 spawns at (5058,589) and ends at 15. Hitting the first eligible column prevents the second offer. Contact is still possible outside the camera gate.

The controller saves the word at +$20, briefly writes descriptors there and restores it at $81:F5E0. For a parent in $1928 this transiently occupies $1948. When all later records are busy, that sole vacancy cannot satisfy the request. Failure reloads 15, keeps quota 8 and leaves the seed at $1234. An empty pool yields $1968. At the last parent slot $1CE8 the borrowed word falls at $1D08 and is also restored.

A successful request writes local ID $1B, parameter $80 and backlink $1928. Later slots run before the same scan returns. The positions below include that first movement, with stored rates $042D and $0100. Retiring children enter state 4 at Y 431 and free on the next scan. The survivors see parent +$0B equal to $F0, $EF and $EE on ages 555 to 557. All three execute $82:F204 on these visits. At $ED the reset path stops.

| Born | Slot | X | Y | State 4 | Free | X rate after age 555 |
| ---: | --- | ---: | ---: | ---: | ---: | --- |
| 301 | 1968 | 4582 | 602 | 472 | 473 | — |
| 316 | 1988 | 4586 | 639 | 524 | 525 | — |
| 331 | 19A8 | 4584 | 607 | 507 | 508 | — |
| 346 | 19C8 | 4581 | 638 | 553 | 554 | — |
| 361 | 19E8 | 4587 | 633 | — | — | FE38 |
| 376 | 1A08 | 4585 | 602 | 547 | 548 | — |
| 391 | 1A28 | 4587 | 611 | — | — | FE38 |
| 406 | 1A48 | 4580 | 628 | — | — | 01C8 |

## XSharp and other titles

X1/01.xlevel retains the original event in events/native.json. The package check found no entity at (4544,656) and neither palette-00 nor palette-01. [MMXCoreLoader](../../../ROMExporter/MegaEDX/MMXCoreLoader.cs) handles different type 1 placements. [LevelWriter](../../../ROMExporter/LevelWriter.Animations.cs) selects the common palette branch on $33. The $16 HoverPlatform route in [BaseEngine](../../../XSharp/Engine/BaseEngine.cs) belongs to type 3. These checks found no implementation using the old map formula. A port can use these tests to distinguish map origins, contact centers and displacement, then verify the borrowed header against [FindFreeX1SmallEffectSlot](../../../XSharp/Engine/X1SmallEffectSlots.cs). A managed runtime comparison and live frame capture remain open.

The same local number identifies [Pararoid S-38 effects in X2](../native-code/x2/x2-pool-f653-16.md) and [Vile lift projectiles in X3](../native-code/x3/x3-pool-f8d8-16.md). The timing and coordinates above apply to the X1 event only.

Run `python -B tools/parity/native_x1_stage01_columns.py` to check this report. Add `--write` to regenerate. Run `python -B tools/parity/test_native_x1_stage01_columns.py` for the boundary regressions.
