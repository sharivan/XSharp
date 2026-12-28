# Stage 07 graphics from a controller-only boot

[The input](controller.txt) reaches Tunnel Rhino through the stage
selector and plays through Hell Crusher and the room release. The
[paired receipt](paired.json) compares two runs of X3 USA in BizHawk
2.11 with BSNESv115+ and the same CX4 firmware. This tests the reference
capture and seven layer compositions. It does not certify a full XSharp
movie. [Engine object order](../object-order.md) and the
[room defeat](../room-defeat.md) have separate tests.

## Why two earlier scenes looked broken

The old libretro BSNES Mercury 094 trials changed the stage and checkpoint
after the intro graphics load had begun. There were two independent
problems.

* The saved 512 × 224 buffers repeated horizontal pixel pairs. Displaying
  both samples at square aspect stretched the image. Read BizHawk's
  256 × 224 buffer directly, at 8:7 with square pixels. Leave the user's
  display options alone.
* Correcting the dimensions could not fix the stage. Even with stage 07
  active, the **23,456** bytes at physical VRAM $2460–7FFF still matched
  the opening stage at input 14400 byte for byte. The camera in the
  Hell Crusher room reached Y = 1327 instead of 1280. The stage selector
  loads a different character bank, even on the route that stops in the
  same place as the old trial.

At the Drill Waying control point, X is at (2947,1711), camera
(2819,1536). The old and corrected captures differ in 34,748 VRAM
bytes, including 20,544 in that bank, and 13 CGRAM bytes. The stationary
branch compared updates 22801–23330 from the same entrance state. All
530 images, inputs and five domains agreed between clocked and
pause-after-update runs. The unbroken route in this directory keeps
moving, so X is already at (2969,1711) at frame 23100. Its OAM indices
for the hub are 29–30, one higher than on the stationary branch.

The private follow-up compared the entire range against the intro in
all 5,997 saved frames from eight old trials. Every one retained that
bank. The rows below are archived diagnostics. The optional
`XSHARP_TEST_X3_LEGACY_PPU` check can repeat this rejection from the
original private `.fr` files.

| Trial | Inclusive range | Stage | Checkpoint | Stale frames |
| --- | --- | --- | --- | --- |
| rhino-drill | 205–579 | 07 | 1 | 375 |
| rhino-hc | 270–1269 | 07 | 1 | 1,000 |
| rhino-def | 0–1059 | 07 | 1 | 1,060 |
| beetle-hp0 | 0–804 | 03 | 2 | 805 |
| beetle-hp6 | 0–537 | 03 | 2 | 538 |
| cat-laser | 68–379 | 05 | 0 | 312 |
| cat-reboot | 68–204 | 05 | 0 | 137 |
| lift01 | 390–2159 | 01 | 0 | 1,770 |

The stale graphics range alone does not invalidate an independent
CPU observation. Exclude these images as scenery or timing references
and recheck actual displayed colors and occlusion on normal entries.

## Layer and color checks

For each pair, compare all decoded RGBA bytes, logic samples and the
full WRAM, VRAM, CGRAM, OAM and APURAM digests at every input. All 30,839 inputs agree, including the 40 marked as lagged. The
observer also saves independent memory snapshots near the scenes.
Both startup logs have two X11 BadMatch warnings. Neither has a
Waterbox memory hash warning. Neither run omits a frame or pixel.

For inputs 23040, 23100, 23160, 23220, 23280, 26220 and 26234,
reconstruct every pixel from the unmodified VRAM, OAM and CGRAM.
Use the last distinct logic visit for the scroll words at $B5–BC.
Account for the first visible scanline and the two horizontal pages
of each map, including both tile flips, color zero and both priority
bits. In these rooms BG3 is empty. Resolve the first opaque OAM index
at a pixel **before** testing the winner against the background planes.
Compare the result in RGB555 with the video buffer. All 401,408 pixels
agreed, including the pixels where high background tiles hide sprites.

* At inputs 23100 and 23280, 107 and 139 pixels respectively distinguish
  the moving hub from the overlapping tip and shaft in rows 64–143.
  All select the hub, within OBJ2 and palette 6.
* At 26234 the arm occupies 1,387 pixels. Of 425 overlaps with the body,
  385 have different colors. Each matches the arm (OBJ3, queue 2) over
  the chassis (OBJ2, queue 8).
* The room defeat test counts visits to the small effect slots by
  changes to $09CC, including the last active visit before each recycle.
  Repeated video frames remain in the input and image comparison.

## Reproduce privately on Linux

Use a fresh directory outside Git with several GiB of free space, the
matching private game and firmware, a Linux BizHawk 2.11 installation,
Mono, Xvfb and Python with Pillow. From the repository root run

```sh
mkdir -p "$CAPTURE_ROOT"
for mode in normal paused
do
    python3 tools/parity/linux_x3_tunnel.py capture "$mode" "$CAPTURE_ROOT/$mode" \
        --emulator "$BIZHAWK/EmuHawk.exe" --rom "$XSHARP_TEST_ROM_X3" \
        --firmware "$XSHARP_TEST_CX4"
done
python3 tools/parity/linux_x3_tunnel.py compare \
    "$CAPTURE_ROOT/normal" "$CAPTURE_ROOT/paused" --verify
```

Each run uses a private emulator configuration, muted sound, a private
display, 100% clock throttle, no frame skipping and a cold boot. The
script uses controller input only. No memory patches, movie or saved
state enter either run. In the paused run the script pauses after each
advance and before reading memory or video. The trace counts from the
first input at one. The run-length file uses `-` for neutral, `S` for
Start, `LRUD` for directions and `ABY` for the face buttons.

The offline suite checks the input, receipt and rejection cases on
every run. Set `XSHARP_TEST_X3_TUNNEL` to `$CAPTURE_ROOT` to repeat the
full private comparison. Keep all binaries, emulator files, memory,
video and logs outside Git.
