# B164 and B165 · Which Pararoid pixels survive in the first room

**Check the first floor contact at +343, the first omitted draw at
+344 and the new attachment at +404 separately.** The first loses
18 opaque points to BG1. The second has no parasite submission.
The third leaves a 20-pixel tip above the body. At +404 two other
actors obscure the rest of the small pose.

For the reported arm overlap check (153,84) on +727. The native
center wins over a lateral plate and the rear arm. With the isolated
[host order](b165-pararoid-draw.md) the plate wins. Moving the rear
arm cannot repair this pixel while the plate still covers the center.

For the [second encounter](b164-pararoid-return.md), track the
attachment by ID and pointer. Its new slot changes when the
chassis runs and which pieces first appear together.

## How to read the clocks

All inputs through 568 are the private X2 USA Slope Jumps recording.
Each +`s` below is a **synthetic** input after the movie stops. The
[primary continuation](b96-moth-finish.md) runs to +1147. The
alternate continuation shares the [approach](b94-moth-approach.md)
through +425. Hold Right on +426 through +915 with Jump on +509
through +531 inclusive. Both start with the same initial state and
core. No game memory is patched.

A command made at +`s` is visible in the sample ending at
`568 + s + 1`. For example, check the +343 actor at input 911
and its display at 912. At 913 the display lacks that actor.
The last command of each run has no paired display. Keep the
[aligned visits](b164-pararoid-stacking.md) and the user's undated
images separate from these numbers. The two input paths already
differ in low WRAM at +426.

## From the intact tube to the first walk

The first marker enters on +17 and allocates on +18. On +26 all nine
children reach the command and contribute at least one OAM entry.
The chassis at `$0D58` has no sprite of its own. The table gives
the first and last **command steps** with each property on the
primary continuation. The range endpoints can include gaps between
them. Ink means a nontransparent on-screen point after scanline
fetch. Visible also requires the part to win against every other
object and the backgrounds. Rows start at zero.

| Direct page | Part | Command | At least one OAM entry | First ink | First visible rows | Visible steps, first to last |
|---|---|---:|---:|---:|---:|---:|
| D18 | Parasite, later the attachment | 66–1137 | 66–1137 | 66 | 88–103 | 66–1137 |
| D98 | Upper guard | 26–921 | 26–921 | 31 | 156–161 | 31–919 |
| DD8 | Side 02 | 26–891 | 26–891 | 43 | 155–158 | 43–889 |
| E18 | Near arm 06 | 26–833 | 26–831 | 48 | 190 | 48–825 |
| E58 | Center | 26–1066 | 26–1066 | 31 | 158–179 | 31–1056 |
| E98 | Side 04 | 26–891 | 26–891 | 27 | 166–190 | 27–887 |
| ED8 | Rear arm 08 | 26–833 | 26–829 | 27 | 189–190 | 607–823 |
| F18 | Lower piece and feet | 26–1066 | 26–1040 | 33 | 190 | 601–958 |
| F58 | Temporary piece 14/06 | 26–423 | 26–423 | 38 | 175–182 | 38–423 |
| F98 | Temporary piece 15/0C | 26–429 | 26–429 | 33 | 160–167 | 33–429 |

The [tube replacement](b94-moth-approach.md) changes eight foreground
words on +284, with the transfer one service later. Their world
coordinates span X=2912–2975 and Y=336–367. The landing at (3017,443)
is elsewhere. On the primary path, for **every** paired command
from +66 to +727, BG1 at screen X=160–239 has zero high opaque
samples at Y=190 and 80 at Y=191. At X=203 the first word is
`$0908`, palette index 47. The second is `$2C8D`, index 57.
The effective offsets are (2816,257), including the vertical
one-line adjustment. In the turn control Y reaches 259 on +727.
Both lines are high there. Check the scroll before transferring
a screen threshold to another frame.

| Visit | D18 pose | OAM cells | Ink | First OBJ | Visible | Visible Y |
|---:|---|---:|---:|---:|---:|---:|
| +66 | B9 | 1 | 45 | 45 | 45 | 88–103 |
| +138 | BA | 8 | 112 | 112 | 112 | 81–110 |
| +211 | BB | 19 | 185 | 185 | 185 | 72–122 |
| +284 | AD | 16 | 270 | 270 | 270 | 82–101 |
| +306 | B1 | 16 | 401 | 401 | 401 | 36–60 |
| +342 | B1 | 16 | 401 | 401 | 401 | 161–185 |
| +343, +345 through +403 on odd visits | B1 | 16 | 401 | 401 | 383 | 168–190 |
| +344 through +402 on even visits | Omitted | 0 | 0 | 0 | 0 | — |
| +404 | C7 | 2 | 68 | 20 | 20 | 146–149 |
| +409 | C8 | 2 | 68 | 50 | 50 | 140–149 |
| +416, +417 | C9 | 2 | 68 | 62 | 62 | 136–149 |

At +343, (203,191) selects BG1 over slot 22. Turning off BG1
restores the OBJ. The [60-update timer](b164-pararoid-stacking.md)
produces exactly 30 omissions. At +404 the parasite moves behind
the seven main parts, with its origin at (3022,444). Of 68 points,
five lose to D98 and 43 to E58. None loses to the floor. Only
E58 covers the small pose at +409 and +416. The horizontal bit
clears at +417. The temporary pieces have independent retirement
times. On +424 and +430 their command entries are gone.

