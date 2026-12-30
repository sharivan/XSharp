# B98 and B99 · A blinking S-38, then a refill on foot or in the air

**X2 USA.** The large drop meets X with 27/28 HP. It requests
eight points and awards one. Counting contact as zero, HP rises on
4, the item releases the hold on 5 and X moves on 6. The airborne
image changes by ten pixels on 1 because the item stops covering X.
The animation remains on the same cell.

These are controlled continuations of the private 568-input Slope
Jumps recording. The numbers prefixed by + count subsequent inputs.
The [original approach](b96-moth-finish.md) continues without
changes through +1147. From +1148 to +1230 hold Right. In the
airborne trial also hold Jump through +1178. Neither trial loads an
intermediate state, changes RAM or supplies a collision result.

## Final blasts in the normal image

The body in $0D18 occupies all 180 visits from +959 through +1138.
The [object list](b164-pararoid-display.md) submits it on 90 even
values of $09CC, beginning with 106 on +959. Resolve each command
against the following displayed sample. There are **90 visible
blinks**. On 86 of them all 401 opaque points of the parasite win.
The four partial blinks are as follows.

| Command | Body points visible | Higher objects and points covered |
|---:|---:|---|
| +959 | 343 | $1878 × 2, $1898 × 38, $10D8 × 18 |
| +961 | 318 | $1878 × 4, $1898 × 37, $18D8 × 42 |
| +963 | 322 | $1898 × 35, $18D8 × 44 |
| +965 | 348 | $18D8 × 53 |

The last visible body command is +1137. Across the 180 visits,
35,817 of 36,090 possible body points reach the normal picture.
All 273 losses above are object overlaps. No blast removes an
entire submitted body. This is a check of the original renderer.
Compare the Windows host's composite at the same four commands
before concluding that an absent frame is a lost actor.

## Camera and item handoff

The [room lock](../native-code/x2/x2-actor-pararoid-s38.md)
stores three words at $7F:CDB1, $7F:CDB3 and $7F:CDB5. The test
runs $01:C395 with the camera requests from +17 and X's already
advanced coordinate from +18. With 16-bit A and byte indices,
$01:C3A5, $01:C3AC and $01:C3B3 save 3312, 256 and 256. These
addresses lie outside the 8 KiB observation. The release restores
maximum X to 3312 on +1139. The left limit stays 2816.

* On +1139 the body frees its slot. The vacant item record at
  $1518 receives ID 2. The previous signed upward speed is −55.
* On +1140 the initialized item contributes 124 opaque points.
  On +1141 [the fresh rising substep](../native-code/x2/x2-shared-01d205.md)
  at $01:D49B increments +$03. $01:D4A1 selects upward speed 757.
  The routine returns at $01:D4B4 without submitting it. On +1142
  the first integrated rise gives 702 and the same 124 points return.
* On contact the item acquires +$27 = 8 and the player queues $98.
  The item is still visible on that command. On the next one it is
  absent, but its slot remains occupied until the first free move.

## Player timing and occlusion

| Route | Contact | Award | Release | First free | Image and ticks, contact → free | Visible X points, contact → held |
|---|---:|---:|---:|---:|---|---|
| Walk | +1176 | +1180 | +1181 | +1182 | 12/3 → 12/2 | 527 → 527 |
| Jump | +1160 | +1164 | +1165 | +1166 | 25/4 → 25/3 | 468 → 478 |

The jump uses raw image $99, with the high bit masked to look up
pose 25. Include X's three fixed companions. Every point retained
from contact keeps its color. Removing the item reveals exactly ten
more points on the jump and none on the walk. From 1 through 5
the complete visible map of X is identical. On 6 it translates by
(+2,0) or (+1,−2) integer pixels with all colors preserved.

The [ordinary health routine](../native-x2-health/README.md)
at $01:D5EE sets $1F25..2B while leaving $1F24 clear. $08:DC64
preserves (action, step) as (4,2) or (6,2). $08:A734 runs on
1–5. The $01:D62A countdown runs on 1–4 and $01:D64D writes HP
on 4. On 5, $01:D65F releases the gates and $08:DC9C requests
$84 or $86. $08:962B consumes the saved step on 6.

In subpixels, X advances by 376 horizontally in both cases.
Upward velocity stays 595 during the airborne hold, then falls
to 531. A paired CPU trial clears only the item occupancy just
before contact. Its first subsequent move matches the collected
route's move on 6, including both fractions, velocities and
animation time. The [compiled control](b99-moth-managed.md)
also checks why supplying the previous player position delays
only the airborne pickup.

## Reproduction and limits

Set `XSHARP_TEST_ROM_X2` to the pinned private X2 USA image and
`XSHARP_TEST_X2_REFILL` to a private parent directory outside Git.
Use a muted Linux BizHawk 2.11 installation, Xvfb, the recorded
BSNESv115+ core and the matching CX4 firmware.

```sh
python tools/parity/linux_x2_moth_refill.py --root "$XSHARP_TEST_X2_REFILL" \
  --capture --emulator "$EMUHAWK" --movie "$SLOPE_JUMPS" \
  --rom "$XSHARP_TEST_ROM_X2" --cx4 "$CX4"
python tools/parity/test_linux_x2_moth_refill.py
```

Omit the capture options to recheck existing private runs. Each
route has 1,799 observations in each of two views. Low WRAM and
all five domain digests agree within each pair. All four runs share
the 1,716-observation prefix. The stage simulation tracks controller
one. Only display observers start late, on +938 or +1147.
The emulator logged a Waterbox hash warning and X11 BadMatch
messages. The checks independently require the pinned core file,
the recording and firmware, image dimensions and decoded colors.

The CPU resumes at +1138. For each route the next 92 passes match
$09CC and $09D6..1D17 inclusive, plus six camera words. Across
292 walk and 83 jump commands the visibility checks compare
187,061 and 42,629 selected screen positions respectively in each
view. They cover X, the parasite and the drop. Other pixels, audio,
full engine playback and moving support remain outside this result.
