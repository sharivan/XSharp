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

## Hell Crusher assemblies

Two local branches start at input 26100 of this same power-on run.
`hcParts` continues the controller file. For `hcUp` hold Left through
input 26355, adding B when `i % 22 < 19` and Y when `i % 11 < 5`,
where `i` is the absolute input number. From 26356 use Y alone. This
changes the attack selection through X's position. Neither route writes
memory. Each branch ran on the same muted BSNESv115+ core in BizHawk
2.11, once at 100% clock speed (suffix 1) and once paused after every
advance (suffix 2). Both retained every native 256×224 video buffer.

| Inputs | Controller TSV SHA-256 | Domain rows SHA-256 | RGBA SHA-256 |
| --- | --- | --- | --- |
| 26101–26550 | `db4adfa79130d348d128a1b2e13c83234026d5e75ddf8a480e2629dfa71db0d9` | `5bb58a34e0eb7c6aeac52c2a32a87b1ce8a2775f709115698bbdd73517af8ca4` | `9b8ee7a04617282d0fd6109ed6c1368a19083fdbfe49833922e539eec59b6f49` |
| 26101–26400 | `9cff9733e0526ad0ae13a4256b74d07fe964e30e2ccf4fc37c96336a3662ed2d` | `2ee19dd78ec581d43df3ed4da1790386f379e7761e643995f0c3a41dfe22e487` | `00d1ff249e84099f2099470a9cd7f69d701e11c29066cb6929375e308ce4a41a` |

Each pair agreed on all three columns. The first branch also matches
the corresponding five domains and RGBA of the cold boot. The TSV has
one absolute input number and one button string per line. The domain
hash excludes the CSV header and covers the full WRAM, VRAM, CGRAM,
OAM and APURAM hash rows. All text uses LF. The private exports use
`<input>.png` and `<input>-<domain>.bin` in each run directory. Only
the first 8192 WRAM bytes are needed for the actor checks.

* For each input from 26220 to the end of each branch, take the last
  submitted cab and arm from WRAM $0D18 and $0D58 one update earlier.
  Match every part in order against the ROM assembly including size,
  flips, tile page, palette, camera and position. The 512 pairs put
  the arm before the cab, including the palette-zero damage flashes.
* At 26234 the old arm crops lost 75 of 1,387 pixels and changed the
  color at 34 more. Drawing the near drill last changed 65 pixels
  inside the 2,742-pixel cab even with its OBJ plane set correctly.
  Group $B5 submits those shapes together. Its first opaque part wins.
* `test_x3_hell_crusher_recording.py` locates an unclipped example
  of each of the 24 assemblies. It reads actual VRAM and CGRAM into
  separate 160×160 canvases with the actor at (80,80). Transparent
  pixels are zero and opaque colors are BGRA with each five-bit
  component shifted left by three. `HellCrusherComposesOrderedPartsAtTheRecordedOffsets`
  checks those four group hashes against the runtime decoder for
  poses 0–10, 11–16, 17–20 and 21–23. These isolate actor geometry
  from occlusion by unrelated actors and the PPU scanline limits.
* The live entry retains $C3 in the low X byte of the enemy record.
  WRAM at input 26234 still has local X 144 + 3/256. Input 26235
  starts the wait at 141 + 195/256. A clean record stops one movement
  earlier at 143 + 64/256. On return the first arm pose lasts five
  visits. The following two poses each last six. CPU tests check both
  horizontal attacks and the full and exhausted effect banks.

## Hell Crusher treads

The separate track record sets +$12 to $0C and leaves OBJ submission
disabled. At $3C:A763 it scrolls a high-priority BG2 strip independently
of the upper body. In the two attack branches, 425 and 275 consecutive
observations starting at input 26126 satisfy both equations.

```text
BG2HOFS = camera X + $0B80 - track X
BG2VOFS = camera Y + $01B0 - track Y
```

The stage already contains the map in scene 8. The 96×48 region starts
at ($0B50,$0190). The first visible line accounts for the SNES one-line
offset. Four consecutive 16×16 cells at ($0B60,$01B0) change together.
The first map of each set is $3C, $48 or $4C. As the integer X changes,
the phase advances once to the left or retreats once to the right,
regardless of speed. It holds at rest. A reused record that retains
$C3 in X adds a movement to the entrance, changing the resting phase.

* Inputs 26230–26232 cover all three arrangements. Extract 18 maps in
  row order, then 16×16 pixels per map, with transparent indices set
  to zero. Each result contains 2,248 opaque pixels on high BG2.
  `X3HellCrusherTrackTests.cs` compares the resulting SHA-256 values to
  the engine's live layout and indexed tile atlas.
* The room uses palette selector 3. The 15 visible entries at CGRAM
  $62–7F remain fixed even during the 89 visits with the cab's hit
  palette. The test compares the loaded colors as little-endian BGR555.
* At input 26234, resolve OAM order first and discard identical colors.
  High BG2 wins over 505 differing pixels on the cab (OBJ2, slots
  38–60). The arm (OBJ3, slots 18–29) wins at 524 pixels over the
  same page. This order is specific to the room's mode 1 display.
* The engine keeps a solid actor for support and contact. Its second
  drawing path is disabled while BG2 owns the tracks. Rooms without
  the four identifying map cells retain the sprite fallback. Removing
  the actor releases the scroll override.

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
