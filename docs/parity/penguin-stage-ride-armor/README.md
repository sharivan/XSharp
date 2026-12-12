# Penguin Stage (ride armor)

Use the matching BSNESv115+ movie state (BizHawk 2.11, X1 USA Rev 1).
The first 8 KiB of WRAM match the end of the post-capsule movie byte for
byte. Play the three clips together to retain vehicle physics and inputs.
The reference has 604 inputs. Counter $0B9C repeats at 145, 151, 156,
177 and 188. As in the preceding comparison, cadence assistance supplies
the original update schedule. It cannot establish independent timing.

From the repository root after building tools/XSharp.X1MovieParity,
set MOVIES to the movie directory and OUT to a new temporary directory.

```powershell
$player = 'tools/XSharp.X1MovieParity/bin/Debug/net9.0-windows7.0/XSharp.X1MovieParity.exe'
python tools/parity/chain_x1_movies.py --segment "$MOVIES/Penguin Stage (capsule).bk2" docs/parity/penguin-stage-capsule/native --segment "$MOVIES/Penguin Stage (post capsule).bk2" docs/parity/penguin-stage-post-capsule/native --segment "$MOVIES/Penguin Stage (ride armor).bk2" docs/parity/penguin-stage-ride-armor/native --output "$OUT/join"
& $player "$OUT/join/inputs.bk2" "$OUT/join" XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel "$OUT/assisted" --initial-camera-bounds --trace-actors --native-cadence
python tools/parity/audit_x1_penguin_ride.py "$OUT/join" "$OUT/assisted"
```

## First terrain mismatch at ed4d3e6a

The separate rider and vehicle coordinates, velocities, health, rider
visibility, camera and RNG agree through local input 67. At 64..67 the
vehicle contact mask is 1. At 68 it clears and native X advances 1024
subpixels while XSharp advances 768. Both still store VX 1024. At 74 the
vehicle is five pixels too high in XSharp. The first RNG mismatch is 83.
These precede the first counter repeat. The audit reports first differences
and writes ride-lifetimes.json for all 604 inputs, but asserts only the
verified prefix. Actor lifetimes after divergence remain under review.
