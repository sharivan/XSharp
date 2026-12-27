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

The transfer-timed comparison uses the same joined inputs without
cadence assistance. For this audit, both a two-segment chain and a
three-segment chain continuing into Ride Armor are accepted. The
post-capsule checks end at joined input 2341 in either case.

```powershell
& $player "$OUT/join/inputs.bk2" "$OUT/join" XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel "$OUT/scheduled" --initial-camera-bounds --trace-actors --transfer-timing
python -B tools/parity/audit_x1_penguin_post_capsule.py "$OUT/join" "$OUT/scheduled" --scheduled
```

Local frame 26 fires on the last pre-walk update. X enters walk without
displacement and retains VX 256/256. Resetting to stand cleared VX and
changed the muzzle from (2709,668) to (2711,668). The manual ground dash
at 27..50 starts on flat ground. The capsule leaves the pool at 35.
The logic counter repeats at 76, 197 and 549. Without transfer timing
or assistance the exact prefix ends at 75. The [object queues](../penguin-stage-cave/graphics.md)
account for 76 and 549. The [main pass](main-task.md) accounts for 197.
With transfer timing and zero assisted holds the comparison covers all
732 inputs. The audit checks player and actor updates in 45 transitions
around these waits, verifies the clock source in the report, and writes
post-capsule-lifetimes.json for the entire second movie.

## Flammingle collision and lifetime

Local frames use the second movie's input numbers. In both complete checks the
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

## Reuse of enemy and player-shot records

The camera scanner on USA Rev 1 calls $82:82AC at $80:DD50. The enemy
allocator at $82:8321 looks for a free routine word. The scanner writes
the integer position at +05 and +08. The fractions at +04 and +07 survive
both initialization at $82:827D and release at $82:8398. The initial camera
scan needs the same vacant records as a partial movie import. A live owner
keeps its own record. No later clip boundary reloads the pool.

At the start of the capsule recording, vacant $0EE8 already has fractions
$7C and $BD. The stationary Flammingle at post-capsule 182 and Jamminger
at 309 both inherit them. At 323 the latter aims from integer (3713,728)
at (3643,719). At $84:A081 the first angular threshold compares 70 to
8 times 9. Starting with zero fractions drops the origin to Y 727, so
the comparison becomes 70 against 8 times 8. The intended velocity of
(-744,-186) in screen subpixels changes to (-768,0). The second aim at
324 also supplies different slowdown components. After the lethal update
at 326 the native position still holds fractions $8F and $00.

The next Jamminger inherits those bytes at 368. At 383 its X is
3872 + 209/256. The integer left edge of its $86:D0C2 box and the right
edge of the semi-charge's $86:BE25 box both equal 3862. The inclusive
comparison at $84:9C0E therefore hits. The enemy clears on that update
and the shot remains active. The RNG is 7732, then 23182 at 384. A
one-update delay produces 2582 at 383 and reconverges at 384.

The separate $82:833E weapon bank starts with $C0 in $1228 +04 and
horizontal speed 1536. The capsule's first full-charge muzzle at 85
retains both values. At post-capsule 26 the pellet starts at 2709.75,
then moves by 4.25 to 2714. Both complete checks cover these shot samples,
all 267 occupied records across six pursuits including controller and
animation clocks, the lethal boundary and the next Flammingle at 389.
The baseline without timing checks muzzle samples through the first 75 inputs.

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
