# B275 · X2 shaft from the upper room to the last projection

[Palette program](b275-sigma-descent.md) · [Observer](../../../tools/parity/linux_x2_sigma_shaft.py) · [CPU and replay checks](../../../tools/parity/test_linux_x2_sigma_shaft.py)

## Rejecting a reproducible capture

Two early cold starts agreed even though the backdrop was wrong. Changing
the stage at $00:979A left the introduction's graphics in VRAM. The read
at $00:9761 had already chosen the stage job. That earlier experiment
cannot establish visual parity. The new negative control rejects its
first display.

Select stage 5, variant 4 and all three Zero parts at $00:9761 on display
1100, before the job selector becomes $0E. At $00:9E85 on display 1174
prepare the upper stop and camera before preloading the maps. The X
coordinate requested for entry is 3648. The camera starts at (3584,272)
with BG2 at (1792,264). No further writes prepare the route. Use the
controller for movement and Start for the messages. This is a controlled
entrance. It does not measure the route from the stage selection menu.

The CPU executes $00:87AF to recover 512 initial bytes, follows the
stage-five job to resource $0C and decodes its 28,160-byte transfer to
VRAM word $1100. The 880 tiles and 16 initial patterns match bytes
$2000 through $8FFF inclusive in **all 1,016 displays**. The checker
also rejects differences between the two VRAM files.

## Release and movement

At visit 50 ($00:9905) X is at (3592,447). Press Right on the next
42 visits. The last of these leaves X at 3648 + 224/256. The next
neutral visit stores 10 in $0A27 at $08:980A. It survives the forced
wait. Call the release at $29:C3D8 **D0**. X is now at 3632 + 184/256.
Press Right on D1 through D52 inclusive, then release.

At D1 the decrement precedes $08:9717. Eleven independent forks at D0
vary only $0A27. Values 0 and 1 take the startup path and move 256/256
on D2. Values 2 through 10 take the resume path and move 376/256.
Support ends at D50 and D52 reaches X = 948776/256. The two deferred
jobs follow D316 and D463. The CPU control uses its own message and
worker setup, so the comparison starts at release and makes no claim
about elapsed time before D0.

For D0 through D984 the live CPU replay matches all 985 samples of
action, position, velocity, resume counter, lock and camera. The order
and field widths are in `MOTION`. The independent position digest
uses four little-endian signed 32-bit values for X and Y in units
of 1/256 followed by the camera X and Y in pixels.

## Timing, planes and color

The first display in the interval is 3749, after the CPU reached D0 in
3748. The last is 4764. The worker occupies 31 additional displays after
D796. Display indices 796 through 827 inclusive share one dispatch.
They are retained in the image index. There are no lag flags in this
interval. A dispatch count and a display count are different here.

* The display takes its port writes from the preceding callback. TM
  remains $13. On the worker displays only TM is rewritten among the
  observed scroll, color and TM ports. Preserve the previous registers.
* D796 requests $90 at $2131 with fixed RGB (16,16,16). Only objects
  on palettes 4 through 7 subtract that color. The first displayed
  request is index 828. Screen priority and order within the object
  list are separate from the palette gate.
* D816, D835, D852, D868, D883, D897, D911, D924, D936, D948, D959 and
  D970 restore four units each in repeated blue, green, red order.
  The fixed color is nonzero on 174 displays. D981 changes the selection
  to $10. The next backdrop request at D984 is observable in WRAM but
  its first scanout is beyond this comparison.

## Reproduction

Use two new private directories on Linux. Point EMUHAWK at BizHawk
2.11 and provide the approved USA image and firmware. The common
launcher isolates X11, mutes output and runs BSNESv115+ at 100%.
The second run pauses between advances. Omit the three source options
to verify the saved folders again.

```sh
export XSHARP_TEST_X2_SHAFT_VIDEO="$PRIVATE/shaft"
mkdir -p "$XSHARP_TEST_X2_SHAFT_VIDEO"
r="$XSHARP_TEST_X2_SHAFT_VIDEO"
python -B tools/parity/linux_x2_sigma_shaft.py "$r/normal" "$r/paused" \
  --index "$r/index.bin" --emulator "$EMUHAWK" \
  --rom "$XSHARP_TEST_ROM_X2" --cx4 "$XSHARP_TEST_CX4"
PYTHONPATH=tools/parity python -B -m unittest test_linux_x2_sigma_shaft
```

The two runs match on the controller path, 102,211 port observations,
WRAM, VRAM, OAM, CGRAM, sound RAM and every 256 × 224 RGB24 image.
Both logged zero Waterbox mismatches and two X11 BadMatch warnings.
The binary index concatenates the 32-byte SHA-256 of every RGB24 frame
in display order. Its SHA-256 is
`2fad8ceca25f79aa9256fc3273f3fcfc3b76d6890443e4e545312c5ef5440785`.
No screen captures, game data or traces are included. This receipt
covers the original and a CPU control. The host renderer and audio
require their own comparisons.
