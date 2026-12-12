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

## First continuous comparison

The inherited bombs disappear at local frames 42 and 122 on both sides.
The first Batton Bone spawns at 157 in the reference and 151 in XSharp,
then dies at 205 versus 206. The first RNG discrepancy is at 205.

X1 walking leaves support at 271. At 272 the controller enters $08/00
without moving and retains VX 376. At 273 it enters $08/02 and integrates
gravity. Enabling the existing delayed fall request in strict X1 restores
exact motion and camera through 319. At 320 XSharp's Y is one pixel lower.
Later comparisons include accumulated drift. The audit checks only the
validated prefix and inherited bombs. See cave-lifetimes.json for unmatched
events and unclassified types. This is not a whole-scene parity claim.
