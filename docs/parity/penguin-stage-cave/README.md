# Penguin Stage (entering the cave)

The retained BizHawk 2.11 reference replays the user's BSNESv115+ Rev 1
savestate on its matching core. The capture ran muted on a private desktop.
No observed emulator lag flags. Logic counter $0B9C repeats at local inputs
469 and 472. These are not skipped by the autonomous engine comparison.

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
All mapped events through 334 match (13 allocations, 13 activations and
10 removals). The first RNG difference now occurs at 335, when the third
bat dies in the reference, one frame before XSharp.

X1 walking leaves support at 271. At 272 the controller enters $08/00
without moving and retains VX 376. At 273 it enters $08/02 and integrates
gravity. Enabling the existing delayed fall request in strict X1 restores
exact motion and camera through 319. At 320 XSharp's Y is one pixel lower.
At 273 the host labels the initial descent GOING_UP, so FSM and animation
parity remain open even when motion agrees. Later comparisons include
accumulated drift. See cave-lifetimes.json for unmatched
events and unclassified types. This is not a whole-scene parity claim.
