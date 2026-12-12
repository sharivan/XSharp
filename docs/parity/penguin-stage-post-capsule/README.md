# Penguin Stage (post capsule)

The 732-input BSNESv115+ movie starts with exactly the last 8,192 captured
bytes of the capsule recording. Play continuously with the strict X1 adapter.
Use the MOVIES, OUT and player variables from the cave instructions.

```powershell
python tools/parity/chain_x1_movies.py --segment "$MOVIES/Penguin Stage (capsule).bk2" docs/parity/penguin-stage-capsule/native --segment "$MOVIES/Penguin Stage (post capsule).bk2" docs/parity/penguin-stage-post-capsule/native --output "$OUT/join"
& $player "$OUT/join/inputs.bk2" "$OUT/join" XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel "$OUT/engine" --initial-camera-bounds --trace-actors
python tools/parity/audit_x1_penguin_post_capsule.py "$OUT/join" "$OUT/engine"
& $player "$OUT/join/inputs.bk2" "$OUT/join" XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel "$OUT/assisted" --initial-camera-bounds --trace-actors --native-cadence
python tools/parity/audit_x1_penguin_post_capsule.py "$OUT/join" "$OUT/assisted"
```

Local frame 26 fires on the last pre-walk update. X enters walk without
displacement and retains VX 256/256. Resetting to stand cleared VX and
changed the muzzle from (2709,668) to (2711,668). The manual ground dash
at 27..50 starts on flat ground. The capsule leaves the pool at 35.
The logic counter repeats at 76, 197 and 549. Independent motion matches
through 75. The assisted diagnostic holds those updates. Its initial
baseline matched motion through 222 and mapped actor events through 186.
The audit writes post-capsule-lifetimes.json for the entire second movie.