At +66 ED8 has 201 points, 138 first among objects and zero visible.
At +607 it has 201, 132 and **two**. F18 first contributes a visible
row on +601, disappears again and returns on +605. On the alternate
route its first visible point comes on +605 and the next on +608.
The first ED8 point remains on +607. The alternate chassis and
all seven main parts turn on +668. D18 changes its horizontal bit
one visit later. Across the following 247 displays, E98 beats ED8
at 12,499 distinguishable positions. No E58 versus ED8 overlap
with either one winning in distinct colors occurs in that interval.

## What the renderer order can change

The [seven pixel checks](b165-pararoid-draw.md#seven-opaque-controls)
give coordinates and slots. The following count changes only the
order of the seven parts. Keep the fetched pixels, all other
objects, their clipping and the actual scenery fixed. Only compare
a complete contiguous group at OBJ priority 2. Use the first opaque
point per part and compare 15-bit colors. Counts are screen points
summed across displays, with at most one changed winner per point.

| Native winner → winner with the measured host order | Primary, 793 complete groups | Turn, 889 complete groups |
|---|---:|---:|
| Upper guard → center | 120,341 | 134,094 |
| Upper guard → side 04 | 5,112 | 5,987 |
| Near arm → center | 4 | 257 |
| Center → side 04 | 45,210 | 46,982 |

The near arm wins over the center on two primary displays, first
at +605. On the alternate path it does so on 20 displays from
+703 to +726. A wrong order can therefore be hard to see on the
first approach. These are sensitivity counts with native geometry.
They do not measure errors in the Windows framebuffer. The
[managed control](b165-pararoid-draw.md#scope-and-reproduction)
isolates actor insertion at `ca446c28` and `b278f85d`.

## How the measurements were checked

The [observer](../../../tools/parity/linux_x2_pararoid_order.py)
checks each queue append at `$00:D8A7/D8BC/D8D1/D8E6/D8FB/D910`,
then the counts and words at `$00:D291`. It follows X at `$00:D42A`
through `$00:D29D`. See the [selector and direct-page fields](b164-pararoid-stacking.md)
and [camera control](b95-moth-parts.md). For each command it
[projects the component records](../../../tools/parity/native_obj_order.py)
after 16 reserved HUD slots and compares them with the following
544-byte OAM image. It reads that display's VRAM and CGRAM and
checks the mode and layer enables on each visit. In Mode 1 with
`$2105 = $09`, BG1 high can cover the first opaque OBJ at priority 2.

| Measured quantity | Primary | Turn |
|---|---:|---:|
| Paired commands and displays | 1,146 | 914 |
| Actor submissions | 18,510 | 14,883 |
| OAM cells after the reserve | 75,674 | 62,769 |
| Maximum objects and tile columns per line before fetch clipping | 29 / 41 | 28 / 40 |
| Displays with a line above 34 tile columns | 153 | 54 |
| Such lines | 434 | 106 |
| Points whose OBJ color changes under the 34-column limit | 690 | 107 |
| OBJ2 wins at tracked intersections | 2,226,359 | 2,101,378 |
| BG1 high wins there | 783,189 | 654,642 |

Fetch visits the retained objects in descending OAM index and
their tile columns from screen left to right. After 34 columns
the remaining columns are lost. Compare **all 256 positions**
of each affected row against the isolated OBJ view. The first
color loss is at +423, (175,188), slot 16. A row with more than
32 candidate objects fails this control. These runs cannot resolve
that separate selection rule.

The primary path compares composite, OBJ only, backgrounds only and
BG1 disabled. At 732,260 points a tracked first OBJ is restored by
removing BG1. The turn path compares composite and OBJ only. The
checks cover all retained on-screen points with a tracked actor,
including those behind an unrelated object. Equal colors alone
cannot distinguish two owners. Per-pair counts in the
[measurements](b164-pararoid-display.json) require distinct colors
and can share a winner at a three-way overlap. The fixed-order
counts above avoid this duplication. The earlier [CPU defeat
control](b96-moth-finish.md) covers falling pieces, fractions and
retirement independently.

The [X1 road](b164-b165-x1-road-order.md) and [X3 Earth](b164-b165-x3-object-order.md)
controls separate common OAM arbitration from each game's
submission order. Room two and forced slot reuse have separate
CPU evidence. They still need matched displays and a stage-level
host comparison. No player image has been dated from these trials.

## Reproduce

Use Linux, Xvfb, Mono, BizHawk 2.11 with Lua and BSNESv115+, Python
with Pillow, the private movie and the matching X2 USA ROM and CX4
firmware. Set `XSHARP_TEST_ROM_X2` to the same ROM. From
`tools/parity` choose two fresh private directories outside Git.

```bash
python -B linux_x2_pararoid_order.py --primary "$PRIMARY" --turn "$TURN" \
  --capture --emulator "$EMUHAWK" --movie "$SLOPE" --rom "$XSHARP_TEST_ROM_X2" --cx4 "$CX4"
XSHARP_TEST_PARAROID_DISPLAY="$PRIMARY" XSHARP_TEST_PARAROID_TURN="$TURN" \
  python -B -m unittest -v test_linux_x2_pararoid_order
```

Omit `--capture` to verify existing trials at their original paths.
Use `--write` to regenerate the public JSON. `actors` uses
[first, last, count]. Each `attachment` row gives group, pose,
attributes, world X/Y and accepted cells, then the three point
counts and the first/last Y of ink and visibility. A `winners` row
adds the total distinguishable positions, first X/Y, slots and
colors to its step range. `fixedOrder.samples` preserves just the
coordinates, winning slots and participating slot, owner and color
numbers. No screen or memory dumps are distributed.

Each process logged one Waterbox hash warning and two X11 BadMatch
messages. All six reached the declared endpoint. Within a given
input path the low WRAM bytes, state log and five memory-domain
digests match across every renderer configuration. These checks
do not establish compatibility with arbitrary savestates.
