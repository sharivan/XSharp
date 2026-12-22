# X3 Walk Blaster

Review used the supplied X3 image with SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`, the existing assembly $59 poses and the WalkBlaster entry in `docs/enemies/native/projectile-source.json`.

- $07:E65D–E78A starts 10 pixels above placement. Walk and reverse use separate scripts. The terminal flag is sampled on every update and the counter starts at six. Zero-flag updates probe clearance and support using different masks. $07:E88C–E931 applies the low-nibble displacement once per pose and chooses a crouch when the player shot count increases within 112 horizontal pixels.
- $07:E7E2–E877 and the script table at $3F:9D5E drive the high and low recoil poses. The low shot holds for 16 updates before the next decision. An active player shot repeats the low attack. `PlayerShots` uses the engine's live or spawning switch-blocking weapon convention as a proxy for $0A0D.
- $07:E932–E98F uses the pairs at $06:C2D3. High and low muzzles are 32 and 4 pixels forward with vertical offsets of -3 and +16. The existing successful-allocation cue is preserved. $3A:F980–FA47 gives horizontal speed 3, contact damage 1, two ticks per image, 64 contact updates and 32 further movement updates. Flight remains independent of the body.
- $07:E6CC–E6FE queues the next routine after lethal damage. The offscreen branch skips both explosion and drops. The unsupported-center path applies quarter-pixel acceleration until its terrain probe detects support.

`X3WalkBlasterReviewTests.cs` covers reverse stepping, the seventh terminal update, both muzzle directions, the 111/112 boundary, repeated low fire, independent projectile expiry and death before a scheduled shot. These cases target the former idle controller and generic muzzle and lifetime behavior.

## Receivers and effect requests

Event 28 at $06:E351 specifies contact 3, HP 15 and damage receiver 02.
The standing record at $06:C2AF has center (-4, 5) with half extents (21, 19).
The low record at $06:C2B9 has center (16, 18) with half extents (28, 7).
Mirror horizontal offsets for right facing. $07:E77D selects low posture on an
incoming shot and $07:E835 does the same during a normal attack. $07:E867
restores standing bounds at the end of the rising animation.

At the crouch end marker $07:E845 requests stationary effect 10 twice.
$07:E990 indexes $06:C2E3 with facing and request number. The offsets are
23 and 39 pixels behind the actor, 22 pixels below its origin. Each request
uses the small effect pool independently. A repeated low shot skips this step.

## Flight and retirement

$07:E932 allocates projectile 12 before writing integer muzzle coordinates
and playing cue 29. Failure consumes that attempt. With native slots the
projectile inherits both slot fractions. $3A:F992 initializes without moving.
$06:D2D1 gives a centered 18 by 8 contact box for both images.
$3A:F9EC moves before player contact and ignores the contact result.
A failed submission bypasses contact and selects release on the next dispatch.

After 64 active movements the projectile keeps moving without damage.
$3A:FA16 decrements a new counter from 32 and submits on remaining counts
28, 24, 20, 16 and 8. The final move releases the slot. Tests check position,
pose and submission at each update independent of the owner.

## Defeat

$07:E6CC checks submission before the attack. Outside the 32-pixel margin
the body selects silent retirement. Otherwise lethal damage leads to $07:E79A.
$06:A73F selects four pieces using scripts 7 through 10, images 31 through 34.
Four orientation draws precede the item draw. $06:BC26 selects the same
weapon overrides as [Head Gunner](X3-HeadGunner.md). The default here is row
two at $06:B483. Rolls 0 through 189 yield nothing, 190 through 231 yield
small health and 232 through 255 yield big health.

The player shot count remains an approximation. Special weapon responses,
shared lethal-weapon state on simultaneous kills, unusual terrain and final
rendered pixels still need comparison. These are isolated controller tests.
