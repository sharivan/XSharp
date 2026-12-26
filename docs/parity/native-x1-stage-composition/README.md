# X1 water and power-plant windows

USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. The [trace summaries](x1.json) link the [source events](../native-placements/README.md) to CPU register writes, OAM and selected five-bit color calculations. Bus labels, register values, stages, object IDs and BGR555 words are hexadecimal. Coordinates, visit numbers and event indices are decimal.

**Evidence boundary.** The CPU executes the cartridge instructions. The colors below are projections for opaque samples at full brightness. They assume the stated pixel wins priority against other scenery. No emulator frame or Windows render was measured here. The model takes image row zero as PPU line one, the OAM Y byte as the top output row and the first HDMA transfer as the interval for row zero. Verify that alignment on a live view before treating an offset of one row as an engine error.

## Which control changes the picture?

The mask columns give TM, TS, CGWSEL and CGADSUB in that order. A controller may change these again after a crossing. This inventory covers the listed event families.

| Stage | Trigger | Masks | Observed role |
| --- | --- | --- | --- |
| 00 | Type 1 ID 19, events 0, 53, 86 | Intro branch | Creates the [highway controller](../native-code/x1/x1-event-11.md) through $82:F0D2. |
| 01 | Type 1 ID 19, events 2, 29, 63 | 17 13 02 7F | Sets up the BG3 water map and allocates type 2 ID 10. |
| 02 | Type 2 ID 04, events 50 and 64 | 13 10 02 4B | [Foreground blend](../native-code/x1/x1-event-04.md). Crossing to X=5184 enables it. X=6976 restores 17 00 00 00. Moving back across each marker reverses the action. |
| 06 | Type 2 ID 10, events 56 and 58 | Unchanged | Updates BG3 scroll. The scroll routine alone leaves the map, palette and math settings untouched. |
| 06 | Type 2 ID 21, events 2 and 45 | 17 00 00 AF, then 17 00 20 AF | Powered lights with the ordinary $17 main mask and a color window. |
| 0B | Camera event 42, then crossing event 59 | 17 15 02 7F | [Region 09](../native-code/x1/x1-event-00.md) sets these masks in X [1664,1712), Y [656,704). X=2816 disables them on a forward crossing. The sub-screen selection differs from stage 01. |

The 16 physical streams have no type 2 ID 08 marker. The [other BG3 window](../native-code/x1/x1-event-08.md) therefore has no direct placement witness here. A palette change, a wet collision flag or a shared operation byte alone does not identify the water map.

## Stage 01 water

The small-effect scanner at $80:D35B enters $82:F033 with M8/X8, DBR $86 and D on an admitted $20-byte record. At nonzero stage, a matching event ID 10 aborts before video setup. On a fresh request, $82:F04B prepares the display before trying to allocate. A full logical pool keeps the map and color changes without creating a scroll follower. Success calls [$82:FCA9](../native-code/x1/x1-event-10.md) immediately. The ordinary $80:D3B1 scan reaches it again on the same pass.

1. $80:88EC sets BGMODE 09, BG3SC 0A and BG34NBA 00. The [$80:8B90](../native-code/x1/x1-shared-808b90.md) selector-one pass makes tile zero transparent and all 64 samples of tile two index one in 2 bpp.
2. The ordinary [$80:83D9 publisher](../native-code/x1/x1-shared-808a45.md) requests OAM, then the 512-byte CGRAM copy. The [$80:82C8 clear](../native-code/x1/x1-service-8082c8.md) uses fixed zero at $00:FFB0 for VRAM words $0800..0FFF. The queued transfer then writes 1,088 copies of $2002 from $7F:D000 to words $0BC0..0FFF. The 32×64 BG3 map switches from tile zero to high-priority tile two at row 30, or source Y=240.
3. CGRAM index 01 changes from $412B to $5565 at $82:F0A7..F0AE. The five [stage palette groups](../native-stage-palettes/README.md) leave this word alone. The water operand is RGB5 (5,11,21).
4. The [ID 27 oscillator](../native-code/x1/x1-pool-f3cf-27.md) at events 1 and 28 uses HDMA channel 5 for **BG2** VOFS $2110. The water scroll reaches **BG3** VOFS $2112 through the low and high bytes of $00BE.

