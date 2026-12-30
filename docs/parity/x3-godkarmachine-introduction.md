# Doppler I officers and Godkarmachine

The two trials use the supplied X3 USA revision, BizHawk 2.11 and BSNESv115+.
The loader receives stage 10, checkpoint 2 and both surviving officers at
`$00:9ABC` before the stage loads. Only controller input changes afterwards.
Neither trial is a whole-scene XSharp movie.

## Original measurements

| Observation | Visits and result |
| --- | --- |
| Officers | Bit and Bite start 48 pixels apart. Both move on visits 2183–2206, one pixel each per visit, and meet at room X 184. |
| Color | `$07:8BF1` processes both 16-color OBJ rows 30 times. Each component increases to 31 independently. CGRAM contains the new values one visit later. |
| Window | Visits 2213–2277 expand from column 176. The first 15 steps add one pixel on each side, the next 16 add two, then four until the left edge reaches zero. The next dispatch hands off. |
| Reveal | The white background leaves X and his health bar visible. The body and both backgrounds return together. Filling begins at 2612 and reaches 32 at 2676. The fight command is issued at 2678. |
| Hits | Airborne shots reduce HP at 2881 and 2953. `$05:8F92` calls `$02:DF64`. The upper OBJ attribute changes from `$39` to `$31` on impact. The next visits use bit 1 of `$09CC`. No BG2 blink occurs. The second hit includes 30 consecutive frames without a recovery dispatch. |

The original normal-speed and paused runs match for **2,201** consecutive
fusion images and **361** damage images. Each pair also matches on every
WRAM, VRAM, CGRAM, OAM and APURAM digest, the retained low-memory samples
and the common CPU visits. Each isolated process logged two X11 BadMatch
warnings and zero Waterbox hash mismatches. The compared images come from
the emulator video buffer. The extra upload observer in the paused fusion
run has no counterpart in the first normal run. Both damage runs include it.

## Music

At `$05:8F89` the requested command is `$22`. The upload routine
`$00:83D5` receives `$4E`, `$4F`, `$50`, `$52`, then `$22`.
The sequence block matches that of the isolated preset. The directory
entry at `$39B4` and the region starting at `$3400` retain data from
the prior stage. The cursor probe saw all eight voices advance during the
opening combat interval. No conclusion about audible instrumentation or
the user's installed audio files follows from the cursor counts alone.

## Reproduce

Run `tools/parity/linux_x3_godkarmachine.py` on Linux. For each of
`fusion` and `damage`, run `normal` and `paused` with a separate
new output folder outside Git, `--emulator` pointing to EmuHawk.exe,
`--rom` to the supplied USA image and `--cx4` to its firmware.
Use `compare` with the normal folder and `--paused` with the paused
folder. Keep all images and binary dumps private.

The optional test in `tools/parity/test_linux_x3_godkarmachine.py`
checks the recorded image and domain hashes. Set `XSHARP_TEST_X3_FUSION`
to a private folder containing `fusion/normal`, `fusion/paused`,
`damage/normal` and `damage/paused`. With the packaged XSharp resources,
`GodkarmachineTests` and `X3FusionStageTests` check controller timing,
relative placement, palette increments, scene visibility, subsequent
damage, hand returns and wall impacts. The XSharp reveal uses the renderer's
shared fade level. Exact per-pixel correspondence to the original background
palette restoration remains unverified.
