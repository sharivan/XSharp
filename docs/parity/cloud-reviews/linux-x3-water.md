# X3 stage 04 water at the entrance and exit

Read the [CPU trace](../native-code/x3/x3-shared-39b89f.md) with the [sample rows, source hashes and bus observations](linux-x3-water.json). The experiment starts BizHawk 2.11 from power-on, muted at 100% in a private Xvfb display. At the first `$00:9ABC` request it writes stage 04 to `$1FAE` and checkpoint 01 to `$1FB5`. Only controller input follows those two writes. The player defeats Hotareeca and takes door 98. The inputs and prepared states stay private.

The pilot records 4,201 consecutive states from 800 through 5000. Frame numbers label the state after each advance. Memory callbacks on this core see the preceding count during that advance. X and Y in the image start at zero.

| Measurement | Frames per process | Frames with predecessor | Matching RGB5 pixels | Changed dots at X=0 |
| --- | ---: | ---: | ---: | ---: |
| Entrance | 73 | 68 | 3,899,392 | 15,232 |
| Exit | 284 | 280 | 16,056,320 | 61,643 |

The player trace, camera and full WRAM, VRAM, OAM, CGRAM and APURAM hashes match between the selected layer settings. The entrance includes two extra controls, one with only OBJ and one without OBJ. Every reported comparison takes the lower operand from the matched image with BG3 disabled. It tests a composition rule. Independent lower-layer rendering and XSharp scene parity remain open.

## Sampling rule

Use Mode 1 with BG3 priority, `BG3SC=$08`, `TM=$17`, `TS=$13` and `$C9/$CA=$02/$7F` while active. For frame `t` read the published indirect WH0/WH1 descriptors from `$0902`. A zero count ends the table and the last programmed limits persist. The endpoints are inclusive. An interval [0,0] selects **one** dot on each line.

Use the scroll shadows of `t−1`. Sample BG3 at `((x+HOFS) & 255, (y+1+VOFS) & 255)`. The first tile row uses `$2802..$2805`. The following rows use `$2C01`. The opaque interior uses CGRAM 14 in X3, compared with [13 in X2](linux-x2-water.json). When the window selects a nonzero BG3 texel, average the two operands and round down separately in each five-bit channel. Otherwise keep the lower color.

## Observable edge

Interior means X=1 through 255. The camera and shadow columns are current. The display column uses the preceding shadow. Wet is bit zero of `$1F53`. The last two columns describe the observed image.

| Image | Camera Y | Shadow VOFS | Display VOFS | Slot +4 | Wet | First interior row | X=0 dots |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 1382 | 740 | -220 | 0 | `$8000` | 1 | — | 224 |
| 1383 | 745 | -215 | -220 | `$8000` | 1 | 220 | 224 |
| 1428 | 832 | -128 | -129 | `$8000` | 1 | 129 | 224 |
| 1429 | 833 | -127 | -128 | `$8000` | 1 | 128 | 224 |
| 1466 | 870 | -90 | -91 | `$8000` | 1 | 91 | 224 |
| 1467 | 871 | -89 | -90 | `$8000` | 1 | 90 | 224 |
| 4438 | 1280 | -240 | -240 | `$8000` | 1 | 0 | 224 |
| 4530 | 1280 | -240 | -240 | `$8000` | 1 | 0 | 224 |
| 4648 | 1280 | -240 | -240 | `$8000` | 1 | 0 | 224 |
| 4741 | 1280 | -240 | -240 | `$0500` | 1 | 0 | 224 |
| 4742 | 1280 | -1 | -240 | `$0501` | 1 | 0 | 224 |
| 4743 | 1280 | -2 | -1 | `$0502` | 1 | 1 | 224 |
| 4964 | 1280 | -223 | -222 | `$05DF` | 1 | 222 | 224 |
| 4965 | 1280 | -223 | -223 | `$05E0` | 1 | 223 | 224 |
| 4966 | 1280 | -223 | -223 | `$05E1` | 1 | — | 224 |
| 4995 | 1280 | -223 | -223 | `$05FE` | 1 | — | 224 |
| 4996 | 1280 | -223 | -223 | `$05FF` | 0 | — | 43 |
| 4997 | 1280 | -223 | -223 | `$05FF` | 0 | — | 0 |

