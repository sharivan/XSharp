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
After restoring Flammingle collisions the assisted motion prefix reached
652 of 732. Correcting boarding and the camera extended exact assisted
motion and camera to all 732 inputs. The unassisted prefix still ends at 75.
The audit writes post-capsule-lifetimes.json for the entire second movie.

## Flammingle collision and lifetime

Local frames use the second movie's input numbers. In the assisted run the
first body occupies enemy slot $0EE8 at 182. HP (+$27, low seven bits) is
8 at 183, 4 at 198, 2 at 207 and 0 at 215. The slot clears at 216.
On frame 207 shot $1268 enters routine 08. On 215 shot $1228 (type 06)
enters routine 06 and the overlapping Jamminger at $0F28 also dies.
Both shots clear on the next update. Resolve the body after projectile
motion and allow other receivers of a lethal X1 dash shot to process it
during that update.

Bodies allocated at 244, 291 and 389 remain allocated through 732, even
when outside the viewport. The recording does not revisit the destroyed
placement. PenguinPlacementReturnsAfterRemovalAndCameraReentry tests the
engine's camera re-entry separately, including the placed Ride Armor.
It exercises offscreen retirement and the final Kill/removal path twice
per placement, without simulating vehicle overheating.

## Upper camera lock and neutral vehicle

At 447 the camera follows to Y 747. WRAM $1E5A then progresses through
755, 761, 766 and 768 at 448..451. Crossing the checkpoint at X 4352
leaves this active lock in place. At 642 the next trigger requests 256.
The observed edge retreats to 766, 764 and 762 before opening to 256.
The camera follows the previous effective edge. The two-pixel release
rule is inferred from this trace and scoped to strict X1.

The $2F/01 event allocates at 589. $83:C5FD creates the neutral vehicle
in $0E18 at (4640,912) with facing bit $40 clear, then terrain alignment
settles it at Y 910 by 592. The $86:BB4C entry box is centered at X+16
for this facing. $83:8152 calls $84:9C0E before player movement. Integer
X 4640 at 661 is outside, X 4642 at 662 reaches the inclusive boundary.
At 663 the vehicle enters routine $14 and X enters state $2C. $83:8747
replaces only integer coordinates. Stored VX remains $0178. The replay
checks vehicle location and rider visibility from 590 to the end alongside
player motion, camera and HP. It does not assert every rider animation.

## Collision and drop order

At input 181, three updates after jump preparation, the full shot starts
at Y 651. A muzzle two pixels higher kills the first Jamminger at 185
instead of 187. Process hits after its motion. The row-one draw at 187
advances RNG from 6029 to 18131 and creates a large health pickup that
clears at 191. Flammingle uses row zero before drawing explosion offsets.

With the reference update cadence, position, stored velocity, camera, HP
and RNG agree for all 2,341 chained inputs. In the second clip the mapped
events agree on 28 spawns, 28 activations and 26 removals. These counts
exclude unmapped effects and the vehicle handoff, which has a separate
check. The vehicle stays at Y 912 through 591. Its first floor correction
occurs at 592. Independent playback still diverges at local input 76.
