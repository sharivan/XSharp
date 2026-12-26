# X3 USA stage 01 on Linux

After a normal crossing, the background colors can differ visibly from a restart. The difference lasts through one display after the CPU selects palette list 2. After losing a life the player returns to the same presentation as a direct selection of checkpoint 01 in all 45 paired samples.

See the [numeric receipt](linux-x3-checkpoint.json), the [CPU sweep](../native-code/x3/x3-shared-009b44.md) and [the room door code](../native-code/x3/x3-boss-door.md). The sweep separates the camera admission tests from the player gate after admission. This experiment adds a continuous room fight, the timing of the video upload and a real restart.

## Reaching the checkpoint

Both cold routes start at frame zero on the pinned X3 USA revision with CX4. At the first execution of `$00:9ABC`, before the advance to 828, the private driver sets `$1FAE=1` and `$1FB5` to zero or one. The subsequent movement, damage, door visits and reload use controller input. No health or position writes are needed. Counts below are EmuHawk frame numbers after each advance. Bus callbacks report the previous number.

- From checkpoint zero the first door sets the type 2 event filter `$1F2A` on 3447 and clears it on 3750. The room locks. Actor `$4F` occupies `$0D58` on 3990, takes an initial 18 HP on 3991 and reaches mode 2 on 4258. Its HP byte changes from 1 to `$80` on 5884. The release at `$3C:C38D` leaves the room unlocked on 6124. List 1 follows on 6209.
- The second crossing starts on 6277. On 6579 the door at `$1578` is in phase 8. The map still has `0138 0148 0148 0139 0149 0149` under it. On 6580 the slot is gone, the filter is zero and both panels read `000F 001F 002F` twice. Bit 7 at `$1F5D` remains set through 6580 and clears on 6581. Read all six words per panel from the live scene layout. A filter change alone cannot identify a specific door.
- From the state at 6540 the walk keeps Right held. The second approach also holds A on 6616–6623. This small phase shift lands on integer X=2944 for one visit. The independently loaded checkpoint already has both closed panels and one idle door at `$1548` in phase 2 when the player reaches this X.

## List selection, checkpoint and color

The four colors in each numeric record use WRAM `$0338/$0382/$03D8/$03DC` and CGRAM indices `$1C/$41/$6C/$6E`. In the fixed camera samples, the BG1 source at (2911,1404) maps to output **(95,123)**, using byte `$ABD6` of VRAM and descriptor `$269D`. Source Y is camera Y plus output Y plus one. The adjacent row at (95,124) remains `$6338`. Row 123 shows the CGRAM value in the last column.

| Route | Frame | Player X | Image / marker | List | CP | WRAM 0338 | CGRAM 1C |
| --- | ---: | --- | --- | ---: | ---: | --- | --- |
| walk | 6642 | 2927 + 134/256 | 4 / 1 | 1 | 0 | `$04CA` | `$04CA` |
| walk | 6652 | 2942 + 54/256 | 8 / 5 | 1 | 0 | `$0088` | `$0088` |
| walk | 6653 | 2943 + 174/256 | 8 / 5 | 1 | 0 | `$0088` | `$0088` |
| walk | 6654 | 2945 + 38/256 | 9 / 6 | 2 | 1 | `$0D90` | `$0088` |
| walk | 6655 | 2946 + 158/256 | 9 / 6 | 2 | 1 | `$0D90` | `$0D90` |
| dash | 6643 | 2941 + 246/256 | 10 / 7 | 1 | 0 | `$04CA` | `$04CA` |
| dash | 6644 | 2943 + 110/256 | 10 / 7 | 1 | 0 | `$04CA` | `$04CA` |
| dash | 6645 | 2944 + 230/256 | 11 / 8 | 2 | 0 | `$0D90` | `$04CA` |
| dash | 6646 | 2946 + 94/256 | 11 / 8 | 2 | 1 | `$0D90` | `$0D90` |
| start | 1276 | 2944 + 56/256 | 9 / 6 | 2 | 1 | `$0D90` | `$0D90` |
| respawn | 7997 | 2944 + 56/256 | 9 / 6 | 2 | 1 | `$0D90` | `$0D90` |

The walk crosses both thresholds in one step. `$39:C05A` sees player X=2945 and the old list. In the same advance `$3D:FF59` sees list 2 with CP still zero. The dash distinguishes the list boundary at 2944 from the strict checkpoint test above 2944. At both list changes the four WRAM samples reach CGRAM on the next advance. The `$0320..03FF` digest then agrees with the CPU test.