Door opening starts on image 4438. The player enters the crossing state on 4530. The camera reaches X=4608 on 4648. The horizontal BG3 shadow still reads 4352. The door retires on 4741 and `$39:B7FD` arms the height in slot `$1D78`. The CPU has 31 visits without an interior interval before cleanup. At the display, the last interior line is still present at 4965. A new window reaches the display one advance later. The slot word at +4 is meaningful as a moving height only during the drain.

## Two OBJ controls

Slot 0 is the health meter. For each point the OBJ-only and no-BG3 images agree with the decoded source. Removing OBJ changes the final pixel. The BG3 column gives the map word and CGRAM index even when the window excludes that point.

| Image | Point | OAM | Tile / attributes | OBJ index | Source | BG3 | Selected | Final |
| ---: | --- | ---: | --- | --- | --- | --- | --- | --- |
| 1424 | (128,132) | 26 | `$05/$22` | `$96` | `$5963` | `$2802` / 10 | no | `$5963` |
| 1424 | (119,134) | 26 | `$04/$22` | `$9F` | `$0C63` | `$2804` / 9 | yes | `$1862` |
| 1428 | (115,127) | 30 | `$10/$22` | `$9F` | `$0C63` | `$2C01` / 14 | no | `$0C63` |
| 1428 | (122,130) | 25 | `$04/$22` | `$9F` | `$0C63` | `$2805` / 10 | yes | `$1041` |
| 1466 | (9,90) | 0 | `$96/$34` | `$AF` | `$0C63` | `$2803` / 10 | no | `$0C63` |
| 1466 | (9,91) | 0 | `$96/$34` | `$AF` | `$0C63` | `$2803` / 10 | yes | `$1041` |
| 1467 | (9,90) | 0 | `$96/$34` | `$AF` | `$0C63` | `$2803` / 10 | yes | `$1041` |

## Last scanline

Two independent observers with D=`$1D78` record the same bus visits. Their images 4992–5000 and domain hashes match the respective observers without the execution and write callbacks. V and H are counters reported by this core. The write callback sees the advanced PC before the bus transfer completes. The V/H columns identify that callback.

| Image | Store site | PPU register | V | H |
| ---: | --- | --- | ---: | ---: |
| 4996 | `$39:B826` | `$212C` TM | 43 | 168 |
| 4996 | `$39:B82C` | `$212D` TS | 43 | 184 |
| 4996 | `$39:B82F` | `$2124` W12SEL | 43 | 191 |
| 4996 | `$39:B835` | `$2130` CGWSEL | 43 | 207 |
| 4996 | `$39:B83B` | `$2131` CGADSUB | 43 | 222 |
| 4996 | `$39:B841` | `$212E` TMW | 43 | 238 |

On the last update, `$39:B861` precedes the word increment. At `$39:B876` the height is `$05FF`. The TM store removes BG3 before `$39:B85D` clears the wet bit. At `$39:B860` the descriptor `$08D1` and wet bit are clear. The slot still has status `$41`. The jump at `$39:B84A` hands it to `$02:D917` for removal. The computed mask `$C4` remains `$80` until the next NMI.

On image 4996 the first write callback is at V=43, H=168. The bus transfer completes six master clocks later, at V=43, H=170. This core uses FastPPU. Its line snapshot is already complete by this point. Column zero changes on rows 0–42 inclusive. There are no more changed dots after that. Using the last window alone would include 1,077 extra dots through image 5000. A whole-frame decision based only on the final TM would miss 43 dots. The measured cut applies to this route and core. Other workloads can move the write to another scanline.

## Reproduce

Run from the XSharp root. Keep inputs, checked Lua recipes, process directories, states and images in private storage. A fresh capture requires the matching BizHawk 2.11 Linux executable and module, Xvfb, Mono and the X3 files. Use a fresh output path. To recheck an existing run omit `--capture` and all input paths. Verification uses Python 3 with Pillow. The Markdown report and numeric receipt contain no input log or frame dump.

```sh
python3 -B tools/parity/linux_x3_water.py --output "$PRIVATE/x3" --capture \
  --private-recipes "$RECIPES" --emulator "$BIZHAWK/EmuHawk.exe" \
  --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4" > "$PRIVATE/linux-x3-water.json"
python3 -B tools/parity/linux_x3_water.py --output "$PRIVATE/x3" --markdown > "$PRIVATE/linux-x3-water.md"
for ext in json md; do
  cmp "$PRIVATE/linux-x3-water.$ext" "docs/parity/cloud-reviews/linux-x3-water.$ext"
done
```