The event computes a 16-bit camera Y difference against $1F2D, then subtracts 176 and clamps to 0..256. Only the low byte of $1F2D is reset. A retained $01 in $1F2E therefore shifts the result by another 256 before clamping. The normal path branches past the candidate animation at $82:FCE6. The initial count 48 remains unchanged. For a zero adjustment the tests cover all 513 camera heights from 0 through 512. The projected first tinted row is the first y in 0..223 where y+1+BG3VOFS reaches 240.

| Camera Y | BG3VOFS | First tinted row |
| ---: | ---: | ---: |
| 0 | 0 | none |
| 176 | 0 | none |
| 191 | 15 | none |
| 192 | 16 | 223 |
| 256 | 80 | 159 |
| 287 | 111 | 128 |
| 328 | 152 | 87 |
| 414 | 238 | 1 |
| 415 | 239 | 0 |
| 431 | 255 | 0 |
| 432 | 256 | 0 |
| 512 | 256 | 0 |

Checkpoint zero starts at (16,287) with BG2 Y=591. The test cameras below use X=176 and the same first resource group. Type 3 event 3 is [Amenhopper](../native-code/x1/x1-actor-amenhopper.md) at (304,411). Its first frame in group 2E has pointer $AF:BA17, +$17=85, +$0F=00 and 16 ticks. $80:D585 submits slot 16, name $72 and attributes $28. The [HP gauge](../native-code/x1/x1-shared-80d902.md) supplies OAM slot 0 at (8,80), name $86 and attributes $34. Its size is 16×16. The actor sample uses resource $2C from object group zero. The gauge uses resource $0A from [$80:B301](../native-stage-jobs/x1.md) and the $82:8000 palette call with X=$20, Y=$1C. The report includes the selected tile word and local offsets.

High-priority BG3 in mode 09 supplies the main pixel at and below the edge. An opaque sprite that wins on the sub-screen then contributes to the per-channel sum divided by two, rounded down before RGB expansion. An OBJ palette 0..3 exemption applies to a main-screen object. The covered gauge instead supplies a secondary operand. Test both sides at the same palette index before adding any HUD exception.

| Camera Y | OAM | Pixel | Main | CGRAM | OBJ | Projected |
| ---: | ---: | --- | --- | --- | --- | --- |
| 256 | 16 | 125,158 | OBJ | CF | 20A5 | 20A5 |
| 256 | 16 | 125,159 | BG3 | CF | 20A5 | 3905 |
| 256 | 16 | 125,160 | BG3 | CF | 20A5 | 3905 |
| 287 | 16 | 125,127 | OBJ | CF | 20A5 | 20A5 |
| 287 | 16 | 125,128 | BG3 | CF | 20A5 | 3905 |
| 287 | 16 | 125,129 | BG3 | CF | 20A5 | 3905 |
| 328 | 0 | 10,86 | OBJ | A1 | 7FFF | 7FFF |
| 328 | 0 | 10,87 | BG3 | A1 | 7FFF | 6AB2 |

## Stage 06 powered sections

With bit 6 of $1F90 clear, [event 21](../native-code/x1/x1-event-21.md) requests effect 3A. $87:F61C sets W12SEL=W34SEL=0, WOBJSEL=A0, both window logic registers to zero and TMW=TSW=0. The result is an OR of two inclusive **color** windows. No BG or OBJ is individually hidden by the windows. The prepared main mask $17 enables BG1, BG2, BG3 and OBJ in mode 1. The sub-screen is empty. CGADSUB=$AF selects full fixed-color subtraction for BG1..4 and the backdrop, leaving the OBJ bit clear. BG4 is absent in this mode.

The two powered intervals use player X [1256,2561) and [6199,6912). The fixtures keep the player inside for 48 visits to $87:F5FF. Calls 46 and 47 publish level 22. Call 48 clamps the counter at 23 without publishing another level. The display writes $36, $56 and $96 through COLDATA, removing 22 from each selected five-bit component outside the light and saturating at zero.

The [Hotarion controller](../native-code/x1/x1-actor-hotarion.md) at $87:A45F runs via the ordinary $80:D500 slot loop. A left-moving body enters at relative X in [-32,223], a right-moving body at [32,287]. In separate tests X=224 or 31 delays activation by one additional visit. A successful first visit enables HDMA but the color math still applies everywhere. $87:A740 selects CGWSEL=$20 on the next visit, suppressing subtraction inside either window. The following active visit rebuilds the contour. The publisher is run once after each body sweep.

