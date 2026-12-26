# X1 USA water and Hotarion on Linux

## Scope correction

These are mixed-stage controls. All 112 sampled VRAM blocks retain the 18,432 bytes of the introduction character upload (resource `$1B` at byte offsets `$2200..69FF`). A late change to `$1F7A` selected the stage maps after the loader had selected those patterns. The sampled buffers fail the corresponding stage 01 (`$27`) and 06 (`$60`) upload checks. The verifier now executes all three [native jobs](../native-stage-jobs/README.md) against the pinned image before checking every sample.

Use the recorded event, mask, palette, sprite and layer relationships as controlled measurements. Do not calibrate the intended stages’ background texels, priority, pixel counts or complete image from these legacy runs. Values below describe only the measured buffers. For the correct stage select `$1F7A` before `$80:9952` and wait for the later checkpoint reset before supplying `$1F81`. Use Snes9x for new X1 measurements.

In these controls the water mixes with visible sprites, including the player. The power plant subtracts a fixed color from the backgrounds and backdrop outside a window. Its sprites keep their palette colors on both sides of the edge.

The [receipt](linux-x1-light.json) includes the coordinates, layer hashes, event timing and per-frame ranges. Compare with the [CPU and transfer study](../native-x1-stage-composition/README.md), the [Hotarion listing](../native-code/x1/x1-actor-hotarion.md) and the [screen bases at `$80:8901`](../native-code/x1/x1-boot-scheduler.md). Frame numbers below follow a completed advance. CPU callbacks see the previous frame number.

## Pinned revision and controls

The two private routes start from power on. On frame 930 each selects its stage with a single WRAM byte at `$1F7A`. Movement and damage then use ordinary controller input. Both runs use the original X1 USA image. The private X1 movies use a different revision and are excluded. BSNESv115+ exposes all five memory domains for this experiment. The movie audit retains its Snes9x default for X1.

The observers start at 1010 or 2550. Each layer control must match the corresponding unbroken route for 213 advances and agree with the other controls on all five domain hashes at the sampled frames. A second stage 06 observer adds CPU listeners. It produces the same sampled images, stage table and hashes as the normal view.

## Stage 01

On 1014, BG3 vertical scroll is 111 and WRAM `$0302` contains `$5565`. CGRAM 1 still has `$412B` and VRAM word `$0BC0` still has zero. On 1015 the color has arrived, the descriptor is `$2002` and the first difference against the view without BG3 is image row 128. This also holds during the first two sampled fading frames with the water visible. The full arithmetic check starts at normal brightness on 1075.

At TM/TS `$17/$13` and CGWSEL/CGADSUB `$02/$7F`, the verifier compares all 2,351,104 RGB5 dots across 41 full-brightness samples. Above row 128, removing BG3 leaves the image unchanged. Below and including row 128, 923,750 dots match the per-channel floor of the average of the lower color and `$5565`. Another 83,866 show the full water color. At these latter points every isolated lower layer matches the backdrop `$2800`. The verifier uses this shortcut only in this scene.

The full-color band lies on rows 152–159. There are 2,048 such dots per image, except on 1207–1212 where the player reduces the count to 2,031. At (128,153) on 1209 removing OBJ restores `$5565`. The HUD sample on 1075 is above the water. The same white CGRAM entry used under water on 1209 participates in the mix.

## Stage 06

The player reaches the light from the rightward approach via the ladders and stops at (1376,655). The camera settles at (1248,527). The fixed RGB components reach 1 in WRAM on 2602 and are applied on 2603. The last increase reaches 22 on 2645 and the stores to `$2132` carry `$36/$56/$96` for 2646. The verifier reads A at `$80:8270/8277/827E`. Use the previous advance's scroll and the actual register writes for the current image.

The actor appears at `$0EE8` on 2682 and owns pair `$40` on 2683. Its X relative to the camera falls from 224 on 2692 to 218 on 2693, where it selects step 2. During the advance to 2694, `$80:8264` still sends zero at V=229 H=215. `$80:840C` enables channels 7 and 6 with `$C0`. After the beam wraps, `$87:A749` directly writes `$20` to `$2130` at V=4 H=98. The first protected row is 18. The inclusive edges come from the tables published at `$0AD2/$0ADC`. The rows below compare them with the next tables at `$0B22/$0B2C`.

