# Palette cycles in small effect $33

The original CPU runs every reviewed selector, with each first write and eligible tick checked against the instruction stream. A separate actor pass checks the initial gate for every [placed $33](../native-placements/README.md). The reports include source addresses, timing and range hashes. Color values stay in memory.

| Game | Events | Raw selectors | Effective selectors | All slots | Distinct headers | Frames | Eligible ticks |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.json) | 28 | 20 | 27 | 30 | 24 | 130 | 8,249 |
| [X2](x2.json) | 123 | 60 | 60 | 75 | 67 | 354 | 3,820 |
| [X3](x3.json) | 189 | 91 | 91 | 104 | 77 | 607 | 5,509 |

Raw selectors come from stage events. Effective selectors include successful alternate weapon branches. Totals for frames and ticks include independent directory trials. The interpreter walks each selector until it re-enters a duration address, including shared tails once per selector. Eight X3 slots stop before any color read. Each nonzero-duration frame also has one paused visit outside these counts.

## During READY

The stage task keeps dispatching small effects while X is absent from the
screen. The checkpoint record already has 16 HP and the coordinates used by
the spatial tests. The allocation visit is numbered zero. The following
164 visits include the final one that releases the banner.

| Stage at checkpoint zero | Visits with at least one color write |
| --- | --- |
| X1/06 | 1 through 161 in steps of 4 |
| X1/05 | Every visit from 1 through 164 |
| X2/03 | 2, 65, 75, 85, 127, 137, 147 |
| X2/05 | 2 through 164 in steps of 2 |
| X3/01 | 2 through 162 in steps of 16 |
| X3/02 | 2 through 162 in steps of 4 |

X2 and X3 spend the first visit on initialization. In Crab, selector 08
is in range and 09 stays outside. The Sandbox now consults the pending
spawn for camera-placed small effects while the banner is active. This
leaves X unspawned, and dead or zero-health players keep their usual gate.
An imported X1 opening dispatches these effects separately from controllers.

The [Flame Stag tile program](../native-code/x2/x2-actor-02.md) uses
the enemy pool. Neither marker falls inside checkpoint zero's initial
view. As a control, the CPU test reserves a vacant record for the real
02/04 program after allocation. It stays pending across all READY visits.
The first gameplay dispatch initializes it. The out-of-range camera then
causes retirement over two visits. A separate engine case keeps the camera
inside the band and verifies the queued first page with both slot policies.

Run `tools/parity/test_ready_palette_dispatch.py` with the three approved
local inputs and the managed `ReadyScenery` filter. The tests observe
dispatches, transfers and gates. Exact display timing of the Sandbox fade
and the banner in the Windows renderer remains a separate check.

## Paths from the event to the color buffer

| Game | D | DBR | Actor | Initialize | Advance | Copy | Directory | File offset |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| [X1](../native-code/x1/x1-map-animation.md) | `1928` | `86` | `82:F9DA` | `84:8F7D` | `84:8F52` | `84:8FB4` | `85:8022` | `028022` |
| [X2](../native-code/x2/x2-pool-f653-33.md) | `1818` | `06` | `01:F1BB` | `08:C956` | `08:C92B` | `08:C9A1` | `05:8000` | `028000` |
| [X3](../native-code/x3/x3-map-animation.md) | `1818` | `06` | `02:FE6C` | `04:BC2D` | `04:BC02` | `04:BC7E` | `05:8000` | `028000` |

Each event starts after allocation with the first slot clear. M8/X16, D zero and DBR set to the event bank permit the copy from ($18),Y. $14 holds the bank-$7E marker offset, $FA02 + 5 × event index. The actor pass uses the bank above, sets D, then dispatches ID $33 with M8/X8. The tests verify the slot coordinates, ID, raw selector, marker and backlink. For the first eligible update, HP is 1 and the player is at the lower bounds. The singleton directory trials use the same dispatch with a synthetic raw selector at stage zero. Camera admission, other slots, worker scheduling and display transfer timing are outside these fixtures.

* **X1.** +$01 changes from zero to one and immediately publishes a frame. During initialization, $1F96 bit 6 adds $0A to the seven stage-$04 events and $1F90 bit 6 adds $0E to the three stage-$06 events. $00D2 = $02 suppresses both changes. The duplicate key and limits still use the original +$0B. Updates require nonzero HP low seven bits. Unsigned player X below the word in $86:E324 retires the slot, X at or above the word in $86:E360 holds it. Both tables use twice the raw selector. An equal ID/selector occupying another slot suppresses admission even with only its phase byte set. Equal program pointers alone do not.
* **X2.** Admission leaves +$01 at 2. The first live player match in the rectangle at $06:EE5B + 8 × selector sets phase 4 and publishes. Each rectangle uses four unsigned words, left inclusive, right exclusive, top inclusive, bottom exclusive. On stage $08, $1F38 blocks the running path before the player check. The first write still occurs with $1F38 and the clock pause both set.
* **X3.** The same phases use $06:DBE1 + 8 × selector. $1F5F bit 7 blocks both waiting and running before rectangle reads. On stage $02, $1FC0 bit 6 controls admission before duplicate suppression. Nine placements require the bit clear, eleven require it set, and three (selectors $54 and $55) pass either way. Rejection writes marker $87. An admitted duplicate would write zero.

### Interpreter contract

