# X2 Sea Canthller window and aim readback

All 167,240 bytes in the two staged boundaries agreed by SHA-256, as did all 226 heading readbacks. The test replays the first 660 recorded inputs and samples the initial state. Each of the 661 frames matched between normal playback and individual frame advances in the original recording core. These comparisons cover this portion of the movie only.

[Window listing](../native-code/x2/x2-shared-039671.md) · [Heading study](../native-cx4-polar/README.md) · [Receipt](movie.json) · [Verifier](../../../tools/parity/linux_x2_cx4.py)

## Where to sample

The same read-only observer runs on BizHawk 2.11 Linux, BSNESv115+ and Lua 5.4 in two separate private Xvfb processes. Both runs require sound off, speed 100%, clock throttle, no turbo, no seek and zero frame skip. The observer requires an active X2 stage 03 child with ID 2A hex whose parent has ID 29 hex. The hooks read WRAM and the accumulator. They never change the game state or controller inputs.

| Bus | Measurement | Count | First frame | Angle | Replayed argument words |
| --- | --- | ---: | ---: | ---: | --- |
| `03:9242` | Wide edges | 207 | 220 | 223 | 272, 996, 176, 1224, 79, 111, 0 |
| `03:9512` | Wide aim | 63 | 369 | 79 | 65519, 42 |
| `03:9324` | Narrow edges | 163 | 432 | 222 | 272, 1135, 359, 1224, 94, 94, 256 |
| `03:953E` | Narrow aim | 163 | 432 | 222 | 46, 42 |

The first edge sample falls on input 220. At `03:9242` or `03:9324` the move instructions have finished. Hash 226 bytes per page from WRAM offsets 1E000 and 1E100 hex, adding 512 for odd `$09CC`. Re-run the original CPU wrappers on the recorded child position, camera, angle and clock. For the wide request subtract 128 modulo 256 and spread by 16 on either side. For the narrow request the two angle words are equal and R6 adds a 256-subpixel bias to the right edge. Command 22 uses the origin plus (23, 24). The model computes both 256-byte results, then the CPU copies the first 226 of each. Every observed digest matched. The sums quoted above count the copied bytes, not distinct addresses.

The angle request uses Y +21, three pixels above the window origin. The observer reads A before the 16-bit comparison against 256. The input differences in the last column are unsigned word encodings. For example 65519 stands for −17. Compare each A to the unmasked command 1F result. The wide test has fewer samples because an active drawing pass need not sample player aim.

## Independent checks

Both runs matched in decoded RGBA, PNG file bytes, dimensions, the player and camera log, and WRAM, VRAM, CGRAM, OAM, APURAM. The CPU hook log is identical. Each visit also agrees with the existing full [scene reference](../../enemies/native/sea-canthller-source.json) for lag, stage, player coordinates, HP, camera and CGRAM. All hook clocks agree with that frame's recorded logic byte.

| Run | Waterbox hash warnings | X11 BadMatch messages |
| --- | ---: | ---: |
| normal | 1 | 2 |
| paused-a | 1 | 2 |

These counts describe the recorded processes. A host warning is separate from the measured command and playback checks. There is no comparison with XSharp's final rendering here.

## Private reproduction

Use the private [scene log](../cloud-reviews/engine-replies.md#repeat-the-full-checks), the corresponding unmodified BK2 with its embedded starting state, a fresh output directory outside Git, the pinned USA image and the CX4 data ROM. Install Pillow, Xvfb, xauth and Mono.

```sh
python -B tools/parity/linux_x2_cx4.py --capture --output "$PRIVATE/windows" \
  --scene "$PRIVATE/full/Sea Canthller/scene.csv" --movie "$MOVIES/Sea Canthller.bk2" \
  --emulator "$BIZHAWK/EmuHawk.exe" --rom "$XSHARP_TEST_ROM_X2" --cx4 "$XSHARP_TEST_CX4"
```

To recheck the same private folders, use just `--output` and `--scene`. To regenerate this page and the companion receipt from those checks, add `--write`. Keep the emulator, input files, screenshots, states and raw logs outside both repositories.