Programs 03–05 freeze at integer X=2943. Their retained cursor timers read 12 for the walk and 5 on the second approach. A restart has only 06. The old bytes of a reused slot in phase 2 have no demonstrated meaning as a cursor for the new program. At X=3072 program 06 enters phase 4 with cursor `$81F1` and delay 16 on 6741, 6732, 1363 and 8084 for walk, dash, direct and after-life respectively.

## Separating background changes from other movement

The decoder compared 1,835,008 individual colors on BG1 and BG2. For each fixed-camera pair it reads the two horizontal screens at VRAM byte offsets `$A000` and `$B000` and the four-plane tiles from `$2000`. Foreground scroll is (2816,1280), rear scroll is (896,608). Compare against direct frame 1231. Both index maps agree before looking up colors.

| Route and frames | BG1 colors changed | Reach screen | BG2 colors changed | Reach screen |
| --- | ---: | ---: | ---: | ---: |
| start 1204, 1213, 1231, 1276 | 0 | 0 | 0 | 0 |
| walk 6642, 6653, 6654 | 48 | 48 | 55,168 | 0 |
| walk 6655 | 0 | 0 | 0 | 0 |
| dash 6643, 6644, 6645 | 48 | 48 | 55,168 | 0 |
| dash 6646 | 0 | 0 | 0 | 0 |
| respawn 7925, 7934, 7952, 7997 | 0 | 0 | 0 | 0 |

The 48 foreground changes use indices `$1C..1F`, twelve dots each. Each pair also differs with OBJ suppressed. BG1 is opaque at all 57,344 sites. BG2 has 2,176 transparent texels. Its changed colors stay hidden, including descriptor `$1365` at VRAM byte `$BC36`, index `$41`, world (984,644) and screen (88,35). The full image there is `$4AB5`. Player position, animation and HUD can still differ even when both backgrounds match. The receipt counts full image differences separately.

## Losing a life

The second branch starts at frame 6820 of the continuous passage. Player HP falls from 6 to 4, 2 and zero on 7051, 7230 and 7338. The recorded controller changes `$00D1` from `$0404` to `$0604`. During reload CP stays 1. The player is placed at (2880,1280) on 7678, returns with 16 HP and starts the arrival action on 7901. Landing at Y=1439 on 7922 corresponds to direct frame 1201. The same Right inputs start on 7951 and 1230 respectively.

At an offset of 6,721 frames, compare the decoded player state, resources, palette, cameras, door and program records, map cells and markers. All selected fields match. The full display, each isolated background and the view without OBJ each match in 45 of 45 RGBA pairs. Other memory and other routes can differ. This is a native reference for a separate XSharp test.

## Reproduction

Use the [Linux checkpoint verifier](../../../tools/parity/linux_x3_checkpoint.py) with a private directory outside the checkout. The private recipes, images, state files, ROM and firmware remain outside Git. A cold start uses four display configurations for each route sample, normal speed, muted audio and isolated Xvfb sessions. Each group requires equal WRAM, VRAM, CGRAM, OAM and APURAM hashes on every sampled frame. Only the first four domains have private binary dumps. The verifier checks their hashes and reads the pixels directly from the PNGs.

```sh
python -B tools/parity/linux_x3_checkpoint.py "$OUT" --capture --emulator "$EMUHAWK" \
  --private-recipes "$RECIPES" --rom "$X3_ROM" --cx4 "$CX4"
python -B tools/parity/linux_x3_checkpoint.py "$OUT"
python -B tools/parity/linux_x3_checkpoint.py "$OUT" --markdown
```

The first completed passage observed all ten PC sites throughout the cold boot. Two further runs stopped advancing at 5787 and 5121. Their partial traces were discarded. The alternate approved recipe uses the same controller inputs, records state every advance from 800 through 7280 and enables PC observers on 600–1199 and 5600–6799 only. This run completed with the same 6,481 state records and exactly the same full CSV, including the bus observations. It does not independently establish absence of calls outside the two windows. One separate direct BG2 capture stopped after 1204. Repeating that arm in a fresh process completed it. The cause of the stalls is unknown.

The complete trials agreed byte for byte on 19 tables, 728 PNGs, 728 memory blocks and 16 receipts. Saved states and process logs are excluded from this comparison.

Use a fresh output directory and add `--windowed-taps` when capturing the alternate route. Pass `--repeat OTHER_DIRECTORY` to compare the tables, private memory dumps, receipts and PNGs of two complete trials. X11 warnings are counted per process.