Event 24 has world position (1526,568). The paired trial admits events 86 and 87 at (6637,878) and (6808,880), in slots $0E68 and $0EA8. Player X is camera left plus 128 and player Y is camera top plus 32. The intervals below are the observed left and right boundary bytes for one zero-based HDMA row. The JSON includes digests over all 225 interleaved edge pairs per channel pair. Only 224 rows are projected.

| Camera | Visit | Body X | Image +$17 | HDMAEN | CGWSEL | Row | Window 1 | Window 2 |
| --- | ---: | --- | --- | --- | --- | ---: | --- | --- |
| 1303,512 | 1 | 223 | 80 | C0 | 00 | 56 | 235..255 | off |
| 1303,512 | 2 | 217 | 80 | C0 | 20 | 56 | 235..255 | off |
| 1303,512 | 3 | 211 | 80 | C0 | 20 | 56 | 235..255 | off |
| 1303,512 | 4 | 205 | 81 | C0 | 20 | 56 | 229..255 | off |
| 1494,512 | 1 | 32 | 80 | C0 | 00 | 56 | 0..20 | off |
| 1494,512 | 2 | 38 | 80 | C0 | 20 | 56 | 0..20 | off |
| 1494,512 | 3 | 44 | 80 | C0 | 20 | 56 | 0..20 | off |
| 1494,512 | 4 | 50 | 81 | C0 | 20 | 56 | 0..26 | off |
| 6585,768 | 1 | 52, 223 | 80, 80 | F0 | 00 | 110 | 0..40 | 235..255 |
| 6585,768 | 2 | 58, 217 | 80, 80 | F0 | 20 | 110 | 235..255 | 235..255 |
| 6585,768 | 3 | 64, 211 | 80, 80 | F0 | 20 | 110 | 0..40 | 235..255 |
| 6585,768 | 4 | 70, 205 | 81, 81 | F0 | 20 | 110 | 0..46 | 229..255 |

**Both calls in paired visit 2 copy the last writer's edge values.** The phase two handler does no rasterization. Both pairs read the same scratch planes left by event 87 even though the indirect destinations differ. Reversing the two admitted slots produces two copies of 0..40 instead. Separate rebuilds resume on visit 3. This is an ordering test with simultaneous admission. Natural traversal could stagger the two activations.

At (1303,512) on visit 2 the image is still $AF:C9B7, +$17=80 and marker +$0F=00. OAM entry 16 at (207,47), tile 00, attributes 29, uses resource 55. At (219,56), CGRAM CC gives $737C. As an OBJ it keeps this color outside the protected range. For a backdrop-only test on the same line, use CGRAM 00=$0C40 from the stage palette. It projects to $0000 at X=234 and $0C40 at X=235. Those two inputs isolate the backdrop decision without asserting that either world coordinate exposes the backdrop.

## Comparison and replay

[HighwayLighting](../../../XSharp/Engine/HighwayLighting.cs) applies the plant level to the tile palettes. [HotarionLightMask](../../../XSharp.Enemies.X1/Enemies/Functional/HotarionLightMask.cs) also draws a black alpha layer after the world. This ordering can darken OBJ outside the light and leaves already modified tile colors inside it. Preserve the untouched source for the inside case. Check slot order before combining two masks. [ForegroundBlend](../../../XSharp/Engine/Entities/Logical/ForegroundBlend.cs) implements a five-bit average for two opaque inputs. The separate [sprite path](../../../XSharp/Engine/SnesColorComposition.cs) classifies main-screen OBJ by palette. Test stage 01 with BG3 as the main operand and with a HUD sample on the sub-screen. These comparisons refer to the reviewed source tree.

Run `python -B tools/parity/native_x1_stage_composition.py` to check the report, or append `--write` to regenerate it. Run `python -B tools/parity/test_native_x1_stage_composition.py` for the focused tests. Fixtures seed already admitted slots. They isolate selected palette, animation, display and resource passes, including the existing task boundaries in [object programs](../native-object-programs/README.md). The direct stage loader call is replaced during palette setup and checked separately. The resource workers read the original image privately. No tile data, full palettes, screenshots or movies are exported. Remaining checks include natural slot timing, actual pixel priority, blank sub-screen fallback, interrupts and the displayed scanline at the edge.
