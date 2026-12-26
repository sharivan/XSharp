# X1 flooded pools and surface sprites on Snes9x

X1 USA 1.0 SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. BizHawk 2.11 Linux, Snes9x, Lua 5.4, muted Xvfb at 100%, clock throttle on and no frame skipping. See the [checks by advance](linux-x1-pools.json) and [CPU and map evidence](../native-x1-flooded-pools/README.md).

The sampled Chameleon surface is a **BG1 tile**. It remains when all objects are hidden and disappears with BG1. Separate moving sprite effects become visible on contact. At the two fortress shafts an opaque high-priority **BG2 tile** mixes with the lower color. That input can be terrain or a sprite. These observations cover the listed windows. They do not establish a rule for every water area.

## Which stage actually loaded

The four independent power-on recipes change WRAM only after the boot clear. On advance 909, `$1F7A` changes from zero while `$D2/$D3` is `02/16` hex. This precedes the stage-dependent job at `$80:9952`. See the [earlier mixed-stage examples](linux-x1-light.md#scope-correction). At `$D2/$D3=04/00` stage selection is already over. Only the checkpoint or variant is set then. Package 11 denotes decimal 11, stage `$0B`.

| Route | Resource at `$98` | Size | Ready | Variant or CP | Restore | Compared state rows | Image range |
| --- | --- | ---: | ---: | ---: | ---: | ---: | --- |
| 02, $5C | `0D` | 29696 | 938 | 939 | 1280 | 91 | 1333–1371 |
| 02, $00 | `0D` | 29696 | 938 | 939 | 1280 | 91 | 1333–1371 |
| 11, CP3 | `94` | 7488 | 921 | 922 | 1450 | 50 | 1486–1500 |
| 11, CP4 | `94` | 7488 | 921 | 922 | 1450 | 50 | 1486–1500 |

The native job begins at the first recorded `$98` sample for the resource on 916. The worker count is checked on completion. On every analyzed advance and the one before each interval, check the common 512 bytes at VRAM byte `$2000` and the full selected job at `$2200` against the ROM decoder. All referenced characters lie within those two transfers. No zero padding is assumed beyond the selected job. The states and restored player, camera and layer fields match the cold runs on all 282 continuation rows. The overlapping image and WRAM checks are at 1360 for stage 02 and 1500 for stage 0B.

## Layer evidence

The samples cover all 256 × 224 pixels on each of 108 advances. Source texels are reconstructed independently from current VRAM, BG1 and BG2 scroll from the preceding WRAM sample and the preceding color table at `$0300`. The object-only control supplies that earlier sample even for the first image. The isolated planes and the output with sprites removed agree at every pixel. Two additional calculations substitute current scroll or current colors separately. Their errors count isolated layer pixels, including transparent texels rendered as the backdrop.

| Route | Pixels per view | Changed with BG1 hidden | With OBJ hidden | Mixed terrain | Mixed OBJ | Current scroll errors | Current color errors |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 02, $5C | 2236416 | 1207753 | 96311 | 0 | 0 | 1248814 | 3365 |
| 02, $00 | 2236416 | 1206536 | 96087 | 0 | 0 | 1251283 | 0 |
| 11, CP3 | 860160 | 817717 | 42383 | 675780 | 31643 | 0 | 102 |
| 11, CP4 | 860160 | 840933 | 19227 | 430080 | 8337 | 0 | 44 |

A mixed terrain pixel requires two opaque inputs and the upper BG2 priority over low BG1. An observed mixed sprite must change when objects are disabled and match the half sum of the object-only view and BG2. The lower input is checked with BG2 hidden. Equal RGB values can obscure a layer, so these counts need not include every instance of sprite overlap. Snes9x exposes WRAM and VRAM here. No direct OAM or CGRAM read is claimed.

## Chameleon, package 02

The [variant test](../native-code/x1/x1-stage-variant.md) distinguishes bit 6 of `$1F88`. Compare `$5C` and `$00` on identical inputs. The screen bytes at `$C0/$C1/$C9/$CA` are `17/00/00/00` and `$1D08` is zero. The pool begins at world (288,704). At advance 1351, world (288,705) is screen (96,192) using the previous scroll. VRAM byte `$AE08` contains word `$27A1` in the flooded area and `$0000` in the dry case. Slot `$19` gives `$724D`. The uncovered BG2 pixel is `$1903` in both. The displayed changes of `$19` are `724D` at 1333, `4DA8` at 1334, `7B55` at 1342, `724D` at 1350, `4DA8` at 1358, `7B55` at 1366. The dry layout also cycles these colors without using this surface tile.

### Player and effect timing

Right begins on 1050. Y is down on the first five of each ten advances starting at 1100. Camera and logic counts agree between the two variants. The table lists every difference in player X, Y or `$0BAA/$0BAB/$0BCF` during these 39 advances.

| Advance | Flooded X,Y | Bytes | Dry X,Y | Bytes |
| ---: | --- | --- | --- | --- |
| 1347 | 315,696 | `080210` | 315,697 | `080210` |
| 1348 | 317,699 | `080210` | 317,701 | `080210` |
| 1349 | 318,702 | `080210` | 318,703 | `080210` |
| 1350 | 320,703 | `080210` | 320,703 | `040210` |

The [type 1 follower](../native-code/x1/x1-pool-f3cf-18.md) at `$1948` has ID `$18` on both paths. It copies player X and rounds Y as `(Y+8) & $FFF0`. The first active ID `$0C` in the flooded samples appears at 1348. At 1351 the follower reaches mode 2 and latch 1 at (321,704), with four ID `$0C` records active. The dry control stays in mode zero.

The following counterfactuals clear status immediately before the selected visits. The follower is removed once before 1340. For ID `$0C` the test scans the `$20`-byte records in `[$1928,$1D08)` before every advance from 1340. Status can be reused later in the same visit. Player coordinates, action and step, scroll, VRAM, palette and reported math agree with the flooded baseline in these controls.

| Status removed | Resets | First reset | First visible change | Changed images | Changed pixels |
| --- | ---: | ---: | ---: | ---: | ---: |
| Follower | 1 | 1340 | 1352 | 20 | 2053 |
| ID `$0C` | 21 | 1349 | 1350 | 22 | 3572 |
| Both | 17 | 1340 | 1350 | 22 | 4777 |

Some ID `$0C` records remain after the follower is removed. The ID alone does not identify the parent. Do not add the three changed-pixel totals. Effects can overlap and the interventions can alter slot reuse. The receipt includes half-open bounds for each image.

## Fortress, package 11

At CP3 and CP4 the screen bytes are `17/15/02/7F` and `$1D08` is one. BG1 and BG2 use the same scroll on these samples. The two underlying inputs at world (1575,770) and (2663,770) are identical at advance 1500. A sprite covers the second point. The view without BG2 there has `$40C4`, matching the object-only sample. With BG2 it becomes `$5A0D`. Removing objects restores `$3DEB`.

| Route | World | Screen | BG1 word / slot / color | BG2 word / slot / color | No OBJ | Normal |
| --- | --- | --- | --- | --- | --- | --- |
| CP3 | 1568,768 | 32,48 | `1491 / 5B / 18C4` | `34A7 / 58 / 40C0` | `2CC2` | `2CC2` |
| CP3 | 1575,770 | 39,50 | `1491 / 59 / 0C80` | `34A7 / 54 / 7357` | `3DEB` | `3DEB` |
| CP3 | 1578,859 | 42,139 | `1491 / 5A / 10A2` | `34AF / 53 / 4945` | `2CE3` | `2CE3` |
| CP4 | 2656,768 | 96,112 | `1491 / 5B / 18C4` | `34A7 / 58 / 40C0` | `2CC2` | `2CC2` |
| CP4 | 2663,770 | 103,114 | `1491 / 59 / 0C80` | `34A7 / 54 / 7357` | `3DEB` | `5A0D` |
| CP4 | 2700,824 | 140,168 | `1491 / 5B / 18C4` | `34AF / 52 / 3CE2` | `28C3` | `28C3` |

### Snes9x green conversion

Keep the CPU report's BGR555 floor sums separate from the observed Linux display. For example, at CP3 screen (9,49) on 1486, `$5B76` and `$6291` give `$5EF3` in five-bit arithmetic. The core returns `$5F13`. The difference is one unit of green. It occurs on 56 pixels per image at CP3 and 61 at CP4. This accounts for all 1755 differences on the terrain pass.

BizHawk 2.11 pins [Snes9x](https://github.com/TASEmulators/BizHawk/tree/2.11/waterbox/snes9x) at `21c7dbb`. The [non-macOS format](https://github.com/TASEmulators/snes9x/blob/21c7dbbab335e6d1c6622c4d909126ab6231531d/port.h#L39-L45) and [RGB565 conversion](https://github.com/TASEmulators/snes9x/blob/21c7dbbab335e6d1c6622c4d909126ab6231531d/pixform.h#L10-L19) expand five-bit green g to `2g + (g >> 4)`. After the [half add](https://github.com/TASEmulators/snes9x/blob/21c7dbbab335e6d1c6622c4d909126ab6231531d/gfx.h#L151-L156) and [display conversion](https://github.com/TASEmulators/snes9x/blob/21c7dbbab335e6d1c6622c4d909126ab6231531d/bizhawk/cinterface.cpp#L645-L657), the five-bit result increases by one when both source greens have bit 4 set and their sum is odd. The verifier checks the same formula at all coordinates. Treat this as a core-specific output conversion. Hardware and the local renderer require separate validation.

## Reproduction

Keep recipes, states, screenshots and memory files outside Git. Run `python -B tools/parity/linux_x1_pools.py FIRST --capture --private-recipes RECIPES --emulator PATH/EmuHawk.exe --rom X1 --timeout 2400` into a fresh private directory. Repeat in another fresh directory. Use `FIRST --repeat SECOND` without capture arguments to validate all samples and `--markdown` to regenerate this guide. Both complete series agreed on 62 CSV files, 821 PNGs, 674 memory blocks and 33 completion logs. These are scripted original-game controls. The supplied X1 Rev 1 movies and XSharp whole-scene playback are outside this measurement.
