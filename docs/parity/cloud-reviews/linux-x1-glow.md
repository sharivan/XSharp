# X1 water and Hotarion with the selected stage characters

On stage 01 the first visible water blend is at advance 1020, row 128. In the stage 06 light test, the light survives one image after Hotarion releases its slot. Reading the late contents of a reused buffer displaces 1,610 positions on advance 2824.

## Reproduction

X1 USA 1.0 SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. BizHawk 2.11 Linux, Snes9x, Lua, muted Xvfb, normal speed with clock throttle and no frame skipping. [Per-advance measurements](linux-x1-glow.json) and [validator](../../../tools/parity/linux_x1_glow.py) use 256 × 224 RGB5 pixels with red in the low bits. Coordinates start at zero. Advances count from power on.

The [older controls](linux-x1-light.md#scope-correction) still had introduction job `$1B`. Those runs also used a different core. Use the current stage jobs for stage-specific graphics. The paired experiments do not isolate which difference comes from core selection alone.

Both cold routes write the stage to WRAM `$1F7A` at 909, after the clear and before [stage selection](../../../tools/parity/test_x1_stage_pattern_window.py) at `$80:9952`. Resource lists at `$86:F5FD` and `$86:F61B` yield the following `$98` observations from 916. Checkpoint and variant remain zero.

| Stage | Job | Bytes | Worker complete | Checkpoint gate | Restore | Matching state rows | Images |
| --- | --- | ---: | ---: | ---: | ---: | ---: | --- |
| 01 | `27` | 24,064 | 934 | 935 | 990 | 238 | 1015–1228 |
| 06 | `60` | 19,456 | 930 | 931 | 2550 | 360 | 2590–2910 |

On each observation and its lead-in, check 512 common bytes at VRAM byte `$2000` and the complete selected job at `$2200`. Check both tile planes including partial columns against the resulting character bounds. Compare restored state fields against the cold routes on all 598 rows. Cold WRAM and PNG comparisons cover 9 common samples. Two short controls supply the preceding state and overlap the first two images.

Two runs of the 21 recipes matched on 40 CSV files, 3,997 PNGs, 1,096 memory dumps and 21 receipts. The two main windows cover 535 advances and 30,679,040 output pixels. Every layer control has the same WRAM and VRAM digests as its normal route. Prior color, brightness and scroll come from the preceding WRAM observation. Tile memory comes from the current VRAM observation. Comparisons use background and sprite toggles, with no direct CGRAM or OAM dump on this core.

## Water in stage 01

Advance 1018 leaves forced blank in the previous display state. On 1019 the display level is 2. WRAM `$0302` becomes `$5565`, BG3 Y is 111 and `$C0/$C1/$C9/$CA` contain `17/13/02/7F` hex. VRAM at byte `$1780` is still zero. On 1020 the next 1,088 words from there are `$2002`. Character 2 supplies solid index 1. The first changed row is five advances later than in the mixed-stage test.

Compare the normal image with the same view without BG3. Rows 0–127 agree throughout. All 5,136,384 positions below them change across 209 advances. They match the half sum with the isolated BG3 color. Apply `(component × level + 7) // 15` to each five-bit component **before** mixing. Full intensity begins on 1045. See the upstream [brightness table](https://github.com/TASEmulators/snes9x/blob/21c7dbbab335e6d1c6622c4d909126ab6231531d/globals.cpp#L86-L120), [palette conversion](https://github.com/TASEmulators/snes9x/blob/21c7dbbab335e6d1c6622c4d909126ab6231531d/ppu.cpp#L188-L205) and [green rounding check](linux-x1-pools.md#snes9x-green-conversion).

Removing OBJ changes 8,284 underwater positions across 26 advances starting at 1203. At (126,128) on 1209 the sprite contributes `$6318` and the result is `$5A2E`. On 1214 that pair becomes `$4631` and `$4DCB`. At (128,153) on 1214 the isolated sprite is `$7FFF`, yet the result is `$28A6` with or without OBJ. The full-color backdrop band of the older test is absent. All of these counts use distinguishable colors. Equal colors can conceal overlap.

### Controller and first HDMA transfer

The [CPU probe](../../../tools/parity/native_x1_water_scroll.py) starts with the measured pool, channel inputs and BG2 Y from 1018. With DB `$86`, D `$1948` and eight-bit accumulator and indices it executes `$80:F50E` into `$82:F7C1` for type 1 ID `$27`. Across 210 calls ending at 1228 the 32-byte slot, seven-byte channel at `$0AAF`, 53 staging bytes at `$0B36` and two 36-byte buffers at `$7F:DA1A` and `$7F:DA3E` match on every update without reseeding. See [counter and allocation controls](../../../tools/parity/test_x1_water_scroll.py).

On 1020 the enable mask becomes `$20`. The active list at `$0AE6` agrees with the preceding staged list. Channel 5 writes BG2 VOFS via `$2110`. The first 112 + 57 rows use 591, followed by three groups of 16 and a final seven rows from the wave table. The selected buffer survives each visit unchanged. Offsets span 591–594. The affected positions select identical texels at this camera, so pixels alone cannot prove the wave displacement.

**Open row-addressing question.** On 1020 the first 14 rows are black. After excluding them, the isolated BG2 differs from the ordinary scroll prediction at 30,563 pixels. The arithmetic check uses measured BG2 for this image. The other isolated BG2 images agree with the prediction. In a paired control only `$0AAF` is disabled for this visit and restored before 1021. This leaves 11 black rows and every subsequent row agrees with the scroll prediction. It changes 31,331 isolated BG2 pixels and 15,561 final pixels on 1020. Neither image differs elsewhere in 1018–1024. VRAM and sampled player and camera fields remain equal. At 1022 a single WRAM difference at `$02FD` remains. Raster timing and hardware behavior are open.

## Hotarion in stage 06

The three fixed components at `$CB..CD` rise together from zero to 22 over updates 2685–2728. The first and last visible increments occur at 2686 and 2729. Outside the window, subtract the preceding level from each backdrop and background component with saturation at zero. Inside the inclusive window use the unchanged color. With OBJ removed this accounts for every pixel. Of the positions distinguishable by removing OBJ, 9,288 fall inside and 431,361 outside. Their visible color matches isolated OBJ. At (130,56) and (131,56) on 2797, removing the sprite reveals `$0000` and `$394A` respectively. Both have `$229D` with OBJ.

Mask `$C0` protects 384,290 background positions over 65 images at 2777–2841. Read the current active list at `$0AD2` from the previous staging bytes at `$0B22`. Read the selected indirect edges from the **previous** WRAM image. The left base is `$7F:D1FE` or `$7F:D3FC`. The right base is 255 bytes higher.

### Why one update uses the same buffer twice

The [actor study](../native-code/x1/x1-actor-hotarion.md) and [CPU replay](../../../tools/parity/native_x1_lamp_timing.py) start with the observed allocation after 2766. ID `$37` occupies `$0EA8` at (1526,568), the player is at (1377,655) and the camera at (1249,527). The selector at `$86:A651` is `$55`. The facing lookup through `$82:8299` needs `$7F:8355 = $29`. Each visit first runs `$80:83D9` to publish the channel list, then `$80:D546` with DB `$86`, D `$0EA8` and byte registers. The 64-byte slot, channel controls, edge lists, reservation and buffer region agree across all 75 visits without state correction.

On visit 58 (advance 2824) relative X reaches -65. The ordinary update at `$87:A4A7` is followed by the outside check at `$87:A4AF` and the release path through `$87:A4B9/$A4BC`. There is one movement and two calls through `$87:A69D`. The left selector starts and ends at `$D1FE`. In the [one-pixel control](../../../tools/parity/test_x1_lamp_timing.py), camera X 1248 keeps relative X at −64 and postpones this update to visit 59.

The visible window covers 12,340 positions at 2824 and 11,008 at 2825. At (12,18) the background changes from `$530E` to `$0040`. At (0,20) it changes in the opposite direction. Reading the rewritten edges too soon produces the only membership discrepancy in the series. At 2841 the reservation and slot are clear while 40 positions remain protected on row 42. Pixels 39 and 40 have `$530E` and `$0040`. At 2842 there is no protected region.

## Limits

The stage selection and one-update delay are deliberate WRAM interventions. Replaying the controllers with measured inputs covers the specified fields. Renderer timing on other cores, real hardware, XSharp output and full-scene equivalence remain unverified. Reproduce with two independent private captures using `linux_x1_glow.py`, compare them with `--repeat` and generate this page with `--markdown`. Keep ROMs, states, routes, images and memory files private.
