# Penguin Stage (entering the cave)

The retained BizHawk 2.11 reference replays the user's BSNESv115+ Rev 1
savestate on its matching core. The capture ran muted on a private desktop.
No observed emulator lag flags. Logic counter $0B9C repeats at local inputs
469 and 472. The default comparison runs without the transfer model.
See [object graphics and stage timing](graphics.md) for the opt-in
scheduler, independent workload tests and source evidence.

The end of the opening and this movie's frame zero share all 8192 captured
WRAM bytes. Chain the inputs without restoring XSharp at the boundary.
The first 158 opening inputs remain outside the gameplay adapter. The
combined CSV uses global frames. Cave input 1 is global 992. The actor
report uses local frames, excluding already-live actors from new spawns.

## Reproduction

From the repository root with the original movies available and an empty
working directory, set MOVIES and OUT in the shell. Run the following in
PowerShell after building tools/XSharp.X1MovieParity.

```powershell
python tools/parity/chain_x1_movies.py --segment "$MOVIES/Penguin Stage (begin).bk2" docs/parity/penguin-stage-begin/native --segment "$MOVIES/Penguin Stage (entering the cave).bk2" docs/parity/penguin-stage-cave/native --output "$OUT/join"
$player = 'tools/XSharp.X1MovieParity/bin/Debug/net9.0-windows7.0/XSharp.X1MovieParity.exe'
& $player --verify-muted-channel-factory
& $player "$OUT/join/inputs.bk2" "$OUT/join" XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel "$OUT/engine" --start-frame=158 --trace-actors
python tools/parity/audit_x1_penguin_cave.py "$OUT/join" "$OUT/engine"
```

## Continuous comparison and Batton Bone corrections

The inherited bombs disappear at local frames 42 and 122 on both sides.
The first five Batton Bone placements originally appeared at 151, 251,
286, 315 and 335 in XSharp. Using the camera scanner ($00:DC61) gives
157, 244, 289, 311 and 331 in both replays, with activation one update
later. The first bat matches to 1/256 pixel through its last live frame.
Its movement precedes the weapon check ($87:A07F). Checking after its
controller update moves destruction from 206 to 205.

At $87:A09E the nonzero variant selects drop row 1. The call at $87:A0A9
targets $84:A37F on USA and $84:A384 on Rev 1. Both start with the same
three shifts, decrement and RNG call. The first kill consumes a draw even
without an item. The second allocates large ammo at 308, active at 309.
Rev 1 $84:A3B9 loads variant 02 for small health, distinct from the 01
used for small ammo. The item at 377 activates at 378 and leaves at 407.
All 28 mapped allocations, 28 activations and 29 removals through 468 match.
The second bat starts its dive at 274. Rev 1 $87:A250 calls $84:A081
with integer coordinates. The 68/109 ratio falls below the 5/8 boundary
in the $86:BB5A lookup, selecting direction 26 and velocity (-229,114)
in 1/256 pixels per update. Rounding atan2 instead changed the trajectory.
Large ammo now appears at X 1752 on 308 and disappears on 452.

X1 walking leaves support at 271. At 272 the controller enters $08/00
without moving and retains VX 376. At 273 it enters $08/02 and integrates
gravity without returning to the rising pose. At 320 the grounded probe
can already reach the slope but the falling center has not touched it.
At 321 Y resolves to 1254 + 169/256, keeping the fraction from the fall.
At 322 walking starts at VX 456. At 331 the rear foot still reaches the
solid base of the descending slope after the center crossed the edge.

The camera holds top 1135 through the jump at 333 and top 1231 at 372.
Upward tracking at 736 places the player at screen Y 96, while downward
tracking uses Y 128. Applying this vertical band in strict X1 prevents
two premature bat respawns. Explicit level tracking bounds take precedence.

In the baseline without transfer timing, motion, camera and RNG match
through local input 468. At 469 and 472
video counter $0B9E advances while $0B9C, player X and RNG hold. These
are the only two such steps in the capture. WRAM $0E68..$1D07 also
remains byte-identical across each step. XSharp
keeps advancing in this unassisted run. Later comparisons include
accumulated drift. See cave-lifetimes.json for unmatched
events and unclassified types. This is not a whole-scene parity claim.

## First Spiky and semi-charged shot

For a diagnostic that holds the two logic updates identified above, also run
the following commands after the unassisted replay. Keep the outputs separate.

```powershell
& $player "$OUT/join/inputs.bk2" "$OUT/join" XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel "$OUT/assisted" --start-frame=158 --trace-actors --native-cadence
python tools/parity/audit_x1_penguin_cave.py "$OUT/join" "$OUT/engine" --assisted "$OUT/assisted"
```