| Frame | Relative X | HDMA | Effective / ending CGWSEL | Line 56 | Next line 56 buffer | Protected dots |
| ---: | ---: | --- | --- | --- | --- | ---: |
| 2692 | 224 | `$00` | `$00/$00` | — | — | 0 |
| 2693 | 218 | `$00` | `$00/$00` | — | — | 0 |
| 2694 | 212 | `$C0` | `$20/$20` | 234–255 | 234–255 | 1,070 |
| 2695 | 206 | `$C0` | `$20/$20` | 234–255 | 234–255 | 1,070 |
| 2702 | 164 | `$C0` | `$20/$20` | 198–255 | 192–255 | 2,834 |
| 2718 | 68 | `$C0` | `$20/$20` | 102–255 | 96–255 | 7,538 |
| 2731 | -10 | `$C0` | `$20/$20` | 24–255 | 18–255 | 11,360 |
| 2757 | -166 | `$C0` | `$20/$20` | — | — | 64 |
| 2758 | — | `$C0` | `$20/$00` | — | — | 40 |
| 2759 | — | `$00` | `$00/$00` | — | — | 0 |

On 2758, the NMI path still sends `$20`. At V=55 H=81 `$87:A970` clears the WRAM shadow after the owner releases its reservation. Only row 42, X=0–39 is protected on that display. The next NMI sends zero and disables both channels. Using the final shadow to reconstruct 2758 loses 40 dots. Each `activeRanges` record gives first row, last row, left and right, all inclusive. Omitted rows are empty.

The 66 sampled images cover 3,784,704 locations. The separate BG1 and BG2 observations match the decoded VRAM indices, CGRAM colors and fixed subtraction with saturation at zero. Background priority also matches the view without sprites. Protected background locations comprise 33,160 BG1, 90,511 BG2 and 3,467 backdrop dots before OBJ. BG3 alone yields the same colors as the empty control here. BG4 has no visible source in this mode. The normal view is always either the verified background or the isolated sprite color. The specific OBJ examples below also check OAM, tile flips, both character pages and CGRAM.

## Paired OBJ checks

| Stage | Frame | Dot | OAM | Tile / attributes | CGRAM | OBJ | Without OBJ | Backdrop only | Final |
| --- | ---: | --- | ---: | --- | --- | --- | --- | --- | --- |
| 01 | 1075 | (10,87) | 0 | `86/34` | `$A1` | `$7FFF` | `$6206` | `$2800` | `$7FFF` |
| 01 | 1199 | (126,128) | 18 | `05/72` | `$98` | `$7900` | `$59A5` | `$2800` | `$6522` |
| 01 | 1209 | (128,153) | 22 | `E8/E5` | `$A1` | `$7FFF` | `$5565` | `$2800` | `$6AB2` |
| 06 | 2694 | (234,26) | 26 | `1B/29` | `$CF` | `$10A6` | `$0000` | `$0000` | `$10A6` |
| 06 | 2694 | (234,27) | 26 | `1B/29` | `$CF` | `$10A6` | `$3129` | `$0C40` | `$10A6` |
| 06 | 2718 | (107,63) | 36 | `0A/A9` | `$CC` | `$737C` | `$394A` | `$0C40` | `$737C` |
| 06 | 2718 | (107,64) | 36 | `0A/A9` | `$CC` | `$737C` | `$0000` | `$0000` | `$737C` |
| 06 | 2731 | (21,48) | 3 | `83/34` | `$A1` | `$7FFF` | `$7B99` | `$0C40` | `$7FFF` |
| 06 | 2731 | (21,49) | 3 | `83/34` | `$A1` | `$7FFF` | `$0000` | `$0000` | `$7FFF` |

The receipt pairs these dots with player coordinates, action, group, image byte and marker at the end of the advance. For Hotarion it also gives the live actor state, relative position and buffer bit. Keep those observations separate from the displayed OAM slots, which can refer to an earlier command.

In particular on 2718 the left edge moves from 107 on row 63 to 108 on row 64. At X=107 the same OAM slot and texel index yield `$737C` on both sides. With all layers disabled the values are `$0C40` and zero. Any final dark overlay affecting these sprite pixels would diverge. The observations cover a single pair of light buffers. The simultaneous two-light case remains a CPU control.

## Reproduce

Use [the verifier](../../../tools/parity/linux_x1_light.py) with the approved private recipes, a clean directory per run, Linux BizHawk 2.11, Mono, Xvfb, xauth and Pillow. The runner mutes audio, checks normal clock speed and isolates each instance. The public receipt includes the warning counts. Keep all captures and media outside the repository.

```sh
python -B tools/parity/linux_x1_light.py "$OUT" --capture --emulator "$EMUHAWK" \
  --private-recipes "$RECIPES" --rom "$X1_ROM"
python -B tools/parity/linux_x1_light.py "$OUT" --repeat "$OTHER_OUT"
python -B tools/parity/linux_x1_light.py "$OUT" --markdown
```

The independent series produced identical copies of 850 PNGs, 448 memory blocks and 33 CSVs, including the extra observer's CPU visits. APURAM is compared only by its in-core hash.