The directory word at twice the selected ID points to the header in the same bank. The last reviewed word abuts the lowest header. No local bounds check protects the directory. X1 doubles its single color index byte and copies 16 words. X2 and X3 read a byte offset and a word count. +$0F holds the destination offset from $0300. X2/X3 retain the count at +$18. The first frame loads +$13 from the duration and +$14..15 with the duration address. X1 reads its source in $85, X2 in $05. X3 builds a long pointer with bank $0C in scratch $10..12.

The normal update checks $1F1A in X1 or $1F2C in X2/X3 before DEC +$13. Expiry advances the cursor by three. A 16-bit read masked to the low byte detects a zero command. The next word adds to its own address, modulo 65536. An ordinary frame or jump target is applied in this visit. The trace checks each ROM read in order, including the overlapping command and operand reads. It also checks the ordered word stores in M16/X8 with D temporarily zero, byte increment of $00A1 modulo 256 and return to the caller's D, DBR and P. The interpreter uses PEA and PLB to select the expected banks, so DBR on return is fixed to $86 or $06. These observations cover the shared buffer before any display consumer.

## Selector exceptions and aliases

* X1 $04 and $06 share $85:8174 while their X windows are [0,2032) and [4240,5496). X1 $00 and $01 have empty X windows for $33. Both can run under a different owner, [stage 01 ID $16](../native-code/x1/x1-pool-f3cf-16.md). Selectors $1C and $1D each advance through twelve 255-tick frames then repeat only the last one.
* X2 $05 and $06 share $05:813D with different X limits. The [magnetic field](../native-code/x2/x2-shared-29d2f1.md) allocates $33 with $1C or $1D. The [stage 07 overlay](../native-code/x2/x2-pool-f653-32.md) calls $08:C956 with $21 itself. Those three exported programs have no direct $33 placement.
* **X2 $4A crosses into $49.** With the cursor at $05:857B, the update at elapsed tick 24 reads zero at $05:857E. Adding −30 to $857F yields $8561, the first duration of $49. It keeps $4A's offset $6E and count 4, writing $036E..0375. Starting $49 itself would use offset $8E. At tick 48 the cursor returns to $8561. This is a controlled directory trial with no matching placed or packaged selector.
* **X3 initial zeros.** $3F/$40/$41/$46/$47/$5A/$5B/$5C use six headers. The first duration is zero and the initial pointer is $0C:FFFF. The initialization path bypasses the jump check. Probes stop before $04:BC7E with D = 0, the pointer and count loaded, no color write and no request. No reachability from a placement or subsequent bank-crossing read is assumed.

## Physical coverage

| Game | Event-linked bytes | Other directory bytes | Stopped path bytes | Total |
| --- | ---: | ---: | ---: | ---: |
| X1 | 3,415 | 373 | 0 | 3,788 |
| X2 | 3,367 | 1,910 | 0 | 5,277 |
| X3 | 6,430 | 236 | 110 | 6,776 |

The `ranges` array partitions each physical span by kind (pointer, command, bounds, colors) and evidence. An event links its raw bounds and its effective script. The independent clock probe supplies the extent of subsequent frame and source reads. This does not imply every frame plays during a route. Shared bytes first take event evidence, then independent directory evidence, finally boundary evidence. Boundary spans contain only bounds, pointer and command reads preceding the stop. Use physical union when combining with [stage palettes](../native-stage-palettes/README.md) and [object programs](../native-object-programs/README.md).

## Export and managed checks

| Game | Level program definitions | Distinct packaged IDs | Accepted IDs | Compared frames | Compared ticks |
| --- | ---: | ---: | ---: | ---: | ---: |
| X1 | 27 | 27 | 30 | 130 | 8,249 |
| X2 | 63 | 63 | 74 | 346 | 3,772 |
| X3 | 95 | 91 | 96 | 607 | 5,509 |

The package check joins all 340 placements by origin and program, including stage $0E inside X3 11.xlevel's Vile-alive branch. It checks declared gate policies, alternate programs, weapon conditions, activation rectangles and every packaged duration, loop, color count and word. X1 uses horizontal-only bounds, with the exporter's Y cap of 32767. The two X3 routes contribute their own definitions. IDs in JSON and stage strings are hexadecimal. Counts, indices, color indices, bounds and timings are decimal.

The .NET 9 comparison invokes [NativePalettePrograms.Read and Bounds](../../../ROMExporter/NativePalettePrograms.cs) from the checkout. Bounds agree for all 209 selectors. The reader requires a jump to a previously visited frame and rejects the nine directory exceptions above. None is among the packaged definitions. For the other 200 IDs the comparison checks [PaletteSequenceControl.Advance](../../../XSharpShared/Engine/Levels/PaletteAnimationData.cs) on first publication, a paused visit per frame and every eligible decrement through the first loop. It passes the running flag directly. [PaletteAnimation.cs](../../../XSharp/Engine/Entities/Logical/PaletteAnimation.cs) also depends on scheduling, acquisition, camera entities, duplicate ordering and layer bindings. State outside the shared clock, including X1 mode $02 alternate suppression and X2 stage-$08 suspension, still needs live comparison.

Run `python -B tools/parity/native_palette_cycles.py` to verify the files. Add `--write` to regenerate or `--compare-managed` to rebuild and exercise the C# sources in a temporary project. Run `python -B tools/parity/test_native_palette_cycles.py` for the gate and coverage regressions.