Camera left 2176 at 696 admits the column containing (2448,1415).
Slot $0EE8 retains fractions CB/2E. Spiky activates at 697. Its shell
falls from 2 HP to the exposed wheel's 1 HP on 712. The same shot still
overlaps at 713, setting HP byte 80. The wheel disappears at 714.
The unsuppressed death path draws once from drop row 1 (Rev 1
$82:9F2E to $84:A384, Rev 0 $82:9F27 to $84:A37F).

The shot in $1228 starts at (2327.75,1407) on 695. Rev 1 $81:A34A
and $81:A578 (Rev 0 $81:A340 and $81:A56E) follow the horizontal
gun offset while preserving the initial Y. The collision descriptors
at $86:BE21 advance in four steps. Flight uses $86:BE31 from 705
and moves six pixels per update. The last occupied frame is 734.
The diagnostic checks both trajectories to 1/256 pixel. It does not
validate the graphic displayed at each step or other weapon poses.

## Camera and capsule

The X1 minimum at the vertical shaft is 2304. The 31-pixel lock
produces a half-pixel center. Rounding after the clamp prevents a
subpixel remainder from stopping camera motion at 2305 on 1293.
The capsule enters the upward camera strip at 1727 and activates
at 1728. No per-level position exception or movie frame trigger is used.
At 1848 the camera completes ordinary tracking at (2361,529).
It approaches (2480,512) by two pixels per axis starting at 1849.
The reverse movement starts at 2750. X retains Y 657 + 243/256
through the grounded wait and return to idle. Action $1E/00 at 1848
retains image $1B at $0BBF from the previous falling frame. Grounded
wait $1E/04 installs image 0 with 80 ticks left at 1849. The scene
requests idle $00/00 at 2749 after the final wait update. Idle $00/02
clears velocity at 2750. X1PlayerWaitNativeTests compares the controller
image and timer ($0BBF and $0BBB) against the recorded 901 updates
from 1849 through 2749. The assisted replay checks FALL then STAND
through this transition. These tests do not compare rendered pixels.

The unassisted replay also matches the capsule allocation and activation
frames. With the two held updates, all 2838 input frames match for position,
velocity, camera, HP and RNG. All 70 allocations and activations match.
All 71 removals also match. The assisted audit is separate from the
archived unassisted CSV. Without the holds, 63 allocations, 63 activations
and 65 removals match on the same frame over the full recording.

### Batton Bone pursuit and retirement

X1 Rev 1 $87:A3AE uses the direct-page slot address in the flap period
20 + (((slot >> 5) + $0B9C) & 3). Slot $0E68 initializes at 412 and
849 with counter low bytes 41 and 220 decimal, giving 20 and 23 frames.
At 1455, home Y 1287.703125 minus Y 1095.71875 is less than 192,
but $87:A3EC subtracts the integer words, reaching the 192 threshold.
Return starts at 1456 and the first 2.5-pixel rise follows at 1457.
$87:A0FA calls $82:806E after movement. The assisted audit compares
both positions at 1/256 pixel through frames 411–811 and 848–1581,
with removals at 812 and 1582.

## Capsule recording and center slope contact

`Penguin Stage (capsule).bk2` starts from a different save state. The
opening position, camera, and RNG differ from the end of the cave recording.
Run the capsule recording separately with `--initial-camera-bounds`. This
reads the four camera limits in the first captured frame ($1E56 through
$1E5D) and populates the visible proximity placements at the new camera
position. The replay still inherits the object pool from checkpoint warmup.

This recording exposed an overlap between the center slope sample and a
side probe touching solid ground. The combined collision flags classified
the support as a block, which caused the general floor adjustment to shift
the standing player up one pixel. A matching center slope sample now
preserves the standing or walking player's vertical coordinate. The
regression test uses a slope and an adjacent solid tile.

The reference camera arrives at frame 158. The capsule leaves its wait
phase at 160, queues the hologram at 167, and the child initializes at
168. The engine now waits for two consecutive camera observations at the
target and initializes the queued child on the next update. The camera
returns at 897 and position, velocity, camera, HP, and RNG agree through
frame 935. Run `python tools/parity/audit_x1_penguin_capsule.py <capture> <replay>`
on playback using `--initial-camera-bounds --trace-actors` to check these
boundaries. The test ran muted with no held updates.

At frame 936 the engine used to clamp X to Y 639 with zero vertical
velocity. The generic surface sweep now skips geometry owned and resolved
by the player's active contact controller. The two halves of the floor
probe inherit the same exclusions. The capsule's base no longer clamps
X prematurely. Both runs retain 384/256 downward speed and Y 639 + 118/256
on that frame. The inner hitbox schedules acquisition at 946. Its first
update is at 947, after the final free walking step. That step adds
376/256 to the previous fraction of 136/256, leaving a zero fractional
byte. The store at $87:CCD4 replaces only the integer X word. The host
now centers X during the first acquisition update and retains the
fraction supplied by that last step.

The stationary scene now records confirmed floor support before releasing
the player. This preserves pre-walk at 1489 and the 256/256-pixel step at
1490. Position, velocity, HP and RNG match on all 1,609 input frames.
At 943, camera tracking discards the old movement when the focus reaches
the same coordinate. This removes the extra two-pixel movement.

Camera position matches on all 1,609 input frames, including the previous
vertical mismatch at 1563–1577. At 1563 the reference's requested lower
bound ($1E6E) changes from 1280 to 512 without changing its effective
bound ($1E5C). At 1564 the effective bound becomes 538. It contracts by
two pixels per update until it reaches 512 at 1577, and the camera reaches
512 at 1578. Strict X1 player tracking now retains the effective bottom
during the request update and one final follow update, then contracts it
from the visible bottom by two pixels per tick. Other profiles and direct
camera positioning keep their existing bounds. The audit checks both WRAM
fields and both camera axes without a transition exception.

### Capsule shot lifetimes

The adapter reads held Shot ($0BDF bit $40) once at startup along with the
charge countdown ($0BFF), phase ($0C00), palette timer ($0C02), level
($0C03) and palette index ($0C2A). Active sound is inferred from phase 4.
The X1 dialogue masks actions but retains held Shot in input history.
At 897 the player resumes charging without a new pellet. On the first
acquisition update the capsule clears its player's outstanding shots.

| Projectile | Allocation and first active frame | Removal |
| --- | ---: | ---: |
| Full | 85 | 114 |
| Pellet | 89 | 122 |
| Semi | 930 | 947 |
| Pellet | 936 | 947 |
| Pellet | 943 | 947 |

All five lifetimes match. The capsule was already active at frame zero.
The viewport adapter now matches an active idle $4D in the initial enemy
pool to its queued X1 placement by integer X and Y. It completes that
spawn before the first input and restores the idle animation cursor
(+$14, $AF:B6E5 through $AF:B6EE in three-byte steps), remaining time
(+$13) and image (+$17). The recorded starting entry is 0, image 1,
with eight updates remaining. Initializing from scratch had delayed the
first image change from 8 to 11 and held the wrong image during the
camera wait. The audit compares all 1,610 body samples to the animation
table and checks the mapped lifetime events, including extra activations.
No later sample drives the simulation. Unmapped effects, other initial
actor states and pixel-level rendering are outside this comparison.

Reproduce with the same shell variables and built player as above, using
a fresh output directory. The retained capture contains no movie inputs.

```powershell
python -c "import gzip,pathlib,shutil,sys;p=pathlib.Path('docs/parity/penguin-stage-capsule/native');d=pathlib.Path(sys.argv[1]);d.mkdir();shutil.copy(p/'metadata.json',d);shutil.copy(p/'frames.csv',d);(d/'scene.bin').write_bytes(gzip.decompress((p/'scene.bin.gz').read_bytes()))" "$OUT/capsule"
& $player "$MOVIES/Penguin Stage (capsule).bk2" "$OUT/capsule" XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel "$OUT/capsule-engine" --initial-camera-bounds --trace-actors
python tools/parity/audit_x1_penguin_capsule.py "$OUT/capsule" "$OUT/capsule-engine"
```

### Dash from the slope onto level ground

The capsule recording has one ground dash. At frame 1566 the center
collision tile in the imported layout is slope $09. At 1567 X reaches
the level floor ($3B) at X 2656 and stops descending. Frames 1568–1577
retain action $14 and advance by 885/256 pixel per update, for a total
of 34.57 pixels on the level floor after the transition.

The trace's $0BFA countdown decreases from 31 at 1546 to zero at 1577.
In X1 Rev 1, $81:8994 decrements direct-page $52 (WRAM $0BFA);
`BPL` continues the dash while the result is nonnegative, and otherwise
the code jumps to $81:9713. The trace enters $20/00 at 1578 without
horizontal motion. The recording establishes timer expiry for this
pass. It does not exercise an immediate cancellation at the slope seam.

The host previously lost ground contact near the seam. When a grounded
center probe leaves a slope for a solid floor within its reach, the
movement now follows the floor and preserves the fractional Y coordinate.
The synthetic regression covers both directions. In the uninterrupted
replay XSharp remains in DASH through 1577, enters POST_DASH at 1578, and
stands at 1586. X, Y and both velocities match throughout the dash.
The audit checks both the motion and these state transitions.
A separate run starting at 1538 could not reproduce the dash from movie
inputs alone because the capsule's demonstration supplies those inputs.
